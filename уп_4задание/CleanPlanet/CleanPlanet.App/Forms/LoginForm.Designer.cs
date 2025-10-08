namespace CleanPlanet.App.Forms
{
    partial class LoginForm
    {
        private System.ComponentModel.IContainer components = null!;
        private TextBox tbLogin = null!;
        private TextBox tbPassword = null!;
        private Button btnLogin = null!;
        private Button btnCancel = null!;
        private Label lblLogin = null!;
        private Label lblPassword = null!;
        private PictureBox pbLogo = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            tbLogin = new TextBox();
            tbPassword = new TextBox();
            btnLogin = new Button();
            btnCancel = new Button();
            lblLogin = new Label();
            lblPassword = new Label();
            pbLogo = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pbLogo).BeginInit();
            SuspendLayout();
            // 
            // tbLogin
            // 
            tbLogin.Location = new Point(90, 36);
            tbLogin.Name = "tbLogin";
            tbLogin.Size = new Size(220, 27);
            tbLogin.TabIndex = 2;
            // 
            // tbPassword
            // 
            tbPassword.Location = new Point(90, 86);
            tbPassword.Name = "tbPassword";
            tbPassword.PasswordChar = '•';
            tbPassword.Size = new Size(220, 27);
            tbPassword.TabIndex = 4;
            // 
            // btnLogin
            // 
            btnLogin.Location = new Point(90, 126);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(94, 32);
            btnLogin.TabIndex = 5;
            btnLogin.Text = "Войти";
            btnLogin.Click += btnLogin_Click;
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(190, 126);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(94, 32);
            btnCancel.TabIndex = 6;
            btnCancel.Text = "Отмена";
            btnCancel.Click += btnCancel_Click;
            // 
            // lblLogin
            // 
            lblLogin.AutoSize = true;
            lblLogin.Location = new Point(90, 18);
            lblLogin.Name = "lblLogin";
            lblLogin.Size = new Size(55, 20);
            lblLogin.TabIndex = 1;
            lblLogin.Text = "Логин:";
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Location = new Point(90, 68);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(65, 20);
            lblPassword.TabIndex = 3;
            lblPassword.Text = "Пароль:";
            // 
            // pbLogo
            // 
            pbLogo.Image = Properties.Resources.CompanyLogo;
            pbLogo.Location = new Point(12, 12);
            pbLogo.Name = "pbLogo";
            pbLogo.Size = new Size(64, 64);
            pbLogo.SizeMode = PictureBoxSizeMode.StretchImage;
            pbLogo.TabIndex = 0;
            pbLogo.TabStop = false;
            // 
            // LoginForm
            // 
            ClientSize = new Size(330, 170);
            Controls.Add(pbLogo);
            Controls.Add(lblLogin);
            Controls.Add(tbLogin);
            Controls.Add(lblPassword);
            Controls.Add(tbPassword);
            Controls.Add(btnLogin);
            Controls.Add(btnCancel);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "LoginForm";
            StartPosition = FormStartPosition.CenterScreen;
            ((System.ComponentModel.ISupportInitialize)pbLogo).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
