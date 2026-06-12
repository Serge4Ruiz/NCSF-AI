using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using NCSF.Portal.CommonLayer.Core.Utility;
using NCSF.Portal.CommonLayer.Data.Model.Membership;

namespace NCSF.Portal.BusinessLayer.Membership
{
	public partial class UniversityManager
	{
		public IEnumerable<University> GetUniversityList()
		{
			var mgr = new ServiceLayer.Membership.UniversityManager();
			return mgr.GetUniversityList();
		}

		public long GetDocumentCount()
		{
			var mgr = new ServiceLayer.Membership.UniversityManager();
			return mgr.GetDocumentCount();
		}

		public List<University> GetUniversityList(int pageSize, int pageNumber)
		{
			if (pageSize == 0)
				return GetUniversityList().ToList();
			var mgr = new ServiceLayer.Membership.UniversityManager();
			return mgr.GetUniversityList(pageSize, pageNumber).ToList();
		}

		public IEnumerable<CommonLayer.Data.API.Membership.University> Search(CommonLayer.Data.Filter.Membership.University filter)
		{
			var mgr = new ServiceLayer.Membership.UniversityManager();
			return mgr.Search(filter);
		}

		public University GetUniversity(string soid)
		{
			var mgr = new ServiceLayer.Membership.UniversityManager();
			return mgr.GetUniversity(soid);
		}

		public string SaveUniversity(University university)
		{
			var mgr = new ServiceLayer.Membership.UniversityManager();
			return mgr.SaveUniversity(university);
		}

		public void DeleteUniversity(string soid)
		{
			var mgr = new ServiceLayer.Membership.UniversityManager();
			mgr.DeleteUniversity(soid);
		}

		public CommonLayer.Core.Utility.UpdateResult Update(string userName, string userSoid, string ip, string soid, string fieldName, string data)
		{
			var mgr = new ServiceLayer.Membership.UniversityManager();
			CommonLayer.Core.Serialization.Log.Access.Record(userName, userSoid, ip, "University", soid, fieldName, data);
			return mgr.Update(userName, userSoid, soid, fieldName, data);
		}

		public List<UpdateResult> Update(string userSoid, string userName, CommonLayer.Core.Utility.BatchUpdateModel<CommonLayer.Data.Model.Membership.University> update)
		{
			var resultList = new List<UpdateResult>();
			var dbUniversity = GetUniversity(update.Item.Soid);
			var fieldNames = new List<string>() { "Name", "AddrStreet", "AddrCity", "AddrState", "AddrZipCode", "Students", "Advisors" };
			foreach (var fieldName in fieldNames)
			{
				string data = Convert.ToString(update.Item.GetValue(fieldName));
				if (update.FieldUpdates.Count == 0 || update.FieldUpdates.Contains(fieldName))
				{
					try
					{
						resultList.Add(dbUniversity.Update(userName, userSoid, fieldName, data));
					}
					catch (Exception ex)
					{
						resultList.Add(new UpdateResult() { Changed = false, Display = ex.Message, FieldName = fieldName, Data = data, Soid = userSoid });
					}
				}
			}
			SaveUniversity(dbUniversity);
			return resultList;
		}

		public CommonLayer.Data.Model.Membership.University Update(string userSoid, string userName, CommonLayer.Data.Model.Membership.University item)
		{
			var dbUniversity = GetUniversity(item.Soid);
			var fieldNames = new List<string>() { "Name", "AddrStreet", "AddrCity", "AddrState", "AddrZipCode", "Students", "Advisors" };
			foreach (var fieldName in fieldNames)
			{
				string data = Convert.ToString(item.GetValue(fieldName));
				try
				{
					dbUniversity.Update(userName, userSoid, fieldName, data);
				}
				catch (Exception ex)
				{
					new UpdateResult() { Changed = false, Display = ex.Message, FieldName = fieldName, Data = data, Soid = userSoid };
				}
			}
			SaveUniversity(dbUniversity);
			return GetUniversity(item.Soid);
		}

		public void SerializeCollection()
		{
			var mgr = new ServiceLayer.Membership.UniversityManager();
			mgr.SerializeCollection();
		}

		public void DeserializeCollection()
		{
			var mgr = new ServiceLayer.Membership.UniversityManager();
			mgr.DeserializeCollection();
		}

		public void Clear()
		{
			var mgr = new ServiceLayer.Membership.UniversityManager();
			mgr.Clear();
		}
	}
}
