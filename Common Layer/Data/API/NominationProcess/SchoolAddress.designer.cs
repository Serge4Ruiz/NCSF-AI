using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Data.API.NominationProcess
{
	public partial class SchoolAddress : Model
	{
		public string Type { set; get; }
		public string Street { set; get; }
		public string Line2 { set; get; }
		public string City { set; get; }
		public string State { set; get; }
		public string Zip { set; get; }
		public string ZipCode { set; get; }
		public bool Active { set; get; }
		public bool Primary { set; get; }


		public SchoolAddress() { }

		public SchoolAddress(Data.Model.NominationProcess.SchoolAddress schoolAddress)
		{
			Soid = schoolAddress.Soid;
			CreatedOn = schoolAddress.CreatedOn;
			CreatedBy = schoolAddress.CreatedBy;
			CreatedID = schoolAddress.CreatedID;
			CreatedAt = schoolAddress.CreatedAt;
			Type = schoolAddress.Type;
			Street = schoolAddress.Street;
			Line2 = schoolAddress.Line2;
			City = schoolAddress.City;
			State = schoolAddress.State;
			Zip = schoolAddress.Zip;
			ZipCode = schoolAddress.ZipCode;
			Active = schoolAddress.Active;
			Primary = schoolAddress.Primary;

		}
	}
}
