using Library.DAL.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Library.DAL.Data.Configurations
{
	public class FineConfigurations : IEntityTypeConfiguration<Fine>
	{
		public void Configure(EntityTypeBuilder<Fine> builder)
		{
			builder
				.Property(f => f.Amount)
				.HasColumnType("decimal(6,2)"); 
			
			builder
				.Property(f => f.IssuedDate)
				.HasDefaultValueSql("CURRENT_TIMESTAMP"); 
			
			builder
				.Property(f => f.Status)
				.HasConversion<string>(); 

			
			builder.HasOne(f => f.Loan)
			 .WithOne(l => l.Fine)
			 .HasForeignKey<Fine>(f => f.LoanId);
		}
	}
}
