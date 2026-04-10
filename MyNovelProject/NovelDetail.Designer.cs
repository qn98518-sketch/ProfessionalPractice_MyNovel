namespace MyNovelProject
{
    partial class NovelDetail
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
            pbAvatar = new PictureBox();
            lblName = new Label();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            btnRead = new Button();
            btnReturn = new Button();
            lblStatus = new Label();
            lblGerne = new Label();
            lblPart = new Label();
            lblAuthor = new Label();
            lblCreatedAt = new Label();
            ((System.ComponentModel.ISupportInitialize)pbAvatar).BeginInit();
            SuspendLayout();
            // 
            // pbAvatar
            // 
            pbAvatar.Location = new Point(91, 45);
            pbAvatar.Name = "pbAvatar";
            pbAvatar.Size = new Size(216, 263);
            pbAvatar.SizeMode = PictureBoxSizeMode.StretchImage;
            pbAvatar.TabIndex = 50;
            pbAvatar.TabStop = false;
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblName.Location = new Point(51, 343);
            lblName.Name = "lblName";
            lblName.Size = new Size(303, 38);
            lblName.TabIndex = 51;
            lblName.Text = "Welcome To MyNovel";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(30, 422);
            label1.Name = "label1";
            label1.Size = new Size(52, 20);
            label1.TabIndex = 52;
            label1.Text = "Status:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(30, 471);
            label2.Name = "label2";
            label2.Size = new Size(51, 20);
            label2.TabIndex = 53;
            label2.Text = "Genre:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(30, 526);
            label3.Name = "label3";
            label3.Size = new Size(37, 20);
            label3.TabIndex = 54;
            label3.Text = "Part:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(30, 579);
            label4.Name = "label4";
            label4.Size = new Size(57, 20);
            label4.TabIndex = 55;
            label4.Text = "Author:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(30, 636);
            label5.Name = "label5";
            label5.Size = new Size(81, 20);
            label5.TabIndex = 56;
            label5.Text = "Created at:";
            // 
            // btnRead
            // 
            btnRead.Location = new Point(91, 713);
            btnRead.Name = "btnRead";
            btnRead.Size = new Size(94, 29);
            btnRead.TabIndex = 57;
            btnRead.Text = "Read";
            btnRead.UseVisualStyleBackColor = true;
            btnRead.Click += btnRead_Click;
            // 
            // btnReturn
            // 
            btnReturn.Location = new Point(213, 713);
            btnReturn.Name = "btnReturn";
            btnReturn.Size = new Size(94, 29);
            btnReturn.TabIndex = 58;
            btnReturn.Text = "Return";
            btnReturn.UseVisualStyleBackColor = true;
            btnReturn.Click += btnReturn_Click;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(135, 422);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(50, 20);
            lblStatus.TabIndex = 59;
            lblStatus.Text = "label6";
            // 
            // lblGerne
            // 
            lblGerne.AutoSize = true;
            lblGerne.Location = new Point(135, 471);
            lblGerne.Name = "lblGerne";
            lblGerne.Size = new Size(50, 20);
            lblGerne.TabIndex = 60;
            lblGerne.Text = "label7";
            // 
            // lblPart
            // 
            lblPart.AutoSize = true;
            lblPart.Location = new Point(135, 526);
            lblPart.Name = "lblPart";
            lblPart.Size = new Size(50, 20);
            lblPart.TabIndex = 61;
            lblPart.Text = "label8";
            // 
            // lblAuthor
            // 
            lblAuthor.AutoSize = true;
            lblAuthor.Location = new Point(135, 579);
            lblAuthor.Name = "lblAuthor";
            lblAuthor.Size = new Size(50, 20);
            lblAuthor.TabIndex = 62;
            lblAuthor.Text = "label9";
            // 
            // lblCreatedAt
            // 
            lblCreatedAt.AutoSize = true;
            lblCreatedAt.Location = new Point(127, 636);
            lblCreatedAt.Name = "lblCreatedAt";
            lblCreatedAt.Size = new Size(58, 20);
            lblCreatedAt.TabIndex = 63;
            lblCreatedAt.Text = "label10";
            // 
            // NovelDetail
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(402, 777);
            Controls.Add(lblCreatedAt);
            Controls.Add(lblAuthor);
            Controls.Add(lblPart);
            Controls.Add(lblGerne);
            Controls.Add(lblStatus);
            Controls.Add(btnReturn);
            Controls.Add(btnRead);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(lblName);
            Controls.Add(pbAvatar);
            Name = "NovelDetail";
            Text = "NovelDetail";
            FormClosing += NovelDetail_FormClosing;
            Load += NovelDetail_Load;
            ((System.ComponentModel.ISupportInitialize)pbAvatar).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pbAvatar;
        private Label lblName;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Button btnRead;
        private Button btnReturn;
        private Label lblStatus;
        private Label lblGerne;
        private Label lblPart;
        private Label lblAuthor;
        private Label lblCreatedAt;
    }
}