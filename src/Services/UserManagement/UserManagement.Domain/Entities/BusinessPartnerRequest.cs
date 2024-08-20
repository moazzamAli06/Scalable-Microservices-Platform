using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserManagement.Domain.Entities
{
    public class BusinessPartnerRequest
    {
        [Key]
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public DateTimeOffset? CreatedOn { get; set; }
        public RequestStatus Status { get; set; }
        [ForeignKey(nameof(UserId))]
        public virtual User User { get; set; }
    }

    public enum RequestStatus
    {
        Pending,
        Accepted,
        Rejected
    }
}
