using System.Xml.Serialization;

namespace Librarian.models
{
    [XmlRoot("library")]
    public class ListOfBooksModelXmlDto
    {
        [XmlElement("book")]
        public List<BookXmlDto> Books { get; set; } = new();
    }
}
