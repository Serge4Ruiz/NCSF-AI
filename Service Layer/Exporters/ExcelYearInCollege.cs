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
	public class ExcelYearInCollege : ExcelWriter
	{
		private List<CommonLayer.Data.API.Membership.MemberYearChange> _students;

		public ExcelYearInCollege()
			: base("YearInCollege")
		{
			FileName = string.Format("Year_In_College-{0:yyyy-MM-dd}", DateTime.UtcNow.ToPST());
		}

		public List<CommonLayer.Data.API.Membership.MemberYearChange> Students
		{
			set
			{
				_students = value;
			}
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
			_ws.Cells[1, colIndex++].Value = "Name";
			_ws.Cells[1, colIndex++].Value = "School Year";
			_ws.Cells[1, colIndex++].Value = "Last Change";
			_ws.Cells[1, colIndex++].Value = "On Leave";
			for (int i = 1; i <= colIndex; i++)
				_ws.Cells[1, i].Style.Font.Bold = true;
			int rowIndex = 2;
			foreach (var member in _students)
			{
				if (member.IsCandidate)
					member.YearInCollege = "Candidate";
				colIndex = 1;
				_ws.Cells[rowIndex, colIndex++].Value = member.Soid;
				_ws.Cells[rowIndex, colIndex++].Value = member.NameFull;
				_ws.Cells[rowIndex, colIndex++].Value = member.YearInCollege;
				_ws.Cells[rowIndex, colIndex++].Value = member.YearChangedOn.HasValue ? member.YearChangedOn.Value.ToString("MM/dd/yyyy") : "";
				if (member.OnLeaveSince.HasValue)
				_ws.Cells[rowIndex, colIndex++].Value = $"Since {member.OnLeaveSince.Value:MM/dd/yyyy)}";
				rowIndex++;
			}
			for (int i = 1; i <= colIndex; i++)
				_ws.Column(i).AutoFit();
			Save();
		}
	}
}
