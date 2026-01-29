using Domain.Entities.Enum;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Dtos.Parent
{
    public class ParentRegistrationDto
    {
        [Required]
        [MaxLength(250)]
        public string FullName { get; set; }
        [Required]
        [MaxLength(10)]
        [MinLength(10)]
        public string NationalId { get; set; }
        [MaxLength(250)]
        public string Address { get; set; }
        [Required]
        public RelationshipTypeEnum RelationshipType { get; set; }
        [Required]
        [EmailAddress]
        public string Email { get; set; }
        [Required]
        [MinLength(10)]
        [MaxLength(15)]
        public string PhoneNumber { get; set; }
        [Required]
        [MinLength(8)]
        public string Password { get; set; }
        [Required]
        public GenderEnum Gender { get; set; }
    }
}
