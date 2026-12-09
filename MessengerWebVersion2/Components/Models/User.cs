using System.ComponentModel.DataAnnotations;

namespace MessengerWebVersion2.Components.Models
{
	public class User
	{
		[Key]
		public long user_id { get; set; }

		[Required]
		public string first_name { get; set; }

		[Required]
		public string last_name { get; set; }

		[Required]
		public string phone { get; set; }

		public string? email { get; set; }

		[Required]
		public string password { get; set; }

		public byte[]? image { get; set; }
		public DateTime created_at { get; set; }
	}
}
