using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using NCSF.Portal.CommonLayer.Core.Extensions;
using OfficeOpenXml.FormulaParsing.Excel.Functions.Logical;

namespace NCSF.Portal.ServiceLayer.Exporters
{
	/// <summary>
	/// Exports all the Nominations
	/// </summary>
	public class ExcelCandidatesDecision : ExcelWriter
	{
		public ExcelCandidatesDecision()
			: base(_year.ToString(), "Candidate")
		{
			FileName = string.Format("Candidates_Decision-{0:yyyy-MM-dd}", DateTime.UtcNow.ToPST());
		}

		/// <summary>
		/// 
		/// </summary>
		public override void CreateDocument()
		{
			base.CreateDocument();
			var mgrCandidates = new DataAccessLayer.Nomination.CandidateManager();
			var mgrApplications = new DataAccessLayer.Nomination.ApplicationManager();
			var decisions = new List<string>() { "Approved", "Pending", "Rejected", "Alternate", "Underachiever", "Declined", "Not Considered" };
			//var decisions = mgrCandidates.GetCandidateList().Where(c => c.Year == DateTime.Today.Year && c.Decision != null).Select(c => c.Decision).Distinct().ToList();
			//decisions.Remove("_");
			if (decisions != null && decisions.Any())
			{
				_xlPkg.Workbook.Worksheets.Delete(0);
				foreach (string decision in decisions)
				{
					var sheet = _ws.Workbook.Worksheets.Add(decision);
					int colIndex = 1;
					int rowIndex = 2;
					sheet.Cells[1, colIndex++].Value = "Rank";
					sheet.Cells[1, colIndex++].Value = "Last Name";
					sheet.Cells[1, colIndex++].Value = "First Name";
					sheet.Cells[1, colIndex++].Value = "Address";
					sheet.Cells[1, colIndex++].Value = "Line 2";
					sheet.Cells[1, colIndex++].Value = "City";
					sheet.Cells[1, colIndex++].Value = "State";
					sheet.Cells[1, colIndex++].Value = "Zip Code";
					sheet.Cells[1, 1, 1, colIndex].Style.Font.Bold = true;
					foreach (var candidate in mgrCandidates.GetCandidateList().Where(c => c.Year == DateTime.Today.Year && c.Decision == decision))
					{
						colIndex = 1;
						var application = mgrApplications.GetApplication(candidate.ApplicationSoid);
						sheet.Cells[rowIndex, colIndex++].Value = candidate.Rank;
						sheet.Cells[rowIndex, colIndex++].Value = candidate.LastName;
						sheet.Cells[rowIndex, colIndex++].Value = candidate.FirstName;
						sheet.Cells[rowIndex, colIndex++].Value = application.AddrStreet;
						sheet.Cells[rowIndex, colIndex++].Value = application.AddrLine2;
						sheet.Cells[rowIndex, colIndex++].Value = application.AddrCity;
						sheet.Cells[rowIndex, colIndex++].Value = "CA";
						sheet.Cells[rowIndex, colIndex++].Value = application.AddrZip;
						rowIndex++;
					}
					//for (int i = 1; i <= colIndex; i++)
					//	sheet.Column(i).AutoFit();
				}
			}
			Save();
		}
	}
}
