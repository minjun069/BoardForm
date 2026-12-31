namespace BoardFormsApp
{
    partial class WriteForm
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
            this.button_submit = new System.Windows.Forms.Button();
            this.label_header_write = new System.Windows.Forms.Label();
            this.label_content = new System.Windows.Forms.Label();
            this.textBox_content = new System.Windows.Forms.TextBox();
            this.label_writer = new System.Windows.Forms.Label();
            this.textBox_writer = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // button_submit
            // 
            this.button_submit.Location = new System.Drawing.Point(198, 194);
            this.button_submit.Name = "button_submit";
            this.button_submit.Size = new System.Drawing.Size(84, 25);
            this.button_submit.TabIndex = 2;
            this.button_submit.Text = "등록";
            this.button_submit.UseVisualStyleBackColor = true;
            this.button_submit.Click += new System.EventHandler(this.button_submit_Click);
            // 
            // label_header_write
            // 
            this.label_header_write.AutoSize = true;
            this.label_header_write.Font = new System.Drawing.Font("굴림", 12F, System.Drawing.FontStyle.Bold);
            this.label_header_write.Location = new System.Drawing.Point(27, 19);
            this.label_header_write.Name = "label_header_write";
            this.label_header_write.Size = new System.Drawing.Size(132, 16);
            this.label_header_write.TabIndex = 3;
            this.label_header_write.Text = "게시글 작성하기";
            // 
            // label_content
            // 
            this.label_content.AutoSize = true;
            this.label_content.Location = new System.Drawing.Point(30, 118);
            this.label_content.Name = "label_content";
            this.label_content.Size = new System.Drawing.Size(17, 12);
            this.label_content.TabIndex = 9;
            this.label_content.Text = "글";
            // 
            // textBox_content
            // 
            this.textBox_content.Location = new System.Drawing.Point(30, 133);
            this.textBox_content.MaxLength = 100;
            this.textBox_content.Multiline = true;
            this.textBox_content.Name = "textBox_content";
            this.textBox_content.Size = new System.Drawing.Size(252, 46);
            this.textBox_content.TabIndex = 8;
            // 
            // label_writer
            // 
            this.label_writer.AutoSize = true;
            this.label_writer.Location = new System.Drawing.Point(30, 66);
            this.label_writer.Name = "label_writer";
            this.label_writer.Size = new System.Drawing.Size(41, 12);
            this.label_writer.TabIndex = 7;
            this.label_writer.Text = "작성자";
            // 
            // textBox_writer
            // 
            this.textBox_writer.Location = new System.Drawing.Point(30, 84);
            this.textBox_writer.MaxLength = 30;
            this.textBox_writer.Name = "textBox_writer";
            this.textBox_writer.Size = new System.Drawing.Size(73, 21);
            this.textBox_writer.TabIndex = 6;
            // 
            // WriteForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(310, 233);
            this.Controls.Add(this.label_content);
            this.Controls.Add(this.textBox_content);
            this.Controls.Add(this.label_writer);
            this.Controls.Add(this.textBox_writer);
            this.Controls.Add(this.label_header_write);
            this.Controls.Add(this.button_submit);
            this.Name = "WriteForm";
            this.Text = "글 작성";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button button_submit;
        private System.Windows.Forms.Label label_header_write;
        private System.Windows.Forms.Label label_content;
        private System.Windows.Forms.TextBox textBox_content;
        private System.Windows.Forms.Label label_writer;
        private System.Windows.Forms.TextBox textBox_writer;
    }
}