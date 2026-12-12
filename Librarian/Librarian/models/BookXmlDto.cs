using System.Diagnostics.CodeAnalysis;
using System.Xml.Serialization;

namespace Librarian.models
{
    public class BookXmlDto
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

        [SetsRequiredMembers]
        public BookXmlDto(string title, string author, int pages)
        {
            Title = title;
            Author = author;
            Pages = pages;
        }

        public BookXmlDto() { }
    }
}
