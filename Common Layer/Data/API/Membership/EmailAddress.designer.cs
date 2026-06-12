using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Data.API.Membership
{
	public partial class EmailAddress : Model
	{
		public string Type { set; get; }
		public string Name { set; get; }
		public string Address { set; get; }
		public bool Active { set; get; }
		public bool Verified { set; get; }
		public bool Primary { set; get; }
		public string Notes { set; get; }
		public string Error { set; get; }


		public EmailAddress() { }

		public EmailAddress(Data.Model.Membership.EmailAddress emailAddress)
		{
			Soid = emailAddress.Soid;
			CreatedOn = emailAddress.CreatedOn;
			CreatedBy = emailAddress.CreatedBy;
			CreatedID = emailAddress.CreatedID;
			CreatedAt = emailAddress.CreatedAt;
			Type = emailAddress.Type;
			Name = emailAddress.Name;
			Address = emailAddress.Address;
			Active = emailAddress.Active;
			Verified = emailAddress.Verified;
			Primary = emailAddress.Primary;
			Notes = emailAddress.Notes;
			Error = emailAddress.Error;

		}
	}
}
