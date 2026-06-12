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
	public class ExcelAdvisorStudentRelationships : ExcelWriter
	{
		public ExcelAdvisorStudentRelationships()
			: base("Membership")
		{
			FileName = string.Format("Advisor Students links - {0:yyyy-MM-dd_HH-mm-ss}", DateTime.UtcNow.ToPST());
		}

		/// <summary>
		/// 
		/// </summary>
		public override void CreateDocument()
		{
			base.CreateDocument();
			var mgrMembers = new DataAccessLayer.Membership.MemberManager();
			int rowIndex = 2;
			_xlPkg.Workbook.Worksheets.Delete(0);
			var wsAdvisors = _xlPkg.Workbook.Worksheets.Add("Advisors");
			wsAdvisors.Cells[1, 1].Value = "Advisor Soid";
			wsAdvisors.Cells[1, 2].Value = "Advisor Name";
			wsAdvisors.Cells[1, 3].Value = "Student Soid";
			wsAdvisors.Cells[1, 4].Value = "Student Name";
			wsAdvisors.Cells[1, 5].Value = "Student Member Soid";
			wsAdvisors.Cells[1, 6].Value = "Student Advisor Soid";
			wsAdvisors.Cells[1, 7].Value = "Student Advisor Name";
			wsAdvisors.Cells[1, 8].Value = "Year in College";
			wsAdvisors.Cells[1, 8].Value = "Type";
			wsAdvisors.Cells[1, 9].Value = "Matched";
			var qryAdvisors = mgrMembers.GetMemberList().Where(m => m.Students.Any());
			foreach (var advisor in qryAdvisors)
			{
				foreach (var advisorStudent in advisor.Students)
				{
					wsAdvisors.Cells[rowIndex, 1].Value = advisor.Soid;
					wsAdvisors.Cells[rowIndex, 2].Value = advisor.NameFull;
					wsAdvisors.Cells[rowIndex, 3].Value = advisorStudent.Soid;
					wsAdvisors.Cells[rowIndex, 4].Value = advisorStudent.MemberName;
					wsAdvisors.Cells[rowIndex, 5].Value = advisorStudent.MemberSoid;
					try
					{
						var student = mgrMembers.GetMember(advisorStudent.MemberSoid);
						wsAdvisors.Cells[rowIndex, 6].Value = student.AdvisorSoid;
						wsAdvisors.Cells[rowIndex, 7].Value = student.AdvisorName;
						wsAdvisors.Cells[rowIndex, 8].Value = student.YearInCollege;
						wsAdvisors.Cells[rowIndex, 9].Value = student.Type;
						if (advisor.Soid != student.AdvisorSoid)
							wsAdvisors.Cells[rowIndex, 10].Value =  1;
					}
					catch (Exception ex)
					{
						Console.WriteLine($"{advisorStudent.MemberSoid} - {advisorStudent.MemberName}");
						wsAdvisors.Cells[rowIndex, 6].Value = "Error";
					}
					rowIndex++;
				}
			}
			for (int colIndex = 1; colIndex <= 10; colIndex++)
				wsAdvisors.Column(colIndex).AutoFit();
			var wsStudents = _xlPkg.Workbook.Worksheets.Add("Students");
			wsStudents.Cells[1, 1].Value = "Student Soid";
			wsStudents.Cells[1, 2].Value = "Student Name";
			wsStudents.Cells[1, 3].Value = "Advisor Soid";
			wsStudents.Cells[1, 4].Value = "Advisor Name";
			wsStudents.Cells[1, 5].Value = "Advisor Included";
			var qryStudents = mgrMembers.GetMemberList().Where(m => m.AdvisorSoid != null || m.IsStudent);
			rowIndex = 2;
			foreach (var student in qryStudents)
			{
				wsStudents.Cells[rowIndex, 1].Value = student.Soid;
				wsStudents.Cells[rowIndex, 2].Value = student.NameFull;
				wsStudents.Cells[rowIndex, 3].Value = student.AdvisorSoid;
				wsStudents.Cells[rowIndex, 4].Value = student.AdvisorName;
				try
				{
					var advisor = mgrMembers.GetMember(student.AdvisorSoid);
					if (!advisor.Students.Any(s => s.MemberSoid == student.Soid))
					wsStudents.Cells[rowIndex, 5].Value = 1;
				}
				catch (Exception ex)
				{
					Console.WriteLine($"{student.AdvisorSoid} - {student.AdvisorName}");
					wsStudents.Cells[rowIndex, 5].Value = "Error";
				}
				rowIndex++;
			}
			for (int colIndex = 1; colIndex < 6; colIndex++)
				wsStudents.Column(colIndex).AutoFit();
			Save();
		}
	}
}
