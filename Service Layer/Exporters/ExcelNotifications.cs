using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using NCSF.Portal.CommonLayer.Core.Extensions;

namespace NCSF.Portal.ServiceLayer.Exporters
{
	public class ExcelNotifications : ExcelWriter
	{
		public ExcelNotifications()
			: base(_year.ToString(), "Nomination")
		{
			FileName = string.Format("ExcelNotifications-{0:yyyy-MM-dd}", DateTime.UtcNow.ToPST());
			int year = DateTime.Today.AddMonths(2).Year;
			RerouteFolder(_year.ToString(), year.ToString());
			_year = year;
		}

		/// <summary>
		/// 
		/// </summary>
		public override void CreateDocument()
		{
			base.CreateDocument();
			_xlPkg.Workbook.Worksheets.Delete(0);
			var mgrProcesses = new DataAccessLayer.Nomination.NominationProcessManager();
			var process = mgrProcesses.GetNominationProcessList().FirstOrDefault(p => p.Year == _year);
			CreateSheet(process, "Approved");
			CreateSheet(process, "Underachiever");
			CreateSheet(process, "Alternate");
			CreateSheet(process, "Rejected");
			CreateSheet(process, "Pending");
			Save();
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="process"></param>
		/// <param name="status"></param>
		private void CreateSheet(CommonLayer.Data.Model.Nomination.NominationProcess process, string status)
		{
			_ws = _xlPkg.Workbook.Worksheets.Add(status);
			var mgrApplications = new DataAccessLayer.Nomination.ApplicationManager();
			var qry = mgrApplications.GetApplicationList().Where(a => a.NominationProcessSoid == process.Soid && a.Status == status).OrderBy(a => a.Rank);
			int rowIndex = 2;
			foreach (var nomination in qry)
			{
				rowIndex++;
			}
			//for (int i = 1; i <= 10; i++)
			//	_ws.Column(i).AutoFit();
		}
	}
}
