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
	/// Exports all the Applications
	/// </summary>
	public class ExcelApplicationsReport : ExcelWriter
	{
		public ExcelApplicationsReport()
			: base(_year.ToString(), "Nomination")
		{
			FileName = string.Format("Applications-{0:yyyy-MM-dd}", DateTime.UtcNow.ToPST());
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
			int colIndex = 1;
			_xlPkg.Workbook.Worksheets.Delete(0);
			var wsApps = _xlPkg.Workbook.Worksheets.Add("Applications");
			#region Application
			wsApps.Cells[1, colIndex++].Value = "Year";
			wsApps.Cells[1, colIndex++].Value = "Rank";
			wsApps.Cells[1, colIndex++].Value = "Status";
			wsApps.Cells[1, colIndex++].Value = "First Name";
			wsApps.Cells[1, colIndex++].Value = "Middle Name";
			wsApps.Cells[1, colIndex++].Value = "Last Name";
			wsApps.Cells[1, colIndex++].Value = "Street";
			wsApps.Cells[1, colIndex++].Value = "Line 2";
			wsApps.Cells[1, colIndex++].Value = "City";
			wsApps.Cells[1, colIndex++].Value = "State";
			wsApps.Cells[1, colIndex++].Value = "Zip Code";
			wsApps.Cells[1, colIndex++].Value = "Email Address";
			wsApps.Cells[1, colIndex++].Value = "Phone Number";
			wsApps.Cells[1, colIndex++].Value = "Phone Type";
			wsApps.Cells[1, colIndex++].Value = "User Name";
			wsApps.Cells[1, colIndex++].Value = "Password";
			#endregion
			wsApps.Cells[1, 1, 1, colIndex - 1].Style.Font.Bold = true;
			var mgrApplications = new DataAccessLayer.Nomination.ApplicationManager();
			var qry = mgrApplications.GetApplicationList().Where(a => a.Year == DateTime.Today.Year);
			int rowIndex = 2;
			foreach (var application in qry)
			{
				colIndex = 1;
				#region Application
				wsApps.Cells[rowIndex, colIndex++].Value = application.Year;
				wsApps.Cells[rowIndex, colIndex++].Value = application.Rank;
				wsApps.Cells[rowIndex, colIndex++].Value = application.Status;
				wsApps.Cells[rowIndex, colIndex++].Value = application.NameFirst;
				wsApps.Cells[rowIndex, colIndex++].Value = application.NameMiddle;
				wsApps.Cells[rowIndex, colIndex++].Value = application.NameLast;
				wsApps.Cells[rowIndex, colIndex++].Value = application.AddrStreet;
				wsApps.Cells[rowIndex, colIndex++].Value = application.AddrLine2;
				wsApps.Cells[rowIndex, colIndex++].Value = application.AddrCity;
				wsApps.Cells[rowIndex, colIndex++].Value = application.AddrState;
				wsApps.Cells[rowIndex, colIndex++].Value = application.AddrZip.ToZipCode();
				wsApps.Cells[rowIndex, colIndex++].Value = application.EmailAddress.ToEmailAddress();
				wsApps.Cells[rowIndex, colIndex++].Value = application.PhoneNumber;
				wsApps.Cells[rowIndex, colIndex++].Value = application.PhoneType;
				wsApps.Cells[rowIndex, colIndex++].Value = application.UserName;
				wsApps.Cells[rowIndex, colIndex++].Value = application.Password.Base64Decode();
				#endregion
				rowIndex++;
			}
			//for (int i = 1; i < colIndex; i++)
			//	wsApps.Column(i).AutoFit();
			Save();
		}
	}
}
