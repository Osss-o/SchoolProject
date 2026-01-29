using Domain.Entities.Enum;
using System.ComponentModel.DataAnnotations;

namespace Application.Dtos.Student
{
    public class StudentUpdateDto
    {
        [Required] 
        public int StudentId { get; set; }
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
        public AcademicStageEnum Stage { get; set; }
        [Required] 
        public GradeLevelEnum GradeLevel { get; set; }
        public BranchEnum? Branch { get; set; }
        [Required] 
        public ProgramEnum Program { get; set; }
        [Required]
        public GenderEnum Gender { get; set; }
        [Required]
        [EmailAddress] 
        public string Email { get; set; }
        [Required]
        [MinLength(10)] 
        public string PhoneNumber { get; set; }
    }
}
