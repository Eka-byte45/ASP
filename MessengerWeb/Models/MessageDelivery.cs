using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MessengerWeb.Models
{
	[PrimaryKey("message_id","recipient_id")]
	public class MessageDelivery
	{
		public long message_id {  get; set; }
		public long recipient_id {  get; set; }

		public bool is_read { get; set; } = false;
		public DateTime? read_at { get; set; }

		[ForeignKey(nameof(message_id))]
		public Message Message { get; set; }

		[ForeignKey(nameof(recipient_id))]
		public User Recipient {  get; set; }
	}
}
