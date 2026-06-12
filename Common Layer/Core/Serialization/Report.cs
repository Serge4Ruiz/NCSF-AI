using System;
using System.Collections.Generic;
using NCSF.Portal.CommonLayer.Core.Utility;
using System.IO;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Core.Serialization
{
	public class Report
	{
		private static FileInfo _file;
		public static Report Access;

		static Report()
		{
			string root = Config.Instance.GetAppSetting("LogRoot");
			_file = new FileInfo(Path.Combine(root, "Report.txt"));
			Access = new Report();
		}

		private Report()
		{
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="info"></param>
		public void Record(params string[] info)
		{
			if (!_file.Exists)
			{
				if (!_file.Directory.Exists)
					_file.Directory.Create();
				lock (_file)
				{
					using (StreamWriter sw = _file.AppendText())
					{
						sw.WriteLine("Access Log - {0:MM/dd/yyyy HH:mm:ss} ", DateTime.UtcNow);
					}
				}
			}

			lock (_file)
			{
				using (StreamWriter sw = _file.AppendText())
				{
					sw.Write(DateTime.UtcNow.ToString("MM/dd/yyyy HH:mm:ss") + "\t");
					sw.WriteLine(string.Join("\t", info));
				}
			}
		}
	}
}
