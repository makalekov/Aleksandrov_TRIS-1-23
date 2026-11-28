using System.ComponentModel.DataAnnotations;

namespace backend.Dtos;

public class LoginRequest
{
    [Required, StringLength(50, MinimumLength = 1)]
    public string Login { get; set; } = string.Empty;

    [Required, StringLength(200, MinimumLength = 1)]
    public string Password { get; set; } = string.Empty;
}
