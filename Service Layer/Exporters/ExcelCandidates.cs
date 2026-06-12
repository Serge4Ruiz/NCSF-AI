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
	public class ExcelCandidates : ExcelWriter
	{
		public ExcelCandidates()
			: base(_year.ToString(), "Candidate")
		{
			FileName = string.Format("Candidates-{0:yyyy-MM-dd}", DateTime.UtcNow.ToPST());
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
			_ws.Cells[1, colIndex++].Value = "Soid";
			_ws.Cells[1, colIndex++].Value = "Addr City";
			_ws.Cells[1, colIndex++].Value = "Addr Street";
			_ws.Cells[1, colIndex++].Value = "Addr Zip Code";
			_ws.Cells[1, colIndex++].Value = "AlternateOn";
			_ws.Cells[1, colIndex++].Value = "Application Soid";
			_ws.Cells[1, colIndex++].Value = "Approved On";
			_ws.Cells[1, colIndex++].Value = "Created On";
			_ws.Cells[1, colIndex++].Value = "Distance";
			_ws.Cells[1, colIndex++].Value = "First Name";
			_ws.Cells[1, colIndex++].Value = "Last Name";
			_ws.Cells[1, colIndex++].Value = "Full Name";
			_ws.Cells[1, colIndex++].Value = "Hotel";
			_ws.Cells[1, colIndex++].Value = "Interviewer Names";
			_ws.Cells[1, colIndex++].Value = "Interview Soid";
			_ws.Cells[1, colIndex++].Value = "Interview Time";
			_ws.Cells[1, colIndex++].Value = "Meal";
			_ws.Cells[1, colIndex++].Value = "Member Soid";
			_ws.Cells[1, colIndex++].Value = "Notes";
			_ws.Cells[1, colIndex++].Value = "Payment";
			_ws.Cells[1, colIndex++].Value = "Present";
			_ws.Cells[1, colIndex++].Value = "Rank";
			_ws.Cells[1, colIndex++].Value = "Rejected On";
			_ws.Cells[1, colIndex++].Value = "GPA Non Weighted";
			_ws.Cells[1, colIndex++].Value = "GPA Weighted";
			_ws.Cells[1, colIndex++].Value = "Slot";
			_ws.Cells[1, colIndex++].Value = "Soid";
			_ws.Cells[1, colIndex++].Value = "Sql Id";
			_ws.Cells[1, colIndex++].Value = "Status";
			_ws.Cells[1, colIndex++].Value = "Tolls";
			_ws.Cells[1, colIndex++].Value = "Travel Cost";
			_ws.Cells[1, colIndex++].Value = "Year";
			for (int i = 1; i <= colIndex; i++)
				_ws.Cells[1, i].Style.Font.Bold = true;
			var mgrCandidates = new DataAccessLayer.Nomination.CandidateManager();
			var qry = mgrCandidates.GetCandidateList().Where(c => c.Year == DateTime.Today.Year);
			int rowIndex = 2;
			foreach (var candidate in qry)
			{
				colIndex = 1;
				_ws.Cells[rowIndex, colIndex++].Value = candidate.Soid;
				_ws.Cells[rowIndex, colIndex++].Value = candidate.AddrCity;
				_ws.Cells[rowIndex, colIndex++].Value = candidate.AddrStreet;
				_ws.Cells[rowIndex, colIndex++].Value = candidate.AddrZipCode.ToZipCode();
				_ws.Cells[rowIndex, colIndex++].Value = (candidate.AlternateOn.HasValue ? candidate.AlternateOn.Value.ToString("MM/dd/yyyy HH:mm") : "");
				_ws.Cells[rowIndex, colIndex++].Value = candidate.ApplicationSoid;
				_ws.Cells[rowIndex, colIndex++].Value = (candidate.ApprovedOn.HasValue ? candidate.ApprovedOn.Value.ToString("MM/dd/yyyy HH:mm") : "");
				_ws.Cells[rowIndex, colIndex++].Value = candidate.CreatedOn.ToString("MM/dd/yyyy HH:mm");
				_ws.Cells[rowIndex, colIndex++].Value = candidate.Distance;
				_ws.Cells[rowIndex, colIndex++].Value = candidate.FirstName;
				_ws.Cells[rowIndex, colIndex++].Value = candidate.LastName;
				_ws.Cells[rowIndex, colIndex++].Value = candidate.FullName;
				_ws.Cells[rowIndex, colIndex++].Value = candidate.Hotel;
				_ws.Cells[rowIndex, colIndex++].Value = candidate.InterviewerNames;
				_ws.Cells[rowIndex, colIndex++].Value = candidate.InterviewSoid;
				_ws.Cells[rowIndex, colIndex++].Value = candidate.InterviewTime.ToString("MM/dd/yyyy HH:mm");
				_ws.Cells[rowIndex, colIndex++].Value = candidate.Meal;
				_ws.Cells[rowIndex, colIndex++].Value = candidate.MemberSoid;
				_ws.Cells[rowIndex, colIndex++].Value = candidate.Notes;
				_ws.Cells[rowIndex, colIndex++].Value = candidate.Payment;
				_ws.Cells[rowIndex, colIndex++].Value = candidate.Present;
				_ws.Cells[rowIndex, colIndex++].Value = candidate.Rank;
				_ws.Cells[rowIndex, colIndex++].Value = (candidate.RejectedOn.HasValue ? candidate.RejectedOn.Value.ToString("MM/dd/yyyy HH:mm") : "");
				_ws.Cells[rowIndex, colIndex++].Value = candidate.GPANonWeighted;
				_ws.Cells[rowIndex, colIndex++].Value = candidate.GPAWeighted;
				_ws.Cells[rowIndex, colIndex++].Value = candidate.Slot;
				_ws.Cells[rowIndex, colIndex++].Value = candidate.Soid;
				_ws.Cells[rowIndex, colIndex++].Value = candidate.SqlId;
				_ws.Cells[rowIndex, colIndex++].Value = candidate.Status;
				_ws.Cells[rowIndex, colIndex++].Value = candidate.Tolls;
				_ws.Cells[rowIndex, colIndex++].Value = candidate.TravelCost;
				_ws.Cells[rowIndex, colIndex++].Value = candidate.Year;
				rowIndex++;
			}
			//for (int i = 1; i <= colIndex; i++)
			//	_ws.Column(i).AutoFit();
			Save();
		}
	}
}
