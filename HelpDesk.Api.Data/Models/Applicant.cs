using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HelpDesk.Api.Data.Models
{
	[Table("Applicant")]
	public class Applicant
	{
		[DatabaseGenerated(DatabaseGeneratedOption.Identity)]
		[Key]
		[Column(TypeName = "INT")]
		public int ApplicantId { get; set; }

		[Required]
		[Column(TypeName = "VARCHAR(MAX)")]
		public Guid ApplicantGuid { get; set; }

		[DataType(DataType.Text)]
		[Column(TypeName = "VARCHAR(250)")]
		public string BusinessName { get; set; }

		[DataType(DataType.Text)]
		[Column(TypeName = "VARCHAR(50)")]
		public string FirstName { get; set; }

		[DataType(DataType.Text)]
		[Column(TypeName = "VARCHAR(50)")]
		public string MiddleName { get; set; }

		[Required]
		[DataType(DataType.Text)]
		[Column(TypeName = "VARCHAR(50)")]
		[StringLength(50, MinimumLength = 3, ErrorMessage = "Last Name should be minimum 3 characters and a maximum of 50 characters")]
		public string LastName { get; set; }

		[Required]
		[DataType(DataType.EmailAddress)]
		[Column(TypeName = "VARCHAR(100)")]
		[EmailAddress(ErrorMessage = "Invalid Email Address")]
		[StringLength(100, MinimumLength = 7, ErrorMessage = "Email Address should be minimum 7 characters and a maximum of 100 characters")]
		public string EmailAddress { get; set; }

		[Required]
		[DataType(DataType.Text)]
		[Column(TypeName = "VARCHAR(100)")]
		[StringLength(100, MinimumLength = 3, ErrorMessage = "Street Address should be minimum 3 characters and a maximum of 100 characters")]
		public string StreetAddress { get; set; }

		[Required]
		[DataType(DataType.Text)]
		[Column(TypeName = "VARCHAR(30)")]
		[StringLength(30, MinimumLength = 3, ErrorMessage = "City should be minimum 3 characters and a maximum of 30 characters")]
		public string City { get; set; }

		[Required]
		[DataType(DataType.Text)]
		[Column(TypeName = "VARCHAR(30)")]
		[StringLength(30, MinimumLength = 3, ErrorMessage = "State should be minimum 3 characters and a maximum of 30 characters")]
		public string State { get; set; }

		[Required]
		[DataType(DataType.Text)]
		[Column(TypeName = "VARCHAR(6)")]
		[StringLength(6, MinimumLength = 5, ErrorMessage = "Zip Code should be minimum 5 characters and a maximum of 6 characters")]
		public string ZipCode { get; set; }

		[Required]
		[DataType(DataType.Text)]
		[Column(TypeName = "VARCHAR(20)")]
		[StringLength(15, MinimumLength = 14, ErrorMessage = "DayTime Telephone should be minimum 14 characters and a maximum of 15 characters")]
		public string DayTimeTelephone { get; set; }

		[DataType(DataType.Text)]
		[Column(TypeName = "VARCHAR(20)")]
		public string AlternateTelephone { get; set; }

		[DataType(DataType.Text)]
		[Column(TypeName = "VARCHAR(20)")]
		public string FaxTelephone { get; set; }
	}
}
