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
	public partial class Nomination : BaseDocument
	{
		#region Variables

		#endregion

		#region Properties
		public string SchoolSoid { set; get; }
		public string SchoolName { set; get; }
		public string SubmittedOn { set; get; }
		public string DocsSentOn { set; get; }
		public string CompletedOn { set; get; }
		public string RecommendedBy { set; get; }
		public string CounselorPhoneNumber { set; get; }
		public string CounselorEmailAddress { set; get; }
		public string SchoolTitle { set; get; }
		public string MasonicSponsor { set; get; }
		public string MasonName { set; get; }
		public string MasonPhoneNumber { set; get; }
		public string MasonicLodges { set; get; }
		public string MasonicTitles { set; get; }
		public string MasonicTie { set; get; }

		#endregion

		public Nomination()
			: base()
		{
		}

		public Nomination(CommonLayer.Data.Model.NominationProcess.Nomination nomination, string userSoid, string userName) : base(nomination)
		{
			if (nomination == null)
				return;
			if (nomination.Soid.IsNullOrEmpty())
			{
				CreatedOn = DateTime.UtcNow;
				CreatedID = userSoid;
				CreatedBy = userName;
			}
			else
			{
				Id = new ObjectId(nomination.Soid);
				LastSavedOn = DateTime.UtcNow;
			}
			SchoolSoid = nomination.SchoolSoid;
			SchoolName = nomination.SchoolName;
			SubmittedOn = nomination.SubmittedOn;
			DocsSentOn = nomination.DocsSentOn;
			CompletedOn = nomination.CompletedOn;
			RecommendedBy = nomination.RecommendedBy;
			CounselorPhoneNumber = nomination.CounselorPhoneNumber;
			CounselorEmailAddress = nomination.CounselorEmailAddress;
			SchoolTitle = nomination.SchoolTitle;
			MasonicSponsor = nomination.MasonicSponsor;
			MasonName = nomination.MasonName;
			MasonPhoneNumber = nomination.MasonPhoneNumber;
			MasonicLodges = nomination.MasonicLodges;
			MasonicTitles = nomination.MasonicTitles;
			MasonicTie = nomination.MasonicTie;

		}

		public CommonLayer.Data.Model.NominationProcess.Nomination ToModel()
		{
			var nomination = new CommonLayer.Data.Model.NominationProcess.Nomination();
			nomination.Soid = Id.ToString();
			foreach (var update in Updates)
				nomination.Updates.Add(update.ToModel());
			nomination.CreatedAt = CreatedAt;
			nomination.CreatedBy = CreatedBy;
			nomination.CreatedID = CreatedID;
			nomination.CreatedOn = CreatedOn;
			foreach (var update in Modifications)
				nomination.Modifications.Add(update.ToModel());
			nomination.SchoolSoid = SchoolSoid;
			nomination.SchoolName = SchoolName;
			nomination.SubmittedOn = SubmittedOn;
			nomination.DocsSentOn = DocsSentOn;
			nomination.CompletedOn = CompletedOn;
			nomination.RecommendedBy = RecommendedBy;
			nomination.CounselorPhoneNumber = CounselorPhoneNumber;
			nomination.CounselorEmailAddress = CounselorEmailAddress;
			nomination.SchoolTitle = SchoolTitle;
			nomination.MasonicSponsor = MasonicSponsor;
			nomination.MasonName = MasonName;
			nomination.MasonPhoneNumber = MasonPhoneNumber;
			nomination.MasonicLodges = MasonicLodges;
			nomination.MasonicTitles = MasonicTitles;
			nomination.MasonicTie = MasonicTie;

			return nomination;
		}
	}
}
