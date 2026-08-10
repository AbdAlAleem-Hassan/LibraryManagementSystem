using Library.DAL.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Library.DAL.Data.Configurations
{
	internal class MemberConfigurations : IEntityTypeConfiguration<Member>
	{
		public void Configure(EntityTypeBuilder<Member> builder)
		{
			builder.Property(m => m.Name).HasMaxLength(50).IsRequired(); 
			builder.Property(m => m.Email).HasMaxLength(100).IsRequired(); 
			builder.Property(m => m.PhoneNumber).HasMaxLength(11).IsRequired(); 
			builder.Property(m => m.Address).HasMaxLength(100);

			builder.Property(m => m.MembershipDate)
				.HasDefaultValueSql("CURRENT_TIMESTAMP");

			builder.Property(m => m.Status)
				.HasConversion<string>();

			builder.ToTable(t => t.HasCheckConstraint("CK_Member_Email", "[Email] LIKE '%_@__%.__%'")); 
			builder.ToTable(t => t.HasCheckConstraint("CK_Member_Phone", "length([PhoneNumber]) = 11 AND [PhoneNumber] LIKE '01%'"));
		}
	}
}
