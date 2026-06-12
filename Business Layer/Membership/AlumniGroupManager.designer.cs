using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using NCSF.Portal.CommonLayer.Core.Utility;
using NCSF.Portal.CommonLayer.Data.Model.Membership;

namespace NCSF.Portal.BusinessLayer.Membership
{
	public partial class AlumniGroupManager
	{
		public IEnumerable<AlumniGroup> GetAlumniGroupList()
		{
			var mgr = new ServiceLayer.Membership.AlumniGroupManager();
			return mgr.GetAlumniGroupList();
		}

		public long GetDocumentCount()
		{
			var mgr = new ServiceLayer.Membership.AlumniGroupManager();
			return mgr.GetDocumentCount();
		}

		public List<AlumniGroup> GetAlumniGroupList(int pageSize, int pageNumber)
		{
			if (pageSize == 0)
				return GetAlumniGroupList().ToList();
			var mgr = new ServiceLayer.Membership.AlumniGroupManager();
			return mgr.GetAlumniGroupList(pageSize, pageNumber).ToList();
		}

		public IEnumerable<CommonLayer.Data.API.Membership.AlumniGroup> Search(CommonLayer.Data.Filter.Membership.AlumniGroup filter)
		{
			var mgr = new ServiceLayer.Membership.AlumniGroupManager();
			return mgr.Search(filter);
		}

		public AlumniGroup GetAlumniGroup(string soid)
		{
			var mgr = new ServiceLayer.Membership.AlumniGroupManager();
			return mgr.GetAlumniGroup(soid);
		}

		public string SaveAlumniGroup(AlumniGroup alumniGroup)
		{
			var mgr = new ServiceLayer.Membership.AlumniGroupManager();
			return mgr.SaveAlumniGroup(alumniGroup);
		}

		public void DeleteAlumniGroup(string soid)
		{
			var mgr = new ServiceLayer.Membership.AlumniGroupManager();
			mgr.DeleteAlumniGroup(soid);
		}

		public CommonLayer.Core.Utility.UpdateResult Update(string userName, string userSoid, string ip, string soid, string fieldName, string data)
		{
			var mgr = new ServiceLayer.Membership.AlumniGroupManager();
			CommonLayer.Core.Serialization.Log.Access.Record(userName, userSoid, ip, "AlumniGroup", soid, fieldName, data);
			return mgr.Update(userName, userSoid, soid, fieldName, data);
		}

		public List<UpdateResult> Update(string userSoid, string userName, CommonLayer.Core.Utility.BatchUpdateModel<CommonLayer.Data.Model.Membership.AlumniGroup> update)
		{
			var resultList = new List<UpdateResult>();
			var dbAlumniGroup = GetAlumniGroup(update.Item.Soid);
			var fieldNames = new List<string>() { "Year", "Order", "GroupName", "CheckCount", "CheckAmount" };
			foreach (var fieldName in fieldNames)
			{
				string data = Convert.ToString(update.Item.GetValue(fieldName));
				if (update.FieldUpdates.Count == 0 || update.FieldUpdates.Contains(fieldName))
				{
					try
					{
						resultList.Add(dbAlumniGroup.Update(userName, userSoid, fieldName, data));
					}
					catch (Exception ex)
					{
						resultList.Add(new UpdateResult() { Changed = false, Display = ex.Message, FieldName = fieldName, Data = data, Soid = userSoid });
					}
				}
			}
			SaveAlumniGroup(dbAlumniGroup);
			return resultList;
		}

		public CommonLayer.Data.Model.Membership.AlumniGroup Update(string userSoid, string userName, CommonLayer.Data.Model.Membership.AlumniGroup item)
		{
			var dbAlumniGroup = GetAlumniGroup(item.Soid);
			var fieldNames = new List<string>() { "Year", "Order", "GroupName", "CheckCount", "CheckAmount" };
			foreach (var fieldName in fieldNames)
			{
				string data = Convert.ToString(item.GetValue(fieldName));
				try
				{
					dbAlumniGroup.Update(userName, userSoid, fieldName, data);
				}
				catch (Exception ex)
				{
					new UpdateResult() { Changed = false, Display = ex.Message, FieldName = fieldName, Data = data, Soid = userSoid };
				}
			}
			SaveAlumniGroup(dbAlumniGroup);
			return GetAlumniGroup(item.Soid);
		}

		public void SerializeCollection()
		{
			var mgr = new ServiceLayer.Membership.AlumniGroupManager();
			mgr.SerializeCollection();
		}

		public void DeserializeCollection()
		{
			var mgr = new ServiceLayer.Membership.AlumniGroupManager();
			mgr.DeserializeCollection();
		}

		public void Clear()
		{
			var mgr = new ServiceLayer.Membership.AlumniGroupManager();
			mgr.Clear();
		}
	}
}
