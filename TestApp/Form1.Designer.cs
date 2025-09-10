namespace TestApp
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            loginWidget1 = new LoginControlLibrary.LoginWidget();
            label1 = new Label();
            SuspendLayout();
            // 
            // loginWidget1
            // 
            loginWidget1.Location = new Point(122, 126);
            loginWidget1.Name = "loginWidget1";
            loginWidget1.Size = new Size(542, 233);
            loginWidget1.TabIndex = 0;
            loginWidget1.OnLoginSuccess += loginWidget1_OnLoginSuccess;
            loginWidget1.OnCancel += loginWidget1_OnCancel;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label1.Location = new Point(168, 93);
            label1.Name = "label1";
            label1.Size = new Size(468, 30);
            label1.TabIndex = 1;
            label1.Text = "Вход в службу безопасности зеленого банка";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label1);
            Controls.Add(loginWidget1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private LoginControlLibrary.LoginWidget loginWidget1;
        private Label label1;
    }
}
