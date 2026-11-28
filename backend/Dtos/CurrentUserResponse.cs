namespace backend.Dtos;

public class CurrentUserResponse
{
    public int Id { get; set; }
    public string Login { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
}
