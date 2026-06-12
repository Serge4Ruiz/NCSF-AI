using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using NCSF.Portal.CommonLayer.Core.Extensions;

namespace NCSF.Portal.CommonLayer.Data.Model.Nomination
{
	public partial class SchoolPhoneNumber
	{
		/// <summary>
		/// 
		/// </summary>
		partial void TransformData()
		{
			if (!_data.IsNullOrEmpty())
				_data = _data.Trim();
			switch (_fieldName)
			{
				case FIELD_NUMBER:
					_data = _data.ToPhoneNumber();
					break;
			}
		}
	}
}
