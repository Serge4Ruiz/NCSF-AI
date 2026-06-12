using NCSF.Portal.CommonLayer.Core.Extensions;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace NCSF.Portal.ServiceLayer.Membership
{
	public partial class CheckManager
	{
		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		public IEnumerable<CommonLayer.Data.Model.Membership.Check> CheckDates()
		{
			List<DateTime> checkDates = new List<DateTime>();
			Dictionary<DateTime, int> checkCounts = new Dictionary<DateTime, int>();
			Dictionary<DateTime, float> checkTotals = new Dictionary<DateTime, float>();
			foreach (var check in GetCheckList())
			{
				if (check.PrintedOnDate.IsNullOrEmpty())
					continue;
				DateTime date = DateTime.Parse(check.PrintedOnDate);
				if (checkDates.Contains(date))
				{
					checkCounts[date]++;
					checkTotals[date] += check.Amount;
				}
				else
				{
					checkDates.Add(date);
					checkCounts.Add(date, 1);
					checkTotals.Add(date, check.Amount);
				}
			}
			foreach (DateTime date in checkDates.OrderByDescending(d => d))
			{
				yield return new CommonLayer.Data.Model.Membership.Check() { PrintedOn = date, CheckNumber = checkCounts[date].ToString("#,##0"), Amount = checkTotals[date] };
			}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="date"></param>
		/// <returns></returns>
		public IEnumerable<CommonLayer.Data.Model.Membership.Check> GetChecksForDate(string date)
		{
			foreach (var check in GetCheckList().Where(c => c.PrintedOnDate == date.Replace("-", "/")))
			{
				yield return check;
			}
		}

		/// <summary>
		/// 
		/// </summary>
		public void AssociateChecks()
		{
			var mgrMembers = new MemberManager();
			foreach (var member in mgrMembers.GetMemberList())
			{
				foreach (var memberCheck in member.Checks.ToList())
				{
					if (memberCheck.CheckSoid == null)
						member.Checks.Remove(memberCheck);
				}
				mgrMembers.SaveMember(member);
			}
			foreach (var check in GetCheckList())
			{
				var member = mgrMembers.GetMember(check.StudentSoid);
				var memberCheck = member.Checks.FirstOrDefault(c => c.CheckSoid == check.Soid);
				if (memberCheck == null)
				{
					memberCheck = new CommonLayer.Data.Model.Membership.MemberCheck();
					member.Checks.Add(memberCheck);
				}
				memberCheck.Amount = check.Amount;
				memberCheck.CheckNumber = check.CheckNumber;
				memberCheck.CheckSoid = check.Soid;
				memberCheck.PrintedOn = check.PrintedOn;
				memberCheck.Soid = check.Soid;
				mgrMembers.SaveMember(member);
			}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="date"></param>
		public void DeleteBatch(DateTime date)
		{
			foreach (var check in GetCheckList())
			{
				if (check.PrintedOn.HasValue && check.PrintedOn.Value.Date == date)
					RemoveCheck(check.Soid);
			}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="checkSoid"></param>
		public void RemoveCheck(string checkSoid)
		{
			var check = GetCheck(checkSoid);
			if (check.Soid == null)
				return;
			var mgrMembers = new MemberManager();
			var member = mgrMembers.GetMember(check.StudentSoid);
			if (member != null)
			{
				var memberCheck = member.Checks.FirstOrDefault(c => c.Soid == check.Soid);
				if (memberCheck != null)
				{
					member.Checks.Remove(memberCheck);
					mgrMembers.SaveMember(member);
				}
			}
			DeleteCheck(checkSoid);
		}

		/// <summary>
		/// 
		/// </summary>
		public void FixChecks()
		{
			foreach (var check in GetCheckList())
			{
				if (check.PrintedOnDate.IsNullOrEmpty() && check.PrintedOn.HasValue)
				{
					check.PrintedOnDate = check.PrintedOn.Value.ToString("MM/dd/yyyy");
					SaveCheck(check);
				}
			}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="checkSoid"></param>
		public void RefreshCheck(string checkSoid)
		{
			var check = GetCheck(checkSoid);
			var mgrMembers = new MemberManager();
			var member = mgrMembers.GetMember(check.StudentSoid);
			var memberCheck = member.Checks.FirstOrDefault(c => c.CheckSoid == check.Soid);
			if (memberCheck == null)
			{
				memberCheck = new CommonLayer.Data.Model.Membership.MemberCheck();
				member.Checks.Add(memberCheck);
			}
			memberCheck.Amount = check.Amount;
			memberCheck.CheckNumber = check.CheckNumber;
			memberCheck.CheckSoid = check.Soid;
			memberCheck.PrintedOn = check.PrintedOn;
			memberCheck.Soid = check.Soid;
			mgrMembers.SaveMember(member);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="checkSoid"></param>
		/// <param name="checkDate"></param>
		/// <param name="checkAmount"></param>
		/// <param name="checkNumber"></param>
		/// <exception cref="Exception"></exception>
		public void SaveCheck(string checkSoid, string checkDate, float checkAmount, string checkNumber)
		{
			var check = GetCheck(checkSoid);
			if (check.Soid == null)
				throw new Exception("Check not found");
			DateTime printedOn = new DateTime();
			if (DateTime.TryParse(checkDate, out printedOn))
				check.PrintedOn = printedOn;
			check.Amount = checkAmount;
			check.CheckNumber = checkNumber;
			SaveCheck(check);
			var mgrMembers = new MemberManager();
			var member = mgrMembers.GetMember(check.StudentSoid);
			if (member.Soid == null)
				throw new Exception("Student not found");
			var memberCheck = member.Checks.FirstOrDefault(c => c.Soid == checkSoid);
			if (memberCheck == null)
			{
				memberCheck = new CommonLayer.Data.Model.Membership.MemberCheck();
				member.Checks.Add(memberCheck);
			}
			memberCheck.PrintedOn = printedOn;
			memberCheck.Amount = checkAmount;
			memberCheck.CheckNumber = checkNumber;
			mgrMembers.SaveMember(member);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="fileFullName"></param>
		public void DeleteCheckFile(string fileFullName)
		{
			FileInfo info = new FileInfo(fileFullName);
			if (info.Exists)
				info.Delete();
		}

	}
}
