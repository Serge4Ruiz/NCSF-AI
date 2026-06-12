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
	public partial class ApplicationDependent : BaseObject
	{
		#region Variables

		#endregion

		#region Properties
		public string FullName { set; get; }
		public string Relationship { set; get; }
		public int BirthYear { set; get; }
		public float Parent1Degree { set; get; }
		public float Parent2Degree { set; get; }
		public string Comment { set; get; }

		#endregion

		public ApplicationDependent()
			: base()
		{
		}

		public ApplicationDependent(CommonLayer.Data.Model.NominationProcess.ApplicationDependent applicationDependent, string userSoid, string userName) : base(applicationDependent)
		{
			if (applicationDependent == null)
				return;
			if (applicationDependent.Soid.IsNullOrEmpty())
			{
				CreatedOn = DateTime.UtcNow;
				CreatedID = userSoid;
				CreatedBy = userName;
			}
			else
			{
				Id = new ObjectId(applicationDependent.Soid);
				LastSavedOn = DateTime.UtcNow;
			}
			FullName = applicationDependent.FullName;
			Relationship = applicationDependent.Relationship;
			BirthYear = applicationDependent.BirthYear;
			Parent1Degree = applicationDependent.Parent1Degree;
			Parent2Degree = applicationDependent.Parent2Degree;
			Comment = applicationDependent.Comment;

		}

		public CommonLayer.Data.Model.NominationProcess.ApplicationDependent ToModel()
		{
			var applicationDependent = new CommonLayer.Data.Model.NominationProcess.ApplicationDependent();
			applicationDependent.Soid = Id.ToString();
			foreach (var update in Updates)
				applicationDependent.Updates.Add(update.ToModel());
			applicationDependent.CreatedAt = CreatedAt;
			applicationDependent.CreatedBy = CreatedBy;
			applicationDependent.CreatedID = CreatedID;
			applicationDependent.CreatedOn = CreatedOn;
			foreach (var update in Modifications)
				applicationDependent.Modifications.Add(update.ToModel());
			applicationDependent.FullName = FullName;
			applicationDependent.Relationship = Relationship;
			applicationDependent.BirthYear = BirthYear;
			applicationDependent.Parent1Degree = Parent1Degree;
			applicationDependent.Parent2Degree = Parent2Degree;
			applicationDependent.Comment = Comment;

			return applicationDependent;
		}
	}
}
