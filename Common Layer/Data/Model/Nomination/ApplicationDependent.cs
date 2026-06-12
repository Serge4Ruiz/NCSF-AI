using NCSF.Portal.CommonLayer.Core.Utility;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Data.Model.Nomination
{
	public partial class ApplicationDependent
	{
		/// <summary>
		/// 
		/// </summary>
		partial void TransformData()
		{
			switch (_fieldName)
			{
				case "BirthYear":
					int birthYear = 0;
					if (int.TryParse(_data, out birthYear))
					{
						int age = DateTime.Today.Year - birthYear;
						if (age < 0 || age > 18)
						{
							BirthYear = DateTime.Today.Year - 18;
						}
					}
					else
					{
						BirthYear = DateTime.Today.Year - 18;
					}
					break;
				case "FatherDegree":
				case "MotherDegree":
					int degree = 0;
					if (int.TryParse(_data, out degree))
					{
						if (degree < 0)
							degree = 0;
						if (degree > 100)
							degree = 100;
						_data = degree.ToString();
					}
					else
					{
						_data = "0";
					}
					break;
			}
		}
	}
}
