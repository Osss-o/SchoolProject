using Domain.Entities.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Dtos.Teacher
{
    public class TeacherListDto
    {
        public int TeacherId { get; set; }
        public string FullName { get; set; }
        public string NationalId { get; set; }
        public CategoryEnum Subject { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public GenderEnum Gender { get; set; }

    }
}
