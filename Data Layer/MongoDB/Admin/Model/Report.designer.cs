using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using NCSF.Portal.CommonLayer.Core;
using NCSF.Portal.CommonLayer.Core.Utility;
using NCSF.Portal.CommonLayer.Core.Extensions;

namespace NCSF.Portal.DataLayer.MongoDB.Admin.Model
{
	[BsonIgnoreExtraElements]
	public partial class Report : BaseDocument
	{
		#region Variables

		#endregion

		#region Properties
		public string ReportType { set; get; }
		public string ReportSoid { set; get; }
		public string OriginatorName { set; get; }
		public string OriginatorSoid { set; get; }
		public string ReportFullName { set; get; }
		public int RecordCount { set; get; }

		#endregion

		public Report()
			: base()
		{
		}

		public Report(CommonLayer.Data.Model.Admin.Report report, string userSoid, string userName) : base(report)
		{
			if (report == null)
				return;
			if (report.Soid.IsNullOrEmpty())
			{
				CreatedOn = DateTime.UtcNow;
				CreatedID = userSoid;
				CreatedBy = userName;
			}
			else
			{
				Id = new ObjectId(report.Soid);
				LastSavedOn = DateTime.UtcNow;
			}
			ReportType = report.ReportType;
			ReportSoid = report.ReportSoid;
			OriginatorName = report.OriginatorName;
			OriginatorSoid = report.OriginatorSoid;
			ReportFullName = report.ReportFullName;
			RecordCount = report.RecordCount;

		}

		public CommonLayer.Data.Model.Admin.Report ToModel()
		{
			var report = new CommonLayer.Data.Model.Admin.Report();
			report.Soid = Id.ToString();
			foreach (var update in Updates)
				report.Updates.Add(update.ToModel());
			report.CreatedAt = CreatedAt;
			report.CreatedBy = CreatedBy;
			report.CreatedID = CreatedID;
			report.CreatedOn = CreatedOn;
			foreach (var update in Modifications)
				report.Modifications.Add(update.ToModel());
			report.ReportType = ReportType;
			report.ReportSoid = ReportSoid;
			report.OriginatorName = OriginatorName;
			report.OriginatorSoid = OriginatorSoid;
			report.ReportFullName = ReportFullName;
			report.RecordCount = RecordCount;

			return report;
		}
	}
}
