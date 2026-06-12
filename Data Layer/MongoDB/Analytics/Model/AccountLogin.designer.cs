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
	public partial class AccountLogin : BaseDocument
	{
		#region Variables

		#endregion

		#region Properties
		public string MemberName { set; get; }
		public string MemberSoid { set; get; }
		public DateTime LoggedInOn { set; get; }
		public string Browser { set; get; }
		public DateTime? LoggedOffOn { set; get; }

		#endregion

		public AccountLogin()
			: base()
		{
		}

		public AccountLogin(CommonLayer.Data.Model.Analytics.AccountLogin accountLogin, string userSoid, string userName) : base(accountLogin)
		{
			if (accountLogin == null)
				return;
			if (accountLogin.Soid.IsNullOrEmpty())
			{
				CreatedOn = DateTime.UtcNow;
				CreatedID = userSoid;
				CreatedBy = userName;
			}
			else
			{
				Id = new ObjectId(accountLogin.Soid);
				LastSavedOn = DateTime.UtcNow;
			}
			MemberName = accountLogin.MemberName;
			MemberSoid = accountLogin.MemberSoid;
			LoggedInOn = accountLogin.LoggedInOn;
			Browser = accountLogin.Browser;
			LoggedOffOn = accountLogin.LoggedOffOn;

		}

		public CommonLayer.Data.Model.Analytics.AccountLogin ToModel()
		{
			var accountLogin = new CommonLayer.Data.Model.Analytics.AccountLogin();
			accountLogin.Soid = Id.ToString();
			foreach (var update in Updates)
				accountLogin.Updates.Add(update.ToModel());
			accountLogin.CreatedAt = CreatedAt;
			accountLogin.CreatedBy = CreatedBy;
			accountLogin.CreatedID = CreatedID;
			accountLogin.CreatedOn = CreatedOn;
			foreach (var update in Modifications)
				accountLogin.Modifications.Add(update.ToModel());
			accountLogin.MemberName = MemberName;
			accountLogin.MemberSoid = MemberSoid;
			accountLogin.LoggedInOn = LoggedInOn;
			accountLogin.Browser = Browser;
			accountLogin.LoggedOffOn = LoggedOffOn;

			return accountLogin;
		}
	}
}
