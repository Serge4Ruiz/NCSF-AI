using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.WebRequestMethods;

namespace NCSF.Portal.CommonLayer.Core.Utility
{
	public class IOHelper
	{
		/// <summary>
		/// Ensures that the intended target where a file will be saved exists and is available
		/// </summary>
		/// <param name="fileName">The name of the file</param>
		/// <param name="folders">Tje list of folders from the root</param>
		/// <returns>The FileInfo for the target file</returns>
		public static FileInfo TargetDocument(string fileName, params string[] folders)
		{
			var dataRoot = Config.Instance.GetAppSetting("DataRoot");
			DirectoryInfo dirInfo = new DirectoryInfo(dataRoot);
			if (!dirInfo.Exists)
				dirInfo.Create();
			foreach (string folder in folders)
				dirInfo = dirInfo.CreateSubdirectory(folder);
			var fileFullName = Path.Combine(dirInfo.FullName, fileName);
			FileInfo fileInfo = new FileInfo(fileFullName);
			// if a file already exists, we rename it by adding its creation timestamp
			if (fileInfo.Exists)
			{
				FileInfo replacementFile = new FileInfo(fileInfo.FullName.Replace(fileInfo.Extension, $"_{fileInfo.CreationTimeUtc:yyyy-MM-dd-HH-mm}{fileInfo.Extension}"));
				// the replacement file exists, we delete it give space for the existing file
				if (replacementFile.Exists)
					replacementFile.Delete();
				// copy the existing file over
				fileInfo.CopyTo(replacementFile.FullName, true);
			}
			return new FileInfo(fileFullName);
		}
	}
}
