using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Services.Comments.Dto
{
    public class CommentDto
    {
        public int CommentId { get; set; }
        public int UserId { get; set; }
        public int TaskId { get; set; }
        public string CommentText { get; set; }=string.Empty;
        public string UserName { get; set; }= string.Empty;
        public DateTime CreatedDate { get; set; }

    }
}
