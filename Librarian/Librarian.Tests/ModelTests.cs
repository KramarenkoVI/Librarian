using Librarian.models;

namespace Librarian.Tests
{
    public class ModelTests
    {
        [Fact]
        public void NullAndNullCustomEquality()
        {
            BookModel? book1 = null;
            BookModel? book2 = null;

            Assert.True(book1 == book2);
        }

        [Fact]
        public void ObjAndNullCustomEquality()
        {
            BookModel? book1 = new BookModel("Blood of Elves", "Andrzej Sapkowski", 432);
            BookModel? book2 = null;

            Assert.True(book1 != book2);
        }

        [Fact]
        public void NullAndObjCustomEquality()
        {
            BookModel? book1 = null;
            BookModel? book2 = new BookModel("Blood of Elves", "Andrzej Sapkowski", 432);

            Assert.True(book1 != book2);
        }

        [Fact]
        public void HashCodeIsSame()
        {
            BookModel book1 = new BookModel("Blood of Elves", "Andrzej Sapkowski", 432);
            BookModel book2 = new BookModel("Blood of Elves", "Andrzej Sapkowski", 432);

            Assert.True(book1.GetHashCode() == book2.GetHashCode());
        }
    }
}
