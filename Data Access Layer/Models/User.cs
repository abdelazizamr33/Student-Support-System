using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace Data_Access_Layer;

public class User
{
    [Key]
    public Guid UserID { get; set; }
    public string Name { get; set; }
    public string ProfilePhoto { get; set; }
    public string UserName { get; set; }
    [EmailAddress]
    public string Email { get; set; }
    [PasswordPropertyText]
    public string Password { get; set; }
    [Phone]
    public string PhoneNumber { get; set; }
    public DateOnly BirthDate { get; set; }
    public List<Group> Groups { get; set; }
}