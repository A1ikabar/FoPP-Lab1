using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using OPP_Laborator_1.Data;
using OPP_Laborator_1.Models;

namespace OPP_Laborator_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using (var db = new AppDbContext())
            {
                // Применяем миграции
                db.Database.Migrate();
                Console.WriteLine("Database migrated successfully!");

                MainMenu(db);
            }
        }

        static void MainMenu(AppDbContext db)
        {
            while (true)
            {
                Console.WriteLine("\n=== LIBRARY MANAGEMENT SYSTEM ===");
                Console.WriteLine("1) Readers");
                Console.WriteLine("2) Authors");
                Console.WriteLine("3) Books");
                Console.WriteLine("4) Reviews");
                Console.WriteLine("5) Borrowings");
                Console.WriteLine("0) Exit");

                int cmd = ReadInt("Select: ");
                switch (cmd)
                {
                    case 1: ReadersMenu(db); break;
                    case 2: AuthorsMenu(db); break;
                    case 3: BooksMenu(db); break;
                    case 4: ReviewsMenu(db); break;
                    case 5: BorrowingsMenu(db); break;
                    case 0: return;
                    default: Console.WriteLine("Unknown command."); break;
                }
            }
        }

        // ===================== READERS MENU =====================
        static void ReadersMenu(AppDbContext db)
        {
            while (true)
            {
                Console.WriteLine("\n--- Readers ---");
                Console.WriteLine("1) List all readers");
                Console.WriteLine("2) Add reader");
                Console.WriteLine("3) Update reader");
                Console.WriteLine("4) Delete reader");
                Console.WriteLine("5) View reader's borrowing history");
                Console.WriteLine("0) Back");

                int cmd = ReadInt("Select: ");
                switch (cmd)
                {
                    case 1: ListReaders(db); break;
                    case 2: AddReader(db); break;
                    case 3: UpdateReader(db); break;
                    case 4: DeleteReader(db); break;
                    case 5: ViewReaderHistory(db); break;
                    case 0: return;
                    default: Console.WriteLine("Unknown command."); break;
                }
            }
        }

        static void ListReaders(AppDbContext db)
        {
            var readers = db.Readers.OrderBy(r => r.Id).ToList();
            if (!readers.Any())
            {
                Console.WriteLine("No readers found.");
                return;
            }

            Console.WriteLine("\nID | Full Name | Library Card | Phone");
            Console.WriteLine("----------------------------------------");
            foreach (var r in readers)
            {
                Console.WriteLine($"{r.Id} | {r.FullName} | {r.LibraryCardNumber} | {r.PhoneNumber ?? "N/A"}");
            }
        }

        static void AddReader(AppDbContext db)
        {
            Console.WriteLine("\n--- Add New Reader ---");
            string fullName = ReadString("Full name: ");
            string cardNumber = ReadString("Library card number: ");
            string phone = ReadString("Phone number (optional): ", true);

            var reader = new Reader
            {
                FullName = fullName,
                LibraryCardNumber = cardNumber,
                PhoneNumber = string.IsNullOrWhiteSpace(phone) ? null : phone
            };

            db.Readers.Add(reader);
            db.SaveChanges();
            Console.WriteLine($"Reader added successfully with ID: {reader.Id}");
        }

        static void UpdateReader(AppDbContext db)
        {
            int id = ReadInt("Enter reader ID to update: ");
            var reader = db.Readers.Find(id);

            if (reader == null)
            {
                Console.WriteLine("Reader not found.");
                return;
            }

            Console.WriteLine($"\nUpdating reader: {reader.FullName}");
            Console.WriteLine("(Press Enter to keep current value)");

            string newName = ReadString($"Full name [{reader.FullName}]: ", true);
            if (!string.IsNullOrWhiteSpace(newName))
                reader.FullName = newName;

            string newCard = ReadString($"Library card [{reader.LibraryCardNumber}]: ", true);
            if (!string.IsNullOrWhiteSpace(newCard))
                reader.LibraryCardNumber = newCard;

            string newPhone = ReadString($"Phone [{reader.PhoneNumber ?? "N/A"}]: ", true);
            if (!string.IsNullOrWhiteSpace(newPhone))
                reader.PhoneNumber = newPhone;

            db.SaveChanges();
            Console.WriteLine("Reader updated successfully.");
        }

        static void DeleteReader(AppDbContext db)
        {
            int id = ReadInt("Enter reader ID to delete: ");
            var reader = db.Readers.Find(id);

            if (reader == null)
            {
                Console.WriteLine("Reader not found.");
                return;
            }

            Console.WriteLine($"Are you sure you want to delete reader: {reader.FullName}?");
            bool confirm = ReadBool("This will also delete all their borrowings and reviews. Continue? (y/n): ");

            if (confirm)
            {
                var borrowings = db.Borrowings.Where(b => b.ReaderId == id).ToList();
                db.Borrowings.RemoveRange(borrowings);

                var reviews = db.Reviews.Where(r => r.ReaderId == id).ToList();
                db.Reviews.RemoveRange(reviews);

                db.Readers.Remove(reader);
                db.SaveChanges();
                Console.WriteLine("Reader deleted successfully.");
            }
        }

        static void ViewReaderHistory(AppDbContext db)
        {
            int id = ReadInt("Enter reader ID: ");
            var reader = db.Readers.Find(id);

            if (reader == null)
            {
                Console.WriteLine("Reader not found.");
                return;
            }

            Console.WriteLine($"\nBorrowing history for {reader.FullName}:");

            var history = db.Borrowings
                .Include(b => b.Book)
                .Where(b => b.ReaderId == id)
                .OrderByDescending(b => b.BorrowedAt)
                .ToList();

            if (!history.Any())
            {
                Console.WriteLine("No borrowing history.");
                return;
            }

            Console.WriteLine("\nBook | Borrowed | Returned | Status");
            Console.WriteLine("----------------------------------------");
            foreach (var b in history)
            {
                string status = b.ReturnedAt.HasValue ? "Returned" : "Active";
                string returned = b.ReturnedAt?.ToString("yyyy-MM-dd") ?? "Not returned";
                Console.WriteLine($"{b.Book?.Title} | {b.BorrowedAt:yyyy-MM-dd} | {returned} | {status}");
            }
        }

        // ===================== AUTHORS MENU =====================
        static void AuthorsMenu(AppDbContext db)
        {
            while (true)
            {
                Console.WriteLine("\n--- Authors ---");
                Console.WriteLine("1) List all authors");
                Console.WriteLine("2) Add author");
                Console.WriteLine("3) Update author");
                Console.WriteLine("4) Delete author");
                Console.WriteLine("5) View author's books");
                Console.WriteLine("0) Back");

                int cmd = ReadInt("Select: ");
                switch (cmd)
                {
                    case 1: ListAuthors(db); break;
                    case 2: AddAuthor(db); break;
                    case 3: UpdateAuthor(db); break;
                    case 4: DeleteAuthor(db); break;
                    case 5: ViewAuthorBooks(db); break;
                    case 0: return;
                    default: Console.WriteLine("Unknown command."); break;
                }
            }
        }

        static void ListAuthors(AppDbContext db)
        {
            var authors = db.Authors.OrderBy(a => a.Id).ToList();
            if (!authors.Any())
            {
                Console.WriteLine("No authors found.");
                return;
            }

            Console.WriteLine("\nID | Full Name | Country | Books Count");
            Console.WriteLine("----------------------------------------");
            foreach (var a in authors)
            {
                int bookCount = db.Books.Count(b => b.AuthorId == a.Id);
                Console.WriteLine($"{a.Id} | {a.FullName} | {a.Country ?? "N/A"} | {bookCount}");
            }
        }

        static void AddAuthor(AppDbContext db)
        {
            Console.WriteLine("\n--- Add New Author ---");
            string fullName = ReadString("Full name: ");
            string country = ReadString("Country (optional): ", true);

            var author = new Author
            {
                FullName = fullName,
                Country = string.IsNullOrWhiteSpace(country) ? null : country
            };

            db.Authors.Add(author);
            db.SaveChanges();
            Console.WriteLine($"Author added successfully with ID: {author.Id}");
        }

        static void UpdateAuthor(AppDbContext db)
        {
            int id = ReadInt("Enter author ID to update: ");
            var author = db.Authors.Find(id);

            if (author == null)
            {
                Console.WriteLine("Author not found.");
                return;
            }

            Console.WriteLine($"\nUpdating author: {author.FullName}");
            Console.WriteLine("(Press Enter to keep current value)");

            string newName = ReadString($"Full name [{author.FullName}]: ", true);
            if (!string.IsNullOrWhiteSpace(newName))
                author.FullName = newName;

            string newCountry = ReadString($"Country [{author.Country ?? "N/A"}]: ", true);
            if (!string.IsNullOrWhiteSpace(newCountry))
                author.Country = newCountry;

            db.SaveChanges();
            Console.WriteLine("Author updated successfully.");
        }

        static void DeleteAuthor(AppDbContext db)
        {
            int id = ReadInt("Enter author ID to delete: ");
            var author = db.Authors.Find(id);

            if (author == null)
            {
                Console.WriteLine("Author not found.");
                return;
            }

            bool hasBooks = db.Books.Any(b => b.AuthorId == id);
            if (hasBooks)
            {
                Console.WriteLine("Cannot delete: author has books. Delete books first.");
                return;
            }

            Console.WriteLine($"Are you sure you want to delete author: {author.FullName}?");
            bool confirm = ReadBool("Continue? (y/n): ");

            if (confirm)
            {
                db.Authors.Remove(author);
                db.SaveChanges();
                Console.WriteLine("Author deleted successfully.");
            }
        }

        static void ViewAuthorBooks(AppDbContext db)
        {
            int id = ReadInt("Enter author ID: ");
            var author = db.Authors.Find(id);

            if (author == null)
            {
                Console.WriteLine("Author not found.");
                return;
            }

            Console.WriteLine($"\nBooks by {author.FullName}:");

            var books = db.Books
                .Where(b => b.AuthorId == id)
                .OrderBy(b => b.PublicationYear)
                .ToList();

            if (!books.Any())
            {
                Console.WriteLine("No books found for this author.");
                return;
            }

            Console.WriteLine("\nID | Title | Genre | Year");
            Console.WriteLine("----------------------------------------");
            foreach (var b in books)
            {
                Console.WriteLine($"{b.Id} | {b.Title} | {b.Genre} | {b.PublicationYear}");
            }
        }

        // ===================== BOOKS MENU =====================
        static void BooksMenu(AppDbContext db)
        {
            while (true)
            {
                Console.WriteLine("\n--- Books ---");
                Console.WriteLine("1) List all books");
                Console.WriteLine("2) Add book");
                Console.WriteLine("3) Update book");
                Console.WriteLine("4) Delete book");
                Console.WriteLine("5) Search books by title");
                Console.WriteLine("6) View book details");
                Console.WriteLine("0) Back");

                int cmd = ReadInt("Select: ");
                switch (cmd)
                {
                    case 1: ListBooks(db); break;
                    case 2: AddBook(db); break;
                    case 3: UpdateBook(db); break;
                    case 4: DeleteBook(db); break;
                    case 5: SearchBooks(db); break;
                    case 6: ViewBookDetails(db); break;
                    case 0: return;
                    default: Console.WriteLine("Unknown command."); break;
                }
            }
        }

        static void ListBooks(AppDbContext db)
        {
            var books = db.Books
                .Include(b => b.Author)
                .OrderBy(b => b.Title)
                .ToList();

            if (!books.Any())
            {
                Console.WriteLine("No books found.");
                return;
            }

            Console.WriteLine("\nID | Title | Author | Genre | Year");
            Console.WriteLine("----------------------------------------");
            foreach (var b in books)
            {
                Console.WriteLine($"{b.Id} | {b.Title} | {b.Author?.FullName} | {b.Genre} | {b.PublicationYear}");
            }
        }

        static void AddBook(AppDbContext db)
        {
            Console.WriteLine("\n--- Add New Book ---");

            var authors = db.Authors.OrderBy(a => a.FullName).ToList();
            if (!authors.Any())
            {
                Console.WriteLine("No authors found. Please add an author first.");
                return;
            }

            Console.WriteLine("\nSelect author:");
            foreach (var a in authors)
            {
                Console.WriteLine($"{a.Id}. {a.FullName}");
            }

            int authorId = ReadInt("\nAuthor ID: ");
            var author = db.Authors.Find(authorId);
            if (author == null)
            {
                Console.WriteLine("Invalid author ID.");
                return;
            }

            string title = ReadString("Book title: ");

            Console.WriteLine("\nSelect genre:");
            foreach (BookGenre genre in Enum.GetValues(typeof(BookGenre)))
            {
                Console.WriteLine($"{(int)genre}. {genre}");
            }

            int genreValue = ReadInt("Genre number: ");
            if (!Enum.IsDefined(typeof(BookGenre), genreValue))
            {
                Console.WriteLine("Invalid genre.");
                return;
            }

            int year = ReadInt("Publication year: ");

            var book = new Book
            {
                Title = title,
                Genre = (BookGenre)genreValue,
                PublicationYear = year,
                AuthorId = authorId
            };

            db.Books.Add(book);
            db.SaveChanges();
            Console.WriteLine($"Book added successfully with ID: {book.Id}");
        }

        static void UpdateBook(AppDbContext db)
        {
            int id = ReadInt("Enter book ID to update: ");
            var book = db.Books.Find(id);

            if (book == null)
            {
                Console.WriteLine("Book not found.");
                return;
            }

            Console.WriteLine($"\nUpdating book: {book.Title}");
            Console.WriteLine("(Press Enter to keep current value)");

            string newTitle = ReadString($"Title [{book.Title}]: ", true);
            if (!string.IsNullOrWhiteSpace(newTitle))
                book.Title = newTitle;

            string yearStr = ReadString($"Year [{book.PublicationYear}]: ", true);
            if (!string.IsNullOrWhiteSpace(yearStr) && int.TryParse(yearStr, out int newYear))
                book.PublicationYear = newYear;

            db.SaveChanges();
            Console.WriteLine("Book updated successfully.");
        }

        static void DeleteBook(AppDbContext db)
        {
            int id = ReadInt("Enter book ID to delete: ");
            var book = db.Books.Find(id);

            if (book == null)
            {
                Console.WriteLine("Book not found.");
                return;
            }

            Console.WriteLine($"Are you sure you want to delete book: {book.Title}?");
            bool confirm = ReadBool("This will also delete all related borrowings and reviews. Continue? (y/n): ");

            if (confirm)
            {
                var borrowings = db.Borrowings.Where(b => b.BookId == id).ToList();
                db.Borrowings.RemoveRange(borrowings);

                var reviews = db.Reviews.Where(r => r.BookId == id).ToList();
                db.Reviews.RemoveRange(reviews);

                db.Books.Remove(book);
                db.SaveChanges();
                Console.WriteLine("Book deleted successfully.");
            }
        }

        static void SearchBooks(AppDbContext db)
        {
            string searchTerm = ReadString("Enter search term: ");

            var books = db.Books
                .Include(b => b.Author)
                .Where(b => b.Title.ToLower().Contains(searchTerm.ToLower()))
                .OrderBy(b => b.Title)
                .ToList();

            if (!books.Any())
            {
                Console.WriteLine("No books found matching your search.");
                return;
            }

            Console.WriteLine($"\nFound {books.Count} book(s):");
            Console.WriteLine("ID | Title | Author | Year");
            Console.WriteLine("----------------------------------------");
            foreach (var b in books)
            {
                Console.WriteLine($"{b.Id} | {b.Title} | {b.Author?.FullName} | {b.PublicationYear}");
            }
        }

        static void ViewBookDetails(AppDbContext db)
        {
            int id = ReadInt("Enter book ID: ");
            var book = db.Books
                .Include(b => b.Author)
                .Include(b => b.Reviews)
                    .ThenInclude(r => r.Reader)
                .FirstOrDefault(b => b.Id == id);

            if (book == null)
            {
                Console.WriteLine("Book not found.");
                return;
            }

            Console.WriteLine($"\n=== Book Details ===");
            Console.WriteLine($"Title: {book.Title}");
            Console.WriteLine($"Author: {book.Author?.FullName}");
            Console.WriteLine($"Genre: {book.Genre}");
            Console.WriteLine($"Publication Year: {book.PublicationYear}");

            var activeBorrowing = db.Borrowings
                .Include(b => b.Reader)
                .FirstOrDefault(b => b.BookId == id && b.ReturnedAt == null);

            if (activeBorrowing != null)
            {
                Console.WriteLine($"Status: Currently borrowed by {activeBorrowing.Reader?.FullName} since {activeBorrowing.BorrowedAt:yyyy-MM-dd}");
            }
            else
            {
                Console.WriteLine("Status: Available");
            }

            if (book.Reviews != null && book.Reviews.Any())
            {
                Console.WriteLine($"\nReviews ({book.Reviews.Count}):");
                foreach (var r in book.Reviews)
                {
                    Console.WriteLine($"- {r.Reader?.FullName}: {r.Rating}★ - {r.Comment ?? "No comment"} ({r.ReviewDate:yyyy-MM-dd})");
                }
            }
        }

        // ===================== REVIEWS MENU =====================
        static void ReviewsMenu(AppDbContext db)
        {
            while (true)
            {
                Console.WriteLine("\n--- Reviews ---");
                Console.WriteLine("1) List all reviews");
                Console.WriteLine("2) Add review");
                Console.WriteLine("3) Delete review");
                Console.WriteLine("4) View reviews for a book");
                Console.WriteLine("0) Back");

                int cmd = ReadInt("Select: ");
                switch (cmd)
                {
                    case 1: ListAllReviews(db); break;
                    case 2: AddReview(db); break;
                    case 3: DeleteReview(db); break;
                    case 4: ViewBookReviews(db); break;
                    case 0: return;
                    default: Console.WriteLine("Unknown command."); break;
                }
            }
        }

        static void ListAllReviews(AppDbContext db)
        {
            var reviews = db.Reviews
                .Include(r => r.Book)
                .Include(r => r.Reader)
                .OrderByDescending(r => r.ReviewDate)
                .ToList();

            if (!reviews.Any())
            {
                Console.WriteLine("No reviews found.");
                return;
            }

            Console.WriteLine("\nID | Book | Reader | Rating | Date | Comment");
            Console.WriteLine("------------------------------------------------");
            foreach (var r in reviews)
            {
                Console.WriteLine($"{r.Id} | {r.Book?.Title} | {r.Reader?.FullName} | {r.Rating}★ | {r.ReviewDate:yyyy-MM-dd} | {r.Comment ?? "No comment"}");
            }
        }

        static void AddReview(AppDbContext db)
        {
            Console.WriteLine("\n--- Add New Review ---");

            var readers = db.Readers.OrderBy(r => r.FullName).ToList();
            if (!readers.Any())
            {
                Console.WriteLine("No readers found. Please add a reader first.");
                return;
            }

            Console.WriteLine("\nSelect reader:");
            foreach (var r in readers)
            {
                Console.WriteLine($"{r.Id}. {r.FullName}");
            }
            int readerId = ReadInt("Reader ID: ");
            if (!readers.Any(r => r.Id == readerId))
            {
                Console.WriteLine("Invalid reader ID.");
                return;
            }

            var books = db.Books.OrderBy(b => b.Title).ToList();
            if (!books.Any())
            {
                Console.WriteLine("No books found. Please add a book first.");
                return;
            }

            Console.WriteLine("\nSelect book:");
            foreach (var b in books)
            {
                Console.WriteLine($"{b.Id}. {b.Title}");
            }
            int bookId = ReadInt("Book ID: ");
            if (!books.Any(b => b.Id == bookId))
            {
                Console.WriteLine("Invalid book ID.");
                return;
            }

            bool alreadyReviewed = db.Reviews.Any(r => r.ReaderId == readerId && r.BookId == bookId);
            if (alreadyReviewed)
            {
                Console.WriteLine("This reader has already reviewed this book.");
                return;
            }

            int rating = ReadInt("Rating (1-5): ");
            if (rating < 1 || rating > 5)
            {
                Console.WriteLine("Rating must be between 1 and 5.");
                return;
            }

            string comment = ReadString("Comment (optional): ", true);

            var review = new Review
            {
                ReaderId = readerId,
                BookId = bookId,
                Rating = rating,
                Comment = string.IsNullOrWhiteSpace(comment) ? null : comment,
                ReviewDate = DateTime.Now
            };

            db.Reviews.Add(review);
            db.SaveChanges();
            Console.WriteLine("Review added successfully.");
        }

        static void DeleteReview(AppDbContext db)
        {
            int id = ReadInt("Enter review ID to delete: ");
            var review = db.Reviews.Find(id);

            if (review == null)
            {
                Console.WriteLine("Review not found.");
                return;
            }

            bool confirm = ReadBool($"Delete review? (y/n): ");
            if (confirm)
            {
                db.Reviews.Remove(review);
                db.SaveChanges();
                Console.WriteLine("Review deleted successfully.");
            }
        }

        static void ViewBookReviews(AppDbContext db)
        {
            int bookId = ReadInt("Enter book ID: ");
            var book = db.Books.Find(bookId);

            if (book == null)
            {
                Console.WriteLine("Book not found.");
                return;
            }

            var reviews = db.Reviews
                .Include(r => r.Reader)
                .Where(r => r.BookId == bookId)
                .OrderByDescending(r => r.ReviewDate)
                .ToList();

            if (!reviews.Any())
            {
                Console.WriteLine($"No reviews for {book.Title}");
                return;
            }

            Console.WriteLine($"\nReviews for {book.Title}:");
            Console.WriteLine("Rating | Reader | Date | Comment");
            Console.WriteLine("----------------------------------------");
            foreach (var r in reviews)
            {
                Console.WriteLine($"{r.Rating}★ | {r.Reader?.FullName} | {r.ReviewDate:yyyy-MM-dd} | {r.Comment ?? "No comment"}");
            }

            double avgRating = reviews.Average(r => r.Rating);
            Console.WriteLine($"\nAverage rating: {avgRating:F1}★");
        }

        // ===================== BORROWINGS MENU =====================
        static void BorrowingsMenu(AppDbContext db)
        {
            while (true)
            {
                Console.WriteLine("\n--- Borrowings ---");
                Console.WriteLine("1) List active borrowings");
                Console.WriteLine("2) Borrow a book");
                Console.WriteLine("3) Return a book");
                Console.WriteLine("4) View all borrowing history");
                Console.WriteLine("5) View overdue books (14+ days)");
                Console.WriteLine("0) Back");

                int cmd = ReadInt("Select: ");
                switch (cmd)
                {
                    case 1: ListActiveBorrowings(db); break;
                    case 2: BorrowBook(db); break;
                    case 3: ReturnBook(db); break;
                    case 4: ViewAllBorrowings(db); break;
                    case 5: ViewOverdueBooks(db); break;
                    case 0: return;
                    default: Console.WriteLine("Unknown command."); break;
                }
            }
        }

        static void ListActiveBorrowings(AppDbContext db)
        {
            var borrowings = db.Borrowings
                .Include(b => b.Reader)
                .Include(b => b.Book)
                .Where(b => b.ReturnedAt == null)
                .OrderBy(b => b.BorrowedAt)
                .ToList();

            if (!borrowings.Any())
            {
                Console.WriteLine("No active borrowings.");
                return;
            }

            Console.WriteLine("\nActive Borrowings:");
            Console.WriteLine("Reader | Book | Borrowed Date | Days Borrowed");
            Console.WriteLine("------------------------------------------------");
            foreach (var b in borrowings)
            {
                int daysBorrowed = (DateTime.Now - b.BorrowedAt).Days;
                Console.WriteLine($"{b.Reader?.FullName} | {b.Book?.Title} | {b.BorrowedAt:yyyy-MM-dd} | {daysBorrowed} days");
            }
        }

        static void BorrowBook(AppDbContext db)
        {
            Console.WriteLine("\n--- Borrow a Book ---");

            var readers = db.Readers.OrderBy(r => r.FullName).ToList();
            if (!readers.Any())
            {
                Console.WriteLine("No readers found. Please add a reader first.");
                return;
            }

            Console.WriteLine("\nSelect reader:");
            foreach (var r in readers)
            {
                Console.WriteLine($"{r.Id}. {r.FullName} ({r.LibraryCardNumber})");
            }
            int readerId = ReadInt("Reader ID: ");
            if (!readers.Any(r => r.Id == readerId))
            {
                Console.WriteLine("Invalid reader ID.");
                return;
            }

            var borrowedBookIds = db.Borrowings
                .Where(b => b.ReturnedAt == null)
                .Select(b => b.BookId)
                .ToList();

            var availableBooks = db.Books
                .Include(b => b.Author)
                .Where(b => !borrowedBookIds.Contains(b.Id))
                .OrderBy(b => b.Title)
                .ToList();

            if (!availableBooks.Any())
            {
                Console.WriteLine("No books available for borrowing.");
                return;
            }

            Console.WriteLine("\nAvailable books:");
            foreach (var b in availableBooks)
            {
                Console.WriteLine($"{b.Id}. {b.Title} by {b.Author?.FullName}");
            }

            int bookId = ReadInt("Book ID: ");
            if (!availableBooks.Any(b => b.Id == bookId))
            {
                Console.WriteLine("Invalid book ID or book is not available.");
                return;
            }

            var existingBorrowing = db.Borrowings
                .FirstOrDefault(b => b.ReaderId == readerId && b.BookId == bookId && b.ReturnedAt == null);

            if (existingBorrowing != null)
            {
                Console.WriteLine("This reader already has this book and hasn't returned it.");
                return;
            }

            var borrowing = new Borrowing
            {
                ReaderId = readerId,
                BookId = bookId,
                BorrowedAt = DateTime.Now,
                ReturnedAt = null
            };

            db.Borrowings.Add(borrowing);
            db.SaveChanges();
            Console.WriteLine("Book borrowed successfully.");
        }

        static void ReturnBook(AppDbContext db)
        {
            Console.WriteLine("\n--- Return a Book ---");

            var activeBorrowings = db.Borrowings
                .Include(b => b.Reader)
                .Include(b => b.Book)
                .Where(b => b.ReturnedAt == null)
                .ToList();

            if (!activeBorrowings.Any())
            {
                Console.WriteLine("No active borrowings.");
                return;
            }

            Console.WriteLine("\nActive borrowings:");
            foreach (var b in activeBorrowings)
            {
                Console.WriteLine($"Reader: {b.Reader?.FullName} | Book: {b.Book?.Title} | Borrowed: {b.BorrowedAt:yyyy-MM-dd}");
            }

            int readerId = ReadInt("\nEnter reader ID: ");
            int bookId = ReadInt("Enter book ID: ");

            var borrowing = db.Borrowings
                .FirstOrDefault(b => b.ReaderId == readerId && b.BookId == bookId && b.ReturnedAt == null);

            if (borrowing == null)
            {
                Console.WriteLine("No active borrowing found for this reader and book.");
                return;
            }

            borrowing.ReturnedAt = DateTime.Now;
            db.SaveChanges();

            int daysBorrowed = (DateTime.Now - borrowing.BorrowedAt).Days;
            Console.WriteLine($"Book returned successfully. Borrowed for {daysBorrowed} days.");
        }

        static void ViewAllBorrowings(AppDbContext db)
        {
            var borrowings = db.Borrowings
                .Include(b => b.Reader)
                .Include(b => b.Book)
                .OrderByDescending(b => b.BorrowedAt)
                .ToList();

            if (!borrowings.Any())
            {
                Console.WriteLine("No borrowing history.");
                return;
            }

            Console.WriteLine("\nAll Borrowing History:");
            Console.WriteLine("Reader | Book | Borrowed | Returned | Status");
            Console.WriteLine("------------------------------------------------");
            foreach (var b in borrowings)
            {
                string status = b.ReturnedAt.HasValue ? "Returned" : "Active";
                string returned = b.ReturnedAt?.ToString("yyyy-MM-dd") ?? "-";
                Console.WriteLine($"{b.Reader?.FullName} | {b.Book?.Title} | {b.BorrowedAt:yyyy-MM-dd} | {returned} | {status}");
            }
        }

        static void ViewOverdueBooks(AppDbContext db)
        {
            int maxBorrowDays = 14;
            var overdueDate = DateTime.Now.AddDays(-maxBorrowDays);

            var overdue = db.Borrowings
                .Include(b => b.Reader)
                .Include(b => b.Book)
                .Where(b => b.ReturnedAt == null && b.BorrowedAt <= overdueDate)
                .OrderBy(b => b.BorrowedAt)
                .ToList();

            if (!overdue.Any())
            {
                Console.WriteLine("No overdue books.");
                return;
            }

            Console.WriteLine("\nOverdue Books:");
            Console.WriteLine("Reader | Book | Borrowed | Days Overdue");
            Console.WriteLine("----------------------------------------");
            foreach (var b in overdue)
            {
                int daysOverdue = (DateTime.Now - b.BorrowedAt).Days - maxBorrowDays;
                Console.WriteLine($"{b.Reader?.FullName} | {b.Book?.Title} | {b.BorrowedAt:yyyy-MM-dd} | {daysOverdue} days");
            }
        }

        // ===================== HELPER METHODS =====================
        static int ReadInt(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string? input = Console.ReadLine();
                if (int.TryParse(input, out int result))
                    return result;
                Console.WriteLine("Please enter a valid number.");
            }
        }

        static string ReadString(string prompt, bool allowEmpty = false)
        {
            while (true)
            {
                Console.Write(prompt);
                string? input = Console.ReadLine()?.Trim();

                if (string.IsNullOrEmpty(input))
                {
                    if (allowEmpty)
                        return string.Empty;
                    Console.WriteLine("Value cannot be empty.");
                }
                else
                {
                    return input;
                }
            }
        }

        static bool ReadBool(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string? input = Console.ReadLine()?.Trim().ToLower();

                if (input == "y" || input == "yes")
                    return true;
                if (input == "n" || input == "no")
                    return false;

                Console.WriteLine("Please enter 'y' or 'n'.");
            }
        }
    }
}