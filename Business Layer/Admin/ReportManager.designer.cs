using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using NCSF.Portal.CommonLayer.Core.Utility;
using NCSF.Portal.CommonLayer.Data.Model.Admin;

namespace NCSF.Portal.BusinessLayer.Admin
{
	public partial class ReportManager
	{
		public IEnumerable<Report> GetReportList()
		{
			var mgr = new ServiceLayer.Admin.ReportManager();
			return mgr.GetReportList();
		}

		public long GetDocumentCount()
		{
			var mgr = new ServiceLayer.Admin.ReportManager();
			return mgr.GetDocumentCount();
		}

		public List<Report> GetReportList(int pageSize, int pageNumber)
		{
			if (pageSize == 0)
				return GetReportList().ToList();
			var mgr = new ServiceLayer.Admin.ReportManager();
			return mgr.GetReportList(pageSize, pageNumber).ToList();
		}

		public IEnumerable<CommonLayer.Data.API.Admin.Report> Search(CommonLayer.Data.Filter.Admin.Report filter)
		{
			var mgr = new ServiceLayer.Admin.ReportManager();
			return mgr.Search(filter);
		}

		public Report GetReport(string soid)
		{
			var mgr = new ServiceLayer.Admin.ReportManager();
			return mgr.GetReport(soid);
		}

		public string SaveReport(Report report)
		{
			var mgr = new ServiceLayer.Admin.ReportManager();
			return mgr.SaveReport(report);
		}

		public void DeleteReport(string soid)
		{
			var mgr = new ServiceLayer.Admin.ReportManager();
			mgr.DeleteReport(soid);
		}

		public CommonLayer.Core.Utility.UpdateResult Update(string userName, string userSoid, string ip, string soid, string fieldName, string data)
		{
			var mgr = new ServiceLayer.Admin.ReportManager();
			CommonLayer.Core.Serialization.Log.Access.Record(userName, userSoid, ip, "Report", soid, fieldName, data);
			return mgr.Update(userName, userSoid, soid, fieldName, data);
		}

		public List<UpdateResult> Update(string userSoid, string userName, CommonLayer.Core.Utility.BatchUpdateModel<CommonLayer.Data.Model.Admin.Report> update)
		{
			var resultList = new List<UpdateResult>();
			var dbReport = GetReport(update.Item.Soid);
			var fieldNames = new List<string>() { "ReportType", "ReportSoid", "OriginatorName", "OriginatorSoid", "ReportFullName", "RecordCount" };
			foreach (var fieldName in fieldNames)
			{
				string data = Convert.ToString(update.Item.GetValue(fieldName));
				if (update.FieldUpdates.Count == 0 || update.FieldUpdates.Contains(fieldName))
				{
					try
					{
						resultList.Add(dbReport.Update(userName, userSoid, fieldName, data));
					}
					catch (Exception ex)
					{
						resultList.Add(new UpdateResult() { Changed = false, Display = ex.Message, FieldName = fieldName, Data = data, Soid = userSoid });
					}
				}
			}
			SaveReport(dbReport);
			return resultList;
		}

		public CommonLayer.Data.Model.Admin.Report Update(string userSoid, string userName, CommonLayer.Data.Model.Admin.Report item)
		{
			var dbReport = GetReport(item.Soid);
			var fieldNames = new List<string>() { "ReportType", "ReportSoid", "OriginatorName", "OriginatorSoid", "ReportFullName", "RecordCount" };
			foreach (var fieldName in fieldNames)
			{
				string data = Convert.ToString(item.GetValue(fieldName));
				try
				{
					dbReport.Update(userName, userSoid, fieldName, data);
				}
				catch (Exception ex)
				{
					new UpdateResult() { Changed = false, Display = ex.Message, FieldName = fieldName, Data = data, Soid = userSoid };
				}
			}
			SaveReport(dbReport);
			return GetReport(item.Soid);
		}

		public void SerializeCollection()
		{
			var mgr = new ServiceLayer.Admin.ReportManager();
			mgr.SerializeCollection();
		}

		public void DeserializeCollection()
		{
			var mgr = new ServiceLayer.Admin.ReportManager();
			mgr.DeserializeCollection();
		}

		public void Clear()
		{
			var mgr = new ServiceLayer.Admin.ReportManager();
			mgr.Clear();
		}
	}
}
