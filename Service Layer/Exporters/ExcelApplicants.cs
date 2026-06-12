using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using NCSF.Portal.CommonLayer.Core.Extensions;

namespace NCSF.Portal.ServiceLayer.Exporters
{
	/// <summary>
	/// Exports all the Applicants
	/// </summary>
	public class ExcelApplicants : ExcelWriter
	{
		public ExcelApplicants()
			: base(_year.ToString(), "Nomination")
		{
			FileName = string.Format("Applicants-{0:yyyy-MM-dd}", DateTime.UtcNow.ToPST());
		}

		/// <summary>
		/// 
		/// </summary>
		public override void CreateDocument()
		{
			base.CreateDocument();
			int colAppsIndex = 1;
			int colDepsIndex = 1;
			_xlPkg.Workbook.Worksheets.Delete(0);
			var wsApps = _xlPkg.Workbook.Worksheets.Add("Applications");
			var wsDeps = _xlPkg.Workbook.Worksheets.Add("Dependents");
			#region Application
			wsApps.Cells[1, colAppsIndex++].Value = "Year";
			wsApps.Cells[1, colAppsIndex++].Value = "Name First";
			wsApps.Cells[1, colAppsIndex++].Value = "Name Last";
			wsApps.Cells[1, colAppsIndex++].Value = "Addr Street";
			wsApps.Cells[1, colAppsIndex++].Value = "Addr Line 2";
			wsApps.Cells[1, colAppsIndex++].Value = "Addr City";
			wsApps.Cells[1, colAppsIndex++].Value = "Addr State";
			wsApps.Cells[1, colAppsIndex++].Value = "Addr Zip";
			wsApps.Cells[1, colAppsIndex++].Value = "Email Address";
			wsApps.Cells[1, colAppsIndex++].Value = "User Name";
			wsApps.Cells[1, colAppsIndex++].Value = "Password";
			wsApps.Cells[1, colAppsIndex++].Value = "Created On";
			#endregion
			var mgrApplications = new DataAccessLayer.Nomination.ApplicationManager();
			var qry = mgrApplications.GetApplicationList().Where(a => a.Year == DateTime.Today.Year);
			int rowIndex = 2;
			int rowDepsIndex = 2;
			foreach (var application in qry)
			{
				colAppsIndex = 1;
				#region Application
				wsApps.Cells[rowIndex, colAppsIndex++].Value = application.Year;
				wsApps.Cells[rowIndex, colAppsIndex++].Value = application.NameFirst;
				wsApps.Cells[rowIndex, colAppsIndex++].Value = application.NameLast;
				wsApps.Cells[rowIndex, colAppsIndex++].Value = application.AddrStreet;
				wsApps.Cells[rowIndex, colAppsIndex++].Value = application.AddrLine2;
				wsApps.Cells[rowIndex, colAppsIndex++].Value = application.AddrCity;
				wsApps.Cells[rowIndex, colAppsIndex++].Value = application.AddrState;
				wsApps.Cells[rowIndex, colAppsIndex++].Value = application.AddrZip.ToZipCode();
				wsApps.Cells[rowIndex, colAppsIndex++].Value = application.EmailAddress.ToEmailAddress();
				wsApps.Cells[rowIndex, colAppsIndex++].Value = application.UserName;
				wsApps.Cells[rowIndex, colAppsIndex++].Value = application.Password;
				wsApps.Cells[rowIndex, colAppsIndex++].Value = application.CreatedOn > DateTime.MinValue ? application.CreatedOn.ToString("MM/dd/yyyy HH:mm") : "";
				#endregion
				rowIndex++;
			}
			for (int i = 1; i < colAppsIndex; i++)
				wsApps.Column(i).AutoFit();
			for (int i = 1; i < colDepsIndex; i++)
				wsDeps.Column(i).AutoFit();
			Save();
		}
	}
}
