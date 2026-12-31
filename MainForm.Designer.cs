namespace BoardFormsApp
{
    partial class MainForm
    {
        /// <summary>
        /// 필수 디자이너 변수입니다.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 사용 중인 모든 리소스를 정리합니다.
        /// </summary>
        /// <param name="disposing">관리되는 리소스를 삭제해야 하면 true이고, 그렇지 않으면 false입니다.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form 디자이너에서 생성한 코드

        /// <summary>
        /// 디자이너 지원에 필요한 메서드입니다. 
        /// 이 메서드의 내용을 코드 편집기로 수정하지 마세요.
        /// </summary>
        private void InitializeComponent()
        {
            this.dataGridView_posts = new System.Windows.Forms.DataGridView();
            this.textBox_search_writer = new System.Windows.Forms.TextBox();
            this.label_header_search = new System.Windows.Forms.Label();
            this.label_search_writer = new System.Windows.Forms.Label();
            this.label_search_content = new System.Windows.Forms.Label();
            this.textBox_search_content = new System.Windows.Forms.TextBox();
            this.button_search = new System.Windows.Forms.Button();
            this.label_posts = new System.Windows.Forms.Label();
            this.button_write_post = new System.Windows.Forms.Button();
            this.PostId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.PostDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.PostWriter = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.PostContent = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_posts)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridView_posts
            // 
            this.dataGridView_posts.AllowUserToAddRows = false;
            this.dataGridView_posts.AllowUserToDeleteRows = false;
            this.dataGridView_posts.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView_posts.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.PostId,
            this.PostDate,
            this.PostWriter,
            this.PostContent});
            this.dataGridView_posts.Location = new System.Drawing.Point(187, 96);
            this.dataGridView_posts.MultiSelect = false;
            this.dataGridView_posts.Name = "dataGridView_posts";
            this.dataGridView_posts.ReadOnly = true;
            this.dataGridView_posts.RowTemplate.Height = 23;
            this.dataGridView_posts.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView_posts.Size = new System.Drawing.Size(762, 306);
            this.dataGridView_posts.TabIndex = 0;
            // 
            // textBox_search_writer
            // 
            this.textBox_search_writer.Location = new System.Drawing.Point(22, 114);
            this.textBox_search_writer.MaxLength = 30;
            this.textBox_search_writer.Name = "textBox_search_writer";
            this.textBox_search_writer.Size = new System.Drawing.Size(100, 21);
            this.textBox_search_writer.TabIndex = 1;
            // 
            // label_header_search
            // 
            this.label_header_search.AutoSize = true;
            this.label_header_search.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label_header_search.Location = new System.Drawing.Point(20, 63);
            this.label_header_search.Name = "label_header_search";
            this.label_header_search.Size = new System.Drawing.Size(101, 12);
            this.label_header_search.TabIndex = 2;
            this.label_header_search.Text = "게시글 검색하기";
            // 
            // label_search_writer
            // 
            this.label_search_writer.AutoSize = true;
            this.label_search_writer.Location = new System.Drawing.Point(22, 96);
            this.label_search_writer.Name = "label_search_writer";
            this.label_search_writer.Size = new System.Drawing.Size(41, 12);
            this.label_search_writer.TabIndex = 3;
            this.label_search_writer.Text = "작성자";
            // 
            // label_search_content
            // 
            this.label_search_content.AutoSize = true;
            this.label_search_content.Location = new System.Drawing.Point(22, 148);
            this.label_search_content.Name = "label_search_content";
            this.label_search_content.Size = new System.Drawing.Size(17, 12);
            this.label_search_content.TabIndex = 5;
            this.label_search_content.Text = "글";
            // 
            // textBox_search_content
            // 
            this.textBox_search_content.Location = new System.Drawing.Point(22, 166);
            this.textBox_search_content.MaxLength = 100;
            this.textBox_search_content.Name = "textBox_search_content";
            this.textBox_search_content.Size = new System.Drawing.Size(100, 21);
            this.textBox_search_content.TabIndex = 4;
            // 
            // button_search
            // 
            this.button_search.Location = new System.Drawing.Point(22, 211);
            this.button_search.Name = "button_search";
            this.button_search.Size = new System.Drawing.Size(99, 23);
            this.button_search.TabIndex = 6;
            this.button_search.Text = "검색";
            this.button_search.UseVisualStyleBackColor = true;
            this.button_search.Click += new System.EventHandler(this.button_search_Click);
            // 
            // label_posts
            // 
            this.label_posts.AutoSize = true;
            this.label_posts.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label_posts.Location = new System.Drawing.Point(185, 63);
            this.label_posts.Name = "label_posts";
            this.label_posts.Size = new System.Drawing.Size(75, 12);
            this.label_posts.TabIndex = 7;
            this.label_posts.Text = "게시글 목록";
            // 
            // button_write_post
            // 
            this.button_write_post.Location = new System.Drawing.Point(880, 67);
            this.button_write_post.Name = "button_write_post";
            this.button_write_post.Size = new System.Drawing.Size(69, 23);
            this.button_write_post.TabIndex = 8;
            this.button_write_post.Text = "글 작성";
            this.button_write_post.UseVisualStyleBackColor = true;
            this.button_write_post.Click += new System.EventHandler(this.button_write_post_Click);
            // 
            // PostId
            // 
            this.PostId.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.ColumnHeader;
            this.PostId.DataPropertyName = "PostId";
            this.PostId.HeaderText = "글 번호";
            this.PostId.Name = "PostId";
            this.PostId.ReadOnly = true;
            this.PostId.Width = 70;
            // 
            // PostDate
            // 
            this.PostDate.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.ColumnHeader;
            this.PostDate.DataPropertyName = "PostDate";
            this.PostDate.HeaderText = "작성일자";
            this.PostDate.Name = "PostDate";
            this.PostDate.ReadOnly = true;
            this.PostDate.Width = 78;
            // 
            // PostWriter
            // 
            this.PostWriter.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.ColumnHeader;
            this.PostWriter.DataPropertyName = "PostWriter";
            this.PostWriter.HeaderText = "작성자";
            this.PostWriter.Name = "PostWriter";
            this.PostWriter.ReadOnly = true;
            this.PostWriter.Width = 66;
            // 
            // PostContent
            // 
            this.PostContent.DataPropertyName = "PostContent";
            this.PostContent.HeaderText = "본문";
            this.PostContent.MinimumWidth = 100;
            this.PostContent.Name = "PostContent";
            this.PostContent.ReadOnly = true;
            this.PostContent.Width = 500;
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(986, 450);
            this.Controls.Add(this.button_write_post);
            this.Controls.Add(this.label_posts);
            this.Controls.Add(this.button_search);
            this.Controls.Add(this.label_search_content);
            this.Controls.Add(this.textBox_search_content);
            this.Controls.Add(this.label_search_writer);
            this.Controls.Add(this.label_header_search);
            this.Controls.Add(this.textBox_search_writer);
            this.Controls.Add(this.dataGridView_posts);
            this.Name = "MainForm";
            this.Text = "게시판";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_posts)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView_posts;
        private System.Windows.Forms.TextBox textBox_search_writer;
        private System.Windows.Forms.Label label_header_search;
        private System.Windows.Forms.Label label_search_writer;
        private System.Windows.Forms.Label label_search_content;
        private System.Windows.Forms.TextBox textBox_search_content;
        private System.Windows.Forms.Button button_search;
        private System.Windows.Forms.Label label_posts;
        private System.Windows.Forms.Button button_write_post;
        private System.Windows.Forms.DataGridViewTextBoxColumn PostId;
        private System.Windows.Forms.DataGridViewTextBoxColumn PostDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn PostWriter;
        private System.Windows.Forms.DataGridViewTextBoxColumn PostContent;
    }
}

