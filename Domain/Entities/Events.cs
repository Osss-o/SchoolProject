using Domain.Entities.Enum;

namespace Domain.Entities
{
    public class Events
    {
        public int Id { get; set; }
        public EventTitleEnum EventTitle { get; set; }
        public EventLocationEnum EventLocation { get; set; }
        public string Description { get; set; }
        public DateTime EventDate { get; set; }
    }
}
