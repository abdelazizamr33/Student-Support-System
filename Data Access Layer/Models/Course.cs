using System.ComponentModel.DataAnnotations;

namespace Data_Access_Layer;

public class Course
{
    [Key]
    public Guid CourseID { get; set; }
    public string CourseName { get; set; }
    public Category CourseCategory { get; set; }
}