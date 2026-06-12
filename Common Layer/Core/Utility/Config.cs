using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;



namespace NCSF.Portal.CommonLayer.Core.Utility
{
	public class Config
	{
		private static Config _it;
		private IConfigurationRoot _config;
		private string _os;

		static Config()
		{
			_it = new Config();
		}

		/// <summary>
		/// 
		/// </summary>
		private Config()
		{
			GetOs();
			if (_os == "OSX")
			{
				string username = Environment.UserName;
				_config = new ConfigurationBuilder().AddJsonFile($"appsettings.{username}.json").Build();
			}
			else
			{
				var env = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT");
				if (env == "Production" || env == null)
					_config = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build();
				else
				{
					string fileName = $"appsettings.{env}.json";
					FileInfo file = new FileInfo(fileName);
					if (file.Exists)
						_config = new ConfigurationBuilder().AddJsonFile(fileName).Build();
				}
			}
		}

		public static Config Instance
		{
			get
			{
				return _it;
			}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="key"></param>
		/// <returns></returns>
		public string GetAppSetting(string key)
		{
			if (_config.GetSection(key).Value != null)
				return _config.GetSection(key).Value;
			return _config.GetSection(_os).GetSection(key).Value;
		}

		/// <summary>
		/// 
		/// </summary>
		private void GetOs()
		{
			string windir = Environment.GetEnvironmentVariable("windir");
			if (!string.IsNullOrEmpty(windir) && windir.Contains(@"\") && Directory.Exists(windir))
			{
				_os = "Windows";
			}
			else if (File.Exists(@"/proc/sys/kernel/ostype"))
			{
				string osType = File.ReadAllText(@"/proc/sys/kernel/ostype");
				if (osType.StartsWith("Linux", StringComparison.OrdinalIgnoreCase))
				{
					// Note: Android gets here too
					_os = "Linux";
				}
			}
			else if (File.Exists(@"/System/Library/CoreServices/SystemVersion.plist"))
			{
				// Note: iOS gets here too
				_os = "OSX";
			}
		}
	}
}
