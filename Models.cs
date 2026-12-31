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

    public class PostSearchModel
    {
        // 추후 해당 필드들을 PostListViewModel 로부터 옮기기
        public int CurPage { get; set; } = 1;
        public int CntPerPage { get; set; } = 20;

        public string Writer { get; set; } = "";
        public string Content { get; set; } = "";
    }

    public class PostListViewModel
    {
        public List<PostModel> Posts { get; set; } = new List<PostModel>();

        public int PageCnt { get; set; } = 0;
        public int PostCnt { get; set; } = 0;
        public int CurPage { get; set; } = 1;
        public int CntPerPage { get; set; } = 20;

        public string Writer { get; set; } = "";
        public string Content { get; set; } = "";
    }
}