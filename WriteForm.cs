using System;
using System.Windows.Forms;

using BoardFormsApp.Data;
using BoardFormsApp.Models;

using Microsoft.Data.SqlClient;

namespace BoardFormsApp
{
    public partial class WriteForm : Form
    {
        private PostRepository postRepository;
        PostSubmitModel postSubmitModel;

        public WriteForm()
        {
            InitializeComponent();
            postRepository = new PostRepository();
        }

        private void button_submit_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox_writer.Text))
            {
                MessageBox.Show("작성자를 입력해주세요.");
                textBox_writer.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(textBox_content.Text))
            {
                MessageBox.Show("내용을 입력해주세요.");
                textBox_content.Focus();
                return;
            }
            try
            {
                PostSubmitModel postSubmitModel = new PostSubmitModel();
                postSubmitModel.Writer = textBox_writer.Text;
                postSubmitModel.Content = textBox_content.Text;

                postRepository.InsertPost(postSubmitModel);
                MessageBox.Show("게시글이 등록되었습니다.");
                this.DialogResult = DialogResult.OK;
            }
            catch (SqlException ex)
            {
                MessageBox.Show("게시글 등록에 실패했습니다. 다시 시도해주세요.");
            }
        }
    }
}
