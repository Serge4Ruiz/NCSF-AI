using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Data.API.Admin
{
	public partial class User : Model
	{
		public string UserName { set; get; }
		public string Password { set; get; }
		public string ScreenName { set; get; }
		public string EmailAddress { set; get; }
		public DateTime ExpiresOn { set; get; }
		public string Role { set; get; }
		public Guid Reference { set; get; }
		public bool IsNew { set; get; }
		public bool Reset { set; get; }


		public User() { }

		public User(Data.Model.Admin.User user)
		{
			Soid = user.Soid;
			CreatedOn = user.CreatedOn;
			CreatedBy = user.CreatedBy;
			CreatedID = user.CreatedID;
			CreatedAt = user.CreatedAt;
			UserName = user.UserName;
			Password = user.Password;
			ScreenName = user.ScreenName;
			EmailAddress = user.EmailAddress;
			ExpiresOn = user.ExpiresOn;
			Role = user.Role;
			Reference = user.Reference;
			IsNew = user.IsNew;
			Reset = user.Reset;

		}
	}
}
