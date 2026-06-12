using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Newtonsoft.Json;

namespace NCSF.Portal.BusinessLayer.Membership
{
	public partial class MemberReportManager
	{
		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		public string BuildReportFoundation()
		{
			var exporter = new ServiceLayer.Exporters.ExcelReportFoundations("Foundations");
			exporter.CreateDocument();
			return exporter.FileName;
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="filter"></param>
		/// <param name="columns"></param>
		/// <returns></returns>
		public string RunReport(string reportSoid)
		{
			var report = GetMemberReport(reportSoid);
			var parameters = JsonConvert.DeserializeObject<CommonLayer.Data.API.Membership.ReportDefinition>(report.Definition);
			var mgrMembers = new ServiceLayer.Membership.MemberManager();
			var memberList = mgrMembers.Filter(parameters.Criteria);
			var exporter = new ServiceLayer.Exporters.ExcelMembershipReport(memberList, parameters.FieldNames);
			exporter.CreateDocument();
			return exporter.FileFullName;
		}
	}
}
