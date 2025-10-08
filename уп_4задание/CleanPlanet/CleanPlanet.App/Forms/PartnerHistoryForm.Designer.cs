namespace CleanPlanet.App.Forms
{
    partial class PartnerHistoryForm
    {
        private System.ComponentModel.IContainer components = null!;
        private Label lblCapt = null!;
        private Label lblPartner = null!;
        private DateTimePicker dtFrom = null!;
        private DateTimePicker dtTo = null!;
        private Label lFrom = null!;
        private Label lTo = null!;
        private Button btnRefresh = null!;
        private DataGridView grid = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblCapt = new Label();
            lblPartner = new Label();
            dtFrom = new DateTimePicker();
            dtTo = new DateTimePicker();
            lFrom = new Label();
            lTo = new Label();
            btnRefresh = new Button();
            grid = new DataGridView();
            pbLogo = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)grid).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pbLogo).BeginInit();
            SuspendLayout();
            // 
            // lblCapt
            // 
            lblCapt.AutoSize = true;
            lblCapt.Location = new Point(12, 12);
            lblCapt.Name = "lblCapt";
            lblCapt.Size = new Size(72, 20);
            lblCapt.TabIndex = 0;
            lblCapt.Text = "Партнёр:";
            // 
            // lblPartner
            // 
            lblPartner.AutoSize = true;
            lblPartner.Location = new Point(75, 12);
            lblPartner.Name = "lblPartner";
            lblPartner.Size = new Size(77, 20);
            lblPartner.TabIndex = 1;
            lblPartner.Text = "<partner>";
            // 
            // dtFrom
            // 
            dtFrom.Location = new Point(39, 36);
            dtFrom.Name = "dtFrom";
            dtFrom.Size = new Size(200, 27);
            dtFrom.TabIndex = 3;
            dtFrom.Value = new DateTime(2025, 9, 7, 0, 0, 0, 0);
            // 
            // dtTo
            // 
            dtTo.Location = new Point(283, 36);
            dtTo.Name = "dtTo";
            dtTo.Size = new Size(200, 27);
            dtTo.TabIndex = 5;
            dtTo.Value = new DateTime(2025, 10, 7, 0, 0, 0, 0);
            // 
            // lFrom
            // 
            lFrom.AutoSize = true;
            lFrom.Location = new Point(12, 40);
            lFrom.Name = "lFrom";
            lFrom.Size = new Size(21, 20);
            lFrom.TabIndex = 2;
            lFrom.Text = "С:";
            // 
            // lTo
            // 
            lTo.AutoSize = true;
            lTo.Location = new Point(245, 40);
            lTo.Name = "lTo";
            lTo.Size = new Size(32, 20);
            lTo.TabIndex = 4;
            lTo.Text = "По:";
            // 
            // btnRefresh
            // 
            btnRefresh.Location = new Point(489, 12);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(109, 51);
            btnRefresh.TabIndex = 6;
            btnRefresh.Text = "Обновить";
            btnRefresh.Click += btnRefresh_Click;
            // 
            // grid
            // 
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            grid.ColumnHeadersHeight = 29;
            grid.Location = new Point(12, 72);
            grid.Name = "grid";
            grid.ReadOnly = true;
            grid.RowHeadersWidth = 51;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.Size = new Size(640, 320);
            grid.TabIndex = 7;
            // 
            // pbLogo
            // 
            pbLogo.Image = Properties.Resources.CompanyLogo;
            pbLogo.Location = new Point(604, 12);
            pbLogo.Name = "pbLogo";
            pbLogo.Size = new Size(48, 48);
            pbLogo.SizeMode = PictureBoxSizeMode.StretchImage;
            pbLogo.TabIndex = 8;
            pbLogo.TabStop = false;
            // 
            // PartnerHistoryForm
            // 
            ClientSize = new Size(664, 411);
            Controls.Add(pbLogo);
            Controls.Add(lblCapt);
            Controls.Add(lblPartner);
            Controls.Add(lFrom);
            Controls.Add(dtFrom);
            Controls.Add(lTo);
            Controls.Add(dtTo);
            Controls.Add(btnRefresh);
            Controls.Add(grid);
            Name = "PartnerHistoryForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "История услуг";
            Load += PartnerHistoryForm_Load;
            ((System.ComponentModel.ISupportInitialize)grid).EndInit();
            ((System.ComponentModel.ISupportInitialize)pbLogo).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private PictureBox pbLogo;
    }
}
