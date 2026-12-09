using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CashFlow.Components.Models
{
	public class Category
	{
		[Key]
		public int category_id {  get; set; }

		[Required]
		public int user_id {  get; set; }

		[Required]
		[MaxLength(100)]
		public string name_category {  get; set; }=string.Empty;

		[Required]
		[Column(TypeName="TINYINT")]
		public byte type {  get; set; }

		[ForeignKey(nameof(user_id))]
		public User? User { get; set; }

		public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();

	}
}
