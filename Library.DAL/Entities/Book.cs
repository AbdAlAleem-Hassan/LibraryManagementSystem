namespace Library.DAL.Entities
{
	public class Book
	{
		public int Id { get; set; }
		public string Title { get; set; }
		public decimal Price { get; set; }
		public int PublicationYear { get; set; }
		public int AvailableCopies { get; set; }
		public int TotalCopies { get; set; }

		public int AuthorId { get; set; }
		public Author Author { get; set; }
		public int CategoryId { get; set; }
		public Category Category { get; set; }
		public ICollection<MemberLoan> MemberLoans { get; set; } = new List<MemberLoan>();
	}
}
