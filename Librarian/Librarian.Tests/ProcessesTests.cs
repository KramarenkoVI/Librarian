using Librarian.models;
using Librarian.core;
using Librarian.interfaces;
using System.Text;

namespace Librarian.Tests
{
    public class ProcessesTests
    {
        [Fact]
        public void AddBookWithParamConstructor()
        {
            List<BookModel> books = GetTestData();
            IDataProcessor processor = new Processor(books);
            BookModel book = new("TestedTitle", "TestedAuthor", 80);
            processor.AddBook(book);
            books = processor.ViewList();
            Assert.Contains<BookModel>(book, books);
        }

        [Fact]
        public void AddBookWithoutParamConstructor()
        {
            List<BookModel> books = GetTestData();
            IDataProcessor processor = new Processor(books);
            BookModel book = new() { Title = "TestedTitle", Author = "TestedAuthor", Pages = 80 };
            processor.AddBook(book);
            books = processor.ViewList();
            Assert.Contains<BookModel>(book, books);
        }

        [Theory]
        [InlineData(null, "TestedAuthor", 80)]
        [InlineData("TestedTitle", null, 80)]
        public void AddNullPropertiesOfBookWithoutParamConstructor(string? title, string? author, int pages)
        {
            Assert.Throws<ArgumentNullException>(() => new BookModel() { Title = title, Author = author, Pages = pages });
        }

        [Theory]
        [InlineData(null, "TestedAuthor", 80)]
        [InlineData("TestedTitle", null, 80)]
        public void AddNullPropertiesOfBookWithParamConstructor(string? title, string? author, int pages)
        {
            Assert.Throws<ArgumentNullException>(() => new BookModel(title, author, pages));
        }

        [Theory]
        [InlineData("   ", "TestedAuthor", 80)]
        [InlineData("", "TestedAuthor", 80)]
        [InlineData(" ", "TestedAuthor", 80)]
        [InlineData("TestedTitle", "", 80)]
        [InlineData("TestedTitle", " ", 80)]
        [InlineData("TestedTitle", "    ", 80)]
        public void AddInvalidStringPropertiesOfBookWithoutParamConstructor(string title, string author, int pages)
        {
            var exceptions = Assert.Throws<ArgumentException>(() => new BookModel() { Title = title, Author = author, Pages = pages });
            Assert.Contains("is invalid", exceptions.Message);
        }

        [Theory]
        [InlineData("   ", "TestedAuthor", 80)]
        [InlineData("", "TestedAuthor", 80)]
        [InlineData(" ", "TestedAuthor", 80)]
        [InlineData("TestedTitle", "", 80)]
        [InlineData("TestedTitle", " ", 80)]
        [InlineData("TestedTitle", "    ", 80)]
        public void AddInvalidStringPropertiesOfBookWithParamConstructor(string title, string author, int pages)
        {
            var exceptions = Assert.Throws<ArgumentException>(() => new BookModel(title, author, pages));
            Assert.Contains("is invalid", exceptions.Message);
        }

        [Theory]
        [InlineData("TestedTitle", "TestedAuthor", 0)]
        [InlineData("TestedTitle", "TestedAuthor", -40)]
        public void AddInvalidIntPropertyOfBookWithoutParamConstructor(string title, string author, int pages)
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new BookModel() { Title = title, Author = author, Pages = pages });
        }

        [Theory]
        [InlineData("TestedTitle", "TestedAuthor", 0)]
        [InlineData("TestedTitle", "TestedAuthor", -40)]
        public void AddInvalidIntPropertyOfBookWithParamConstructor(string title, string author, int pages)
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new BookModel(title, author, pages));
        }

        [Fact]
        public void AddBookNull()
        {
            List<BookModel> books = GetTestData();
            IDataProcessor processor = new Processor(books);
            var exception = Assert.Throws<ArgumentNullException>(() => processor.AddBook(null));
            Assert.Contains("invalid book object", exception.Message);
        }

        [Fact]
        public void SortBooks()
        {
            List<BookModel> books = GetTestData();
            IDataProcessor processor = new Processor(books);
            IDataTransfer delivery = new TransferXML(new MapperXml());
            List<BookModel> expectedExample = delivery.GetData(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "TestsData", "TestListOfBooks(sorted).xml"));
            books = processor.SortBooks();
            var actualTitles = books.Select(book => book.Title);
            var expectedTitles = expectedExample.Select(book => book.Title);
            Assert.Equal(expectedTitles, actualTitles);
        }

        [Fact]
        public void SortCustomBooks()
        {
            List<BookModel> books = GetTestData();
            IDataProcessor processor = new Processor(books);
            IDataTransfer delivery = new TransferXML(new MapperXml());
            List<BookModel> expectedExample = delivery.GetData(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "TestsData", "TestListOfBooks(sorted).xml"));
            books = processor.SortBooks(books);
            var actualTitles = books.Select(book => book.Title);
            var expectedTitles = expectedExample.Select(book => book.Title);
            Assert.Equal(expectedTitles, actualTitles);
        }

        [Fact]
        public void SearchSingleBook()
        {
            List<BookModel> books = GetTestData();
            IDataProcessor processor = new Processor(books);
            books = processor.SearchBooks("ride and");
            BookModel result = Assert.Single<BookModel>(books);
            Assert.Equal("Pride and Prejudice", result.Title);
            Assert.Equal("Jane Austen", result.Author);
            Assert.Equal(62, result.Pages);
        }

        [Fact]
        public void SearchBooks()
        {
            List<BookModel> books = GetTestData();
            IDataProcessor processor = new Processor(books);
            books = processor.SearchBooks("and");
            Assert.Equal(8, books.Count);
        }

        [Fact]
        public void DifferentLetterCase()
        {
            List<BookModel> books = GetTestData();
            IDataProcessor processor = new Processor(books);
            var searchByLower = processor.SearchBooks("b").Select(book => book.Title);
            var searchByUpper = processor.SearchBooks("B").Select(book => book.Title);
            Assert.Equal(searchByLower, searchByUpper);
        }

        [Fact]
        public void EmptySearch()
        {
            List<BookModel> books = GetTestData();
            IDataProcessor processor = new Processor(books);
            books = processor.SearchBooks(string.Empty);
            Assert.Empty(books);
        }

        [Fact]
        public void SearchNotExist()
        {
            List<BookModel> books = GetTestData();
            IDataProcessor processor = new Processor(books);
            books = processor.SearchBooks("Murder in the Orient Express");
            Assert.Empty(books);
        }

        [Fact]
        public void DeleteBookAsObj()
        {
            List<BookModel> books = GetTestData();
            IDataProcessor processor = new Processor(books);
            BookModel delBook = books[books.Count - 1];
            books = processor.DeleteBook(delBook);
            Assert.DoesNotContain<BookModel>(delBook, books);
        }

        [Fact]
        public void DeleteBookAsNewObj()
        {
            List<BookModel> books = GetTestData();
            IDataProcessor processor = new Processor(books);
            BookModel delBook = new BookModel("The Hobbit", "J.R.R. Tolkien", 329);
            books = processor.DeleteBook(delBook);
            Assert.DoesNotContain<BookModel>(delBook, books);
        }

        [Fact]
        public void DeleteBookNull()
        {
            List<BookModel> books = GetTestData();
            IDataProcessor processor = new Processor(books);
            var exception = Assert.Throws<ArgumentNullException>(() => processor.DeleteBook(null));
            Assert.Contains("invalid book object", exception.Message);
        }

        [Fact]
        public void DeleteNonExistentBook()
        {
            List<BookModel> books = GetTestData();
            IDataProcessor processor = new Processor(books);
            BookModel delBook = new("Unknown Title", "Unknown Author", 90);
            int currentCount = books.Count;
            books = processor.DeleteBook(delBook);
            Assert.Equal(currentCount, books.Count);
        }

        [Fact]
        public void DeleteBookByIndex()
        {
            List<BookModel> books = GetTestData();
            IDataProcessor processor = new Processor(books);
            BookModel delBook = books[books.Count - 1];
            books = processor.DeleteBook(books.Count - 1);
            Assert.DoesNotContain<BookModel>(delBook, books);
        }

        [Theory]
        [InlineData (176)]
        [InlineData (-1)]
        public void DeleteBookByWrongIndex(int index)
        {
            List<BookModel> books = GetTestData();
            IDataProcessor processor = new Processor(books);
            var exception = Assert.Throws<ArgumentOutOfRangeException>(()=> processor.DeleteBook(index));
            Assert.Contains("The specified book index is outside the valid range of the collection.", exception.Message);
        }

        [Fact]
        public void Compare()
        {
            List<BookModel> books = new()
            {
                new BookModel("The Hound of the Baskervilles", "Arthur Conan Doyle", 464),
                new BookModel("Frankenstein","Mary Shelley",495)
            };

            List<BookModel> altBooks = new()
            {
                new BookModel("the hound of the baskervilles", "arthur conan doyle", 464),
                new BookModel("frankenstein","mary shelley",495)
            };

            Assert.True(books[0].Equals(altBooks[0]));
            Assert.True(books[1] == altBooks[1]);
            Assert.False(books[0].Equals(altBooks[1]));
            Assert.False(books[0] != (altBooks[0]));
        }

        [Fact]
        public void CreateProcessorWithNullList()
        {
            var exception = Assert.Throws<ArgumentNullException>(() => new Processor(null));
            Assert.Equal("books", exception.ParamName);
            Assert.Contains("List of books is null.", exception.Message);
        }

        [Fact]
        public void CreateProcessorWithNullBookInList()
        {
            List<BookModel> list = GetTestData();
            list.Add(null);
            var exception = Assert.Throws<ArgumentNullException>(() => new Processor(list));
            Assert.Equal("book", exception.ParamName);
            Assert.Contains("Book in list is null.", exception.Message);
        }

        [Fact]
        public void ProcessorsListIndependent()
        {
            List<BookModel> books = GetTestData();
            IDataProcessor processor = new Processor(books);
            List<BookModel> correctList = processor.ViewList();
            books.RemoveAt(books.Count - 3);
            List<BookModel> reviewList = processor.ViewList();
            Assert.True(correctList.Count == reviewList.Count);
            for(int i = 0; i < correctList.Count; i++)
            {
                Assert.True(correctList[i].Title == reviewList[i].Title &&
                    correctList[i].Author == reviewList[i].Author &&
                    correctList[i].Pages == reviewList[i].Pages);
            }
        }


        #region Helpers
        private List<BookModel> GetTestData()
        {
            IDataTransfer delivery = new TransferXML(new MapperXml());
            return delivery.GetData(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "TestsData", "TestListOfBooks.xml"));
        }
        #endregion
    }
}
