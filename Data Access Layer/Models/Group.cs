using System.ComponentModel.DataAnnotations;
using Student_Support_Utilities_System.DTOs;

namespace Data_Access_Layer;

public class Group
{
    [Key]
    public Guid GroupID { get; set; }
    public string GroupCode { get; set; }
    public string GroupName { get; set; }
    public string GroupPhoto { get; set; }
    public Category GroupCategory { get; set; }
    public List<Course> Courses { get; set; }
    public List<User> Members { get; set; }
}