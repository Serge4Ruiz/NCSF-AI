using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace NCSF.Portal.ServiceLayer.Exporters
{
	public class ExcelReportFoundations : ExcelWriter
	{
		public ExcelReportFoundations(string fileName, params string[] folderNames)
			: base(folderNames)
		{
			FileName = fileName;
		}

		/// <summary>
		/// 
		/// </summary>
		public override void CreateDocument()
		{
			base.CreateDocument();
			_xlPkg.Workbook.Worksheets.Delete(0);
			_ws = _xlPkg.Workbook.Worksheets.Add("Students");
			_ws.Cells[1, 1].Value = "Full Name";
			_ws.Cells[1, 2].Value = "Year In College";
			_ws.Cells[1, 3].Value = "Foundation";
			int rowIndex = 2;
			int colIndex = 1;
			var mgrStudents = new DataAccessLayer.Membership.MemberManager();
			foreach (var student in mgrStudents.GetMemberList().Where(s => s.IsStudent))
			{
				colIndex = 1;
				_ws.Cells[rowIndex, colIndex++].Value = student.NameFull;
				_ws.Cells[rowIndex, colIndex++].Value = student.YearInCollege;
				_ws.Cells[rowIndex, colIndex++].Value = student.Foundation;
				rowIndex++;
			}
			Save();
		}
	}
}
