using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BoardFormsApp.Models;

using BoardFormsApp.Data;
using Microsoft.Data.SqlClient;

namespace BoardFormsApp
{
    public partial class WriteForm : Form
    {
        private DataController dataController;

        public WriteForm()
        {
            InitializeComponent();
            dataController = new DataController();
        }

        private void button_submit_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox_content.Text))
            {
                MessageBox.Show("내용을 입력해주세요.");
                return;
            }
            try
            {
                dataController.InsertPost(textBox_writer.Text, textBox_content.Text);
                MessageBox.Show("게시글이 등록되었습니다.");
                this.Close();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("게시글 등록에 실패했습니다. 다시 시도해주세요.");
            }
        }
    }
}
