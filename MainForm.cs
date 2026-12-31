using System;
using System.Windows.Forms;

using BoardFormsApp.Data;
using BoardFormsApp.Models;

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
            postListViewModel.Posts = dataController.LoadPosts(postListViewModel);

            dataGridView_posts.DataSource = postListViewModel.Posts;
        }


        private void button_write_post_Click(object sender, EventArgs e)
        {
            using (WriteForm writeForm = new WriteForm())
            {
                if (writeForm.DialogResult == DialogResult.OK)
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
            postListViewModel.Posts = dataController.LoadPosts(postListViewModel);

            dataGridView_posts.DataSource = postListViewModel.Posts;
        }
    }
}
