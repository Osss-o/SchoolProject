using Domain.Entities.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Dtos.Event
{
    public class EventFilterDto
    {
        public string? Title { get; set; }
        public EventTitleEnum? EventTitle { get; set; }   
        public EventLocationEnum? EventLocation { get; set; }
        public DateTime? EventDate { get; set; }
        public string? Description { get; set; }
    }

}
