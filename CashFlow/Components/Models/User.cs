using System.ComponentModel.DataAnnotations;
namespace CashFlow.Components.Models
{
	public class User
	{
		[Key]
		public int user_id { get; set; }

		[Required]
		public string email { get; set; }

		[Required]
		public string password_hash { get; set; }

		[Required]
		public string display_name { get; set; }

		[Required]
		public DateTime created_at { get; set; }

		public ICollection<Account> Accounts { get; set; } = new List<Account>();
		public ICollection<Category> Categories { get; set; } = new List<Category>();
		public ICollection<Transaction> Transactions { get; set; }= new List<Transaction>();
	}
}
