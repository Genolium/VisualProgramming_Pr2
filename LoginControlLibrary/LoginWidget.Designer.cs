namespace LoginControlLibrary
{
    partial class LoginWidget
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            labelLogin = new Label();
            labelPassword = new Label();
            txtLogin = new TextBox();
            txtPassword = new TextBox();
            chkShowPassword = new CheckBox();
            btnOk = new Button();
            btnCancel = new Button();
            SuspendLayout();
            // 
            // labelLogin
            // 
            labelLogin.AutoSize = true;
            labelLogin.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            labelLogin.Location = new Point(31, 32);
            labelLogin.Name = "labelLogin";
            labelLogin.Size = new Size(70, 25);
            labelLogin.TabIndex = 0;
            labelLogin.Text = "Логин:";
            // 
            // labelPassword
            // 
            labelPassword.AutoSize = true;
            labelPassword.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            labelPassword.Location = new Point(31, 81);
            labelPassword.Name = "labelPassword";
            labelPassword.Size = new Size(84, 25);
            labelPassword.TabIndex = 1;
            labelPassword.Text = "Пароль:";
            // 
            // txtLogin
            // 
            txtLogin.Location = new Point(159, 29);
            txtLogin.Name = "txtLogin";
            txtLogin.Size = new Size(362, 31);
            txtLogin.TabIndex = 2;
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(159, 78);
            txtPassword.Name = "txtPassword";
            txtPassword.PasswordChar = '*';
            txtPassword.Size = new Size(362, 31);
            txtPassword.TabIndex = 3;
            // 
            // chkShowPassword
            // 
            chkShowPassword.AutoSize = true;
            chkShowPassword.Location = new Point(159, 115);
            chkShowPassword.Name = "chkShowPassword";
            chkShowPassword.Size = new Size(177, 29);
            chkShowPassword.TabIndex = 4;
            chkShowPassword.Text = "Показать пароль";
            chkShowPassword.UseVisualStyleBackColor = true;
            chkShowPassword.CheckedChanged += chkShowPassword_CheckedChanged;
            // 
            // btnOk
            // 
            btnOk.BackColor = Color.MediumSeaGreen;
            btnOk.ForeColor = SystemColors.ControlLightLight;
            btnOk.Location = new Point(31, 165);
            btnOk.Name = "btnOk";
            btnOk.Size = new Size(198, 34);
            btnOk.TabIndex = 5;
            btnOk.Text = "Ввод";
            btnOk.UseVisualStyleBackColor = false;
            btnOk.Click += btnOk_Click;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.IndianRed;
            btnCancel.Location = new Point(323, 165);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(198, 34);
            btnCancel.TabIndex = 6;
            btnCancel.Text = "Отмена";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // LoginWidget
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(btnCancel);
            Controls.Add(btnOk);
            Controls.Add(chkShowPassword);
            Controls.Add(txtPassword);
            Controls.Add(txtLogin);
            Controls.Add(labelPassword);
            Controls.Add(labelLogin);
            Name = "LoginWidget";
            Size = new Size(566, 227);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelLogin;
        private Label labelPassword;
        private TextBox txtLogin;
        private TextBox txtPassword;
        private CheckBox chkShowPassword;
        private Button btnOk;
        private Button btnCancel;
    }
}
