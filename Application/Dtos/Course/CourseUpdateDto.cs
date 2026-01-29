using Domain.Entities.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Dtos.Course
{
    public class CourseUpdateDto
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public int? Credits { get; set; }
        public int? StageId { get; set; }
        public int? BranchId { get; set; }
        public int? TeacherId { get; set; }
        public ProgramEnum? Program { get; set; }


    }

}
