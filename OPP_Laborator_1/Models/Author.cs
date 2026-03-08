using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OPP_Laborator_1.Models
{
    public class Author
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string? Country { get; set; }
        public virtual ICollection<Book> Books { get; set; } = new List<Book>();
    }
}