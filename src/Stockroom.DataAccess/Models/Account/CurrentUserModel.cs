namespace Stockroom.DataAccess.Models.Account
{
    public class CurrentUserModel
    {
        public string Id { get; set; } = "";
        public string Email { get; set; } = "";
        public List<string> Roles { get; set; } = [];
    }
}
