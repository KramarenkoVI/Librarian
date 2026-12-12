using Librarian.models;

namespace Librarian.interfaces
{
    public interface IDataMapping
    {
        List<BookModel> ToDomain(List<BookXmlDto> dto);
        List<BookXmlDto> ToDto(List<BookModel> books);
    }
}
