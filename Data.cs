using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Collections;
using System.Reflection;
using System.Xml.Linq;

using Microsoft.Data.SqlClient;
using System.Data;

using BoardFormsApp;
using BoardFormsApp.Models;


namespace BoardFormsApp.Data
{
    public class DataController
    {
        private readonly string connStr = Environment.GetEnvironmentVariable("BOARD_DB_CONNECTION") ?? throw new InvalidOperationException("DB 연결 정보가 없습니다.");

        public PostListViewModel LoadPosts(PostListViewModel model)
        {
            //if (model.CurPage < 1)
            //    model.CurPage = 1;

            //if (model.CntPerPage <= 0)
            //    model.CntPerPage = 20;

            // 게시글 목록 조회
            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand("dbo.usp_LoadPosts_Form1", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("@Content", System.Data.SqlDbType.NVarChar, -1).Value = string.IsNullOrWhiteSpace(model.Content) ? (object)DBNull.Value : model.Content;
                cmd.Parameters.Add("@Writer", System.Data.SqlDbType.NVarChar, 30).Value = string.IsNullOrWhiteSpace(model.Writer) ? (object)DBNull.Value : model.Writer;
                //cmd.Parameters.Add("@CntPerPage", System.Data.SqlDbType.Int).Value = model.CntPerPage;
                //cmd.Parameters.Add("@CurPage", System.Data.SqlDbType.Int).Value = model.CurPage;

                //SqlParameter postCntParam = cmd.Parameters.Add("@PostCnt", SqlDbType.Int);
                //postCntParam.Direction = ParameterDirection.Output;

                conn.Open();
                model.Posts = new List<PostModel>();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    // 게시글 목록 조회 결과
                    while (reader.Read())
                    {
                        model.Posts.Add(new PostModel
                        {
                            PostId = (int)reader["PostId"],
                            PostWriter = (string)reader["PostWriter"],
                            PostContent = (string)reader["PostContent"],
                            PostDate = (DateTime)reader["PostDate"]
                        });
                    }
                }

                //int postCnt = (int)postCntParam.Value;
                //model.PageCnt = postCnt / model.CntPerPage + (postCnt % model.CntPerPage > 0 ? 1 : 0);

                return model;
            }
        }

        public void InsertPost(string writer, string content)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand("INSERT INTO FormPosts(PostWriter, PostContent) VALUES (@PostWriter, @PostContent)", conn))
            {
                cmd.Parameters.Add("@PostWriter", System.Data.SqlDbType.NVarChar, 30).Value = writer;
                cmd.Parameters.Add("@PostContent", System.Data.SqlDbType.NVarChar, -1).Value = content;
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}