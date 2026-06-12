using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using NCSF.Portal.CommonLayer.Core.Utility;
using NCSF.Portal.CommonLayer.Data.Model.NominationProcess;

namespace NCSF.Portal.BusinessLayer.NominationProcess
{
	public partial class ApplicationManager
	{
		public IEnumerable<Application> GetApplicationList()
		{
			var mgr = new ServiceLayer.NominationProcess.ApplicationManager();
			return mgr.GetApplicationList();
		}

		public long GetDocumentCount()
		{
			var mgr = new ServiceLayer.NominationProcess.ApplicationManager();
			return mgr.GetDocumentCount();
		}

		public List<Application> GetApplicationList(int pageSize, int pageNumber)
		{
			if (pageSize == 0)
				return GetApplicationList().ToList();
			var mgr = new ServiceLayer.NominationProcess.ApplicationManager();
			return mgr.GetApplicationList(pageSize, pageNumber).ToList();
		}

		public IEnumerable<CommonLayer.Data.API.NominationProcess.Application> Search(CommonLayer.Data.Filter.NominationProcess.Application filter)
		{
			var mgr = new ServiceLayer.NominationProcess.ApplicationManager();
			return mgr.Search(filter);
		}

		public Application GetApplication(string soid)
		{
			var mgr = new ServiceLayer.NominationProcess.ApplicationManager();
			return mgr.GetApplication(soid);
		}

		public string SaveApplication(Application application)
		{
			var mgr = new ServiceLayer.NominationProcess.ApplicationManager();
			return mgr.SaveApplication(application);
		}

		public void DeleteApplication(string soid)
		{
			var mgr = new ServiceLayer.NominationProcess.ApplicationManager();
			mgr.DeleteApplication(soid);
		}

		public CommonLayer.Core.Utility.UpdateResult Update(string userName, string userSoid, string ip, string soid, string fieldName, string data)
		{
			var mgr = new ServiceLayer.NominationProcess.ApplicationManager();
			CommonLayer.Core.Serialization.Log.Access.Record(userName, userSoid, ip, "Application", soid, fieldName, data);
			return mgr.Update(userName, userSoid, soid, fieldName, data);
		}

		public List<UpdateResult> Update(string userSoid, string userName, CommonLayer.Core.Utility.BatchUpdateModel<CommonLayer.Data.Model.NominationProcess.Application> update)
		{
			var resultList = new List<UpdateResult>();
			var dbApplication = GetApplication(update.Item.Soid);
			var fieldNames = new List<string>() { "Year", "Notes", "Rank", "Username", "Password", "Reference", "AccessCode", "MemberSoid", "Outcome", "NameFirst", "NameMiddle", "NameLast", "FullName", "AddrStreet", "AddrLine2", "AddrCity", "AddrState", "AddrZipCode", "PhoneNumber", "PhoneType", "EmailAddress", "HasTranscript", "GPANonWeighted", "GPAWeighted", "HasSATScore", "SATTotalNoScore", "SATCriticalReading", "SATMath", "SATWriting", "SATTotal", "CompositeAct", "HasSponsor", "HasRecommendation" };
			foreach (var fieldName in fieldNames)
			{
				string data = Convert.ToString(update.Item.GetValue(fieldName));
				if (update.FieldUpdates.Count == 0 || update.FieldUpdates.Contains(fieldName))
				{
					try
					{
						resultList.Add(dbApplication.Update(userName, userSoid, fieldName, data));
					}
					catch (Exception ex)
					{
						resultList.Add(new UpdateResult() { Changed = false, Display = ex.Message, FieldName = fieldName, Data = data, Soid = userSoid });
					}
				}
			}
			SaveApplication(dbApplication);
			return resultList;
		}

		public CommonLayer.Data.Model.NominationProcess.Application Update(string userSoid, string userName, CommonLayer.Data.Model.NominationProcess.Application item)
		{
			var dbApplication = GetApplication(item.Soid);
			var fieldNames = new List<string>() { "Year", "Notes", "Rank", "Username", "Password", "Reference", "AccessCode", "MemberSoid", "Outcome", "NameFirst", "NameMiddle", "NameLast", "FullName", "AddrStreet", "AddrLine2", "AddrCity", "AddrState", "AddrZipCode", "PhoneNumber", "PhoneType", "EmailAddress", "HasTranscript", "GPANonWeighted", "GPAWeighted", "HasSATScore", "SATTotalNoScore", "SATCriticalReading", "SATMath", "SATWriting", "SATTotal", "CompositeAct", "HasSponsor", "HasRecommendation" };
			foreach (var fieldName in fieldNames)
			{
				string data = Convert.ToString(item.GetValue(fieldName));
				try
				{
					dbApplication.Update(userName, userSoid, fieldName, data);
				}
				catch (Exception ex)
				{
					new UpdateResult() { Changed = false, Display = ex.Message, FieldName = fieldName, Data = data, Soid = userSoid };
				}
			}
			SaveApplication(dbApplication);
			return GetApplication(item.Soid);
		}

		public void SerializeCollection()
		{
			var mgr = new ServiceLayer.NominationProcess.ApplicationManager();
			mgr.SerializeCollection();
		}

		public void DeserializeCollection()
		{
			var mgr = new ServiceLayer.NominationProcess.ApplicationManager();
			mgr.DeserializeCollection();
		}

		public void Clear()
		{
			var mgr = new ServiceLayer.NominationProcess.ApplicationManager();
			mgr.Clear();
		}
	}
}
