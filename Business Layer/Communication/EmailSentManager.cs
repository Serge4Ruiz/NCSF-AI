using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.BusinessLayer.Communication
{
	public partial class EmailSentManager
	{
		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		public int SendEmailOneTimeBonus()
		{
			var mgrMembers = new ServiceLayer.Membership.MemberManager();
			int count = 0;
			foreach (var member in mgrMembers.GetMemberList().Where(m => m.IsStudent && (m.YearInCollege == "Freshman" || m.YearInCollege == "Sophomore" || m.YearInCollege == "Junior" || m.YearInCollege == "Senior")))
			{
				var email = new ServiceLayer.MailService.Mandrill.OneTimeBonus(member.Soid);
				email.Send();
			}
			return count;
		}

		/// <summary>
		/// 
		/// </summary>
		public void Backup()
		{
			var serializer = new ServiceLayer.Serialization.XmlCommunicationEmailSent();
			serializer.SerializeCollection();
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="clearExisting"></param>
		public void Restore(bool clearExisting)
		{
			var serializer = new ServiceLayer.Serialization.XmlCommunicationEmailSent();
			serializer.DeserializeCollection(clearExisting);
		}
	}
}
