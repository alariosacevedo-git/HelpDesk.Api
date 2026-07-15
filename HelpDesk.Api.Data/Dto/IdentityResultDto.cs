namespace HelpDesk.Api.Data.Dto
{
    public class IdentityResultDto
    {
        public IdentityResultDto()
        {
            ErrorsDescriptionLst = new List<string>();
        }


        public bool IsSucceeded { get; set; }
        public List<string> ErrorsDescriptionLst { get; set; }
    }
}
