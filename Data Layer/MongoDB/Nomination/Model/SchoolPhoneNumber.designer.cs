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
	public partial class SchoolPhoneNumber : BaseObject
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

		public SchoolPhoneNumber()
			: base()
		{
		}

		public SchoolPhoneNumber(CommonLayer.Data.Model.Nomination.SchoolPhoneNumber schoolPhoneNumber, string userSoid, string userName) : base(schoolPhoneNumber)
		{
			if (schoolPhoneNumber == null)
				return;
			if (schoolPhoneNumber.Soid.IsNullOrEmpty())
			{
				CreatedOn = DateTime.UtcNow;
				CreatedID = userSoid;
				CreatedBy = userName;
			}
			else
			{
				Id = new ObjectId(schoolPhoneNumber.Soid);
				LastSavedOn = DateTime.UtcNow;
			}
			Type = schoolPhoneNumber.Type;
			Name = schoolPhoneNumber.Name;
			Number = schoolPhoneNumber.Number;
			Extension = schoolPhoneNumber.Extension;
			Active = schoolPhoneNumber.Active;
			Primary = schoolPhoneNumber.Primary;

		}

		public CommonLayer.Data.Model.Nomination.SchoolPhoneNumber ToModel()
		{
			var schoolPhoneNumber = new CommonLayer.Data.Model.Nomination.SchoolPhoneNumber();
			schoolPhoneNumber.Soid = Id.ToString();
			foreach (var update in Updates)
				schoolPhoneNumber.Updates.Add(update.ToModel());
			schoolPhoneNumber.CreatedAt = CreatedAt;
			schoolPhoneNumber.CreatedBy = CreatedBy;
			schoolPhoneNumber.CreatedID = CreatedID;
			schoolPhoneNumber.CreatedOn = CreatedOn;
			foreach (var update in Modifications)
				schoolPhoneNumber.Modifications.Add(update.ToModel());
			schoolPhoneNumber.Type = Type;
			schoolPhoneNumber.Name = Name;
			schoolPhoneNumber.Number = Number;
			schoolPhoneNumber.Extension = Extension;
			schoolPhoneNumber.Active = Active;
			schoolPhoneNumber.Primary = Primary;

			return schoolPhoneNumber;
		}
	}
}
