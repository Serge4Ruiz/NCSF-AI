using NCSF.Portal.CommonLayer.Core.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NCSF.Portal.CommonLayer.Data.API.Admin
{
	public class LoginUser
	{
		public string Soid { set; get; }
		public string ScreenName { set; get; }
		public string Role { set; get; }
		public string Token { set; get; }

		/// <summary>
		/// 
		/// </summary>
		/// <param name="user"></param>
		public LoginUser(Data.Model.Admin.User user, string source)
		{
			Soid = user.Soid;
			ScreenName = user.ScreenName;
			Role = user.Role;
			Token = $"{user.Soid}|{user.UserName}|{Role}|{source}".Base64Encode();
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="school"></param>
		public LoginUser(Data.Model.Nomination.School school, string source)
		{
			Soid = school.Soid;
			ScreenName = school.Name;
			Role = "School";
			Token = $"{school.Soid}|{school.UserName}|{Role}|{source}".Base64Encode();
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="user"></param>
		public LoginUser(Data.Model.Nomination.Application applicant, string source)
		{
			Soid = applicant.Soid;
			ScreenName = applicant.NameFull;
			Role = "Applicant";
			Token = $"{applicant.Soid}|{applicant.UserName}|{Role}|{source}".Base64Encode();
		}
	}
}
