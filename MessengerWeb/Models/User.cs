using System.ComponentModel.DataAnnotations;

namespace MessengerWeb.Models
{
	public class User
	{
		[Key]
		public long user_id {  get; set; }

		[Required]
		[MaxLength(50)]
		public string first_name {  get; set; }

		[Required]
		[MaxLength(50)]
		public string last_name { get; set; }

		[Required]
		[MaxLength(20)]
		public string phone { get; set; }

		[MaxLength(255)]
		public string? email { get; set; }

		[Required]
		[MaxLength(255)]
		public string password { get; set; }

		public byte[]? image { get; set; }

		[Required]
		public DateTime created_at {  get; set; }= DateTime.UtcNow;
	}
}
