using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Newtonsoft.Json.Linq;
using NCSF.Portal.CommonLayer.Core.Extensions;
using NCSF.Portal.CommonLayer.Core.Serialization;

namespace NCSF.Portal.ServiceLayer.MailService.Mandrill
{
	public class BanquetInvitationForTrustee : EmailTemplate
	{
		public BanquetInvitationForTrustee(string memberSoid, string banquetSoid)
			: base()
		{
			var mgrMembers = new DataAccessLayer.Membership.MemberManager();
			var member = mgrMembers.GetMember(memberSoid);
			string token = string.Format("{0}|{1}", member.Soid, member.Reference.ToString()).Base64Encode();
			Console.WriteLine(token);
			template_name = "Banquet Invitation for Trustee";
			var mgrBanquetProcesses = new DataAccessLayer.Banquets.BanquetProcessManager();
			var banquetProcess = mgrBanquetProcesses.GetBanquetProcessList().FirstOrDefault(b => b.Year == DateTime.Today.Year);
			var banquet = banquetProcess.Banquets.FirstOrDefault(b => b.Soid == banquetSoid);
			message.AddRecipient(member.PrimaryEmailAddress, member.NameFull);
			AddTemplateContent("Name", member.NameFull);
			DateTime date = Convert.ToDateTime(banquet.BanquetDateTime);
			AddTemplateContent("BanquetYear", date.ToString("yyyy"));
			AddTemplateContent("BanquetDate", date.ToString("dddd, MMMM d, yyyy"));
			AddTemplateContent("BanquetLocation", banquet.BanquetAreaName);
			AddTemplateContent("BanquetVenue", banquet.Venue);
			AddTemplateContent("BanquetAddress", string.Format("{0}, {1}, CA {2}", banquet.AddrStreet, banquet.AddrCity, banquet.AddrZipCode));
			DateTime rsvp = DateTime.Now;
			if (DateTime.TryParse(banquet.RSVPDate, out rsvp))
				AddTemplateContent("RSVPDate", rsvp.ToString("M/d/yyyy"));
			else
				AddTemplateContent("RSVPDate", "not set");
			AddTemplateContent("BanquetCity", banquet.AddrCity);
			AddTemplateContent("LinkToken", string.Format("<a href='https://www.ncsfscholarships.org/Banquet/DirectAccess?t={0}'>Click here</a>", token));
			Log.Access.Record("EMAIL", "BanquetInvitationForTrustee", member.NameFull, banquet.BanquetAreaName, token);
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
