using Librarian.interfaces;
using Librarian.models;

namespace Librarian.core
{
    public class MapperXml : IDataMapping
    {
        public List<BookModel> ToDomain(List<BookXmlDto> dto)
        {
            List<BookModel> books = new();
            foreach (var book in dto)
            {
                try
                {
                    BookModel newBook = new BookModel(
                        title: book.Title,
                        author: book.Author,
                        pages: book.Pages
                        );

                    books.Add(newBook);
                }
                catch (ArgumentNullException ex)
                {
                    throw new InvalidDataException("Invalid data in XML-file", ex);
                }
                catch (ArgumentOutOfRangeException ex)
                {
                    throw new InvalidDataException("Invalid data in XML-file", ex);
                }
                catch (ArgumentException ex)
                {
                    throw new InvalidDataException("Invalid data in XML-file", ex);
                }
            }
            return books;
            }

        public List<BookXmlDto> ToDto(List<BookModel> books)
        {
            List<BookXmlDto> dto = new();
            foreach(var book in books)
            {
                BookXmlDto newBook = new BookXmlDto(
                    title: book.Title,
                    author: book.Author,
                    pages: book.Pages
                    );

                dto.Add(newBook);
            }
            return dto;
        }
    }
}
