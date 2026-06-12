using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Newtonsoft.Json.Linq;
using NCSF.Portal.CommonLayer.Core.Extensions;
using NCSF.Portal.CommonLayer.Core.Serialization;

namespace NCSF.Portal.ServiceLayer.MailService.Mandrill
{
	public class WelcomeNewStudent : EmailTemplate
	{
		public WelcomeNewStudent(string memberSoid)
			: base()
		{
			template_name = "WelcomeNewStudent";

			var mgrUsers = new DataAccessLayer.Admin.UserManager();
			var user = mgrUsers.GetUser(memberSoid);
			var mgrMembers = new DataAccessLayer.Membership.MemberManager();
			var member = mgrMembers.GetMember(memberSoid);
			message.AddRecipient(member.PrimaryEmailAddress, member.NameFull);
			AddTemplateContent("Name", member.NameFull);
			AddTemplateContent("UserName", user.UserName);
			AddTemplateContent("Password", user.Password.Base64Decode());
			Log.Access.Record("EMAIL", "WelcomeNewStudent", member.NameFull, user.UserName);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		public override string ToString()
		{
			return ((JObject)JToken.FromObject(this)).ToString();
		}
	}
}
