using Domain.Entities.Enum;

namespace Application.Dtos.Student
{
    public class StudentFilterDto
    {
        public string? FullName { get; set; }
        public string? NationalId { get; set; }
        public DateTime? BirthDate { get; set; }
        public GradeLevelEnum? GradeLevel { get; set; }
        public AcademicStageEnum? Stage { get; set; }
        public BranchEnum? Branch { get; set; }
        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }
        public ProgramEnum? Program { get; set; }
        public GenderEnum? Gender { get; set; }
    }
}
