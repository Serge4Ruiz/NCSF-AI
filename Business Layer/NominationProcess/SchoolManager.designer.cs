using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using NCSF.Portal.CommonLayer.Core.Utility;
using NCSF.Portal.CommonLayer.Data.Model.NominationProcess;

namespace NCSF.Portal.BusinessLayer.NominationProcess
{
	public partial class SchoolManager
	{
		public IEnumerable<School> GetSchoolList()
		{
			var mgr = new ServiceLayer.NominationProcess.SchoolManager();
			return mgr.GetSchoolList();
		}

		public long GetDocumentCount()
		{
			var mgr = new ServiceLayer.NominationProcess.SchoolManager();
			return mgr.GetDocumentCount();
		}

		public List<School> GetSchoolList(int pageSize, int pageNumber)
		{
			if (pageSize == 0)
				return GetSchoolList().ToList();
			var mgr = new ServiceLayer.NominationProcess.SchoolManager();
			return mgr.GetSchoolList(pageSize, pageNumber).ToList();
		}

		public IEnumerable<CommonLayer.Data.API.NominationProcess.School> Search(CommonLayer.Data.Filter.NominationProcess.School filter)
		{
			var mgr = new ServiceLayer.NominationProcess.SchoolManager();
			return mgr.Search(filter);
		}

		public School GetSchool(string soid)
		{
			var mgr = new ServiceLayer.NominationProcess.SchoolManager();
			return mgr.GetSchool(soid);
		}

		public string SaveSchool(School school)
		{
			var mgr = new ServiceLayer.NominationProcess.SchoolManager();
			return mgr.SaveSchool(school);
		}

		public void DeleteSchool(string soid)
		{
			var mgr = new ServiceLayer.NominationProcess.SchoolManager();
			mgr.DeleteSchool(soid);
		}

		public CommonLayer.Core.Utility.UpdateResult Update(string userName, string userSoid, string ip, string soid, string fieldName, string data)
		{
			var mgr = new ServiceLayer.NominationProcess.SchoolManager();
			CommonLayer.Core.Serialization.Log.Access.Record(userName, userSoid, ip, "School", soid, fieldName, data);
			return mgr.Update(userName, userSoid, soid, fieldName, data);
		}

		public List<UpdateResult> Update(string userSoid, string userName, CommonLayer.Core.Utility.BatchUpdateModel<CommonLayer.Data.Model.NominationProcess.School> update)
		{
			var resultList = new List<UpdateResult>();
			var dbSchool = GetSchool(update.Item.Soid);
			var fieldNames = new List<string>() { "Name", "District", "Contact", "AccessCode", "Username", "Password", "Notes", "Active", "Verified" };
			foreach (var fieldName in fieldNames)
			{
				string data = Convert.ToString(update.Item.GetValue(fieldName));
				if (update.FieldUpdates.Count == 0 || update.FieldUpdates.Contains(fieldName))
				{
					try
					{
						resultList.Add(dbSchool.Update(userName, userSoid, fieldName, data));
					}
					catch (Exception ex)
					{
						resultList.Add(new UpdateResult() { Changed = false, Display = ex.Message, FieldName = fieldName, Data = data, Soid = userSoid });
					}
				}
			}
			SaveSchool(dbSchool);
			return resultList;
		}

		public CommonLayer.Data.Model.NominationProcess.School Update(string userSoid, string userName, CommonLayer.Data.Model.NominationProcess.School item)
		{
			var dbSchool = GetSchool(item.Soid);
			var fieldNames = new List<string>() { "Name", "District", "Contact", "AccessCode", "Username", "Password", "Notes", "Active", "Verified" };
			foreach (var fieldName in fieldNames)
			{
				string data = Convert.ToString(item.GetValue(fieldName));
				try
				{
					dbSchool.Update(userName, userSoid, fieldName, data);
				}
				catch (Exception ex)
				{
					new UpdateResult() { Changed = false, Display = ex.Message, FieldName = fieldName, Data = data, Soid = userSoid };
				}
			}
			SaveSchool(dbSchool);
			return GetSchool(item.Soid);
		}

		public void SerializeCollection()
		{
			var mgr = new ServiceLayer.NominationProcess.SchoolManager();
			mgr.SerializeCollection();
		}

		public void DeserializeCollection()
		{
			var mgr = new ServiceLayer.NominationProcess.SchoolManager();
			mgr.DeserializeCollection();
		}

		public void Clear()
		{
			var mgr = new ServiceLayer.NominationProcess.SchoolManager();
			mgr.Clear();
		}
	}
}
