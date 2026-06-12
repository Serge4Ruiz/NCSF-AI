using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Data.API.Communication
{
	public partial class GraduateForm : Model
	{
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


		public GraduateForm() { }

		public GraduateForm(Data.Model.Communication.GraduateForm graduateForm)
		{
			Soid = graduateForm.Soid;
			CreatedOn = graduateForm.CreatedOn;
			CreatedBy = graduateForm.CreatedBy;
			CreatedID = graduateForm.CreatedID;
			CreatedAt = graduateForm.CreatedAt;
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
	}
}
