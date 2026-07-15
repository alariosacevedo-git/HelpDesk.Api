using System.ComponentModel.DataAnnotations.Schema;

namespace HelpDesk.Api.Data.Models
{
	[Table("Address")]
	public class Address
	{
		public int AddressId { get; set; }
		public Guid AddressGuid { get; set; }
	}
}
