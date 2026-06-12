using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using NCSF.Portal.CommonLayer.Core;
using NCSF.Portal.CommonLayer.Core.Utility;
using NCSF.Portal.CommonLayer.Core.Extensions;

namespace NCSF.Portal.DataLayer.MongoDB.Communication.Model
{
	[BsonIgnoreExtraElements]
	public partial class GraduateForm : BaseDocument
	{
		#region Variables

		#endregion

		#region Properties
		public string DocumentSoid { set; get; }
		public string MemberSoid { set; get; }
		public string MemberName { set; get; }
		public bool AddressChecked { set; get; }
		public string AwardsHonors { set; get; }
		public string Plans { set; get; }
		public bool PotentialAdvisor { set; get; }
		public bool Newsletter { set; get; }
		public string Notes { set; get; }
		public DateTime? CompletedOn { set; get; }
		public DateTime? ReceivedOn { set; get; }

		#endregion

		public GraduateForm()
			: base()
		{
		}

		public GraduateForm(CommonLayer.Data.Model.Communication.GraduateForm graduateForm, string userSoid, string userName) : base(graduateForm)
		{
			if (graduateForm == null)
				return;
			if (graduateForm.Soid.IsNullOrEmpty())
			{
				CreatedOn = DateTime.UtcNow;
				CreatedID = userSoid;
				CreatedBy = userName;
			}
			else
			{
				Id = new ObjectId(graduateForm.Soid);
				LastSavedOn = DateTime.UtcNow;
			}
			DocumentSoid = graduateForm.DocumentSoid;
			MemberSoid = graduateForm.MemberSoid;
			MemberName = graduateForm.MemberName;
			AddressChecked = graduateForm.AddressChecked;
			AwardsHonors = graduateForm.AwardsHonors;
			Plans = graduateForm.Plans;
			PotentialAdvisor = graduateForm.PotentialAdvisor;
			Newsletter = graduateForm.Newsletter;
			Notes = graduateForm.Notes;
			CompletedOn = graduateForm.CompletedOn;
			ReceivedOn = graduateForm.ReceivedOn;

		}

		public CommonLayer.Data.Model.Communication.GraduateForm ToModel()
		{
			var graduateForm = new CommonLayer.Data.Model.Communication.GraduateForm();
			graduateForm.Soid = Id.ToString();
			foreach (var update in Updates)
				graduateForm.Updates.Add(update.ToModel());
			graduateForm.CreatedAt = CreatedAt;
			graduateForm.CreatedBy = CreatedBy;
			graduateForm.CreatedID = CreatedID;
			graduateForm.CreatedOn = CreatedOn;
			foreach (var update in Modifications)
				graduateForm.Modifications.Add(update.ToModel());
			graduateForm.DocumentSoid = DocumentSoid;
			graduateForm.MemberSoid = MemberSoid;
			graduateForm.MemberName = MemberName;
			graduateForm.AddressChecked = AddressChecked;
			graduateForm.AwardsHonors = AwardsHonors;
			graduateForm.Plans = Plans;
			graduateForm.PotentialAdvisor = PotentialAdvisor;
			graduateForm.Newsletter = Newsletter;
			graduateForm.Notes = Notes;
			graduateForm.CompletedOn = CompletedOn;
			graduateForm.ReceivedOn = ReceivedOn;

			return graduateForm;
		}
	}
}
