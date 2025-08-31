using Microsoft.EntityFrameworkCore;
using Organizer.Models; 

namespace Organizer.Context
{
    public class OrganizerContext : DbContext
    {
        public OrganizerContext(DbContextOptions<OrganizerContext> options) : base(options) { }

        public DbSet<TodoItem> Tasks { get; set; } 
    }
}