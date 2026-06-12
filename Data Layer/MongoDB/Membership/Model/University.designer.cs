using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using NCSF.Portal.CommonLayer.Core;
using NCSF.Portal.CommonLayer.Core.Utility;
using NCSF.Portal.CommonLayer.Core.Extensions;

namespace NCSF.Portal.DataLayer.MongoDB.Membership.Model
{
	[BsonIgnoreExtraElements]
	public partial class University : BaseDocument
	{
		#region Variables

		#endregion

		#region Properties
		public string Name { set; get; }
		public string AddrStreet { set; get; }
		public string AddrCity { set; get; }
		public string AddrState { set; get; }
		public string AddrZipCode { set; get; }
		public int Students { set; get; }
		public int Advisors { set; get; }

		#endregion

		public University()
			: base()
		{
		}

		public University(CommonLayer.Data.Model.Membership.University university, string userSoid, string userName) : base(university)
		{
			if (university == null)
				return;
			if (university.Soid.IsNullOrEmpty())
			{
				CreatedOn = DateTime.UtcNow;
				CreatedID = userSoid;
				CreatedBy = userName;
			}
			else
			{
				Id = new ObjectId(university.Soid);
				LastSavedOn = DateTime.UtcNow;
			}
			Name = university.Name;
			AddrStreet = university.AddrStreet;
			AddrCity = university.AddrCity;
			AddrState = university.AddrState;
			AddrZipCode = university.AddrZipCode;
			Students = university.Students;
			Advisors = university.Advisors;

		}

		public CommonLayer.Data.Model.Membership.University ToModel()
		{
			var university = new CommonLayer.Data.Model.Membership.University();
			university.Soid = Id.ToString();
			foreach (var update in Updates)
				university.Updates.Add(update.ToModel());
			university.CreatedAt = CreatedAt;
			university.CreatedBy = CreatedBy;
			university.CreatedID = CreatedID;
			university.CreatedOn = CreatedOn;
			foreach (var update in Modifications)
				university.Modifications.Add(update.ToModel());
			university.Name = Name;
			university.AddrStreet = AddrStreet;
			university.AddrCity = AddrCity;
			university.AddrState = AddrState;
			university.AddrZipCode = AddrZipCode;
			university.Students = Students;
			university.Advisors = Advisors;

			return university;
		}
	}
}
