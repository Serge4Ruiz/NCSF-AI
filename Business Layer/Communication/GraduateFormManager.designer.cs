using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using NCSF.Portal.CommonLayer.Core.Utility;
using NCSF.Portal.CommonLayer.Data.Model.Communication;

namespace NCSF.Portal.BusinessLayer.Communication
{
	public partial class GraduateFormManager
	{
		public IEnumerable<GraduateForm> GetGraduateFormList()
		{
			var mgr = new ServiceLayer.Communication.GraduateFormManager();
			return mgr.GetGraduateFormList();
		}

		public long GetDocumentCount()
		{
			var mgr = new ServiceLayer.Communication.GraduateFormManager();
			return mgr.GetDocumentCount();
		}

		public List<GraduateForm> GetGraduateFormList(int pageSize, int pageNumber)
		{
			if (pageSize == 0)
				return GetGraduateFormList().ToList();
			var mgr = new ServiceLayer.Communication.GraduateFormManager();
			return mgr.GetGraduateFormList(pageSize, pageNumber).ToList();
		}

		public IEnumerable<CommonLayer.Data.API.Communication.GraduateForm> Search(CommonLayer.Data.Filter.Communication.GraduateForm filter)
		{
			var mgr = new ServiceLayer.Communication.GraduateFormManager();
			return mgr.Search(filter);
		}

		public GraduateForm GetGraduateForm(string soid)
		{
			var mgr = new ServiceLayer.Communication.GraduateFormManager();
			return mgr.GetGraduateForm(soid);
		}

		public string SaveGraduateForm(GraduateForm graduateForm)
		{
			var mgr = new ServiceLayer.Communication.GraduateFormManager();
			return mgr.SaveGraduateForm(graduateForm);
		}

		public void DeleteGraduateForm(string soid)
		{
			var mgr = new ServiceLayer.Communication.GraduateFormManager();
			mgr.DeleteGraduateForm(soid);
		}

		public CommonLayer.Core.Utility.UpdateResult Update(string userName, string userSoid, string ip, string soid, string fieldName, string data)
		{
			var mgr = new ServiceLayer.Communication.GraduateFormManager();
			CommonLayer.Core.Serialization.Log.Access.Record(userName, userSoid, ip, "GraduateForm", soid, fieldName, data);
			return mgr.Update(userName, userSoid, soid, fieldName, data);
		}

		public List<UpdateResult> Update(string userSoid, string userName, CommonLayer.Core.Utility.BatchUpdateModel<CommonLayer.Data.Model.Communication.GraduateForm> update)
		{
			var resultList = new List<UpdateResult>();
			var dbGraduateForm = GetGraduateForm(update.Item.Soid);
			var fieldNames = new List<string>() { "DocumentSoid", "MemberSoid", "MemberName", "AddressChecked", "AwardsHonors", "Plans", "PotentialAdvisor", "Newsletter", "Notes", "CompletedOn", "ReceivedOn" };
			foreach (var fieldName in fieldNames)
			{
				string data = Convert.ToString(update.Item.GetValue(fieldName));
				if (update.FieldUpdates.Count == 0 || update.FieldUpdates.Contains(fieldName))
				{
					try
					{
						resultList.Add(dbGraduateForm.Update(userName, userSoid, fieldName, data));
					}
					catch (Exception ex)
					{
						resultList.Add(new UpdateResult() { Changed = false, Display = ex.Message, FieldName = fieldName, Data = data, Soid = userSoid });
					}
				}
			}
			SaveGraduateForm(dbGraduateForm);
			return resultList;
		}

		public CommonLayer.Data.Model.Communication.GraduateForm Update(string userSoid, string userName, CommonLayer.Data.Model.Communication.GraduateForm item)
		{
			var dbGraduateForm = GetGraduateForm(item.Soid);
			var fieldNames = new List<string>() { "DocumentSoid", "MemberSoid", "MemberName", "AddressChecked", "AwardsHonors", "Plans", "PotentialAdvisor", "Newsletter", "Notes", "CompletedOn", "ReceivedOn" };
			foreach (var fieldName in fieldNames)
			{
				string data = Convert.ToString(item.GetValue(fieldName));
				try
				{
					dbGraduateForm.Update(userName, userSoid, fieldName, data);
				}
				catch (Exception ex)
				{
					new UpdateResult() { Changed = false, Display = ex.Message, FieldName = fieldName, Data = data, Soid = userSoid };
				}
			}
			SaveGraduateForm(dbGraduateForm);
			return GetGraduateForm(item.Soid);
		}

		public void SerializeCollection()
		{
			var mgr = new ServiceLayer.Communication.GraduateFormManager();
			mgr.SerializeCollection();
		}

		public void DeserializeCollection()
		{
			var mgr = new ServiceLayer.Communication.GraduateFormManager();
			mgr.DeserializeCollection();
		}

		public void Clear()
		{
			var mgr = new ServiceLayer.Communication.GraduateFormManager();
			mgr.Clear();
		}
	}
}
