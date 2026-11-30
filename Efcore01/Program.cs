using Efcore01.Model;

namespace Efcore01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using var context = new ReadMoreBooksDbContext();

            var category = new Category
            {
                Name = "Programming",
                Description = "Software engineering and backend development books",
                IsActive = true
            };

            var author = new Author
            {
                FirstName = "Robert",
                LastName = "Martin",
                Email = "unclebob@example.com",
                Bio = "Software engineer and author",
                DateOfBirth = new DateTime(1952, 12, 5)
            };

            var book = new Book
            {
                Title = "Clean Code",
                ISBN = "978-0132350884",
                Price = 450.00m,
                Pages = 464,
                PublishedYear = 2008,
                IsInStock = true,
                Author = author,
                Category = category
            };

            context.Books.Add(book);
            context.SaveChanges();

          
        }
    }
}
