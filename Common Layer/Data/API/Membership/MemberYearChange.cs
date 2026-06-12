using NCSF.Portal.CommonLayer.Data.Model.Membership;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace NCSF.Portal.CommonLayer.Data.API.Membership
{
	public class MemberYearChange
	{
		public string Soid { set; get; }
		public bool IsCandidate { set; get; }
		public string NameFull { set; get; }
		public string Type { set; get; }
		public string YearInCollege { set; get; }
		public int CollegeYear { set; get; }
		public DateTime? YearChangedOn { set; get; }
		public DateTime? OnLeaveSince { set; get; }

		/// <summary>
		/// 
		/// </summary>
		/// <param name="member"></param>
		public MemberYearChange(Data.Model.Membership.Member member)
		{
			Soid = member.Soid;
			NameFull = member.NameFull;
			Type = member.Type;
			IsCandidate = member.IsCandidate;
			YearInCollege = member.YearInCollege;
			CollegeYear = member.CollegeYear;
			YearChangedOn = member.YearChangedOn;
			if (member.Leaves.Any())
			{
				if (member.Leaves.Any(l => !l.FinishedOn.HasValue))
				{
					var leave = member.Leaves.Last(l => !l.FinishedOn.HasValue);
					OnLeaveSince = leave.StartedOn;
				}
			}
		}
	}
}
