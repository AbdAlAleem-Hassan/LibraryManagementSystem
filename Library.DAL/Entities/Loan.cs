using Library.DAL.Entities.Enums;
using static System.Net.WebRequestMethods;

namespace Library.DAL.Entities
{
	public class Loan
	{
		public int Id { get; set; }
		public DateTime LoanDate { get; set; }
		public LoanStatus Status { get; set; }

		public Fine Fine { get; set; } // One-to-One
		public ICollection<MemberLoan> MemberLoans { get; set; } = new List<MemberLoan>();
	}
}
