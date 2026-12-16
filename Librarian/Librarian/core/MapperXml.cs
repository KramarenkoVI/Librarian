using Librarian.interfaces;
using Librarian.models;

namespace Librarian.core
{
    public class MapperXml : IDataMapping
    {
        public List<BookModel> ToDomain(List<BookXmlDto> dto)
        {
            if (dto is null)
                throw new ArgumentNullException(nameof(dto), "Collection of books is null");

            List<BookModel> books = new();
            foreach (var book in dto)
            {
                try
                {
                    if (book is null)
                        throw new ArgumentNullException("book", "Book is null");

                    BookModel newBook = new BookModel(
                        title: book.Title,
                        author: book.Author,
                        pages: book.Pages
                        );

                    books.Add(newBook);

                }
                catch (ArgumentException ex)
                {
                    throw new InvalidDataException("Unable to map DTO to domain model", ex);
                }

            }
            return books;
        }

        public List<BookXmlDto> ToDto(List<BookModel> books)
        {
            if (books is null)
                throw new ArgumentNullException(nameof(books), "Collection of books is null");

            List<BookXmlDto> dto = new();
            foreach(var book in books)
            {
                try
                {
                    if (book is null)
                        throw new ArgumentNullException("book", "Book is null");

                    BookXmlDto newBook = new BookXmlDto(
                        title: book.Title,
                        author: book.Author,
                        pages: book.Pages
                        );

                    dto.Add(newBook);
                }
                catch(ArgumentException ex)
                {
                    throw new InvalidDataException("Unable to map domain to DTO model", ex);
                }
            }
            return dto;
        }
    }
}
