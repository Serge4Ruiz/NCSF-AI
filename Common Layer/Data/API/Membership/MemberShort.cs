using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace NCSF.Portal.CommonLayer.Data.API.Membership
{
	public class MemberShort
	{
		public string Soid { set; get; }
		public string NameFirst { set; get; }
		public string NameMiddle { set; get; }
		public string NameLast { set; get; }
		public string NameFull { set; get; }
		public string Expertise { set; get; }
		public bool IsAdvisor { set; get; }
		public bool IsTrustee { set; get; }
		public bool IsStaff { set; get; }

		/// <summary>
		/// 
		/// </summary>
		/// <param name="member"></param>
		public MemberShort(Data.Model.Membership.Member member)
		{
			Soid = member.Soid;
			NameFirst = member.NameFirst;
			NameMiddle = member.NameMiddle;
			NameLast = member.NameLast;
			NameFull = member.NameFull;
			IsAdvisor = member.IsAdvisor;
			IsTrustee = member.IsTrustee;
			IsStaff = member.IsStaff;
			Expertise = member.Expertise;
		}
	}
}
