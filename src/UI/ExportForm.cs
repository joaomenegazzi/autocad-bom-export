using System;
using System.Windows.Forms;

namespace AutocadBomExport.UI
{
    public class ExportOptions
    {
        public string LayerFilter { get; set; }
        public bool IncludeXrefs { get; set; }
        public bool ExpandNested { get; set; }
        public string ExportType { get; set; } // "CSV", "XLSX", "PDF"
        public string OutputPath { get; set; }
        public bool SaveToDatabase { get; set; } // opção extra para salvar no SQLite
    }

    public class ExportForm : Form
    {
        private TextBox txtLayer;
        private CheckBox chkXref;
        private CheckBox chkNested;
        private ComboBox cmbExportType;
        private Button btnChooseFile;
        private TextBox txtFile;
        private CheckBox chkSaveDB;
        private Button btnOk;
        private Button btnCancel;

        public ExportOptions Options { get; private set; }

        public ExportForm()
        {
            InitializeComponents();
        }

        private void InitializeComponents()
        {
            this.Text = "Exportar lista de materiais";
            this.Width = 480;
            this.Height = 260;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterParent;

            var lblLayer = new Label() { Left = 12, Top = 12, Text = "Filtro de Layer (opcional):", AutoSize = true };
            txtLayer = new TextBox() { Left = 12, Top = 32, Width = 440 };

            chkXref = new CheckBox() { Left = 12, Top = 64, Text = "Incluir XREFs (padrão: não)", AutoSize = true };
            chkNested = new CheckBox() { Left = 12, Top = 88, Text = "Expandir blocos aninhados", AutoSize = true };

            var lblType = new Label() { Left = 12, Top = 118, Text = "Tipo de export:", AutoSize = true };
            cmbExportType = new ComboBox() { Left = 100, Top = 114, Width = 120, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbExportType.Items.AddRange(new[] { "CSV", "XLSX", "PDF" });
            cmbExportType.SelectedIndex = 0;

            txtFile = new TextBox() { Left = 12, Top = 150, Width = 360 };
            btnChooseFile = new Button() { Left = 380, Top = 148, Width = 72, Text = "Salvar..." };
            btnChooseFile.Click += BtnChooseFile_Click;

            chkSaveDB = new CheckBox() { Left = 12, Top = 180, Text = "Salvar itens no banco local (SQLite)", AutoSize = true };

            btnOk = new Button() { Left = 280, Top = 200, Width = 80, Text = "Exportar" };
            btnOk.Click += BtnOk_Click;
            btnCancel = new Button() { Left = 370, Top = 200, Width = 80, Text = "Cancelar" };
            btnCancel.Click += (s, e) => { this.DialogResult = DialogResult.Cancel; this.Close(); };

            this.Controls.Add(lblLayer);
            this.Controls.Add(txtLayer);
            this.Controls.Add(chkXref);
            this.Controls.Add(chkNested);
            this.Controls.Add(lblType);
            this.Controls.Add(cmbExportType);
            this.Controls.Add(txtFile);
            this.Controls.Add(btnChooseFile);
            this.Controls.Add(chkSaveDB);
            this.Controls.Add(btnOk);
            this.Controls.Add(btnCancel);
        }

        private void BtnChooseFile_Click(object sender, EventArgs e)
        {
            var type = cmbExportType.SelectedItem.ToString();
            using (var sfd = new SaveFileDialog())
            {
                if (type == "CSV") sfd.Filter = "CSV (*.csv)|*.csv";
                else if (type == "XLSX") sfd.Filter = "Excel (*.xlsx)|*.xlsx";
                else if (type == "PDF") sfd.Filter = "PDF (*.pdf)|*.pdf";

                if (sfd.ShowDialog(this) == DialogResult.OK)
                {
                    txtFile.Text = sfd.FileName;
                }
            }
        }

        private void BtnOk_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFile.Text))
            {
                MessageBox.Show(this, "Escolha um arquivo de saída.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Options = new ExportOptions
            {
                LayerFilter = txtLayer.Text?.Trim(),
                IncludeXrefs = chkXref.Checked,
                ExpandNested = chkNested.Checked,
                ExportType = cmbExportType.SelectedItem.ToString(),
                OutputPath = txtFile.Text,
                SaveToDatabase = chkSaveDB.Checked
            };

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
