using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OPP_Laborator_1.Models
{
    public class Reader
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string LibraryCardNumber { get; set; } = string.Empty;
        public string? PhoneNumber { get; set; }
        public virtual ICollection<Borrowing> Borrowings { get; set; } = new List<Borrowing>();
    }
}