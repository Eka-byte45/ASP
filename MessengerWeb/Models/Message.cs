using System.ComponentModel.DataAnnotations;

namespace MessengerWeb.Models
{
	public class Message
	{
		[Key]
		public long message_id {  get; set; }	

		[Required]
		public long sender_id {  get; set; }

		public long? group_id {  get; set; }

		[Required]
		public string message_text { get; set; }

		[Required]
		public DateTime send_date { get; set; }= DateTime.UtcNow;

		[Required]
		public bool is_deleted {  get; set; }= false;

		public List<MessageDelivery> Deliveries { get; set; } = new();
	}
}
