using Library.DAL.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Library.DAL.Data.Configurations
{
	internal class BookConfigurations : IEntityTypeConfiguration<Book>
	{
		public void Configure(EntityTypeBuilder<Book> builder)
		{
			builder.Property(b => b.Title)
				.IsRequired()
				.HasMaxLength(50);

			builder.Property(b => b.Price)
				.HasColumnType("decimal(18,2)");

			builder.ToTable(t =>
			t.HasCheckConstraint("CK_Book_PublicationYear",
			"[PublicationYear] >= 1950")
			);

			builder.ToTable(t =>
			t.HasCheckConstraint("CK_Book_AvailableCopies",
			"[AvailableCopies] <= [TotalCopies]")); 
		}
	}
}
