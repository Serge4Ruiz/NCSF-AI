using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using NCSF.Portal.CommonLayer.Core.Extensions;

namespace NCSF.Portal.ServiceLayer.Admin
{
	public partial class UserManager
	{
		public void CreateUser(string memberSoid, CommonLayer.Data.API.Admin.Credentials credentials)
		{
			var mgrMembers = new DataAccessLayer.Membership.MemberManager();
			var member = mgrMembers.GetMember(memberSoid);
			var user = new CommonLayer.Data.Model.Admin.User();
			user.CreatedOn = DateTime.UtcNow;
			user.EmailAddress = member.PrimaryEmailAddress;
			user.Role = member.Type;
			user.ScreenName = member.NameFirst;
			user.Soid = memberSoid;
			user.UserName = credentials.Username;
			user.Password = credentials.Password.Base64Encode();
			SaveUser(user);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="username"></param>
		/// <param name="password"></param>
		/// <returns></returns>
		/// <exception cref="Exception"></exception>
		public CommonLayer.Data.API.Admin.LoginUser Login(CommonLayer.Data.API.Admin.Credentials credentials)
		{
			var mgrUsers = new DataAccessLayer.Admin.UserManager();
			CommonLayer.Data.Model.Admin.User user = null;
			string callingUserSoid = "";
			string callingUserName = "";
			if (credentials.Token.IsNullOrEmpty())
			{
				user = mgrUsers.Login(credentials);
				callingUserSoid = user.Soid;
				callingUserName = user.ScreenName;
			}
			else
			{
				user = GetFromToken(credentials.Token);
			}
			user.Reference = Guid.NewGuid();
			mgrUsers.SaveUser(user, callingUserSoid, callingUserName);
			var loginUser = new CommonLayer.Data.API.Admin.LoginUser(user, credentials.Source);
			var mgrMembers = new DataAccessLayer.Membership.MemberManager();
			var member = mgrMembers.GetMember(user.Soid);
			if (member.IsStaff)
				return loginUser;
			if (credentials.Source == "Member" && member.IsMember)
				return loginUser;
			throw new Exception("Unauthorized access");
		}

		public CommonLayer.Data.Model.Admin.User GetFromToken(string token)
		{
			string userSoid = token.Base64Decode().Split('|').First();
			var user = GetUser(userSoid);
			user.ValidateToken(token);
			return user;
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="memberSoid"></param>
		/// <param name="credentials"></param>
		/// <returns></returns>
		public void SaveCredentials(string memberSoid, CommonLayer.Data.API.Admin.Credentials credentials)
		{
			try
			{
				var user = GetUser(memberSoid);
				if (user.Soid == null)
				{
					user = new CommonLayer.Data.Model.Admin.User();
					user.Soid = memberSoid;
				}
				user.UserName = credentials.Username.ToUpper();
				user.Password = credentials.Password.Base64Encode();
				SaveUser(user);
			}
			catch
			{
				CreateUser(memberSoid, credentials);
			}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="userSoid"></param>
		/// <param name="b64Password"></param>
		/// <exception cref="Exception"></exception>
		public void ChangePassword(string userSoid, string b64Password)
		{
			var user = GetUser(userSoid);
			if (user == null || user.Soid == null)
				throw new Exception("Member not found");
			user.Password = b64Password;
			SaveUser(user);
		}

		/// <summary>
		/// 
		/// </summary>
		public void CreateDefaults()
		{
			var userSerge = new CommonLayer.Data.Model.Admin.User();
			userSerge.EmailAddress = "sruiz@stanfordalumni.org";
			userSerge.Password = "Calafat3".Base64Encode();
			userSerge.Reference = Guid.NewGuid();
			userSerge.Role = "Admin";
			userSerge.ScreenName = "Serge";
			userSerge.UserName = "SERGE";
			SaveUser(userSerge);
		}

		/// <summary>
		/// Makes sure that the user has a Reference
		/// </summary>
		public void AdjustUsers()
		{
			foreach (var user in GetUserList())
			{
				if (user.Reference == new Guid())
				{
					user.Reference = Guid.NewGuid();
					SaveUser(user);
				}
			}
		}

		public IEnumerable<CommonLayer.Data.API.Admin.User> FindDuplicateUsernames(string username)
		{
			var mgrUsers = new DataAccessLayer.Admin.UserManager();
			return mgrUsers.FindDuplicateUsernames(username);
		}
	}
}
