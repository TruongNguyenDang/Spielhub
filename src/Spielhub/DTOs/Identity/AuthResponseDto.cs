using Spielhub.Enums;

namespace Spielhub.DTOs.Identity{
    public class AuthResponseDto
    {
        public string AccessToken {get; set;} = string.Empty;
        public string RefreshToken {get; set;} = string.Empty;
        public UserInforDto User {get; set;} = null!;
    }
    public class UserInforDto
    {
        public long Id {get; set;}
        public string Username {get; set;} = string.Empty;
        public string DisplayName {get; set;} = string.Empty;
        public UserRole Role {get; set;}
    }
}