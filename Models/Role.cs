namespace SmartOJT.API.Models;

/// <summary>
/// Các vai trò chính thức trong hệ thống SmartOJT (Guest truy cập public không cần đăng nhập).
/// </summary>
public enum UserRole
{
    Student = 1,
    CompanyRep = 2,
    Mentor = 3,
    Lecturer = 4,
    OjtCoordinator = 5,
    Administrator = 6
}
