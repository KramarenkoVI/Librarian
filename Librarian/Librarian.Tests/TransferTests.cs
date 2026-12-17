using Librarian.models;
using Librarian.core;
using Librarian.interfaces;
using System.Reflection.Metadata.Ecma335;

namespace Librarian.Tests;

public class TransferTests
{
    [Fact]
    public void GetData()
    {
        IDataTransfer delivery = new TransferXML(new MapperXml());
        List<BookModel> books = delivery.GetData(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "TestsData", "TestListOfBooks.xml"));
        Assert.Equal(42, books.Count);
    }

    [Fact]
    public void GetDataWrongWay()
    {
        IDataTransfer delivery = new TransferXML(new MapperXml());
        var exception = Assert.Throws<FileNotFoundException>(() => delivery.GetData(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "randomFolder", "randomFile.xml")));
        Assert.Equal("File not found", exception.Message);
    }

    [Fact]
    public void GetDataWithNullRoot()
    {
        IDataTransfer delivery = new TransferXML(new MapperXml());
        var exception = Assert.Throws<InvalidDataException>(() => delivery.GetData(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "TestsData", "TestListOfBooks(collection null).xml")));
        Assert.Equal("Collection of books is null", exception.Message);
    }

    [Fact]
    public void GetDataWithEmptyProperty()
    {
        IDataTransfer delivery = new TransferXML(new MapperXml());
        var exception = Assert.Throws<InvalidDataException>(() => delivery.GetData(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "TestsData", "TestListOfBooksWIthEmptyProperty.xml")));
        Assert.Equal("Invalid data in XML-file", exception.Message);
        Assert.IsType<InvalidDataException>(exception.InnerException);
        Assert.Equal("Unable to map DTO to domain model", exception.InnerException.Message);
        Assert.IsType<ArgumentException>(exception.InnerException.InnerException);
        Assert.Contains("is invalid", exception.InnerException.InnerException.Message);
    }

    [Fact]
    public void GetDataWithWrongPages()
    {
        IDataTransfer delivery = new TransferXML(new MapperXml());
        var exception = Assert.Throws<InvalidDataException>(() => delivery.GetData(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "TestsData", "TestListOfBooksWithWrongPages.xml")));
        Assert.Equal("Invalid data in XML-file", exception.Message);
        Assert.IsType<InvalidDataException>(exception.InnerException);
        Assert.Equal("Unable to map DTO to domain model", exception.InnerException.Message);
        var traceFloor = Assert.IsType<ArgumentOutOfRangeException>(exception.InnerException.InnerException);
        Assert.Equal("Pages", traceFloor.ParamName);
    }

    [Theory]
    [InlineData("TestListOfBooks(null title).xml")]
    [InlineData("TestListOfBooks(null author).xml")]
    [InlineData("TestListOfBooks(null pages).xml")]
    public void GetDataWithNullProperties(string file)
    {
        IDataTransfer delivery = new TransferXML(new MapperXml());
        var exception = Assert.Throws<InvalidDataException>(() => delivery.GetData(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "TestsData", file)));
        Assert.Equal("Invalid data in XML-file", exception.Message);
    }

    [Fact]
    public void GetDataWithEmptyList()
    {
        IDataTransfer delivery = new TransferXML(new MapperXml());
        List<BookModel> books = delivery.GetData(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "TestsData", "EmptyListOfBooks.xml"));
        Assert.Empty(books);
    }

    [Fact]
    public void RoundTrip()
    {
        IDataTransfer delivery = new TransferXML(new MapperXml());
        List<BookModel> books = delivery.GetData(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "TestsData", "TestListOfBooks.xml"));
        delivery.SaveData(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "TestsData", "TestListOfBooks(saved).xml"), books);
        List<BookModel> savedBooks = delivery.GetData(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "TestsData", "TestListOfBooks(saved).xml"));
        Assert.True(savedBooks.SequenceEqual(books));
        Assert.Equal(42, savedBooks.Count);
    }

    [Fact]
    public void RoundTripWithoutCustomEquality()
    {
        IDataTransfer delivery = new TransferXML(new MapperXml());
        List<BookModel> books = delivery.GetData(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "TestsData", "TestListOfBooks.xml"));
        delivery.SaveData(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "TestsData", "TestListOfBooks(saved).xml"), books);
        List<BookModel> savedBooks = delivery.GetData(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "TestsData", "TestListOfBooks(saved).xml"));
        Assert.Equal(books.Count, savedBooks.Count);
        for (int i = 0; i < savedBooks.Count; i++)
        {
            Assert.True(books[i].Title == savedBooks[i].Title &&
                books[i].Author == savedBooks[i].Author &&
                books[i].Pages == savedBooks[i].Pages);
        }
    }

    [Fact]
    public void SaveEmptyData()
    {
        IDataTransfer delivery = new TransferXML(new MapperXml());
        delivery.SaveData(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "TestsData", "TestListOfBooks(saved).xml"), new List<BookModel>());
        List<BookModel> savedBooks = delivery.GetData(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "TestsData", "TestListOfBooks(saved).xml"));
        Assert.Empty(savedBooks);
    }

    [Fact]
    public void SaveNullData()
    {
        IDataTransfer delivery = new TransferXML(new MapperXml());
        var exception = Assert.Throws<ArgumentNullException>(() => delivery.SaveData(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "TestsData", "TestListOfBooks(saved).xml"), null));
        Assert.Equal("The books collection cannot be null (Parameter 'books')", exception.Message);
    }

    [Fact]
    public void CreateTransferWithNullMapper()
    {
        var exception = Assert.Throws<ArgumentNullException>(() => new TransferXML(null));
        Assert.Equal("mapper", exception.ParamName);
        Assert.Contains("Mapper is null", exception.Message);
    }
}
