using System.ComponentModel.DataAnnotations;

namespace MessengerWebVersion2.Components.Models
{
	public class Contact
	{
		[Key]
		public long contact_id {  get; set; }

		[Required]
		public long user_id {  get; set; }

		[Required]
		public long contact_user_id { get; set; }

		[Required]
		[MaxLength(20)]
		public string status { get; set; } = "accepted";

		[Required]
		public DateTime added_at {  get; set; }



	}
}
