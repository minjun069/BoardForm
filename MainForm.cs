using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using BoardFormsApp.Data;
using BoardFormsApp.Models;

namespace BoardFormsApp
{
    public partial class MainForm : Form
    {
        DataController dataController;
        PostListViewModel postListViewModel;

        public MainForm()
        {
            InitializeComponent();
            dataController = new DataController();
            postListViewModel = new PostListViewModel();
            RefreshData(this, EventArgs.Empty);
        }

        private void RefreshData(object sender, EventArgs e) // 매개변수 꼭 필요한가? 
        {
            postListViewModel = new PostListViewModel();
            postListViewModel = dataController.LoadPosts(postListViewModel);

            dataGridView_posts.DataSource = postListViewModel.Posts;
        }


        private void button_write_post_Click(object sender, EventArgs e)
        {
            WriteForm writeForm = new WriteForm();
            writeForm.ShowDialog();

            RefreshData(sender, e);
        }

        private void button_search_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox_search_writer.Text) && string.IsNullOrWhiteSpace(textBox_search_content.Text))
            {
                MessageBox.Show("검색어를 입력해주세요.");
                return;
            }
            postListViewModel = new PostListViewModel();
            postListViewModel.Writer = textBox_search_writer.Text;
            postListViewModel.Content = textBox_search_content.Text;
            postListViewModel = dataController.LoadPosts(postListViewModel);

            dataGridView_posts.DataSource = postListViewModel.Posts;
        }
    }
}
