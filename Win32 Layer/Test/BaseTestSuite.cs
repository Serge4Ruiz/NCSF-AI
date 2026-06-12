using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.Win32Layer.Test
{
	class BaseTestSuite
	{
		private string _suiteName;
		protected Dictionary<ConsoleKey, string> _options = new Dictionary<ConsoleKey, string>();
		protected ConsoleKey _key;
		protected BaseTestSuite(string suiteName)
		{
			_suiteName = suiteName;
		}

		public void DisplayOptions()
		{
			Console.WriteLine("".PadRight(20, '='));
			Console.WriteLine("SUITE : " + _suiteName);
			Console.WriteLine("".PadRight(20, '-'));
			foreach (ConsoleKey key in _options.Keys)
			{
				Console.WriteLine("{0}. {1}", key, _options[key]);
			}
			Console.WriteLine();
			Console.WriteLine("... select a Test");
		}

		public virtual void RunOption(ConsoleKey key)
		{
			_key = key;
			if (key == ConsoleKey.Escape)
				return;
			if (!_options.ContainsKey(key))
			{
				Console.WriteLine("Option not available - press any key to continue");
				Console.ReadKey();
				DisplayOptions();
			}
		}
	}
}
