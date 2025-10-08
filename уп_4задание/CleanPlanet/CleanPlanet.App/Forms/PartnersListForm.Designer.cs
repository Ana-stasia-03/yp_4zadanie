namespace CleanPlanet.App.Forms
{
    partial class PartnersListForm
    {
        private System.ComponentModel.IContainer components = null!;
        private TextBox tbSearch = null!;
        private Button btnSearch = null!;
        private Button btnAdd = null!;
        private Button btnHistory = null!;
        private DataGridView grid = null!;
        private Label lblCount = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            tbSearch = new TextBox();
            btnSearch = new Button();
            btnAdd = new Button();
            btnHistory = new Button();
            grid = new DataGridView();
            lblCount = new Label();
            pbLogo = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)grid).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pbLogo).BeginInit();
            SuspendLayout();
            // 
            // tbSearch
            // 
            tbSearch.Location = new Point(12, 10);
            tbSearch.Name = "tbSearch";
            tbSearch.Size = new Size(300, 27);
            tbSearch.TabIndex = 0;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(12, 43);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(120, 29);
            btnSearch.TabIndex = 1;
            btnSearch.Text = "Поиск";
            btnSearch.Click += btnSearch_Click;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(138, 43);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(114, 29);
            btnAdd.TabIndex = 2;
            btnAdd.Text = "Добавить";
            btnAdd.Click += btnAdd_Click;
            // 
            // btnHistory
            // 
            btnHistory.Location = new Point(258, 43);
            btnHistory.Name = "btnHistory";
            btnHistory.Size = new Size(142, 29);
            btnHistory.TabIndex = 3;
            btnHistory.Text = "История услуг";
            btnHistory.Click += btnHistory_Click;
            // 
            // grid
            // 
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            grid.ColumnHeadersHeight = 29;
            grid.Location = new Point(12, 78);
            grid.MultiSelect = false;
            grid.Name = "grid";
            grid.ReadOnly = true;
            grid.RowHeadersWidth = 51;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.Size = new Size(660, 297);
            grid.TabIndex = 4;
            grid.CellDoubleClick += grid_CellDoubleClick;
            // 
            // lblCount
            // 
            lblCount.AutoSize = true;
            lblCount.Location = new Point(12, 382);
            lblCount.Name = "lblCount";
            lblCount.Size = new Size(86, 20);
            lblCount.TabIndex = 5;
            lblCount.Text = "Найдено: 0";
            // 
            // pbLogo
            // 
            pbLogo.Image = Properties.Resources.CompanyLogo;
            pbLogo.Location = new Point(624, 10);
            pbLogo.Name = "pbLogo";
            pbLogo.Size = new Size(48, 48);
            pbLogo.SizeMode = PictureBoxSizeMode.StretchImage;
            pbLogo.TabIndex = 6;
            pbLogo.TabStop = false;
            // 
            // PartnersListForm
            // 
            ClientSize = new Size(684, 411);
            Controls.Add(pbLogo);
            Controls.Add(tbSearch);
            Controls.Add(btnSearch);
            Controls.Add(btnAdd);
            Controls.Add(btnHistory);
            Controls.Add(grid);
            Controls.Add(lblCount);
            Name = "PartnersListForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Партнёры";
            Load += PartnersListForm_Load;
            ((System.ComponentModel.ISupportInitialize)grid).EndInit();
            ((System.ComponentModel.ISupportInitialize)pbLogo).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private PictureBox pbLogo;
    }
}
