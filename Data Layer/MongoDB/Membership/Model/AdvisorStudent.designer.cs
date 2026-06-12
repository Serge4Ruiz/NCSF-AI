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
	public partial class AdvisorStudent : BaseObject
	{
		#region Variables
		private List<AdvisorStudentTranscript> _TranscriptList;

		#endregion

		#region Properties
		public string MemberName { set; get; }
		public string MemberSoid { set; get; }
		public string PhoneNumber { set; get; }
		public string EmailAddress { set; get; }
		public string YearInCollege { set; get; }
		public List<AdvisorStudentTranscript> TranscriptList { set { _TranscriptList = value; } get { return _TranscriptList ?? (_TranscriptList = new List<AdvisorStudentTranscript>()); } }

		#endregion

		public AdvisorStudent()
			: base()
		{
		}

		public AdvisorStudent(CommonLayer.Data.Model.Membership.AdvisorStudent advisorStudent, string userSoid, string userName) : base(advisorStudent)
		{
			if (advisorStudent == null)
				return;
			if (advisorStudent.Soid.IsNullOrEmpty())
			{
				CreatedOn = DateTime.UtcNow;
				CreatedID = userSoid;
				CreatedBy = userName;
			}
			else
			{
				Id = new ObjectId(advisorStudent.Soid);
				LastSavedOn = DateTime.UtcNow;
			}
			MemberName = advisorStudent.MemberName;
			MemberSoid = advisorStudent.MemberSoid;
			PhoneNumber = advisorStudent.PhoneNumber;
			EmailAddress = advisorStudent.EmailAddress;
			YearInCollege = advisorStudent.YearInCollege;
			foreach (var advisorStudentTranscript in advisorStudent.TranscriptList)
				TranscriptList.Add(new AdvisorStudentTranscript(advisorStudentTranscript, userSoid, userName));

		}

		public CommonLayer.Data.Model.Membership.AdvisorStudent ToModel()
		{
			var advisorStudent = new CommonLayer.Data.Model.Membership.AdvisorStudent();
			advisorStudent.Soid = Id.ToString();
			foreach (var update in Updates)
				advisorStudent.Updates.Add(update.ToModel());
			advisorStudent.CreatedAt = CreatedAt;
			advisorStudent.CreatedBy = CreatedBy;
			advisorStudent.CreatedID = CreatedID;
			advisorStudent.CreatedOn = CreatedOn;
			foreach (var update in Modifications)
				advisorStudent.Modifications.Add(update.ToModel());
			advisorStudent.MemberName = MemberName;
			advisorStudent.MemberSoid = MemberSoid;
			advisorStudent.PhoneNumber = PhoneNumber;
			advisorStudent.EmailAddress = EmailAddress;
			advisorStudent.YearInCollege = YearInCollege;
			foreach (var advisorStudentTranscript in TranscriptList)
				advisorStudent.TranscriptList.Add(advisorStudentTranscript.ToModel());

			return advisorStudent;
		}
	}
}
