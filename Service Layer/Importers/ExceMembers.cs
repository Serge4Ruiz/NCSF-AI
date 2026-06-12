using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using NCSF.Portal.CommonLayer.Core.Extensions;

namespace NCSF.Portal.ServiceLayer.Importers
{
	/// <summary>
	/// Exports all the Applications
	/// </summary>
	public class ExcelMembers : ExcelReader
	{
		public ExcelMembers(string fileName, params string[] folders)
			: base(fileName, folders)
		{
		}

		/// <summary>
		/// 
		/// </summary>
		public override void ReadDocument()
		{
			var mgrMember = new DataAccessLayer.Membership.MemberManager();
			mgrMember.Clear();
			int rowIndex = 2;
			int colIndex = 2;
			do
			{
				colIndex = 2;
				string memberSoid = GetString(_sheet.Cells[rowIndex, 1].Value);
				var member = mgrMember.GetMemberList().FirstOrDefault(a => a.Soid == memberSoid);
				if (member == null || member.Soid == null)
				{
					member = new CommonLayer.Data.Model.Membership.Member();
					member.Soid = memberSoid;
				}
				member.AdvisorEmailAddress = GetString(_sheet.Cells[rowIndex, colIndex++].Value);
				member.AdvisorName = GetString(_sheet.Cells[rowIndex, colIndex++].Value);
				member.AdvisorPhoneNumber = GetString(_sheet.Cells[rowIndex, colIndex++].Value);
				member.AdvisorSoid = GetString(_sheet.Cells[rowIndex, colIndex++].Value);
				member.AwardedOn = GetDateTime(_sheet.Cells[rowIndex, colIndex++].Value);
				member.BanquetAreaName = GetString(_sheet.Cells[rowIndex, colIndex++].Value);
				member.BanquetAreaSoid = GetString(_sheet.Cells[rowIndex, colIndex++].Value);
				member.BirthPlace = GetString(_sheet.Cells[rowIndex, colIndex++].Value);
				member.BirthdayDate = GetString(_sheet.Cells[rowIndex, colIndex++].Value);
				member.Citizenship = GetString(_sheet.Cells[rowIndex, colIndex++].Value);
				member.Company = GetString(_sheet.Cells[rowIndex, colIndex++].Value);
				member.EnteredDate = GetString(_sheet.Cells[rowIndex, colIndex++].Value);
				member.Expertise = GetString(_sheet.Cells[rowIndex, colIndex++].Value);
				member.Foundation = GetString(_sheet.Cells[rowIndex, colIndex++].Value);
				member.HighSchool = GetString(_sheet.Cells[rowIndex, colIndex++].Value);
				member.IsAdvisor = GetBool(_sheet.Cells[rowIndex, colIndex++].Value);
				member.IsCandidate = GetBool(_sheet.Cells[rowIndex, colIndex++].Value);
				member.IsDonor = GetBool(_sheet.Cells[rowIndex, colIndex++].Value);
				member.IsGraduated = GetBool(_sheet.Cells[rowIndex, colIndex++].Value);
				member.IsInactive = GetBool(_sheet.Cells[rowIndex, colIndex++].Value);
				member.IsStaff = GetBool(_sheet.Cells[rowIndex, colIndex++].Value);
				member.IsStudent = GetBool(_sheet.Cells[rowIndex, colIndex++].Value);
				member.IsTrustee = GetBool(_sheet.Cells[rowIndex, colIndex++].Value);
				member.Major = GetString(_sheet.Cells[rowIndex, colIndex++].Value);
				member.MaritalStatus = GetString(_sheet.Cells[rowIndex, colIndex++].Value);
				member.NameFirst = GetString(_sheet.Cells[rowIndex, colIndex++].Value);
				member.NameFull = GetString(_sheet.Cells[rowIndex, colIndex++].Value);
				member.NameLast = GetString(_sheet.Cells[rowIndex, colIndex++].Value);
				member.NameMiddle = GetString(_sheet.Cells[rowIndex, colIndex++].Value);
				member.Occupation = GetString(_sheet.Cells[rowIndex, colIndex++].Value);
				member.Reference = new Guid(GetString(_sheet.Cells[rowIndex, colIndex++].Value));
				member.SchoolName = GetString(_sheet.Cells[rowIndex, colIndex++].Value);
				member.SchoolSoid = GetString(_sheet.Cells[rowIndex, colIndex++].Value);
				member.SchoolStatus = GetString(_sheet.Cells[rowIndex, colIndex++].Value);
				member.Source = GetString(_sheet.Cells[rowIndex, colIndex++].Value);
				member.SpouseName = GetString(_sheet.Cells[rowIndex, colIndex++].Value);
				member.SqlId = GetInt(_sheet.Cells[rowIndex, colIndex++].Value);
				member.Type = GetString(_sheet.Cells[rowIndex, colIndex++].Value);
				member.UnderAchiever = GetBool(_sheet.Cells[rowIndex, colIndex++].Value);
				member.University = GetString(_sheet.Cells[rowIndex, colIndex++].Value);
				member.UserSoid = GetString(_sheet.Cells[rowIndex, colIndex++].Value);
				member.YearChangedOn = GetDateTimeNull(_sheet.Cells[rowIndex, colIndex++].Value);
				member.YearInCollege = GetString(_sheet.Cells[rowIndex, colIndex++].Value);
				mgrMember.SaveMember(member, null, null);
				rowIndex++;
			}
			while (_sheet.Cells[rowIndex, 1].Value != null);
		}
	}
}
