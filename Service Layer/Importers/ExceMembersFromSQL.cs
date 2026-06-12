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
	public class ExceMembersFromSQL : ExcelReader
	{
		public ExceMembersFromSQL(string fileName, params string[] folders)
			: base(fileName, folders)
		{
		}

		/// <summary>
		/// 
		/// </summary>
		public override void ReadDocument()
		{
			var mgrUsers = new DataAccessLayer.Admin.UserManager();
			mgrUsers.Clear();
			var mgrMembers = new DataAccessLayer.Membership.MemberManager();
			mgrMembers.Clear();
			var mgrChecks = new DataAccessLayer.Membership.CheckManager();
			mgrChecks.Clear();
			var mgrNotes = new DataAccessLayer.Membership.NoteManager();
			mgrNotes.Clear();
			var mgrEmails = new DataAccessLayer.Communication.EmailSentManager();
			mgrEmails.Clear();
			int rowIndex;
			int colIndex;
			Dictionary<int, string> memberMap = new Dictionary<int, string>();
			Dictionary<int, string> accountMap = new Dictionary<int, string>();
			#region Account / User
			_sheet = _xlPkg.Workbook.Worksheets["Account"];
			rowIndex = 2;
			do
			{
				colIndex = 1;
				var user = new CommonLayer.Data.Model.Admin.User();
				user.SqlId = GetInt(_sheet.Cells[rowIndex, colIndex++].Text);
				user.UserName = GetString(_sheet.Cells[rowIndex, colIndex++].Value).ToUpper();
				user.EmailAddress = GetString(_sheet.Cells[rowIndex, colIndex++].Text);
				user.ScreenName = GetString(_sheet.Cells[rowIndex, colIndex++].Text);
				colIndex++; // Question
				colIndex++; // Answer
				user.Password = GetString(_sheet.Cells[rowIndex, colIndex++].Text);
				DateTime? expiresOn = GetDateTimeNull(_sheet.Cells[rowIndex, colIndex++].Text);
				if (!expiresOn.HasValue)
					expiresOn = new DateTime(2016, 1, 1);
				user.ExpiresOn = expiresOn.Value;
				user.Role = GetString(_sheet.Cells[rowIndex, colIndex++].Text);
				user.Reference = new Guid(GetString(_sheet.Cells[rowIndex, colIndex++].Value));
				user.IsNew = GetBool(_sheet.Cells[rowIndex, colIndex++].Value);
				user.Reset = GetBool(_sheet.Cells[rowIndex, colIndex++].Value);
				user.CreatedOn = GetDateTime(_sheet.Cells[rowIndex, colIndex++].Text);
				string userSoid = mgrUsers.SaveUser(user, null, null);
				accountMap.Add(user.SqlId, userSoid);
				rowIndex++;
			}
			while (_sheet.Cells[rowIndex, 1].Value != null);
			#endregion
			#region Member
			_sheet = _xlPkg.Workbook.Worksheets["Member"];
			rowIndex = 2;
			do
			{
				colIndex = 1;
				var member = new CommonLayer.Data.Model.Membership.Member();
				member.SqlId = GetInt(_sheet.Cells[rowIndex, colIndex++].Text);
				int accountId = GetInt(_sheet.Cells[rowIndex, colIndex++].Text);
				member.Soid = accountMap[accountId]; // user and account share the same Soid
				colIndex++; // AdvisorId
				colIndex++; // SchoolId
				member.Reference = new Guid(GetString(_sheet.Cells[rowIndex, colIndex++].Value));
				member.Type = GetString(_sheet.Cells[rowIndex, colIndex++].Text);
				member.Statuses.Add(new CommonLayer.Data.Model.Membership.StatusHistory() { Status = GetString(_sheet.Cells[rowIndex, colIndex++].Text) });
				member.NameFirst = GetString(_sheet.Cells[rowIndex, colIndex++].Text);
				member.NameMiddle = GetString(_sheet.Cells[rowIndex, colIndex++].Text);
				member.NameLast = GetString(_sheet.Cells[rowIndex, colIndex++].Text);
				member.NameFull = GetString(_sheet.Cells[rowIndex, colIndex++].Text);
				member.BirthdayDate = GetString(_sheet.Cells[rowIndex, colIndex++].Text);
				member.BirthPlace = GetString(_sheet.Cells[rowIndex, colIndex++].Text);
				member.Citizenship = GetString(_sheet.Cells[rowIndex, colIndex++].Text);
				member.MaritalStatus = GetString(_sheet.Cells[rowIndex, colIndex++].Text);
				member.SpouseName = GetString(_sheet.Cells[rowIndex, colIndex++].Text);
				colIndex++; // Banquet Area ID
				member.BanquetAreaName = GetString(_sheet.Cells[rowIndex, colIndex++].Text);
				member.Foundation = GetString(_sheet.Cells[rowIndex, colIndex++].Text);
				member.University = GetString(_sheet.Cells[rowIndex, colIndex++].Text);
				member.Major = GetString(_sheet.Cells[rowIndex, colIndex++].Text);
				member.EnteredDate = GetString(_sheet.Cells[rowIndex, colIndex++].Text);
				member.AwardedDate = GetString(_sheet.Cells[rowIndex, colIndex++].Text);
				member.SchoolStatus = GetString(_sheet.Cells[rowIndex, colIndex++].Text);
				member.Occupation = GetString(_sheet.Cells[rowIndex, colIndex++].Text);
				member.Expertise = GetString(_sheet.Cells[rowIndex, colIndex++].Text);
				member.Company = GetString(_sheet.Cells[rowIndex, colIndex++].Text);
				member.HighSchool = GetString(_sheet.Cells[rowIndex, colIndex++].Text);
				member.YearInCollege = GetString(_sheet.Cells[rowIndex, colIndex++].Text);
				colIndex++; // MainAddress
				colIndex++; // MainPhone
				colIndex++; // MainEmail
				member.UnderAchiever = GetBool(_sheet.Cells[rowIndex, colIndex++].Value);
				member.IsCandidate = GetBool(_sheet.Cells[rowIndex, colIndex++].Value);
				member.IsStudent = GetBool(_sheet.Cells[rowIndex, colIndex++].Value);
				member.IsGraduated = GetBool(_sheet.Cells[rowIndex, colIndex++].Value);
				member.IsAdvisor = GetBool(_sheet.Cells[rowIndex, colIndex++].Value);
				member.IsTrustee = GetBool(_sheet.Cells[rowIndex, colIndex++].Value);
				member.IsDonor = GetBool(_sheet.Cells[rowIndex, colIndex++].Value);
				member.IsStaff = GetBool(_sheet.Cells[rowIndex, colIndex++].Value);
				member.IsInactive = GetBool(_sheet.Cells[rowIndex, colIndex++].Value);
				colIndex++; // FileMaker
				colIndex++; // Errors
				member.YearChangedOn = GetDateTimeNull(_sheet.Cells[rowIndex, colIndex++].Text);
				//member.SchoolName = GetString(_sheet.Cells[rowIndex, colIndex++].Text);
				//member.SchoolSoid = GetString(_sheet.Cells[rowIndex, colIndex++].Text);
				//member.Source = GetString(_sheet.Cells[rowIndex, colIndex++].Text);
				//member.SqlId = GetInt(_sheet.Cells[rowIndex, colIndex++].Text);
				//member.UserSoid = GetString(_sheet.Cells[rowIndex, colIndex++].Text);
				string memberSoid = mgrMembers.SaveMember(member, null, null);
				memberMap.Add(member.SqlId, memberSoid);
				rowIndex++;
			}
			while (_sheet.Cells[rowIndex, 1].Value != null);
			#endregion
			#region address
			_sheet = _xlPkg.Workbook.Worksheets["Address"];
			rowIndex = 2;
			do
			{
				colIndex = 1;
				int? memberId = GetIntNullable(_sheet.Cells[rowIndex, 2].Text);
				if (memberId.HasValue)
				{
					var member = mgrMembers.GetMember(memberMap[memberId.Value]);
					var address = new CommonLayer.Data.Model.Membership.Address();
					address.SqlId = GetInt(_sheet.Cells[rowIndex, colIndex++].Text);
					colIndex++; // memberId
					address.Type = GetString(_sheet.Cells[rowIndex, colIndex++].Text);
					address.BusinessName = GetString(_sheet.Cells[rowIndex, colIndex++].Text);
					address.Street = GetString(_sheet.Cells[rowIndex, colIndex++].Text);
					address.Line2 = GetString(_sheet.Cells[rowIndex, colIndex++].Text);
					address.City = GetString(_sheet.Cells[rowIndex, colIndex++].Text);
					address.State = GetString(_sheet.Cells[rowIndex, colIndex++].Text);
					address.ZipCode = GetString(_sheet.Cells[rowIndex, colIndex++].Text);
					address.Active = true;
					address.Verified = GetBool(_sheet.Cells[rowIndex, colIndex++].Value);
					address.Primary = GetBool(_sheet.Cells[rowIndex, colIndex++].Value);
					address.Notes = GetString(_sheet.Cells[rowIndex, colIndex++].Text);
					address.Error = GetString(_sheet.Cells[rowIndex, colIndex++].Text);
					member.Addresses.Add(address);
					mgrMembers.SaveMember(member, null, null);
				}
				rowIndex++;
			}
			while (_sheet.Cells[rowIndex, 1].Value != null);
			#endregion
			#region Phone Number
			_sheet = _xlPkg.Workbook.Worksheets["PhoneNumber"];
			rowIndex = 2;
			do
			{
				colIndex = 1;
				int? memberId = GetIntNullable(_sheet.Cells[rowIndex, 2].Text);
				if (memberId.HasValue)
				{
					var member = mgrMembers.GetMember(memberMap[memberId.Value]);
					var phoneNumber = new CommonLayer.Data.Model.Membership.PhoneNumber();
					phoneNumber.SqlId = GetInt(_sheet.Cells[rowIndex, colIndex++].Text);
					colIndex++; // memberId
					phoneNumber.Type = GetString(_sheet.Cells[rowIndex, colIndex++].Text);
					phoneNumber.Number = GetString(_sheet.Cells[rowIndex, colIndex++].Text);
					phoneNumber.Extension = GetString(_sheet.Cells[rowIndex, colIndex++].Text);
					phoneNumber.Active = true;
					phoneNumber.Verified = GetBool(_sheet.Cells[rowIndex, colIndex++].Value);
					phoneNumber.Primary = GetBool(_sheet.Cells[rowIndex, colIndex++].Value);
					phoneNumber.Notes = GetString(_sheet.Cells[rowIndex, colIndex++].Text);
					phoneNumber.Error = GetString(_sheet.Cells[rowIndex, colIndex++].Text);
					member.PhoneNumbers.Add(phoneNumber);
					mgrMembers.SaveMember(member, null, null);
				}
				rowIndex++;
			}
			while (_sheet.Cells[rowIndex, 1].Value != null);
			#endregion
			#region Email address
			_sheet = _xlPkg.Workbook.Worksheets["EmailAddress"];
			rowIndex = 2;
			do
			{
				colIndex = 1;
				int? memberId = GetIntNullable(_sheet.Cells[rowIndex, 2].Text);
				if (memberId.HasValue)
				{
					var member = mgrMembers.GetMember(memberMap[memberId.Value]);
					var emailAddress = new CommonLayer.Data.Model.Membership.EmailAddress();
					emailAddress.SqlId = GetInt(_sheet.Cells[rowIndex, colIndex++].Text);
					colIndex++; // memberId
					emailAddress.Type = GetString(_sheet.Cells[rowIndex, colIndex++].Text);
					emailAddress.Address = GetString(_sheet.Cells[rowIndex, colIndex++].Text);
					emailAddress.Active = true;
					emailAddress.Verified = GetBool(_sheet.Cells[rowIndex, colIndex++].Value);
					emailAddress.Primary = GetBool(_sheet.Cells[rowIndex, colIndex++].Value);
					emailAddress.Notes = GetString(_sheet.Cells[rowIndex, colIndex++].Text);
					emailAddress.Error = GetString(_sheet.Cells[rowIndex, colIndex++].Text);
					member.EmailAddresses.Add(emailAddress);
					mgrMembers.SaveMember(member, null, null);
				}
				rowIndex++;
			}
			while (_sheet.Cells[rowIndex, 1].Value != null);
			#endregion
			#region Probation
			_sheet = _xlPkg.Workbook.Worksheets["Probation"];
			rowIndex = 2;
			do
			{
				colIndex = 1;
				int? memberId = GetIntNullable(_sheet.Cells[rowIndex, 2].Text);
				if (memberId.HasValue)
				{
					var member = mgrMembers.GetMember(memberMap[memberId.Value]);
					var probation = new CommonLayer.Data.Model.Membership.Probation();
					probation.SqlId = GetInt(_sheet.Cells[rowIndex, colIndex++].Text);
					colIndex++; // memberId
					probation.StartedOn = GetDateTime(_sheet.Cells[rowIndex, colIndex++].Text);
					probation.FinishedOn = GetDateTimeNull(_sheet.Cells[rowIndex, colIndex++].Text);
					probation.Reason = GetString(_sheet.Cells[rowIndex, colIndex++].Text);
					probation.Comments = GetString(_sheet.Cells[rowIndex, colIndex++].Text);
					member.Probations.Add(probation);
					mgrMembers.SaveMember(member, null, null);
				}
				rowIndex++;
			}
			while (_sheet.Cells[rowIndex, 1].Value != null);
			#endregion
			#region Leave
			_sheet = _xlPkg.Workbook.Worksheets["Leave"];
			rowIndex = 2;
			do
			{
				colIndex = 1;
				int? memberId = GetIntNullable(_sheet.Cells[rowIndex, 2].Text);
				if (memberId.HasValue)
				{
					var member = mgrMembers.GetMember(memberMap[memberId.Value]);
					var leave = new CommonLayer.Data.Model.Membership.Leave();
					leave.SqlId = GetInt(_sheet.Cells[rowIndex, colIndex++].Text);
					colIndex++; // memberId
					leave.StartedOn = GetDateTime(_sheet.Cells[rowIndex, colIndex++].Text);
					leave.FinishedOn = GetDateTimeNull(_sheet.Cells[rowIndex, colIndex++].Text);
					leave.Reason = GetString(_sheet.Cells[rowIndex, colIndex++].Text);
					leave.Comments = GetString(_sheet.Cells[rowIndex, colIndex++].Text);
					member.Leaves.Add(leave);
					mgrMembers.SaveMember(member, null, null);
				}
				rowIndex++;
			}
			while (_sheet.Cells[rowIndex, 1].Value != null);
			#endregion
			#region Check
			_sheet = _xlPkg.Workbook.Worksheets["Check"];
			rowIndex = 2;
			do
			{
				colIndex = 1;
				int? memberId = GetIntNullable(_sheet.Cells[rowIndex, 2].Text);
				if (memberId.HasValue)
				{
					var member = mgrMembers.GetMember(memberMap[memberId.Value]);
					var check = new CommonLayer.Data.Model.Membership.Check();
					check.SqlId = GetInt(_sheet.Cells[rowIndex, colIndex++].Text);
					colIndex++; // memberId
					check.Amount = GetFloat(_sheet.Cells[rowIndex, colIndex++].Text);
					check.CheckNumber = GetString(_sheet.Cells[rowIndex, colIndex++].Text);
					check.Recipient = GetString(_sheet.Cells[rowIndex, colIndex++].Text);
					colIndex++; // address Id
					check.PrintedOn = GetDateTimeNull(_sheet.Cells[rowIndex, colIndex++].Text);
					check.SentOn = GetDateTimeNull(_sheet.Cells[rowIndex, colIndex++].Text);
					check.ReturnedOn = GetDateTimeNull(_sheet.Cells[rowIndex, colIndex++].Text);
					check.Comments = GetString(_sheet.Cells[rowIndex, colIndex++].Text);
					check.Cashed = GetBool(_sheet.Cells[rowIndex, colIndex++].Value);
					colIndex++; // FileMaker
					check.Error = GetString(_sheet.Cells[rowIndex, colIndex++].Text);
					check.StudentName = member.NameFull;
					check.StudentSoid = member.Soid;
					check.Soid = mgrChecks.SaveCheck(check, null, null);
					var memberCheck = new CommonLayer.Data.Model.Membership.MemberCheck();
					memberCheck.Amount = check.Amount;
					memberCheck.CheckNumber = check.CheckNumber;
					memberCheck.CheckSoid = check.Soid;
					memberCheck.PrintedOn = check.PrintedOn;
					member.Checks.Add(memberCheck);
					mgrMembers.SaveMember(member, null, null);
				}
				rowIndex++;
			}
			while (_sheet.Cells[rowIndex, 1].Value != null);
			#endregion
			#region Note
			_sheet = _xlPkg.Workbook.Worksheets["Note"];
			rowIndex = 2;
			do
			{
				colIndex = 1;
				int? memberId = GetIntNullable(_sheet.Cells[rowIndex, 2].Text);
				int? accountId = GetIntNullable(_sheet.Cells[rowIndex, 3].Text);

				if (memberId.HasValue)
				{
					var member = mgrMembers.GetMember(memberMap[memberId.Value]);
					var sender = mgrMembers.GetMember(accountMap[accountId.Value]);
					var note = new CommonLayer.Data.Model.Membership.Note();
					note.SqlId = GetInt(_sheet.Cells[rowIndex, colIndex++].Text);
					colIndex++; // memberId
					colIndex++; // accountId
					note.CreatedOn = GetDateTime(_sheet.Cells[rowIndex, colIndex++].Text);
					note.Content = GetString(_sheet.Cells[rowIndex, colIndex++].Text);
					note.AdvisorName = sender.NameFull;
					note.AdvisorSoid = sender.Soid;
					note.StudentName = member.NameFull;
					note.StudentSoid = member.Soid;
					note.Reviewed = true;
					note.Soid = mgrNotes.SaveNote(note, null, null);
					member.NoteSoids.Add(note.Soid);
					mgrMembers.SaveMember(member, null, null);
				}
				rowIndex++;
			}
			while (_sheet.Cells[rowIndex, 1].Value != null);
			#endregion
			#region Transcript
			_sheet = _xlPkg.Workbook.Worksheets["Transcript"];
			rowIndex = 2;
			do
			{
				colIndex = 1;
				int? memberId = GetIntNullable(_sheet.Cells[rowIndex, 2].Text);
				if (memberId.HasValue)
				{
					var member = mgrMembers.GetMember(memberMap[memberId.Value]);
					var transcript = new CommonLayer.Data.Model.Membership.Transcript();
					transcript.SqlId = GetInt(_sheet.Cells[rowIndex, colIndex++].Text);
					colIndex++; // memberId
					transcript.University = GetString(_sheet.Cells[rowIndex, colIndex++].Text);
					transcript.GPA = GetFloat(_sheet.Cells[rowIndex, colIndex++].Text);
					transcript.PeriodStart = GetDateTime(_sheet.Cells[rowIndex, colIndex++].Text);
					transcript.PeriodEnd = GetDateTime(_sheet.Cells[rowIndex, colIndex++].Text);
					transcript.ReportedOn = GetDateTime(_sheet.Cells[rowIndex, colIndex++].Text);
					transcript.Comment = GetString(_sheet.Cells[rowIndex, colIndex++].Text);
					colIndex++; // FileMaker
					transcript.Error = GetString(_sheet.Cells[rowIndex, colIndex++].Text);
					member.Transcripts.Add(transcript);
					mgrMembers.SaveMember(member, null, null);
				}
				rowIndex++;
			}
			while (_sheet.Cells[rowIndex, 1].Value != null);
			#endregion
			#region Picture
			_sheet = _xlPkg.Workbook.Worksheets["MemberPicture"];
			rowIndex = 2;
			do
			{
				colIndex = 1;
				int? memberId = GetIntNullable(_sheet.Cells[rowIndex, 2].Text);
				if (memberId.HasValue)
				{
					var member = mgrMembers.GetMember(memberMap[memberId.Value]);
					var picture = new CommonLayer.Data.Model.Membership.MemberPicture();
					picture.SqlId = GetInt(_sheet.Cells[rowIndex, colIndex++].Text);
					colIndex++; // memberId
					picture.OriginalFileName = GetString(_sheet.Cells[rowIndex, colIndex++].Text);
					picture.Size = GetInt(_sheet.Cells[rowIndex, colIndex++].Text);
					picture.OriginalWidth = GetInt(_sheet.Cells[rowIndex, colIndex++].Text);
					picture.OriginalHeight = GetInt(_sheet.Cells[rowIndex, colIndex++].Text);
					picture.ApprovedOn = GetDateTimeNull(_sheet.Cells[rowIndex, colIndex++].Text);
					picture.ApprovedBySoid = GetString(_sheet.Cells[rowIndex, colIndex++].Text);
					picture.CreatedOn = GetDateTime(_sheet.Cells[rowIndex, colIndex++].Text);
					picture.RejectedOn = GetDateTimeNull(_sheet.Cells[rowIndex, colIndex++].Text);
					picture.RejectedBySoid = GetString(_sheet.Cells[rowIndex, colIndex++].Text);
					picture.Status = GetInt(_sheet.Cells[rowIndex, colIndex++].Text);
					picture.Reference = new Guid(GetString(_sheet.Cells[rowIndex, colIndex++].Value));
					member.Pictures.Add(picture);
					mgrMembers.SaveMember(member, null, null);
				}
				rowIndex++;
			}
			while (_sheet.Cells[rowIndex, 1].Value != null);
			#endregion
			#region Advisor
			_sheet = _xlPkg.Workbook.Worksheets["Member"];
			rowIndex = 2;
			do
			{
				int memberId = GetInt(_sheet.Cells[rowIndex, 1].Text);
				int? advisorId = GetIntNullable(_sheet.Cells[rowIndex, 3].Text);
				if (advisorId.HasValue)
				{
					string memberSoid = memberMap[memberId];
					var member = mgrMembers.GetMember(memberSoid);
					string advisorSoid = memberMap[advisorId.Value];
					var advisor = mgrMembers.GetMember(advisorSoid);
					member.AdvisorSoid = advisor.Soid;
					member.AdvisorName = advisor.NameFull;
					member.AdvisorEmailAddress = advisor.PrimaryEmailAddress;
					member.AdvisorPhoneNumber = advisor.PrimaryPhoneNumber;
					mgrMembers.SaveMember(member, null, null);
					var advisorStudent = new CommonLayer.Data.Model.Membership.AdvisorStudent();
					advisorStudent.MemberSoid = member.Soid;
					advisorStudent.MemberName = member.NameFull;
					advisorStudent.PhoneNumber = member.PrimaryPhoneNumber;
					advisorStudent.EmailAddress = member.PrimaryEmailAddress;
					advisor.Students.Add(advisorStudent);
					mgrMembers.SaveMember(advisor, null, null);
				}
				rowIndex++;
			}
			while (_sheet.Cells[rowIndex, 1].Value != null);
			#endregion
		}
	}
}
