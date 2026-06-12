using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Data.API.Membership
{
	public partial class Address : Model
	{
		public string BusinessName { set; get; }
		public string Type { set; get; }
		public string Street { set; get; }
		public string Line2 { set; get; }
		public string City { set; get; }
		public string State { set; get; }
		public string ZipCode { set; get; }
		public bool Verified { set; get; }
		public bool Active { set; get; }
		public bool Primary { set; get; }
		public string Notes { set; get; }
		public string Error { set; get; }


		public Address() { }

		public Address(Data.Model.Membership.Address address)
		{
			Soid = address.Soid;
			CreatedOn = address.CreatedOn;
			CreatedBy = address.CreatedBy;
			CreatedID = address.CreatedID;
			CreatedAt = address.CreatedAt;
			BusinessName = address.BusinessName;
			Type = address.Type;
			Street = address.Street;
			Line2 = address.Line2;
			City = address.City;
			State = address.State;
			ZipCode = address.ZipCode;
			Verified = address.Verified;
			Active = address.Active;
			Primary = address.Primary;
			Notes = address.Notes;
			Error = address.Error;

		}
	}
}
