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
	/// Creates a report on demand
	/// </summary>
	public class ExcelMembershipReport : ExcelWriter
	{
		List<CommonLayer.Data.API.Membership.MemberReportItem> _memberList;
		List<string> _includedColumns;

		public ExcelMembershipReport(IEnumerable<CommonLayer.Data.API.Membership.MemberReportItem> memberList, List<string> includedColumns) : base("Membership")
		{
			FileName = string.Format("MembershipReport-{0:yyyy-MM-dd-HH-mm}", DateTime.UtcNow.ToPST());
			_memberList = memberList.ToList();
			_includedColumns = includedColumns;
		}

		/// <summary>
		/// 
		/// </summary>
		public override void CreateDocument()
		{
			base.CreateDocument();
			List<string> allFields = new List<string>() { "NameFirst", "NameMiddle", "NameLast", "NameFull", "BornOn", "BirthPlace", "IsCandidate", "IsStudent", "IsGraduated", "IsAdvisor", "IsTrustee", "IsDonor", "IsStaff", "IsInactive", "BanquetAreaName", "Foundation", "University", "Major", "YearInCollege", "AdvisorSoid", "Occupation", "Expertise", "Company", "HighSchool" };
			int colIndex = 1;
			foreach (string column in _includedColumns)
			{
				switch (column)
				{
					case "NameFirst": _ws.Cells[1, colIndex++].Value = "First Name"; break;
					case "NameLast": _ws.Cells[1, colIndex++].Value = "Last Name"; break;
					case "NameFull": _ws.Cells[1, colIndex++].Value = "Full Name"; break;
					case "EmailAddress": _ws.Cells[1, colIndex++].Value = "Email Address"; break;
					case "PhoneNumber": _ws.Cells[1, colIndex++].Value = "Phone Number"; break;
					case "Address":
						_ws.Cells[1, colIndex++].Value = "Street";
						_ws.Cells[1, colIndex++].Value = "Line 2";
						_ws.Cells[1, colIndex++].Value = "City";
						_ws.Cells[1, colIndex++].Value = "State";
						_ws.Cells[1, colIndex++].Value = "Zip Code";
						break;
					case "BornOn": _ws.Cells[1, colIndex++].Value = "Bate of Birth"; break;
					case "Type":
						_ws.Cells[1, colIndex++].Value = "Type";
						break;
					case "BanquetAreaName": _ws.Cells[1, colIndex++].Value = "Banquet Area"; break;
					case "Foundation": _ws.Cells[1, colIndex++].Value = "Foundation"; break;
					case "University": _ws.Cells[1, colIndex++].Value = "University"; break;
					case "Major": _ws.Cells[1, colIndex++].Value = "Major"; break;
					case "YearInCollege": _ws.Cells[1, colIndex++].Value = "Year in College"; break;
					case "Advisor": _ws.Cells[1, colIndex++].Value = "Advisor"; break;
					case "Occupation": _ws.Cells[1, colIndex++].Value = "Occupation"; break;
					case "Expertise": _ws.Cells[1, colIndex++].Value = "Expertise"; break;
					case "Company": _ws.Cells[1, colIndex++].Value = "Company"; break;
					case "HighSchool": _ws.Cells[1, colIndex++].Value = "High School"; break;
					case "Spouse": _ws.Cells[1, colIndex++].Value = "Spouse"; break;
					case "Checks": _ws.Cells[1, colIndex++].Value = "Checks"; break;
					case "GPA": _ws.Cells[1, colIndex++].Value = "GPA"; break;
				}
			}
			_ws.Cells[1, 1, 1, colIndex].Style.Font.Bold = true;
			int rowIndex = 2;
			foreach (var member in _memberList)
			{
				colIndex = 1;
				foreach (string column in _includedColumns)
				{
					switch (column)
					{
						case "NameFirst": _ws.Cells[rowIndex, colIndex++].Value = member.NameFirst; break;
						case "NameLast": _ws.Cells[rowIndex, colIndex++].Value = member.NameLast; break;
						case "NameFull": _ws.Cells[rowIndex, colIndex++].Value = member.NameFull; break;
						case "EmailAddress": _ws.Cells[rowIndex, colIndex++].Value = member.EmailAddress; break;
						case "PhoneNumber": _ws.Cells[rowIndex, colIndex++].Value = member.PhoneNumber; break;
						case "Address":
							_ws.Cells[rowIndex, colIndex++].Value = member.Street;
							_ws.Cells[rowIndex, colIndex++].Value = member.Line2;
							_ws.Cells[rowIndex, colIndex++].Value = member.City;
							_ws.Cells[rowIndex, colIndex++].Value = member.State;
							_ws.Cells[rowIndex, colIndex++].Value = member.ZipCode;
							break;
						case "BornOn": _ws.Cells[rowIndex, colIndex++].Value = member.DateOfBirth; break;
						case "Type": _ws.Cells[rowIndex, colIndex++].Value = member.Type; break;
						case "BanquetAreaName": _ws.Cells[rowIndex, colIndex++].Value = member.BanquetAreaName; break;
						case "Foundation": _ws.Cells[rowIndex, colIndex++].Value = member.Foundation; break;
						case "University": _ws.Cells[rowIndex, colIndex++].Value = member.University; break;
						case "Major": _ws.Cells[rowIndex, colIndex++].Value = member.Major; break;
						case "YearInCollege": _ws.Cells[rowIndex, colIndex++].Value = member.YearInCollege; break;
						case "Advisor": _ws.Cells[rowIndex, colIndex++].Value = member.AdvisorName; break;
						case "Occupation": _ws.Cells[rowIndex, colIndex++].Value = member.Occupation; break;
						case "Expertise": _ws.Cells[rowIndex, colIndex++].Value = member.Expertise; break;
						case "Company": _ws.Cells[rowIndex, colIndex++].Value = member.Company; break;
						case "HighSchool": _ws.Cells[rowIndex, colIndex++].Value = member.HighSchool; break;
						case "Spouse": _ws.Cells[rowIndex, colIndex++].Value = member.SpouseName; break;
						case "Checks": _ws.Cells[rowIndex, colIndex++].Value = member.CheckTotal; break;
						case "GPA": _ws.Cells[rowIndex, colIndex++].Value = member.GPA; break;
					}
				}
				Console.WriteLine(rowIndex);
				rowIndex++;
			}
			for (int i = 1; i <= colIndex; i++)
				_ws.Column(i).AutoFit();
			Console.WriteLine("Save");
			Save();
		}
	}
}
