using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EntityLayer.Concrete
{
    public class Comment
    {
        public int CommentId { get; set; }
        public int CommentRating { get; set; }
        public string CommentContent { get; set; }
        
        public int ProductId { get; set; }//Foregien Key
        public virtual Product Product{ get; set; }//Navigation Property
    }
}
