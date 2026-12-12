using System.Diagnostics.CodeAnalysis;
using System.Xml.Serialization;

namespace Librarian.models
{
    public class BookXmlDto : IEquatable<BookXmlDto>
    {
        private string _title = string.Empty;
        private string _author = string.Empty;
        private int _pages;

        [XmlElement("title")]
        public required string Title
        {
            get => _title;
            set => _title = value;

        }
        [XmlElement("author")]
        public required string Author
        {
            get => _author;
            set => _author = value;
        }
        [XmlElement("pages")]
        public required int Pages
        {
            get => _pages;
            set => _pages = value;
        }

        public override bool Equals(object? obj) => Equals(obj as BookXmlDto);

        public override int GetHashCode()
        {
            var hash = new HashCode();
            hash.Add(Title, StringComparer.OrdinalIgnoreCase);
            hash.Add(Author, StringComparer.OrdinalIgnoreCase);
            hash.Add(Pages);

            return hash.ToHashCode();
        }

        public static bool operator ==(BookXmlDto book1, BookXmlDto book2)
        {
            if (book1 is null)
                return book2 is null;

            return book1.Equals(book2);
        }

        public static bool operator !=(BookXmlDto book1, BookXmlDto book2)
        {
            if (book1 is null)
                return book2 is not null;

            return !book1.Equals(book2);
        }

        [SetsRequiredMembers]
        public BookXmlDto(string title, string author, int pages)
        {
            Title = title;
            Author = author;
            Pages = pages;
        }

        public BookXmlDto() { }

        public bool Equals(BookXmlDto? book)
        {
            if (book == null)
                return false;

            return string.Equals(book.Title, Title, StringComparison.OrdinalIgnoreCase) &&
                string.Equals(book.Author, Author, StringComparison.OrdinalIgnoreCase) &&
                book.Pages == Pages;
        }
    }
}
