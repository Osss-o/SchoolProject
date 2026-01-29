using Domain.Entities.Enum;
using System.ComponentModel.DataAnnotations;

namespace Domain.Entities
{
    public class Student
    {
        public int Id { get; set; }

        [MaxLength(10)]
        [Required]
        public string NationalId { get; set; }
        [Required]
        public DateTime BirthDate { get; set; }
        public GradeLevelEnum GradeLevel { get; set; }
        [Required]
        public AcademicStageEnum Stage { get; set; }
        public BranchEnum? Branch { get; set; }
        [MaxLength(250)]
        public string Address { get; set; }
        public DateTime EnrollmentDate { get; set; }
        public int? ParentId { get; set; }
        public Parent Parent { get; set; }
        public int UserId { get; set; }
        public User User { get; set; }
        public ICollection<StudentCourse> StudentCourses { get; set; }
        public ICollection<Grade> Grades { get; set; }
    }

}
