using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.Core.DTOs
{
    public class NodeSummaryDto
    {
        public int Id { get; set; }
        public int NumRow { get; set; }
        public int NumCol { get; set; }
        public bool Bookcase { get; set; }
    }
}
