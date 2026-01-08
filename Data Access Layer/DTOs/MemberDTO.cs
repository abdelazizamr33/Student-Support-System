using Data_Access_Layer.enums;

namespace Student_Support_Utilities_System.DTOs;

public class MemberDTO
{
    
    public string Name { get; set; }
    public string ProfilePhoto { get; set; }
    public string UserName { get; set; }
    public float GPA { get; set; }
    public int Rank { get; set; }
    public Role Role { get; set; }
}