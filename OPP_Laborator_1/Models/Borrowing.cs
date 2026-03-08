using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.PortableExecutable;
using System.Text;
using System.Threading.Tasks;

namespace OPP_Laborator_1.Models
{
    public class Borrowing
    {
        public int ReaderId { get; set; }
        public virtual Reader? Reader { get; set; }
        public int BookId { get; set; }
        public virtual Book? Book { get; set; }
        public DateTime BorrowedAt { get; set; }
        public DateTime? ReturnedAt { get; set; }
    }
}