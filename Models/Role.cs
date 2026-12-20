namespace SmartOJT.API.Models;

/// <summary>
/// Khớp với ENUM('ADMIN', 'OJT_COORDINATOR', 'LECTURER', 'COMPANY_REP', 'MENTOR', 'STUDENT') trong smartojt-docs.
/// </summary>
public enum UserRole
{
    ADMIN,
    OJT_COORDINATOR,
    LECTURER,
    COMPANY_REP,
    MENTOR,
    STUDENT
}
