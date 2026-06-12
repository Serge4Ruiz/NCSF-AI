using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using NCSF.Portal.CommonLayer.Core;
using NCSF.Portal.CommonLayer.Core.Utility;
using NCSF.Portal.CommonLayer.Core.Extensions;

namespace NCSF.Portal.DataLayer.MongoDB.Admin.Model
{
	[BsonIgnoreExtraElements]
	public partial class User : BaseDocument
	{
		#region Variables

		#endregion

		#region Properties
		public string UserName { set; get; }
		public string Password { set; get; }
		public string ScreenName { set; get; }
		public string EmailAddress { set; get; }
		public DateTime ExpiresOn { set; get; }
		public string Role { set; get; }
		public Guid Reference { set; get; }
		public bool IsNew { set; get; }
		public bool Reset { set; get; }

		#endregion

		public User()
			: base()
		{
		}

		public User(CommonLayer.Data.Model.Admin.User user, string userSoid, string userName) : base(user)
		{
			if (user == null)
				return;
			if (user.Soid.IsNullOrEmpty())
			{
				CreatedOn = DateTime.UtcNow;
				CreatedID = userSoid;
				CreatedBy = userName;
			}
			else
			{
				Id = new ObjectId(user.Soid);
				LastSavedOn = DateTime.UtcNow;
			}
			UserName = user.UserName;
			Password = user.Password;
			ScreenName = user.ScreenName;
			EmailAddress = user.EmailAddress;
			ExpiresOn = user.ExpiresOn;
			Role = user.Role;
			Reference = user.Reference;
			IsNew = user.IsNew;
			Reset = user.Reset;

		}

		public CommonLayer.Data.Model.Admin.User ToModel()
		{
			var user = new CommonLayer.Data.Model.Admin.User();
			user.Soid = Id.ToString();
			foreach (var update in Updates)
				user.Updates.Add(update.ToModel());
			user.CreatedAt = CreatedAt;
			user.CreatedBy = CreatedBy;
			user.CreatedID = CreatedID;
			user.CreatedOn = CreatedOn;
			foreach (var update in Modifications)
				user.Modifications.Add(update.ToModel());
			user.UserName = UserName;
			user.Password = Password;
			user.ScreenName = ScreenName;
			user.EmailAddress = EmailAddress;
			user.ExpiresOn = ExpiresOn;
			user.Role = Role;
			user.Reference = Reference;
			user.IsNew = IsNew;
			user.Reset = Reset;

			return user;
		}
	}
}
