using Microsoft.EntityFrameworkCore;
using Notification.Domain.Entities;

namespace Notification.Persistence
{
    public class NotificationDbContext : DbContext
    {
        public NotificationDbContext(DbContextOptions<NotificationDbContext> options)
       : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Notification.Domain.Entities.Notification> Notifications { get; set; }
    }
}
