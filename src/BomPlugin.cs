using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.AutoCAD.Runtime;
using System;
using System.Windows.Forms;
using AutocadBomExport.Services;
using AutocadBomExport.Persistence;

namespace AutocadBomExport
{
    public class BomPlugin
    {
        // comando exposto ao AutoCAD
        [CommandMethod("BOMEXPORT_UI")]
        public void ExportBomWithUi()
        {
            var doc = Application.DocumentManager.MdiActiveDocument;
            var ed = doc.Editor;
            var db = doc.Database;

            // abrir o form como modal
            using (var form = new UI.ExportForm())
            {
                var dr = Application.ShowModalDialog(form); // use AutoCAD modal wrapper
                if (dr != DialogResult.OK) return;

                var opts = form.Options;

                try
                {
                    var reader = new BomReader();
                    var items = reader.Read(db, opts.IncludeXrefs, opts.LayerFilter, opts.ExpandNested);

                    // opcional: salvar os itens no SQLite
                    if (opts.SaveToDatabase)
                    {
                        using (var repo = new SqlitePersistence()) // cria/abre bom_items.db no working dir
                        {
                            repo.SaveItems(items);
                        }
                    }

                    // Exportar conforme escolha
                    if (opts.ExportType == "CSV")
                    {
                        ExportService.ExportCsv(items, opts.OutputPath);
                    }
                    else if (opts.ExportType == "XLSX")
                    {
                        ExportService.ExportExcel(items, opts.OutputPath);
                    }
                    else if (opts.ExportType == "PDF")
                    {
                        ExportService.ExportPdf(items, opts.OutputPath);
                    }

                    ed.WriteMessage($"\nRelatório gerado: {opts.OutputPath}");
                }
                catch (Exception ex)
                {
                    ed.WriteMessage($"\nErro ao gerar relatório: {ex.Message}");
                    MessageBox.Show($"Erro: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
