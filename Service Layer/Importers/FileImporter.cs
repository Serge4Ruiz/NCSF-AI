using System;
using System.Collections.Generic;
using NCSF.Portal.CommonLayer.Core.Utility;
using System.Linq;
using System.Text;
using System.IO;

namespace NCSF.Portal.ServiceLayer.Importers
{
	public class FileImporter
	{
		protected FileInfo _info;
		protected static DirectoryInfo _dirInfo;

		static FileImporter()
		{
			_dirInfo = new DirectoryInfo(Config.Instance.GetAppSetting("DataRoot"));
		}

		public FileImporter(string fileName, params string[] folders)
		{
			string path = _dirInfo.FullName;
			foreach (string folder in folders)
			{
				path = Path.Combine(path, folder);
			}
			_info = new FileInfo(Path.Combine(path, fileName));
		}

		/// <summary>
		/// 
		/// </summary>
		public virtual void ProcessImport()
		{
		}
	}
}
