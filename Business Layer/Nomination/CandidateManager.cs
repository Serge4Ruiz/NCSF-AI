using NCSF.Portal.CommonLayer.Core.Utility;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.BusinessLayer.Nomination
{
	public partial class CandidateManager
	{
		/// <summary>
		/// 
		/// </summary>
		public void CreateCandidates()
		{
			var mgrCandidates = new ServiceLayer.Nomination.CandidateManager();
			mgrCandidates.CreateCandidates();
		}

		/// <summary>
		/// 
		/// </summary>
		public void FixMissingFields()
		{
			var mgrCandidates = new ServiceLayer.Nomination.CandidateManager();
			int year = DateTime.Today.Year;
			mgrCandidates.FixMissingFields(year);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		public List<CommonLayer.Data.Model.Nomination.Candidate> GetCurrentCandidates()
		{
			var mgrCandidates = new ServiceLayer.Nomination.CandidateManager();
			var candidates = mgrCandidates.GetCandidateList().Where(c => c.Year == DateTime.Today.AddMonths(2).Year).ToList();
			return candidates;
		}

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		public List<CommonLayer.Data.Model.Nomination.Candidate> GetMembers()
		{
			var mgrCandidates = new ServiceLayer.Nomination.CandidateManager();
			var candidates = mgrCandidates.GetCandidateList().Where(c => c.Decision == "Approved" && c.Year == DateTime.Today.AddMonths(2).Year).ToList();
			return candidates;
		}

		/// <summary>
		/// 
		/// </summary>
		public void ResetCandidates()
		{
			var mgrCandidates = new ServiceLayer.Nomination.CandidateManager();
			mgrCandidates.ResetCandidates();
		}

		/// <summary>
		/// 
		/// </summary>
		public void RefreshStatuses()
		{
			var mgrCandidates = new ServiceLayer.Nomination.CandidateManager();
			mgrCandidates.RefreshStatuses();
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="status"></param>
		/// <returns></returns>
		public int CandidateCountByStatus(string status)
		{
			return GetCandidateList().Count(c => c.Year == DateTime.Today.AddMonths(2).Year && c.Decision == status);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="soid"></param>
		/// <param name="status"></param>
		public void ToggleCandidateStatus(string soid, string status)
		{
			var mgrCandidates = new ServiceLayer.Nomination.CandidateManager();
			mgrCandidates.ToggleCandidateStatus(soid, status);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="soid"></param>
		/// <param name="status"></param>
		public void ToggleCandidateDecision(string soid, string status)
		{
			var mgrCandidates = new ServiceLayer.Nomination.CandidateManager();
			mgrCandidates.ToggleCandidateDecision(soid, status);
		}

		public Dictionary<string, int> GetDecisionStatistics()
		{
			var mgrCondidates = new ServiceLayer.Nomination.CandidateManager();
			return mgrCondidates.GetDecisionStatistics();
		}

		public void CreateMembers()
		{
			var mgrCandidates = new ServiceLayer.Nomination.CandidateManager();
			mgrCandidates.CreateMembers();
		}

		//public int CandidateCountTotal
		//{
		//	get
		//	{
		//		return GetCandidateList().Count(c => c.Year == DateTime.Today.AddMonths(2).Year);
		//	}
		//}
		//
		//public int CandidateCountApproved
		//{
		//	get
		//	{
		//		return GetCandidateList().Count(c => c.Year == DateTime.Today.AddMonths(2).Year && c.ApprovedOn.HasValue);
		//	}
		//}
		//
		//public int CandidateCountRejected
		//{
		//	get
		//	{
		//		return GetCandidateList().Count(c => c.Year == DateTime.Today.AddMonths(2).Year && c.RejectedOn.HasValue);
		//	}
		//}

		public string ExportCandidates()
		{
			var exporter = new ServiceLayer.Exporters.ExcelCandidates();
			exporter.CreateDocument();
			return exporter.FileFullName;
		}

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		public string ExportCandidates4Interview()
		{
			var exporter = new ServiceLayer.Exporters.ExcelCandidates4Invitations();
			exporter.CreateDocument();
			return exporter.FileFullName;
		}

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		public string ExportCandidates4MailMerge()
		{
			var exporter = new ServiceLayer.Exporters.ExcelCandidates4MailMerge();
			exporter.CreateDocument();
			return exporter.FileFullName;
		}

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		public string ExportCandidatesReport()
		{
			var exporter = new ServiceLayer.Exporters.ExcelCandidatesReport();
			exporter.CreateDocument();
			return exporter.FileFullName;
		}

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		public string ExportCandidatesMeals()
		{
			var exporter = new ServiceLayer.Exporters.ExcelCandidatesMeals();
			exporter.CreateDocument();
			return exporter.FileFullName;
		}

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		public string ExportCandidatesGroups()
		{
			var exporter = new ServiceLayer.Exporters.ExcelCandidatesTeams();
			exporter.CreateDocument();
			return exporter.FileFullName;
		}

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		public string ExportCandidatesCostSheet()
		{
			var exporter = new ServiceLayer.Exporters.ExcelCandidatesCostSheet();
			exporter.CreateDocument();
			return exporter.FileFullName;
		}

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		public string ExportCandidatesList()
		{
			var exporter = new ServiceLayer.Exporters.ExcelCandidatesList();
			exporter.CreateDocument();
			return exporter.FileFullName;
		}

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		public string ExportInterviewCheckIn()
		{
			var exporter = new ServiceLayer.Exporters.ExcelCandidatesCheckIn();
			exporter.CreateDocument();
			return exporter.FileFullName;
		}

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		public string ExportInterviewSheets()
		{
			var exporter = new ServiceLayer.Exporters.PdfInterviewEvaluationForm();
			exporter.TestDocument();
			return exporter.FileFullName;
		}

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		public string ExportCandidatesDecisions()
		{
			var exporter = new ServiceLayer.Exporters.ExcelCandidatesDecision();
			exporter.CreateDocument();
			return exporter.FileFullName;
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="fileFullName"></param>
		/// <param name="path"></param>
		public void ImportCandidates(string fileFullName, string path)
		{
			var importer = new ServiceLayer.Importers.ExcelCandidates(fileFullName, path.Split('/'));
			importer.ReadDocument();
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="soid"></param>
		/// <param name="fieldName"></param>
		/// <returns></returns>
		public UpdateResult VoidDate(string soid, string fieldName)
		{
			var mgrCandidates = new ServiceLayer.Nomination.CandidateManager();
			return mgrCandidates.VoidDate(soid, fieldName);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="year"></param>
		public void AdjustTravelCost(int year)
		{
			var mgrCandidates = new ServiceLayer.Nomination.CandidateManager();
			mgrCandidates.AdjustTravelCost(year);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="request"></param>
		/// <param name="candidateSoid"></param>
		/// <param name="guestSoid"></param>
		/// <returns></returns>
		public UpdateResult UpdateGuest(ChangeRequest request, string candidateSoid, string guestSoid)
		{
			var mgrCandidates = new ServiceLayer.Nomination.CandidateManager();
			return mgrCandidates.UpdateGuest(candidateSoid, guestSoid, request.FieldName, request.Data);
		}

		/// <summary>
		/// 
		/// </summary>
		public void ResetDecisions()
		{
			var mgrCandidates = new ServiceLayer.Nomination.CandidateManager();
			mgrCandidates.ResetDecisions();
		}

		/// <summary>
		/// 
		/// </summary>
		public void Backup()
		{
			var serializer = new ServiceLayer.Serialization.XmlNominationCandidate();
			serializer.SerializeCollection();
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="clearExisting"></param>
		public void Restore(bool clearExisting)
		{
			var serializer = new ServiceLayer.Serialization.XmlNominationCandidate();
			serializer.DeserializeCollection(clearExisting);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="meal"></param>
		/// <returns></returns>
		public int GetMealCount(string meal)
		{
			int count = GetCandidateList().Where(c => c.Year == DateTime.Today.Year).Count(c => c.Meal == meal);
			foreach (var candidate in GetCandidateList().Where(c => c.Year == DateTime.Today.Year && c.Guests.Any()))
			{
				count += candidate.Guests.Count(g => g.Meal == meal);
			}
			return count;
		}

	}
}
