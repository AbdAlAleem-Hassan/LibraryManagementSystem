using Library.DAL.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Library.DAL.Data.Configurations
{
	public class MemberLoanConfigurations : IEntityTypeConfiguration<MemberLoan>
	{
		public void Configure(EntityTypeBuilder<MemberLoan> builder)
		{
			builder.HasKey(ml => new { ml.MemberId, ml.LoanId, ml.BookId });

			
			builder.HasOne(ml => ml.Member).WithMany(m => m.MemberLoans).HasForeignKey(ml => ml.MemberId);
			builder.HasOne(ml => ml.Loan).WithMany(l => l.MemberLoans).HasForeignKey(ml => ml.LoanId);
			builder.HasOne(ml => ml.Book).WithMany(b => b.MemberLoans).HasForeignKey(ml => ml.BookId);
		}
	}
}
