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
	public partial class AdvisorEvaluation : BaseDocument
	{
		#region Variables

		#endregion

		#region Properties
		public string DocumentSoid { set; get; }
		public string StudentSoid { set; get; }
		public string StudentName { set; get; }
		public string AdvisorSoid { set; get; }
		public string AdvisorName { set; get; }
		public bool Q1A { set; get; }
		public bool Q1B { set; get; }
		public bool Q1C { set; get; }
		public bool Q1D { set; get; }
		public bool Q1E { set; get; }
		public bool Q1F { set; get; }
		public bool Q2 { set; get; }
		public bool Q3 { set; get; }
		public string Q3Note { set; get; }
		public bool Q4 { set; get; }
		public string Q4Note { set; get; }
		public bool Q5 { set; get; }
		public string Comments { set; get; }
		public string Notes { set; get; }

		#endregion

		public AdvisorEvaluation()
			: base()
		{
		}

		public AdvisorEvaluation(CommonLayer.Data.Model.Communication.AdvisorEvaluation advisorEvaluation, string userSoid, string userName) : base(advisorEvaluation)
		{
			if (advisorEvaluation == null)
				return;
			if (advisorEvaluation.Soid.IsNullOrEmpty())
			{
				CreatedOn = DateTime.UtcNow;
				CreatedID = userSoid;
				CreatedBy = userName;
			}
			else
			{
				Id = new ObjectId(advisorEvaluation.Soid);
				LastSavedOn = DateTime.UtcNow;
			}
			DocumentSoid = advisorEvaluation.DocumentSoid;
			StudentSoid = advisorEvaluation.StudentSoid;
			StudentName = advisorEvaluation.StudentName;
			AdvisorSoid = advisorEvaluation.AdvisorSoid;
			AdvisorName = advisorEvaluation.AdvisorName;
			Q1A = advisorEvaluation.Q1A;
			Q1B = advisorEvaluation.Q1B;
			Q1C = advisorEvaluation.Q1C;
			Q1D = advisorEvaluation.Q1D;
			Q1E = advisorEvaluation.Q1E;
			Q1F = advisorEvaluation.Q1F;
			Q2 = advisorEvaluation.Q2;
			Q3 = advisorEvaluation.Q3;
			Q3Note = advisorEvaluation.Q3Note;
			Q4 = advisorEvaluation.Q4;
			Q4Note = advisorEvaluation.Q4Note;
			Q5 = advisorEvaluation.Q5;
			Comments = advisorEvaluation.Comments;
			Notes = advisorEvaluation.Notes;

		}

		public CommonLayer.Data.Model.Communication.AdvisorEvaluation ToModel()
		{
			var advisorEvaluation = new CommonLayer.Data.Model.Communication.AdvisorEvaluation();
			advisorEvaluation.Soid = Id.ToString();
			foreach (var update in Updates)
				advisorEvaluation.Updates.Add(update.ToModel());
			advisorEvaluation.CreatedAt = CreatedAt;
			advisorEvaluation.CreatedBy = CreatedBy;
			advisorEvaluation.CreatedID = CreatedID;
			advisorEvaluation.CreatedOn = CreatedOn;
			foreach (var update in Modifications)
				advisorEvaluation.Modifications.Add(update.ToModel());
			advisorEvaluation.DocumentSoid = DocumentSoid;
			advisorEvaluation.StudentSoid = StudentSoid;
			advisorEvaluation.StudentName = StudentName;
			advisorEvaluation.AdvisorSoid = AdvisorSoid;
			advisorEvaluation.AdvisorName = AdvisorName;
			advisorEvaluation.Q1A = Q1A;
			advisorEvaluation.Q1B = Q1B;
			advisorEvaluation.Q1C = Q1C;
			advisorEvaluation.Q1D = Q1D;
			advisorEvaluation.Q1E = Q1E;
			advisorEvaluation.Q1F = Q1F;
			advisorEvaluation.Q2 = Q2;
			advisorEvaluation.Q3 = Q3;
			advisorEvaluation.Q3Note = Q3Note;
			advisorEvaluation.Q4 = Q4;
			advisorEvaluation.Q4Note = Q4Note;
			advisorEvaluation.Q5 = Q5;
			advisorEvaluation.Comments = Comments;
			advisorEvaluation.Notes = Notes;

			return advisorEvaluation;
		}
	}
}
