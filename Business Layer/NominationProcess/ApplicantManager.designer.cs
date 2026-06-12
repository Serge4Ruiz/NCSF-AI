using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using NCSF.Portal.CommonLayer.Core.Utility;
using NCSF.Portal.CommonLayer.Data.Model.NominationProcess;

namespace NCSF.Portal.BusinessLayer.NominationProcess
{
	public partial class ApplicantManager
	{
		public IEnumerable<Applicant> GetApplicantList()
		{
			var mgr = new ServiceLayer.NominationProcess.ApplicantManager();
			return mgr.GetApplicantList();
		}

		public long GetDocumentCount()
		{
			var mgr = new ServiceLayer.NominationProcess.ApplicantManager();
			return mgr.GetDocumentCount();
		}

		public List<Applicant> GetApplicantList(int pageSize, int pageNumber)
		{
			if (pageSize == 0)
				return GetApplicantList().ToList();
			var mgr = new ServiceLayer.NominationProcess.ApplicantManager();
			return mgr.GetApplicantList(pageSize, pageNumber).ToList();
		}

		public IEnumerable<CommonLayer.Data.API.NominationProcess.Applicant> Search(CommonLayer.Data.Filter.NominationProcess.Applicant filter)
		{
			var mgr = new ServiceLayer.NominationProcess.ApplicantManager();
			return mgr.Search(filter);
		}

		public Applicant GetApplicant(string soid)
		{
			var mgr = new ServiceLayer.NominationProcess.ApplicantManager();
			return mgr.GetApplicant(soid);
		}

		public string SaveApplicant(Applicant applicant)
		{
			var mgr = new ServiceLayer.NominationProcess.ApplicantManager();
			return mgr.SaveApplicant(applicant);
		}

		public void DeleteApplicant(string soid)
		{
			var mgr = new ServiceLayer.NominationProcess.ApplicantManager();
			mgr.DeleteApplicant(soid);
		}

		public CommonLayer.Core.Utility.UpdateResult Update(string userName, string userSoid, string ip, string soid, string fieldName, string data)
		{
			var mgr = new ServiceLayer.NominationProcess.ApplicantManager();
			CommonLayer.Core.Serialization.Log.Access.Record(userName, userSoid, ip, "Applicant", soid, fieldName, data);
			return mgr.Update(userName, userSoid, soid, fieldName, data);
		}

		public List<UpdateResult> Update(string userSoid, string userName, CommonLayer.Core.Utility.BatchUpdateModel<CommonLayer.Data.Model.NominationProcess.Applicant> update)
		{
			var resultList = new List<UpdateResult>();
			var dbApplicant = GetApplicant(update.Item.Soid);
			var fieldNames = new List<string>() { "LetterSentOn", "StartedOn", "SubmittedOn", "CompletedOn", "RejectedOn", "ApprovedOn", "Status", "AgreedOn", "AgreedBy", "HasIRSReturn", "HasSatAct", "HasTranscript", "HasStatement", "HasPicture" };
			foreach (var fieldName in fieldNames)
			{
				string data = Convert.ToString(update.Item.GetValue(fieldName));
				if (update.FieldUpdates.Count == 0 || update.FieldUpdates.Contains(fieldName))
				{
					try
					{
						resultList.Add(dbApplicant.Update(userName, userSoid, fieldName, data));
					}
					catch (Exception ex)
					{
						resultList.Add(new UpdateResult() { Changed = false, Display = ex.Message, FieldName = fieldName, Data = data, Soid = userSoid });
					}
				}
			}
			SaveApplicant(dbApplicant);
			return resultList;
		}

		public CommonLayer.Data.Model.NominationProcess.Applicant Update(string userSoid, string userName, CommonLayer.Data.Model.NominationProcess.Applicant item)
		{
			var dbApplicant = GetApplicant(item.Soid);
			var fieldNames = new List<string>() { "LetterSentOn", "StartedOn", "SubmittedOn", "CompletedOn", "RejectedOn", "ApprovedOn", "Status", "AgreedOn", "AgreedBy", "HasIRSReturn", "HasSatAct", "HasTranscript", "HasStatement", "HasPicture" };
			foreach (var fieldName in fieldNames)
			{
				string data = Convert.ToString(item.GetValue(fieldName));
				try
				{
					dbApplicant.Update(userName, userSoid, fieldName, data);
				}
				catch (Exception ex)
				{
					new UpdateResult() { Changed = false, Display = ex.Message, FieldName = fieldName, Data = data, Soid = userSoid };
				}
			}
			SaveApplicant(dbApplicant);
			return GetApplicant(item.Soid);
		}

		public void SerializeCollection()
		{
			var mgr = new ServiceLayer.NominationProcess.ApplicantManager();
			mgr.SerializeCollection();
		}

		public void DeserializeCollection()
		{
			var mgr = new ServiceLayer.NominationProcess.ApplicantManager();
			mgr.DeserializeCollection();
		}

		public void Clear()
		{
			var mgr = new ServiceLayer.NominationProcess.ApplicantManager();
			mgr.Clear();
		}
	}
}
