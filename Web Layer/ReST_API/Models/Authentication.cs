using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Security.Authentication;
using System.Web;
using Microsoft.AspNetCore.Http;
using NCSF.Portal.CommonLayer.Core.Extensions;
using NCSF.Portal.CommonLayer.Data.API.Admin;

namespace NCSF.Portal.WebLayer.ReST_API.Models
{
	public class Authentication
	{
		public string UserSoid { get; private set; }
		public string UserName { get; private set; }
		public string IP { get; private set; }

		/// <summary>
		/// 
		/// </summary>
		/// <param name="request"></param>
		/// <param name="grants"></param>
		/// <exception cref="AuthenticationException"></exception>
		public Authentication(HttpRequest request, params string[] grants)
		{
			IP = request.Headers["Host"];
			//if (IP.StartsWith("localhost:"))
			//	return;
			string caller = "";
			if (request.Headers["Caller"].Count() > 0)
				caller = request.Headers["Caller"];
			switch (caller)
			{
				case "localhost:27005":
				case "ncsfscholarships.org":
				case "www.ncsfscholarships.org":
				case "staging.ncsfscholarships.org":
					caller = "Member";
					break;
				case "localhost:27015":
				case "nomination.ncsfscholarships.org":
				case "nomination-staging.ncsfscholarships.org":
					//caller = "Nomination";
					caller = "Applicant";
					break;
				case "localhost:27025":
				case "staff.ncsfscholarships.org":
				case "staff-staging.ncsfscholarships.org":
					caller = "Staff";
					break;
			}
			if (caller.IsNullOrEmpty())
				throw new AuthenticationException("Invalid caller");
			string accessToken = "";
			if (request.Headers["Token"].Count() > 0)
				accessToken = request.Headers["Token"];
			if (accessToken.IsNullOrEmpty())
				throw new AuthenticationException("Invalid Token");
			string[] bits = accessToken.Base64Decode().Split('|');
			if (bits.Length == 0)
				bits = accessToken.Base64Decode().Split('.');
			UserSoid = bits[0];
			UserName = bits[1];
			string role = "";
			if (bits.Length > 2)
				role = bits[2];
			switch (role)
			{
				case "School":
					var mgrSchool = new BusinessLayer.Nomination.SchoolManager();
					var school = mgrSchool.GetSchool(UserSoid);
					if (school.UserName != UserName)
						throw new AuthenticationException("Invalid User");
					break;
				case "Applicant":
					var mgrApplicant = new BusinessLayer.Nomination.ApplicationManager();
					var applicant = mgrApplicant.GetApplication(UserSoid);
					if (applicant.UserName != UserName)
						throw new AuthenticationException("Invalid User");
					break;
				default:
					var mgrUsers = new BusinessLayer.Admin.UserManager();
					var user = mgrUsers.GetUser(UserSoid);
					if (user.UserName != UserName)
						throw new AuthenticationException("Invalid User");
					break;
			}
			//if (!grants.Contains(login.Scope))
			//	throw new AuthenticationException("Unauthorized Access");
			//DateTime createdOn = login.CreatedOn;
			//if (DateTime.UtcNow.Subtract(createdOn).TotalMinutes > 30)
			//	throw new AuthenticationException("Expired Token");
		}
	}
}
