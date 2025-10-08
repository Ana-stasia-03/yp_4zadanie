namespace CleanPlanet.App.Forms
{
    partial class ReportsForm
    {
        private System.ComponentModel.IContainer components = null!;
        private Button btnPartnersReport = null!;
        private Button btnExportCsv = null!;
        private DataGridView grid = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            btnPartnersReport = new Button();
            btnExportCsv = new Button();
            grid = new DataGridView();
            pbLogo = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)grid).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pbLogo).BeginInit();
            SuspendLayout();
            // 
            // btnPartnersReport
            // 
            btnPartnersReport.Location = new Point(12, 12);
            btnPartnersReport.Name = "btnPartnersReport";
            btnPartnersReport.Size = new Size(130, 48);
            btnPartnersReport.TabIndex = 0;
            btnPartnersReport.Text = "Рейтинг партнёров";
            btnPartnersReport.Click += btnPartnersReport_Click;
            // 
            // btnExportCsv
            // 
            btnExportCsv.Location = new Point(160, 12);
            btnExportCsv.Name = "btnExportCsv";
            btnExportCsv.Size = new Size(135, 48);
            btnExportCsv.TabIndex = 1;
            btnExportCsv.Text = "Экспорт CSV";
            btnExportCsv.Click += btnExportCsv_Click;
            // 
            // grid
            // 
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            grid.ColumnHeadersHeight = 29;
            grid.Location = new Point(12, 66);
            grid.Name = "grid";
            grid.ReadOnly = true;
            grid.RowHeadersWidth = 51;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.Size = new Size(640, 324);
            grid.TabIndex = 2;
            // 
            // pbLogo
            // 
            pbLogo.Image = Properties.Resources.CompanyLogo;
            pbLogo.Location = new Point(604, 12);
            pbLogo.Name = "pbLogo";
            pbLogo.Size = new Size(48, 48);
            pbLogo.SizeMode = PictureBoxSizeMode.StretchImage;
            pbLogo.TabIndex = 3;
            pbLogo.TabStop = false;
            // 
            // ReportsForm
            // 
            ClientSize = new Size(664, 411);
            Controls.Add(pbLogo);
            Controls.Add(btnPartnersReport);
            Controls.Add(btnExportCsv);
            Controls.Add(grid);
            Name = "ReportsForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Отчёты";
            ((System.ComponentModel.ISupportInitialize)grid).EndInit();
            ((System.ComponentModel.ISupportInitialize)pbLogo).EndInit();
            ResumeLayout(false);
        }

        private PictureBox pbLogo;
    }
}
