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
	public partial class EmailAddress : BaseObject
	{
		#region Variables

		#endregion

		#region Properties
		public string Type { set; get; }
		public string Name { set; get; }
		public string Address { set; get; }
		public bool Active { set; get; }
		public bool Verified { set; get; }
		public bool Primary { set; get; }
		public string Notes { set; get; }
		public string Error { set; get; }

		#endregion

		public EmailAddress()
			: base()
		{
		}

		public EmailAddress(CommonLayer.Data.Model.Membership.EmailAddress emailAddress, string userSoid, string userName) : base(emailAddress)
		{
			if (emailAddress == null)
				return;
			if (emailAddress.Soid.IsNullOrEmpty())
			{
				CreatedOn = DateTime.UtcNow;
				CreatedID = userSoid;
				CreatedBy = userName;
			}
			else
			{
				Id = new ObjectId(emailAddress.Soid);
				LastSavedOn = DateTime.UtcNow;
			}
			Type = emailAddress.Type;
			Name = emailAddress.Name;
			Address = emailAddress.Address;
			Active = emailAddress.Active;
			Verified = emailAddress.Verified;
			Primary = emailAddress.Primary;
			Notes = emailAddress.Notes;
			Error = emailAddress.Error;

		}

		public CommonLayer.Data.Model.Membership.EmailAddress ToModel()
		{
			var emailAddress = new CommonLayer.Data.Model.Membership.EmailAddress();
			emailAddress.Soid = Id.ToString();
			foreach (var update in Updates)
				emailAddress.Updates.Add(update.ToModel());
			emailAddress.CreatedAt = CreatedAt;
			emailAddress.CreatedBy = CreatedBy;
			emailAddress.CreatedID = CreatedID;
			emailAddress.CreatedOn = CreatedOn;
			foreach (var update in Modifications)
				emailAddress.Modifications.Add(update.ToModel());
			emailAddress.Type = Type;
			emailAddress.Name = Name;
			emailAddress.Address = Address;
			emailAddress.Active = Active;
			emailAddress.Verified = Verified;
			emailAddress.Primary = Primary;
			emailAddress.Notes = Notes;
			emailAddress.Error = Error;

			return emailAddress;
		}
	}
}
