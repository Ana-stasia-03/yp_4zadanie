namespace CleanPlanet.App.Forms
{
    partial class ServiceCostForm
    {
        private System.ComponentModel.IContainer components = null!;
        private System.Windows.Forms.ComboBox cbService = null!;
        private System.Windows.Forms.NumericUpDown numRate = null!;
        private System.Windows.Forms.Button btnCalc = null!;
        private System.Windows.Forms.Label lbl1 = null!;
        private System.Windows.Forms.Label lbl2 = null!;
        private System.Windows.Forms.Label lblResult = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            cbService = new ComboBox();
            numRate = new NumericUpDown();
            btnCalc = new Button();
            lbl1 = new Label();
            lbl2 = new Label();
            lblResult = new Label();
            pbLogo = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)numRate).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pbLogo).BeginInit();
            SuspendLayout();
            // 
            // cbService
            // 
            cbService.DropDownStyle = ComboBoxStyle.DropDownList;
            cbService.Location = new Point(137, 16);
            cbService.Margin = new Padding(3, 4, 3, 4);
            cbService.Name = "cbService";
            cbService.Size = new Size(365, 28);
            cbService.TabIndex = 1;
            // 
            // numRate
            // 
            numRate.DecimalPlaces = 2;
            numRate.Location = new Point(137, 64);
            numRate.Margin = new Padding(3, 4, 3, 4);
            numRate.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            numRate.Name = "numRate";
            numRate.Size = new Size(137, 27);
            numRate.TabIndex = 3;
            numRate.Value = new decimal(new int[] { 400, 0, 0, 0 });
            // 
            // btnCalc
            // 
            btnCalc.Location = new Point(137, 112);
            btnCalc.Margin = new Padding(3, 4, 3, 4);
            btnCalc.Name = "btnCalc";
            btnCalc.Size = new Size(183, 48);
            btnCalc.TabIndex = 4;
            btnCalc.Text = "Рассчитать";
            btnCalc.Click += btnCalc_Click;
            // 
            // lbl1
            // 
            lbl1.AutoSize = true;
            lbl1.Location = new Point(14, 20);
            lbl1.Name = "lbl1";
            lbl1.Size = new Size(57, 20);
            lbl1.TabIndex = 0;
            lbl1.Text = "Услуга:";
            // 
            // lbl2
            // 
            lbl2.AutoSize = true;
            lbl2.Location = new Point(14, 67);
            lbl2.Name = "lbl2";
            lbl2.Size = new Size(118, 20);
            lbl2.TabIndex = 2;
            lbl2.Text = "Часовая ставка:";
            // 
            // lblResult
            // 
            lblResult.AutoSize = true;
            lblResult.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblResult.Location = new Point(14, 181);
            lblResult.Name = "lblResult";
            lblResult.Size = new Size(31, 25);
            lblResult.TabIndex = 5;
            lblResult.Text = "—";
            // 
            // pbLogo
            // 
            pbLogo.Image = Properties.Resources.CompanyLogo;
            pbLogo.Location = new Point(454, 112);
            pbLogo.Name = "pbLogo";
            pbLogo.Size = new Size(48, 48);
            pbLogo.SizeMode = PictureBoxSizeMode.StretchImage;
            pbLogo.TabIndex = 6;
            pbLogo.TabStop = false;
            // 
            // ServiceCostForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(526, 240);
            Controls.Add(pbLogo);
            Controls.Add(lbl1);
            Controls.Add(cbService);
            Controls.Add(lbl2);
            Controls.Add(numRate);
            Controls.Add(btnCalc);
            Controls.Add(lblResult);
            Margin = new Padding(3, 4, 3, 4);
            Name = "ServiceCostForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Себестоимость услуги";
            ((System.ComponentModel.ISupportInitialize)numRate).EndInit();
            ((System.ComponentModel.ISupportInitialize)pbLogo).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private PictureBox pbLogo;
    }
}
