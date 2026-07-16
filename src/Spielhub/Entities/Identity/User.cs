using System;
using Spielhub.Common;


namespace Spielhub.Models {
	public class User : BaseEntity<Guid> { 
		public Username { get; private set; }	
		public Email { get; private set; }
		public PasswordHash { get; private set; }
	}
}