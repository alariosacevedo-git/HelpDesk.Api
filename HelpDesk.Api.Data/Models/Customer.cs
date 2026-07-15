using System.ComponentModel.DataAnnotations.Schema;

namespace HelpDesk.Api.Data.Models
{
	[Table("Customer")]
	public class Customer
	{
		public int CustomerId { get; set; }
		public Guid CustomerGuid { get; set; }
		public string FirstName { get; set; }
		public string LastName { get; set; }

	}
}
