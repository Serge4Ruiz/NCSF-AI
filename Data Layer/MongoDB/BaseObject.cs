using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using NCSF.Portal.CommonLayer.Core.Utility;

namespace NCSF.Portal.DataLayer.MongoDB
{
	public class BaseObject
	{
		[BsonId]
		public ObjectId Id { internal set; get; }
		public int SqlId { set; get; }
		public List<UpdateResult> Updates { set; get; }
		public DateTime CreatedOn { set; get; }
		public string CreatedID { set; get; }
		public string CreatedBy { set; get; }
		public string CreatedAt { set; get; }
		public DateTime LastSavedOn { set; get; }
		public List<UpdateResult> Modifications { set; get; }

		public BaseObject()
		{
			Id = ObjectId.GenerateNewId(DateTime.UtcNow);
			Updates = new List<UpdateResult>();
			Modifications = new List<UpdateResult>();
		}

		protected BaseObject(CommonLayer.Data.Model.Model model) : this()
		{
			SqlId = model.SqlId;
			foreach (var updateResult in model.Updates)
				Updates.Add(new UpdateResult(updateResult));
			CreatedOn = model.CreatedOn;
			CreatedID = model.CreatedID;
			CreatedBy = model.CreatedBy;
			CreatedAt = model.CreatedAt;
			LastSavedOn = model.LastSavedOn;
			foreach (var updateResult in model.Modifications)
				Modifications.Add(new UpdateResult(updateResult));
		}

		public void CreateId()
		{
			Id = ObjectId.GenerateNewId();
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="soid"></param>
		/// <exception cref="Exception"></exception>
		public void ResetId(string soid)
		{
			ObjectId oid = new ObjectId();
			if (ObjectId.TryParse(soid, out oid))
			{
				if (oid == ObjectId.Empty)
					throw new Exception("Empty Id");
				Id = oid;
			}
			else
				throw new Exception("Invalid Id");
		}
	}
}
