using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Data.Filter.Admin
{
	public partial class User : Model
	{
		public string UserName { set; get; }
		public string Password { set; get; }
		public string ScreenName { set; get; }
		public string EmailAddress { set; get; }
		public DateTime? ExpiresOn { set; get; }
		public string Role { set; get; }
		public Guid? Reference { set; get; }
		public bool? IsNew { set; get; }
		public bool? Reset { set; get; }

	}
}
