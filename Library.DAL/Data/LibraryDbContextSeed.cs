using Library.DAL.Entities;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Library.DAL.Data
{
	public class LibraryDbContextSeed
	{
		public static void Seed(LibraryDbContext dbContext)
		{
			if (!dbContext.Authors.Any())
			{
				var authorsData = File.ReadAllText(@"D:\College\4Year Sem2\Windows Programming 2\Final Project\Library Management System\Library.DAL\Data\DataSeed\Authors.json");
				var authors = JsonSerializer.Deserialize<List<Author>>(authorsData);

				if (authors?.Count > 0)
				{
					dbContext.Authors.AddRange(authors);
					dbContext.SaveChanges();
				}
			}

			if (!dbContext.Categories.Any())
			{
				var categoriesData = File.ReadAllText(@"D:\College\4Year Sem2\Windows Programming 2\Final Project\Library Management System\Library.DAL\Data\DataSeed\Categories.json");
				var categories = JsonSerializer.Deserialize<List<Category>>(categoriesData);

				if (categories?.Count > 0)
				{
					dbContext.Categories.AddRange(categories);
					dbContext.SaveChanges();
				}
			}

			if (!dbContext.Members.Any())
			{
				var options = new JsonSerializerOptions
				{
					PropertyNameCaseInsensitive = true 
				};
				
				options.Converters.Add(new JsonStringEnumConverter());
				
				var membersData = File.ReadAllText(@"D:\College\4Year Sem2\Windows Programming 2\Final Project\Library Management System\Library.DAL\Data\DataSeed\Members.json");
				var members = JsonSerializer.Deserialize<List<Member>>(membersData, options);

				if (members?.Count > 0)
				{
					dbContext.Members.AddRange(members);
					dbContext.SaveChanges();
				}
			}

			if (!dbContext.Books.Any())
			{
				var booksData = File.ReadAllText(@"D:\College\4Year Sem2\Windows Programming 2\Final Project\Library Management System\Library.DAL\Data\DataSeed\Books.json");
				var books = JsonSerializer.Deserialize<List<Book>>(booksData);

				if (books?.Count > 0)
				{
					dbContext.Books.AddRange(books);
					dbContext.SaveChanges();
				}
			}
		}
	}
}
