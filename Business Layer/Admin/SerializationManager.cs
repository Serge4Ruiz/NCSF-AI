using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.BusinessLayer.Admin
{
	public class SerializationManager
	{
		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		public string ArchiveBackup()
		{
			var mgrSerialization = new ServiceLayer.Serialization.SerializationManager();
			return mgrSerialization.ArchiveBackup();
		}

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		public List<string> GetBackupArchives()
		{
			var mgrSerialization = new ServiceLayer.Serialization.SerializationManager();
			return mgrSerialization.GetBackupArchives();
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="fileName"></param>
		/// <returns></returns>
		public string ExtractBackup(string fileName)
		{
			var mgrSerialization = new ServiceLayer.Serialization.SerializationManager();
			return mgrSerialization.ExtractBackup(fileName);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		public int Progress()
		{
			var mgrSerialization = new ServiceLayer.Serialization.SerializationManager();
			return mgrSerialization.Progress();
		}

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		public string FileZipping()
		{
			var mgrSerialization = new ServiceLayer.Serialization.SerializationManager();
			return mgrSerialization.FileZipping();
		}
	}
}
