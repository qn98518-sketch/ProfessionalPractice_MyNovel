namespace MyNovelProject
{
    partial class ReadForm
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
            rtxtRead = new RichTextBox();
            btnReturn = new Button();
            SuspendLayout();
            // 
            // rtxtRead
            // 
            rtxtRead.Location = new Point(12, 12);
            rtxtRead.Name = "rtxtRead";
            rtxtRead.Size = new Size(1342, 581);
            rtxtRead.TabIndex = 1;
            rtxtRead.Text = "";
            // 
            // btnReturn
            // 
            btnReturn.Location = new Point(623, 618);
            btnReturn.Name = "btnReturn";
            btnReturn.Size = new Size(94, 29);
            btnReturn.TabIndex = 59;
            btnReturn.Text = "Return";
            btnReturn.UseVisualStyleBackColor = true;
            btnReturn.Click += btnReturn_Click;
            // 
            // ReadForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1366, 659);
            Controls.Add(btnReturn);
            Controls.Add(rtxtRead);
            Name = "ReadForm";
            Text = "ReadForm";
            FormClosing += ReadForm_FormClosing;
            Load += ReadForm_Load;
            ResumeLayout(false);
        }

        #endregion

        private RichTextBox rtxtRead;
        private Button btnReturn;
    }
}