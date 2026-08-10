using Library.DAL.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Library.DAL.Data.Configurations
{
	public class LoanConfigurations : IEntityTypeConfiguration<Loan>
	{
		public void Configure(EntityTypeBuilder<Loan> builder)
		{
			builder.Property(l => l.LoanDate)
				.HasDefaultValueSql("CURRENT_TIMESTAMP"); 

			builder.Property(l => l.Status)
				.HasConversion<string>(); 
		}
	}
}
