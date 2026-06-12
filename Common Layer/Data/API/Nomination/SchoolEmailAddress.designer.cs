using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Data.API.Nomination
{
	public partial class SchoolEmailAddress : Model
	{
		public string Type { set; get; }
		public string Name { set; get; }
		public string Address { set; get; }
		public bool Active { set; get; }
		public bool Primary { set; get; }


		public SchoolEmailAddress() { }

		public SchoolEmailAddress(Data.Model.Nomination.SchoolEmailAddress schoolEmailAddress)
		{
			Soid = schoolEmailAddress.Soid;
			CreatedOn = schoolEmailAddress.CreatedOn;
			CreatedBy = schoolEmailAddress.CreatedBy;
			CreatedID = schoolEmailAddress.CreatedID;
			CreatedAt = schoolEmailAddress.CreatedAt;
			Type = schoolEmailAddress.Type;
			Name = schoolEmailAddress.Name;
			Address = schoolEmailAddress.Address;
			Active = schoolEmailAddress.Active;
			Primary = schoolEmailAddress.Primary;

		}
	}
}
