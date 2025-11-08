namespace WebApplication17.Models;

public class User
{
    public int Id { get; set; }
    public string FullName { get; set; }

    // FOR AUTH
    public string Email { get; set; }
    public string Password { get; set; } // to be hashed

    // For Verification
    public bool HasConfirmed { get; set; }
    public string? ConfirmationCode { get; set; } 

}
