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

        public void NullFromDtoToDomain(string? title, string? author, int pages)
        {
            IDataMapping mapper = new MapperXml();
            List<BookXmlDto> list = new()
            {
                new(title, author, pages)
            };

            var exception = Assert.Throws<InvalidDataException>(() => mapper.ToDomain(list));
            Assert.Equal("Unable to map DTO to domain model", exception.Message);
            Assert.IsType<ArgumentNullException>(exception.InnerException);
        }

        [Theory]
        [InlineData("", "Arthur Conan Doyle", 464)]
        [InlineData("The Hound of the Baskervilles", "", 464)]
        [InlineData(" ", "Arthur Conan Doyle", 464)]
        [InlineData("The Hound of the Baskervilles", " ", 464)]
        public void EmptyStringFromDtoToDomain(string? title, string? author, int pages)
        {
            IDataMapping mapper = new MapperXml();
            List<BookXmlDto> list = new()
            {
                new(title, author, pages)
            };

            var exception = Assert.Throws<InvalidDataException>(() => mapper.ToDomain(list));
            Assert.Equal("Unable to map DTO to domain model", exception.Message);
            Assert.IsType<ArgumentException>(exception.InnerException);
            Assert.Contains("is invalid", exception.InnerException.Message);
        }

        [Fact]
        public void WrongPagesFromDtoToDomain()
        {
            IDataMapping mapper = new MapperXml();
            List<BookXmlDto> list = new()
            {
                new("The Hound of the Baskervilles", "Arthur Conan Doyle", -22)
            };

            var exception = Assert.Throws<InvalidDataException>(() => mapper.ToDomain(list));
            Assert.Equal("Unable to map DTO to domain model", exception.Message);
            var traceFloor = Assert.IsType<ArgumentOutOfRangeException>(exception.InnerException);
            Assert.Equal("Pages", traceFloor.ParamName);
        }

        [Fact]
        public void DomainToDto()
        {
            IDataMapping mapper = new MapperXml();
            List<BookXmlDto> stableDto = CreateTestListDto();
            List<BookModel> domain = CreateTestListDomain();

            var dto = mapper.ToDto(domain);

            Assert.True(dto is List<BookXmlDto>);
            for (int i = 0; i < dto.Count; i++)
            {
                Assert.True(dto[i].Title == stableDto[i].Title &&
                    dto[i].Author == stableDto[i].Author &&
                    dto[i].Pages == stableDto[i].Pages);
            }
        }

        [Fact]
        public void NullCollectionToDomain()
        {
            IDataMapping mapper = new MapperXml();
            List<BookXmlDto>? listNull = null;
            var exception = Assert.Throws<ArgumentNullException>(() => mapper.ToDomain(listNull));
            Assert.Contains("Collection of books is null", exception.Message);
        }

        [Fact]
        public void NullItemInCollectionToDomain()
        {
            IDataMapping mapper = new MapperXml();
            List<BookXmlDto> listWithNull = CreateTestListDto();
            listWithNull.Add(null);
            var exception = Assert.Throws<InvalidDataException>(() => mapper.ToDomain(listWithNull));
            Assert.Equal("Unable to map DTO to domain model", exception.Message);
            Assert.IsType<ArgumentNullException>(exception.InnerException);
            Assert.Contains("Book is null", exception.InnerException.Message);
        }

        [Fact]
        public void NullCollectionToDto()
        {
            IDataMapping mapper = new MapperXml();
            List<BookModel>? listNull = null;
            var exception = Assert.Throws<ArgumentNullException>(() => mapper.ToDto(listNull));
            Assert.Contains("Collection of books is null", exception.Message);
        }

        [Fact]
        public void NullItemInCollectionToDto()
        {
            IDataMapping mapper = new MapperXml();
            List<BookModel> listWithNull = CreateTestListDomain();
            listWithNull.Add(null);
            var exception = Assert.Throws<InvalidDataException>(() => mapper.ToDto(listWithNull));
            Assert.Equal("Unable to map domain to DTO model", exception.Message);
            Assert.IsType<ArgumentNullException>(exception.InnerException);
            Assert.Contains("Book is null", exception.InnerException.Message);
        }

        #region Helpers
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
