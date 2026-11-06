using Librarian.models;
using Librarian.interfaces;
using System.Xml.Serialization;

namespace Librarian.core
{
    public class TransferXML : IDataTransfer
    {
        public List<BookModel> GetData(string filePath)
        {
            try
            {
                if (!File.Exists(filePath))
                    throw new FileNotFoundException("File not found");

                var reader = new XmlSerializer(typeof(ListOfBooksModel));
                using var stream = File.OpenRead(filePath);
                ListOfBooksModel data;
                try
                {
                    data = (ListOfBooksModel)reader.Deserialize(stream);
                }
                catch (InvalidOperationException ex)
                {
                    throw new InvalidDataException($"Failed to deserialize XML data", ex);
                }

                if (data is null || data.Books is null)
                    throw new InvalidDataException("Collection of books is null");

                foreach (var book in data.Books)
                {
                    if (book is null)
                        throw new InvalidDataException("Book is null");

                    if (!BookModel.IsBookValid(book.Title, book.Author, book.Pages))
                        throw new InvalidDataException("Invalid data in XML-file");
                }

                return data.Books;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error reading data: ({ex.Message})");
                throw;
            }
        }

        public void SaveData(string filePath, List<BookModel> books)
        {
            try
            {
                if (books is null)
                    throw new ArgumentNullException(nameof(books), "The books collection cannot be null");

                ListOfBooksModel data = new ListOfBooksModel();
                foreach (BookModel book in books)
                {
                    data.Books.Add(book);
                }
                var writer = new XmlSerializer(typeof(ListOfBooksModel));
                using StreamWriter stream = new StreamWriter(filePath);
                writer.Serialize(stream, data);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving data: ({ex.Message})");
                throw;
            }
        }
    }
}
