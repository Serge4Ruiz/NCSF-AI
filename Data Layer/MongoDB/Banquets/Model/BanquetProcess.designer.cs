using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using NCSF.Portal.CommonLayer.Core;
using NCSF.Portal.CommonLayer.Core.Utility;
using NCSF.Portal.CommonLayer.Core.Extensions;

namespace NCSF.Portal.DataLayer.MongoDB.Banquets.Model
{
	[BsonIgnoreExtraElements]
	public partial class BanquetProcess : BaseDocument
	{
		#region Variables
		private List<Banquet> _Banquets;

		#endregion

		#region Properties
		public int Year { set; get; }
		public DateTime? PlanningDueOn { set; get; }
		public string NotificationNote { set; get; }
		public string EmailNote { set; get; }
		public List<Banquet> Banquets { set { _Banquets = value; } get { return _Banquets ?? (_Banquets = new List<Banquet>()); } }

		#endregion

		public BanquetProcess()
			: base()
		{
		}

		public BanquetProcess(CommonLayer.Data.Model.Banquets.BanquetProcess banquetProcess, string userSoid, string userName) : base(banquetProcess)
		{
			if (banquetProcess == null)
				return;
			if (banquetProcess.Soid.IsNullOrEmpty())
			{
				CreatedOn = DateTime.UtcNow;
				CreatedID = userSoid;
				CreatedBy = userName;
			}
			else
			{
				Id = new ObjectId(banquetProcess.Soid);
				LastSavedOn = DateTime.UtcNow;
			}
			Year = banquetProcess.Year;
			PlanningDueOn = banquetProcess.PlanningDueOn;
			NotificationNote = banquetProcess.NotificationNote;
			EmailNote = banquetProcess.EmailNote;
			foreach (var banquet in banquetProcess.Banquets)
				Banquets.Add(new Banquet(banquet, userSoid, userName));

		}

		public CommonLayer.Data.Model.Banquets.BanquetProcess ToModel()
		{
			var banquetProcess = new CommonLayer.Data.Model.Banquets.BanquetProcess();
			banquetProcess.Soid = Id.ToString();
			foreach (var update in Updates)
				banquetProcess.Updates.Add(update.ToModel());
			banquetProcess.CreatedAt = CreatedAt;
			banquetProcess.CreatedBy = CreatedBy;
			banquetProcess.CreatedID = CreatedID;
			banquetProcess.CreatedOn = CreatedOn;
			foreach (var update in Modifications)
				banquetProcess.Modifications.Add(update.ToModel());
			banquetProcess.Year = Year;
			banquetProcess.PlanningDueOn = PlanningDueOn;
			banquetProcess.NotificationNote = NotificationNote;
			banquetProcess.EmailNote = EmailNote;
			foreach (var banquet in Banquets)
				banquetProcess.Banquets.Add(banquet.ToModel());

			return banquetProcess;
		}
	}
}
