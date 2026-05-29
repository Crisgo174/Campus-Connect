namespace WebApplication1.Models
{
    public class User
    {
        public int Id { get; set; } // Primary Key
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;

        // This allows to distinguish between students and admins
       
        public string Role { get; set; } = "Student"; 
    }
}