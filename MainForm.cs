using System;
using System.Collections.Generic;
using System.Drawing;
using System.Reflection;
using System.Windows.Forms;
using BoardFormsApp.Data;
using BoardFormsApp.Models;
using static System.Formats.Asn1.AsnWriter;

namespace BoardFormsApp
{
    public partial class MainForm : Form
    {
        PostRepository postRepository;
        PostListViewModel postListViewModel;

        public MainForm()
        {
            InitializeComponent();
            postRepository = new PostRepository();
            postListViewModel = new PostListViewModel();
            RefreshData();
        }

        private void RefreshData()
        {
            postListViewModel = new PostListViewModel();
            postListViewModel = postRepository.LoadPosts(postListViewModel);
            DrawPosts();
            DrawPageButtons();
        }

        private void DrawPosts()
        {
            var cards = this.panel_posts.Controls;

            this.panel_posts.SuspendLayout();
            this.panel_posts.AutoScrollPosition = Point.Empty;

            // 기존 게시글 제거 및 리소스 해제
            while (cards.Count > 0)
            {
                cards[0].Dispose();
            }

            for (int i = 0; i < postListViewModel.Posts.Count; i++)
            {
                PostModel post = postListViewModel.Posts[i];

                Panel panel = new Panel();
                Label label_postContent = new Label();
                Label label_postDate = new Label();
                Label label_postWriter = new Label();
                panel.SuspendLayout();

                // panel
                panel.Controls.Add(label_postContent);
                panel.Controls.Add(label_postDate);
                panel.Controls.Add(label_postWriter);
                panel.Location = new Point(0, i * 100);
                panel.Name = $"panel_{i}";
                panel.Size = new Size(550, 81);
                panel.BorderStyle = BorderStyle.FixedSingle;
                
                // label_postContent
                label_postContent.AutoSize = true;
                label_postContent.Location = new Point(15, 50);
                label_postContent.Name = $"label_postContent{i}";
                label_postContent.Size = new Size(77, 12);
                label_postContent.Text = post.PostContent;

                // label_postDate

                label_postDate.Name = $"label_postDate{i}";

                label_postDate.AutoSize = false;
                label_postDate.Size = new Size(140, 12);

                label_postDate.Location = new Point(panel.ClientSize.Width - 155, 16);
                
                label_postDate.Text = post.PostDate.ToString("yyyy-MM-dd tt h:mm");
                label_postDate.TextAlign = ContentAlignment.MiddleRight;

                // label_postWriter
                label_postWriter.AutoSize = true;
                label_postWriter.Location = new Point(15, 20);
                label_postWriter.Name = $"label_postWriter{i}_1";
                label_postWriter.Size = new Size(41, 12);
                label_postWriter.Text = post.PostWriter;

                panel.ResumeLayout(false);

                cards.Add(panel);
            }
            this.panel_posts.ResumeLayout();

            this.label_post_cnt.Text = $"총 {postListViewModel.PostCnt}건";
        }

        private void DrawPageButtons()
        {
            
            var cards = this.panel_pagebtns.Controls;

            this.panel_pagebtns.SuspendLayout();

            int curPage = postListViewModel.CurPage;
            int startPage = (curPage - 1) / 10 * 10 + 1;
            int endPage = Math.Min(startPage + 9, postListViewModel.PageCnt);

            // 기존 버튼 제거 및 리소스 해제
            while (cards.Count > 0)
            {
                cards[0].Dispose();
            }

            int j = 0;
            for (int i = startPage; i <= endPage; i++)
            {
                Button button = new Button();
                button.Name = $"button_page_{i}";
                button.Location = new Point(j * 35, 0);
                button.Size = new Size(29, 23);
                button.Text = $"{i}";
                button.Tag = $"{i}";
                button.Click += new System.EventHandler(this.button_page_Click);
                
                cards.Add(button);

                j++;
            }
            this.panel_pagebtns.ResumeLayout();
        }

        private void button_write_post_Click(object sender, EventArgs e)
        {
            using (WriteForm writeForm = new WriteForm())
            {
                if (writeForm.ShowDialog(this) == DialogResult.OK)
                {
                    RefreshData();
                }
            }
        }

        private void button_search_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox_search_writer.Text) && string.IsNullOrWhiteSpace(textBox_search_content.Text))
            {
                RefreshData();
                return;
            }
            postListViewModel = new PostListViewModel();
            postListViewModel.Writer = textBox_search_writer.Text;
            postListViewModel.Content = textBox_search_content.Text;
            postListViewModel = postRepository.LoadPosts(postListViewModel);
            DrawPosts();
            DrawPageButtons();
        }

        private void button_page_Click(object sender, EventArgs e)
        {
            Button button = (Button)sender;
            string tag = button.Tag?.ToString();

            int curPage = postListViewModel.CurPage;
            int pageCnt = postListViewModel.PageCnt;
            int targetPage;

            switch (tag)
            {
                case "first":
                    targetPage = 1;
                    break;

                case "last":
                    targetPage = pageCnt;
                    break;

                case "prev":
                    targetPage = curPage - 1;
                    break;

                case "next":
                    targetPage = curPage + 1;
                    break;

                default:
                    if (!int.TryParse(tag, out targetPage))
                        return;

                    break;
            }

            if (targetPage < 1 || targetPage > pageCnt)
            {
                MessageBox.Show("페이지 범위를 벗어났습니다.");
                return;
            }

            if (targetPage == curPage)
                return;

            postListViewModel.CurPage = targetPage;
            postListViewModel.Posts = new List<PostModel>();
            postListViewModel = postRepository.LoadPosts(postListViewModel);

            DrawPosts();
            DrawPageButtons();
        }

    }
}
