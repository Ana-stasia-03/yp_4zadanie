namespace CleanPlanet.App.Forms
{
    partial class MaterialsStockForm
    {
        private System.ComponentModel.IContainer components = null!;
        private DataGridView grid = null!;
        private TextBox tbQty = null!;
        private Button btnReceive = null!;
        private Button btnIssue = null!;
        private Label lblQty = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            grid = new DataGridView();
            tbQty = new TextBox();
            btnReceive = new Button();
            btnIssue = new Button();
            lblQty = new Label();
            pbLogo = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)grid).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pbLogo).BeginInit();
            SuspendLayout();
            // 
            // grid
            // 
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            grid.ColumnHeadersHeight = 29;
            grid.Location = new Point(12, 12);
            grid.Name = "grid";
            grid.ReadOnly = true;
            grid.RowHeadersWidth = 51;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.Size = new Size(560, 320);
            grid.TabIndex = 0;
            // 
            // tbQty
            // 
            tbQty.Location = new Point(111, 342);
            tbQty.Name = "tbQty";
            tbQty.Size = new Size(100, 27);
            tbQty.TabIndex = 2;
            // 
            // btnReceive
            // 
            btnReceive.Location = new Point(233, 341);
            btnReceive.Name = "btnReceive";
            btnReceive.Size = new Size(144, 29);
            btnReceive.TabIndex = 3;
            btnReceive.Text = "Приход";
            btnReceive.Click += btnReceive_Click;
            // 
            // btnIssue
            // 
            btnIssue.Location = new Point(383, 342);
            btnIssue.Name = "btnIssue";
            btnIssue.Size = new Size(135, 29);
            btnIssue.TabIndex = 4;
            btnIssue.Text = "Расход";
            btnIssue.Click += btnIssue_Click;
            // 
            // lblQty
            // 
            lblQty.AutoSize = true;
            lblQty.Location = new Point(12, 344);
            lblQty.Name = "lblQty";
            lblQty.Size = new Size(93, 20);
            lblQty.TabIndex = 1;
            lblQty.Text = "Количество:";
            // 
            // pbLogo
            // 
            pbLogo.Image = Properties.Resources.CompanyLogo;
            pbLogo.Location = new Point(524, 338);
            pbLogo.Name = "pbLogo";
            pbLogo.Size = new Size(48, 48);
            pbLogo.SizeMode = PictureBoxSizeMode.StretchImage;
            pbLogo.TabIndex = 5;
            pbLogo.TabStop = false;
            // 
            // MaterialsStockForm
            // 
            ClientSize = new Size(584, 381);
            Controls.Add(pbLogo);
            Controls.Add(grid);
            Controls.Add(lblQty);
            Controls.Add(tbQty);
            Controls.Add(btnReceive);
            Controls.Add(btnIssue);
            Name = "MaterialsStockForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Склад";
            Load += MaterialsStockForm_Load;
            ((System.ComponentModel.ISupportInitialize)grid).EndInit();
            ((System.ComponentModel.ISupportInitialize)pbLogo).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private PictureBox pbLogo;
    }
}
