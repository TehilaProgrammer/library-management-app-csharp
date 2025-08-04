using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.Core.Models
{
    public enum Status_Order
    {
        Waiting_for_Librarian=1,
        For_Collection,
        Waiting_for_Customer,
        Cancelled,
        Returned,
        At_Customer
    }
}
