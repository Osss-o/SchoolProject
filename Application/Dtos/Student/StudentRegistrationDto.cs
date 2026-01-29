using Domain.Entities.Enum;
using System.ComponentModel.DataAnnotations;

namespace Application.Dtos.Student
{
    public class StudentRegistrationDto
    {
        [Required]
        public int Id { get; set; }
        [Required]
        [MaxLength(250)]
        public string FullName { get; set; }
        [Required]
        [MaxLength(10)]
        [MinLength(10)]
        public string NationalId { get; set; }
        [Required]
        public DateTime BirthDate { get; set; }
        [Required]
        public double? PreviousAverage { get; set; }
        [Required]
        [EmailAddress]
        public string Email { get; set; }
        [Required]
        [MinLength(10)]
        public string PhoneNumber { get; set; }
        [Required]
        [MinLength(8)]
        public string Password { get; set; }
        public GradeLevelEnum GradeLevel { get; set; }
        [Required]
        public AcademicStageEnum Stage { get; set; }
        public BranchEnum? Branch { get; set; }
        public ProgramEnum Program { get; set; }
        public GenderEnum Gender { get; set; }

    }
}
