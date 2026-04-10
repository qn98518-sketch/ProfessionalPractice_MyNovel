namespace MyNovelProject
{
    partial class RegisterForm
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            button2 = new Button();
            btnRegister = new Button();
            txtUsername = new TextBox();
            txtPassword = new TextBox();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            pbAvatar = new PictureBox();
            btnChoose = new Button();
            ((System.ComponentModel.ISupportInitialize)pbAvatar).BeginInit();
            SuspendLayout();
            // 
            // button2
            // 
            button2.Location = new Point(474, 349);
            button2.Name = "button2";
            button2.Size = new Size(94, 29);
            button2.TabIndex = 22;
            button2.Text = "Back";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // btnRegister
            // 
            btnRegister.Location = new Point(310, 349);
            btnRegister.Name = "btnRegister";
            btnRegister.Size = new Size(94, 29);
            btnRegister.TabIndex = 21;
            btnRegister.Text = "Register";
            btnRegister.UseVisualStyleBackColor = true;
            btnRegister.Click += btnRegister_Click;
            // 
            // txtUsername
            // 
            txtUsername.Location = new Point(237, 157);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(331, 27);
            txtUsername.TabIndex = 20;
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(237, 217);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(331, 27);
            txtPassword.TabIndex = 19;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(135, 220);
            label3.Name = "label3";
            label3.Size = new Size(70, 20);
            label3.TabIndex = 18;
            label3.Text = "Password";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(135, 160);
            label2.Name = "label2";
            label2.Size = new Size(75, 20);
            label2.TabIndex = 17;
            label2.Text = "Username";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(310, 48);
            label1.Name = "label1";
            label1.Size = new Size(287, 54);
            label1.TabIndex = 16;
            label1.Text = "Register Form";
            // 
            // pbAvatar
            // 
            pbAvatar.Location = new Point(637, 100);
            pbAvatar.Name = "pbAvatar";
            pbAvatar.Size = new Size(205, 221);
            pbAvatar.SizeMode = PictureBoxSizeMode.StretchImage;
            pbAvatar.TabIndex = 23;
            pbAvatar.TabStop = false;
            // 
            // btnChoose
            // 
            btnChoose.Location = new Point(695, 349);
            btnChoose.Name = "btnChoose";
            btnChoose.Size = new Size(94, 29);
            btnChoose.TabIndex = 24;
            btnChoose.Text = "Choose";
            btnChoose.UseVisualStyleBackColor = true;
            btnChoose.Click += btnChoose_Click;
            // 
            // RegisterForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(885, 400);
            Controls.Add(btnChoose);
            Controls.Add(pbAvatar);
            Controls.Add(button2);
            Controls.Add(btnRegister);
            Controls.Add(txtUsername);
            Controls.Add(txtPassword);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "RegisterForm";
            Text = "RegisterForm";
            FormClosing += RegisterForm_FormClosing;
            ((System.ComponentModel.ISupportInitialize)pbAvatar).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button2;
        private Button btnRegister;
        private TextBox txtUsername;
        private TextBox txtPassword;
        private Label label3;
        private Label label2;
        private Label label1;
        private PictureBox pbAvatar;
        private Button btnChoose;
    }
}