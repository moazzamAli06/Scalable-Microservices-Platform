using Microsoft.EntityFrameworkCore;
using Network.Domain.Entities;
using Npgsql.EntityFrameworkCore.PostgreSQL.Infrastructure.Internal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Network.Persistence
{
    public class NetworkDbContext : DbContext
    {
        public NetworkDbContext(DbContextOptions<NetworkDbContext> options)
       : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Connect> Connects { get; set; }
        public DbSet<Message> Messages { get; set; }
        public DbSet<InvitationRequest> InvitationRequests { get; set; }
        public DbSet<Group> Groups { get; set; }
        public DbSet<GroupMember> GroupMembers { get; set; }
        public DbSet<GroupMessage> GroupMessages { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Message>()
                .HasKey(us => new { us.Id });

            modelBuilder.Entity<Message>()
                .HasOne(us => us.SenderUser)
                .WithMany(u => u.SentMessages)
                .HasForeignKey(us => us.SenderId);

            modelBuilder.Entity<Message>()
                .HasOne(us => us.ReceiverUser)
                .WithMany(p => p.ReceivedMessages)
                .HasForeignKey(us => us.ReceiverId);

            modelBuilder.Entity<Connect>()
                .HasKey(us => new { us.UserId, us.ConnecetedUserId });

            modelBuilder.Entity<Connect>()
                .HasOne(us => us.User) // Navigation for UserId
                .WithMany(u => u.ConnectedUsers) // Updated navigation for clarity
                .HasForeignKey(us => us.UserId);

            modelBuilder.Entity<Connect>()
                .HasOne(us => us.ConnectedUser) // Navigation for ConnectedUserId
                .WithMany() //// No back-reference is needed here (optional)
                .HasForeignKey(us => us.ConnecetedUserId);

            modelBuilder.Entity<InvitationRequest>()
             .HasKey(us => new { us.SenderId, us.ReceiverId });

            modelBuilder.Entity<InvitationRequest>()
                .HasOne(us => us.Sender)
                .WithMany(u => u.SentInvitationRequests)
                .HasForeignKey(us => us.SenderId);

            modelBuilder.Entity<InvitationRequest>()
                .HasOne(us => us.Receiver)
                .WithMany(p => p.ReceivedInvitationRequests)
                .HasForeignKey(us => us.ReceiverId);

            base.OnModelCreating(modelBuilder);
        }
    }
}
