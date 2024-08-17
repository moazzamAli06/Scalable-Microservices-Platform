using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Identity.Application.Common.Models
{
	public class RegisterModel
	{
		public string? Username { get; set; }
		public string? Name { get; set; }
		[Required]
		public string Email { get; set; }
        [Required]
        public string Password { get; set; }
        [Required]
        public string Plan { get; set; }
	}
}
