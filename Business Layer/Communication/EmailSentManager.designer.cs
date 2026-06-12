using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using NCSF.Portal.CommonLayer.Core.Utility;
using NCSF.Portal.CommonLayer.Data.Model.Communication;

namespace NCSF.Portal.BusinessLayer.Communication
{
	public partial class EmailSentManager
	{
		public IEnumerable<EmailSent> GetEmailSentList()
		{
			var mgr = new ServiceLayer.Communication.EmailSentManager();
			return mgr.GetEmailSentList();
		}

		public long GetDocumentCount()
		{
			var mgr = new ServiceLayer.Communication.EmailSentManager();
			return mgr.GetDocumentCount();
		}

		public List<EmailSent> GetEmailSentList(int pageSize, int pageNumber)
		{
			if (pageSize == 0)
				return GetEmailSentList().ToList();
			var mgr = new ServiceLayer.Communication.EmailSentManager();
			return mgr.GetEmailSentList(pageSize, pageNumber).ToList();
		}

		public IEnumerable<CommonLayer.Data.API.Communication.EmailSent> Search(CommonLayer.Data.Filter.Communication.EmailSent filter)
		{
			var mgr = new ServiceLayer.Communication.EmailSentManager();
			return mgr.Search(filter);
		}

		public EmailSent GetEmailSent(string soid)
		{
			var mgr = new ServiceLayer.Communication.EmailSentManager();
			return mgr.GetEmailSent(soid);
		}

		public string SaveEmailSent(EmailSent emailSent)
		{
			var mgr = new ServiceLayer.Communication.EmailSentManager();
			return mgr.SaveEmailSent(emailSent);
		}

		public void DeleteEmailSent(string soid)
		{
			var mgr = new ServiceLayer.Communication.EmailSentManager();
			mgr.DeleteEmailSent(soid);
		}

		public CommonLayer.Core.Utility.UpdateResult Update(string userName, string userSoid, string ip, string soid, string fieldName, string data)
		{
			var mgr = new ServiceLayer.Communication.EmailSentManager();
			CommonLayer.Core.Serialization.Log.Access.Record(userName, userSoid, ip, "EmailSent", soid, fieldName, data);
			return mgr.Update(userName, userSoid, soid, fieldName, data);
		}

		public List<UpdateResult> Update(string userSoid, string userName, CommonLayer.Core.Utility.BatchUpdateModel<CommonLayer.Data.Model.Communication.EmailSent> update)
		{
			var resultList = new List<UpdateResult>();
			var dbEmailSent = GetEmailSent(update.Item.Soid);
			var fieldNames = new List<string>() { "To", "From", "MemberName", "MemberSoid", "Subject", "Body", "SentOn", "Sent", "Receipt", "Error", "Handled", "RelatedSoid" };
			foreach (var fieldName in fieldNames)
			{
				string data = Convert.ToString(update.Item.GetValue(fieldName));
				if (update.FieldUpdates.Count == 0 || update.FieldUpdates.Contains(fieldName))
				{
					try
					{
						resultList.Add(dbEmailSent.Update(userName, userSoid, fieldName, data));
					}
					catch (Exception ex)
					{
						resultList.Add(new UpdateResult() { Changed = false, Display = ex.Message, FieldName = fieldName, Data = data, Soid = userSoid });
					}
				}
			}
			SaveEmailSent(dbEmailSent);
			return resultList;
		}

		public CommonLayer.Data.Model.Communication.EmailSent Update(string userSoid, string userName, CommonLayer.Data.Model.Communication.EmailSent item)
		{
			var dbEmailSent = GetEmailSent(item.Soid);
			var fieldNames = new List<string>() { "To", "From", "MemberName", "MemberSoid", "Subject", "Body", "SentOn", "Sent", "Receipt", "Error", "Handled", "RelatedSoid" };
			foreach (var fieldName in fieldNames)
			{
				string data = Convert.ToString(item.GetValue(fieldName));
				try
				{
					dbEmailSent.Update(userName, userSoid, fieldName, data);
				}
				catch (Exception ex)
				{
					new UpdateResult() { Changed = false, Display = ex.Message, FieldName = fieldName, Data = data, Soid = userSoid };
				}
			}
			SaveEmailSent(dbEmailSent);
			return GetEmailSent(item.Soid);
		}

		public void SerializeCollection()
		{
			var mgr = new ServiceLayer.Communication.EmailSentManager();
			mgr.SerializeCollection();
		}

		public void DeserializeCollection()
		{
			var mgr = new ServiceLayer.Communication.EmailSentManager();
			mgr.DeserializeCollection();
		}

		public void Clear()
		{
			var mgr = new ServiceLayer.Communication.EmailSentManager();
			mgr.Clear();
		}
	}
}
