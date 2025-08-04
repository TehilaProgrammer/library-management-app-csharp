using Library.Core.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.Core.DTOs
{
    public class NodeDto
        {
            public int Id { get; set; }
            public int? UpId { get; set; }
            public NodeDto? Up { get; set; }
            public int? DownId { get; set; }
            public NodeDto? Down { get; set; }
            public int? RightId { get; set; }
            public NodeDto? Right { get; set; }
            public int? LeftId { get; set; }
            public NodeDto? Left { get; set; }

            public int NumRow { get; set; }

            public int NumCol { get; set; }

            public string? CategoryLeft { get; set; }

            public string? CategoryRight { get; set; }

            public bool Bookcase { get; set; }


            public string color { get; set; }


            public static int numOfNodes = 1;

    }
}


