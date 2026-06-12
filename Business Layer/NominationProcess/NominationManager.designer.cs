using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using NCSF.Portal.CommonLayer.Core.Utility;
using NCSF.Portal.CommonLayer.Data.Model.NominationProcess;

namespace NCSF.Portal.BusinessLayer.NominationProcess
{
	public partial class NominationManager
	{
		public IEnumerable<Nomination> GetNominationList()
		{
			var mgr = new ServiceLayer.NominationProcess.NominationManager();
			return mgr.GetNominationList();
		}

		public long GetDocumentCount()
		{
			var mgr = new ServiceLayer.NominationProcess.NominationManager();
			return mgr.GetDocumentCount();
		}

		public List<Nomination> GetNominationList(int pageSize, int pageNumber)
		{
			if (pageSize == 0)
				return GetNominationList().ToList();
			var mgr = new ServiceLayer.NominationProcess.NominationManager();
			return mgr.GetNominationList(pageSize, pageNumber).ToList();
		}

		public IEnumerable<CommonLayer.Data.API.NominationProcess.Nomination> Search(CommonLayer.Data.Filter.NominationProcess.Nomination filter)
		{
			var mgr = new ServiceLayer.NominationProcess.NominationManager();
			return mgr.Search(filter);
		}

		public Nomination GetNomination(string soid)
		{
			var mgr = new ServiceLayer.NominationProcess.NominationManager();
			return mgr.GetNomination(soid);
		}

		public string SaveNomination(Nomination nomination)
		{
			var mgr = new ServiceLayer.NominationProcess.NominationManager();
			return mgr.SaveNomination(nomination);
		}

		public void DeleteNomination(string soid)
		{
			var mgr = new ServiceLayer.NominationProcess.NominationManager();
			mgr.DeleteNomination(soid);
		}

		public CommonLayer.Core.Utility.UpdateResult Update(string userName, string userSoid, string ip, string soid, string fieldName, string data)
		{
			var mgr = new ServiceLayer.NominationProcess.NominationManager();
			CommonLayer.Core.Serialization.Log.Access.Record(userName, userSoid, ip, "Nomination", soid, fieldName, data);
			return mgr.Update(userName, userSoid, soid, fieldName, data);
		}

		public List<UpdateResult> Update(string userSoid, string userName, CommonLayer.Core.Utility.BatchUpdateModel<CommonLayer.Data.Model.NominationProcess.Nomination> update)
		{
			var resultList = new List<UpdateResult>();
			var dbNomination = GetNomination(update.Item.Soid);
			var fieldNames = new List<string>() { "SchoolSoid", "SchoolName", "SubmittedOn", "DocsSentOn", "CompletedOn", "RecommendedBy", "CounselorPhoneNumber", "CounselorEmailAddress", "SchoolTitle", "MasonicSponsor", "MasonName", "MasonPhoneNumber", "MasonicLodges", "MasonicTitles", "MasonicTie" };
			foreach (var fieldName in fieldNames)
			{
				string data = Convert.ToString(update.Item.GetValue(fieldName));
				if (update.FieldUpdates.Count == 0 || update.FieldUpdates.Contains(fieldName))
				{
					try
					{
						resultList.Add(dbNomination.Update(userName, userSoid, fieldName, data));
					}
					catch (Exception ex)
					{
						resultList.Add(new UpdateResult() { Changed = false, Display = ex.Message, FieldName = fieldName, Data = data, Soid = userSoid });
					}
				}
			}
			SaveNomination(dbNomination);
			return resultList;
		}

		public CommonLayer.Data.Model.NominationProcess.Nomination Update(string userSoid, string userName, CommonLayer.Data.Model.NominationProcess.Nomination item)
		{
			var dbNomination = GetNomination(item.Soid);
			var fieldNames = new List<string>() { "SchoolSoid", "SchoolName", "SubmittedOn", "DocsSentOn", "CompletedOn", "RecommendedBy", "CounselorPhoneNumber", "CounselorEmailAddress", "SchoolTitle", "MasonicSponsor", "MasonName", "MasonPhoneNumber", "MasonicLodges", "MasonicTitles", "MasonicTie" };
			foreach (var fieldName in fieldNames)
			{
				string data = Convert.ToString(item.GetValue(fieldName));
				try
				{
					dbNomination.Update(userName, userSoid, fieldName, data);
				}
				catch (Exception ex)
				{
					new UpdateResult() { Changed = false, Display = ex.Message, FieldName = fieldName, Data = data, Soid = userSoid };
				}
			}
			SaveNomination(dbNomination);
			return GetNomination(item.Soid);
		}

		public void SerializeCollection()
		{
			var mgr = new ServiceLayer.NominationProcess.NominationManager();
			mgr.SerializeCollection();
		}

		public void DeserializeCollection()
		{
			var mgr = new ServiceLayer.NominationProcess.NominationManager();
			mgr.DeserializeCollection();
		}

		public void Clear()
		{
			var mgr = new ServiceLayer.NominationProcess.NominationManager();
			mgr.Clear();
		}
	}
}
