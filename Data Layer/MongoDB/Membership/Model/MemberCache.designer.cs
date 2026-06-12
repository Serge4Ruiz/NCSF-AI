using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using NCSF.Portal.CommonLayer.Core;
using NCSF.Portal.CommonLayer.Core.Utility;
using NCSF.Portal.CommonLayer.Core.Extensions;

namespace NCSF.Portal.DataLayer.MongoDB.Membership.Model
{
	[BsonIgnoreExtraElements]
	public partial class MemberCache : BaseDocument
	{
		#region Variables

		#endregion

		#region Properties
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

		#endregion

		public MemberCache()
			: base()
		{
		}

		public MemberCache(CommonLayer.Data.Model.Membership.MemberCache memberCache, string userSoid, string userName) : base(memberCache)
		{
			if (memberCache == null)
				return;
			if (memberCache.Soid.IsNullOrEmpty())
			{
				CreatedOn = DateTime.UtcNow;
				CreatedID = userSoid;
				CreatedBy = userName;
			}
			else
			{
				Id = new ObjectId(memberCache.Soid);
				LastSavedOn = DateTime.UtcNow;
			}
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

		public CommonLayer.Data.Model.Membership.MemberCache ToModel()
		{
			var memberCache = new CommonLayer.Data.Model.Membership.MemberCache();
			memberCache.Soid = Id.ToString();
			foreach (var update in Updates)
				memberCache.Updates.Add(update.ToModel());
			memberCache.CreatedAt = CreatedAt;
			memberCache.CreatedBy = CreatedBy;
			memberCache.CreatedID = CreatedID;
			memberCache.CreatedOn = CreatedOn;
			foreach (var update in Modifications)
				memberCache.Modifications.Add(update.ToModel());
			memberCache.Type = Type;
			memberCache.NameFull = NameFull;
			memberCache.AdvisorName = AdvisorName;
			memberCache.Foundation = Foundation;
			memberCache.BanquetAreaName = BanquetAreaName;
			memberCache.University = University;
			memberCache.YearInCollege = YearInCollege;
			memberCache.AwardedOn = AwardedOn;
			memberCache.IsCandidate = IsCandidate;
			memberCache.IsStudent = IsStudent;
			memberCache.IsGraduated = IsGraduated;
			memberCache.IsAdvisor = IsAdvisor;
			memberCache.IsTrustee = IsTrustee;
			memberCache.IsDonor = IsDonor;
			memberCache.IsStaff = IsStaff;
			memberCache.IsInactive = IsInactive;
			memberCache.OnProbation = OnProbation;
			memberCache.OnLeave = OnLeave;

			return memberCache;
		}
	}
}
