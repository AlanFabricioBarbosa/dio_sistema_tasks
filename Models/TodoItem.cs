using Organizer.Enums;

namespace Organizer.Models
{
    public class TodoItem 
    {
        public int Id { get; set; }

        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        
        public DateTime Date { get; set; }
        public TodoStatus Status { get; set; } 
    }
}
