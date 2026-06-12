using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using NCSF.Portal.CommonLayer.Core.Utility;
using NCSF.Portal.CommonLayer.Data.Model.Banquets;

namespace NCSF.Portal.BusinessLayer.Banquets
{
	public partial class BanquetAreaManager
	{
		public IEnumerable<BanquetArea> GetBanquetAreaList()
		{
			var mgr = new ServiceLayer.Banquets.BanquetAreaManager();
			return mgr.GetBanquetAreaList();
		}

		public long GetDocumentCount()
		{
			var mgr = new ServiceLayer.Banquets.BanquetAreaManager();
			return mgr.GetDocumentCount();
		}

		public List<BanquetArea> GetBanquetAreaList(int pageSize, int pageNumber)
		{
			if (pageSize == 0)
				return GetBanquetAreaList().ToList();
			var mgr = new ServiceLayer.Banquets.BanquetAreaManager();
			return mgr.GetBanquetAreaList(pageSize, pageNumber).ToList();
		}

		public IEnumerable<CommonLayer.Data.API.Banquets.BanquetArea> Search(CommonLayer.Data.Filter.Banquets.BanquetArea filter)
		{
			var mgr = new ServiceLayer.Banquets.BanquetAreaManager();
			return mgr.Search(filter);
		}

		public BanquetArea GetBanquetArea(string soid)
		{
			var mgr = new ServiceLayer.Banquets.BanquetAreaManager();
			return mgr.GetBanquetArea(soid);
		}

		public string SaveBanquetArea(BanquetArea banquetArea)
		{
			var mgr = new ServiceLayer.Banquets.BanquetAreaManager();
			return mgr.SaveBanquetArea(banquetArea);
		}

		public void DeleteBanquetArea(string soid)
		{
			var mgr = new ServiceLayer.Banquets.BanquetAreaManager();
			mgr.DeleteBanquetArea(soid);
		}

		public CommonLayer.Core.Utility.UpdateResult Update(string userName, string userSoid, string ip, string soid, string fieldName, string data)
		{
			var mgr = new ServiceLayer.Banquets.BanquetAreaManager();
			CommonLayer.Core.Serialization.Log.Access.Record(userName, userSoid, ip, "BanquetArea", soid, fieldName, data);
			return mgr.Update(userName, userSoid, soid, fieldName, data);
		}

		public List<UpdateResult> Update(string userSoid, string userName, CommonLayer.Core.Utility.BatchUpdateModel<CommonLayer.Data.Model.Banquets.BanquetArea> update)
		{
			var resultList = new List<UpdateResult>();
			var dbBanquetArea = GetBanquetArea(update.Item.Soid);
			var fieldNames = new List<string>() { "Area", "Venue", "AddrStreet", "AddrCity", "AddrState", "AddrZipCode", "Contact", "EmailAddress", "PhoneNumber", "Url", "Map", "Active", "Color" };
			foreach (var fieldName in fieldNames)
			{
				string data = Convert.ToString(update.Item.GetValue(fieldName));
				if (update.FieldUpdates.Count == 0 || update.FieldUpdates.Contains(fieldName))
				{
					try
					{
						resultList.Add(dbBanquetArea.Update(userName, userSoid, fieldName, data));
					}
					catch (Exception ex)
					{
						resultList.Add(new UpdateResult() { Changed = false, Display = ex.Message, FieldName = fieldName, Data = data, Soid = userSoid });
					}
				}
			}
			SaveBanquetArea(dbBanquetArea);
			return resultList;
		}

		public CommonLayer.Data.Model.Banquets.BanquetArea Update(string userSoid, string userName, CommonLayer.Data.Model.Banquets.BanquetArea item)
		{
			var dbBanquetArea = GetBanquetArea(item.Soid);
			var fieldNames = new List<string>() { "Area", "Venue", "AddrStreet", "AddrCity", "AddrState", "AddrZipCode", "Contact", "EmailAddress", "PhoneNumber", "Url", "Map", "Active", "Color" };
			foreach (var fieldName in fieldNames)
			{
				string data = Convert.ToString(item.GetValue(fieldName));
				try
				{
					dbBanquetArea.Update(userName, userSoid, fieldName, data);
				}
				catch (Exception ex)
				{
					new UpdateResult() { Changed = false, Display = ex.Message, FieldName = fieldName, Data = data, Soid = userSoid };
				}
			}
			SaveBanquetArea(dbBanquetArea);
			return GetBanquetArea(item.Soid);
		}

		public void SerializeCollection()
		{
			var mgr = new ServiceLayer.Banquets.BanquetAreaManager();
			mgr.SerializeCollection();
		}

		public void DeserializeCollection()
		{
			var mgr = new ServiceLayer.Banquets.BanquetAreaManager();
			mgr.DeserializeCollection();
		}

		public void Clear()
		{
			var mgr = new ServiceLayer.Banquets.BanquetAreaManager();
			mgr.Clear();
		}
	}
}
