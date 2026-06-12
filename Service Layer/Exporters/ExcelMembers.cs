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
	public class ExcelMembers : ExcelWriter
	{
		public ExcelMembers()
			: base("Membership")
		{
			FileName = string.Format("Members-{0:yyyy-MM-dd}", DateTime.UtcNow.ToPST());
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
			_ws.Cells[1, colIndex++].Value = "Advisor Email Address";
			_ws.Cells[1, colIndex++].Value = "Advisor Name";
			_ws.Cells[1, colIndex++].Value = "Advisor Phone Number";
			_ws.Cells[1, colIndex++].Value = "Advisor Soid";
			_ws.Cells[1, colIndex++].Value = "Awarded On";
			_ws.Cells[1, colIndex++].Value = "Banquet Area Name";
			_ws.Cells[1, colIndex++].Value = "Banquet Area Soid";
			_ws.Cells[1, colIndex++].Value = "Birth Place";
			_ws.Cells[1, colIndex++].Value = "Born On";
			_ws.Cells[1, colIndex++].Value = "Citizenship";
			_ws.Cells[1, colIndex++].Value = "Company";
			_ws.Cells[1, colIndex++].Value = "Entered On";
			_ws.Cells[1, colIndex++].Value = "Expertise";
			_ws.Cells[1, colIndex++].Value = "Foundation";
			_ws.Cells[1, colIndex++].Value = "High School";
			_ws.Cells[1, colIndex++].Value = "Is Advisor";
			_ws.Cells[1, colIndex++].Value = "Is Candidate";
			_ws.Cells[1, colIndex++].Value = "Is Donor";
			_ws.Cells[1, colIndex++].Value = "Is Graduated";
			_ws.Cells[1, colIndex++].Value = "Is Inactive";
			_ws.Cells[1, colIndex++].Value = "Is Staff";
			_ws.Cells[1, colIndex++].Value = "Is Student";
			_ws.Cells[1, colIndex++].Value = "Is Trustee";
			_ws.Cells[1, colIndex++].Value = "Major";
			_ws.Cells[1, colIndex++].Value = "Marital Status";
			_ws.Cells[1, colIndex++].Value = "Name First";
			_ws.Cells[1, colIndex++].Value = "Name Full";
			_ws.Cells[1, colIndex++].Value = "Name Last";
			_ws.Cells[1, colIndex++].Value = "Name Middle";
			_ws.Cells[1, colIndex++].Value = "Occupation";
			_ws.Cells[1, colIndex++].Value = "Reference";
			_ws.Cells[1, colIndex++].Value = "Schoo lName";
			_ws.Cells[1, colIndex++].Value = "School Soid";
			_ws.Cells[1, colIndex++].Value = "School Status";
			_ws.Cells[1, colIndex++].Value = "Source";
			_ws.Cells[1, colIndex++].Value = "Spouse Name";
			_ws.Cells[1, colIndex++].Value = "Sql Id";
			_ws.Cells[1, colIndex++].Value = "Type";
			_ws.Cells[1, colIndex++].Value = "Under Achiever";
			_ws.Cells[1, colIndex++].Value = "University";
			_ws.Cells[1, colIndex++].Value = "User Soid";
			_ws.Cells[1, colIndex++].Value = "Year ChangedOn";
			_ws.Cells[1, colIndex++].Value = "Year In College";
			for (int i = 1; i <= colIndex; i++)
				_ws.Cells[1, i].Style.Font.Bold = true;
			var mgrMembers = new DataAccessLayer.Membership.MemberManager();
			var qry = mgrMembers.GetMemberList();
			int rowIndex = 2;
			foreach (var member in qry)
			{
				colIndex = 1;
				_ws.Cells[rowIndex, colIndex++].Value = member.Soid;
				_ws.Cells[rowIndex, colIndex++].Value = member.AdvisorEmailAddress;
				_ws.Cells[rowIndex, colIndex++].Value = member.AdvisorName;
				_ws.Cells[rowIndex, colIndex++].Value = member.AdvisorPhoneNumber;
				_ws.Cells[rowIndex, colIndex++].Value = member.AdvisorSoid;
				_ws.Cells[rowIndex, colIndex++].Value = member.AwardedDate;
				_ws.Cells[rowIndex, colIndex++].Value = member.BanquetAreaName;
				_ws.Cells[rowIndex, colIndex++].Value = member.BanquetAreaSoid;
				_ws.Cells[rowIndex, colIndex++].Value = member.BirthPlace;
				_ws.Cells[rowIndex, colIndex++].Value = member.BirthdayDate;
				_ws.Cells[rowIndex, colIndex++].Value = member.Citizenship;
				_ws.Cells[rowIndex, colIndex++].Value = member.Company;
				_ws.Cells[rowIndex, colIndex++].Value = member.EnteredDate;
				_ws.Cells[rowIndex, colIndex++].Value = member.Expertise;
				_ws.Cells[rowIndex, colIndex++].Value = member.Foundation;
				_ws.Cells[rowIndex, colIndex++].Value = member.HighSchool;
				_ws.Cells[rowIndex, colIndex++].Value = member.IsAdvisor;
				_ws.Cells[rowIndex, colIndex++].Value = member.IsCandidate;
				_ws.Cells[rowIndex, colIndex++].Value = member.IsDonor;
				_ws.Cells[rowIndex, colIndex++].Value = member.IsGraduated;
				_ws.Cells[rowIndex, colIndex++].Value = member.IsInactive;
				_ws.Cells[rowIndex, colIndex++].Value = member.IsStaff;
				_ws.Cells[rowIndex, colIndex++].Value = member.IsStudent;
				_ws.Cells[rowIndex, colIndex++].Value = member.IsTrustee;
				_ws.Cells[rowIndex, colIndex++].Value = member.Major;
				_ws.Cells[rowIndex, colIndex++].Value = member.MaritalStatus;
				_ws.Cells[rowIndex, colIndex++].Value = member.NameFirst;
				_ws.Cells[rowIndex, colIndex++].Value = member.NameFull;
				_ws.Cells[rowIndex, colIndex++].Value = member.NameLast;
				_ws.Cells[rowIndex, colIndex++].Value = member.NameMiddle;
				_ws.Cells[rowIndex, colIndex++].Value = member.Occupation;
				_ws.Cells[rowIndex, colIndex++].Value = member.Reference;
				_ws.Cells[rowIndex, colIndex++].Value = member.SchoolName;
				_ws.Cells[rowIndex, colIndex++].Value = member.SchoolSoid;
				_ws.Cells[rowIndex, colIndex++].Value = member.SchoolStatus;
				_ws.Cells[rowIndex, colIndex++].Value = member.Source;
				_ws.Cells[rowIndex, colIndex++].Value = member.SpouseName;
				_ws.Cells[rowIndex, colIndex++].Value = member.SqlId;
				_ws.Cells[rowIndex, colIndex++].Value = member.Type;
				_ws.Cells[rowIndex, colIndex++].Value = member.UnderAchiever;
				_ws.Cells[rowIndex, colIndex++].Value = member.University;
				_ws.Cells[rowIndex, colIndex++].Value = member.UserSoid;
				_ws.Cells[rowIndex, colIndex++].Value = string.Format("{0:MM/dd/yyyy}", member.YearChangedOn);
				_ws.Cells[rowIndex, colIndex++].Value = member.YearInCollege;
				rowIndex++;
			}
			//for (int i = 1; i <= colIndex; i++)
			//	_ws.Column(i).AutoFit();
			Save();
		}
	}
}
