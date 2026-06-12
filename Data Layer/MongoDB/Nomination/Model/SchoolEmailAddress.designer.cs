using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using NCSF.Portal.CommonLayer.Core;
using NCSF.Portal.CommonLayer.Core.Utility;
using NCSF.Portal.CommonLayer.Core.Extensions;

namespace NCSF.Portal.DataLayer.MongoDB.Nomination.Model
{
	[BsonIgnoreExtraElements]
	public partial class SchoolEmailAddress : BaseObject
	{
		#region Variables

		#endregion

		#region Properties
		public string Type { set; get; }
		public string Name { set; get; }
		public string Address { set; get; }
		public bool Active { set; get; }
		public bool Primary { set; get; }

		#endregion

		public SchoolEmailAddress()
			: base()
		{
		}

		public SchoolEmailAddress(CommonLayer.Data.Model.Nomination.SchoolEmailAddress schoolEmailAddress, string userSoid, string userName) : base(schoolEmailAddress)
		{
			if (schoolEmailAddress == null)
				return;
			if (schoolEmailAddress.Soid.IsNullOrEmpty())
			{
				CreatedOn = DateTime.UtcNow;
				CreatedID = userSoid;
				CreatedBy = userName;
			}
			else
			{
				Id = new ObjectId(schoolEmailAddress.Soid);
				LastSavedOn = DateTime.UtcNow;
			}
			Type = schoolEmailAddress.Type;
			Name = schoolEmailAddress.Name;
			Address = schoolEmailAddress.Address;
			Active = schoolEmailAddress.Active;
			Primary = schoolEmailAddress.Primary;

		}

		public CommonLayer.Data.Model.Nomination.SchoolEmailAddress ToModel()
		{
			var schoolEmailAddress = new CommonLayer.Data.Model.Nomination.SchoolEmailAddress();
			schoolEmailAddress.Soid = Id.ToString();
			foreach (var update in Updates)
				schoolEmailAddress.Updates.Add(update.ToModel());
			schoolEmailAddress.CreatedAt = CreatedAt;
			schoolEmailAddress.CreatedBy = CreatedBy;
			schoolEmailAddress.CreatedID = CreatedID;
			schoolEmailAddress.CreatedOn = CreatedOn;
			foreach (var update in Modifications)
				schoolEmailAddress.Modifications.Add(update.ToModel());
			schoolEmailAddress.Type = Type;
			schoolEmailAddress.Name = Name;
			schoolEmailAddress.Address = Address;
			schoolEmailAddress.Active = Active;
			schoolEmailAddress.Primary = Primary;

			return schoolEmailAddress;
		}
	}
}
