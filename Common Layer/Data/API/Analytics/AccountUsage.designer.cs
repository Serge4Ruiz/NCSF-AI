using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Data.API.Analytics
{
	public partial class AccountUsage : Model
	{
		public string MemberName { set; get; }
		public string MemberSoid { set; get; }
		public DateTime CalledOn { set; get; }
		public string URL { set; get; }


		public AccountUsage() { }

		public AccountUsage(Data.Model.Analytics.AccountUsage accountUsage)
		{
			Soid = accountUsage.Soid;
			CreatedOn = accountUsage.CreatedOn;
			CreatedBy = accountUsage.CreatedBy;
			CreatedID = accountUsage.CreatedID;
			CreatedAt = accountUsage.CreatedAt;
			MemberName = accountUsage.MemberName;
			MemberSoid = accountUsage.MemberSoid;
			CalledOn = accountUsage.CalledOn;
			URL = accountUsage.URL;

		}
	}
}
