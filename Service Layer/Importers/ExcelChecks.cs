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
	public class ExcelChecks : ExcelReader
	{
		public ExcelChecks(string fileName, params string[] folders)
			: base(fileName, folders)
		{
		}

		public int Count { get; private set; }

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		public string SampleFile()
		{
			bool excelChanges = false;
			var mgrChecks = new DataAccessLayer.Membership.CheckManager();
			var mgrMembers = new DataAccessLayer.Membership.MemberManager();
			Dictionary<string, List<string>> map = new Dictionary<string, List<string>>();
			foreach (var check in mgrChecks.GetCheckList())
			{
				if (check.StudentSoid == null)
					continue;
				if (!map.ContainsKey(check.StudentSoid))
					map.Add(check.StudentSoid, new List<string>());
				map[check.StudentSoid].Add(check.Soid);
			}
			StringBuilder sb = new StringBuilder();
			sb.AppendFormat("<div>Sample for file <code id='ImportFileName'>{0}</code>", FileName).AppendLine();
			sb.AppendLine("	<div class='Button BtnActive' onclick='importChecks()'>Import</div>");
			sb.AppendLine("	<span id='ImportMessage'></span>");
			sb.AppendLine("</div>");
			sb.AppendLine("<table class='Sample'>");
			sb.AppendLine("<tr><th>Name</th><th>Foundation</th><th>Year in College</th><th>Check Date</th><th>Check #</th><th>Amount</th></tr>");
			int rowIndex = 2;
			do
			{
				bool memberExists = false;
				bool checkExists = false;
				// Member
				string memberSoid = GetString(_sheet.Cells[rowIndex, 1].Value);
				string memberName = GetString(_sheet.Cells[rowIndex, 2].Value);
				var member = mgrMembers.GetMember(memberSoid);
				if (member.Soid == null)
				{
					member = mgrMembers.GetMemberList().FirstOrDefault(m => m.NameFull == memberName);
					if (member == null)
						memberSoid = null;
					else
					{
						memberSoid = member.Soid;
						_sheet.Cells[rowIndex, 1].Value = memberSoid;
						excelChanges = true;
					}
				}
				if (memberSoid != null)
					memberExists = true;
				string foundation = GetString(_sheet.Cells[rowIndex, 3].Value);
				string yearInCollege = GetString(_sheet.Cells[rowIndex, 4].Value);
				DateTime? checkDate = GetDateTimeNull(_sheet.Cells[rowIndex, 5].Value);
				string checkNumber = GetString(_sheet.Cells[rowIndex, 6].Value);
				float checkAmount = GetFloat(_sheet.Cells[rowIndex, 7].Value);
				if (!checkNumber.IsNullOrEmpty() && checkDate.HasValue)
				{
					var check = new CommonLayer.Data.Model.Membership.Check();
					if (map.ContainsKey(memberSoid))
					{
						foreach (var existingCheckSoid in map[memberSoid])
						{
							var existingCheck = mgrChecks.GetCheck(existingCheckSoid);
							if (existingCheck.PrintedOnDate == string.Format("{0:MM/dd/yyyy}", checkDate) && existingCheck.Amount == checkAmount)
								check = existingCheck;
						}
					}
					if (check.Soid != null)
						checkExists = true;
				}
				sb.Append("<tr>");
				sb.AppendFormat("<td>{0}</td><td>{1}</td><td>{2}</td><td>{3:MM/dd/yyyy}</td><td>{4}</td><td>${5:#,##0.00}</td>", memberName, foundation, yearInCollege, checkDate, checkNumber, checkAmount);
				if (!memberExists)
					sb.Append("<td>MEMBER NOT FOUND</td>");
				if (!checkDate.HasValue || checkNumber.IsNullOrEmpty())
					sb.Append("<td>NO CHECK</td>");
				if (checkExists)
					sb.Append("<td>CHECK EXISTS</td>");
				sb.AppendLine("</tr>");
				rowIndex++;
			}
			while (_sheet.Cells[rowIndex, 1].Value != null);
			sb.AppendLine("</table>");
			if (excelChanges)
				_xlPkg.Save();
			return sb.ToString();
		}

		/// <summary>
		/// 
		/// </summary>
		public override void ReadDocument()
		{
			Count = 0;
			var mgrChecks = new DataAccessLayer.Membership.CheckManager();
			var mgrMembers = new DataAccessLayer.Membership.MemberManager();
			Dictionary<string, List<string>> map = new Dictionary<string, List<string>>();
			foreach (var check in mgrChecks.GetCheckList())
			{
				if (check.StudentSoid == null)
					continue;
				if (!map.ContainsKey(check.StudentSoid))
					map.Add(check.StudentSoid, new List<string>());
				map[check.StudentSoid].Add(check.Soid);
			}
			int rowIndex = 2;
			do
			{
				string memberSoid = GetString(_sheet.Cells[rowIndex, 1].Value);
				string memberName = GetString(_sheet.Cells[rowIndex, 2].Value);
				string checkNumber = GetString(_sheet.Cells[rowIndex, 6].Value);
				if (!checkNumber.IsNullOrEmpty())
				{
					DateTime checkDate = GetDateTime(_sheet.Cells[rowIndex, 5].Value);
					float checkAmount = GetFloat(_sheet.Cells[rowIndex, 7].Value);
					var member = mgrMembers.GetMember(memberSoid);
					if (member.Soid == null)
					{
						member = mgrMembers.GetMemberList().FirstOrDefault(m => m.NameFull == memberName);
						if (member == null)
							memberSoid = null;
						else
							memberSoid = member.Soid;
					}
					if (memberSoid != null)
					{
						var check = new CommonLayer.Data.Model.Membership.Check();
						if (map.ContainsKey(memberSoid))
						{
							foreach (var existingCheckSoid in map[memberSoid])
							{
								var existingCheck = mgrChecks.GetCheck(existingCheckSoid);
								if (existingCheck.PrintedOnDate == string.Format("{0:MM/dd/yyyy}", checkDate) && existingCheck.Amount == checkAmount)
									check = existingCheck;
							}
						}
						if (check == null)
							Count++;
						check.Amount = checkAmount;
						check.CheckNumber = checkNumber;
						check.Recipient = member.NameFull;
						check.PrintedOn = checkDate;
						check.PrintedOnDate = checkDate.Date.ToString("MM/dd/yyyy");
						check.StudentName = member.NameFull;
						check.StudentSoid = memberSoid;
						check.YearInCollege = member.YearInCollege;
						string checkSoid = mgrChecks.SaveCheck(check, null, null);
						if (member.Soid != null)
						{
							var memberCheck = member.Checks.FirstOrDefault(c => c.CheckSoid == checkSoid);
							if (memberCheck == null)
							{
								memberCheck = new CommonLayer.Data.Model.Membership.MemberCheck();
								member.Checks.Add(memberCheck);
							}
							memberCheck.Amount = checkAmount;
							memberCheck.CheckNumber = checkNumber;
							memberCheck.CheckSoid = checkSoid;
							memberCheck.PrintedOn = checkDate;
							memberCheck.Soid = checkSoid;
							mgrMembers.SaveMember(member, null, null);
						}
					}
				}
				rowIndex++;
			}
			while (_sheet.Cells[rowIndex, 1].Value != null);
		}
	}
}
