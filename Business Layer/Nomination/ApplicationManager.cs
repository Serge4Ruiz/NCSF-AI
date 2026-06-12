using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using NCSF.Portal.CommonLayer.Core.Extensions;
using NCSF.Portal.CommonLayer.Core.Utility;
using OfficeOpenXml.FormulaParsing.Excel.Functions.Math;
using static PdfSharp.Capabilities;

namespace NCSF.Portal.BusinessLayer.Nomination
{
	public partial class ApplicationManager
	{
		public List<CommonLayer.Data.Model.Nomination.Application> GetApplicationsForCurrentYear()
		{
			var list = GetApplicationList().Where(a => a.Year == DateTime.Today.Year).ToList();
			if (list.Any(a => a.Rank > 0))
			{
				foreach (var application in list.Where(a => a.Rank == 0))
					application.Rank = 1000;
			}
			list = list.OrderBy(a => a.Rank).ThenBy(a => a.NameFirst).ToList();
			foreach (var application in list.Where(a => a.Rank == 1000))
				application.Rank = 0;
			return list;
		}

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		public CommonLayer.Data.API.Nomination.CurrrentMetrics GetApplicationMetrics()
		{
			return new CommonLayer.Data.API.Nomination.CurrrentMetrics()
			{
				GreenSize = ApplicationCountCompleted,
				YellowSize = ApplicationCountSubmitted,
				RedSize = ApplicationCountInProcess
			};
		}

		/// <summary>
		/// 
		/// </summary>
		public void CreateApplications()
		{
			var mgrApplications = new ServiceLayer.Nomination.ApplicationManager();
			mgrApplications.CreateApplications();
		}

		public void CreateApplication(string nominationSoid)
		{
			var mgrProcesses = new ServiceLayer.Nomination.NominationProcessManager();
			var process = mgrProcesses.GetCurrentProcess();
			var nomination = process.Nominations.FirstOrDefault(n => n.Soid == nominationSoid);
			var mgrApplications = new ServiceLayer.Nomination.ApplicationManager();
			mgrApplications.CreateApplication(process.Soid, nomination);
		}

		public void Inform(string letterSentOn)
		{
			var mgrApplications = new ServiceLayer.Nomination.ApplicationManager();
			mgrApplications.Inform(letterSentOn);
		}

		public int ApplicationCountTotal
		{
			get { return GetApplicationList().Count(a => a.Year == DateTime.Today.AddMonths(2).Year); }
		}

		public int ApplicationCountInProcess
		{
			get { return GetApplicationList().Count(a => a.Year == DateTime.Today.AddMonths(2).Year && a.CompletedDate == null && a.SubmittedDate != null); }
		}

		public int ApplicationCountSubmitted
		{
			get { return GetApplicationList().Count(a => a.Year == DateTime.Today.AddMonths(2).Year && a.SubmittedDate != null && a.CompletedDate != null); }
		}

		public int ApplicationCountCompleted
		{
			get { return GetApplicationList().Count(a => a.Year == DateTime.Today.AddMonths(2).Year && a.CompletedDate != null); }
		}

		public int ApplicationCountApproved
		{
			get { return GetApplicationList().Count(a => a.Year == DateTime.Today.AddMonths(2).Year && a.ApprovedDate != null); }
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="soid"></param>
		/// <param name="flag"></param>
		public void ToggleApplicationFlag(string soid, string flag)
		{
			var mgrApplications = new ServiceLayer.Nomination.ApplicationManager();
			mgrApplications.ToggleApplicationFlag(soid, flag);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		public CommonLayer.Data.API.Nomination.CurrrentMetrics SelectionMetrics()
		{
			var applicationList = GetApplicationList();
			return new CommonLayer.Data.API.Nomination.CurrrentMetrics()
			{
				Approved = applicationList.Count(a => a.Year == DateTime.Today.AddMonths(2).Year && a.Status == "Approved"),
				Pending = applicationList.Count(a => a.Year == DateTime.Today.AddMonths(2).Year && a.Status == "Pending"),
				Rejected = applicationList.Count(a => a.Year == DateTime.Today.AddMonths(2).Year && a.Status == "Rejected"),
				Alternate = applicationList.Count(a => a.Year == DateTime.Today.AddMonths(2).Year && a.Status == "Alternate"),
				Underachiever = applicationList.Count(a => a.Year == DateTime.Today.AddMonths(2).Year && a.Status == "Underachiever"),
				Declined = applicationList.Count(a => a.Year == DateTime.Today.AddMonths(2).Year && a.Status == "Declined"),
				NotConsidered = applicationList.Count(a => a.Year == DateTime.Today.AddMonths(2).Year && a.Status == "Not Considered")
			};
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="userSoid"></param>
		/// <param name="username"></param>
		/// <param name="applicationSoid"></param>
		/// <param name="fieldName"></param>
		/// <param name="data"></param>
		/// <returns></returns>
		public UpdateResult UpdateApplication(ChangeRequest request)
		{
			var mgrApplications = new ServiceLayer.Nomination.ApplicationManager();
			return mgrApplications.UpdateApplication(request);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="userSoid"></param>
		/// <param name="username"></param>
		/// <param name="applicationSoid"></param>
		/// <param name="fieldName"></param>
		/// <param name="data"></param>
		/// <returns></returns>
		public UpdateResult UpdateApplicationSelf(ChangeRequest request)
		{
			var mgrApplications = new ServiceLayer.Nomination.ApplicationManager();
			return mgrApplications.UpdateApplicationSelf(request);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="userSoid"></param>
		/// <param name="username"></param>
		/// <param name="applicationSoid"></param>
		/// <param name="fieldName"></param>
		/// <param name="data"></param>
		/// <returns></returns>
		public UpdateResult UpdateApplicationParents(ChangeRequest request)
		{
			var mgrApplications = new ServiceLayer.Nomination.ApplicationManager();
			return mgrApplications.UpdateApplicationParents(request);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="applicationSoid"></param>
		/// <returns></returns>
		public CommonLayer.Data.Model.Nomination.ApplicationDependent AddApplicationDependent(string applicationSoid)
		{
			var mgrApplications = new ServiceLayer.Nomination.ApplicationManager();
			return mgrApplications.AddApplicationDependent(applicationSoid);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="userSoid"></param>
		/// <param name="username"></param>
		/// <param name="applicationSoid"></param>
		/// <param name="dependentSoid"></param>
		/// <param name="fieldName"></param>
		/// <param name="data"></param>
		/// <returns></returns>
		public UpdateResult UpdateApplicationDependent(ChangeRequest request)
		{
			var mgrApplications = new ServiceLayer.Nomination.ApplicationManager();
			return mgrApplications.UpdateApplicationDependent(request);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="applicationSoid"></param>
		/// <param name="dependentSoid"></param>
		public void DeleteApplicationDependent(string applicationSoid, string dependentSoid)
		{
			var mgrApplications = new ServiceLayer.Nomination.ApplicationManager();
			mgrApplications.DeleteApplicationDependent(applicationSoid, dependentSoid);
		}

		public void ImportDocument(string userSoid, string userName, string applicationSoid, string documentType, string reference, string extension, string fileName, long length, string mimeType)
		{
			var mgrApplications = new ServiceLayer.Nomination.ApplicationManager();
			mgrApplications.ImportDocument(userSoid, userName, applicationSoid, documentType, reference, extension, fileName, length, mimeType);
		}

		public CommonLayer.Data.Model.Nomination.Document GetDocument(string applicationSoid, string documentSoid)
		{
			var mgrApplications = new ServiceLayer.Nomination.ApplicationManager();
			return mgrApplications.GetDocument(applicationSoid, documentSoid);
		}

		public FileInfo GetDocumentFile(string applicationSoid, string documnentSoid, out string fileName)
		{
			var application = GetApplication(applicationSoid);
			var document = GetDocument(applicationSoid, documnentSoid);
			fileName = $"{application.NameFull}_{document.DocumentType}.{document.Extension}";
			var dataRoot = Config.Instance.GetAppSetting("DataRoot");
			var fileFullName = Path.Combine(dataRoot, "Applications", DateTime.Today.Year.ToString(), applicationSoid, document.SavedName);
			FileInfo file = new FileInfo(fileFullName);
			return file;
		}

		public string GetDocumentThumbnail(string applicationSoid, string documnentSoid)
		{
			var document = GetDocument(applicationSoid, documnentSoid);
			var dataRoot = Config.Instance.GetAppSetting("DataRoot");
			var fileFullName = Path.Combine(dataRoot, "Applications", DateTime.Today.Year.ToString(), applicationSoid, document.SavedName);
			byte[] bytes = File.ReadAllBytes(fileFullName);
			return Convert.ToBase64String(bytes);
		}

		public void DeleteDocument(string userSoid, string userName, string applicationSoid, string documentSoid)
		{
			var mgrApplications = new ServiceLayer.Nomination.ApplicationManager();
			mgrApplications.DeleteDocument(userSoid, userName, applicationSoid, documentSoid);
		}

		public void Sign(string applicationSoid, string signer, string decision)
		{
			var application = GetApplication(applicationSoid);
			application.ApplicationParents.Sign(signer, decision);
			SaveApplication(application);
		}

		public void AdjustTimestamp(string applicationSoid, string fieldName, string rule)
		{
			var mgrApplications = new ServiceLayer.Nomination.ApplicationManager();
			mgrApplications.AdjustTimestamp(applicationSoid, fieldName, rule);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="soid"></param>
		/// <param name="status"></param>
		public void ToggleApplicationStatus(string soid, string status)
		{
			var mgrApplications = new ServiceLayer.Nomination.ApplicationManager();
			mgrApplications.ToggleApplicationFlag(soid, status);
		}

		/// <summary>
		/// 
		/// </summary>
		public void ResetApplicantStatus()
		{
			var mgrApplications = new ServiceLayer.Nomination.ApplicationManager();
			mgrApplications.ResetApplication();
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="applicationSoid"></param>
		public void SubmitApplication(string applicationSoid)
		{
			var mgrApplications = new ServiceLayer.Nomination.ApplicationManager();
			mgrApplications.SubmitApplication(applicationSoid);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="year"></param>
		public void RankApplications()
		{
			var mgrApplications = new ServiceLayer.Nomination.ApplicationManager();
			mgrApplications.RankApplications();
		}

		/// <summary>
		/// 
		/// </summary>
		public void DeleteAllApplications()
		{
			foreach (string soid in GetApplicationList().Select(a => a.Soid).ToList())
				DeleteApplication(soid);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		public string BuildNotifications()
		{
			var exporter = new ServiceLayer.Exporters.ExcelNotifications();
			exporter.CreateDocument();
			return exporter.FileFullName;
		}

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		public string ExportApplicants()
		{
			var exporter = new ServiceLayer.Exporters.ExcelApplicants();
			exporter.CreateDocument();
			return exporter.FileFullName;
		}

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		public string ExportApplications()
		{
			var exporter = new ServiceLayer.Exporters.ExcelApplications();
			exporter.CreateDocument();
			return exporter.FileFullName;
		}

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		public string ExportApplicantsReport()
		{
			var exporter = new ServiceLayer.Exporters.ExcelSelectionPackage();
			exporter.CreateDocument();
			return exporter.FileFullName;
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="fileFullName"></param>
		/// <param name="path"></param>
		public void ImportApplications(string fileFullName, string path)
		{
			var importer = new ServiceLayer.Importers.ExcelApplications(fileFullName, path.Split('/'));
			importer.ReadDocument();
		}

		/// <summary>
		/// 
		/// </summary>
		public void Backup()
		{
			var serializer = new ServiceLayer.Serialization.XmlNominationApplication();
			serializer.SerializeCollection();
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="clearExisting"></param>
		public void Restore(bool clearExisting)
		{
			var serializer = new ServiceLayer.Serialization.XmlNominationApplication();
			serializer.DeserializeCollection(clearExisting);
		}

		/// <summary>
		/// 
		/// </summary>
		public void ImportApplicationForm()
		{
			var importer = new ServiceLayer.Importers.ExcelApplicationForm();
			importer.ReadDocument();
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="applicationSoid"></param>
		/// <returns></returns>
		public string ExportSelectionStudentSheet(string applicationSoid)
		{
			var exporter = new ServiceLayer.Exporters.PdfSelectionStudentSheet(applicationSoid);
			exporter.TestDocument();
			return exporter.FileFullName;
		}

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		public string ExportSelectionStudentSheets()
		{
			var exporter = new ServiceLayer.Exporters.PdfSelectionStudentSheets();
			exporter.TestDocument();
			return exporter.FileFullName;
		}

		public MemoryStream CreateApplicationSheets()
		{
			var exporter = new ServiceLayer.Exporters.PdfSelectionStudentSheets();
			return exporter.CreateApplicationSheets();
		}

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		public Dictionary<string, string> EncodePassword()
		{
			Dictionary<string, string> result = new Dictionary<string, string>();
			Regex regex = new Regex(@"^[a-z0-9]{8}$");
			foreach (var application in GetApplicationList())
			{
				if (regex.IsMatch(application.Password))
				{
					result.Add(application.Soid, application.Password);
					application.Password = application.Password.Base64Encode();
					SaveApplication(application);
				}
			}
			return result;
		}
	}
}
