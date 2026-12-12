using Librarian.interfaces;
using Librarian.models;

namespace Librarian.core
{
    public class MapperXml : IDataMapping
    {
        public List<BookModel> ToDomain(List<BookXmlDto> dto)
        {
            try
            {
                List<BookModel> books = new();
                foreach (var book in dto)
                {
                    if (BookModel.IsBookValid(book.Title, book.Author, book.Pages))
                    {
                        BookModel newBook = new BookModel(
                            title: book.Title,
                            author: book.Author,
                            pages: book.Pages
                            );

                        books.Add(newBook);
                    }
                    else
                        throw new InvalidDataException("Invalid data in XML-file");
                }
                return books;
            }
            catch (Exception ex)
            {
                throw;
            }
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
