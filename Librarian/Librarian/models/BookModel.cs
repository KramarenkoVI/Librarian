using System.Diagnostics.CodeAnalysis;
using System.Xml.Serialization;

namespace Librarian.models
{
    public class BookModel : IEquatable<BookModel>
    {
        private string _title = string.Empty;
        private string _author = string.Empty;
        private int _pages;

        public required string Title
        {
            get => _title;
            set
            {
                if (value is null)
                    throw new ArgumentNullException(nameof(Title));
                if(string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Title is invalid", nameof(Title));

                _title = value;
            }

        }

        public required string Author
        {
            get => _author;
            set
            {
                if (value is null)
                    throw new ArgumentNullException(nameof(Author));
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Author is invalid", nameof(Author));

                _author = value;
            }
        }

        public required int Pages
        {
            get => _pages;
            set
            {
                if (value < 1)
                    throw new ArgumentOutOfRangeException(nameof(Pages));

                _pages = value;
            }
        }

        public override bool Equals(object? obj) => Equals(obj as BookModel);

        public override int GetHashCode()
        {
            var hash = new HashCode();
            hash.Add(Title, StringComparer.OrdinalIgnoreCase);
            hash.Add(Author, StringComparer.OrdinalIgnoreCase);
            hash.Add(Pages);

            return hash.ToHashCode();
        }

        public static bool operator ==(BookModel book1, BookModel book2)
        {
            if (book1 is null)
                return book2 is null;

            return book1.Equals(book2);
        }

        public static bool operator !=(BookModel book1, BookModel book2)
        {
            if (book1 is null)
                return book2 is not null;

            return !book1.Equals(book2);
        }

        [SetsRequiredMembers]
        public BookModel(string title, string author, int pages)
        {
            Title = title;
            Author = author;
            Pages = pages;
        }

        public BookModel() { }

        public static bool IsBookValid(string title, string author, int pages)
        {
            if (string.IsNullOrWhiteSpace(title) || string.IsNullOrWhiteSpace(author) || pages < 1)
                return false;

            return true;
        }

        public static bool IsBookValid(BookModel book)
        {
            if (book == null || string.IsNullOrWhiteSpace(book.Title) || string.IsNullOrWhiteSpace(book.Author) || book.Pages < 1)
                return false;

            return true;
        }

        public bool Equals(BookModel? book)
        {
            if(book == null)
                return false;

            return string.Equals(book.Title, Title, StringComparison.OrdinalIgnoreCase) &&
                string.Equals(book.Author, Author, StringComparison.OrdinalIgnoreCase) &&
                book.Pages == Pages;
        }
    }
}
