using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Data.API.Analytics
{
	public partial class AccountLogin : Model
	{
		public string MemberName { set; get; }
		public string MemberSoid { set; get; }
		public DateTime LoggedInOn { set; get; }
		public string Browser { set; get; }
		public DateTime? LoggedOffOn { set; get; }


		public AccountLogin() { }

		public AccountLogin(Data.Model.Analytics.AccountLogin accountLogin)
		{
			Soid = accountLogin.Soid;
			CreatedOn = accountLogin.CreatedOn;
			CreatedBy = accountLogin.CreatedBy;
			CreatedID = accountLogin.CreatedID;
			CreatedAt = accountLogin.CreatedAt;
			MemberName = accountLogin.MemberName;
			MemberSoid = accountLogin.MemberSoid;
			LoggedInOn = accountLogin.LoggedInOn;
			Browser = accountLogin.Browser;
			LoggedOffOn = accountLogin.LoggedOffOn;

		}
	}
}
