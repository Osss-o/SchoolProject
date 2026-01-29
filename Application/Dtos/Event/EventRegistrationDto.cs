using Domain.Entities.Enum;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Dtos.Event
{
    public class EventRegistrationDto
    {
        [Required]
        public EventTitleEnum EventTitle { get; set; }

        [Required]
        public EventLocationEnum EventLocation { get; set; }

        [Required]
        public DateTime EventDate { get; set; }

        [MaxLength(500)]
        public string Description { get; set; }
    }

}
