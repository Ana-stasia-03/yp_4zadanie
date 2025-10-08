using System.Drawing;
using System.Windows.Forms;

namespace CleanPlanet.App.Forms
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null!;
        private PictureBox pbLogo = null!;
        private Label lblTitle = null!;
        private Button btnPartners = null!;
        private Button btnReports = null!;
        private Button btnStock = null!;
        private Button btnLogout = null!;
        private Panel calcPanel = null!;
        private Button btnCost = null!;
        private Button btnMat = null!;

        /// <inheritdoc />
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        /// <summary>DON'T put any DI/business code here — designer will parse this method.</summary>
        private void InitializeComponent()
        {
            pbLogo = new PictureBox();
            lblTitle = new Label();
            btnPartners = new Button();
            btnReports = new Button();
            btnStock = new Button();
            btnLogout = new Button();
            calcPanel = new Panel();
            btnCost = new Button();
            btnMat = new Button();
            ((System.ComponentModel.ISupportInitialize)pbLogo).BeginInit();
            calcPanel.SuspendLayout();
            SuspendLayout();
            // 
            // pbLogo
            // 
            pbLogo.Image = Properties.Resources.CompanyLogo;
            pbLogo.Location = new Point(357, 35);
            pbLogo.Margin = new Padding(3, 4, 3, 4);
            pbLogo.Name = "pbLogo";
            pbLogo.Size = new Size(55, 64);
            pbLogo.SizeMode = PictureBoxSizeMode.Zoom;
            pbLogo.TabIndex = 0;
            pbLogo.TabStop = false;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(94, 11);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(267, 20);
            lblTitle.TabIndex = 1;
            lblTitle.Text = "Система учёта заказов и материалов";
            // 
            // btnPartners
            // 
            btnPartners.Location = new Point(23, 107);
            btnPartners.Margin = new Padding(3, 4, 3, 4);
            btnPartners.Name = "btnPartners";
            btnPartners.Size = new Size(389, 59);
            btnPartners.TabIndex = 2;
            btnPartners.Text = "Партнёры";
            btnPartners.UseVisualStyleBackColor = true;
            btnPartners.Click += btnPartners_Click;
            // 
            // btnReports
            // 
            btnReports.Location = new Point(23, 174);
            btnReports.Margin = new Padding(3, 4, 3, 4);
            btnReports.Name = "btnReports";
            btnReports.Size = new Size(389, 48);
            btnReports.TabIndex = 3;
            btnReports.Text = "Отчёты";
            btnReports.UseVisualStyleBackColor = true;
            btnReports.Click += btnReports_Click;
            // 
            // btnStock
            // 
            btnStock.Location = new Point(23, 112);
            btnStock.Margin = new Padding(3, 4, 3, 4);
            btnStock.Name = "btnStock";
            btnStock.Size = new Size(389, 48);
            btnStock.TabIndex = 4;
            btnStock.Text = "Склад";
            btnStock.UseVisualStyleBackColor = true;
            btnStock.Click += btnStock_Click;
            // 
            // btnLogout
            // 
            btnLogout.Location = new Point(23, 51);
            btnLogout.Margin = new Padding(3, 4, 3, 4);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(97, 48);
            btnLogout.TabIndex = 5;
            btnLogout.Text = "Выход";
            btnLogout.UseVisualStyleBackColor = true;
            btnLogout.Click += btnLogout_Click;
            // 
            // calcPanel
            // 
            calcPanel.Controls.Add(btnCost);
            calcPanel.Controls.Add(btnMat);
            calcPanel.Dock = DockStyle.Bottom;
            calcPanel.Location = new Point(0, 246);
            calcPanel.Margin = new Padding(3, 4, 3, 4);
            calcPanel.Name = "calcPanel";
            calcPanel.Size = new Size(439, 75);
            calcPanel.TabIndex = 6;
            // 
            // btnCost
            // 
            btnCost.Location = new Point(3, 13);
            btnCost.Margin = new Padding(3, 4, 3, 4);
            btnCost.Name = "btnCost";
            btnCost.Size = new Size(433, 48);
            btnCost.TabIndex = 0;
            btnCost.Text = "Себестоимость услуги";
            btnCost.UseVisualStyleBackColor = true;
            btnCost.Click += btnCost_Click;
            // 
            // btnMat
            // 
            btnMat.Location = new Point(3, 13);
            btnMat.Margin = new Padding(3, 4, 3, 4);
            btnMat.Name = "btnMat";
            btnMat.Size = new Size(436, 48);
            btnMat.TabIndex = 1;
            btnMat.Text = "Расчёт материала";
            btnMat.UseVisualStyleBackColor = true;
            btnMat.Click += btnMat_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(439, 321);
            Controls.Add(pbLogo);
            Controls.Add(lblTitle);
            Controls.Add(btnReports);
            Controls.Add(btnPartners);
            Controls.Add(btnStock);
            Controls.Add(btnLogout);
            Controls.Add(calcPanel);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Margin = new Padding(3, 4, 3, 4);
            MaximizeBox = false;
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Чистая планета — Главная";
            ((System.ComponentModel.ISupportInitialize)pbLogo).EndInit();
            calcPanel.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
