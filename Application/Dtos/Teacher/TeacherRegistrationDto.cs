using Domain.Entities.Enum;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Dtos.Teacher
{
    public class TeacherRegistrationDto
    {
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
        public CategoryEnum Subject { get; set; }
        [Required]
        public DateTime HireDate { get; set; }
        [Required]
        [EmailAddress]
        public string Email { get; set; }
        [Required]
        [MinLength(10)]
        public string PhoneNumber { get; set; }
        [Required]
        [MinLength(8)]
        public string Password { get; set; }
        [Required]
        public GenderEnum Gender { get; set; }
    }
}
