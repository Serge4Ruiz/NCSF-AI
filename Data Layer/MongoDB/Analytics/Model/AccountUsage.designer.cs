using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using NCSF.Portal.CommonLayer.Core;
using NCSF.Portal.CommonLayer.Core.Utility;
using NCSF.Portal.CommonLayer.Core.Extensions;

namespace NCSF.Portal.DataLayer.MongoDB.Analytics.Model
{
	[BsonIgnoreExtraElements]
	public partial class AccountUsage : BaseDocument
	{
		#region Variables

		#endregion

		#region Properties
		public string MemberName { set; get; }
		public string MemberSoid { set; get; }
		public DateTime CalledOn { set; get; }
		public string URL { set; get; }

		#endregion

		public AccountUsage()
			: base()
		{
		}

		public AccountUsage(CommonLayer.Data.Model.Analytics.AccountUsage accountUsage, string userSoid, string userName) : base(accountUsage)
		{
			if (accountUsage == null)
				return;
			if (accountUsage.Soid.IsNullOrEmpty())
			{
				CreatedOn = DateTime.UtcNow;
				CreatedID = userSoid;
				CreatedBy = userName;
			}
			else
			{
				Id = new ObjectId(accountUsage.Soid);
				LastSavedOn = DateTime.UtcNow;
			}
			MemberName = accountUsage.MemberName;
			MemberSoid = accountUsage.MemberSoid;
			CalledOn = accountUsage.CalledOn;
			URL = accountUsage.URL;

		}

		public CommonLayer.Data.Model.Analytics.AccountUsage ToModel()
		{
			var accountUsage = new CommonLayer.Data.Model.Analytics.AccountUsage();
			accountUsage.Soid = Id.ToString();
			foreach (var update in Updates)
				accountUsage.Updates.Add(update.ToModel());
			accountUsage.CreatedAt = CreatedAt;
			accountUsage.CreatedBy = CreatedBy;
			accountUsage.CreatedID = CreatedID;
			accountUsage.CreatedOn = CreatedOn;
			foreach (var update in Modifications)
				accountUsage.Modifications.Add(update.ToModel());
			accountUsage.MemberName = MemberName;
			accountUsage.MemberSoid = MemberSoid;
			accountUsage.CalledOn = CalledOn;
			accountUsage.URL = URL;

			return accountUsage;
		}
	}
}
