using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using NCSF.Portal.CommonLayer.Core.Utility;
using NCSF.Portal.CommonLayer.Data.Model.Communication;

namespace NCSF.Portal.BusinessLayer.Communication
{
	public partial class DocumentTypeManager
	{
		public IEnumerable<DocumentType> GetDocumentTypeList()
		{
			var mgr = new ServiceLayer.Communication.DocumentTypeManager();
			return mgr.GetDocumentTypeList();
		}

		public long GetDocumentCount()
		{
			var mgr = new ServiceLayer.Communication.DocumentTypeManager();
			return mgr.GetDocumentCount();
		}

		public List<DocumentType> GetDocumentTypeList(int pageSize, int pageNumber)
		{
			if (pageSize == 0)
				return GetDocumentTypeList().ToList();
			var mgr = new ServiceLayer.Communication.DocumentTypeManager();
			return mgr.GetDocumentTypeList(pageSize, pageNumber).ToList();
		}

		public IEnumerable<CommonLayer.Data.API.Communication.DocumentType> Search(CommonLayer.Data.Filter.Communication.DocumentType filter)
		{
			var mgr = new ServiceLayer.Communication.DocumentTypeManager();
			return mgr.Search(filter);
		}

		public DocumentType GetDocumentType(string soid)
		{
			var mgr = new ServiceLayer.Communication.DocumentTypeManager();
			return mgr.GetDocumentType(soid);
		}

		public string SaveDocumentType(DocumentType documentType)
		{
			var mgr = new ServiceLayer.Communication.DocumentTypeManager();
			return mgr.SaveDocumentType(documentType);
		}

		public void DeleteDocumentType(string soid)
		{
			var mgr = new ServiceLayer.Communication.DocumentTypeManager();
			mgr.DeleteDocumentType(soid);
		}

		public CommonLayer.Core.Utility.UpdateResult Update(string userName, string userSoid, string ip, string soid, string fieldName, string data)
		{
			var mgr = new ServiceLayer.Communication.DocumentTypeManager();
			CommonLayer.Core.Serialization.Log.Access.Record(userName, userSoid, ip, "DocumentType", soid, fieldName, data);
			return mgr.Update(userName, userSoid, soid, fieldName, data);
		}

		public List<UpdateResult> Update(string userSoid, string userName, CommonLayer.Core.Utility.BatchUpdateModel<CommonLayer.Data.Model.Communication.DocumentType> update)
		{
			var resultList = new List<UpdateResult>();
			var dbDocumentType = GetDocumentType(update.Item.Soid);
			var fieldNames = new List<string>() { "Category", "DocumentName", "FileName", "Description", "Url", "FromCode", "ForStudent", "ForAdvisor", "ForTrustee", "ForGraduates", "Content", "ResponseControl" };
			foreach (var fieldName in fieldNames)
			{
				string data = Convert.ToString(update.Item.GetValue(fieldName));
				if (update.FieldUpdates.Count == 0 || update.FieldUpdates.Contains(fieldName))
				{
					try
					{
						resultList.Add(dbDocumentType.Update(userName, userSoid, fieldName, data));
					}
					catch (Exception ex)
					{
						resultList.Add(new UpdateResult() { Changed = false, Display = ex.Message, FieldName = fieldName, Data = data, Soid = userSoid });
					}
				}
			}
			SaveDocumentType(dbDocumentType);
			return resultList;
		}

		public CommonLayer.Data.Model.Communication.DocumentType Update(string userSoid, string userName, CommonLayer.Data.Model.Communication.DocumentType item)
		{
			var dbDocumentType = GetDocumentType(item.Soid);
			var fieldNames = new List<string>() { "Category", "DocumentName", "FileName", "Description", "Url", "FromCode", "ForStudent", "ForAdvisor", "ForTrustee", "ForGraduates", "Content", "ResponseControl" };
			foreach (var fieldName in fieldNames)
			{
				string data = Convert.ToString(item.GetValue(fieldName));
				try
				{
					dbDocumentType.Update(userName, userSoid, fieldName, data);
				}
				catch (Exception ex)
				{
					new UpdateResult() { Changed = false, Display = ex.Message, FieldName = fieldName, Data = data, Soid = userSoid };
				}
			}
			SaveDocumentType(dbDocumentType);
			return GetDocumentType(item.Soid);
		}

		public void SerializeCollection()
		{
			var mgr = new ServiceLayer.Communication.DocumentTypeManager();
			mgr.SerializeCollection();
		}

		public void DeserializeCollection()
		{
			var mgr = new ServiceLayer.Communication.DocumentTypeManager();
			mgr.DeserializeCollection();
		}

		public void Clear()
		{
			var mgr = new ServiceLayer.Communication.DocumentTypeManager();
			mgr.Clear();
		}
	}
}
