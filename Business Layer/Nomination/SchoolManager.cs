using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using NCSF.Portal.CommonLayer.Core.Extensions;
using NCSF.Portal.CommonLayer.Core.Utility;

namespace NCSF.Portal.BusinessLayer.Nomination
{
	public partial class SchoolManager
	{
		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		public IEnumerable<CommonLayer.Data.API.Nomination.SchoolListItem> GetAllSchoolList()
		{
			var mgrSchools = new ServiceLayer.Nomination.SchoolManager();
			foreach (var school in mgrSchools.GetSchoolList())
			{
				yield return new CommonLayer.Data.API.Nomination.SchoolListItem(school);
			}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="isActive"></param>
		/// <returns></returns>
		public List<CommonLayer.Data.Model.Nomination.School> GetSchoolList(string isActive)
		{
			var mgrSchools = new ServiceLayer.Nomination.SchoolManager();
			if (isActive == "Active")
				return mgrSchools.GetSchoolList().Where(s => s.Active == true).ToList();
			else
				return mgrSchools.GetSchoolList().Where(s => s.Active != true).ToList();
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="name"></param>
		/// <param name="city"></param>
		/// <returns></returns>
		public IEnumerable<CommonLayer.Data.Model.Nomination.School> SearchSchools(string name, string city)
		{
			var mgrSchools = new ServiceLayer.Nomination.SchoolManager();
			return mgrSchools.SearchSchools(name, city);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		public string AddSchool()
		{
			var mgrSchools = new ServiceLayer.Nomination.SchoolManager();
			return mgrSchools.AddSchool();
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="changeRequest"></param>
		/// <returns></returns>
		public UpdateResult UpdateSchool(ChangeRequest changeRequest)
		{
			var mgrSchools = new ServiceLayer.Nomination.SchoolManager();
			return mgrSchools.Update(changeRequest.UserName, changeRequest.UserSoid, changeRequest.ObjectSoid, changeRequest.FieldName, changeRequest.Data);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="changeRequest"></param>
		/// <returns></returns>
		public UpdateResult UpdateAddress(ChangeRequest changeRequest)
		{
			var mgrSchools = new ServiceLayer.Nomination.SchoolManager();
			return mgrSchools.UpdateAddress(changeRequest);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="changeRequest"></param>
		/// <returns></returns>
		public UpdateResult UpdatePhoneNumber(ChangeRequest changeRequest)
		{
			var mgrSchools = new ServiceLayer.Nomination.SchoolManager();
			return mgrSchools.UpdatePhoneNumber(changeRequest);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="changeRequest"></param>
		/// <returns></returns>
		public UpdateResult UpdateEmailAddresses(ChangeRequest changeRequest)
		{
			var mgrSchools = new ServiceLayer.Nomination.SchoolManager();
			return mgrSchools.UpdateEmailAddresses(changeRequest);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="schoolSoid"></param>
		public void ToggleSchool(string schoolSoid)
		{
			var mgrSchools = new ServiceLayer.Nomination.SchoolManager();
			mgrSchools.ToggleSchool(schoolSoid);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="schoolSoid"></param>
		/// <returns></returns>
		public string AddAddress(string schoolSoid)
		{
			var mgrSchools = new ServiceLayer.Nomination.SchoolManager();
			return mgrSchools.AddAddress(schoolSoid);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="schoolSoid"></param>
		/// <param name="addressSoid"></param>
		public void DeleteAddress(string schoolSoid, string addressSoid)
		{
			var mgrSchools = new ServiceLayer.Nomination.SchoolManager();
			mgrSchools.DeleteAddress(schoolSoid, addressSoid);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="schoolSoid"></param>
		/// <param name="soid"></param>
		public void SetPrimaryAddress(string schoolSoid, string soid)
		{
			var mgrSchools = new ServiceLayer.Nomination.SchoolManager();
			mgrSchools.SetPrimaryAddress(schoolSoid, soid);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="schoolSoid"></param>
		/// <returns></returns>
		public string AddPhoneNumber(string schoolSoid)
		{
			var mgrSchools = new ServiceLayer.Nomination.SchoolManager();
			return mgrSchools.AddPhoneNumber(schoolSoid);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="userSoid"></param>
		/// <param name="username"></param>
		/// <param name="schoolSoid"></param>
		/// <param name="phoneNumberSoid"></param>
		/// <param name="fieldName"></param>
		/// <param name="value"></param>
		public void UpdatePhoneNumber(string userSoid, string username, string schoolSoid, string phoneNumberSoid, string fieldName, string value)
		{
			var school = GetSchool(schoolSoid);
			var phoneNumber = school.Addresses.FirstOrDefault(a => a.Soid == phoneNumberSoid);
			if (phoneNumber == null)
				return;
			phoneNumber.Update(username, userSoid, fieldName, value);
			SaveSchool(school);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="schoolSoid"></param>
		/// <param name="addressSoid"></param>
		public void DeletePhoneNumber(string schoolSoid, string addressSoid)
		{
			var mgrSchools = new ServiceLayer.Nomination.SchoolManager();
			mgrSchools.DeletePhoneNumber(schoolSoid, addressSoid);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="schoolSoid"></param>
		/// <param name="soid"></param>
		public void SetPrimaryPhoneNumber(string schoolSoid, string soid)
		{
			var mgrSchools = new ServiceLayer.Nomination.SchoolManager();
			mgrSchools.SetPrimaryPhoneNumber(schoolSoid, soid);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="schoolSoid"></param>
		/// <returns></returns>
		public string AddEmailAddress(string schoolSoid)
		{
			var mgrSchools = new ServiceLayer.Nomination.SchoolManager();
			return mgrSchools.AddEmailAddress(schoolSoid);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="userSoid"></param>
		/// <param name="username"></param>
		/// <param name="schoolSoid"></param>
		/// <param name="emailAddressSoid"></param>
		/// <param name="fieldName"></param>
		/// <param name="value"></param>
		public void UpdateEmailAddress(string userSoid, string username, string schoolSoid, string emailAddressSoid, string fieldName, string value)
		{
			var school = GetSchool(schoolSoid);
			var emailAddress = school.Addresses.FirstOrDefault(a => a.Soid == emailAddressSoid);
			if (emailAddress == null)
				return;
			emailAddress.Update(username, userSoid, fieldName, value);
			SaveSchool(school);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="schoolSoid"></param>
		/// <param name="addressSoid"></param>
		public void DeleteEmailAddress(string schoolSoid, string addressSoid)
		{
			var mgrSchools = new ServiceLayer.Nomination.SchoolManager();
			mgrSchools.DeleteEmailAddress(schoolSoid, addressSoid);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="schoolSoid"></param>
		/// <param name="soid"></param>
		public void SetPrimaryEmailAddress(string schoolSoid, string soid)
		{
			var mgrSchools = new ServiceLayer.Nomination.SchoolManager();
			mgrSchools.SetPrimaryEmailAddress(schoolSoid, soid);
		}

		/// <summary>
		/// 
		/// </summary>
		public void ResetSchools()
		{
			var mgrSchools = new ServiceLayer.Nomination.SchoolManager();
			mgrSchools.ResetSchoolsCredentials();
			mgrSchools.ResetStudents();
		}

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		public string ExportSchoolList()
		{
			var exporter = new ServiceLayer.Exporters.ExcelSchools();
			exporter.CreateDocument();
			return exporter.FileFullName;
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="schoolSoid"></param>
		public void Verify(string schoolSoid)
		{
			var mgrSchools = new ServiceLayer.Nomination.SchoolManager();
			mgrSchools.Verify(schoolSoid);
		}

		/// <summary>
		/// 
		/// </summary>
		public void ImportSchools()
		{
			var importer = new ServiceLayer.Importers.ExcelSchools("Schools-2015-02-15.xlsx");
			importer.ReadDocument();
		}

		/// <summary>
		/// 
		/// </summary>
		public void DeleteAllSchools()
		{
			foreach (string soid in GetSchoolList().Select(s => s.Soid).ToList())
			{
				DeleteSchool(soid);
			}
		}

		/// <summary>
		/// 
		/// </summary>
		public void Backup()
		{
			var serializer = new ServiceLayer.Serialization.XmlNominationSchool();
			serializer.SerializeCollection();
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="clearExisting"></param>
		public void Restore(bool clearExisting)
		{
			var serializer = new ServiceLayer.Serialization.XmlNominationSchool();
			serializer.DeserializeCollection(clearExisting);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="schoolSoid"></param>
		/// <param name="year"></param>
		/// <returns></returns>
		public CommonLayer.Data.Model.Nomination.Nomination Nominate(string schoolSoid, int year)
		{
			var school = GetSchool(schoolSoid);
			var mgrNominationProcesses = new ServiceLayer.Nomination.NominationProcessManager();
			var process = mgrNominationProcesses.GetNominationProcess(year);
			var student = school.Students.FirstOrDefault(s => s.YearInNCSF == year);
			if (student != null)
			{
				var existingNomination = process.Nominations.FirstOrDefault(n => n.Soid == student.NominationSoid);
				if (existingNomination == null)
					school.Students.Remove(student);
				else
					return existingNomination;
			}
			var nomination = new CommonLayer.Data.Model.Nomination.Nomination();
			nomination.SchoolSoid = schoolSoid;
			nomination.SchoolName = school.Name;
			nomination.RecommendedBy = school.Contact;
			var phoneNumber = school.PhoneNumbers.FirstOrDefault(pn => pn.Primary);
			if (phoneNumber == null)
				phoneNumber = school.PhoneNumbers.FirstOrDefault();
			if (phoneNumber != null)
				nomination.CounselorPhoneNumber = phoneNumber.Number.ToPhoneNumber();
			var emailAddress = school.EmailAddresses.FirstOrDefault(ea => ea.Primary);
			if (emailAddress == null)
				emailAddress = school.EmailAddresses.FirstOrDefault();
			if (emailAddress != null)
				nomination.CounselorEmailAddress = emailAddress.Address;
			nomination.SchoolTitle = "Counselor";
			nomination.AddrState = "CA";
			nomination.Password = Guid.NewGuid().ToString().Substring(0, 8);
			process.Nominations.Add(nomination);
			mgrNominationProcesses.SaveNominationProcess(process);
			process = mgrNominationProcesses.GetNominationProcess(year);
			nomination.Soid = process.Nominations.Last().Soid;
			var mgrSchools = new ServiceLayer.Nomination.SchoolManager();
			mgrSchools.CreateNomination(year, nomination);
			return nomination;
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="schoolSoid"></param>
		/// <param name="year"></param>
		public void CancelNomination(string schoolSoid, int year)
		{
			var school = GetSchool(schoolSoid);
			var student = school.Students.FirstOrDefault(s => s.YearInNCSF == year);
			if (student != null)
			{
				school.Students.Remove(student);
				SaveSchool(school);
			}
			var mgrNominationProcesses = new ServiceLayer.Nomination.NominationProcessManager();
			var process = mgrNominationProcesses.GetNominationProcess(year);
			var nomination = process.Nominations.FirstOrDefault(s => s.SchoolSoid == schoolSoid);
			if (nomination != null)
			{
				process.Nominations.Remove(nomination);
				mgrNominationProcesses.SaveNominationProcess(process);
			}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="schoolSoid"></param>
		/// <param name="nominationSoid"></param>
		/// <param name="fieldName"></param>
		/// <param name="data"></param>
		/// <returns></returns>
		public UpdateResult UpdateNomination(string schoolSoid, string nominationSoid, string fieldName, string data)
		{
			var mgrNominationProcesses = new ServiceLayer.Nomination.NominationProcessManager();
			int year = DateTime.Today.AddMonths(2).Year;
			var updateResult = mgrNominationProcesses.UpdateNomination(year, nominationSoid, fieldName, data);
			switch (fieldName)
			{
				case "NameFirst":
				case "NameLast":
					var process = mgrNominationProcesses.GetCurrentProcess();
					var nomination = process.Nominations.FirstOrDefault(n => n.Soid == nominationSoid);
					if (nomination != null)
					{
						var school = GetSchool(schoolSoid);
						var student = school.Students.FirstOrDefault(s => s.NominationSoid == nominationSoid);
						if (student != null)
						{
							student.FullName = nomination.NameFull;
							SaveSchool(school);
						}
					}
					break;
			}
			return updateResult;
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="userSoid"></param>
		/// <param name="username"></param>
		/// <param name="schoolSoid"></param>
		/// <param name="fieldName"></param>
		/// <param name="value"></param>
		public void UpdateSchoolFromNomination(string userSoid, string username, string schoolSoid, string fieldName, string value)
		{
			if (value == "null")
				value = null;
			var mgrSchools = new ServiceLayer.Nomination.SchoolManager();
			switch (fieldName)
			{
				case "Contact":
					mgrSchools.UpdateContact(schoolSoid, value);
					break;
				case "PhoneNumber":
					string number = null;
					string extension = null;
					if (value != null)
					{
						if (value.IndexOf('|') < 0)
							number = value.ToPhoneNumber();
						else
						{
							number = value.Split('|').First().ToPhoneNumber();
							extension = value.Split('|').Last();
						}
					}
					mgrSchools.UpdatePhoneNumber(userSoid, username, schoolSoid, number, extension);
					break;
				case "EmailAddress":
					string address = value;
					mgrSchools.UpdateEmailAddress(userSoid, username, schoolSoid, address);
					break;
			}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="year"></param>
		/// <param name="nominationSoid"></param>
		/// <param name="status"></param>
		/// <returns></returns>
		public string SubmitNomination(int year, string nominationSoid, string status)
		{
			var mgrNominationProcesses = new ServiceLayer.Nomination.NominationProcessManager();
			var update = mgrNominationProcesses.UpdateNomination(year, nominationSoid, CommonLayer.Data.Model.Nomination.Nomination.FIELD_SUBMITTEDON, DateTime.UtcNow.ToPST().ToString());
			var process = mgrNominationProcesses.GetNominationProcess(year);
			var nomination = process.Nominations.FirstOrDefault(n => n.Soid == nominationSoid);
			RefreshSchoolCache(nomination);
			return nomination.Status;
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="year"></param>
		/// <param name="nominationSoid"></param>
		/// <param name="status"></param>
		/// <returns></returns>
		public string CompleteNomination(int year, string nominationSoid, string status)
		{
			var mgrNominationProcesses = new ServiceLayer.Nomination.NominationProcessManager();
			var update = mgrNominationProcesses.UpdateNomination(year, nominationSoid, CommonLayer.Data.Model.Nomination.Nomination.FIELD_COMPLETEDON, DateTime.UtcNow.ToPST().ToString());
			var process = mgrNominationProcesses.GetNominationProcess(year);
			var nomination = process.Nominations.FirstOrDefault(n => n.Soid == nominationSoid);
			RefreshSchoolCache(nomination);
			return nomination.Status;
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="year"></param>
		/// <param name="nominationSoid"></param>
		/// <param name="status"></param>
		/// <returns></returns>
		public string ResumeNomination(int year, string nominationSoid, string status)
		{
			var mgrNominationProcesses = new ServiceLayer.Nomination.NominationProcessManager();
			var update = mgrNominationProcesses.UpdateNomination(year, nominationSoid, CommonLayer.Data.Model.Nomination.Nomination.FIELD_COMPLETEDON, null);
			var process = mgrNominationProcesses.GetNominationProcess(year);
			var nomination = process.Nominations.FirstOrDefault(n => n.Soid == nominationSoid);
			RefreshSchoolCache(nomination);
			return nomination.Status;
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="nomination"></param>
		public void RefreshSchoolCache(CommonLayer.Data.Model.Nomination.Nomination nomination)
		{
			var mgrSchools = new ServiceLayer.Nomination.SchoolManager();
			var school = mgrSchools.GetSchool(nomination.SchoolSoid);
			var student = school.Students.FirstOrDefault(s => s.NominationSoid == nomination.Soid);
			if (student != null)
			{
				student.FullName = nomination.NameFull;
				student.Status = nomination.Status;
				mgrSchools.SaveSchool(school);
			}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="year"></param>
		/// <param name="nominationSoid"></param>
		/// <returns></returns>
		public string GetStatus(int year, string nominationSoid)
		{
			var mgrNominationProcesses = new ServiceLayer.Nomination.NominationProcessManager();
			var process = mgrNominationProcesses.GetNominationProcess(year);
			var nomination = process.Nominations.FirstOrDefault(n => n.Soid == nominationSoid);
			return nomination.Status;
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="schoolSoid"></param>
		/// <returns></returns>
		public string RefreshSchoolUserName(string schoolSoid)
		{
			var mgrSchools = new ServiceLayer.Nomination.SchoolManager();
			var school = mgrSchools.GetSchool(schoolSoid);
			school.UserName = school.Name.ToUpper().Replace(" ", "").Substring(0, 8);
			mgrSchools.SaveSchool(school);
			return school.UserName;
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="schoolSoid"></param>
		/// <returns></returns>
		public string RefreshSchoolPassword(string schoolSoid)
		{
			var mgrSchools = new ServiceLayer.Nomination.SchoolManager();
			var school = mgrSchools.GetSchool(schoolSoid);
			school.Password = Guid.NewGuid().ToString().Substring(0, 8);
			mgrSchools.SaveSchool(school);
			return school.Password;
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="year"></param>
		/// <param name="nominationSoid"></param>
		/// <exception cref="Exception"></exception>
		public void DeleteNomination(int year, string nominationSoid)
		{
			var mgrApplications = new ApplicationManager();
			var application = mgrApplications.GetApplicationList().FirstOrDefault(a => a.NominationSoid == nominationSoid);
			if (application != null)
				throw new Exception("You cannot delete a nomination once the application has been created. Call the office.");
			var mgrNominationProcesses = new ServiceLayer.Nomination.NominationProcessManager();
			var process = mgrNominationProcesses.GetNominationProcess(year);
			var nomination = process.Nominations.FirstOrDefault(n => n.Soid == nominationSoid);
			var mgrSchools = new ServiceLayer.Nomination.SchoolManager();
			var school = mgrSchools.GetSchool(nomination.SchoolSoid);
			if (school != null)
			{
				var student = school.Students.FirstOrDefault(s => s.NominationSoid == nomination.Soid);
				if (student != null)
				{
					school.Students.Remove(student);
					mgrSchools.SaveSchool(school);
				}
			}
			process.Nominations.Remove(nomination);
			mgrNominationProcesses.SaveNominationProcess(process);
		}

		/// <summary>
		/// 
		/// </summary>
		public void CleanData()
		{
			foreach (var school in GetSchoolList())
			{
				foreach (var student in school.Students.ToList())
				{
					if (student.NominationSoid.IsNullOrEmpty())
						school.Students.Remove(student);
				}
				SaveSchool(school);
			}
		}

		public string Rebuild()
		{
			StringBuilder sb = new StringBuilder();
			foreach (var school in GetSchoolList())
			{
				school.Students.Clear();
				SaveSchool(school);
			}
			var mgrApplications = new ServiceLayer.Nomination.ApplicationManager();
			var applicationMap = new Dictionary<string, Dictionary<string, string>>();
			var applications = mgrApplications.GetApplicationList();
			foreach (var application in applications)
			{
				if (!applicationMap.ContainsKey(application.NominationProcessSoid))
					applicationMap.Add(application.NominationProcessSoid, new Dictionary<string, string>());
				applicationMap[application.NominationProcessSoid].Add(application.NominationSoid, application.Soid);
			}
			var mgrCandidates = new ServiceLayer.Nomination.CandidateManager();
			var candidateMap = new Dictionary<string, string>();
			var candidates = mgrCandidates.GetCandidateList();
			foreach (var candidate in candidates)
			{
				if (candidate.ApplicationSoid == null)
					continue;
				candidateMap.Add(candidate.ApplicationSoid, candidate.Soid);
			}
			var mgrProcesses = new ServiceLayer.Nomination.NominationProcessManager();
			foreach (var process in mgrProcesses.GetNominationProcessList())
			{
				foreach (var nomination in process.Nominations)
				{
					try
					{
						var school = GetSchool(nomination.SchoolSoid);
						if (nomination.IsComplete)
						{
							var schoolStudent = new CommonLayer.Data.Model.Nomination.SchoolStudent();
							schoolStudent.NominationSoid = nomination.Soid;
							schoolStudent.FullName = nomination.FullName;
							schoolStudent.YearInNCSF = process.Year;
							schoolStudent.Status = "Nominated, did not complete application.";
							if (applicationMap[process.Soid].ContainsKey(nomination.Soid))
							{
								string applicationSoid = applicationMap[process.Soid][nomination.Soid];
								var application = mgrApplications.GetApplication(applicationSoid);
								if (application.CandidateSoid == null)
									schoolStudent.Status = "Application incomplete, not selected";
								else
								{
									try
									{
										var candidate = mgrCandidates.GetCandidate(application.CandidateSoid);
										if (candidate.Decision == "Approved")
											schoolStudent.Status = "Scholarship Approved";
										else
											schoolStudent.Status = "Scholarship not approved";
									}
									catch
									{
										string message = $"Candidate [{application.CandidateSoid}] not found in [{process.Year}] for Application {application.Soid} for [{application.NameFull}]";
										Console.WriteLine(message);
										sb.AppendLine(message);
									}
								}
							}
							school.Students.Add(schoolStudent);
							SaveSchool(school);
						}
					}
					catch
					{
						string message = $"School [{nomination.SchoolSoid}] not found for Nomination [{nomination.Soid}] in [{process.Year}] : [{nomination.SchoolName}]";
						Console.WriteLine(message);
						sb.AppendLine(message);
					}
				}
			}
			foreach (var school in GetSchoolList())
			{
				string message = $"{school.Students.Count,4} {school.Name}";
				Console.WriteLine(message);
			}
			return sb.ToString();
		}
	}
}
