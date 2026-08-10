using Library.DAL.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace Library.DAL.Data
{
	public class LibraryDbContext : DbContext
	{
		protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
		{
			optionsBuilder.UseSqlite(@"Data Source=D:\College\4Year Sem2\Windows Programming 2\Final Project\Library Management System\Library.Presentation\LibrarySystem.db");
		}

		protected override void OnModelCreating(ModelBuilder modelBuilder)
		{
			modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
		}

		public DbSet<Author> Authors { get; set; }
		public DbSet<Category> Categories { get; set; }
		public DbSet<Book> Books { get; set; }
		public DbSet<Member> Members { get; set; }
		public DbSet<Loan> Loans { get; set; }
		public DbSet<MemberLoan> MemberLoans { get; set; }
		public DbSet<Fine> Fines { get; set; }
	}
}
