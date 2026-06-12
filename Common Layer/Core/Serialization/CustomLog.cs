using System;
using System.Collections.Generic;
using NCSF.Portal.CommonLayer.Core.Utility;
using System.IO;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Core.Serialization
{
	public class CustomLog
	{
		private static DirectoryInfo _folder;
		public static CustomLog Access;

		static CustomLog()
		{
			string root = Config.Instance.GetAppSetting("LogRoot");
			_folder = new DirectoryInfo(root);
			Access = new CustomLog();
		}

		private CustomLog()
		{
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="fileName"></param>
		/// <param name="info"></param>
		public void Record(string fileName, params string[] info)
		{
			FileInfo file = new FileInfo(Path.Combine(_folder.FullName, fileName + ".txt"));
			if (!file.Exists)
			{
				if (!file.Directory.Exists)
					file.Directory.Create();
				lock (file)
				{
					using (StreamWriter sw = file.AppendText())
					{
						sw.WriteLine("{1} Log - {0:MM/dd/yyyy HH:mm:ss} ", DateTime.UtcNow, fileName);
					}
				}
			}

			lock (file)
			{
				using (StreamWriter sw = file.AppendText())
				{
					sw.Write(DateTime.UtcNow.ToString("MM/dd/yyyy HH:mm:ss") + "\t");
					for (int i = 0; i < info.Count(); i++)
					{
						if (info[i] == null)
							info[i] = "~";
					}
					sw.WriteLine(string.Join("\t", info));
				}
			}
		}
	}
}
