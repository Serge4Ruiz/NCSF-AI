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
	/// Exports all the completed nominations
	/// </summary>
	public class ExcelSchools : ExcelWriter
	{
		public ExcelSchools()
			: base()
		{
			FileName = string.Format("Schools-{0:yyyy-MM-dd}", DateTime.UtcNow.ToPST());
		}

		/// <summary>
		/// 
		/// </summary>
		public override void CreateDocument()
		{
			base.CreateDocument();
			int colIndex = 1;
			int colIndexAddesses = 1;
			int colIndexPhoneNumber = 1;
			int colIndexEmailAddress = 1;
			int colIndexStudent = 1;
			int colIndexInvitations = 1;
			_xlPkg.Workbook.Worksheets.Delete(0);
			_ws = _xlPkg.Workbook.Worksheets.Add("Schools");
			var wsAddresses = _xlPkg.Workbook.Worksheets.Add("Addresses");
			var wsPhoneNumbers = _xlPkg.Workbook.Worksheets.Add("Phone Numbers");
			var wsEmailAddresses = _xlPkg.Workbook.Worksheets.Add("Email Addresses");
			var wsStudents = _xlPkg.Workbook.Worksheets.Add("Students");
			var wsInvitations = _xlPkg.Workbook.Worksheets.Add("Invitation");
			#region Columns
			_ws.Cells[1, colIndex++].Value = "Soid";
			_ws.Cells[1, colIndex++].Value = "Name";
			_ws.Cells[1, colIndex++].Value = "District";
			_ws.Cells[1, colIndex++].Value = "Contact";
			_ws.Cells[1, colIndex++].Value = "Access Code";
			_ws.Cells[1, colIndex++].Value = "UserName";
			_ws.Cells[1, colIndex++].Value = "Password";
			_ws.Cells[1, colIndex++].Value = "LineNumber";
			_ws.Cells[1, colIndex++].Value = "Notes";
			_ws.Cells[1, colIndex++].Value = "Active";
			_ws.Cells[1, colIndex++].Value = "Verified";
			wsAddresses.Cells[1, colIndexAddesses++].Value = "School Soid";
			wsAddresses.Cells[1, colIndexAddesses++].Value = "Soid";
			wsAddresses.Cells[1, colIndexAddesses++].Value = "Type";
			wsAddresses.Cells[1, colIndexAddesses++].Value = "Street";
			wsAddresses.Cells[1, colIndexAddesses++].Value = "Line2";
			wsAddresses.Cells[1, colIndexAddesses++].Value = "City";
			wsAddresses.Cells[1, colIndexAddesses++].Value = "State";
			wsAddresses.Cells[1, colIndexAddesses++].Value = "Zip";
			wsAddresses.Cells[1, colIndexAddesses++].Value = "Active";
			wsAddresses.Cells[1, colIndexAddesses++].Value = "Primary";
			wsPhoneNumbers.Cells[1, colIndexPhoneNumber++].Value = "School Soid";
			wsPhoneNumbers.Cells[1, colIndexPhoneNumber++].Value = "Soid";
			wsPhoneNumbers.Cells[1, colIndexPhoneNumber++].Value = "Type";
			wsPhoneNumbers.Cells[1, colIndexPhoneNumber++].Value = "Name";
			wsPhoneNumbers.Cells[1, colIndexPhoneNumber++].Value = "Number";
			wsPhoneNumbers.Cells[1, colIndexPhoneNumber++].Value = "Extension";
			wsPhoneNumbers.Cells[1, colIndexPhoneNumber++].Value = "Active";
			wsPhoneNumbers.Cells[1, colIndexPhoneNumber++].Value = "Primary";
			wsEmailAddresses.Cells[1, colIndexEmailAddress++].Value = "School Soid";
			wsEmailAddresses.Cells[1, colIndexEmailAddress++].Value = "Soid";
			wsEmailAddresses.Cells[1, colIndexEmailAddress++].Value = "Type";
			wsEmailAddresses.Cells[1, colIndexEmailAddress++].Value = "Name";
			wsEmailAddresses.Cells[1, colIndexEmailAddress++].Value = "Address";
			wsEmailAddresses.Cells[1, colIndexEmailAddress++].Value = "Active";
			wsEmailAddresses.Cells[1, colIndexEmailAddress++].Value = "Primary";
			wsStudents.Cells[1, colIndexStudent++].Value = "School Soid";
			wsStudents.Cells[1, colIndexStudent++].Value = "Soid";
			wsStudents.Cells[1, colIndexStudent++].Value = "MemberSoid";
			wsStudents.Cells[1, colIndexStudent++].Value = "FullName";
			wsStudents.Cells[1, colIndexStudent++].Value = "Status";
			wsStudents.Cells[1, colIndexStudent++].Value = "YearInNCSF";
			wsInvitations.Cells[1, colIndexInvitations++].Value = "Name";
			wsInvitations.Cells[1, colIndexInvitations++].Value = "UserName";
			wsInvitations.Cells[1, colIndexInvitations++].Value = "Password";
			wsInvitations.Cells[1, colIndexInvitations++].Value = "Active";
			wsInvitations.Cells[1, colIndexInvitations++].Value = "Verified";
			wsInvitations.Cells[1, colIndexInvitations++].Value = "Street";
			wsInvitations.Cells[1, colIndexInvitations++].Value = "Line2";
			wsInvitations.Cells[1, colIndexInvitations++].Value = "City";
			wsInvitations.Cells[1, colIndexInvitations++].Value = "State";
			wsInvitations.Cells[1, colIndexInvitations++].Value = "Zip";
			#endregion
			#region Bold Titles
			for (int i = 1; i <= colIndex; i++)
				_ws.Cells[1, i].Style.Font.Bold = true;
			for (int i = 1; i <= colIndexAddesses; i++)
				wsAddresses.Cells[1, i].Style.Font.Bold = true;
			for (int i = 1; i <= colIndexPhoneNumber; i++)
				wsPhoneNumbers.Cells[1, i].Style.Font.Bold = true;
			for (int i = 1; i <= colIndexEmailAddress; i++)
				wsEmailAddresses.Cells[1, i].Style.Font.Bold = true;
			for (int i = 1; i <= colIndexStudent; i++)
				wsStudents.Cells[1, i].Style.Font.Bold = true;
			#endregion
			var mgrSchools = new DataAccessLayer.Nomination.SchoolManager();
			var qry = mgrSchools.GetSchoolList().OrderBy(s => s.Name);
			int rowIndex = 2;
			int rowIndexAddresses = 2;
			int rowIndexPhoneNumbers = 2;
			int rowIndexEmailAddresses = 2;
			int rowIndexStudents = 2;
			int rowIndexInvitations = 2;
			foreach (var school in qry)
			{
				#region School
				colIndex = 1;
				_ws.Cells[rowIndex, colIndex++].Value = school.Soid;
				_ws.Cells[rowIndex, colIndex++].Value = school.Name;
				_ws.Cells[rowIndex, colIndex++].Value = school.District;
				_ws.Cells[rowIndex, colIndex++].Value = school.Contact;
				_ws.Cells[rowIndex, colIndex++].Value = school.AccessCode.ToString();
				_ws.Cells[rowIndex, colIndex++].Value = school.UserName;
				_ws.Cells[rowIndex, colIndex++].Value = school.Password;
				_ws.Cells[rowIndex, colIndex++].Value = school.LineNumber;
				_ws.Cells[rowIndex, colIndex++].Value = school.Notes;
				_ws.Cells[rowIndex, colIndex++].Value = school.Active;
				_ws.Cells[rowIndex, colIndex++].Value = school.Verified;
				rowIndex++;
				#endregion
				#region Addresses
				foreach (var address in school.Addresses)
				{
					colIndexAddesses = 1;
					wsAddresses.Cells[rowIndexAddresses, colIndexAddesses++].Value = school.Soid;
					wsAddresses.Cells[rowIndexAddresses, colIndexAddesses++].Value = address.Soid;
					wsAddresses.Cells[rowIndexAddresses, colIndexAddesses++].Value = address.Type;
					wsAddresses.Cells[rowIndexAddresses, colIndexAddesses++].Value = address.Street;
					wsAddresses.Cells[rowIndexAddresses, colIndexAddesses++].Value = address.Line2;
					wsAddresses.Cells[rowIndexAddresses, colIndexAddesses++].Value = address.City;
					wsAddresses.Cells[rowIndexAddresses, colIndexAddesses++].Value = address.State;
					wsAddresses.Cells[rowIndexAddresses, colIndexAddesses++].Value = address.Zip;
					wsAddresses.Cells[rowIndexAddresses, colIndexAddesses++].Value = address.Active;
					wsAddresses.Cells[rowIndexAddresses, colIndexAddesses++].Value = address.Primary;
					rowIndexAddresses++;
				}
				#endregion
				#region Phone Number
				foreach (var phoneNumber in school.PhoneNumbers)
				{
					colIndexPhoneNumber = 1;
					wsPhoneNumbers.Cells[rowIndexPhoneNumbers, colIndexPhoneNumber++].Value = school.Soid;
					wsPhoneNumbers.Cells[rowIndexPhoneNumbers, colIndexPhoneNumber++].Value = phoneNumber.Soid;
					wsPhoneNumbers.Cells[rowIndexPhoneNumbers, colIndexPhoneNumber++].Value = phoneNumber.Type;
					wsPhoneNumbers.Cells[rowIndexPhoneNumbers, colIndexPhoneNumber++].Value = phoneNumber.Name;
					wsPhoneNumbers.Cells[rowIndexPhoneNumbers, colIndexPhoneNumber++].Value = phoneNumber.Number;
					wsPhoneNumbers.Cells[rowIndexPhoneNumbers, colIndexPhoneNumber++].Value = phoneNumber.Extension;
					wsPhoneNumbers.Cells[rowIndexPhoneNumbers, colIndexPhoneNumber++].Value = phoneNumber.Active;
					wsPhoneNumbers.Cells[rowIndexPhoneNumbers, colIndexPhoneNumber++].Value = phoneNumber.Primary;
					rowIndexPhoneNumbers++;
				}
				#endregion
				#region Email address
				foreach (var emailAddress in school.EmailAddresses)
				{
					colIndexEmailAddress = 1;
					wsEmailAddresses.Cells[rowIndexEmailAddresses, colIndexEmailAddress++].Value = school.Soid;
					wsEmailAddresses.Cells[rowIndexEmailAddresses, colIndexEmailAddress++].Value = emailAddress.Soid;
					wsEmailAddresses.Cells[rowIndexEmailAddresses, colIndexEmailAddress++].Value = emailAddress.Type;
					wsEmailAddresses.Cells[rowIndexEmailAddresses, colIndexEmailAddress++].Value = emailAddress.Name;
					wsEmailAddresses.Cells[rowIndexEmailAddresses, colIndexEmailAddress++].Value = emailAddress.Address;
					wsEmailAddresses.Cells[rowIndexEmailAddresses, colIndexEmailAddress++].Value = emailAddress.Active;
					wsEmailAddresses.Cells[rowIndexEmailAddresses, colIndexEmailAddress++].Value = emailAddress.Primary;
					rowIndexEmailAddresses++;
				}
				#endregion
				#region Student
				foreach (var student in school.Students)
				{
					colIndexStudent = 1;
					wsStudents.Cells[rowIndexStudents, colIndexStudent++].Value = school.Soid;
					wsStudents.Cells[rowIndexStudents, colIndexStudent++].Value = student.Soid;
					wsStudents.Cells[rowIndexStudents, colIndexStudent++].Value = student.MemberSoid;
					wsStudents.Cells[rowIndexStudents, colIndexStudent++].Value = student.FullName;
					wsStudents.Cells[rowIndexStudents, colIndexStudent++].Value = student.Status;
					wsStudents.Cells[rowIndexStudents, colIndexStudent++].Value = student.YearInNCSF;
					rowIndexStudents++;
				}
				#endregion
				#region Invitations
				if (school.Active)
				{
					colIndexInvitations = 1;
					wsInvitations.Cells[rowIndexInvitations, colIndexInvitations++].Value = school.Name;
					wsInvitations.Cells[rowIndexInvitations, colIndexInvitations++].Value = school.UserName;
					wsInvitations.Cells[rowIndexInvitations, colIndexInvitations++].Value = school.Password;
					wsInvitations.Cells[rowIndexInvitations, colIndexInvitations++].Value = school.Active;
					wsInvitations.Cells[rowIndexInvitations, colIndexInvitations++].Value = school.Verified;
					var activeAddress = school.Addresses.FirstOrDefault(a => a.Active);
					if (activeAddress == null)
						activeAddress = school.Addresses.FirstOrDefault();
					if (activeAddress != null)
					{
						wsInvitations.Cells[rowIndexInvitations, colIndexInvitations++].Value = activeAddress.Street;
						wsInvitations.Cells[rowIndexInvitations, colIndexInvitations++].Value = activeAddress.Line2;
						wsInvitations.Cells[rowIndexInvitations, colIndexInvitations++].Value = activeAddress.City;
						wsInvitations.Cells[rowIndexInvitations, colIndexInvitations++].Value = activeAddress.State;
						wsInvitations.Cells[rowIndexInvitations, colIndexInvitations++].Value = activeAddress.Zip;
					}
					rowIndexInvitations++;
				}
				#endregion
			}
			#region Auto Fit
			//for (int i = 1; i <= colIndex; i++)
			//	_ws.Column(i).AutoFit();
			//for (int i = 1; i <= colIndexAddesses; i++)
			//	wsAddresses.Column(i).AutoFit();
			//for (int i = 1; i <= colIndexPhoneNumber; i++)
			//	wsPhoneNumbers.Column(i).AutoFit();
			//for (int i = 1; i <= colIndexEmailAddress; i++)
			//	wsEmailAddresses.Column(i).AutoFit();
			//for (int i = 1; i <= colIndexStudent; i++)
			//	wsStudents.Column(i).AutoFit();
			//for (int i = 1; i <= colIndexInvitations; i++)
			//	wsInvitations.Column(i).AutoFit();
			#endregion
			Save();
		}
	}
}
