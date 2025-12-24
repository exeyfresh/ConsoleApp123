namespace ConsoleApp99
{
    partial class AuthForm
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
            loginBox = new TextBox();
            passwordBox = new TextBox();
            roleBox1 = new ComboBox();
            authButton = new Button();
            errorBox = new Label();
            label1 = new Label();
            SuspendLayout();
            // 
            // loginBox
            // 
            loginBox.Location = new Point(143, 101);
            loginBox.Name = "loginBox";
            loginBox.PlaceholderText = "Логин";
            loginBox.Size = new Size(200, 30);
            loginBox.TabIndex = 1;
            // 
            // passwordBox
            // 
            passwordBox.Location = new Point(143, 159);
            passwordBox.Name = "passwordBox";
            passwordBox.PlaceholderText = "Пароль";
            passwordBox.Size = new Size(200, 30);
            passwordBox.TabIndex = 3;
            // 
            // roleBox
            // 
            roleBox1.FormattingEnabled = true;
            roleBox1.Location = new Point(143, 222);
            roleBox1.Name = "roleBox";
            roleBox1.Size = new Size(200, 31);
            roleBox1.TabIndex = 5;
            // 
            // authButton
            // 
            authButton.Location = new Point(143, 398);
            authButton.Name = "authButton";
            authButton.Size = new Size(200, 51);
            authButton.TabIndex = 6;
            authButton.Text = "Войти";
            authButton.UseVisualStyleBackColor = true;
            authButton.Click += authButton_Click;
            // 
            // errorBox
            // 
            errorBox.Location = new Point(120, 371);
            errorBox.Name = "errorBox";
            errorBox.Size = new Size(374, 24);
            errorBox.TabIndex = 7;
            errorBox.Text = "label4";

            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(178, 65);
            label1.Name = "label1";
            label1.Size = new Size(127, 23);
            label1.TabIndex = 8;
            label1.Text = "Авторизация";
            // 
            // AuthForm
            // 
            AutoScaleDimensions = new SizeF(11F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(484, 461);
            Controls.Add(label1);
            Controls.Add(errorBox);
            Controls.Add(authButton);
            Controls.Add(roleBox1);
            Controls.Add(passwordBox);
            Controls.Add(loginBox);
            Font = new Font("Arial", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(4);
            MaximizeBox = false;
            MinimizeBox = false;
            MinimumSize = new Size(500, 500);
            Name = "AuthForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Авторизация";

            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private TextBox loginBox;
        private TextBox passwordBox;
        private ComboBox roleBox1;
        private Button authButton;
        private Label errorBox;
        private Label label1;
    }
}
