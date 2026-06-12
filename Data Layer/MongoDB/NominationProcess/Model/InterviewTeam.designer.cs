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
	public partial class InterviewTeam : BaseObject
	{
		#region Variables
		private List<Interviewer> _Interviewers;

		#endregion

		#region Properties
		public string InterviewSoid { set; get; }
		public int Order { set; get; }
		public string Name { set; get; }
		public string Color { set; get; }
		public List<Interviewer> Interviewers { set { _Interviewers = value; } get { return _Interviewers ?? (_Interviewers = new List<Interviewer>()); } }

		#endregion

		public InterviewTeam()
			: base()
		{
		}

		public InterviewTeam(CommonLayer.Data.Model.NominationProcess.InterviewTeam interviewTeam, string userSoid, string userName) : base(interviewTeam)
		{
			if (interviewTeam == null)
				return;
			if (interviewTeam.Soid.IsNullOrEmpty())
			{
				CreatedOn = DateTime.UtcNow;
				CreatedID = userSoid;
				CreatedBy = userName;
			}
			else
			{
				Id = new ObjectId(interviewTeam.Soid);
				LastSavedOn = DateTime.UtcNow;
			}
			InterviewSoid = interviewTeam.InterviewSoid;
			Order = interviewTeam.Order;
			Name = interviewTeam.Name;
			Color = interviewTeam.Color;
			foreach (var interviewer in interviewTeam.Interviewers)
				Interviewers.Add(new Interviewer(interviewer, userSoid, userName));

		}

		public CommonLayer.Data.Model.NominationProcess.InterviewTeam ToModel()
		{
			var interviewTeam = new CommonLayer.Data.Model.NominationProcess.InterviewTeam();
			interviewTeam.Soid = Id.ToString();
			foreach (var update in Updates)
				interviewTeam.Updates.Add(update.ToModel());
			interviewTeam.CreatedAt = CreatedAt;
			interviewTeam.CreatedBy = CreatedBy;
			interviewTeam.CreatedID = CreatedID;
			interviewTeam.CreatedOn = CreatedOn;
			foreach (var update in Modifications)
				interviewTeam.Modifications.Add(update.ToModel());
			interviewTeam.InterviewSoid = InterviewSoid;
			interviewTeam.Order = Order;
			interviewTeam.Name = Name;
			interviewTeam.Color = Color;
			foreach (var interviewer in Interviewers)
				interviewTeam.Interviewers.Add(interviewer.ToModel());

			return interviewTeam;
		}
	}
}
