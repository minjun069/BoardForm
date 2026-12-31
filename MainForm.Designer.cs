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
            this.textBox_search_writer = new System.Windows.Forms.TextBox();
            this.label_header_search = new System.Windows.Forms.Label();
            this.label_search_writer = new System.Windows.Forms.Label();
            this.label_search_content = new System.Windows.Forms.Label();
            this.textBox_search_content = new System.Windows.Forms.TextBox();
            this.button_search = new System.Windows.Forms.Button();
            this.label_posts = new System.Windows.Forms.Label();
            this.button_write_post = new System.Windows.Forms.Button();
            this.panel_posts = new System.Windows.Forms.Panel();
            this.button_page_first = new System.Windows.Forms.Button();
            this.button_page_last = new System.Windows.Forms.Button();
            this.panel_pagebtns = new System.Windows.Forms.Panel();
            this.button_page_prev = new System.Windows.Forms.Button();
            this.button_page_next = new System.Windows.Forms.Button();
            this.label_post_cnt = new System.Windows.Forms.Label();
            this.SuspendLayout();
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
            this.button_write_post.Location = new System.Drawing.Point(717, 58);
            this.button_write_post.Name = "button_write_post";
            this.button_write_post.Size = new System.Drawing.Size(69, 23);
            this.button_write_post.TabIndex = 8;
            this.button_write_post.Text = "글 작성";
            this.button_write_post.UseVisualStyleBackColor = true;
            this.button_write_post.Click += new System.EventHandler(this.button_write_post_Click);
            // 
            // panel_posts
            // 
            this.panel_posts.AutoScroll = true;
            this.panel_posts.BackColor = System.Drawing.Color.White;
            this.panel_posts.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel_posts.Location = new System.Drawing.Point(187, 90);
            this.panel_posts.Name = "panel_posts";
            this.panel_posts.Size = new System.Drawing.Size(600, 550);
            this.panel_posts.TabIndex = 15;
            // 
            // button_page_first
            // 
            this.button_page_first.Location = new System.Drawing.Point(187, 644);
            this.button_page_first.Name = "button_page_first";
            this.button_page_first.Size = new System.Drawing.Size(56, 23);
            this.button_page_first.TabIndex = 16;
            this.button_page_first.Tag = "first";
            this.button_page_first.Text = "처음";
            this.button_page_first.UseVisualStyleBackColor = true;
            this.button_page_first.Click += new System.EventHandler(this.button_page_Click);
            // 
            // button_page_last
            // 
            this.button_page_last.Location = new System.Drawing.Point(730, 644);
            this.button_page_last.Name = "button_page_last";
            this.button_page_last.Size = new System.Drawing.Size(56, 23);
            this.button_page_last.TabIndex = 17;
            this.button_page_last.Tag = "last";
            this.button_page_last.Text = "마지막";
            this.button_page_last.UseVisualStyleBackColor = true;
            this.button_page_last.Click += new System.EventHandler(this.button_page_Click);
            // 
            // panel_pagebtns
            // 
            this.panel_pagebtns.Location = new System.Drawing.Point(311, 644);
            this.panel_pagebtns.Name = "panel_pagebtns";
            this.panel_pagebtns.Size = new System.Drawing.Size(351, 23);
            this.panel_pagebtns.TabIndex = 18;
            // 
            // button_page_prev
            // 
            this.button_page_prev.Location = new System.Drawing.Point(249, 644);
            this.button_page_prev.Name = "button_page_prev";
            this.button_page_prev.Size = new System.Drawing.Size(56, 23);
            this.button_page_prev.TabIndex = 19;
            this.button_page_prev.Tag = "prev";
            this.button_page_prev.Text = "이전";
            this.button_page_prev.UseVisualStyleBackColor = true;
            this.button_page_prev.Click += new System.EventHandler(this.button_page_Click);
            // 
            // button_page_next
            // 
            this.button_page_next.Location = new System.Drawing.Point(668, 644);
            this.button_page_next.Name = "button_page_next";
            this.button_page_next.Size = new System.Drawing.Size(56, 23);
            this.button_page_next.TabIndex = 20;
            this.button_page_next.Tag = "next";
            this.button_page_next.Text = "다음";
            this.button_page_next.UseVisualStyleBackColor = true;
            this.button_page_next.Click += new System.EventHandler(this.button_page_Click);
            // 
            // label_post_cnt
            // 
            this.label_post_cnt.AutoSize = true;
            this.label_post_cnt.Location = new System.Drawing.Point(267, 63);
            this.label_post_cnt.Name = "label_post_cnt";
            this.label_post_cnt.Size = new System.Drawing.Size(39, 12);
            this.label_post_cnt.TabIndex = 21;
            this.label_post_cnt.Text = "총 0건";
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(809, 697);
            this.Controls.Add(this.label_post_cnt);
            this.Controls.Add(this.button_page_next);
            this.Controls.Add(this.button_page_prev);
            this.Controls.Add(this.panel_pagebtns);
            this.Controls.Add(this.button_page_last);
            this.Controls.Add(this.button_page_first);
            this.Controls.Add(this.panel_posts);
            this.Controls.Add(this.button_write_post);
            this.Controls.Add(this.label_posts);
            this.Controls.Add(this.button_search);
            this.Controls.Add(this.label_search_content);
            this.Controls.Add(this.textBox_search_content);
            this.Controls.Add(this.label_search_writer);
            this.Controls.Add(this.label_header_search);
            this.Controls.Add(this.textBox_search_writer);
            this.Name = "MainForm";
            this.Text = "게시판";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.TextBox textBox_search_writer;
        private System.Windows.Forms.Label label_header_search;
        private System.Windows.Forms.Label label_search_writer;
        private System.Windows.Forms.Label label_search_content;
        private System.Windows.Forms.TextBox textBox_search_content;
        private System.Windows.Forms.Button button_search;
        private System.Windows.Forms.Label label_posts;
        private System.Windows.Forms.Button button_write_post;
        private System.Windows.Forms.Panel panel_posts;
        private System.Windows.Forms.Button button_page_first;
        private System.Windows.Forms.Button button_page_last;
        private System.Windows.Forms.Panel panel_pagebtns;
        private System.Windows.Forms.Button button_page_prev;
        private System.Windows.Forms.Button button_page_next;
        private System.Windows.Forms.Label label_post_cnt;
    }
}

