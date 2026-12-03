using Librarian.models;

namespace Librarian.interfaces
{
    public interface IDataMapping
    {
        List<BookModel> ToPullBooksXml(List<BookXmlDto> dto);
        List<BookXmlDto> ToPushBooksXml(List<BookModel> books);
    }
}
