using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CashFlow.Components.Models
{
	public class Transaction
	{
		[Key]
		public int transaction_id {  get; set; }

		[Required]
		public int user_id {  get; set; }

		[Required]
		public int account_id {  get; set; }

		public int? category_id {  get; set; }

		[Required]
		[Column(TypeName = "TINYINT")]
		public byte type {  get; set; }

		[Range(0.01, 999999999999.99, ErrorMessage = "Сумма должна быть больше нуля")]
		[Column(TypeName="DECIMAL(18,2)")]
		public decimal amount {  get; set; }

		public DateTime occurred_at { get; set; }

		[MaxLength(500)]
		public string? comment {  get; set; }
		public DateTime created_at { get; set; } = DateTime.UtcNow;


		[ForeignKey(nameof(user_id))]
		public User? User { get; set; }

		[ForeignKey(nameof(account_id))]
		public Account? Account { get; set; }

		[ForeignKey(nameof(category_id))]
		public Category? Category { get; set; }


	}
}
