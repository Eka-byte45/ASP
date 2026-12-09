using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CashFlow.Components.Models
{
	public class Account
	{
		[Key]
		public int account_id {  get; set; }

		[ForeignKey(nameof(User))]
		public int user_id { get; set; }

		[Required]
		[MaxLength(100)]
		public string name_account { get; set; }=string.Empty;

		[Column(TypeName ="DECIMAL(18,2)")]
		[Range(0, 999999999999.99, ErrorMessage = "Баланс не может быть отрицательным")]
		public decimal start_balance {  get; set; }

		public DateTime created_at { get; set; } = DateTime.UtcNow;

		public User? User { get; set; }

		public ICollection<Transaction> Transactions { get; set; }=new List<Transaction>();

	}
}
