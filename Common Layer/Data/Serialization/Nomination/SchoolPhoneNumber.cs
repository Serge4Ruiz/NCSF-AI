using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Data.Serialization.Nomination
{
	public partial class SchoolPhoneNumber : Model
	{
		public string Type { set; get; }
		public string Name { set; get; }
		public string Number { set; get; }
		public string Extension { set; get; }
		public bool Active { set; get; }
		public bool Primary { set; get; }


		public SchoolPhoneNumber() { }

		public SchoolPhoneNumber(Data.Model.Nomination.SchoolPhoneNumber schoolPhoneNumber)
		{
			Soid = schoolPhoneNumber.Soid;
			CreatedOn = schoolPhoneNumber.CreatedOn;
			Type = schoolPhoneNumber.Type;
			Name = schoolPhoneNumber.Name;
			Number = schoolPhoneNumber.Number;
			Extension = schoolPhoneNumber.Extension;
			Active = schoolPhoneNumber.Active;
			Primary = schoolPhoneNumber.Primary;

		}
	}
}
