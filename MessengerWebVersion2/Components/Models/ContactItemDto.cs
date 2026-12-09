using System.ComponentModel.DataAnnotations.Schema;

namespace MessengerWebVersion2.Components.Models
{
	public class ContactItemDto
	{
		public long contact_user_id {  get; set; }

		[NotMapped]
		public string display_name { get; set; } = "Без имени";

		[NotMapped]
		public string? avatar_url {  get; set; }

		public string status { get; set; } = "accepted";
		
	}
}
