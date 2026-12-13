using Autodesk.AutoCAD.DatabaseServices;
using AutocadBomExport.Models;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace AutocadBomExport.Services
{
    public class BomReader
    {
        public List<PartItem> Read(Database db, bool includeXrefs = false, string layerFilter = null, bool expandNested = false)
        {
            var accumulator = new Dictionary<string, PartItem>(StringComparer.OrdinalIgnoreCase);

            using (var tr = db.TransactionManager.StartTransaction())
            {
                var bt = (BlockTable)tr.GetObject(db.BlockTableId, OpenMode.ForRead);

                foreach (ObjectId btrId in bt)
                {
                    var btr = tr.GetObject(btrId, OpenMode.ForRead) as BlockTableRecord;
                    if (btr == null) continue;

                    if (!(btr.IsLayout || btr.Name == BlockTableRecord.ModelSpace))
                        continue;

                    foreach (ObjectId entId in btr)
                    {
                        if (entId.ObjectClass.DxfName != "INSERT") continue;
                        var br = tr.GetObject(entId, OpenMode.ForRead) as BlockReference;
                        if (br == null) continue;

                        if (!string.IsNullOrWhiteSpace(layerFilter) &&
                            !string.Equals(br.Layer, layerFilter, StringComparison.OrdinalIgnoreCase))
                            continue;

                        if (!includeXrefs)
                        {
                            var def = (BlockTableRecord)tr.GetObject(br.BlockTableRecord, OpenMode.ForRead);
                            if (def.IsFromExternalReference) continue;
                        }

                        ProcessBlockReference(br, tr, accumulator, includeXrefs, layerFilter, expandNested, new HashSet<ObjectId>(), 1);
                    }
                }

                tr.Commit();
            }

            return accumulator.Values.ToList();
        }

        private void ProcessBlockReference(BlockReference br,
                                           Transaction tr,
                                           Dictionary<string, PartItem> acc,
                                           bool includeXrefs,
                                           string layerFilter,
                                           bool expandNested,
                                           HashSet<ObjectId> visitedBlockDefs,
                                           int parentMultiplier)
        {
            string code = null;
            string desc = null;
            int qty = 1;

            if (br.AttributeCollection != null && br.AttributeCollection.Count > 0)
            {
                foreach (ObjectId attId in br.AttributeCollection)
                {
                    var att = tr.GetObject(attId, OpenMode.ForRead) as AttributeReference;
                    if (att == null) continue;
                    var tag = att.Tag?.ToUpperInvariant();
                    if (tag == "CODE") code = att.TextString?.Trim();
                    else if (tag == "DESC") desc = att.TextString?.Trim();
                    else if (tag == "QTY")
                    {
                        if (int.TryParse(att.TextString, NumberStyles.Integer, CultureInfo.InvariantCulture, out var q))
                            qty = q;
                    }
                }
            }

            if (string.IsNullOrWhiteSpace(code))
            {
                code = GetBlockName(tr, br.BlockTableRecord);
            }

            var layer = br.Layer ?? "";
            var space = GetOwnerSpaceName(tr, br);
            var key = $"{code}|{desc ?? ""}|{layer}|{space}";

            var realQty = qty * parentMultiplier;

            if (!acc.TryGetValue(key, out var existing))
            {
                existing = new PartItem(code, desc ?? "", realQty, layer, space);
                acc[key] = existing;
            }
            else
            {
                existing.Qty += realQty;
            }

            if (expandNested)
            {
                var defId = br.BlockTableRecord;
                if (!visitedBlockDefs.Contains(defId))
                {
                    visitedBlockDefs.Add(defId);
                    var defBtr = tr.GetObject(defId, OpenMode.ForRead) as BlockTableRecord;
                    if (defBtr != null)
                    {
                        foreach (ObjectId childId in defBtr)
                        {
                            if (childId.ObjectClass.DxfName != "INSERT") continue;
                            var childBr = tr.GetObject(childId, OpenMode.ForRead) as BlockReference;
                            if (childBr == null) continue;

                            if (!includeXrefs)
                            {
                                var childDef = (BlockTableRecord)tr.GetObject(childBr.BlockTableRecord, OpenMode.ForRead);
                                if (childDef.IsFromExternalReference) continue;
                            }

                            if (!string.IsNullOrWhiteSpace(layerFilter) &&
                                !string.Equals(childBr.Layer, layerFilter, StringComparison.OrdinalIgnoreCase))
                                continue;

                            ProcessBlockReference(childBr, tr, acc, includeXrefs, layerFilter, expandNested, visitedBlockDefs, parentMultiplier * qty);
                        }
                    }
                    visitedBlockDefs.Remove(defId);
                }
            }
        }

        private string GetBlockName(Transaction tr, ObjectId btrId)
        {
            var btr = tr.GetObject(btrId, OpenMode.ForRead) as BlockTableRecord;
            return btr?.Name ?? "UNKNOWN";
        }

        private string GetOwnerSpaceName(Transaction tr, BlockReference br)
        {
            try
            {
                var ownerBtr = tr.GetObject(br.OwnerId, OpenMode.ForRead) as BlockTableRecord;
                if (ownerBtr == null) return "";
                return ownerBtr.IsLayout ? ownerBtr.Name : "MODEL";
            }
            catch { return ""; }
        }
    }
}
