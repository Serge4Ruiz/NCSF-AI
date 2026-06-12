using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Data.API.Membership
{
	public partial class MemberCache : Model
	{
		public string Type { set; get; }
		public string NameFull { set; get; }
		public string AdvisorName { set; get; }
		public string Foundation { set; get; }
		public string BanquetAreaName { set; get; }
		public string University { set; get; }
		public string YearInCollege { set; get; }
		public DateTime AwardedOn { set; get; }
		public bool IsCandidate { set; get; }
		public bool IsStudent { set; get; }
		public bool IsGraduated { set; get; }
		public bool IsAdvisor { set; get; }
		public bool IsTrustee { set; get; }
		public bool IsDonor { set; get; }
		public bool IsStaff { set; get; }
		public bool IsInactive { set; get; }
		public bool OnProbation { set; get; }
		public bool OnLeave { set; get; }


		public MemberCache() { }

		public MemberCache(Data.Model.Membership.MemberCache memberCache)
		{
			Soid = memberCache.Soid;
			CreatedOn = memberCache.CreatedOn;
			CreatedBy = memberCache.CreatedBy;
			CreatedID = memberCache.CreatedID;
			CreatedAt = memberCache.CreatedAt;
			Type = memberCache.Type;
			NameFull = memberCache.NameFull;
			AdvisorName = memberCache.AdvisorName;
			Foundation = memberCache.Foundation;
			BanquetAreaName = memberCache.BanquetAreaName;
			University = memberCache.University;
			YearInCollege = memberCache.YearInCollege;
			AwardedOn = memberCache.AwardedOn;
			IsCandidate = memberCache.IsCandidate;
			IsStudent = memberCache.IsStudent;
			IsGraduated = memberCache.IsGraduated;
			IsAdvisor = memberCache.IsAdvisor;
			IsTrustee = memberCache.IsTrustee;
			IsDonor = memberCache.IsDonor;
			IsStaff = memberCache.IsStaff;
			IsInactive = memberCache.IsInactive;
			OnProbation = memberCache.OnProbation;
			OnLeave = memberCache.OnLeave;

		}
	}
}
