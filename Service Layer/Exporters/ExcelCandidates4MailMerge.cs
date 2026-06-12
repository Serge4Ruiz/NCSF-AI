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
	public class ExcelCandidates4MailMerge : ExcelWriter
	{
		public ExcelCandidates4MailMerge()
			: base(_year.ToString(), "Candidate")
		{
			FileName = string.Format("Candidates-MailMerge-{0:yyyy-MM-dd}", DateTime.UtcNow.ToPST());
		}

		/// <summary>
		/// 
		/// </summary>
		public override void CreateDocument()
		{
			base.CreateDocument();
			_xlPkg.Workbook.Worksheets.Delete(0);
			int colIndex = 1;
			_ws = _xlPkg.Workbook.Worksheets.Add("Approved");
			_ws.Cells[1, colIndex++].Value = "Full Name";
			_ws.Cells[1, colIndex++].Value = "Street";
			_ws.Cells[1, colIndex++].Value = "City";
			_ws.Cells[1, colIndex++].Value = "State";
			_ws.Cells[1, colIndex++].Value = "Zip Code";
			for (int i = 1; i <= colIndex; i++)
				_ws.Cells[1, i].Style.Font.Bold = true;
			var mgrCandidates = new DataAccessLayer.Nomination.CandidateManager();
			var qry = mgrCandidates.GetCandidateList().Where(c => c.Year == DateTime.Today.Year && c.ApprovedOn.HasValue).OrderBy(c => c.Rank);
			int rowIndex = 2;
			foreach (var candidate in qry)
			{
				colIndex = 1;
				_ws.Cells[rowIndex, colIndex++].Value = candidate.FullName;
				_ws.Cells[rowIndex, colIndex++].Value = candidate.AddrStreet;
				_ws.Cells[rowIndex, colIndex++].Value = candidate.AddrCity;
				_ws.Cells[rowIndex, colIndex++].Value = "CA";
				_ws.Cells[rowIndex, colIndex++].Value = candidate.AddrZipCode.ToZipCode();
				rowIndex++;
			}
			//for (int i = 1; i <= colIndex; i++)
			//	_ws.Column(i).AutoFit();
			colIndex = 1;
			_ws = _xlPkg.Workbook.Worksheets.Add("Rejected");
			_ws.Cells[1, colIndex++].Value = "Full Name";
			_ws.Cells[1, colIndex++].Value = "Street";
			_ws.Cells[1, colIndex++].Value = "City";
			_ws.Cells[1, colIndex++].Value = "State";
			_ws.Cells[1, colIndex++].Value = "Zip Code";
			for (int i = 1; i <= colIndex; i++)
				_ws.Cells[1, i].Style.Font.Bold = true;
			qry = mgrCandidates.GetCandidateList().Where(c => c.Year == DateTime.Today.Year && c.RejectedOn.HasValue).OrderBy(c => c.Rank); ;
			rowIndex = 2;
			foreach (var candidate in qry)
			{
				colIndex = 1;
				_ws.Cells[rowIndex, colIndex++].Value = candidate.FullName;
				_ws.Cells[rowIndex, colIndex++].Value = candidate.AddrStreet;
				_ws.Cells[rowIndex, colIndex++].Value = candidate.AddrCity;
				_ws.Cells[rowIndex, colIndex++].Value = "CA";
				_ws.Cells[rowIndex, colIndex++].Value = candidate.AddrZipCode.ToZipCode();
				rowIndex++;
			}
			//for (int i = 1; i <= colIndex; i++)
			//	_ws.Column(i).AutoFit();
			Save();
		}
	}
}
