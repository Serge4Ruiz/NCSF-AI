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
	public partial class Address : BaseObject
	{
		#region Variables

		#endregion

		#region Properties
		public string BusinessName { set; get; }
		public string Type { set; get; }
		public string Street { set; get; }
		public string Line2 { set; get; }
		public string City { set; get; }
		public string State { set; get; }
		public string ZipCode { set; get; }
		public bool Verified { set; get; }
		public bool Active { set; get; }
		public bool Primary { set; get; }
		public string Notes { set; get; }
		public string Error { set; get; }

		#endregion

		public Address()
			: base()
		{
		}

		public Address(CommonLayer.Data.Model.Membership.Address address, string userSoid, string userName) : base(address)
		{
			if (address == null)
				return;
			if (address.Soid.IsNullOrEmpty())
			{
				CreatedOn = DateTime.UtcNow;
				CreatedID = userSoid;
				CreatedBy = userName;
			}
			else
			{
				Id = new ObjectId(address.Soid);
				LastSavedOn = DateTime.UtcNow;
			}
			BusinessName = address.BusinessName;
			Type = address.Type;
			Street = address.Street;
			Line2 = address.Line2;
			City = address.City;
			State = address.State;
			ZipCode = address.ZipCode;
			Verified = address.Verified;
			Active = address.Active;
			Primary = address.Primary;
			Notes = address.Notes;
			Error = address.Error;

		}

		public CommonLayer.Data.Model.Membership.Address ToModel()
		{
			var address = new CommonLayer.Data.Model.Membership.Address();
			address.Soid = Id.ToString();
			foreach (var update in Updates)
				address.Updates.Add(update.ToModel());
			address.CreatedAt = CreatedAt;
			address.CreatedBy = CreatedBy;
			address.CreatedID = CreatedID;
			address.CreatedOn = CreatedOn;
			foreach (var update in Modifications)
				address.Modifications.Add(update.ToModel());
			address.BusinessName = BusinessName;
			address.Type = Type;
			address.Street = Street;
			address.Line2 = Line2;
			address.City = City;
			address.State = State;
			address.ZipCode = ZipCode;
			address.Verified = Verified;
			address.Active = Active;
			address.Primary = Primary;
			address.Notes = Notes;
			address.Error = Error;

			return address;
		}
	}
}
