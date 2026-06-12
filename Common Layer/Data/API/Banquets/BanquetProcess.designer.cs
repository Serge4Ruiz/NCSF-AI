using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Data.API.Banquets
{
	public partial class BanquetProcess : Model
	{
		public int Year { set; get; }
		public DateTime? PlanningDueOn { set; get; }
		public string NotificationNote { set; get; }
		public string EmailNote { set; get; }
		public int BanquetsCount { set; get; }


		public BanquetProcess() { }

		public BanquetProcess(Data.Model.Banquets.BanquetProcess banquetProcess)
		{
			Soid = banquetProcess.Soid;
			CreatedOn = banquetProcess.CreatedOn;
			CreatedBy = banquetProcess.CreatedBy;
			CreatedID = banquetProcess.CreatedID;
			CreatedAt = banquetProcess.CreatedAt;
			Year = banquetProcess.Year;
			PlanningDueOn = banquetProcess.PlanningDueOn;
			NotificationNote = banquetProcess.NotificationNote;
			EmailNote = banquetProcess.EmailNote;
			BanquetsCount = banquetProcess.Banquets.Count();

		}
	}
}
