using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.ServiceLayer.Importers
{
	public class ExcelSchools : ExcelReader
	{
		public ExcelSchools(string fileName, params string[] folders)
			: base(fileName, folders)
		{
		}

		/// <summary>
		/// 
		/// </summary>
		public override void ReadDocument()
		{
			int rowIndex = 2;
			int colIndex = 1;
			var mgrSchools = new DataAccessLayer.Nomination.SchoolManager();
			do
			{
				colIndex = 1;
				string soid = GetString(_sheet.Cells[rowIndex, colIndex++].Value);
				var school = mgrSchools.GetSchoolList().FirstOrDefault(s => s.Soid == soid);
				if (school == null)
				{
					school = new CommonLayer.Data.Model.Nomination.School();
					school.Soid = soid;
					school.Name = GetString(_sheet.Cells[rowIndex, colIndex++].Value);
					school.District = GetString(_sheet.Cells[rowIndex, colIndex++].Value);
					school.Contact = GetString(_sheet.Cells[rowIndex, colIndex++].Value);
					school.AccessCode = new Guid(GetString(_sheet.Cells[rowIndex, colIndex++].Value));
					school.UserName = GetString(_sheet.Cells[rowIndex, colIndex++].Value);
					school.Password = GetString(_sheet.Cells[rowIndex, colIndex++].Value);
					school.LineNumber = GetInt(_sheet.Cells[rowIndex, colIndex++].Value);
					school.Notes = GetString(_sheet.Cells[rowIndex, colIndex++].Value);
					school.Active = GetBool(_sheet.Cells[rowIndex, colIndex++].Value);
					school.Verified = GetBool(_sheet.Cells[rowIndex, colIndex++].Value);
					mgrSchools.SaveSchool(school, null, null);
				}
				rowIndex++;
			}
			while (rowIndex <= _lastRow);
			_sheet = _xlPkg.Workbook.Worksheets[2];
			rowIndex = 2;
			do
			{
				string schoolSoid = GetString(_sheet.Cells[rowIndex, 1].Value);
				var school = mgrSchools.GetSchool(schoolSoid);
				string soid = GetString(_sheet.Cells[rowIndex, 2].Value);
				colIndex = 3;
				var address = school.Addresses.FirstOrDefault(x => x.Soid == soid);
				if (address == null)
				{
					address = new CommonLayer.Data.Model.Nomination.SchoolAddress();
					address.Soid = soid;
					address.Type = GetString(_sheet.Cells[rowIndex, colIndex++].Value);
					address.Street = GetString(_sheet.Cells[rowIndex, colIndex++].Value);
					address.Line2 = GetString(_sheet.Cells[rowIndex, colIndex++].Value);
					address.City = GetString(_sheet.Cells[rowIndex, colIndex++].Value);
					address.State = GetString(_sheet.Cells[rowIndex, colIndex++].Value);
					address.Zip = GetString(_sheet.Cells[rowIndex, colIndex++].Value);
					address.Active = GetBool(_sheet.Cells[rowIndex, colIndex++].Value);
					address.Primary = GetBool(_sheet.Cells[rowIndex, colIndex++].Value);
					school.Addresses.Add(address);
					mgrSchools.SaveSchool(school, null, null);
				}
				rowIndex++;
			}
			while (_sheet.Cells[rowIndex, 1].Value != null);
			_sheet = _xlPkg.Workbook.Worksheets[3];
			rowIndex = 2;
			do
			{
				string schoolSoid = GetString(_sheet.Cells[rowIndex, 1].Value);
				var school = mgrSchools.GetSchool(schoolSoid);
				string soid = GetString(_sheet.Cells[rowIndex, 2].Value);
				colIndex = 3;
				var phoneNumber = school.PhoneNumbers.FirstOrDefault(x => x.Soid == soid);
				if (phoneNumber == null)
				{
					phoneNumber = new CommonLayer.Data.Model.Nomination.SchoolPhoneNumber();
					phoneNumber.Soid = soid;
					phoneNumber.Type = GetString(_sheet.Cells[rowIndex, colIndex++].Value);
					phoneNumber.Name = GetString(_sheet.Cells[rowIndex, colIndex++].Value);
					phoneNumber.Number = GetString(_sheet.Cells[rowIndex, colIndex++].Value);
					phoneNumber.Extension = GetString(_sheet.Cells[rowIndex, colIndex++].Value);
					phoneNumber.Active = GetBool(_sheet.Cells[rowIndex, colIndex++].Value);
					phoneNumber.Primary = GetBool(_sheet.Cells[rowIndex, colIndex++].Value);
					school.PhoneNumbers.Add(phoneNumber);
					mgrSchools.SaveSchool(school, null, null);
				}
				rowIndex++;
			}
			while (_sheet.Cells[rowIndex, 1].Value != null);
			_sheet = _xlPkg.Workbook.Worksheets[4];
			rowIndex = 2;
			do
			{
				string schoolSoid = GetString(_sheet.Cells[rowIndex, 1].Value);
				var school = mgrSchools.GetSchool(schoolSoid);
				string soid = GetString(_sheet.Cells[rowIndex, 2].Value);
				colIndex = 3;
				var emailAddress = school.EmailAddresses.FirstOrDefault(x => x.Soid == soid);
				if (emailAddress == null)
				{
					emailAddress = new CommonLayer.Data.Model.Nomination.SchoolEmailAddress();
					emailAddress.Soid = soid;
					emailAddress.Type = GetString(_sheet.Cells[rowIndex, colIndex++].Value);
					emailAddress.Name = GetString(_sheet.Cells[rowIndex, colIndex++].Value);
					emailAddress.Address = GetString(_sheet.Cells[rowIndex, colIndex++].Value);
					emailAddress.Active = GetBool(_sheet.Cells[rowIndex, colIndex++].Value);
					emailAddress.Primary = GetBool(_sheet.Cells[rowIndex, colIndex++].Value);
					school.EmailAddresses.Add(emailAddress);
					mgrSchools.SaveSchool(school, null, null);
				}
				rowIndex++;
			}
			while (_sheet.Cells[rowIndex, 1].Value != null);
			_sheet = _xlPkg.Workbook.Worksheets[5];
			rowIndex = 2;
			do
			{
				string schoolSoid = GetString(_sheet.Cells[rowIndex, 1].Value);
				var school = mgrSchools.GetSchool(schoolSoid);
				string soid = GetString(_sheet.Cells[rowIndex, 2].Value);
				colIndex = 3;
				var student = school.Students.FirstOrDefault(x => x.Soid == soid);
				if (student == null)
				{
					student = new CommonLayer.Data.Model.Nomination.SchoolStudent();
					student.Soid = soid;
					student.MemberSoid = GetString(_sheet.Cells[rowIndex, colIndex++].Value);
					student.FullName = GetString(_sheet.Cells[rowIndex, colIndex++].Value);
					student.Status = GetString(_sheet.Cells[rowIndex, colIndex++].Value);
					student.YearInNCSF = GetInt(_sheet.Cells[rowIndex, colIndex++].Value);
					school.Students.Add(student);
					mgrSchools.SaveSchool(school, null, null);
				}
				rowIndex++;
			}
			while (_sheet.Cells[rowIndex, 1].Value != null);
		}
	}
}
