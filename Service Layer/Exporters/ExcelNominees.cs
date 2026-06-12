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
	/// Exports all the completed nominations
	/// </summary>
	public class ExcelNominees : ExcelWriter
	{
		public ExcelNominees()
			: base(_year.ToString(), "Nomination")
		{
			FileName = string.Format("Nominees-{0:yyyy-MM-dd}", DateTime.UtcNow.ToPST());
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
			_ws = _xlPkg.Workbook.Worksheets.Add("Schools");
			_ws.Cells[1, colIndex++].Value = "First Name";
			_ws.Cells[1, colIndex++].Value = "Last Name";
			_ws.Cells[1, colIndex++].Value = "Street";
			_ws.Cells[1, colIndex++].Value = "Line 2";
			_ws.Cells[1, colIndex++].Value = "City";
			_ws.Cells[1, colIndex++].Value = "State";
			_ws.Cells[1, colIndex++].Value = "Zip";
			_ws.Cells[1, colIndex++].Value = "Email Address";
			_ws.Cells[1, colIndex++].Value = "Password";
			_ws.Cells[1, colIndex++].Value = "Access Code";
			for (int i = 1; i <= colIndex; i++)
				_ws.Cells[1, i].Style.Font.Bold = true;
			var mgrNominationProcess = new DataAccessLayer.Nomination.NominationProcessManager();
			var process = mgrNominationProcess.GetNominationProcessList().FirstOrDefault(p => p.Year == DateTime.Now.Year);
			if (process != null)
			{
				var qry = process.Nominations.Where(n => n.CompletedOn.HasValue && !n.DocsSentOn.HasValue);
				int rowIndex = 2;
				foreach (var nominee in qry)
				{
					colIndex = 1;
					_ws.Cells[rowIndex, colIndex++].Value = nominee.NameFirst;
					_ws.Cells[rowIndex, colIndex++].Value = nominee.NameLast;
					_ws.Cells[rowIndex, colIndex++].Value = nominee.AddrStreet;
					_ws.Cells[rowIndex, colIndex++].Value = nominee.AddrLine2;
					_ws.Cells[rowIndex, colIndex++].Value = nominee.AddrCity;
					_ws.Cells[rowIndex, colIndex++].Value = nominee.AddrState;
					_ws.Cells[rowIndex, colIndex++].Value = nominee.AddrZip.ToZipCode();
					_ws.Cells[rowIndex, colIndex++].Value = nominee.EmailAddress.ToEmailAddress();
					_ws.Cells[rowIndex, colIndex++].Value = nominee.Password;
					_ws.Cells[rowIndex, colIndex++].Value = nominee.AccessCode;
					rowIndex++;
				}
			}
			for (int i = 1; i <= colIndex; i++)
				_ws.Column(i).AutoFit();
			Save();
		}
	}
}
