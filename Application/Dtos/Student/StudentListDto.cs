using Domain.Entities.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Dtos.Student
{
    public class StudentListDto
    {
        public int StudentId { get; set; }
        public string FullName { get; set; }
        public string NationalId { get; set; }
        public DateTime BirthDate { get; set; }
        public GradeLevelEnum GradeLevel { get; set; }
        public AcademicStageEnum Stage { get; set; }
        public BranchEnum? Branch { get; set; }
        public ProgramEnum Program { get; set; }
        public GenderEnum Gender {get; set; }
        public double? PreviousAverage { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
    }
}
