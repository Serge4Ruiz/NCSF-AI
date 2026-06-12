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
	public partial class SchoolStudent : BaseObject
	{
		#region Variables

		#endregion

		#region Properties
		public string NominationSoid { set; get; }
		public string MemberSoid { set; get; }
		public string FullName { set; get; }
		public string Status { set; get; }
		public int YearInNCSF { set; get; }

		#endregion

		public SchoolStudent()
			: base()
		{
		}

		public SchoolStudent(CommonLayer.Data.Model.NominationProcess.SchoolStudent schoolStudent, string userSoid, string userName) : base(schoolStudent)
		{
			if (schoolStudent == null)
				return;
			if (schoolStudent.Soid.IsNullOrEmpty())
			{
				CreatedOn = DateTime.UtcNow;
				CreatedID = userSoid;
				CreatedBy = userName;
			}
			else
			{
				Id = new ObjectId(schoolStudent.Soid);
				LastSavedOn = DateTime.UtcNow;
			}
			NominationSoid = schoolStudent.NominationSoid;
			MemberSoid = schoolStudent.MemberSoid;
			FullName = schoolStudent.FullName;
			Status = schoolStudent.Status;
			YearInNCSF = schoolStudent.YearInNCSF;

		}

		public CommonLayer.Data.Model.NominationProcess.SchoolStudent ToModel()
		{
			var schoolStudent = new CommonLayer.Data.Model.NominationProcess.SchoolStudent();
			schoolStudent.Soid = Id.ToString();
			foreach (var update in Updates)
				schoolStudent.Updates.Add(update.ToModel());
			schoolStudent.CreatedAt = CreatedAt;
			schoolStudent.CreatedBy = CreatedBy;
			schoolStudent.CreatedID = CreatedID;
			schoolStudent.CreatedOn = CreatedOn;
			foreach (var update in Modifications)
				schoolStudent.Modifications.Add(update.ToModel());
			schoolStudent.NominationSoid = NominationSoid;
			schoolStudent.MemberSoid = MemberSoid;
			schoolStudent.FullName = FullName;
			schoolStudent.Status = Status;
			schoolStudent.YearInNCSF = YearInNCSF;

			return schoolStudent;
		}
	}
}
