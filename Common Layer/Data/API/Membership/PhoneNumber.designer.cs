using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Data.API.Membership
{
	public partial class PhoneNumber : Model
	{
		public string Type { set; get; }
		public string Name { set; get; }
		public string Number { set; get; }
		public string Extension { set; get; }
		public bool Active { set; get; }
		public bool Verified { set; get; }
		public bool Primary { set; get; }
		public string Notes { set; get; }
		public string Error { set; get; }


		public PhoneNumber() { }

		public PhoneNumber(Data.Model.Membership.PhoneNumber phoneNumber)
		{
			Soid = phoneNumber.Soid;
			CreatedOn = phoneNumber.CreatedOn;
			CreatedBy = phoneNumber.CreatedBy;
			CreatedID = phoneNumber.CreatedID;
			CreatedAt = phoneNumber.CreatedAt;
			Type = phoneNumber.Type;
			Name = phoneNumber.Name;
			Number = phoneNumber.Number;
			Extension = phoneNumber.Extension;
			Active = phoneNumber.Active;
			Verified = phoneNumber.Verified;
			Primary = phoneNumber.Primary;
			Notes = phoneNumber.Notes;
			Error = phoneNumber.Error;

		}
	}
}
