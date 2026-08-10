using System;
using System.Collections.Generic;
using System.Text;

namespace Library.DAL.Entities.Enums
{
	public enum LoanStatus
	{
		Borrowed,
		Returned,
		Overdue
	}
	public enum MemberStatus 
	{ 
		Active,
		Suspended 
	}
	public enum FineStatus 
	{ 
		Pending,
		Paid
	}
}
