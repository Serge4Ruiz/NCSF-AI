using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using NCSF.Portal.CommonLayer.Core.Utility;
using NCSF.Portal.CommonLayer.Data.Model.Nomination;

namespace NCSF.Portal.BusinessLayer.Nomination
{
	public partial class ApplicationFieldManager
	{
		public IEnumerable<ApplicationField> GetApplicationFieldList()
		{
			var mgr = new ServiceLayer.Nomination.ApplicationFieldManager();
			return mgr.GetApplicationFieldList();
		}

		public long GetDocumentCount()
		{
			var mgr = new ServiceLayer.Nomination.ApplicationFieldManager();
			return mgr.GetDocumentCount();
		}

		public List<ApplicationField> GetApplicationFieldList(int pageSize, int pageNumber)
		{
			if (pageSize == 0)
				return GetApplicationFieldList().ToList();
			var mgr = new ServiceLayer.Nomination.ApplicationFieldManager();
			return mgr.GetApplicationFieldList(pageSize, pageNumber).ToList();
		}

		public IEnumerable<CommonLayer.Data.API.Nomination.ApplicationField> Search(CommonLayer.Data.Filter.Nomination.ApplicationField filter)
		{
			var mgr = new ServiceLayer.Nomination.ApplicationFieldManager();
			return mgr.Search(filter);
		}

		public ApplicationField GetApplicationField(string soid)
		{
			var mgr = new ServiceLayer.Nomination.ApplicationFieldManager();
			return mgr.GetApplicationField(soid);
		}

		public string SaveApplicationField(ApplicationField applicationField)
		{
			var mgr = new ServiceLayer.Nomination.ApplicationFieldManager();
			return mgr.SaveApplicationField(applicationField);
		}

		public void DeleteApplicationField(string soid)
		{
			var mgr = new ServiceLayer.Nomination.ApplicationFieldManager();
			mgr.DeleteApplicationField(soid);
		}

		public CommonLayer.Core.Utility.UpdateResult Update(string userName, string userSoid, string ip, string soid, string fieldName, string data)
		{
			var mgr = new ServiceLayer.Nomination.ApplicationFieldManager();
			CommonLayer.Core.Serialization.Log.Access.Record(userName, userSoid, ip, "ApplicationField", soid, fieldName, data);
			return mgr.Update(userName, userSoid, soid, fieldName, data);
		}

		public List<UpdateResult> Update(string userSoid, string userName, CommonLayer.Core.Utility.BatchUpdateModel<CommonLayer.Data.Model.Nomination.ApplicationField> update)
		{
			var resultList = new List<UpdateResult>();
			var dbApplicationField = GetApplicationField(update.Item.Soid);
			var fieldNames = new List<string>() { "Section", "Order", "Name", "DataType", "Size", "Width", "AllowNull", "Mandatory", "Label", "InputType", "Parameters", "ConditionalOn", "Visible", "Admin", "Category1", "Category2", "StudentInfo", "Validation", "Instructions" };
			foreach (var fieldName in fieldNames)
			{
				string data = Convert.ToString(update.Item.GetValue(fieldName));
				if (update.FieldUpdates.Count == 0 || update.FieldUpdates.Contains(fieldName))
				{
					try
					{
						resultList.Add(dbApplicationField.Update(userName, userSoid, fieldName, data));
					}
					catch (Exception ex)
					{
						resultList.Add(new UpdateResult() { Changed = false, Display = ex.Message, FieldName = fieldName, Data = data, Soid = userSoid });
					}
				}
			}
			SaveApplicationField(dbApplicationField);
			return resultList;
		}

		public CommonLayer.Data.Model.Nomination.ApplicationField Update(string userSoid, string userName, CommonLayer.Data.Model.Nomination.ApplicationField item)
		{
			var dbApplicationField = GetApplicationField(item.Soid);
			var fieldNames = new List<string>() { "Section", "Order", "Name", "DataType", "Size", "Width", "AllowNull", "Mandatory", "Label", "InputType", "Parameters", "ConditionalOn", "Visible", "Admin", "Category1", "Category2", "StudentInfo", "Validation", "Instructions" };
			foreach (var fieldName in fieldNames)
			{
				string data = Convert.ToString(item.GetValue(fieldName));
				try
				{
					dbApplicationField.Update(userName, userSoid, fieldName, data);
				}
				catch (Exception ex)
				{
					new UpdateResult() { Changed = false, Display = ex.Message, FieldName = fieldName, Data = data, Soid = userSoid };
				}
			}
			SaveApplicationField(dbApplicationField);
			return GetApplicationField(item.Soid);
		}

		public void SerializeCollection()
		{
			var mgr = new ServiceLayer.Nomination.ApplicationFieldManager();
			mgr.SerializeCollection();
		}

		public void DeserializeCollection()
		{
			var mgr = new ServiceLayer.Nomination.ApplicationFieldManager();
			mgr.DeserializeCollection();
		}

		public void Clear()
		{
			var mgr = new ServiceLayer.Nomination.ApplicationFieldManager();
			mgr.Clear();
		}
	}
}
