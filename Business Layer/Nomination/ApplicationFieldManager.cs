using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.BusinessLayer.Nomination
{
	public partial class ApplicationFieldManager
	{
		/// <summary>
		/// 
		/// </summary>
		public void AdjustApplicationForm()
		{
			var mgrFields = new ServiceLayer.Nomination.ApplicationFieldManager();
			mgrFields.AdjustApplicationForm();
		}

		/// <summary>
		/// 
		/// </summary>
		public void Backup()
		{
			var serializer = new ServiceLayer.Serialization.XmlNominationApplicationField();
			serializer.SerializeCollection();
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="clearExisting"></param>
		public void Restore(bool clearExisting)
		{
			var serializer = new ServiceLayer.Serialization.XmlNominationApplicationField();
			serializer.DeserializeCollection(clearExisting);
		}
	}
}
