using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using NCSF.Portal.CommonLayer.Core.Utility;

namespace NCSF.Portal.DataLayer.MongoDB
{
	public class BaseDocument : BaseObject
	{
		/// <summary>
		/// Timestamp of object creation
		/// </summary>
		public DateTime Stamp { internal set; get; }

		protected BaseDocument()
		{
			Stamp = DateTime.UtcNow;
		}

		protected BaseDocument(CommonLayer.Data.Model.Model model) : this()
		{
			SqlId = model.SqlId;
			foreach (var updateResult in model.Updates)
				Updates.Add(new UpdateResult(updateResult));
			CreatedOn = model.CreatedOn;
			CreatedID = model.CreatedID;
			CreatedBy = model.CreatedBy;
			CreatedAt = model.CreatedAt;
			LastSavedOn = model.LastSavedOn;
			foreach (var updateResult in model.Modifications)
				Modifications.Add(new UpdateResult(updateResult));
		}
	}
}
