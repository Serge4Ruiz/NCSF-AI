using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using NCSF.Portal.CommonLayer.Core.Utility;
using NCSF.Portal.CommonLayer.Data.Model.Communication;

namespace NCSF.Portal.BusinessLayer.Communication
{
	public partial class TranscriptFormManager
	{
		public IEnumerable<TranscriptForm> GetTranscriptFormList()
		{
			var mgr = new ServiceLayer.Communication.TranscriptFormManager();
			return mgr.GetTranscriptFormList();
		}

		public long GetDocumentCount()
		{
			var mgr = new ServiceLayer.Communication.TranscriptFormManager();
			return mgr.GetDocumentCount();
		}

		public List<TranscriptForm> GetTranscriptFormList(int pageSize, int pageNumber)
		{
			if (pageSize == 0)
				return GetTranscriptFormList().ToList();
			var mgr = new ServiceLayer.Communication.TranscriptFormManager();
			return mgr.GetTranscriptFormList(pageSize, pageNumber).ToList();
		}

		public IEnumerable<CommonLayer.Data.API.Communication.TranscriptForm> Search(CommonLayer.Data.Filter.Communication.TranscriptForm filter)
		{
			var mgr = new ServiceLayer.Communication.TranscriptFormManager();
			return mgr.Search(filter);
		}

		public TranscriptForm GetTranscriptForm(string soid)
		{
			var mgr = new ServiceLayer.Communication.TranscriptFormManager();
			return mgr.GetTranscriptForm(soid);
		}

		public string SaveTranscriptForm(TranscriptForm transcriptForm)
		{
			var mgr = new ServiceLayer.Communication.TranscriptFormManager();
			return mgr.SaveTranscriptForm(transcriptForm);
		}

		public void DeleteTranscriptForm(string soid)
		{
			var mgr = new ServiceLayer.Communication.TranscriptFormManager();
			mgr.DeleteTranscriptForm(soid);
		}

		public CommonLayer.Core.Utility.UpdateResult Update(string userName, string userSoid, string ip, string soid, string fieldName, string data)
		{
			var mgr = new ServiceLayer.Communication.TranscriptFormManager();
			CommonLayer.Core.Serialization.Log.Access.Record(userName, userSoid, ip, "TranscriptForm", soid, fieldName, data);
			return mgr.Update(userName, userSoid, soid, fieldName, data);
		}

		public List<UpdateResult> Update(string userSoid, string userName, CommonLayer.Core.Utility.BatchUpdateModel<CommonLayer.Data.Model.Communication.TranscriptForm> update)
		{
			var resultList = new List<UpdateResult>();
			var dbTranscriptForm = GetTranscriptForm(update.Item.Soid);
			var fieldNames = new List<string>() { "DocumentSoid", "MemberSoid", "MemberName", "GPA", "SentOn", "Notes" };
			foreach (var fieldName in fieldNames)
			{
				string data = Convert.ToString(update.Item.GetValue(fieldName));
				if (update.FieldUpdates.Count == 0 || update.FieldUpdates.Contains(fieldName))
				{
					try
					{
						resultList.Add(dbTranscriptForm.Update(userName, userSoid, fieldName, data));
					}
					catch (Exception ex)
					{
						resultList.Add(new UpdateResult() { Changed = false, Display = ex.Message, FieldName = fieldName, Data = data, Soid = userSoid });
					}
				}
			}
			SaveTranscriptForm(dbTranscriptForm);
			return resultList;
		}

		public CommonLayer.Data.Model.Communication.TranscriptForm Update(string userSoid, string userName, CommonLayer.Data.Model.Communication.TranscriptForm item)
		{
			var dbTranscriptForm = GetTranscriptForm(item.Soid);
			var fieldNames = new List<string>() { "DocumentSoid", "MemberSoid", "MemberName", "GPA", "SentOn", "Notes" };
			foreach (var fieldName in fieldNames)
			{
				string data = Convert.ToString(item.GetValue(fieldName));
				try
				{
					dbTranscriptForm.Update(userName, userSoid, fieldName, data);
				}
				catch (Exception ex)
				{
					new UpdateResult() { Changed = false, Display = ex.Message, FieldName = fieldName, Data = data, Soid = userSoid };
				}
			}
			SaveTranscriptForm(dbTranscriptForm);
			return GetTranscriptForm(item.Soid);
		}

		public void SerializeCollection()
		{
			var mgr = new ServiceLayer.Communication.TranscriptFormManager();
			mgr.SerializeCollection();
		}

		public void DeserializeCollection()
		{
			var mgr = new ServiceLayer.Communication.TranscriptFormManager();
			mgr.DeserializeCollection();
		}

		public void Clear()
		{
			var mgr = new ServiceLayer.Communication.TranscriptFormManager();
			mgr.Clear();
		}
	}
}
