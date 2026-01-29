using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class Teacher
    {
        public int Id { get; set; }
        public string Subject { get; set; }
        public int UserId { get; set; }
        public User User { get; set; }
        public DateTime HireDate { get; set; }
        public ICollection<Course> Courses { get; set; }
    }
}
