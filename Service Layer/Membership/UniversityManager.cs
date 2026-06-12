using NCSF.Portal.CommonLayer.Core.Extensions;
using NCSF.Portal.CommonLayer.Core.Utility;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.ServiceLayer.Membership
{
	public partial class UniversityManager
	{
		/// <summary>
		/// 
		/// </summary>
		public void Refresh()
		{
			Clear();
			var mgrMembers = new MemberManager();
			foreach (var member in mgrMembers.GetMemberList())
			{
				if (member.IsInactive)
					continue;
				if (member.IsStaff)
					continue;
				string universityName = member.University;
				if (universityName.IsNullOrEmpty())
					continue;
				var university = GetUniversityList().FirstOrDefault(u => u.Name == universityName);
				if (university == null)
				{
					university = new CommonLayer.Data.Model.Membership.University();
					university.Name = universityName;
				}
				if (member.IsStudent || member.IsCandidate)
					university.Students++;
				if (member.IsAdvisor)
					university.Advisors++;
				SaveUniversity(university);
			}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="universitySoid"></param>
		/// <param name="change"></param>
		public void UpdateName(string universitySoid, ChangeRequest change)
		{
			var mgr = new DataAccessLayer.Membership.UniversityManager();
			var mgrMembers = new DataAccessLayer.Membership.MemberManager();
			var university = mgr.GetUniversity(universitySoid);
			var oldName = university.Name;
			university.Update(change.UserName, change.UserSoid, "Name", change.Data);
			mgr.SaveUniversity(university, null, null);
			var members = mgrMembers.GetMemberList().Where(m => m.University == oldName);
			foreach (var member in members)
			{
				member.University = change.Data;
				mgrMembers.SaveMember(member, null, null);
			}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		public List<CommonLayer.Data.Model.Membership.University> GetFullList()
		{
			List<CommonLayer.Data.Model.Membership.University> total = new List<CommonLayer.Data.Model.Membership.University>();
			var mgrUniversities = new DataAccessLayer.Membership.UniversityManager();
			total = mgrUniversities.GetUniversityList().ToList();
			var mgrMembers = new DataAccessLayer.Membership.MemberManager();
			var members = mgrMembers.GetMemberList();
			foreach (var university in total) {
				university.Students = 0;
				university.Advisors = 0;
			}
			foreach (var member in members)
			{
				if (!total.Any(u => u.Name == member.University))
				{
					var university = new CommonLayer.Data.Model.Membership.University()
					{
						Name = member.University
					};
					total.Add(university);
				}
				if(member.IsAdvisor)
					total.First(u => u.Name == member.University).Advisors += 1;
				else
					total.First(u => u.Name == member.University).Students += 1;
			}
			return total;
		}

		/// <summary>
		/// 
		/// </summary>
		public void TrimAllUniversities()
		{
			var mgrUniversities = new DataAccessLayer.Membership.UniversityManager();
			var list = mgrUniversities.GetUniversityList();
			foreach(var university in list.OrderBy(u => u.Name))
			{
				university.Update(null, null, "Name", university.Name.Trim());
				SaveUniversity(university);
			}
			var mgrMembers = new DataAccessLayer.Membership.MemberManager();
			var memberList = mgrMembers.GetMemberList();
			foreach (var member in memberList)
			{
				if (member.University.IsNullOrEmpty())
					continue;
				member.Update(null, null, "University", member.University.Trim());
				mgrMembers.SaveMember(member, null, null);
			}

		}
	}
}
