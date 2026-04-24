public class LoanDto
{
    public int Id { get; set; }
    public int BookId { get; set; }
    public int MemberId { get; set; }
    public string BookTitle { get; set; } = null!;
    public string MemberName { get; set; } = null!;
    public DateTime BorrowedAt { get; set; }
    public DateTime DueDate { get; set; }
}