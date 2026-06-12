using NCSF.Portal.CommonLayer.Core.Utility;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.BusinessLayer.Membership
{
	public partial class UniversityManager
	{
		/// <summary>
		/// 
		/// </summary>
		public void Refresh()
		{
			var mgrUniversities = new ServiceLayer.Membership.UniversityManager();
			mgrUniversities.Refresh();
		}

		/// <summary>
		/// 
		/// </summary>
		public void Backup()
		{
			var serializer = new ServiceLayer.Serialization.XmlMembershipUniversity();
			serializer.SerializeCollection();
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="clearExisting"></param>
		public void Restore(bool clearExisting)
		{
			var serializer = new ServiceLayer.Serialization.XmlMembershipUniversity();
			serializer.DeserializeCollection(clearExisting);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="universitySoid"></param>
		/// <param name="change"></param>
		public void UpdateName(string universitySoid, ChangeRequest change)
		{
			var mgrUniversities = new ServiceLayer.Membership.UniversityManager();
			mgrUniversities.UpdateName(universitySoid, change);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		public List<CommonLayer.Data.Model.Membership.University> GetFullList()
		{
			var mgrUniversities = new ServiceLayer.Membership.UniversityManager();
			return mgrUniversities.GetFullList();
		}
	}
}
