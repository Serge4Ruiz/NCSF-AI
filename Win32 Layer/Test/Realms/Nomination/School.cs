using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.Win32Layer.Test.Realms.Nomination
{
    partial class School : BaseTestSuite
    {
		partial void AddOptions()
		{
			_options.Add(ConsoleKey.F, "Export Schools");
		}

		partial void AddRunOptions()
		{
			switch (_key)
			{
				case ConsoleKey.F: ExportSchools(); break;
			}
		}

		void ExportSchools()
		{
			var exporter = new ServiceLayer.Exporters.ExcelSchools();
			exporter.CreateDocument();
			//System.Diagnostics.Process.Start(exporter.FileFullName);
		}
	}
}
