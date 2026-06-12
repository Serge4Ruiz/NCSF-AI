using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using NCSF.Portal.CommonLayer.Core.Utility;
using NCSF.Portal.CommonLayer.Data.Model.Membership;

namespace NCSF.Portal.BusinessLayer.Membership
{
	public partial class CheckManager
	{
		public IEnumerable<Check> GetCheckList()
		{
			var mgr = new ServiceLayer.Membership.CheckManager();
			return mgr.GetCheckList();
		}

		public long GetDocumentCount()
		{
			var mgr = new ServiceLayer.Membership.CheckManager();
			return mgr.GetDocumentCount();
		}

		public List<Check> GetCheckList(int pageSize, int pageNumber)
		{
			if (pageSize == 0)
				return GetCheckList().ToList();
			var mgr = new ServiceLayer.Membership.CheckManager();
			return mgr.GetCheckList(pageSize, pageNumber).ToList();
		}

		public IEnumerable<CommonLayer.Data.API.Membership.Check> Search(CommonLayer.Data.Filter.Membership.Check filter)
		{
			var mgr = new ServiceLayer.Membership.CheckManager();
			return mgr.Search(filter);
		}

		public Check GetCheck(string soid)
		{
			var mgr = new ServiceLayer.Membership.CheckManager();
			return mgr.GetCheck(soid);
		}

		public string SaveCheck(Check check)
		{
			var mgr = new ServiceLayer.Membership.CheckManager();
			return mgr.SaveCheck(check);
		}

		public void DeleteCheck(string soid)
		{
			var mgr = new ServiceLayer.Membership.CheckManager();
			mgr.DeleteCheck(soid);
		}

		public CommonLayer.Core.Utility.UpdateResult Update(string userName, string userSoid, string ip, string soid, string fieldName, string data)
		{
			var mgr = new ServiceLayer.Membership.CheckManager();
			CommonLayer.Core.Serialization.Log.Access.Record(userName, userSoid, ip, "Check", soid, fieldName, data);
			return mgr.Update(userName, userSoid, soid, fieldName, data);
		}

		public List<UpdateResult> Update(string userSoid, string userName, CommonLayer.Core.Utility.BatchUpdateModel<CommonLayer.Data.Model.Membership.Check> update)
		{
			var resultList = new List<UpdateResult>();
			var dbCheck = GetCheck(update.Item.Soid);
			var fieldNames = new List<string>() { "StudentName", "StudentSoid", "YearInCollege", "Amount", "CheckNumber", "Recipient", "AddressSoid", "PrintedOn", "PrintedOnDate", "SentOn", "ReturnedOn", "Comments", "Cashed", "FileMakerProSoid", "Error" };
			foreach (var fieldName in fieldNames)
			{
				string data = Convert.ToString(update.Item.GetValue(fieldName));
				if (update.FieldUpdates.Count == 0 || update.FieldUpdates.Contains(fieldName))
				{
					try
					{
						resultList.Add(dbCheck.Update(userName, userSoid, fieldName, data));
					}
					catch (Exception ex)
					{
						resultList.Add(new UpdateResult() { Changed = false, Display = ex.Message, FieldName = fieldName, Data = data, Soid = userSoid });
					}
				}
			}
			SaveCheck(dbCheck);
			return resultList;
		}

		public CommonLayer.Data.Model.Membership.Check Update(string userSoid, string userName, CommonLayer.Data.Model.Membership.Check item)
		{
			var dbCheck = GetCheck(item.Soid);
			var fieldNames = new List<string>() { "StudentName", "StudentSoid", "YearInCollege", "Amount", "CheckNumber", "Recipient", "AddressSoid", "PrintedOn", "PrintedOnDate", "SentOn", "ReturnedOn", "Comments", "Cashed", "FileMakerProSoid", "Error" };
			foreach (var fieldName in fieldNames)
			{
				string data = Convert.ToString(item.GetValue(fieldName));
				try
				{
					dbCheck.Update(userName, userSoid, fieldName, data);
				}
				catch (Exception ex)
				{
					new UpdateResult() { Changed = false, Display = ex.Message, FieldName = fieldName, Data = data, Soid = userSoid };
				}
			}
			SaveCheck(dbCheck);
			return GetCheck(item.Soid);
		}

		public void SerializeCollection()
		{
			var mgr = new ServiceLayer.Membership.CheckManager();
			mgr.SerializeCollection();
		}

		public void DeserializeCollection()
		{
			var mgr = new ServiceLayer.Membership.CheckManager();
			mgr.DeserializeCollection();
		}

		public void Clear()
		{
			var mgr = new ServiceLayer.Membership.CheckManager();
			mgr.Clear();
		}
	}
}
