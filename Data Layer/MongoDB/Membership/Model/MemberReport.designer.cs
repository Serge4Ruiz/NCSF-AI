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
	public partial class MemberReport : BaseDocument
	{
		#region Variables
		private List<MemberReportFilter> _FilterFields;
		private List<MemberReportColumn> _FilterColumns;
		private List<MemberReportRun> _FilterRuns;

		#endregion

		#region Properties
		public string Name { set; get; }
		public string Description { set; get; }
		public string Definition { set; get; }
		public List<MemberReportFilter> FilterFields { set { _FilterFields = value; } get { return _FilterFields ?? (_FilterFields = new List<MemberReportFilter>()); } }
		public List<MemberReportColumn> FilterColumns { set { _FilterColumns = value; } get { return _FilterColumns ?? (_FilterColumns = new List<MemberReportColumn>()); } }
		public List<MemberReportRun> FilterRuns { set { _FilterRuns = value; } get { return _FilterRuns ?? (_FilterRuns = new List<MemberReportRun>()); } }

		#endregion

		public MemberReport()
			: base()
		{
		}

		public MemberReport(CommonLayer.Data.Model.Membership.MemberReport memberReport, string userSoid, string userName) : base(memberReport)
		{
			if (memberReport == null)
				return;
			if (memberReport.Soid.IsNullOrEmpty())
			{
				CreatedOn = DateTime.UtcNow;
				CreatedID = userSoid;
				CreatedBy = userName;
			}
			else
			{
				Id = new ObjectId(memberReport.Soid);
				LastSavedOn = DateTime.UtcNow;
			}
			Name = memberReport.Name;
			Description = memberReport.Description;
			Definition = memberReport.Definition;
			foreach (var memberReportFilter in memberReport.FilterFields)
				FilterFields.Add(new MemberReportFilter(memberReportFilter, userSoid, userName));
			foreach (var memberReportColumn in memberReport.FilterColumns)
				FilterColumns.Add(new MemberReportColumn(memberReportColumn, userSoid, userName));
			foreach (var memberReportRun in memberReport.FilterRuns)
				FilterRuns.Add(new MemberReportRun(memberReportRun, userSoid, userName));

		}

		public CommonLayer.Data.Model.Membership.MemberReport ToModel()
		{
			var memberReport = new CommonLayer.Data.Model.Membership.MemberReport();
			memberReport.Soid = Id.ToString();
			foreach (var update in Updates)
				memberReport.Updates.Add(update.ToModel());
			memberReport.CreatedAt = CreatedAt;
			memberReport.CreatedBy = CreatedBy;
			memberReport.CreatedID = CreatedID;
			memberReport.CreatedOn = CreatedOn;
			foreach (var update in Modifications)
				memberReport.Modifications.Add(update.ToModel());
			memberReport.Name = Name;
			memberReport.Description = Description;
			memberReport.Definition = Definition;
			foreach (var memberReportFilter in FilterFields)
				memberReport.FilterFields.Add(memberReportFilter.ToModel());
			foreach (var memberReportColumn in FilterColumns)
				memberReport.FilterColumns.Add(memberReportColumn.ToModel());
			foreach (var memberReportRun in FilterRuns)
				memberReport.FilterRuns.Add(memberReportRun.ToModel());

			return memberReport;
		}
	}
}
