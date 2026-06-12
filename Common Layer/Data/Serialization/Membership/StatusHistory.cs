using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Data.Serialization.Membership
{
	public partial class StatusHistory : Model
	{
		public string MemberSoid { set; get; }
		public DateTime ChangedOn { set; get; }
		public string Status { set; get; }
		public string Notes { set; get; }


		public StatusHistory() { }

		public StatusHistory(Data.Model.Membership.StatusHistory statusHistory)
		{
			Soid = statusHistory.Soid;
			CreatedOn = statusHistory.CreatedOn;
			MemberSoid = statusHistory.MemberSoid;
			ChangedOn = statusHistory.ChangedOn;
			Status = statusHistory.Status;
			Notes = statusHistory.Notes;

		}
	}
}
