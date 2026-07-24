using Spielhub.Common;
using Spielhub.Enums;


namespace Spielhub.Entities.Identity {
	public class User : BaseEntity {
        private object value;

        public string Username { get; private set; }
		public string Email { get; private set; }
		public string PasswordHash { get; private set; }
		public string DisplayName { get; private set; }
		public UserRole Role { get; private set; }
		public UserStatus Status { get; private set; }
		public DateTimeOffset? DeletedAt { get; private set; }
		public virtual ICollection<Token> Tokens { get; private set; }
		public virtual UserProfile? Profile { get; private set; }

		// EF Core Constructor
		protected User()
		{
			Tokens = new HashSet<Token>();
		}
		// Business Constructor
		public User(string email, string username, string passwordHash, string displayName, UserRole role = UserRole.Player) : base()
		{
			if (string.IsNullOrWhiteSpace(email)) throw new ArgumentException("Email is required.");
			if (string.IsNullOrWhiteSpace(username)) throw new ArgumentException("Username is required.");
			if (string.IsNullOrWhiteSpace(passwordHash)) throw new ArgumentException("Password is required.");
			if (string.IsNullOrWhiteSpace(displayName)) throw new ArgumentException("DisplayName is required.");
			Email = email;
			Username = username;
			PasswordHash = passwordHash;
			DisplayName = displayName;
			Role = role;
			Status = UserStatus.Active;
			Tokens = new HashSet<Token>();
		}

        public User(string email, object value)
        {
            Email = email;
            this.value = value;
        }

        public void UpdateDisplayName(string newDisplayName)
		{
			if (string.IsNullOrWhiteSpace(newDisplayName)) throw new ArgumentException("Display is required.");
			DisplayName = newDisplayName;
			UpdatedAt = DateTimeOffset.UtcNow;
		}
		public void ChangePassword(string newPasswordHash)
		{
			if (string.IsNullOrWhiteSpace(newPasswordHash)) throw new ArgumentException("Password is required.");
			PasswordHash = newPasswordHash;
			UpdatedAt = DateTimeOffset.UtcNow;
		}
		public void ChangeStatus(UserStatus status)
		{
			Status = status;
			UpdatedAt = DateTimeOffset.UtcNow;
		}
		public void SoftDelete()
		{
			DeletedAt = DateTimeOffset.UtcNow;
		}
	}
}