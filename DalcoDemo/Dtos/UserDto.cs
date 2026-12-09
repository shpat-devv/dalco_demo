namespace DalcoDemo.Dtos;

//id, name, email, hashed pass, role
public class UserRegisterDto
{
    public required string Username { get; set; }
    public required string Email { get; set; }
    public required string Password { get; set; }
    
    public bool IsValid => !string.IsNullOrEmpty(Username) && !string.IsNullOrEmpty(Email) && !string.IsNullOrEmpty(Password);
}

public class UserLoginDto
{
    public required string UsernameOrEmail { get; set; }
    public required string Password { get; set; }
}
