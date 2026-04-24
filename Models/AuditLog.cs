namespace LibrayAPI.Models;

public class AuditLog
{
    public int Id { get; set; }
    public string EntityName { get; set; } = null!;
    public string Action { get; set; } = null!;
    public DateTime OccurredAt { get; set; }
}
