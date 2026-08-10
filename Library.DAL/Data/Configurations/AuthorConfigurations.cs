using Library.DAL.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Library.DAL.Data.Configurations
{
	public class AuthorConfigurations : IEntityTypeConfiguration<Author>
	{
		public void Configure(EntityTypeBuilder<Author> builder)
		{
			builder.Property(a => a.FirstName)
				.IsRequired()
				.HasMaxLength(20);
			
			builder.Property(a => a.FirstName)
				.IsRequired()
				.HasMaxLength(20);
		}
	}
}
