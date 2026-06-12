using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using NCSF.Portal.CommonLayer.Core;
using NCSF.Portal.CommonLayer.Core.Utility;
using NCSF.Portal.CommonLayer.Core.Extensions;

namespace NCSF.Portal.DataLayer.MongoDB.Membership.Model
{
	[BsonIgnoreExtraElements]
	public partial class Check : BaseDocument
	{
		#region Variables

		#endregion

		#region Properties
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

		#endregion

		public Check()
			: base()
		{
		}

		public Check(CommonLayer.Data.Model.Membership.Check check, string userSoid, string userName) : base(check)
		{
			if (check == null)
				return;
			if (check.Soid.IsNullOrEmpty())
			{
				CreatedOn = DateTime.UtcNow;
				CreatedID = userSoid;
				CreatedBy = userName;
			}
			else
			{
				Id = new ObjectId(check.Soid);
				LastSavedOn = DateTime.UtcNow;
			}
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

		public CommonLayer.Data.Model.Membership.Check ToModel()
		{
			var check = new CommonLayer.Data.Model.Membership.Check();
			check.Soid = Id.ToString();
			foreach (var update in Updates)
				check.Updates.Add(update.ToModel());
			check.CreatedAt = CreatedAt;
			check.CreatedBy = CreatedBy;
			check.CreatedID = CreatedID;
			check.CreatedOn = CreatedOn;
			foreach (var update in Modifications)
				check.Modifications.Add(update.ToModel());
			check.StudentName = StudentName;
			check.StudentSoid = StudentSoid;
			check.YearInCollege = YearInCollege;
			check.Amount = Amount;
			check.CheckNumber = CheckNumber;
			check.Recipient = Recipient;
			check.AddressSoid = AddressSoid;
			check.PrintedOn = PrintedOn;
			check.PrintedOnDate = PrintedOnDate;
			check.SentOn = SentOn;
			check.ReturnedOn = ReturnedOn;
			check.Comments = Comments;
			check.Cashed = Cashed;
			check.FileMakerProSoid = FileMakerProSoid;
			check.Error = Error;

			return check;
		}
	}
}
