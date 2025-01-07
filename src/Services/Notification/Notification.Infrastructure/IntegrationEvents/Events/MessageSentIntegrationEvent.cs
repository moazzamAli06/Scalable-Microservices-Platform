using EventBus.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Notification.Infrastructure.IntegrationEvents.Events
{
    public record MessageSentIntegrationEvent : IntegrationEvent
    {
        public string SenderId { get; set; }
        public string ReceiverId { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Content { get; set; }

        public MessageSentIntegrationEvent(string senderId, string receiverId, string name, string email, string content)
        {
            SenderId = senderId;
            ReceiverId = receiverId;
            Name = name;
            email = email;
            Content = content;
        }
    }
}
