using Domain.Entities.Enum;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class Parent
    {
        public int Id { get; set; }
        [Required]
        [MaxLength(10)]
        [MinLength(10)]
        public string NationalId { get; set; }
        [MaxLength(250)]
        public string Address { get; set; }
        public RelationshipTypeEnum RelationshipType { get; set; }
        public int UserId { get; set; }
        public User User { get; set; }

        public ICollection<Student> Children { get; set; }
    }

}
