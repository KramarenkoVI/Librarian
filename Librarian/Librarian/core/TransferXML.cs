using Librarian.models;
using Librarian.interfaces;
using System.Xml.Serialization;

namespace Librarian.core
{
    public class TransferXML : IDataTransfer
    {
        private readonly IDataMapping _mapper;
        public TransferXML(IDataMapping mapper)
        {
            if(mapper is null)
                throw new ArgumentNullException(nameof(mapper),"Mapper is null");

            _mapper = mapper;
        }

        public List<BookModel> GetData(string filePath)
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
            }

            try
            {
                List<BookModel> books = _mapper.ToDomain(data.Books);
                return books;
            }
            catch (InvalidDataException ex)
            {
                throw new InvalidDataException("Invalid data in XML-file", ex);
            }
        }

        public void SaveData(string filePath, List<BookModel> books)
        {
            if (books is null)
                throw new ArgumentNullException(nameof(books), "The books collection cannot be null");

            List<BookXmlDto> dto = _mapper.ToDto(books);

            ListOfBooksModelXmlDto data = new ListOfBooksModelXmlDto();
            foreach (BookXmlDto book in dto)
            {
                data.Books.Add(book);
            }
            var writer = new XmlSerializer(typeof(ListOfBooksModelXmlDto));
            using StreamWriter stream = new StreamWriter(filePath);
            writer.Serialize(stream, data);
        }
    }
}
