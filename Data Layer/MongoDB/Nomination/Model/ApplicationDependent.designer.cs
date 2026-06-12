using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using NCSF.Portal.CommonLayer.Core;
using NCSF.Portal.CommonLayer.Core.Utility;
using NCSF.Portal.CommonLayer.Core.Extensions;

namespace NCSF.Portal.DataLayer.MongoDB.Nomination.Model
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
		public float FatherDegree { set; get; }
		public float MotherDegree { set; get; }
		public string Comment { set; get; }

		#endregion

		public ApplicationDependent()
			: base()
		{
		}

		public ApplicationDependent(CommonLayer.Data.Model.Nomination.ApplicationDependent applicationDependent, string userSoid, string userName) : base(applicationDependent)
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
			FatherDegree = applicationDependent.FatherDegree;
			MotherDegree = applicationDependent.MotherDegree;
			Comment = applicationDependent.Comment;

		}

		public CommonLayer.Data.Model.Nomination.ApplicationDependent ToModel()
		{
			var applicationDependent = new CommonLayer.Data.Model.Nomination.ApplicationDependent();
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
			applicationDependent.FatherDegree = FatherDegree;
			applicationDependent.MotherDegree = MotherDegree;
			applicationDependent.Comment = Comment;

			return applicationDependent;
		}
	}
}
