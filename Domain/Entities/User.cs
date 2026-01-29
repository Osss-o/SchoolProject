using Domain.Entities.Enum;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class User
    {
        public int Id { get; set; }
        [MaxLength(250)]
        [MinLength(3)]
        [Required]
        public string Username { get; set; }
        [MaxLength(250)]
        [Required]
        [EmailAddress]
        public string Email { get; set; }
        [MinLength(8)]
        [Required]
        public string Password { get; set; }
        [MaxLength(15)]
        [Required]
        public string PhoneNumber { get; set; }
        public int RoleId { get; set; }
        [ForeignKey("RoleId")]
        public Role Role { get; set; }
        public GenderEnum Gender { get; set; }
        public Student Student { get; set; }
        public Teacher Teacher { get; set; }
        public ICollection<RefreshToken> RefreshTokens { get; set; }


    }
}
