namespace MyNovelProject
{
    partial class MyNovelStudio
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
            label1 = new Label();
            btnDelete = new Button();
            btnLogout = new Button();
            btnChoose = new Button();
            btnLock = new Button();
            btnUpdate = new Button();
            pbCover = new PictureBox();
            label7 = new Label();
            label6 = new Label();
            txtName = new TextBox();
            label5 = new Label();
            txtId = new TextBox();
            cmbStatus = new ComboBox();
            cmbGenre = new ComboBox();
            label2 = new Label();
            label3 = new Label();
            txtPart = new TextBox();
            dtgData = new DataGridView();
            rtxtContent = new RichTextBox();
            button1 = new Button();
            ((System.ComponentModel.ISupportInitialize)pbCover).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dtgData).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(12, 36);
            label1.Name = "label1";
            label1.Size = new Size(326, 54);
            label1.TabIndex = 25;
            label1.Text = "MyNovel Studio";
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(577, 81);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(94, 29);
            btnDelete.TabIndex = 66;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnLogout
            // 
            btnLogout.Location = new Point(407, 81);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(94, 29);
            btnLogout.TabIndex = 65;
            btnLogout.Text = "Clear";
            btnLogout.UseVisualStyleBackColor = true;
            btnLogout.Click += btnLogout_Click;
            // 
            // btnChoose
            // 
            btnChoose.Location = new Point(126, 436);
            btnChoose.Name = "btnChoose";
            btnChoose.Size = new Size(94, 29);
            btnChoose.TabIndex = 64;
            btnChoose.Text = "Choose";
            btnChoose.UseVisualStyleBackColor = true;
            btnChoose.Click += btnChoose_Click;
            // 
            // btnLock
            // 
            btnLock.Location = new Point(577, 21);
            btnLock.Name = "btnLock";
            btnLock.Size = new Size(94, 29);
            btnLock.TabIndex = 63;
            btnLock.Text = "Create";
            btnLock.UseVisualStyleBackColor = true;
            btnLock.Click += btnLock_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(407, 21);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(94, 29);
            btnUpdate.TabIndex = 62;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // pbCover
            // 
            pbCover.Location = new Point(67, 149);
            pbCover.Name = "pbCover";
            pbCover.Size = new Size(216, 263);
            pbCover.SizeMode = PictureBoxSizeMode.StretchImage;
            pbCover.TabIndex = 61;
            pbCover.TabStop = false;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(312, 262);
            label7.Name = "label7";
            label7.Size = new Size(90, 20);
            label7.TabIndex = 60;
            label7.Text = "Novel status";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(312, 205);
            label6.Name = "label6";
            label6.Size = new Size(89, 20);
            label6.TabIndex = 58;
            label6.Text = "Novel name";
            // 
            // txtName
            // 
            txtName.Location = new Point(407, 202);
            txtName.Name = "txtName";
            txtName.Size = new Size(264, 27);
            txtName.TabIndex = 57;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(312, 152);
            label5.Name = "label5";
            label5.Size = new Size(24, 20);
            label5.TabIndex = 56;
            label5.Text = "ID";
            // 
            // txtId
            // 
            txtId.Location = new Point(407, 149);
            txtId.Name = "txtId";
            txtId.Size = new Size(264, 27);
            txtId.TabIndex = 55;
            // 
            // cmbStatus
            // 
            cmbStatus.FormattingEnabled = true;
            cmbStatus.Location = new Point(407, 259);
            cmbStatus.Name = "cmbStatus";
            cmbStatus.Size = new Size(264, 28);
            cmbStatus.TabIndex = 67;
            // 
            // cmbGenre
            // 
            cmbGenre.FormattingEnabled = true;
            cmbGenre.Location = new Point(407, 314);
            cmbGenre.Name = "cmbGenre";
            cmbGenre.Size = new Size(264, 28);
            cmbGenre.TabIndex = 69;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(312, 317);
            label2.Name = "label2";
            label2.Size = new Size(90, 20);
            label2.TabIndex = 68;
            label2.Text = "Novel genre";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(312, 368);
            label3.Name = "label3";
            label3.Size = new Size(34, 20);
            label3.TabIndex = 71;
            label3.Text = "Part";
            // 
            // txtPart
            // 
            txtPart.Location = new Point(407, 365);
            txtPart.Name = "txtPart";
            txtPart.Size = new Size(264, 27);
            txtPart.TabIndex = 70;
            txtPart.TextChanged += txtPart_TextChanged;
            // 
            // dtgData
            // 
            dtgData.AllowUserToAddRows = false;
            dtgData.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dtgData.Location = new Point(781, 427);
            dtgData.Name = "dtgData";
            dtgData.ReadOnly = true;
            dtgData.RowHeadersWidth = 51;
            dtgData.Size = new Size(609, 188);
            dtgData.TabIndex = 72;
            dtgData.CellClick += dtgData_CellClick;
            // 
            // rtxtContent
            // 
            rtxtContent.Location = new Point(781, 21);
            rtxtContent.Name = "rtxtContent";
            rtxtContent.Size = new Size(609, 367);
            rtxtContent.TabIndex = 73;
            rtxtContent.Text = "";
            // 
            // button1
            // 
            button1.Location = new Point(126, 586);
            button1.Name = "button1";
            button1.Size = new Size(94, 29);
            button1.TabIndex = 74;
            button1.Text = "Return";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // MyNovelStudio
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1402, 627);
            Controls.Add(button1);
            Controls.Add(rtxtContent);
            Controls.Add(dtgData);
            Controls.Add(label3);
            Controls.Add(txtPart);
            Controls.Add(cmbGenre);
            Controls.Add(label2);
            Controls.Add(cmbStatus);
            Controls.Add(btnDelete);
            Controls.Add(btnLogout);
            Controls.Add(btnChoose);
            Controls.Add(btnLock);
            Controls.Add(btnUpdate);
            Controls.Add(pbCover);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(txtName);
            Controls.Add(label5);
            Controls.Add(txtId);
            Controls.Add(label1);
            Name = "MyNovelStudio";
            Text = "MyNovelStudio";
            FormClosing += MyNovelStudio_FormClosing;
            Load += MyNovelStudio_Load;
            ((System.ComponentModel.ISupportInitialize)pbCover).EndInit();
            ((System.ComponentModel.ISupportInitialize)dtgData).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button btnDelete;
        private Button btnLogout;
        private Button btnChoose;
        private Button btnLock;
        private Button btnUpdate;
        private PictureBox pbCover;
        private Label label7;
        private Label label6;
        private TextBox txtName;
        private Label label5;
        private TextBox txtId;
        private ComboBox cmbStatus;
        private ComboBox cmbGenre;
        private Label label2;
        private Label label3;
        private TextBox txtPart;
        private DataGridView dtgData;
        private RichTextBox rtxtContent;
        private Button button1;
    }
}