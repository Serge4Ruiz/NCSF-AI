using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using NCSF.Portal.CommonLayer.Core.Utility;
using NCSF.Portal.CommonLayer.Data.Model.Nomination;

namespace NCSF.Portal.BusinessLayer.Nomination
{
	public partial class CandidateManager
	{
		public IEnumerable<Candidate> GetCandidateList()
		{
			var mgr = new ServiceLayer.Nomination.CandidateManager();
			return mgr.GetCandidateList();
		}

		public long GetDocumentCount()
		{
			var mgr = new ServiceLayer.Nomination.CandidateManager();
			return mgr.GetDocumentCount();
		}

		public List<Candidate> GetCandidateList(int pageSize, int pageNumber)
		{
			if (pageSize == 0)
				return GetCandidateList().ToList();
			var mgr = new ServiceLayer.Nomination.CandidateManager();
			return mgr.GetCandidateList(pageSize, pageNumber).ToList();
		}

		public IEnumerable<CommonLayer.Data.API.Nomination.Candidate> Search(CommonLayer.Data.Filter.Nomination.Candidate filter)
		{
			var mgr = new ServiceLayer.Nomination.CandidateManager();
			return mgr.Search(filter);
		}

		public Candidate GetCandidate(string soid)
		{
			var mgr = new ServiceLayer.Nomination.CandidateManager();
			return mgr.GetCandidate(soid);
		}

		public string SaveCandidate(Candidate candidate)
		{
			var mgr = new ServiceLayer.Nomination.CandidateManager();
			return mgr.SaveCandidate(candidate);
		}

		public void DeleteCandidate(string soid)
		{
			var mgr = new ServiceLayer.Nomination.CandidateManager();
			mgr.DeleteCandidate(soid);
		}

		public CommonLayer.Core.Utility.UpdateResult Update(string userName, string userSoid, string ip, string soid, string fieldName, string data)
		{
			var mgr = new ServiceLayer.Nomination.CandidateManager();
			CommonLayer.Core.Serialization.Log.Access.Record(userName, userSoid, ip, "Candidate", soid, fieldName, data);
			return mgr.Update(userName, userSoid, soid, fieldName, data);
		}

		public List<UpdateResult> Update(string userSoid, string userName, CommonLayer.Core.Utility.BatchUpdateModel<CommonLayer.Data.Model.Nomination.Candidate> update)
		{
			var resultList = new List<UpdateResult>();
			var dbCandidate = GetCandidate(update.Item.Soid);
			var fieldNames = new List<string>() { "ApplicationSoid", "Year", "Rank", "GPA", "FirstName", "LastName", "FullName", "AddrStreet", "AddrCity", "AddrZipCode", "PhoneNumber", "EmailAddress", "InterviewSoid", "Distance", "TravelCost", "Tolls", "Hotel", "Payment", "Meal", "Notes", "Slot", "InterviewerNames", "InterviewTime", "InterviewTimestamp", "ApprovedOn", "ApprovedDate", "AlternateOn", "AlternateDate", "RejectedOn", "RejectedDate", "MemberSoid", "Status", "Decision", "Present", "GPAWeighted", "InterviewTimeSlot", "GPANonWeighted" };
			foreach (var fieldName in fieldNames)
			{
				string data = Convert.ToString(update.Item.GetValue(fieldName));
				if (update.FieldUpdates.Count == 0 || update.FieldUpdates.Contains(fieldName))
				{
					try
					{
						resultList.Add(dbCandidate.Update(userName, userSoid, fieldName, data));
					}
					catch (Exception ex)
					{
						resultList.Add(new UpdateResult() { Changed = false, Display = ex.Message, FieldName = fieldName, Data = data, Soid = userSoid });
					}
				}
			}
			SaveCandidate(dbCandidate);
			return resultList;
		}

		public CommonLayer.Data.Model.Nomination.Candidate Update(string userSoid, string userName, CommonLayer.Data.Model.Nomination.Candidate item)
		{
			var dbCandidate = GetCandidate(item.Soid);
			var fieldNames = new List<string>() { "ApplicationSoid", "Year", "Rank", "GPA", "FirstName", "LastName", "FullName", "AddrStreet", "AddrCity", "AddrZipCode", "PhoneNumber", "EmailAddress", "InterviewSoid", "Distance", "TravelCost", "Tolls", "Hotel", "Payment", "Meal", "Notes", "Slot", "InterviewerNames", "InterviewTime", "InterviewTimestamp", "ApprovedOn", "ApprovedDate", "AlternateOn", "AlternateDate", "RejectedOn", "RejectedDate", "MemberSoid", "Status", "Decision", "Present", "GPAWeighted", "InterviewTimeSlot", "GPANonWeighted" };
			foreach (var fieldName in fieldNames)
			{
				string data = Convert.ToString(item.GetValue(fieldName));
				try
				{
					dbCandidate.Update(userName, userSoid, fieldName, data);
				}
				catch (Exception ex)
				{
					new UpdateResult() { Changed = false, Display = ex.Message, FieldName = fieldName, Data = data, Soid = userSoid };
				}
			}
			SaveCandidate(dbCandidate);
			return GetCandidate(item.Soid);
		}

		public void SerializeCollection()
		{
			var mgr = new ServiceLayer.Nomination.CandidateManager();
			mgr.SerializeCollection();
		}

		public void DeserializeCollection()
		{
			var mgr = new ServiceLayer.Nomination.CandidateManager();
			mgr.DeserializeCollection();
		}

		public void Clear()
		{
			var mgr = new ServiceLayer.Nomination.CandidateManager();
			mgr.Clear();
		}
	}
}
