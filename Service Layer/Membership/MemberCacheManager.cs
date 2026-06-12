using NCSF.Portal.CommonLayer.Core.Extensions;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.ServiceLayer.Membership
{
	public partial class MemberCacheManager
	{
		/// <summary>
		/// 
		/// </summary>
		public void Refresh()
		{
			Clear();
			var mgrMembers = new MemberManager();
			foreach (var member in mgrMembers.GetMemberList().OrderBy(m => m.Type).ThenBy(m => m.NameFirst))
			{
				var memberCache = new CommonLayer.Data.Model.Membership.MemberCache();
				memberCache.Soid = member.Soid;
				memberCache.Type = member.Type;
				memberCache.NameFull = member.NameFull;
				memberCache.AdvisorName = member.AdvisorName;
				memberCache.Foundation = member.Foundation;
				memberCache.BanquetAreaName = member.BanquetAreaName;
				memberCache.University = member.University;
				memberCache.YearInCollege = member.YearInCollege;
				memberCache.AwardedOn = member.AwardedOn;
				memberCache.IsAdvisor = member.IsAdvisor;
				memberCache.IsCandidate = member.IsCandidate;
				memberCache.IsDonor = member.IsDonor;
				memberCache.IsGraduated = member.IsGraduated;
				memberCache.IsInactive = member.IsInactive;
				memberCache.IsStaff = member.IsStaff;
				memberCache.IsStudent = member.IsStudent;
				memberCache.IsTrustee = member.IsTrustee;
				memberCache.OnProbation = member.Probations.Any(p => !p.FinishedOn.HasValue);
				memberCache.OnLeave = member.Leaves.Any(l => !l.FinishedOn.HasValue);
				SaveMemberCache(memberCache);
			}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="memberSoid"></param>
		public void Refresh(string memberSoid)
		{
			var mgrMembers = new MemberManager();
			var member = mgrMembers.GetMember(memberSoid);
			var memberCache = GetMemberCache(memberSoid);
			memberCache.Soid = member.Soid;
			memberCache.Type = member.Type;
			memberCache.NameFull = member.NameFull;
			memberCache.AdvisorName = member.AdvisorName;
			memberCache.Foundation = member.Foundation;
			memberCache.BanquetAreaName = member.BanquetAreaName;
			memberCache.University = member.University;
			memberCache.YearInCollege = member.YearInCollege;
			memberCache.AwardedOn = member.AwardedOn;
			memberCache.IsAdvisor = member.IsAdvisor;
			memberCache.IsCandidate = member.IsCandidate;
			memberCache.IsDonor = member.IsDonor;
			memberCache.IsGraduated = member.IsGraduated;
			memberCache.IsInactive = member.IsInactive;
			memberCache.IsStaff = member.IsStaff;
			memberCache.IsStudent = member.IsStudent;
			memberCache.IsTrustee = member.IsTrustee;
			memberCache.OnProbation = member.Probations.Any(p => !p.FinishedOn.HasValue);
			memberCache.OnLeave = member.Leaves.Any(l => !l.FinishedOn.HasValue);
			SaveMemberCache(memberCache);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="filter"></param>
		/// <returns></returns>
		public IEnumerable<CommonLayer.Data.Model.Membership.MemberCache> GetMemberCacheList(CommonLayer.Data.Model.Membership.Filters.FilterMembers filter)
		{
			if (!(filter.IsCandidate.HasValue || filter.IsStudent.HasValue || filter.IsGraduated.HasValue || filter.IsAdvisor.HasValue || filter.IsTrustee.HasValue || filter.IsDonor.HasValue || filter.IsStaff.HasValue))
			{
				filter.IsInactive = (filter.Type == "Inactive");
				if (filter.Type == "Inactive")
					filter.Type = "";
			}
			foreach (var member in GetMemberCacheList())
			{
				if (!filter.AdvisorName.IsNullOrEmpty() && (member.AdvisorName != filter.AdvisorName && member.NameFull != filter.AdvisorName))
					continue;
				if (!filter.Type.IsNullOrEmpty() && member.Type != null && (filter.Type == "null" ? !member.Type.IsNullOrEmpty() : !member.Type.Contains(filter.Type)))
					continue;
				if (!filter.NameFull.IsNullOrEmpty() && !member.NameFull.ToLower().Contains(filter.NameFull.ToLower()))
					continue;
				if (!filter.Foundation.IsNullOrEmpty() && (filter.Foundation == "null" ? !member.Foundation.IsNullOrEmpty() : member.Foundation != filter.Foundation))
					continue;
				if (!filter.BanquetAreaName.IsNullOrEmpty() && (filter.BanquetAreaName == "null" ? !member.BanquetAreaName.IsNullOrEmpty() : member.BanquetAreaName != filter.BanquetAreaName))
					continue;
				if (!filter.YearInCollege.IsNullOrEmpty() && (filter.YearInCollege == "null" ? !member.YearInCollege.IsNullOrEmpty() : member.YearInCollege != filter.YearInCollege))
					continue;
				if (!filter.University.IsNullOrEmpty() && member.University != filter.University)
					continue;
				if (filter.AwardedYearAfter > 0 && member.AwardedOn.Year >= filter.AwardedYearAfter)
					continue;
				if (filter.AwardedYearBefore > 0 && member.AwardedOn.Year <= filter.AwardedYearBefore)
					continue;
				if (filter.IsCandidate.HasValue && member.IsCandidate != filter.IsCandidate.Value)
					continue;
				if (filter.IsStudent.HasValue && member.IsStudent != filter.IsStudent.Value)
					continue;
				if (filter.IsGraduated.HasValue && member.IsGraduated != filter.IsGraduated.Value)
					continue;
				if (filter.IsAdvisor.HasValue && member.IsAdvisor != filter.IsAdvisor.Value)
					continue;
				if (filter.IsTrustee.HasValue && member.IsTrustee != filter.IsTrustee.Value)
					continue;
				if (filter.IsDonor.HasValue && member.IsDonor != filter.IsDonor.Value)
					continue;
				if (filter.IsStaff.HasValue && member.IsStaff != filter.IsStaff.Value)
					continue;
				if (filter.IsInactive.HasValue && member.IsInactive != filter.IsInactive.Value)
					continue;
				yield return member;
			}
		}
	}
}
