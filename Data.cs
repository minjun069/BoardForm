using System;
using System.Collections.Generic;
using System.Data;
using BoardFormsApp.Models;
using Microsoft.Data.SqlClient;


namespace BoardFormsApp.Data
{
    public class PostRepository
    {
        private readonly string connStr = Environment.GetEnvironmentVariable("BOARD_DB_CONNECTION") ?? throw new InvalidOperationException("DB 연결 정보가 없습니다.");

        public List<PostModel> LoadPosts(PostListViewModel model)
        {
            List<PostModel> posts = new List<PostModel>();

            //if (model.CurPage < 1)
            //    model.CurPage = 1;

            //if (model.CntPerPage <= 0)
            //    model.CntPerPage = 20;

            // 게시글 목록 조회
            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand("dbo.usp_LoadPosts_Form1", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("@Content", SqlDbType.NVarChar, -1).Value = string.IsNullOrWhiteSpace(model.Content) ? (object)DBNull.Value : model.Content;
                cmd.Parameters.Add("@Writer", SqlDbType.NVarChar, 30).Value = string.IsNullOrWhiteSpace(model.Writer) ? (object)DBNull.Value : model.Writer;
                //cmd.Parameters.Add("@CntPerPage", System.Data.SqlDbType.Int).Value = model.CntPerPage;
                //cmd.Parameters.Add("@CurPage", System.Data.SqlDbType.Int).Value = model.CurPage;

                //SqlParameter postCntParam = cmd.Parameters.Add("@PostCnt", SqlDbType.Int);
                //postCntParam.Direction = ParameterDirection.Output;

                conn.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    // 게시글 목록 조회 결과
                    while (reader.Read())
                    {
                        posts.Add(new PostModel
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

                return posts;
            }
        }

        public void InsertPost(PostSubmitModel model)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand("INSERT INTO dbo.FormPosts(PostWriter, PostContent) VALUES (@PostWriter, @PostContent)", conn))
            {
                cmd.Parameters.Add("@PostWriter", SqlDbType.NVarChar, 30).Value = model.Writer;
                cmd.Parameters.Add("@PostContent", SqlDbType.NVarChar, -1).Value = model.Content;
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}