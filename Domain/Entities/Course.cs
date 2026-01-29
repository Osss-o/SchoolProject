using Domain.Entities.Enum;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class Course
    {
        public int Id { get; set; }
        [Required]
        [MaxLength(100)]
        public string Title { get; set; }
        public ProgramEnum Program { get; set; }
        public AcademicStageEnum AcademicStage { get; set; }
        public CategoryEnum Category { get; set; }
        public int TeacherId { get; set; }
        public Teacher Teacher { get; set; }
        public DateTime CreatedAt { get; set; }
        public ICollection<Grade> Grades { get; set; }
        public ICollection<StudentCourse>StudentCourses { get; set; }
    }
}
