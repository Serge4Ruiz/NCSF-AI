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
	public partial class PhoneNumber : BaseObject
	{
		#region Variables

		#endregion

		#region Properties
		public string Type { set; get; }
		public string Name { set; get; }
		public string Number { set; get; }
		public string Extension { set; get; }
		public bool Active { set; get; }
		public bool Primary { set; get; }

		#endregion

		public PhoneNumber()
			: base()
		{
		}

		public PhoneNumber(CommonLayer.Data.Model.NominationProcess.PhoneNumber phoneNumber, string userSoid, string userName) : base(phoneNumber)
		{
			if (phoneNumber == null)
				return;
			if (phoneNumber.Soid.IsNullOrEmpty())
			{
				CreatedOn = DateTime.UtcNow;
				CreatedID = userSoid;
				CreatedBy = userName;
			}
			else
			{
				Id = new ObjectId(phoneNumber.Soid);
				LastSavedOn = DateTime.UtcNow;
			}
			Type = phoneNumber.Type;
			Name = phoneNumber.Name;
			Number = phoneNumber.Number;
			Extension = phoneNumber.Extension;
			Active = phoneNumber.Active;
			Primary = phoneNumber.Primary;

		}

		public CommonLayer.Data.Model.NominationProcess.PhoneNumber ToModel()
		{
			var phoneNumber = new CommonLayer.Data.Model.NominationProcess.PhoneNumber();
			phoneNumber.Soid = Id.ToString();
			foreach (var update in Updates)
				phoneNumber.Updates.Add(update.ToModel());
			phoneNumber.CreatedAt = CreatedAt;
			phoneNumber.CreatedBy = CreatedBy;
			phoneNumber.CreatedID = CreatedID;
			phoneNumber.CreatedOn = CreatedOn;
			foreach (var update in Modifications)
				phoneNumber.Modifications.Add(update.ToModel());
			phoneNumber.Type = Type;
			phoneNumber.Name = Name;
			phoneNumber.Number = Number;
			phoneNumber.Extension = Extension;
			phoneNumber.Active = Active;
			phoneNumber.Primary = Primary;

			return phoneNumber;
		}
	}
}
