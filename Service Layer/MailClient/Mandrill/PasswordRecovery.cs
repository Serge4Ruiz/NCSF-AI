using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Newtonsoft.Json.Linq;
using NCSF.Portal.CommonLayer.Core.Extensions;
using NCSF.Portal.CommonLayer.Core.Serialization;

namespace NCSF.Portal.ServiceLayer.MailService.Mandrill
{
	public class PasswordRecovery : EmailTemplate
	{
		public PasswordRecovery(string memberSoid)
			: base()
		{
			template_name = "Password Recovery";

			var mgrMembers = new DataAccessLayer.Membership.MemberManager();
			var member = mgrMembers.GetMember(memberSoid);
			string token = string.Format("{0}|{1}", member.Soid, member.Reference.ToString()).Base64Encode();
			Console.WriteLine("{0}|{1}", member.Soid, member.Reference.ToString());
			Console.WriteLine(token);
			message.AddRecipient(member.PrimaryEmailAddress, member.NameFull);
			AddTemplateContent("Name", member.NameFull);
			AddTemplateContent("LinkToken", string.Format("<a href='https://www.ncsfscholarships.org/Credentials/PasswordReset?t={0}'>link</a>", token));
			Log.Access.Record("EMAIL", "PasswordRecovery", member.NameFull, token);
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
