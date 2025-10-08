namespace CleanPlanet.App.Forms
{
    partial class MaterialCalcForm
    {
        private System.ComponentModel.IContainer components = null!;
        private System.Windows.Forms.ComboBox cbService = null!;
        private System.Windows.Forms.ComboBox cbMaterial = null!;
        private System.Windows.Forms.NumericUpDown numCount = null!;
        private System.Windows.Forms.NumericUpDown numCoef = null!;
        private System.Windows.Forms.NumericUpDown numOveruse = null!;
        private System.Windows.Forms.TextBox tbP1 = null!;
        private System.Windows.Forms.TextBox tbP2 = null!;
        private System.Windows.Forms.TextBox tbP3 = null!;
        private System.Windows.Forms.Button btnCalc = null!;
        private System.Windows.Forms.Label lblResult = null!;
        private System.Windows.Forms.Label l1 = null!, l2 = null!, l3 = null!, l4 = null!, l5 = null!, l6 = null!, l7 = null!, l8 = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            cbService = new ComboBox();
            cbMaterial = new ComboBox();
            numCount = new NumericUpDown();
            numCoef = new NumericUpDown();
            numOveruse = new NumericUpDown();
            tbP1 = new TextBox();
            tbP2 = new TextBox();
            tbP3 = new TextBox();
            btnCalc = new Button();
            lblResult = new Label();
            l1 = new Label();
            l2 = new Label();
            l3 = new Label();
            l4 = new Label();
            l5 = new Label();
            l6 = new Label();
            l7 = new Label();
            l8 = new Label();
            pbLogo = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)numCount).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numCoef).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numOveruse).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pbLogo).BeginInit();
            SuspendLayout();
            // 
            // cbService
            // 
            cbService.DropDownStyle = ComboBoxStyle.DropDownList;
            cbService.Location = new Point(145, 16);
            cbService.Margin = new Padding(3, 4, 3, 4);
            cbService.Name = "cbService";
            cbService.Size = new Size(365, 28);
            cbService.TabIndex = 1;
            // 
            // cbMaterial
            // 
            cbMaterial.DropDownStyle = ComboBoxStyle.DropDownList;
            cbMaterial.Location = new Point(145, 63);
            cbMaterial.Margin = new Padding(3, 4, 3, 4);
            cbMaterial.Name = "cbMaterial";
            cbMaterial.Size = new Size(365, 28);
            cbMaterial.TabIndex = 3;
            // 
            // numCount
            // 
            numCount.Location = new Point(145, 111);
            numCount.Margin = new Padding(3, 4, 3, 4);
            numCount.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            numCount.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numCount.Name = "numCount";
            numCount.Size = new Size(114, 27);
            numCount.TabIndex = 5;
            numCount.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // numCoef
            // 
            numCoef.DecimalPlaces = 3;
            numCoef.Location = new Point(145, 284);
            numCoef.Margin = new Padding(3, 4, 3, 4);
            numCoef.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            numCoef.Name = "numCoef";
            numCoef.Size = new Size(137, 27);
            numCoef.TabIndex = 13;
            numCoef.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // numOveruse
            // 
            numOveruse.DecimalPlaces = 2;
            numOveruse.Location = new Point(145, 324);
            numOveruse.Margin = new Padding(3, 4, 3, 4);
            numOveruse.Name = "numOveruse";
            numOveruse.Size = new Size(137, 27);
            numOveruse.TabIndex = 15;
            numOveruse.Value = new decimal(new int[] { 5, 0, 0, 0 });
            // 
            // tbP1
            // 
            tbP1.Location = new Point(145, 157);
            tbP1.Margin = new Padding(3, 4, 3, 4);
            tbP1.Name = "tbP1";
            tbP1.Size = new Size(137, 27);
            tbP1.TabIndex = 7;
            // 
            // tbP2
            // 
            tbP2.Location = new Point(145, 197);
            tbP2.Margin = new Padding(3, 4, 3, 4);
            tbP2.Name = "tbP2";
            tbP2.Size = new Size(137, 27);
            tbP2.TabIndex = 9;
            // 
            // tbP3
            // 
            tbP3.Location = new Point(145, 237);
            tbP3.Margin = new Padding(3, 4, 3, 4);
            tbP3.Name = "tbP3";
            tbP3.Size = new Size(137, 27);
            tbP3.TabIndex = 11;
            // 
            // btnCalc
            // 
            btnCalc.Location = new Point(137, 373);
            btnCalc.Margin = new Padding(3, 4, 3, 4);
            btnCalc.Name = "btnCalc";
            btnCalc.Size = new Size(206, 48);
            btnCalc.TabIndex = 16;
            btnCalc.Text = "Рассчитать";
            btnCalc.Click += btnCalc_Click;
            // 
            // lblResult
            // 
            lblResult.AutoSize = true;
            lblResult.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblResult.Location = new Point(14, 440);
            lblResult.Name = "lblResult";
            lblResult.Size = new Size(31, 25);
            lblResult.TabIndex = 17;
            lblResult.Text = "—";
            // 
            // l1
            // 
            l1.AutoSize = true;
            l1.Location = new Point(14, 20);
            l1.Name = "l1";
            l1.Size = new Size(57, 20);
            l1.TabIndex = 0;
            l1.Text = "Услуга:";
            // 
            // l2
            // 
            l2.AutoSize = true;
            l2.Location = new Point(14, 67);
            l2.Name = "l2";
            l2.Size = new Size(81, 20);
            l2.TabIndex = 2;
            l2.Text = "Материал:";
            // 
            // l3
            // 
            l3.AutoSize = true;
            l3.Location = new Point(14, 113);
            l3.Name = "l3";
            l3.Size = new Size(100, 20);
            l3.TabIndex = 4;
            l3.Text = "Кол-во услуг:";
            // 
            // l4
            // 
            l4.AutoSize = true;
            l4.Location = new Point(14, 160);
            l4.Name = "l4";
            l4.Size = new Size(94, 20);
            l4.TabIndex = 6;
            l4.Text = "Параметр 1:";
            // 
            // l5
            // 
            l5.AutoSize = true;
            l5.Location = new Point(14, 200);
            l5.Name = "l5";
            l5.Size = new Size(94, 20);
            l5.TabIndex = 8;
            l5.Text = "Параметр 2:";
            // 
            // l6
            // 
            l6.AutoSize = true;
            l6.Location = new Point(14, 240);
            l6.Name = "l6";
            l6.Size = new Size(94, 20);
            l6.TabIndex = 10;
            l6.Text = "Параметр 3:";
            // 
            // l7
            // 
            l7.AutoSize = true;
            l7.Location = new Point(14, 287);
            l7.Name = "l7";
            l7.Size = new Size(121, 20);
            l7.TabIndex = 12;
            l7.Text = "Коэфф. услуги K:";
            // 
            // l8
            // 
            l8.AutoSize = true;
            l8.Location = new Point(14, 327);
            l8.Name = "l8";
            l8.Size = new Size(118, 20);
            l8.TabIndex = 14;
            l8.Text = "% перерасхода:";
            // 
            // pbLogo
            // 
            pbLogo.Image = Properties.Resources.CompanyLogo;
            pbLogo.Location = new Point(466, 373);
            pbLogo.Name = "pbLogo";
            pbLogo.Size = new Size(48, 48);
            pbLogo.SizeMode = PictureBoxSizeMode.StretchImage;
            pbLogo.TabIndex = 18;
            pbLogo.TabStop = false;
            // 
            // MaterialCalcForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(526, 493);
            Controls.Add(pbLogo);
            Controls.Add(l1);
            Controls.Add(cbService);
            Controls.Add(l2);
            Controls.Add(cbMaterial);
            Controls.Add(l3);
            Controls.Add(numCount);
            Controls.Add(l4);
            Controls.Add(tbP1);
            Controls.Add(l5);
            Controls.Add(tbP2);
            Controls.Add(l6);
            Controls.Add(tbP3);
            Controls.Add(l7);
            Controls.Add(numCoef);
            Controls.Add(l8);
            Controls.Add(numOveruse);
            Controls.Add(btnCalc);
            Controls.Add(lblResult);
            Margin = new Padding(3, 4, 3, 4);
            Name = "MaterialCalcForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Расчёт материала";
            ((System.ComponentModel.ISupportInitialize)numCount).EndInit();
            ((System.ComponentModel.ISupportInitialize)numCoef).EndInit();
            ((System.ComponentModel.ISupportInitialize)numOveruse).EndInit();
            ((System.ComponentModel.ISupportInitialize)pbLogo).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private PictureBox pbLogo;
    }   
}
