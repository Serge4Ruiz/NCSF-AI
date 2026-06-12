using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using NCSF.Portal.CommonLayer.Core.Utility;
using NCSF.Portal.CommonLayer.Data.Model.Membership;

namespace NCSF.Portal.BusinessLayer.Membership
{
	public partial class MemberChangeManager
	{
		public IEnumerable<MemberChange> GetMemberChangeList()
		{
			var mgr = new ServiceLayer.Membership.MemberChangeManager();
			return mgr.GetMemberChangeList();
		}

		public long GetDocumentCount()
		{
			var mgr = new ServiceLayer.Membership.MemberChangeManager();
			return mgr.GetDocumentCount();
		}

		public List<MemberChange> GetMemberChangeList(int pageSize, int pageNumber)
		{
			if (pageSize == 0)
				return GetMemberChangeList().ToList();
			var mgr = new ServiceLayer.Membership.MemberChangeManager();
			return mgr.GetMemberChangeList(pageSize, pageNumber).ToList();
		}

		public IEnumerable<CommonLayer.Data.API.Membership.MemberChange> Search(CommonLayer.Data.Filter.Membership.MemberChange filter)
		{
			var mgr = new ServiceLayer.Membership.MemberChangeManager();
			return mgr.Search(filter);
		}

		public MemberChange GetMemberChange(string soid)
		{
			var mgr = new ServiceLayer.Membership.MemberChangeManager();
			return mgr.GetMemberChange(soid);
		}

		public string SaveMemberChange(MemberChange memberChange)
		{
			var mgr = new ServiceLayer.Membership.MemberChangeManager();
			return mgr.SaveMemberChange(memberChange);
		}

		public void DeleteMemberChange(string soid)
		{
			var mgr = new ServiceLayer.Membership.MemberChangeManager();
			mgr.DeleteMemberChange(soid);
		}

		public CommonLayer.Core.Utility.UpdateResult Update(string userName, string userSoid, string ip, string soid, string fieldName, string data)
		{
			var mgr = new ServiceLayer.Membership.MemberChangeManager();
			CommonLayer.Core.Serialization.Log.Access.Record(userName, userSoid, ip, "MemberChange", soid, fieldName, data);
			return mgr.Update(userName, userSoid, soid, fieldName, data);
		}

		public List<UpdateResult> Update(string userSoid, string userName, CommonLayer.Core.Utility.BatchUpdateModel<CommonLayer.Data.Model.Membership.MemberChange> update)
		{
			var resultList = new List<UpdateResult>();
			var dbMemberChange = GetMemberChange(update.Item.Soid);
			var fieldNames = new List<string>() { "MemberSoid", "MemberName", "ObjectName", "RecordSoid", "FieldName", "OldValue", "NewValue" };
			foreach (var fieldName in fieldNames)
			{
				string data = Convert.ToString(update.Item.GetValue(fieldName));
				if (update.FieldUpdates.Count == 0 || update.FieldUpdates.Contains(fieldName))
				{
					try
					{
						resultList.Add(dbMemberChange.Update(userName, userSoid, fieldName, data));
					}
					catch (Exception ex)
					{
						resultList.Add(new UpdateResult() { Changed = false, Display = ex.Message, FieldName = fieldName, Data = data, Soid = userSoid });
					}
				}
			}
			SaveMemberChange(dbMemberChange);
			return resultList;
		}

		public CommonLayer.Data.Model.Membership.MemberChange Update(string userSoid, string userName, CommonLayer.Data.Model.Membership.MemberChange item)
		{
			var dbMemberChange = GetMemberChange(item.Soid);
			var fieldNames = new List<string>() { "MemberSoid", "MemberName", "ObjectName", "RecordSoid", "FieldName", "OldValue", "NewValue" };
			foreach (var fieldName in fieldNames)
			{
				string data = Convert.ToString(item.GetValue(fieldName));
				try
				{
					dbMemberChange.Update(userName, userSoid, fieldName, data);
				}
				catch (Exception ex)
				{
					new UpdateResult() { Changed = false, Display = ex.Message, FieldName = fieldName, Data = data, Soid = userSoid };
				}
			}
			SaveMemberChange(dbMemberChange);
			return GetMemberChange(item.Soid);
		}

		public void SerializeCollection()
		{
			var mgr = new ServiceLayer.Membership.MemberChangeManager();
			mgr.SerializeCollection();
		}

		public void DeserializeCollection()
		{
			var mgr = new ServiceLayer.Membership.MemberChangeManager();
			mgr.DeserializeCollection();
		}

		public void Clear()
		{
			var mgr = new ServiceLayer.Membership.MemberChangeManager();
			mgr.Clear();
		}
	}
}
