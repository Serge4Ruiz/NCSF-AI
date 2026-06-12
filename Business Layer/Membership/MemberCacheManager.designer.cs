using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using NCSF.Portal.CommonLayer.Core.Utility;
using NCSF.Portal.CommonLayer.Data.Model.Membership;

namespace NCSF.Portal.BusinessLayer.Membership
{
	public partial class MemberCacheManager
	{
		public IEnumerable<MemberCache> GetMemberCacheList()
		{
			var mgr = new ServiceLayer.Membership.MemberCacheManager();
			return mgr.GetMemberCacheList();
		}

		public long GetDocumentCount()
		{
			var mgr = new ServiceLayer.Membership.MemberCacheManager();
			return mgr.GetDocumentCount();
		}

		public List<MemberCache> GetMemberCacheList(int pageSize, int pageNumber)
		{
			if (pageSize == 0)
				return GetMemberCacheList().ToList();
			var mgr = new ServiceLayer.Membership.MemberCacheManager();
			return mgr.GetMemberCacheList(pageSize, pageNumber).ToList();
		}

		public IEnumerable<CommonLayer.Data.API.Membership.MemberCache> Search(CommonLayer.Data.Filter.Membership.MemberCache filter)
		{
			var mgr = new ServiceLayer.Membership.MemberCacheManager();
			return mgr.Search(filter);
		}

		public MemberCache GetMemberCache(string soid)
		{
			var mgr = new ServiceLayer.Membership.MemberCacheManager();
			return mgr.GetMemberCache(soid);
		}

		public string SaveMemberCache(MemberCache memberCache)
		{
			var mgr = new ServiceLayer.Membership.MemberCacheManager();
			return mgr.SaveMemberCache(memberCache);
		}

		public void DeleteMemberCache(string soid)
		{
			var mgr = new ServiceLayer.Membership.MemberCacheManager();
			mgr.DeleteMemberCache(soid);
		}

		public CommonLayer.Core.Utility.UpdateResult Update(string userName, string userSoid, string ip, string soid, string fieldName, string data)
		{
			var mgr = new ServiceLayer.Membership.MemberCacheManager();
			CommonLayer.Core.Serialization.Log.Access.Record(userName, userSoid, ip, "MemberCache", soid, fieldName, data);
			return mgr.Update(userName, userSoid, soid, fieldName, data);
		}

		public List<UpdateResult> Update(string userSoid, string userName, CommonLayer.Core.Utility.BatchUpdateModel<CommonLayer.Data.Model.Membership.MemberCache> update)
		{
			var resultList = new List<UpdateResult>();
			var dbMemberCache = GetMemberCache(update.Item.Soid);
			var fieldNames = new List<string>() { "Type", "NameFull", "AdvisorName", "Foundation", "BanquetAreaName", "University", "YearInCollege", "AwardedOn", "IsCandidate", "IsStudent", "IsGraduated", "IsAdvisor", "IsTrustee", "IsDonor", "IsStaff", "IsInactive", "OnProbation", "OnLeave" };
			foreach (var fieldName in fieldNames)
			{
				string data = Convert.ToString(update.Item.GetValue(fieldName));
				if (update.FieldUpdates.Count == 0 || update.FieldUpdates.Contains(fieldName))
				{
					try
					{
						resultList.Add(dbMemberCache.Update(userName, userSoid, fieldName, data));
					}
					catch (Exception ex)
					{
						resultList.Add(new UpdateResult() { Changed = false, Display = ex.Message, FieldName = fieldName, Data = data, Soid = userSoid });
					}
				}
			}
			SaveMemberCache(dbMemberCache);
			return resultList;
		}

		public CommonLayer.Data.Model.Membership.MemberCache Update(string userSoid, string userName, CommonLayer.Data.Model.Membership.MemberCache item)
		{
			var dbMemberCache = GetMemberCache(item.Soid);
			var fieldNames = new List<string>() { "Type", "NameFull", "AdvisorName", "Foundation", "BanquetAreaName", "University", "YearInCollege", "AwardedOn", "IsCandidate", "IsStudent", "IsGraduated", "IsAdvisor", "IsTrustee", "IsDonor", "IsStaff", "IsInactive", "OnProbation", "OnLeave" };
			foreach (var fieldName in fieldNames)
			{
				string data = Convert.ToString(item.GetValue(fieldName));
				try
				{
					dbMemberCache.Update(userName, userSoid, fieldName, data);
				}
				catch (Exception ex)
				{
					new UpdateResult() { Changed = false, Display = ex.Message, FieldName = fieldName, Data = data, Soid = userSoid };
				}
			}
			SaveMemberCache(dbMemberCache);
			return GetMemberCache(item.Soid);
		}

		public void SerializeCollection()
		{
			var mgr = new ServiceLayer.Membership.MemberCacheManager();
			mgr.SerializeCollection();
		}

		public void DeserializeCollection()
		{
			var mgr = new ServiceLayer.Membership.MemberCacheManager();
			mgr.DeserializeCollection();
		}

		public void Clear()
		{
			var mgr = new ServiceLayer.Membership.MemberCacheManager();
			mgr.Clear();
		}
	}
}
