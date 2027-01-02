namespace CommBank.Models;

public class UserResponse
{
    public string? Id { get; set; }
    public string? Name { get; set; }
    public string? Email { get; set; }
    public List<string>? AccountIds { get; set; }
    public List<string>? GoalIds { get; set; }
    public List<string>? TransactionIds { get; set; }
}