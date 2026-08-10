using Library.DAL.Entities;
using Library.DAL.Entities.Enums;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Library.DAL.Data.Repositories
{
	public class LibraryRepository
	{
		private readonly LibraryDbContext dbContext;
		
		public LibraryRepository()
		{
			dbContext = new LibraryDbContext();
		}
		#region Some Business Logic


		public object GetActiveLoansForDisplay()
		{
			return dbContext.MemberLoans
				.Where(ml => ml.ReturnDate == null)
				.Select(ml => new
				{
					MemberName = ml.Member.Name,
					BookTitle = ml.Book.Title,
					LoanDate = ml.Loan.LoanDate,
					DueDate = ml.DueDate
				})
				.ToList();
		}

		// 1. Retrieve the book title, its category title, and the author’s full name (Price > limit)
		public object GetExpensiveBooks(decimal minPrice = 300)
		{
			return dbContext.Books
				.Where(b => b.Price > minPrice)
				.Select(b => new
				{
					BookTitle = b.Title,
					CategoryTitle = b.Category.Title,
					AuthorFullName = b.Author.FirstName + " " + b.Author.LastName,
					Price = b.Price
				})
				.ToList();
		}

		// 2. Retrieve All Authors And His/Her Books if Exists
		public List<Author> GetAllAuthorsWithBooks()
		{
			return dbContext.Authors
				.Include(a => a.Books)
				.ToList();
		}

		// 3. Borrow Book (Dynamic)
		public void BorrowBook(int memberId, int bookId, int borrowDays)
		{
			// 1. Check if member exists
			var member = dbContext.Members.Find(memberId);
			if (member == null)
				throw new Exception("Member not found in the system.");

			if (member.Status == MemberStatus.Suspended)
				throw new Exception("Cannot process loan: This member is suspended.");

			// 2. Check if book exists and has available copies
			var book = dbContext.Books.Find(bookId);
			if (book == null)
				throw new Exception("Book not found in the system.");

			if (book.AvailableCopies <= 0)
				throw new Exception("No available copies for this book at the moment.");

			// 3. Create Loan record
			var loan = new Loan
			{
				LoanDate = DateTime.Now,
				Status = LoanStatus.Borrowed
			};
			dbContext.Loans.Add(loan);
			dbContext.SaveChanges();

			// 4. Link in the associative entity (MemberLoan)
			var memberLoan = new MemberLoan
			{
				MemberId = memberId,
				BookId = bookId,
				LoanId = loan.Id,
				DueDate = DateTime.Now.AddDays(borrowDays)
			};
			dbContext.MemberLoans.Add(memberLoan);

			// 5. Deduct one copy from available copies
			book.AvailableCopies -= 1;

			dbContext.SaveChanges();
		}

		// 4. Return Book 
		public decimal ReturnBook(int memberId, int bookId, DateTime actualReturnDate)
		{
			// Find the open loan record for this specific member and book
			var memberLoan = dbContext.MemberLoans
				.Include(ml => ml.Loan)
				.FirstOrDefault(ml => ml.MemberId == memberId && ml.BookId == bookId && ml.ReturnDate == null);

			if (memberLoan == null)
				throw new Exception("No active loan record found for this member and book.");

			// Register the return date and update status
			memberLoan.ReturnDate = actualReturnDate;
			memberLoan.Loan.Status = LoanStatus.Returned;

			// Return the copy to the library
			var book = dbContext.Books.Find(bookId);
			if (book != null)
				book.AvailableCopies += 1;

			decimal calculatedFine = 0m;
			// Calculate fine dynamically if overdue
			if (actualReturnDate > memberLoan.DueDate)
			{
				var delayDays = (actualReturnDate - memberLoan.DueDate).Days;
				decimal finePerDay = 10m;

				calculatedFine = delayDays * finePerDay;
				var fine = new Fine
				{
					Amount = calculatedFine,
					IssuedDate = DateTime.Now,
					Status = FineStatus.Pending,
					LoanId = memberLoan.LoanId
				};
				dbContext.Fines.Add(fine);

				// Suspend the member due to unpaid fines
				var member = dbContext.Members.Find(memberId);
				if (member != null) member.Status = MemberStatus.Suspended;
			}

			dbContext.SaveChanges();
			return calculatedFine;
		}
		public void PayMemberFines(int memberId)
		{
			var pendingFines = dbContext.Fines
				.Where(f => f.Status == FineStatus.Pending &&
							dbContext.MemberLoans.Any(ml => ml.LoanId == f.LoanId && ml.MemberId == memberId))
				.ToList();

			if (!pendingFines.Any())
				throw new Exception("This member has no pending fines.");

			foreach (var fine in pendingFines)
			{
				fine.Status = FineStatus.Paid;
				fine.PaidDate = DateTime.Now; 
			}

			var member = dbContext.Members.Find(memberId);
			if (member != null)
			{
				member.Status = MemberStatus.Active;
			}

			dbContext.SaveChanges();
		}

		// 5. Retrieve all members who currently have active loans
		public List<Member> GetMembersWithActiveLoans()
		{
			return dbContext.MemberLoans
				.Where(ml => ml.ReturnDate == null)
				.Select(ml => ml.Member)
				.Distinct()
				.ToList();
		}

		public object GetOverdueLoans()
		{
			return dbContext.MemberLoans
				.Where(ml => ml.ReturnDate == null && ml.DueDate < DateTime.Now)
				.Select(ml => new
				{
					MemberName = ml.Member.Name,
					Phone = ml.Member.PhoneNumber,
					BookTitle = ml.Book.Title,
					DueDate = ml.DueDate,
					DelayDays = (DateTime.Now - ml.DueDate).Days
				})
				.ToList();
		}

		public object GetMostPopularBooks()
		{
			return dbContext.Books
				.Select(b => new
				{
					BookTitle = b.Title,
					TotalCopies = b.TotalCopies,
					Available = b.AvailableCopies,
					BorrowCount = b.MemberLoans.Count
				})
				.OrderByDescending(b => b.BorrowCount)
				.Take(10)
				.ToList();
		}
		public List<Book> GetBooksByCategoryId(int categoryId)
		{
			return dbContext.Books
				.Where(b => b.CategoryId == categoryId && b.AvailableCopies > 0)
				.ToList();
		}

		#endregion

		#region Book
		public List<Book> GetAllBooks()
		{
			return dbContext.Books
				.Include(b => b.Author)
				.Include(b => b.Category)
				.ToList();
		}

		public void AddBook(Book book)
		{
			// Basic business validation
			if (book.TotalCopies <= 0) 
				throw new Exception("Total copies cannot be zero or negative.");

			dbContext.Books.Add(book);
			dbContext.SaveChanges();
		}

		public void UpdateBook(Book book)
		{
			var existingBook = dbContext.Books.Find(book.Id);
			if (existingBook == null) 
				throw new Exception("Book not found.");

			int currentlyBorrowed = existingBook.TotalCopies - existingBook.AvailableCopies;

			// Update properties
			existingBook.Title = book.Title;
			existingBook.Price = book.Price;
			existingBook.PublicationYear = book.PublicationYear;
			existingBook.TotalCopies = book.TotalCopies;
			existingBook.AvailableCopies = existingBook.TotalCopies - currentlyBorrowed; 
			existingBook.AuthorId = book.AuthorId;
			existingBook.CategoryId = book.CategoryId;

			dbContext.SaveChanges();
		}

		public void DeleteBook(int bookId)
		{
			var book = dbContext.Books.Find(bookId);
			if (book == null) 
				throw new Exception("Book not found.");

			// Check if the book has active loans before deleting
			var hasActiveLoans = dbContext.MemberLoans.Any(ml => ml.BookId == bookId && ml.ReturnDate == null);
			if (hasActiveLoans) 
				throw new Exception("Cannot delete book with active loans.");

			dbContext.Books.Remove(book);
			dbContext.SaveChanges();
		}

		// 1. Get Categories for ComboBox
		public List<Category> GetAllCategories()
		{
			return dbContext.Categories.ToList();
		}

		// 2. Get Books formatted for DataGridView
		public object GetBooksForDisplay()
		{
			return dbContext.Books
				.Select(b => new
				{
					Id = b.Id, 
					Title = b.Title,
					Price = b.Price,
					Year = b.PublicationYear,
					Total = b.TotalCopies,
					Available = b.AvailableCopies,
					AuthorName = b.Author.FirstName + " " + b.Author.LastName,
					CategoryName = b.Category.Title,
					AuthorId = b.AuthorId,     
					CategoryId = b.CategoryId  
				})
				.ToList();
		}

		public List<Book> GetAllBooksOnly() => dbContext.Books.ToList();

		public object SearchBooks(string keyword)
		{
			var lowerKeyword = keyword.ToLower();
			return dbContext.Books
				.Where(b => b.Title.ToLower().Contains(lowerKeyword) ||
				b.Author.FirstName.ToLower().Contains(lowerKeyword))
				.Select(b => new
				{
					Id = b.Id,
					Title = b.Title,
					Price = b.Price,
					Year = b.PublicationYear,
					Total = b.TotalCopies,
					AuthorId = b.AuthorId,
					CategoryId = b.CategoryId
				})
				.ToList();
		}

		#endregion

		#region Member
		public object GetMembersForDisplay()
		{
			return dbContext.Members
				.Select(m => new
				{
					Id = m.Id,
					Name = m.Name,
					Email = m.Email,
					Phone = m.PhoneNumber,
					Address = m.Address,
					JoinDate = m.MembershipDate,
					Status = m.Status.ToString()
				})
				.ToList();
		}

		public void AddMember(Member member)
		{
			dbContext.Members.Add(member);
			dbContext.SaveChanges();
		}

		public void UpdateMember(Member member)
		{
			var existingMember = dbContext.Members.Find(member.Id);
			if (existingMember != null)
			{
				existingMember.Name = member.Name;
				existingMember.Email = member.Email;
				existingMember.PhoneNumber = member.PhoneNumber;
				existingMember.Address = member.Address;
				existingMember.MembershipDate = member.MembershipDate;
				existingMember.Status = member.Status;

				dbContext.SaveChanges();
			}
			else
			{
				throw new Exception("Member not found in the database.");
			}
		}

		public void DeleteMember(int memberId)
		{
			var member = dbContext.Members.Find(memberId);
			if (member != null)
			{
				var hasActiveLoans = dbContext.MemberLoans.Any(ml => ml.MemberId == memberId && ml.ReturnDate == null);
				if (hasActiveLoans)
				{
					throw new Exception("Cannot delete this member because they have unreturned books.");
				}

				dbContext.Members.Remove(member);
				dbContext.SaveChanges();
			}
			else
			{
				throw new Exception("Member not found in the database.");
			}
		}

		public List<Member> GetAllMembers() => dbContext.Members.ToList();
		#endregion
	}
}
