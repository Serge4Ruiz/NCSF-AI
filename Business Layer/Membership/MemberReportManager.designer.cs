using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using NCSF.Portal.CommonLayer.Core.Utility;
using NCSF.Portal.CommonLayer.Data.Model.Membership;

namespace NCSF.Portal.BusinessLayer.Membership
{
	public partial class MemberReportManager
	{
		public IEnumerable<MemberReport> GetMemberReportList()
		{
			var mgr = new ServiceLayer.Membership.MemberReportManager();
			return mgr.GetMemberReportList();
		}

		public long GetDocumentCount()
		{
			var mgr = new ServiceLayer.Membership.MemberReportManager();
			return mgr.GetDocumentCount();
		}

		public List<MemberReport> GetMemberReportList(int pageSize, int pageNumber)
		{
			if (pageSize == 0)
				return GetMemberReportList().ToList();
			var mgr = new ServiceLayer.Membership.MemberReportManager();
			return mgr.GetMemberReportList(pageSize, pageNumber).ToList();
		}

		public IEnumerable<CommonLayer.Data.API.Membership.MemberReport> Search(CommonLayer.Data.Filter.Membership.MemberReport filter)
		{
			var mgr = new ServiceLayer.Membership.MemberReportManager();
			return mgr.Search(filter);
		}

		public MemberReport GetMemberReport(string soid)
		{
			var mgr = new ServiceLayer.Membership.MemberReportManager();
			return mgr.GetMemberReport(soid);
		}

		public string SaveMemberReport(MemberReport memberReport)
		{
			var mgr = new ServiceLayer.Membership.MemberReportManager();
			return mgr.SaveMemberReport(memberReport);
		}

		public void DeleteMemberReport(string soid)
		{
			var mgr = new ServiceLayer.Membership.MemberReportManager();
			mgr.DeleteMemberReport(soid);
		}

		public CommonLayer.Core.Utility.UpdateResult Update(string userName, string userSoid, string ip, string soid, string fieldName, string data)
		{
			var mgr = new ServiceLayer.Membership.MemberReportManager();
			CommonLayer.Core.Serialization.Log.Access.Record(userName, userSoid, ip, "MemberReport", soid, fieldName, data);
			return mgr.Update(userName, userSoid, soid, fieldName, data);
		}

		public List<UpdateResult> Update(string userSoid, string userName, CommonLayer.Core.Utility.BatchUpdateModel<CommonLayer.Data.Model.Membership.MemberReport> update)
		{
			var resultList = new List<UpdateResult>();
			var dbMemberReport = GetMemberReport(update.Item.Soid);
			var fieldNames = new List<string>() { "Name", "Description", "Definition" };
			foreach (var fieldName in fieldNames)
			{
				string data = Convert.ToString(update.Item.GetValue(fieldName));
				if (update.FieldUpdates.Count == 0 || update.FieldUpdates.Contains(fieldName))
				{
					try
					{
						resultList.Add(dbMemberReport.Update(userName, userSoid, fieldName, data));
					}
					catch (Exception ex)
					{
						resultList.Add(new UpdateResult() { Changed = false, Display = ex.Message, FieldName = fieldName, Data = data, Soid = userSoid });
					}
				}
			}
			SaveMemberReport(dbMemberReport);
			return resultList;
		}

		public CommonLayer.Data.Model.Membership.MemberReport Update(string userSoid, string userName, CommonLayer.Data.Model.Membership.MemberReport item)
		{
			var dbMemberReport = GetMemberReport(item.Soid);
			var fieldNames = new List<string>() { "Name", "Description", "Definition" };
			foreach (var fieldName in fieldNames)
			{
				string data = Convert.ToString(item.GetValue(fieldName));
				try
				{
					dbMemberReport.Update(userName, userSoid, fieldName, data);
				}
				catch (Exception ex)
				{
					new UpdateResult() { Changed = false, Display = ex.Message, FieldName = fieldName, Data = data, Soid = userSoid };
				}
			}
			SaveMemberReport(dbMemberReport);
			return GetMemberReport(item.Soid);
		}

		public void SerializeCollection()
		{
			var mgr = new ServiceLayer.Membership.MemberReportManager();
			mgr.SerializeCollection();
		}

		public void DeserializeCollection()
		{
			var mgr = new ServiceLayer.Membership.MemberReportManager();
			mgr.DeserializeCollection();
		}

		public void Clear()
		{
			var mgr = new ServiceLayer.Membership.MemberReportManager();
			mgr.Clear();
		}
	}
}
