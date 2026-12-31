using System;
using System.Collections.Generic;

namespace BoardFormsApp.Models
{
    public class PostSubmitModel
    {
        public string Writer { get; set; }
        public string Content { get; set; }
    }

    public class PostModel
    {
        public string PostWriter { get; set; }
        public string PostContent { get; set; }
        public int PostId { get; set; }
        public DateTime PostDate { get; set; }
    }

    public class PostListViewModel
    {
        public List<PostModel> Posts { get; set; }

        //public int PageCnt { get; set; }
        //public int CurPage { get; set; }
        //public int CntPerPage { get; set; }

        public string Writer { get; set; } = "";
        public string Content { get; set; } = "";
    }
}