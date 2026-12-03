using Librarian.interfaces;
using Librarian.models;

namespace Librarian.core
{
    public class Mapper : IDataMapping
    {
        public List<BookModel> ToPullBooksXml(List<BookXmlDto> dto)
        {
            List<BookModel> books = new(); 
            foreach (var book in dto)
            {
                BookModel newBook = new BookModel(
                    title: book.Title,
                    author: book.Author,
                    pages: book.Pages
                    );

                books.Add(newBook);
            }
            return books;
        }

        public List<BookXmlDto> ToPushBooksXml(List<BookModel> books)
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
