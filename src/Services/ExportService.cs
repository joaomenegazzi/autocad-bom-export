using AutocadBomExport.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using ClosedXML.Excel;
using MigraDoc.DocumentObjectModel;
using MigraDoc.Rendering;

namespace AutocadBomExport.Services
{
    public static class ExportService
    {
        public static void ExportCsv(IEnumerable<PartItem> items, string path)
        {
            var grouped = items
                .GroupBy(i => new { i.Code, i.Desc, i.Layer, i.Space })
                .Select(g => new { g.Key.Code, g.Key.Desc, g.Key.Layer, g.Key.Space, Qty = g.Sum(x => x.Qty) })
                .OrderBy(x => x.Code)
                .ToList();

            using (var sw = new StreamWriter(path, false, Encoding.UTF8))
            {
                sw.WriteLine("CODE;DESC;QTY;LAYER;SPACE");
                foreach (var r in grouped)
                    sw.WriteLine($"{r.Code};{r.Desc};{r.Qty};{r.Layer};{r.Space}");
            }
        }

        public static void ExportExcel(IEnumerable<PartItem> items, string path)
        {
            var grouped = items
                .GroupBy(i => new { i.Code, i.Desc, i.Layer, i.Space })
                .Select(g => new { g.Key.Code, g.Key.Desc, g.Key.Layer, g.Key.Space, Qty = g.Sum(x => x.Qty) })
                .OrderBy(x => x.Code)
                .ToList();

            using (var wb = new XLWorkbook())
            {
                var ws = wb.Worksheets.Add("BOM");
                ws.Cell(1, 1).Value = "CODE";
                ws.Cell(1, 2).Value = "DESC";
                ws.Cell(1, 3).Value = "QTY";
                ws.Cell(1, 4).Value = "LAYER";
                ws.Cell(1, 5).Value = "SPACE";

                int r = 2;
                foreach (var row in grouped)
                {
                    ws.Cell(r, 1).Value = row.Code;
                    ws.Cell(r, 2).Value = row.Desc;
                    ws.Cell(r, 3).Value = row.Qty;
                    ws.Cell(r, 4).Value = row.Layer;
                    ws.Cell(r, 5).Value = row.Space;
                    r++;
                }

                ws.Columns().AdjustToContents();
                wb.SaveAs(path);
            }
        }

        public static void ExportPdf(IEnumerable<PartItem> items, string path)
        {
            var grouped = items
                .GroupBy(i => new { i.Code, i.Desc, i.Layer, i.Space })
                .Select(g => new { g.Key.Code, g.Key.Desc, g.Key.Layer, g.Key.Space, Qty = g.Sum(x => x.Qty) })
                .OrderBy(x => x.Code)
                .ToList();

            var doc = new Document();
            var sec = doc.AddSection();
            sec.PageSetup.Orientation = Orientation.Portrait;
            sec.AddParagraph("Lista de Materiais").Format.Font.Size = 14;
            sec.AddParagraph($"Gerado em: {DateTime.Now:yyyy-MM-dd HH:mm}").Format.Font.Size = 9;
            sec.AddParagraph().Format.SpaceAfter = "3mm";

            var table = sec.AddTable();
            table.Borders.Width = 0.5;
            table.AddColumn(Unit.FromCentimeter(4)); // CODE
            table.AddColumn(Unit.FromCentimeter(8)); // DESC
            table.AddColumn(Unit.FromCentimeter(2)); // QTY
            table.AddColumn(Unit.FromCentimeter(3)); // LAYER
            table.AddColumn(Unit.FromCentimeter(3)); // SPACE

            var header = table.AddRow();
            header.Format.Font.Bold = true;
            header.Cells[0].AddParagraph("CODE");
            header.Cells[1].AddParagraph("DESC");
            header.Cells[2].AddParagraph("QTY");
            header.Cells[3].AddParagraph("LAYER");
            header.Cells[4].AddParagraph("SPACE");

            foreach (var r in grouped)
            {
                var row = table.AddRow();
                row.Cells[0].AddParagraph(r.Code);
                row.Cells[1].AddParagraph(r.Desc);
                row.Cells[2].AddParagraph(r.Qty.ToString());
                row.Cells[3].AddParagraph(r.Layer);
                row.Cells[4].AddParagraph(r.Space);
            }

            var renderer = new PdfDocumentRenderer(unicode: true)
            {
                Document = doc
            };
            renderer.RenderDocument();
            renderer.PdfDocument.Save(path);
        }
    }
}
