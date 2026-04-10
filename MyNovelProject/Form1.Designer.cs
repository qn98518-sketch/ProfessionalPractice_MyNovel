namespace MyNovelProject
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
            flpNovel = new FlowLayoutPanel();
            btnBack = new Button();
            btnNext = new Button();
            label1 = new Label();
            lblPage = new Label();
            cmbSort = new ComboBox();
            label2 = new Label();
            label3 = new Label();
            txtSearch = new TextBox();
            btnConfirm = new Button();
            btnUndo = new Button();
            button1 = new Button();
            label5 = new Label();
            button2 = new Button();
            label4 = new Label();
            pictureBox1 = new PictureBox();
            cmbStatus = new ComboBox();
            cmbGenre = new ComboBox();
            btnBackSearch = new Button();
            btnNextSearch = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // flpNovel
            // 
            flpNovel.Location = new Point(12, 122);
            flpNovel.Name = "flpNovel";
            flpNovel.Size = new Size(639, 599);
            flpNovel.TabIndex = 0;
            // 
            // btnBack
            // 
            btnBack.Location = new Point(65, 741);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(94, 29);
            btnBack.TabIndex = 1;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click;
            // 
            // btnNext
            // 
            btnNext.Location = new Point(512, 746);
            btnNext.Name = "btnNext";
            btnNext.Size = new Size(94, 29);
            btnNext.TabIndex = 2;
            btnNext.Text = "Next";
            btnNext.UseVisualStyleBackColor = true;
            btnNext.Click += btnNext_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(306, 25);
            label1.Name = "label1";
            label1.Size = new Size(433, 54);
            label1.TabIndex = 3;
            label1.Text = "Welcome To MyNovel";
            label1.Click += label1_Click;
            // 
            // lblPage
            // 
            lblPage.AutoSize = true;
            lblPage.Location = new Point(306, 750);
            lblPage.Name = "lblPage";
            lblPage.Size = new Size(41, 20);
            lblPage.TabIndex = 4;
            lblPage.Text = "Page";
            // 
            // cmbSort
            // 
            cmbSort.FormattingEnabled = true;
            cmbSort.Location = new Point(759, 119);
            cmbSort.Name = "cmbSort";
            cmbSort.Size = new Size(301, 28);
            cmbSort.TabIndex = 5;
            cmbSort.SelectedIndexChanged += cmbSort_SelectedIndexChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(683, 122);
            label2.Name = "label2";
            label2.Size = new Size(56, 20);
            label2.TabIndex = 6;
            label2.Text = "Sort by";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(686, 182);
            label3.Name = "label3";
            label3.Size = new Size(53, 20);
            label3.TabIndex = 7;
            label3.Text = "Search";
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(759, 182);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(301, 27);
            txtSearch.TabIndex = 8;
            // 
            // btnConfirm
            // 
            btnConfirm.Location = new Point(759, 243);
            btnConfirm.Name = "btnConfirm";
            btnConfirm.Size = new Size(94, 29);
            btnConfirm.TabIndex = 9;
            btnConfirm.Text = "Confirm";
            btnConfirm.UseVisualStyleBackColor = true;
            btnConfirm.Click += btnConfirm_Click;
            // 
            // btnUndo
            // 
            btnUndo.Location = new Point(966, 243);
            btnUndo.Name = "btnUndo";
            btnUndo.Size = new Size(94, 29);
            btnUndo.TabIndex = 10;
            btnUndo.Text = "Undo";
            btnUndo.UseVisualStyleBackColor = true;
            btnUndo.Click += btnUndo_Click;
            // 
            // button1
            // 
            button1.Location = new Point(759, 746);
            button1.Name = "button1";
            button1.Size = new Size(94, 29);
            button1.TabIndex = 12;
            button1.Text = "Login";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(899, 750);
            label5.Name = "label5";
            label5.Size = new Size(23, 20);
            label5.TabIndex = 13;
            label5.Text = "or";
            // 
            // button2
            // 
            button2.Location = new Point(966, 746);
            button2.Name = "button2";
            button2.Size = new Size(94, 29);
            button2.TabIndex = 14;
            button2.Text = "Register";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(879, 311);
            label4.Name = "label4";
            label4.Size = new Size(58, 20);
            label4.TabIndex = 15;
            label4.Text = "Donate";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources._584726204_846349734975133_6656536925335967202_n;
            pictureBox1.Location = new Point(759, 352);
            pictureBox1.Margin = new Padding(1);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(301, 369);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 16;
            pictureBox1.TabStop = false;
            // 
            // cmbStatus
            // 
            cmbStatus.FormattingEnabled = true;
            cmbStatus.Location = new Point(759, 182);
            cmbStatus.Name = "cmbStatus";
            cmbStatus.Size = new Size(301, 28);
            cmbStatus.TabIndex = 17;
            // 
            // cmbGenre
            // 
            cmbGenre.FormattingEnabled = true;
            cmbGenre.Location = new Point(759, 182);
            cmbGenre.Name = "cmbGenre";
            cmbGenre.Size = new Size(301, 28);
            cmbGenre.TabIndex = 18;
            // 
            // btnBackSearch
            // 
            btnBackSearch.Location = new Point(65, 741);
            btnBackSearch.Name = "btnBackSearch";
            btnBackSearch.Size = new Size(94, 29);
            btnBackSearch.TabIndex = 19;
            btnBackSearch.Text = "Back";
            btnBackSearch.UseVisualStyleBackColor = true;
            btnBackSearch.Click += btnBackSearch_Click;
            // 
            // btnNextSearch
            // 
            btnNextSearch.Location = new Point(512, 746);
            btnNextSearch.Name = "btnNextSearch";
            btnNextSearch.Size = new Size(94, 29);
            btnNextSearch.TabIndex = 20;
            btnNextSearch.Text = "Next";
            btnNextSearch.UseVisualStyleBackColor = true;
            btnNextSearch.Click += btnNextSearch_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1095, 801);
            Controls.Add(btnNextSearch);
            Controls.Add(btnBackSearch);
            Controls.Add(cmbGenre);
            Controls.Add(cmbStatus);
            Controls.Add(pictureBox1);
            Controls.Add(label4);
            Controls.Add(button2);
            Controls.Add(label5);
            Controls.Add(button1);
            Controls.Add(btnUndo);
            Controls.Add(btnConfirm);
            Controls.Add(txtSearch);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(cmbSort);
            Controls.Add(lblPage);
            Controls.Add(label1);
            Controls.Add(btnNext);
            Controls.Add(btnBack);
            Controls.Add(flpNovel);
            Name = "Form1";
            Text = "Form1";
            FormClosing += Form1_FormClosing;
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private FlowLayoutPanel flpNovel;
        private Button btnBack;
        private Button btnNext;
        private Label label1;
        private Label lblPage;
        private ComboBox cmbSort;
        private Label label2;
        private Label label3;
        private TextBox txtSearch;
        private Button btnConfirm;
        private Button btnUndo;
        private Button button1;
        private Label label5;
        private Button button2;
        private Label label4;
        private PictureBox pictureBox1;
        private ComboBox cmbStatus;
        private ComboBox cmbGenre;
        private Button btnBackSearch;
        private Button btnNextSearch;
    }
}
