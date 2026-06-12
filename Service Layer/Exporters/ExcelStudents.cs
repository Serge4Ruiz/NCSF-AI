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
	public class ExcelStudents : ExcelWriter
	{
		public ExcelStudents()
			: base("Membership")
		{
			FileName = string.Format("Students-{0:yyyy-MM-dd}", DateTime.UtcNow.ToPST());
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
			_ws.Cells[1, colIndex++].Value = "Foundation";
			_ws.Cells[1, colIndex++].Value = "Year In College";
			_ws.Cells[1, colIndex++].Value = "Check Date";
			_ws.Cells[1, colIndex++].Value = "Check #";
			_ws.Cells[1, colIndex++].Value = "Amount";
			for (int i = 1; i <= colIndex; i++)
				_ws.Cells[1, i].Style.Font.Bold = true;
			var mgrMembers = new DataAccessLayer.Membership.MemberManager();
			var qry = mgrMembers.GetMemberList().Where(m => m.IsStudent).OrderBy(m => m.Foundation).ThenBy(m => m.NameFull);
			int rowIndex = 2;
			foreach (var member in qry)
			{
				colIndex = 1;
				_ws.Cells[rowIndex, colIndex++].Value = member.Soid;
				_ws.Cells[rowIndex, colIndex++].Value = member.NameFull;
				_ws.Cells[rowIndex, colIndex++].Value = member.Foundation;
				_ws.Cells[rowIndex, colIndex++].Value = member.YearInCollege;
				rowIndex++;
			}
			//for (int i = 1; i <= colIndex; i++)
			//	_ws.Column(i).AutoFit();
			Save();
		}
	}
}
