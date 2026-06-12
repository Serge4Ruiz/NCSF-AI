using MongoDB.Driver.Core.Operations;
using NCSF.Portal.CommonLayer.Core.Extensions;
using NCSF.Portal.CommonLayer.Core.Utility;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.ServiceLayer.Nomination
{
	public partial class SchoolManager
	{
		/// <summary>
		/// 
		/// </summary>
		/// <param name="name"></param>
		/// <param name="city"></param>
		/// <returns></returns>
		public IEnumerable<CommonLayer.Data.Model.Nomination.School> SearchSchools(string name, string city)
		{
			var mgrSchools = new DataAccessLayer.Nomination.SchoolManager();
			foreach (string soid in mgrSchools.SearchSchools(name, city))
				yield return GetSchool(soid);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		public string AddSchool()
		{
			var school = new CommonLayer.Data.Model.Nomination.School();
			school.Name = "New School";
			school.AccessCode = Guid.NewGuid();
			school.Password = Guid.NewGuid().ToString().Substring(0, 8);
			return SaveSchool(school);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="schoolSoid"></param>
		public void ToggleSchool(string schoolSoid)
		{
			var school = GetSchool(schoolSoid);
			school.Active = !school.Active;
			SaveSchool(school);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="schoolSoid"></param>
		/// <returns></returns>
		public string AddAddress(string schoolSoid)
		{
			var school = GetSchool(schoolSoid);
			var address = new CommonLayer.Data.Model.Nomination.SchoolAddress();
			if (!school.Addresses.Any())
				address.Primary = true;
			school.Addresses.Add(address);
			SaveSchool(school);
			school = GetSchool(schoolSoid);
			return school.Addresses.Last().Soid;
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="schoolSoid"></param>
		/// <param name="addressSoid"></param>
		public void DeleteAddress(string schoolSoid, string addressSoid)
		{
			var school = GetSchool(schoolSoid);
			var address = school.Addresses.FirstOrDefault(a => a.Soid == addressSoid);
			if (address == null)
				return;
			school.Addresses.Remove(address);
			SaveSchool(school);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="schoolSoid"></param>
		/// <param name="soid"></param>
		public void SetPrimaryAddress(string schoolSoid, string soid)
		{
			var school = GetSchool(schoolSoid);
			if (school == null)
				return;
			var address = school.Addresses.FirstOrDefault(x => x.Soid == soid);
			if (address == null)
				return;
			foreach (var addressX in school.Addresses)
				addressX.Primary = false;
			address.Primary = true;
			SaveSchool(school);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="schoolSoid"></param>
		/// <returns></returns>
		public string AddPhoneNumber(string schoolSoid)
		{
			var school = GetSchool(schoolSoid);
			var phoneNumber = new CommonLayer.Data.Model.Nomination.SchoolPhoneNumber();
			if (!school.PhoneNumbers.Any())
				phoneNumber.Primary = true;
			school.PhoneNumbers.Add(phoneNumber);
			SaveSchool(school);
			school = GetSchool(schoolSoid);
			return school.PhoneNumbers.Last().Soid;
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="schoolSoid"></param>
		/// <param name="phoneNumberSoid"></param>
		public void DeletePhoneNumber(string schoolSoid, string phoneNumberSoid)
		{
			var school = GetSchool(schoolSoid);
			var phoneNumber = school.PhoneNumbers.FirstOrDefault(a => a.Soid == phoneNumberSoid);
			if (phoneNumber == null)
				return;
			school.PhoneNumbers.Remove(phoneNumber);
			SaveSchool(school);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="schoolSoid"></param>
		/// <param name="soid"></param>
		public void SetPrimaryPhoneNumber(string schoolSoid, string soid)
		{
			var school = GetSchool(schoolSoid);
			if (school == null)
				return;
			var phoneNumber = school.PhoneNumbers.FirstOrDefault(x => x.Soid == soid);
			if (phoneNumber == null)
				return;
			foreach (var phoneNumberX in school.PhoneNumbers)
				phoneNumberX.Primary = false;
			phoneNumber.Primary = true;
			SaveSchool(school);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="schoolSoid"></param>
		/// <returns></returns>
		public string AddEmailAddress(string schoolSoid)
		{
			var school = GetSchool(schoolSoid);
			var emailAddress = new CommonLayer.Data.Model.Nomination.SchoolEmailAddress();
			if (!school.EmailAddresses.Any())
				emailAddress.Primary = true;
			school.EmailAddresses.Add(emailAddress);
			SaveSchool(school);
			school = GetSchool(schoolSoid);
			return school.EmailAddresses.Last().Soid;
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="schoolSoid"></param>
		/// <param name="emailAddressSoid"></param>
		public void DeleteEmailAddress(string schoolSoid, string emailAddressSoid)
		{
			var school = GetSchool(schoolSoid);
			var emailAddress = school.EmailAddresses.FirstOrDefault(a => a.Soid == emailAddressSoid);
			if (emailAddress == null)
				return;
			school.EmailAddresses.Remove(emailAddress);
			SaveSchool(school);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="schoolSoid"></param>
		/// <param name="soid"></param>
		public void SetPrimaryEmailAddress(string schoolSoid, string soid)
		{
			var school = GetSchool(schoolSoid);
			if (school == null)
				return;
			var emailAddress = school.EmailAddresses.FirstOrDefault(x => x.Soid == soid);
			if (emailAddress == null)
				return;
			foreach (var emailAddressX in school.EmailAddresses)
				emailAddressX.Primary = false;
			emailAddress.Primary = true;
			SaveSchool(school);
		}

		/// <summary>
		/// 
		/// </summary>
		public void ResetSchoolsCredentials()
		{
			var mgrNominationProcesses = new NominationProcessManager();
			List<string> tbDeleted = new List<string>();
			foreach (var school in GetSchoolList())
			{
				if (school.Name.IsNullOrEmpty())
				{
					tbDeleted.Add(school.Soid);
					continue;
				}
				if (school.Password.IsNullOrEmpty())
					school.Password = Guid.NewGuid().ToString().Substring(0, 8);
				string username = school.Name.ToUpper().Replace(" ", "").Replace("'", "").Replace(".", "").Replace(",", "").Replace("(", "");
				username = username.Substring(0, Math.Min(8, username.Length));
				school.UserName = username;
				// also check for other stuff to fix
				// delete bad data
				List<CommonLayer.Data.Model.Nomination.SchoolAddress> tbdAddresses = new List<CommonLayer.Data.Model.Nomination.SchoolAddress>();
				foreach (var address in school.Addresses)
				{
					if (address.FullAddressWithType == " - , CA -")
						tbdAddresses.Add(address);
					if (address.FullAddressWithType == " - , CA xxxxx")
						tbdAddresses.Add(address);
				}
				foreach (var address in tbdAddresses)
					school.Addresses.Remove(address);
				List<CommonLayer.Data.Model.Nomination.SchoolPhoneNumber> tbdPhoneNumbers = new List<CommonLayer.Data.Model.Nomination.SchoolPhoneNumber>();
				foreach (var phoneNumber in school.PhoneNumbers)
				{
					if (phoneNumber.Number.IsNullOrEmpty())
						tbdPhoneNumbers.Add(phoneNumber);
					if (phoneNumber.Number == "(   )    -")
						tbdPhoneNumbers.Add(phoneNumber);
				}
				foreach (var phoneNumber in tbdPhoneNumbers)
					school.PhoneNumbers.Remove(phoneNumber);
				List<CommonLayer.Data.Model.Nomination.SchoolEmailAddress> tbdEmailAddresses = new List<CommonLayer.Data.Model.Nomination.SchoolEmailAddress>();
				string lastAddress = null;
				foreach (var emailAddress in school.EmailAddresses)
				{
					if (emailAddress.Address.IsNullOrEmpty())
					{
						tbdEmailAddresses.Add(emailAddress);
						continue;
					}
					if (emailAddress.Address == lastAddress)
						tbdEmailAddresses.Add(emailAddress);
					lastAddress = emailAddress.Address;
				}
				foreach (var emailAddress in tbdEmailAddresses)
					school.EmailAddresses.Remove(emailAddress);
				// fix primary
				foreach (var address in school.Addresses)
				{
					address.Zip = address.Zip.ToZipCode();
				}
				while (school.PhoneNumbers.Count(x => x.Primary) > 1)
				{
					var phoneNumber = school.PhoneNumbers.Last(x => x.Primary);
					phoneNumber.Primary = false;
				}
				;
				// fix Students
				List<string> tbdStudents = new List<string>();
				foreach (var student in school.Students)
				{
					var process = mgrNominationProcesses.GetNominationProcessList().FirstOrDefault(p => p.Year == student.YearInNCSF);
					if (process == null || process.Soid == null)
					{
						tbdStudents.Add(student.Soid);
						continue;
					}
					if (!process.Nominations.Any(n => n.Soid == student.Soid))
						tbdStudents.Add(student.Soid);
				}
				foreach (string soid in tbdStudents)
				{
					var student = school.Students.Single(s => s.Soid == soid);
					school.Students.Remove(student);
				}
				SaveSchool(school);
			}
		}

		/// <summary>
		/// 
		/// </summary>
		public void ResetStudents()
		{
			var mgrProcesses = new NominationProcessManager();
			foreach (var process in mgrProcesses.GetNominationProcessList())
			{
				foreach (var nomination in process.Nominations)
				{
					var school = GetSchool(nomination.SchoolSoid);
					var schoolStudent = school.Students.FirstOrDefault(s => s.NominationSoid == nomination.Soid);
					if (schoolStudent == null)
					{
						schoolStudent = new CommonLayer.Data.Model.Nomination.SchoolStudent();
						schoolStudent.NominationSoid = nomination.Soid;
						school.Students.Add(schoolStudent);
					}
					schoolStudent.FullName = nomination.NameFull;
					schoolStudent.Status = nomination.Status;
					schoolStudent.YearInNCSF = process.Year;
					SaveSchool(school);
				}
			}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="username"></param>
		/// <param name="password"></param>
		/// <returns></returns>
		/// <exception cref="Exception"></exception>
		public CommonLayer.Data.API.Admin.LoginUser Login(CommonLayer.Data.API.Admin.Credentials credentials)
		{
			var schools = GetSchoolList().Where(s => s.UserName == credentials.Username.ToUpper());
			if (schools.Any())
			{
				var school = schools.FirstOrDefault(s => s.Password == credentials.Password);
				if (school != null)
					return new CommonLayer.Data.API.Admin.LoginUser(school, credentials.Source);
			}
			return null;
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="schoolSoid"></param>
		public void Verify(string schoolSoid)
		{
			var school = GetSchool(schoolSoid);
			school.Verified = true;
			SaveSchool(school);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="year"></param>
		/// <param name="nomination"></param>
		/// <returns></returns>
		public CommonLayer.Data.Model.Nomination.SchoolStudent CreateNomination(int year, CommonLayer.Data.Model.Nomination.Nomination nomination)
		{
			var school = GetSchool(nomination.SchoolSoid);
			var student = new CommonLayer.Data.Model.Nomination.SchoolStudent();
			student.CreatedAt = nomination.CreatedAt;
			student.CreatedBy = nomination.CreatedBy;
			student.CreatedID = nomination.CreatedID;
			student.CreatedOn = nomination.CreatedOn;
			student.FullName = nomination.NameFull;
			student.NominationSoid = nomination.Soid;
			student.Status = nomination.Status;
			student.YearInNCSF = year;
			school.Students.Add(student);
			SaveSchool(school);
			school = GetSchool(nomination.SchoolSoid);
			return school.Students.Last();
		}

		#region Updates
		/// <summary>
		/// 
		/// </summary>
		/// <param name="schoolSoid"></param>
		/// <param name="value"></param>
		public void UpdateContact(string schoolSoid, string value)
		{
			var school = GetSchool(schoolSoid);
			school.Contact = value;
			SaveSchool(school);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="userSoid"></param>
		/// <param name="username"></param>
		/// <param name="schoolSoid"></param>
		/// <param name="number"></param>
		/// <param name="extension"></param>
		public void UpdatePhoneNumber(string userSoid, string username, string schoolSoid, string number, string extension)
		{
			var school = GetSchool(schoolSoid);
			school.PhoneNumbers.Clear();
			if (number != null)
				school.PhoneNumbers.Add(new CommonLayer.Data.Model.Nomination.SchoolPhoneNumber()
				{
					Primary = true,
					Active = true,
					CreatedOn = DateTime.Now,
					CreatedBy = username,
					CreatedID = userSoid,
					Type = "Work",
					Number = number,
					Extension = extension
				});
			SaveSchool(school);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="userSoid"></param>
		/// <param name="username"></param>
		/// <param name="schoolSoid"></param>
		/// <param name="address"></param>
		public void UpdateEmailAddress(string userSoid, string username, string schoolSoid, string address)
		{
			var school = GetSchool(schoolSoid);
			school.EmailAddresses.Clear();
			if (address != null)
				school.EmailAddresses.Add(new CommonLayer.Data.Model.Nomination.SchoolEmailAddress()
				{
					Primary = true,
					Active = true,
					CreatedOn = DateTime.Now,
					CreatedBy = username,
					CreatedID = userSoid,
					Type = "Work",
					Address = address
				});
			SaveSchool(school);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="changeRequest"></param>
		/// <returns></returns>
		public UpdateResult UpdateAddress(ChangeRequest changeRequest)
		{
			var schoolSoid = changeRequest.ObjectSoid.Split("|").First();
			var addressSoid = changeRequest.ObjectSoid.Split("|").Last();
			var school = GetSchool(schoolSoid);
			var address = school.Addresses.FirstOrDefault(a => a.Soid == addressSoid);
			var update = address.Update(changeRequest.UserName, changeRequest.UserSoid, changeRequest.FieldName, changeRequest.Data);
			SaveSchool(school);
			return update;
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="changeRequest"></param>
		/// <returns></returns>
		public UpdateResult UpdatePhoneNumber(ChangeRequest changeRequest)
		{
			var schoolSoid = changeRequest.ObjectSoid.Split("|").First();
			var phoneNumberSoid = changeRequest.ObjectSoid.Split("|").Last();
			var school = GetSchool(schoolSoid);
			var phoneNumber = school.PhoneNumbers.FirstOrDefault(a => a.Soid == phoneNumberSoid);
			var update = phoneNumber.Update(changeRequest.UserName, changeRequest.UserSoid, changeRequest.FieldName, changeRequest.Data);
			SaveSchool(school);
			return update;
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="changeRequest"></param>
		/// <returns></returns>
		public UpdateResult UpdateEmailAddresses(ChangeRequest changeRequest)
		{
			var schoolSoid = changeRequest.ObjectSoid.Split("|").First();
			var emailAddressSoid = changeRequest.ObjectSoid.Split("|").Last();
			var school = GetSchool(schoolSoid);
			var emailAddress = school.EmailAddresses.FirstOrDefault(a => a.Soid == emailAddressSoid);
			var update = emailAddress.Update(changeRequest.UserName, changeRequest.UserSoid, changeRequest.FieldName, changeRequest.Data);
			SaveSchool(school);
			return update;
		}
		#endregion
	}
}
