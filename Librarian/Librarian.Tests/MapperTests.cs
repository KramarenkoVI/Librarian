using Librarian.core;
using Librarian.interfaces;
using Librarian.models;

namespace Librarian.Tests
{
    public class MapperTests
    {
        [Fact]
        public void FromDtoToDomain()
        {
            IDataMapping mapper = new MapperXml();
            List<BookXmlDto> dto = CreateTestListDto();
            List<BookModel> stableDomain = CreateTestListDomain();

            var domain = mapper.ToDomain(dto);

            Assert.True(domain is List<BookModel>);
            Assert.True(stableDomain.SequenceEqual(domain));
        }

        [Theory]
        [InlineData(null, "Arthur Conan Doyle", 464)]
        [InlineData("The Hound of the Baskervilles", null, 464)]
        [InlineData("The Hound of the Baskervilles", "Arthur Conan Doyle", -22)]
        [InlineData("", "Arthur Conan Doyle", 464)]
        [InlineData("The Hound of the Baskervilles", "", 464)]
        [InlineData(" ", "Arthur Conan Doyle", 464)]
        [InlineData("The Hound of the Baskervilles", " ", 464)]
        public void WrongFromDtoToDomain(string? title, string? author, int pages)
        {
            IDataMapping mapper = new MapperXml();
            List<BookXmlDto> list = new()
            {
                new(title, author, pages)
            };

            var exception = Assert.Throws<InvalidDataException>(() => mapper.ToDomain(list));
            Assert.Equal("Invalid data in XML-file", exception.Message);
        }

        [Fact]
        public void DomainToDto()
        {
            IDataMapping mapper = new MapperXml();
            List<BookXmlDto> stableDto = CreateTestListDto();
            List<BookModel> domain = CreateTestListDomain();

            var dto = mapper.ToDto(domain);

            Assert.True(dto is List<BookXmlDto>);
            Assert.True(stableDto.SequenceEqual(dto));
        }

        #region Helpers
        private List<BookModel> GetTestData()
        {
            IDataTransfer delivery = new TransferXML(new MapperXml());
            return delivery.GetData(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "TestsData", "TestListOfBooks.xml"));
        }

        private List<BookXmlDto> CreateTestListDto()
        {
            return new()
            {
                new BookXmlDto("The Hound of the Baskervilles", "Arthur Conan Doyle", 464),
                new BookXmlDto("Frankenstein","Mary Shelley",495)
            };
        }

        private List<BookModel> CreateTestListDomain()
        {
            return new()
            {
                new BookModel("The Hound of the Baskervilles", "Arthur Conan Doyle", 464),
                new BookModel("Frankenstein","Mary Shelley",495)
            };
        }
        #endregion
    }
}
