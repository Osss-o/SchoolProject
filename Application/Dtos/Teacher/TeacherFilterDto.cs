using Domain.Entities.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Dtos.Teacher
{
    public class TeacherFilterDto
    {
        public string? FullName { get; set; }
        public string? NationalId { get; set; }
        public CategoryEnum? Subject { get; set; }
        public GenderEnum? Gender { get; set; }
    }

}
