using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OPP_Laborator_1.Models
{
    public class Book
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public BookGenre Genre { get; set; }
        public int PublicationYear { get; set; }
        public int AuthorId { get; set; }
        public virtual Author? Author { get; set; }
        public virtual ICollection<Review> Reviews { get; set; } = new List<Review>();
        public virtual ICollection<Borrowing> Borrowings { get; set; } = new List<Borrowing>();
    }
}