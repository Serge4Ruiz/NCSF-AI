using NCSF.Portal.CommonLayer.Core.Extensions;
using NCSF.Portal.CommonLayer.Core.Utility;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;

namespace NCSF.Portal.ServiceLayer.Nomination
{
	public partial class ApplicationManager
	{
		/// <summary>
		/// Creates or updates all the Applications
		/// </summary>
		public void CreateApplications()
		{
			var mgrNominationProcesses = new NominationProcessManager();
			var process = mgrNominationProcesses.GetCurrentProcess();
			foreach (var nomination in process.Nominations.Where(n => n.CompletedOn.HasValue))
			{
				if (nomination.Password.IsNullOrEmpty())
				{
					string password = Guid.NewGuid().ToString().Substring(0, 8);
					nomination.Password = password;
					mgrNominationProcesses.SaveNominationProcess(process);
				}
				if (nomination.EmailAddress == null)
					nomination.EmailAddress = string.Format("{0}@ncsfscholarships.org", nomination.NameFirst.ToLower());
				CreateApplication(process.Soid, nomination);
			}
		}

		/// <summary>
		/// Creates or updates an Application from the matching Nomination
		/// </summary>
		/// <param name="processSoid"></param>
		/// <param name="nomination"></param>
		public void CreateApplication(string processSoid, CommonLayer.Data.Model.Nomination.Nomination nomination)
		{
			var application = GetApplicationList().FirstOrDefault(a => a.Soid == nomination.Soid);
			if (application == null)
			{
				application = new CommonLayer.Data.Model.Nomination.Application();
				application.Soid = nomination.Soid;
				application.CreatedOn = DateTime.UtcNow;
				application.NominationProcessSoid = processSoid;
				application.NominationSoid = nomination.Soid;
			}
			application.Year = DateTime.Today.Year;
			application.Reference = Guid.NewGuid();
			application.NameFirst = nomination.NameFirst;
			application.NameLast = nomination.NameLast;
			application.NameMiddle = nomination.NameMiddle;
			application.AddrStreet = nomination.AddrStreet;
			application.AddrLine2 = nomination.AddrLine2;
			application.AddrCity = nomination.AddrCity;
			application.AddrState = nomination.AddrState;
			application.AddrZip = nomination.AddrZip;
			application.PhoneNumber = nomination.PhoneNumber;
			application.PhoneType = nomination.PhoneType;
			application.EmailAddress = nomination.EmailAddress;
			application.UserName = nomination.EmailAddress.ToLower();
			application.Password = nomination.Password;
			application.GPANonWeighted = nomination.GPANonWeighted;
			application.GPAWeighted = nomination.GPAWeighted;
			application.SchoolSoid = nomination.SchoolSoid;
			application.SchoolName = nomination.SchoolName;
			SaveApplication(application);
		}

		/// <summary>
		/// Sets the Letter Send On timestamp and adjists the Sattus
		/// </summary>
		/// <param name="letterSentOn"></param>
		public void Inform(string letterSentOn)
		{
			if (letterSentOn == "now")
				letterSentOn = DateTime.UtcNow.ToPST().ToString("yyyy-MM-ddTHH:mm");
			foreach (var application in GetApplicationList().Where(a => a.Year == DateTime.Today.Year))
			{
				application.Inform(letterSentOn);
				SaveApplication(application);
			}
		}

		/// <summary>
		/// Logs in and sets the Started On and Status on the first access
		/// </summary>
		/// <param name="username"></param>
		/// <param name="password"></param>
		/// <returns></returns>
		/// <exception cref="Exception"></exception>
		public CommonLayer.Data.API.Admin.LoginUser Login(CommonLayer.Data.API.Admin.Credentials credentials)
		{
			var applicantions = GetApplicationList().Where(n => n.EmailAddress != null && n.EmailAddress.ToLower() == credentials.Username.ToLower());
			if (applicantions.Any())
			{
				var applicantion = applicantions.FirstOrDefault(n => n.Password == credentials.Password.Base64Encode() || n.Password == credentials.Password || n.Password == credentials.Password.Base64Decode());
				if (applicantion != null)
				{
					if (applicantion.StartedDate == null)
					{
						applicantion.Start();
						SaveApplication(applicantion);
					}
					return new CommonLayer.Data.API.Admin.LoginUser(applicantion, credentials.Source);
				}
			}
			return null;
		}

		/// <summary>
		/// Updates the properties on the Application
		/// </summary>
		/// <param name="request"></param>
		/// <returns></returns>
		public UpdateResult UpdateApplication(ChangeRequest request)
		{
			var application = GetApplication(request.ObjectSoid);
			var updateResult = application.Update(request.UserSoid, request.UserName, request.FieldName, request.Data);
			if (updateResult.Changed)
				SaveApplication(application);
			return updateResult;
		}

		/// <summary>
		/// Updates the properties on the Self section of the Application
		/// </summary>
		/// <param name="request"></param>
		/// <returns></returns>
		public UpdateResult UpdateApplicationSelf(ChangeRequest request)
		{
			var applicant = GetApplication(request.ObjectSoid);
			var applicationSelf = applicant.ApplicationSelf;
			var updateResult = applicationSelf.Update(request.UserSoid, request.UserName, request.FieldName, request.Data);
			if (updateResult.Changed)
				SaveApplication(applicant);
			return updateResult;
		}

		/// <summary>
		/// Updates the properties on the Parents section of the Application
		/// </summary>
		/// <param name="request"></param>
		/// <returns></returns>
		public UpdateResult UpdateApplicationParents(ChangeRequest request)
		{
			var applicant = GetApplication(request.ObjectSoid);
			var applicantParents = applicant.ApplicationParents;
			var updateResult = applicantParents.Update(request.UserSoid, request.UserName, request.FieldName, request.Data);
			if (updateResult.Changed)
				SaveApplication(applicant);
			return updateResult;
		}

		/// <summary>
		/// Adds a Dependent
		/// </summary>
		/// <param name="applicationSoid"></param>
		/// <returns></returns>
		public CommonLayer.Data.Model.Nomination.ApplicationDependent AddApplicationDependent(string applicationSoid)
		{
			var applicant = GetApplication(applicationSoid);
			applicant.ApplicationDependents.Add(new CommonLayer.Data.Model.Nomination.ApplicationDependent()
			{
				BirthYear = DateTime.Today.Year - 17,
				FatherDegree = 50,
				MotherDegree = 50
			}); ;
			SaveApplication(applicant);
			applicant = GetApplication(applicationSoid);
			return applicant.ApplicationDependents.LastOrDefault();
		}

		/// <summary>
		/// Updates a Dependent through the Soid split of the Application-Dependent
		/// </summary>
		/// <param name="request"></param>
		public UpdateResult UpdateApplicationDependent(ChangeRequest request)
		{
			var soidList = request.ObjectSoid.Split('-');
			var applicant = GetApplication(soidList[0]);
			var applicantDependent = applicant.ApplicationDependents.FirstOrDefault(d => d.Soid == soidList[1]);
			if (applicantDependent == null)
				return null;
			var updateResult = applicantDependent.Update(request.UserSoid, request.UserName, request.FieldName, request.Data);
			switch (request.FieldName)
			{
				case "FatherDegree":
					string motherDegree = (100f - applicantDependent.FatherDegree).ToString();
					applicantDependent.Update(request.UserSoid, request.UserName, "MotherDegree", motherDegree);
					break;
				case "MotherDegree":
					string fatherDegree = (100f - applicantDependent.MotherDegree).ToString();
					applicantDependent.Update(request.UserSoid, request.UserName, "FatherDegree", fatherDegree);
					break;
			}
			if (updateResult.Changed)
				SaveApplication(applicant);
			return updateResult;
		}

		/// <summary>
		/// Removes a Dependent
		/// </summary>
		/// <param name="applicationSoid"></param>
		/// <param name="dependentSoid"></param>
		public void DeleteApplicationDependent(string applicationSoid, string dependentSoid)
		{
			var applicant = GetApplication(applicationSoid);
			var dependent = applicant.ApplicationDependents.FirstOrDefault(d => d.Soid == dependentSoid);
			if (dependent == null)
				return;
			applicant.ApplicationDependents.Remove(dependent);
			SaveApplication(applicant);
		}

		public void ImportDocument(string userSoid, string userName, string applicationSoid, string documentType, string reference, string extension, string fileName, long length, string mimeType)
		{
			var application = GetApplication(applicationSoid);
			var document = new CommonLayer.Data.Model.Nomination.Document(userSoid, userName, documentType, reference, extension, fileName, length, mimeType);
			application.DocumentList.Add(document);
			SaveApplication(application);
		}

		public CommonLayer.Data.Model.Nomination.Document GetDocument(string applicationSoid, string documentSoid)
		{
			var application = GetApplication(applicationSoid);
			var document = application.DocumentList.FirstOrDefault(d => d.Soid == documentSoid);
			return document;
		}

		public void DeleteDocument(string userSoid, string userName, string applicationSoid, string documentSoid)
		{
			var application = GetApplication(applicationSoid);
			var document = application.DocumentList.FirstOrDefault(d => d.Soid == documentSoid);
			if (document == null)
				throw new Exception($"Document not found for [{documentSoid}] on Application [{applicationSoid}]");
			document.Delete(userSoid, userName);
			SaveApplication(application);
		}

		/// <summary>
		/// Submits the Application
		/// </summary>
		/// <param name="applicationSoid"></param>
		public void SubmitApplication(string applicationSoid)
		{
			var application = GetApplication(applicationSoid);
			application.Submit();
			SaveApplication(application);
		}

		/// <summary>
		/// Submits the Application
		/// </summary>
		/// <param name="applicationSoid"></param>
		public void UnsubmitApplication(string applicationSoid)
		{
			var application = GetApplication(applicationSoid);
			application.Unsubmit();
			SaveApplication(application);
		}

		/// <summary>
		/// Toggles a flag on the Application
		/// </summary>
		/// <param name="applicationSoid"></param>
		/// <param name="flag"></param>
		public void ToggleApplicationFlag(string applicationSoid, string flag)
		{
			var application = GetApplicationList().FirstOrDefault(a => a.Soid == applicationSoid);
			if (application == null)
				return;
			switch (flag)
			{
				case "IRSReturn": application.HasIRSReturn = !application.HasIRSReturn; break;
				case "SATAct": application.HasSatAct = !application.HasSatAct; break;
				case "Statement": application.HasStatement = !application.HasStatement; break;
				case "Picture": application.HasPicture = !application.HasPicture; break;
				case "Transcript": application.HasTranscript = !application.HasTranscript; break;
				case "Submitted":
					if (application.SubmittedDate == null)
						application.Submit();
					else
						application.Unsubmit();
					break;
				case "Completed":
					if (application.CompletedDate == null)
						application.Complete();
					else
						application.Restore();
					break;
				case "Approved":
				case "Pending":
				case "Rejected":
				case "Alternate":
				case "Underachiever":
				case "Declined":
				case "Not Considered":
					application.Status = flag;
					break;
			}
			SaveApplication(application);
		}

		public void AdjustTimestamp(string applicationSoid, string fieldName, string rule)
		{
			var application = GetApplication(applicationSoid);
			application.AdjustTimestamp(fieldName, rule);
			SaveApplication(application);
		}

		public string ComputeStatus(string applicationSoid)
		{
			var application = GetApplication(applicationSoid);
			application.ComputeStatus();
			SaveApplication(application);
			return application.Status;
		}

		/// <summary>
		/// Ranks the Applications
		/// </summary>
		public void RankApplications()
		{
			int year = DateTime.Today.Year;
			var applicationsList = GetApplicationList();
			var applications = applicationsList.Where(a => a.Year == year).ToList();
			foreach (var application in applications)
			{
				application.Rank = 0;
				SaveApplication(application);
			}
			var qry = applications.Where(a => a.CompletedDate != null).OrderByDescending(a => a.GPANonWeighted).ThenByDescending(a => a.GPAWeighted);
			int rank = 1;
			foreach (var application in qry)
			{
				application.Rank = rank++;
				SaveApplication(application);
			}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="applicationSoid"></param>
		/// <param name="status"></param>
		public void ToggleDecision(string applicationSoid, string status)
		{
			var application = GetApplication(applicationSoid);
			application.ToggleDecision(status);
			SaveApplication(application);
		}

		/// <summary>
		/// Sets the Approved and Rejected Dates to null
		/// </summary>
		public void ResetApplication()
		{
			foreach (var application in GetApplicationList().Where(a => a.Year == DateTime.Today.Year))
			{
				application.Decision = null;
				application.ApprovedDate = null;
				application.RejectedDate = null;
				SaveApplication(application);
			}
		}
	}
}
