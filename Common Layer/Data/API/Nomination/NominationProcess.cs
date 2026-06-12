using NCSF.Portal.CommonLayer.Core.Extensions;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net.Http.Headers;
using System.Reflection;
using System.Text;

namespace NCSF.Portal.CommonLayer.Data.API.Nomination
{
	public partial class NominationProcess
	{
		public string GetState()
		{
			try
			{
				DateTime today = DateTime.UtcNow.ToPST();
				DateTime nominationStart = DateTime.Parse(NominationStartDate, System.Globalization.CultureInfo.InvariantCulture);
				DateTime nominationEnd = DateTime.Parse(NominationEndDate, System.Globalization.CultureInfo.InvariantCulture).AddDays(1);
				if (today >= nominationStart && today <= nominationEnd)
					return "Nomination";
				DateTime applicationStart = DateTime.Parse(ApplicationStartDate, System.Globalization.CultureInfo.InvariantCulture);
				DateTime applicationEnd = DateTime.Parse(ApplicationEndDate, System.Globalization.CultureInfo.InvariantCulture).AddDays(1);
				if (today >= applicationStart && today <= applicationEnd)
					return "Application";
				return String.Empty;
			}
			catch
			{
				return string.Empty;
			}
		}

		public string NominationStartOnDate { get { return GetDateForEdit(NominationStartOn); } }
		public string NominationEndOnDate { get { return GetDateForEdit(NominationEndOn); } }
		public string ApplicationStartOnDate { get { return GetDateForEdit(ApplicationStartOn); } }
		public string ApplicationEndOnDate { get { return GetDateForEdit(ApplicationEndOn); } }
		public string SelectionPkgDueOnDate { get { return GetDateForEdit(SelectionPkgDueOn); } }
		public string SelectionMtgOnDate { get { return GetDateForEdit(SelectionMtgOn); } }
		public string InterviewPkgDueOnDate { get { return GetDateForEdit(InterviewPkgDueOn); } }
		public string InvitationsDueOnDate { get { return GetDateForEdit(InvitationsDueOn); } }
		public string InterviewOnDate { get { return GetDateForEdit(InterviewOn); } }
		public string DecisionMtgOnDate { get { return GetDateForEdit(DecisionMtgOn); } }
		public string NotificationDueOnDate { get { return GetDateForEdit(NotificationDueOn); } }
		public int NominationCountTotal { private set; get; }
		public int NominationCountInProcess { private set; get; }
		public int NominationCountSubmitted { private set; get; }
		public int NominationCountCompleted { private set; get; }
		public int ApplicationCountTotal { private set; get; }
		public int ApplicationCountSubmitted { private set; get; }
		public int ApplicationCountCompleted { private set; get; }
		public int ApplicationCountApproved { private set; get; }
		public int ApplicationCountPending { private set; get; }
		public int ApplicationCountRejected { private set; get; }
		public int ApplicationCountAlternates { private set; get; }
		public int ApplicationCountUnderachievers { private set; get; }
		public int ApplicationCountDeclined { private set; get; }
		public int ApplicationCountNotConsidered { private set; get; }
		public int CandidatesCountTotal { private set; get; }
		public string SelectionPkgDueOnCountdown { get { return GetCountdown(SelectionPkgDueDate); } }
		public string SelectionMtgOnCountdown { get { return GetCountdown(SelectionMtgDate); } }
		public string InvitationsDueOnCountdown { get { return GetCountdown(InvitationsDueDate); } }
		public string InterviewPkgDueOnCountdown { get { return GetCountdown(InterviewPkgDueDate); } }
		public string InterviewOnCountdown { get { return GetCountdown(InterviewDate); } }
		public float Tolls { private set; get; }
		public float TravelCost { private set; get; }
		public float Hotel { private set; get; }
		public float Payment { private set; get; }
		public Dictionary<string, int> Meals { private set; get; }
		public string DecisionMtgOnCountdown { get { return GetCountdown(DecisionMtgDate); } }
		public string NotificationDueOnCountdown { get { return GetCountdown(NotificationDueDate); } }
		public Interview Interview { set; get; }
		public int InterviewersCount { private set; get; }
		public int CandidatesCountApproved { private set; get; }
		public int CandidatesCountPending { private set; get; }
		public int CandidatesCountRejected { private set; get; }
		public int CandidatesCountAlternates { private set; get; }
		public int CandidatesCountUnderachievers { private set; get; }
		public int CandidatesCountDeclined { private set; get; }
		public int CandidatesCountNotConsidered { private set; get; }

		/// <summary>
		/// 
		/// </summary>
		/// <param name="process"></param>
		public void GrabNominationMetrics(Data.Model.Nomination.NominationProcess process)
		{
			NominationCountTotal = process.Nominations.Count();
			NominationCountInProcess = process.Nominations.Count(x => x.Status == "In Progress (incomplete)");
			NominationCountSubmitted = process.Nominations.Count(x => x.Status == "Nomination Submitted (not verified)");
			NominationCountCompleted = process.Nominations.Count(x => x.Status == "Nomination Accepted");
			InterviewersCount = process.Interview.InterviewTeams.Sum(i => i.Interviewers.Count());
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="applications"></param>
		public void GrabApplicationMetrics(List<Data.Model.Nomination.Application> applications)
		{
			ApplicationCountTotal = applications.Count();
			ApplicationCountSubmitted = applications.Count(x => x.SubmittedDate != null);
			ApplicationCountCompleted = applications.Count(x => x.CompletedDate != null);
			ApplicationCountApproved = applications.Count(x => x.Status == "Approved");
			ApplicationCountPending = applications.Count(x => x.Status == "Pending");
			ApplicationCountRejected = applications.Count(x => x.Status == "Rejected");
			ApplicationCountAlternates = applications.Count(x => x.Status == "Alternates");
			ApplicationCountUnderachievers = applications.Count(x => x.Status == "Underachievers");
			ApplicationCountDeclined = applications.Count(x => x.Status == "Declined");
			ApplicationCountNotConsidered = applications.Count(x => x.Status == "NotConsidered");
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="candidates"></param>
		public void GrabCandidateMetrics(List<Data.Model.Nomination.Candidate> candidates)
		{
			CandidatesCountTotal = candidates.Count();
			Tolls = 0;
			TravelCost = 0;
			Hotel = 0;
			Payment = 0;
			Meals = new Dictionary<string, int>();
			string mealChoices = Interview.MealChoices ?? "";
			foreach (string mealChoice in mealChoices.Split(';'))
				Meals.Add(mealChoice, 0);
			foreach (var candidate in candidates)
			{
				Tolls += candidate.Tolls;
				TravelCost += candidate.TravelCost;
				Hotel += candidate.Hotel;
				Payment += candidate.Payment;
				if (candidate.Meal != null)
				{
					if (!Meals.ContainsKey(candidate.Meal))
						Meals.Add(candidate.Meal, 0);
					Meals[candidate.Meal]++;
				}
			}
			CandidatesCountApproved = candidates.Count(x => x.Decision == "Approved");
			CandidatesCountPending = candidates.Count(x => x.Decision == "Pending");
			CandidatesCountRejected = candidates.Count(x => x.Decision == "Rejected");
			CandidatesCountAlternates = candidates.Count(x => x.Decision == "Alternate");
			CandidatesCountUnderachievers = candidates.Count(x => x.Decision == "Underachiever");
			CandidatesCountDeclined = candidates.Count(x => x.Decision == "Declined");
			CandidatesCountNotConsidered = candidates.Count(x => x.Decision == "Not Considered");
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="date"></param>
		/// <returns></returns>
		public string GetDateForEdit(DateTime? date)
		{
			if (date.HasValue)
			{
				return date.Value.ToString("MM/dd/yyyy");
			}
			else
				return "";
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="date"></param>
		/// <returns></returns>
		public string GetCountdown(DateTime? date)
		{
			if (date.HasValue)
			{
				DateTime today = DateTime.Today;
				if (today < date.Value.Date)
				{
					int days = (int)date.Value.Date.Subtract(today).TotalDays;
					if (days == 1)
						return "Tomorrow";
					return string.Format("In {0} days", days);
				}
				if (today == date.Value.Date)
					return "Today";
				return "Past";
			}
			else
				return "Unknown";
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="date"></param>
		/// <returns></returns>
		public string GetCountdown(string strDate)
		{
			DateTime date = new DateTime();
			if (DateTime.TryParse(strDate, out date))
			{
				return GetCountdown(date);
			}
			return "Undefined";
		}
	}
}