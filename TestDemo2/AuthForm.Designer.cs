namespace TestDemo2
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
            LoginLabel = new Label();
            LoginBox = new TextBox();
            PwdBox = new TextBox();
            PwdLabel = new Label();
            AuthUser = new Button();
            pictureBox1 = new PictureBox();
            AuthGuest = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // LoginLabel
            // 
            LoginLabel.AutoSize = true;
            LoginLabel.Location = new Point(198, 201);
            LoginLabel.Margin = new Padding(4, 0, 4, 0);
            LoginLabel.Name = "LoginLabel";
            LoginLabel.Size = new Size(61, 21);
            LoginLabel.TabIndex = 0;
            LoginLabel.Text = "Логин";
            // 
            // LoginBox
            // 
            LoginBox.Location = new Point(198, 226);
            LoginBox.Margin = new Padding(4);
            LoginBox.Name = "LoginBox";
            LoginBox.Size = new Size(377, 29);
            LoginBox.TabIndex = 1;
            // 
            // PwdBox
            // 
            PwdBox.Location = new Point(198, 291);
            PwdBox.Margin = new Padding(4);
            PwdBox.Name = "PwdBox";
            PwdBox.Size = new Size(377, 29);
            PwdBox.TabIndex = 3;
            // 
            // PwdLabel
            // 
            PwdLabel.AutoSize = true;
            PwdLabel.Location = new Point(198, 266);
            PwdLabel.Margin = new Padding(4, 0, 4, 0);
            PwdLabel.Name = "PwdLabel";
            PwdLabel.Size = new Size(69, 21);
            PwdLabel.TabIndex = 2;
            PwdLabel.Text = "Пароль";
            // 
            // AuthUser
            // 
            AuthUser.Location = new Point(340, 327);
            AuthUser.Name = "AuthUser";
            AuthUser.Size = new Size(75, 31);
            AuthUser.TabIndex = 4;
            AuthUser.Text = "Войти";
            AuthUser.UseVisualStyleBackColor = true;
            AuthUser.Click += AuthUser_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.Icon1;
            pictureBox1.Location = new Point(12, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(169, 153);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 5;
            pictureBox1.TabStop = false;
            // 
            // AuthGuest
            // 
            AuthGuest.Location = new Point(297, 364);
            AuthGuest.Name = "AuthGuest";
            AuthGuest.Size = new Size(161, 31);
            AuthGuest.TabIndex = 6;
            AuthGuest.Text = "Войти как гость";
            AuthGuest.UseVisualStyleBackColor = true;
            AuthGuest.Click += AuthGuest_Click;
            // 
            // AuthForm
            // 
            AutoScaleDimensions = new SizeF(10F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(787, 465);
            Controls.Add(AuthGuest);
            Controls.Add(pictureBox1);
            Controls.Add(AuthUser);
            Controls.Add(PwdBox);
            Controls.Add(PwdLabel);
            Controls.Add(LoginBox);
            Controls.Add(LoginLabel);
            Font = new Font("Times New Roman", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            Margin = new Padding(4);
            Name = "AuthForm";
            Text = "Form1";
            Load += AuthForm_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label LoginLabel;
        private TextBox LoginBox;
        private TextBox PwdBox;
        private Label PwdLabel;
        private Button AuthUser;
        private PictureBox pictureBox1;
        private Button AuthGuest;
    }
}
