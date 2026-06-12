using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using NCSF.Portal.CommonLayer.Core.Utility;
using NCSF.Portal.CommonLayer.Data.Model.Membership;

namespace NCSF.Portal.BusinessLayer.Membership
{
	public partial class MemberManager
	{
		public IEnumerable<Member> GetMemberList()
		{
			var mgr = new ServiceLayer.Membership.MemberManager();
			return mgr.GetMemberList();
		}

		public long GetDocumentCount()
		{
			var mgr = new ServiceLayer.Membership.MemberManager();
			return mgr.GetDocumentCount();
		}

		public List<Member> GetMemberList(int pageSize, int pageNumber)
		{
			if (pageSize == 0)
				return GetMemberList().ToList();
			var mgr = new ServiceLayer.Membership.MemberManager();
			return mgr.GetMemberList(pageSize, pageNumber).ToList();
		}

		public IEnumerable<CommonLayer.Data.API.Membership.Member> Search(CommonLayer.Data.Filter.Membership.Member filter)
		{
			var mgr = new ServiceLayer.Membership.MemberManager();
			return mgr.Search(filter);
		}

		public Member GetMember(string soid)
		{
			var mgr = new ServiceLayer.Membership.MemberManager();
			return mgr.GetMember(soid);
		}

		public string SaveMember(Member member)
		{
			var mgr = new ServiceLayer.Membership.MemberManager();
			return mgr.SaveMember(member);
		}

		public void DeleteMember(string soid)
		{
			var mgr = new ServiceLayer.Membership.MemberManager();
			mgr.DeleteMember(soid);
		}

		public CommonLayer.Core.Utility.UpdateResult Update(string userName, string userSoid, string ip, string soid, string fieldName, string data)
		{
			var mgr = new ServiceLayer.Membership.MemberManager();
			CommonLayer.Core.Serialization.Log.Access.Record(userName, userSoid, ip, "Member", soid, fieldName, data);
			return mgr.Update(userName, userSoid, soid, fieldName, data);
		}

		public List<UpdateResult> Update(string userSoid, string userName, CommonLayer.Core.Utility.BatchUpdateModel<CommonLayer.Data.Model.Membership.Member> update)
		{
			var resultList = new List<UpdateResult>();
			var dbMember = GetMember(update.Item.Soid);
			var fieldNames = new List<string>() { "UserSoid", "AdvisorSoid", "AdvisorName", "AdvisorPhoneNumber", "AdvisorEmailAddress", "SchoolSoid", "SchoolName", "Reference", "Type", "NameFirst", "NameMiddle", "NameLast", "NameFull", "BornOn", "BirthdayDate", "BirthPlace", "Citizenship", "MaritalStatus", "SpouseName", "BanquetAreaSoid", "BanquetAreaName", "Foundation", "University", "Major", "EnteredOn", "EnteredDate", "AwardedOn", "AwardedDate", "SchoolStatus", "Occupation", "Expertise", "Company", "HighSchool", "YearInCollege", "UnderAchiever", "IsCandidate", "IsStudent", "IsGraduated", "IsAdvisor", "IsTrustee", "IsDonor", "IsStaff", "IsInactive", "Source", "YearChangedOn", "FolderReference", "SelectedPicture" };
			foreach (var fieldName in fieldNames)
			{
				string data = Convert.ToString(update.Item.GetValue(fieldName));
				if (update.FieldUpdates.Count == 0 || update.FieldUpdates.Contains(fieldName))
				{
					try
					{
						resultList.Add(dbMember.Update(userName, userSoid, fieldName, data));
					}
					catch (Exception ex)
					{
						resultList.Add(new UpdateResult() { Changed = false, Display = ex.Message, FieldName = fieldName, Data = data, Soid = userSoid });
					}
				}
			}
			SaveMember(dbMember);
			return resultList;
		}

		public CommonLayer.Data.Model.Membership.Member Update(string userSoid, string userName, CommonLayer.Data.Model.Membership.Member item)
		{
			var dbMember = GetMember(item.Soid);
			var fieldNames = new List<string>() { "UserSoid", "AdvisorSoid", "AdvisorName", "AdvisorPhoneNumber", "AdvisorEmailAddress", "SchoolSoid", "SchoolName", "Reference", "Type", "NameFirst", "NameMiddle", "NameLast", "NameFull", "BornOn", "BirthdayDate", "BirthPlace", "Citizenship", "MaritalStatus", "SpouseName", "BanquetAreaSoid", "BanquetAreaName", "Foundation", "University", "Major", "EnteredOn", "EnteredDate", "AwardedOn", "AwardedDate", "SchoolStatus", "Occupation", "Expertise", "Company", "HighSchool", "YearInCollege", "UnderAchiever", "IsCandidate", "IsStudent", "IsGraduated", "IsAdvisor", "IsTrustee", "IsDonor", "IsStaff", "IsInactive", "Source", "YearChangedOn", "FolderReference", "SelectedPicture" };
			foreach (var fieldName in fieldNames)
			{
				string data = Convert.ToString(item.GetValue(fieldName));
				try
				{
					dbMember.Update(userName, userSoid, fieldName, data);
				}
				catch (Exception ex)
				{
					new UpdateResult() { Changed = false, Display = ex.Message, FieldName = fieldName, Data = data, Soid = userSoid };
				}
			}
			SaveMember(dbMember);
			return GetMember(item.Soid);
		}

		public void SerializeCollection()
		{
			var mgr = new ServiceLayer.Membership.MemberManager();
			mgr.SerializeCollection();
		}

		public void DeserializeCollection()
		{
			var mgr = new ServiceLayer.Membership.MemberManager();
			mgr.DeserializeCollection();
		}

		public void Clear()
		{
			var mgr = new ServiceLayer.Membership.MemberManager();
			mgr.Clear();
		}
	}
}
