using Librarian.models;
using Librarian.interfaces;
using System.Text;

namespace Librarian.core
{
    public class Processor : IDataProcessor
    {
        private List<BookModel> CurrentBooks { get; set; }

        public Processor(List<BookModel> books)
        {
            if(books is null)
                throw new ArgumentNullException(nameof(books), "List of books is null.");

            foreach(BookModel book in books)
            {
                if (book is null)
                    throw new ArgumentNullException(nameof(book), "Book in list is null.");
            }

            CurrentBooks = books.ToList();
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

            CurrentBooks.Remove(book);

            return CurrentBooks.ToList();
        }

        public List<BookModel> DeleteBook(int index)
        {
            try
            {
                CurrentBooks.RemoveAt(index);
                return CurrentBooks.ToList();
            }
            catch(ArgumentOutOfRangeException)
            {
                throw new ArgumentOutOfRangeException(nameof(index), index, "The specified book index is outside the valid range of the collection.");
            }
        }

        public List<BookModel> SearchBooks(string searchString)
        {
            if (string.IsNullOrEmpty(searchString))
                return new List<BookModel>();

            List<BookModel> searchResult = CurrentBooks.Where(books => books.Title.Contains(searchString, StringComparison.OrdinalIgnoreCase)).ToList();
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
