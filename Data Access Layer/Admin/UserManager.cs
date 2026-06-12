using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.DataAccessLayer.Admin
{
	public partial class UserManager
	{
		public CommonLayer.Data.Model.Admin.User Login(CommonLayer.Data.API.Admin.Credentials credentials)
		{
			var dbUsers = new DataLayer.MongoDB.Admin.UserDB();
			return dbUsers.Login(credentials);
		}

		public IEnumerable<CommonLayer.Data.API.Admin.User> FindDuplicateUsernames(string username)
		{
			var dbUsers = new DataLayer.MongoDB.Admin.UserDB();
			return dbUsers.FindDuplicateUsernames(username);
		}
	}
}
