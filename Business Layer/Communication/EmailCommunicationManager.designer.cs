using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using NCSF.Portal.CommonLayer.Core.Utility;
using NCSF.Portal.CommonLayer.Data.Model.Communication;

namespace NCSF.Portal.BusinessLayer.Communication
{
	public partial class EmailCommunicationManager
	{
		public IEnumerable<EmailCommunication> GetEmailCommunicationList()
		{
			var mgr = new ServiceLayer.Communication.EmailCommunicationManager();
			return mgr.GetEmailCommunicationList();
		}

		public long GetDocumentCount()
		{
			var mgr = new ServiceLayer.Communication.EmailCommunicationManager();
			return mgr.GetDocumentCount();
		}

		public List<EmailCommunication> GetEmailCommunicationList(int pageSize, int pageNumber)
		{
			if (pageSize == 0)
				return GetEmailCommunicationList().ToList();
			var mgr = new ServiceLayer.Communication.EmailCommunicationManager();
			return mgr.GetEmailCommunicationList(pageSize, pageNumber).ToList();
		}

		public IEnumerable<CommonLayer.Data.API.Communication.EmailCommunication> Search(CommonLayer.Data.Filter.Communication.EmailCommunication filter)
		{
			var mgr = new ServiceLayer.Communication.EmailCommunicationManager();
			return mgr.Search(filter);
		}

		public EmailCommunication GetEmailCommunication(string soid)
		{
			var mgr = new ServiceLayer.Communication.EmailCommunicationManager();
			return mgr.GetEmailCommunication(soid);
		}

		public string SaveEmailCommunication(EmailCommunication emailCommunication)
		{
			var mgr = new ServiceLayer.Communication.EmailCommunicationManager();
			return mgr.SaveEmailCommunication(emailCommunication);
		}

		public void DeleteEmailCommunication(string soid)
		{
			var mgr = new ServiceLayer.Communication.EmailCommunicationManager();
			mgr.DeleteEmailCommunication(soid);
		}

		public CommonLayer.Core.Utility.UpdateResult Update(string userName, string userSoid, string ip, string soid, string fieldName, string data)
		{
			var mgr = new ServiceLayer.Communication.EmailCommunicationManager();
			CommonLayer.Core.Serialization.Log.Access.Record(userName, userSoid, ip, "EmailCommunication", soid, fieldName, data);
			return mgr.Update(userName, userSoid, soid, fieldName, data);
		}

		public List<UpdateResult> Update(string userSoid, string userName, CommonLayer.Core.Utility.BatchUpdateModel<CommonLayer.Data.Model.Communication.EmailCommunication> update)
		{
			var resultList = new List<UpdateResult>();
			var dbEmailCommunication = GetEmailCommunication(update.Item.Soid);
			var fieldNames = new List<string>() { "DocumentSoid", "Subject", "Body", "EmailedOn", "MailedOn", "ResponseDueOn", "Response" };
			foreach (var fieldName in fieldNames)
			{
				string data = Convert.ToString(update.Item.GetValue(fieldName));
				if (update.FieldUpdates.Count == 0 || update.FieldUpdates.Contains(fieldName))
				{
					try
					{
						resultList.Add(dbEmailCommunication.Update(userName, userSoid, fieldName, data));
					}
					catch (Exception ex)
					{
						resultList.Add(new UpdateResult() { Changed = false, Display = ex.Message, FieldName = fieldName, Data = data, Soid = userSoid });
					}
				}
			}
			SaveEmailCommunication(dbEmailCommunication);
			return resultList;
		}

		public CommonLayer.Data.Model.Communication.EmailCommunication Update(string userSoid, string userName, CommonLayer.Data.Model.Communication.EmailCommunication item)
		{
			var dbEmailCommunication = GetEmailCommunication(item.Soid);
			var fieldNames = new List<string>() { "DocumentSoid", "Subject", "Body", "EmailedOn", "MailedOn", "ResponseDueOn", "Response" };
			foreach (var fieldName in fieldNames)
			{
				string data = Convert.ToString(item.GetValue(fieldName));
				try
				{
					dbEmailCommunication.Update(userName, userSoid, fieldName, data);
				}
				catch (Exception ex)
				{
					new UpdateResult() { Changed = false, Display = ex.Message, FieldName = fieldName, Data = data, Soid = userSoid };
				}
			}
			SaveEmailCommunication(dbEmailCommunication);
			return GetEmailCommunication(item.Soid);
		}

		public void SerializeCollection()
		{
			var mgr = new ServiceLayer.Communication.EmailCommunicationManager();
			mgr.SerializeCollection();
		}

		public void DeserializeCollection()
		{
			var mgr = new ServiceLayer.Communication.EmailCommunicationManager();
			mgr.DeserializeCollection();
		}

		public void Clear()
		{
			var mgr = new ServiceLayer.Communication.EmailCommunicationManager();
			mgr.Clear();
		}
	}
}
