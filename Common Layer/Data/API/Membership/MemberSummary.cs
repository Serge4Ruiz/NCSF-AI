using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace NCSF.Portal.CommonLayer.Data.API.Membership
{
	public class MemberSummary
	{
		public string Soid { set; get; }
		public string NameFull { set; get; }
		public string NameFirst { set; get; }
		public string NameLast { set; get; }
		public string Type { set; get; }
		public string AdvisorSoid { set; get; }
		public string AdvisorName { set; get; }
		public string Foundation { set; get; }
		public string BanquetAreaName { set; get; }
		public string BanquetAreaSoid { set; get; }
		public string University { set; get; }
		public string YearInCollege { set; get; }
		public string PrimaryPhoneNumber { set; get; }
		public string PrimaryEmailAddress { set; get; }

		/// <summary>
		/// 
		/// </summary>
		/// <param name="member"></param>
		public MemberSummary(Data.Model.Membership.Member member)
		{
			Soid = member.Soid;
			NameFull = member.NameFull;
			NameFirst = member.NameFirst;
			NameLast = member.NameLast;
			Type = member.Type;
			AdvisorName = member.AdvisorName;
			AdvisorSoid = member.AdvisorSoid;
			Foundation = member.Foundation;
			BanquetAreaName = member.BanquetAreaName;
			BanquetAreaSoid = member.BanquetAreaSoid;
			University = member.University;
			YearInCollege = member.YearInCollege;
			PrimaryPhoneNumber = member.PrimaryPhoneNumber;
			PrimaryEmailAddress = member.PrimaryEmailAddress;
		}
	}
}
