using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using NCSF.Portal.CommonLayer.Core.Utility;
using NCSF.Portal.CommonLayer.Data.Model.Admin;

namespace NCSF.Portal.BusinessLayer.Admin
{
	public partial class ReportDefinitionManager
	{
		public IEnumerable<ReportDefinition> GetReportDefinitionList()
		{
			var mgr = new ServiceLayer.Admin.ReportDefinitionManager();
			return mgr.GetReportDefinitionList();
		}

		public long GetDocumentCount()
		{
			var mgr = new ServiceLayer.Admin.ReportDefinitionManager();
			return mgr.GetDocumentCount();
		}

		public List<ReportDefinition> GetReportDefinitionList(int pageSize, int pageNumber)
		{
			if (pageSize == 0)
				return GetReportDefinitionList().ToList();
			var mgr = new ServiceLayer.Admin.ReportDefinitionManager();
			return mgr.GetReportDefinitionList(pageSize, pageNumber).ToList();
		}

		public IEnumerable<CommonLayer.Data.API.Admin.ReportDefinition> Search(CommonLayer.Data.Filter.Admin.ReportDefinition filter)
		{
			var mgr = new ServiceLayer.Admin.ReportDefinitionManager();
			return mgr.Search(filter);
		}

		public ReportDefinition GetReportDefinition(string soid)
		{
			var mgr = new ServiceLayer.Admin.ReportDefinitionManager();
			return mgr.GetReportDefinition(soid);
		}

		public string SaveReportDefinition(ReportDefinition reportDefinition)
		{
			var mgr = new ServiceLayer.Admin.ReportDefinitionManager();
			return mgr.SaveReportDefinition(reportDefinition);
		}

		public void DeleteReportDefinition(string soid)
		{
			var mgr = new ServiceLayer.Admin.ReportDefinitionManager();
			mgr.DeleteReportDefinition(soid);
		}

		public CommonLayer.Core.Utility.UpdateResult Update(string userName, string userSoid, string ip, string soid, string fieldName, string data)
		{
			var mgr = new ServiceLayer.Admin.ReportDefinitionManager();
			CommonLayer.Core.Serialization.Log.Access.Record(userName, userSoid, ip, "ReportDefinition", soid, fieldName, data);
			return mgr.Update(userName, userSoid, soid, fieldName, data);
		}

		public List<UpdateResult> Update(string userSoid, string userName, CommonLayer.Core.Utility.BatchUpdateModel<CommonLayer.Data.Model.Admin.ReportDefinition> update)
		{
			var resultList = new List<UpdateResult>();
			var dbReportDefinition = GetReportDefinition(update.Item.Soid);
			var fieldNames = new List<string>() { "Name", "Path", "LastRunOn", "NextRunOn" };
			foreach (var fieldName in fieldNames)
			{
				string data = Convert.ToString(update.Item.GetValue(fieldName));
				if (update.FieldUpdates.Count == 0 || update.FieldUpdates.Contains(fieldName))
				{
					try
					{
						resultList.Add(dbReportDefinition.Update(userName, userSoid, fieldName, data));
					}
					catch (Exception ex)
					{
						resultList.Add(new UpdateResult() { Changed = false, Display = ex.Message, FieldName = fieldName, Data = data, Soid = userSoid });
					}
				}
			}
			SaveReportDefinition(dbReportDefinition);
			return resultList;
		}

		public CommonLayer.Data.Model.Admin.ReportDefinition Update(string userSoid, string userName, CommonLayer.Data.Model.Admin.ReportDefinition item)
		{
			var dbReportDefinition = GetReportDefinition(item.Soid);
			var fieldNames = new List<string>() { "Name", "Path", "LastRunOn", "NextRunOn" };
			foreach (var fieldName in fieldNames)
			{
				string data = Convert.ToString(item.GetValue(fieldName));
				try
				{
					dbReportDefinition.Update(userName, userSoid, fieldName, data);
				}
				catch (Exception ex)
				{
					new UpdateResult() { Changed = false, Display = ex.Message, FieldName = fieldName, Data = data, Soid = userSoid };
				}
			}
			SaveReportDefinition(dbReportDefinition);
			return GetReportDefinition(item.Soid);
		}

		public void SerializeCollection()
		{
			var mgr = new ServiceLayer.Admin.ReportDefinitionManager();
			mgr.SerializeCollection();
		}

		public void DeserializeCollection()
		{
			var mgr = new ServiceLayer.Admin.ReportDefinitionManager();
			mgr.DeserializeCollection();
		}

		public void Clear()
		{
			var mgr = new ServiceLayer.Admin.ReportDefinitionManager();
			mgr.Clear();
		}
	}
}
