using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using NCSF.Portal.CommonLayer.Core.Extensions;
using Newtonsoft.Json.Linq;

namespace NCSF.Portal.ServiceLayer.MailService.Mandrill
{
	public class OneTimeBonus : EmailTemplate
	{
		public OneTimeBonus(string memberSoid)
			: base()
		{
			template_name = "One Time Bonus";

			var mgrMembers = new DataAccessLayer.Membership.MemberManager();
			var member = mgrMembers.GetMember(memberSoid);
			message.AddRecipient(member.PrimaryEmailAddress, member.NameFull);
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
