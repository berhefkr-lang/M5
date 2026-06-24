namespace TmsApi.DTOs;

public class CourseEnrollmentSummary
{
    public string CourseTitle { get; set; } = string.Empty;

    public int EnrollmentCount { get; set; }
}