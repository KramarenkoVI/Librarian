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

                var reader = new XmlSerializer(typeof(ListOfBooksModelXmlDto));
                using var stream = File.OpenRead(filePath);
                ListOfBooksModelXmlDto data;
                try
                {
                    data = (ListOfBooksModelXmlDto)reader.Deserialize(stream);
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

                    if (!BookXmlDto.IsBookValid(book.Title, book.Author, book.Pages))
                        throw new InvalidDataException("Invalid data in XML-file");
                }

                IDataMapping mapper = new Mapper();
                List<BookModel> books = mapper.ToPullBooksXml(data.Books);

                return books;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void SaveData(string filePath, List<BookModel> books)
        {
            try
            {
                if (books is null)
                    throw new ArgumentNullException(nameof(books), "The books collection cannot be null");

                IDataMapping mapper = new Mapper();
                List<BookXmlDto> dto = mapper.ToPushBooksXml(books);

                ListOfBooksModelXmlDto data = new ListOfBooksModelXmlDto();
                foreach (BookXmlDto book in dto)
                {
                    data.Books.Add(book);
                }
                var writer = new XmlSerializer(typeof(ListOfBooksModelXmlDto));
                using StreamWriter stream = new StreamWriter(filePath);
                writer.Serialize(stream, data);
            }
            catch (Exception ex)
            {
                throw;
            }
        }
    }
}
