using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Data.API.Membership
{
	public partial class Check : Model
	{
		public string StudentName { set; get; }
		public string StudentSoid { set; get; }
		public string YearInCollege { set; get; }
		public float Amount { set; get; }
		public string CheckNumber { set; get; }
		public string Recipient { set; get; }
		public string AddressSoid { set; get; }
		public DateTime? PrintedOn { set; get; }
		public string PrintedOnDate { set; get; }
		public DateTime? SentOn { set; get; }
		public DateTime? ReturnedOn { set; get; }
		public string Comments { set; get; }
		public bool Cashed { set; get; }
		public string FileMakerProSoid { set; get; }
		public string Error { set; get; }


		public Check() { }

		public Check(Data.Model.Membership.Check check)
		{
			Soid = check.Soid;
			CreatedOn = check.CreatedOn;
			CreatedBy = check.CreatedBy;
			CreatedID = check.CreatedID;
			CreatedAt = check.CreatedAt;
			StudentName = check.StudentName;
			StudentSoid = check.StudentSoid;
			YearInCollege = check.YearInCollege;
			Amount = check.Amount;
			CheckNumber = check.CheckNumber;
			Recipient = check.Recipient;
			AddressSoid = check.AddressSoid;
			PrintedOn = check.PrintedOn;
			PrintedOnDate = check.PrintedOnDate;
			SentOn = check.SentOn;
			ReturnedOn = check.ReturnedOn;
			Comments = check.Comments;
			Cashed = check.Cashed;
			FileMakerProSoid = check.FileMakerProSoid;
			Error = check.Error;

		}
	}
}
