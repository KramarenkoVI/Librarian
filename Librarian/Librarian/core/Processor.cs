using Librarian.models;
using Librarian.interfaces;

namespace Librarian.core
{
    public class Processor : IDataProcessor
    {
        private List<BookModel> CurrentBooks { get; set; }

        public Processor(List<BookModel> books)
        {
            CurrentBooks = books;
        }

        public List<BookModel> AddBook(BookModel book)
        {
            if (book is null)
                throw new ArgumentNullException(nameof(book), "invalid book object");

            CurrentBooks.Add(book);
            return CurrentBooks.ToList();
        }

        public List<BookModel> DeleteBook(BookModel book)
        {
            if (book is null)
                throw new ArgumentNullException(nameof(book), "invalid book object");

            BookModel? delBook = CurrentBooks.FirstOrDefault(x => x.Title == book.Title && x.Author == book.Author && x.Pages == book.Pages);

            if (delBook is null)
                return CurrentBooks.ToList();

            CurrentBooks.Remove(delBook);

            return CurrentBooks.ToList();
        }

        public List<BookModel> DeleteBook(int id)
        {
            try
            {
                CurrentBooks.RemoveAt(id);
                return CurrentBooks.ToList();
            }
            catch(ArgumentOutOfRangeException ex)
            {
                throw new ArgumentOutOfRangeException(nameof(id), id, "The specified book index is outside the valid range of the collection.");
            }
        }

        public List<BookModel> SearchBooks(string searchString)
        {
            if (string.IsNullOrEmpty(searchString))
                return new List<BookModel>();

            searchString = searchString.ToLower();
            List<BookModel> searchResult = CurrentBooks.Where(books => books.Title.ToLower().Contains(searchString)).ToList();
            return searchResult;
        }

        public List<BookModel> SortBooks(List<BookModel> list)
        {
            List<BookModel> sortedData = list.OrderBy(books => books.Author).ThenBy(books => books.Title).ToList();
            return sortedData;
        }

        public List<BookModel> SortBooks()
        {
            CurrentBooks = CurrentBooks.OrderBy(books => books.Author).ThenBy(books => books.Title).ToList();
            return CurrentBooks.ToList();
        }

        public List<BookModel> ViewList()
        {
            return CurrentBooks.ToList();
        }
    }
}
