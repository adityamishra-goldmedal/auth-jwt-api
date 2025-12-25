namespace AuthJwtAPI.Models
{
    public class UserOtherDto
    {
        public int UserLogId { get; set; }
        public string UserLogNm { get; set; }
        public string Usernm { get; set; }
        public int StateId { get; set; }
        public string Status { get; set; }
        public bool IsSuccess { get; set; }
        public bool IsBlock { get; set; }
        public string UniqueKey { get; set; }
        public string UserCat { get; set; }
    }
}
