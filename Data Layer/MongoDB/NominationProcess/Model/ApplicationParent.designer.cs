using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using NCSF.Portal.CommonLayer.Core;
using NCSF.Portal.CommonLayer.Core.Utility;
using NCSF.Portal.CommonLayer.Core.Extensions;

namespace NCSF.Portal.DataLayer.MongoDB.NominationProcess.Model
{
	[BsonIgnoreExtraElements]
	public partial class ApplicationParent : BaseObject
	{
		#region Variables

		#endregion

		#region Properties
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

		#endregion

		public ApplicationParent()
			: base()
		{
		}

		public ApplicationParent(CommonLayer.Data.Model.NominationProcess.ApplicationParent applicationParent, string userSoid, string userName) : base(applicationParent)
		{
			if (applicationParent == null)
				return;
			if (applicationParent.Soid.IsNullOrEmpty())
			{
				CreatedOn = DateTime.UtcNow;
				CreatedID = userSoid;
				CreatedBy = userName;
			}
			else
			{
				Id = new ObjectId(applicationParent.Soid);
				LastSavedOn = DateTime.UtcNow;
			}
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

		public CommonLayer.Data.Model.NominationProcess.ApplicationParent ToModel()
		{
			var applicationParent = new CommonLayer.Data.Model.NominationProcess.ApplicationParent();
			applicationParent.Soid = Id.ToString();
			foreach (var update in Updates)
				applicationParent.Updates.Add(update.ToModel());
			applicationParent.CreatedAt = CreatedAt;
			applicationParent.CreatedBy = CreatedBy;
			applicationParent.CreatedID = CreatedID;
			applicationParent.CreatedOn = CreatedOn;
			foreach (var update in Modifications)
				applicationParent.Modifications.Add(update.ToModel());
			applicationParent.Relationship = Relationship;
			applicationParent.Name = Name;
			applicationParent.BirthPlace = BirthPlace;
			applicationParent.IsUS = IsUS;
			applicationParent.Citizenship = Citizenship;
			applicationParent.AddrStreet = AddrStreet;
			applicationParent.AddrCity = AddrCity;
			applicationParent.AddrState = AddrState;
			applicationParent.AddrZip = AddrZip;
			applicationParent.PhoneNumber = PhoneNumber;
			applicationParent.Profession = Profession;
			applicationParent.AGI = AGI;
			applicationParent.Supports = Supports;
			applicationParent.SupportAmount = SupportAmount;
			applicationParent.SignedOn = SignedOn;
			applicationParent.SignedName = SignedName;

			return applicationParent;
		}
	}
}
