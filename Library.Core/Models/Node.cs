using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.Core.Models
{
    public class Node
    {
        [Key]
        public int Id { get; set; }

        [ForeignKey("Up")]
        public int? UpId { get; set; }
        public Node Up { get; set; }

        [ForeignKey("Down")]
        public int? DownId { get; set; }
        public Node Down { get; set; }

        [ForeignKey("Right")]
        public int? RightId { get; set; }
        public Node Right { get; set; }

        [ForeignKey("Left")]
        public int? LeftId { get; set; }
        public Node Left { get; set; }

        public int NumRow { get; set; }

        public int NumCol { get; set; }

        public List<Book>? Books { get; set; }

        public string? CategoryLeft { get; set; }

        public string? CategoryRight { get; set; }

        public bool Bookcase { get; set; }

        [DefaultValue("white")]
        public string color { get; set; }

        public static int numOfNodes = 1;
        public int getNumOfNodes()
        {
            return numOfNodes;
        }
        public void setNumOfNodes()
        {
            numOfNodes++;
        }
    }
}
