using Library.DAL.Entities.Enums;

namespace Library.DAL.Entities
{
	public class Member
	{
		public int Id { get; set; }
		public string Name { get; set; }
		public string Email { get; set; }
		public string PhoneNumber { get; set; }
		public string Address { get; set; }
		public DateTime MembershipDate { get; set; }
		public MemberStatus Status { get; set; }

		public ICollection<MemberLoan> MemberLoans { get; set; } = new List<MemberLoan>();
	}
}
