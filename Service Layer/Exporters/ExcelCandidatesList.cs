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
	/// Exports all the Nominations
	/// </summary>
	public class ExcelCandidatesList : ExcelWriter
	{
		public ExcelCandidatesList()
			: base(_year.ToString(), "Candidate")
		{
			FileName = string.Format("Candidates_List-{0:yyyy-MM-dd}", DateTime.UtcNow.ToPST());
		}

		/// <summary>
		/// 
		/// </summary>
		public override void CreateDocument()
		{
			base.CreateDocument();
			int colIndex = 1;
			_xlPkg.Workbook.Worksheets.Delete(0);
			_ws = _xlPkg.Workbook.Worksheets.Add("Candidates");
			_ws.Cells[1, colIndex++].Value = "Rank";
			_ws.Cells[1, colIndex++].Value = "Last Name";
			_ws.Cells[1, colIndex++].Value = "First Name";
			_ws.Cells[1, colIndex++].Value = "Time";
			_ws.Cells[1, colIndex++].Value = "Team";
			for (int i = 1; i <= colIndex; i++)
				_ws.Cells[1, i].Style.Font.Bold = true;
			var mgrCandidates = new DataAccessLayer.Nomination.CandidateManager();
			var qry = mgrCandidates.GetCandidateList().Where(c => c.Year == DateTime.Today.Year).OrderBy(c => c.InterviewTime).ThenBy(c => c.LastName);
			int rowIndex = 2;
			foreach (var candidate in qry)
			{
				colIndex = 1;
				_ws.Cells[rowIndex, colIndex++].Value = candidate.Rank;
				_ws.Cells[rowIndex, colIndex++].Value = candidate.LastName;
				_ws.Cells[rowIndex, colIndex++].Value = candidate.FirstName;
				_ws.Cells[rowIndex, colIndex++].Value = candidate.InterviewTime.AddHours(1).ToString("h:mm");
				_ws.Cells[rowIndex, colIndex++].Value = candidate.InterviewerNames;
				rowIndex++;
			}
			//for (int i = 1; i <= colIndex; i++)
			//	_ws.Column(i).AutoFit();
			Save();
		}
	}
}
