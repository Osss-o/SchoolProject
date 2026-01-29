using Domain.Entities.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Dtos.Parent
{
    public class ParentUpdateDto
    {
        public string FullName { get; set; }
        public string NationalId { get; set; }
        public string Address { get; set; }
        public RelationshipTypeEnum RelationshipType { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public GenderEnum Gender { get; set; }
    }

}
