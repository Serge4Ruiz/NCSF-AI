using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Data.API.NominationProcess
{
	public partial class PhoneNumber : Model
	{
		public string Type { set; get; }
		public string Name { set; get; }
		public string Number { set; get; }
		public string Extension { set; get; }
		public bool Active { set; get; }
		public bool Primary { set; get; }


		public PhoneNumber() { }

		public PhoneNumber(Data.Model.NominationProcess.PhoneNumber phoneNumber)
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
			Primary = phoneNumber.Primary;

		}
	}
}
