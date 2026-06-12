using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.Win32Layer.Test.Realms.Membership
{
    partial class University : BaseTestSuite
    {
		partial void AddOptions()
		{
			_options.Add(ConsoleKey.F, "Trim Universities");
		}

		partial void AddRunOptions()
		{
			switch (_key)
			{
				case ConsoleKey.F: TrimUniversities(); break;
			}
		}

		void TrimUniversities()
		{
			var mgr = new ServiceLayer.Membership.UniversityManager();
			 mgr.TrimAllUniversities();
		}
	}
}
