namespace CleanPlanet.App.Forms
{
    partial class PartnerEditForm
    {
        private System.ComponentModel.IContainer components = null!;
        private TextBox tbName = null!;
        private ComboBox cbType = null!;
        private NumericUpDown numRating = null!;
        private TextBox tbAddress = null!;
        private TextBox tbINN = null!;
        private TextBox tbHead = null!;
        private TextBox tbPhone = null!;
        private TextBox tbEmail = null!;
        private TextBox tbLogo = null!;
        private Button btnSave = null!;
        private Button btnCancel = null!;
        private Label l1 = null!, l2 = null!, l3 = null!, l4 = null!, l5 = null!, l6 = null!, l7 = null!, l8 = null!, l9 = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();

            tbName = new TextBox();
            cbType = new ComboBox();
            numRating = new NumericUpDown();
            tbAddress = new TextBox();
            tbINN = new TextBox();
            tbHead = new TextBox();
            tbPhone = new TextBox();
            tbEmail = new TextBox();
            tbLogo = new TextBox();
            btnSave = new Button();
            btnCancel = new Button();
            l1 = new Label();
            l2 = new Label();
            l3 = new Label();
            l4 = new Label();
            l5 = new Label();
            l6 = new Label();
            l7 = new Label();
            l8 = new Label();
            l9 = new Label();

            SuspendLayout();

            // l1 - Наименование
            l1.AutoSize = true;
            l1.Location = new System.Drawing.Point(12, 12);
            l1.Text = "Наименование*:";
            tbName.Location = new System.Drawing.Point(150, 10);
            tbName.Size = new System.Drawing.Size(260, 23);

            // l2 - Тип
            l2.AutoSize = true;
            l2.Location = new System.Drawing.Point(12, 40);
            l2.Text = "Тип:";
            cbType.Location = new System.Drawing.Point(150, 38);
            cbType.Size = new System.Drawing.Size(140, 23);

            // l3 - Рейтинг
            l3.AutoSize = true;
            l3.Location = new System.Drawing.Point(12, 68);
            l3.Text = "Рейтинг:";
            numRating.Location = new System.Drawing.Point(150, 66);
            numRating.DecimalPlaces = 1;
            numRating.Maximum = 10;
            numRating.Size = new System.Drawing.Size(80, 23);

            // l4 - Юр. адрес
            l4.AutoSize = true;
            l4.Location = new System.Drawing.Point(12, 96);
            l4.Text = "Юр. адрес:";
            tbAddress.Location = new System.Drawing.Point(150, 94);
            tbAddress.Size = new System.Drawing.Size(260, 23);

            // l5 - ИНН
            l5.AutoSize = true;
            l5.Location = new System.Drawing.Point(12, 124);
            l5.Text = "ИНН:";
            tbINN.Location = new System.Drawing.Point(150, 122);
            tbINN.Size = new System.Drawing.Size(160, 23);

            // l6 - ФИО руководителя
            l6.AutoSize = true;
            l6.Location = new System.Drawing.Point(12, 152);
            l6.Text = "ФИО руководителя:";
            tbHead.Location = new System.Drawing.Point(150, 150);
            tbHead.Size = new System.Drawing.Size(260, 23);

            // l7 - Телефон
            l7.AutoSize = true;
            l7.Location = new System.Drawing.Point(12, 180);
            l7.Text = "Телефон:";
            tbPhone.Location = new System.Drawing.Point(150, 178);
            tbPhone.Size = new System.Drawing.Size(160, 23);

            // l8 - Email
            l8.AutoSize = true;
            l8.Location = new System.Drawing.Point(12, 208);
            l8.Text = "Email:";
            tbEmail.Location = new System.Drawing.Point(150, 206);
            tbEmail.Size = new System.Drawing.Size(200, 23);

            // l9 - Логотип
            l9.AutoSize = true;
            l9.Location = new System.Drawing.Point(12, 236);
            l9.Text = "Логотип (путь/URL):";
            tbLogo.Location = new System.Drawing.Point(150, 234);
            tbLogo.Size = new System.Drawing.Size(260, 23);

            // Кнопки
            btnSave.Location = new System.Drawing.Point(150, 274);
            btnSave.Size = new System.Drawing.Size(100, 30);
            btnSave.Text = "Сохранить";
            btnSave.Click += new System.EventHandler(btnSave_Click);

            btnCancel.Location = new System.Drawing.Point(260, 274);
            btnCancel.Size = new System.Drawing.Size(100, 30);
            btnCancel.Text = "Отмена";
            btnCancel.Click += new System.EventHandler(btnCancel_Click);

            // Форма
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(440, 320);
            Controls.AddRange(new System.Windows.Forms.Control[] {
                l1,tbName, l2,cbType, l3,numRating, l4,tbAddress, l5,tbINN,
                l6,tbHead, l7,tbPhone, l8,tbEmail, l9,tbLogo, btnSave, btnCancel
            });
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "Партнёр";
            Load += new System.EventHandler(PartnerEditForm_Load);

            ResumeLayout(false);
            PerformLayout();
        }
    }
}
