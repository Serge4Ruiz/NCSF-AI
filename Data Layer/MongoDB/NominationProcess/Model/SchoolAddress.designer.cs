using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using NCSF.Portal.CommonLayer.Core;
using NCSF.Portal.CommonLayer.Core.Utility;
using NCSF.Portal.CommonLayer.Core.Extensions;

namespace NCSF.Portal.DataLayer.MongoDB.NominationProcess.Model
{
	[BsonIgnoreExtraElements]
	public partial class SchoolAddress : BaseObject
	{
		#region Variables

		#endregion

		#region Properties
		public string Type { set; get; }
		public string Street { set; get; }
		public string Line2 { set; get; }
		public string City { set; get; }
		public string State { set; get; }
		public string Zip { set; get; }
		public string ZipCode { set; get; }
		public bool Active { set; get; }
		public bool Primary { set; get; }

		#endregion

		public SchoolAddress()
			: base()
		{
		}

		public SchoolAddress(CommonLayer.Data.Model.NominationProcess.SchoolAddress schoolAddress, string userSoid, string userName) : base(schoolAddress)
		{
			if (schoolAddress == null)
				return;
			if (schoolAddress.Soid.IsNullOrEmpty())
			{
				CreatedOn = DateTime.UtcNow;
				CreatedID = userSoid;
				CreatedBy = userName;
			}
			else
			{
				Id = new ObjectId(schoolAddress.Soid);
				LastSavedOn = DateTime.UtcNow;
			}
			Type = schoolAddress.Type;
			Street = schoolAddress.Street;
			Line2 = schoolAddress.Line2;
			City = schoolAddress.City;
			State = schoolAddress.State;
			Zip = schoolAddress.Zip;
			ZipCode = schoolAddress.ZipCode;
			Active = schoolAddress.Active;
			Primary = schoolAddress.Primary;

		}

		public CommonLayer.Data.Model.NominationProcess.SchoolAddress ToModel()
		{
			var schoolAddress = new CommonLayer.Data.Model.NominationProcess.SchoolAddress();
			schoolAddress.Soid = Id.ToString();
			foreach (var update in Updates)
				schoolAddress.Updates.Add(update.ToModel());
			schoolAddress.CreatedAt = CreatedAt;
			schoolAddress.CreatedBy = CreatedBy;
			schoolAddress.CreatedID = CreatedID;
			schoolAddress.CreatedOn = CreatedOn;
			foreach (var update in Modifications)
				schoolAddress.Modifications.Add(update.ToModel());
			schoolAddress.Type = Type;
			schoolAddress.Street = Street;
			schoolAddress.Line2 = Line2;
			schoolAddress.City = City;
			schoolAddress.State = State;
			schoolAddress.Zip = Zip;
			schoolAddress.ZipCode = ZipCode;
			schoolAddress.Active = Active;
			schoolAddress.Primary = Primary;

			return schoolAddress;
		}
	}
}
