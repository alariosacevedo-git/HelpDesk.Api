using System.ComponentModel.DataAnnotations;

namespace HelpDesk.Api.Data.Dto
{
	public class ApplicantDto
	{
		[Required]
		public int ApplicantId { get; set; }

		[Required]
		public Guid ApplicantGuid { get; set; }

		[DataType(DataType.Text)]
		public string BusinessName { get; set; }

		[DataType(DataType.Text)]
		public string FirstName { get; set; }

		[DataType(DataType.Text)]
		public string MiddleName { get; set; }

		[DataType(DataType.Text)]
		[Required]
		[StringLength(50, MinimumLength = 3, ErrorMessage = "Last Name should be minimum 3 characters and a maximum of 50 characters")]
		public string LastName { get; set; }


		[DataType(DataType.EmailAddress)]
		[Required]
		[StringLength(100, MinimumLength = 7, ErrorMessage = "Email Address should be minimum 7 characters and a maximum of 100 characters")]
		public string EmailAddress { get; set; }

		[DataType(DataType.Text)]
		[Required]
		[StringLength(100, MinimumLength = 3, ErrorMessage = "Street Address should be minimum 3 characters and a maximum of 100 characters")]
		public string StreetAddress { get; set; }

		[DataType(DataType.Text)]
		[Required]
		[StringLength(30, MinimumLength = 3, ErrorMessage = "City should be minimum 3 characters and a maximum of 30 characters")]
		public string City { get; set; }

		[DataType(DataType.Text)]
		[Required]
		[StringLength(30, MinimumLength = 3, ErrorMessage = "State should be minimum 3 characters and a maximum of 30 characters")]
		public string State { get; set; }

		[DataType(DataType.Text)]
		[Required]
		[StringLength(6, MinimumLength = 5, ErrorMessage = "Zip Code should be minimum 5 characters and a maximum of 6 characters")]
		public string ZipCode { get; set; }

		[DataType(DataType.Text)]
		[Required]
		[StringLength(15, MinimumLength = 14, ErrorMessage = "DayTime Telephone should be minimum 14 characters and a maximum of 15 characters")]
		public string DayTimeTelephone { get; set; }

		[DataType(DataType.Text)]

		public string AlternateTelephone { get; set; }

		[DataType(DataType.Text)]
		[Required]
		public string FaxTelephone { get; set; }
	}
}
