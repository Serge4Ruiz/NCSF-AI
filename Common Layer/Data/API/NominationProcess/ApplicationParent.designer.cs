using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Data.API.NominationProcess
{
	public partial class ApplicationParent : Model
	{
		public string Relationship { set; get; }
		public string Name { set; get; }
		public string BirthPlace { set; get; }
		public bool IsUS { set; get; }
		public string Citizenship { set; get; }
		public string AddrStreet { set; get; }
		public string AddrCity { set; get; }
		public string AddrState { set; get; }
		public string AddrZip { set; get; }
		public string PhoneNumber { set; get; }
		public string Profession { set; get; }
		public float AGI { set; get; }
		public bool Supports { set; get; }
		public float SupportAmount { set; get; }
		public string SignedOn { set; get; }
		public string SignedName { set; get; }


		public ApplicationParent() { }

		public ApplicationParent(Data.Model.NominationProcess.ApplicationParent applicationParent)
		{
			Soid = applicationParent.Soid;
			CreatedOn = applicationParent.CreatedOn;
			CreatedBy = applicationParent.CreatedBy;
			CreatedID = applicationParent.CreatedID;
			CreatedAt = applicationParent.CreatedAt;
			Relationship = applicationParent.Relationship;
			Name = applicationParent.Name;
			BirthPlace = applicationParent.BirthPlace;
			IsUS = applicationParent.IsUS;
			Citizenship = applicationParent.Citizenship;
			AddrStreet = applicationParent.AddrStreet;
			AddrCity = applicationParent.AddrCity;
			AddrState = applicationParent.AddrState;
			AddrZip = applicationParent.AddrZip;
			PhoneNumber = applicationParent.PhoneNumber;
			Profession = applicationParent.Profession;
			AGI = applicationParent.AGI;
			Supports = applicationParent.Supports;
			SupportAmount = applicationParent.SupportAmount;
			SignedOn = applicationParent.SignedOn;
			SignedName = applicationParent.SignedName;

		}
	}
}
