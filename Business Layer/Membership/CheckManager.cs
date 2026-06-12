using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace NCSF.Portal.BusinessLayer.Membership
{
	public partial class CheckManager
	{
		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		public IEnumerable<CommonLayer.Data.Model.Membership.Check> CheckDates()
		{
			var mgrChecks = new ServiceLayer.Membership.CheckManager();
			return mgrChecks.CheckDates();
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="date"></param>
		/// <returns></returns>
		public IEnumerable<CommonLayer.Data.Model.Membership.Check> GetChecksForDate(string date)
		{
			var mgrChecks = new ServiceLayer.Membership.CheckManager();
			return mgrChecks.GetChecksForDate(date);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="fileName"></param>
		public void ImportChecks(string fileName)
		{
			var importer = new ServiceLayer.Importers.ExcelChecks(fileName, "Checks");
			importer.ReadDocument();
			importer.ArchiveFile(importer.Count);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="studentSoid"></param>
		/// <param name="checkDate"></param>
		/// <param name="checkAmount"></param>
		/// <param name="checkNumber"></param>
		public void CreateCheck(string studentSoid, string checkDate, float checkAmount, string checkNumber)
		{
			var check = new CommonLayer.Data.Model.Membership.Check();
			check.Amount = checkAmount;
			check.PrintedOn = DateTime.Parse(checkDate);
			check.PrintedOnDate = checkDate;
			check.CheckNumber = checkNumber;
			var mgrMembers = new MemberManager();
			var member = mgrMembers.GetMember(studentSoid);
			check.Recipient = member.NameFull;
			check.StudentName = member.NameFull;
			check.StudentSoid = studentSoid;
			check.Soid = SaveCheck(check);
			var memberCheck = new CommonLayer.Data.Model.Membership.MemberCheck();
			memberCheck.Amount = check.Amount;
			memberCheck.CheckNumber = check.CheckNumber;
			memberCheck.CheckSoid = check.Soid;
			memberCheck.PrintedOn = check.PrintedOn;
			memberCheck.Soid = check.Soid;
			member.Checks.Add(memberCheck);
			mgrMembers.SaveMember(member);
		}

		/// <summary>
		/// 
		/// </summary>
		public void AssociateChecks()
		{
			var mgrChecks = new ServiceLayer.Membership.CheckManager();
			mgrChecks.AssociateChecks();
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="date"></param>
		public void DeleteBatch(DateTime date)
		{
			var mgrChecks = new ServiceLayer.Membership.CheckManager();
			mgrChecks.DeleteBatch(date);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="checkSoid"></param>
		public void RemoveCheck(string checkSoid)
		{
			var mgrChecks = new ServiceLayer.Membership.CheckManager();
			mgrChecks.RemoveCheck(checkSoid);
		}

		/// <summary>
		/// 
		/// </summary>
		public void FixChecks()
		{
			var mgrChecks = new ServiceLayer.Membership.CheckManager();
			mgrChecks.FixChecks();
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="checkSoid"></param>
		public void RefreshCheck(string checkSoid)
		{
			var mgrChecks = new ServiceLayer.Membership.CheckManager();
			mgrChecks.RefreshCheck(checkSoid);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="checkSoid"></param>
		/// <param name="checkDate"></param>
		/// <param name="checkAmount"></param>
		/// <param name="checkNumber"></param>
		public void SaveCheck(string checkSoid, string checkDate, float checkAmount, string checkNumber)
		{
			var mgrChecks = new ServiceLayer.Membership.CheckManager();
			mgrChecks.SaveCheck(checkSoid, checkDate, checkAmount, checkNumber);
		}

		/// <summary>
		/// 
		/// </summary>
		public void Backup()
		{
			var serializer = new ServiceLayer.Serialization.XmlMembershipCheck();
			serializer.SerializeCollection();
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="clearExisting"></param>
		public void Restore(bool clearExisting)
		{
			var serializer = new ServiceLayer.Serialization.XmlMembershipCheck();
			serializer.DeserializeCollection(clearExisting);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="fileFullName"></param>
		public void DeleteCheckFile(string fileFullName)
		{
			var mgrChecks = new ServiceLayer.Membership.CheckManager();
			mgrChecks.DeleteCheckFile(fileFullName);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="fileFullName"></param>
		/// <returns></returns>
		public string SampleCheckFile(string fileFullName)
		{
			FileInfo info = new FileInfo(fileFullName);
			var importer = new ServiceLayer.Importers.ExcelChecks(info.Name, "Checks");
			string sample = importer.SampleFile();
			return sample;
		}

	}
}
