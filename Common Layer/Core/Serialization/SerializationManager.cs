using System;
using System.Collections.Generic;
using NCSF.Portal.CommonLayer.Core.Utility;
using System.IO;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Core.Serialization
{
	public class SerializationManager
	{
		public string Message { private set; get; }

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		public string ArchiveBackup()
		{
			string docRoot = Config.Instance.GetAppSetting("DocRoot");
			DateTime start = DateTime.UtcNow;
			var mgrBackup = new NCSF.Portal.CommonLayer.Core.Serialization.Backup();
			string fileName = mgrBackup.CreateSample(docRoot);
			Message = string.Format("Archiving of the backup done in {0}", DateTime.UtcNow.Subtract(start));
			DirectoryInfo dirInfo = new DirectoryInfo(docRoot).CreateSubdirectory("Serialization");
			dirInfo.Delete(true);
			return fileName;
		}

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		public List<string> GetBackupArchives()
		{
			string docRoot = Config.Instance.GetAppSetting("DocRoot");
			var mgrBackup = new NCSF.Portal.CommonLayer.Core.Serialization.Backup();
			return mgrBackup.GetBackupArchives(docRoot).ToList();
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="fileName"></param>
		/// <returns></returns>
		public string ExtractBackup(string fileName)
		{
			string docRoot = Config.Instance.GetAppSetting("DocRoot");
			DateTime start = DateTime.UtcNow;
			var mgrBackup = new NCSF.Portal.CommonLayer.Core.Serialization.Backup();
			int count = mgrBackup.ExtractFiles(docRoot, fileName);
			return string.Format("{0} files extracted in {1}", count, DateTime.UtcNow.Subtract(start));
		}

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		public int Progress()
		{
			var mgrBackup = new NCSF.Portal.CommonLayer.Core.Serialization.Backup();
			return mgrBackup.GetBackupProgress();
		}

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		public string FileZipping()
		{
			var mgrBackup = new NCSF.Portal.CommonLayer.Core.Serialization.Backup();
			return mgrBackup.GetFileZipping();
		}
	}
}
