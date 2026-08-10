using Library.DAL.Entities.Enums;

namespace Library.DAL.Entities
{
	public class Fine
	{
		public int Id { get; set; }
		public decimal Amount { get; set; }
		public DateTime IssuedDate { get; set; }
		public DateTime? PaidDate { get; set; }
		public FineStatus Status { get; set; }

		public int LoanId { get; set; }
		public Loan Loan { get; set; }
	}
}