using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using NCSF.Portal.CommonLayer.Core.Extensions;

namespace NCSF.Portal.CommonLayer.Core.Utility
{
	public class UpdateResult
	{
		public string FieldName { set; get; }
		public string Soid { set; get; }
		public string Value { set; get; }
		public string Data { set; get; }
		public string Display { set; get; }
		public bool Changed { set; get; }
		public DateTime CreatedOn;
		public string CreatedBy;
		public string CreatedID;

		public UpdateResult()
		{
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="updateResult"></param>
		public UpdateResult(UpdateResult updateResult)
		{
			Changed = updateResult.Changed;
			CreatedBy = updateResult.CreatedBy;
			CreatedID = updateResult.CreatedID;
			CreatedOn = updateResult.CreatedOn;
			Data = updateResult.Data;
			Display = updateResult.Display;
			FieldName = updateResult.FieldName;
			Soid = updateResult.Soid;
			Value = updateResult.Value;
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="fieldName"></param>
		/// <param name="data"></param>
		/// <param name="model"></param>
		/// <exception cref="Exception"></exception>
		public void SetValue(string fieldName, string data, IModel model)
		{
			var type = model.GetType().GetProperty(fieldName).PropertyType.FullName;
			switch (type)
			{
				case "System.Boolean": SetBoolValue(data, fieldName, model); return;
				case "System.Int32": SetIntValue(data, fieldName, model); return;
				case "System.Int64": SetFloatValue(data, fieldName, model); return;
				case "System.DateTime": SetDateTime(data, fieldName, model); return;
				case "System.String": SetStringValue(data, fieldName, model); return;
				default:
					if (type.StartsWith("System.Nullable"))
					{
						if (type.Contains("DateTime"))
						{
							SetDateTimeNull(data, fieldName, model);
							return;
						}
					}
					break;
			}
			throw new Exception("Field not found");
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="data"></param>
		/// <param name="fieldName"></param>
		/// <param name="model"></param>
		/// <exception cref="Exception"></exception>
		public void SetBoolValue(string data, string fieldName, IModel model)
		{
			bool value = false;
			if (bool.TryParse(data, out value))
			{
				bool currentValue = (bool)model.GetValue(fieldName);
				if (value == currentValue)
					return;
				Changed = true;
				Display = value.ToString();
				model.GetType().GetProperty(fieldName).SetValue(model, value, null);
			}
			else
				throw new Exception("The data is in the wrong format");
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="data"></param>
		/// <param name="fieldName"></param>
		/// <param name="model"></param>
		/// <exception cref="Exception"></exception>
		public void SetIntValue(string data, string fieldName, IModel model)
		{
			int value = 0;
			if (int.TryParse(data, System.Globalization.NumberStyles.Any, null, out value))
			{
				int currentValue = (int)model.GetValue(fieldName);
				if (value == currentValue)
					return;
				Changed = true;
				Display = value.ToString();
				model.GetType().GetProperty(fieldName).SetValue(model, value, null);
			}
			else
				throw new Exception("The data is in the wrong format");
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="data"></param>
		/// <param name="fieldName"></param>
		/// <param name="model"></param>
		/// <param name="format"></param>
		/// <exception cref="Exception"></exception>
		public void SetFloatValue(string data, string fieldName, IModel model, string format = "#,##0.00")
		{
			float value = 0;
			if (float.TryParse(data, out value))
			{
				float currentValue = (float)model.GetValue(fieldName);
				if (value == currentValue)
					return;
				Changed = true;
				Display = value.ToString(format);
				model.GetType().GetProperty(fieldName).SetValue(model, value, null);
			}
			else
				throw new Exception("The data is in the wrong format");
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="data"></param>
		/// <param name="fieldName"></param>
		/// <param name="model"></param>
		/// <param name="format"></param>
		/// <exception cref="Exception"></exception>
		public void SetDoubleValue(string data, string fieldName, IModel model, string format = "#,##0.00")
		{
			double value = 0;
			if (double.TryParse(data, out value))
			{
				double currentValue = (double)model.GetValue(fieldName);
				if (value == currentValue)
					return;
				Changed = true;
				Display = value.ToString(format);
				model.GetType().GetProperty(fieldName).SetValue(model, value, null);
			}
			else
				throw new Exception("The data is in the wrong format");
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="data"></param>
		/// <param name="fieldName"></param>
		/// <param name="model"></param>
		/// <param name="format"></param>
		/// <exception cref="Exception"></exception>
		public void SetDate(string data, string fieldName, IModel model, string format = "MM/dd/yyyy")
		{
			DateTime currentDate = (DateTime)model.GetValue(fieldName);
			DateTime newDate = DateTime.UtcNow;
			if (DateTime.TryParse(data, out newDate))
			{
				if (currentDate == newDate.Date)
					return;
				Changed = true;
				Display = newDate.ToString(format);
				model.GetType().GetProperty(fieldName).SetValue(model, newDate, null);
			}
			else
				throw new Exception("The data is in the wrong format");
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="data"></param>
		/// <param name="fieldName"></param>
		/// <param name="model"></param>
		/// <param name="format"></param>
		/// <exception cref="Exception"></exception>
		public void SetDateTime(string data, string fieldName, IModel model, string format = "MM/dd/yyyy hh:mm tt")
		{
			DateTime currentDate = (DateTime)model.GetValue(fieldName);
			if (data == "")
			{
				Changed = currentDate > DateTime.MinValue;
				model.GetType().GetProperty(fieldName).SetValue(model, DateTime.MinValue, null);
				return;
			}
			DateTime newDate = DateTime.UtcNow;
			if (DateTime.TryParse(data, out newDate))
			{
				if (currentDate == newDate)
					return;
				Changed = true;
				Display = newDate.ToString(format);
				model.GetType().GetProperty(fieldName).SetValue(model, newDate, null);
			}
			else
				throw new Exception("The data is in the wrong format");
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="data"></param>
		/// <param name="fieldName"></param>
		/// <param name="model"></param>
		public void SetDateTimeNull(string data, string fieldName, IModel model)
		{
			DateTime? currentDate = (DateTime?)model.GetValue(fieldName);
			DateTime newDate = DateTime.UtcNow;
			if (DateTime.TryParse(data, out newDate))
			{
				if (currentDate.HasValue && currentDate.Value.Date == newDate.Date)
					return;
				Changed = true;
				Display = newDate.ToString("MM/dd/yyyy");
				model.GetType().GetProperty(fieldName).SetValue(model, newDate, null);
			}
			else
			{
				if (currentDate.HasValue)
				{
					Changed = true;
					Display = null;
					model.GetType().GetProperty(fieldName).SetValue(model, null, null);
				}
			}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="data"></param>
		/// <param name="fieldName"></param>
		/// <param name="model"></param>
		public void SetStringValue(string data, string fieldName, IModel model)
		{
			var currentValue = model.GetValue(fieldName);
			if (currentValue == null)
			{
				if (data.IsNullOrEmpty())
					return;
				else
				{
					Changed = true;
					Display = data;
					model.GetType().GetProperty(fieldName).SetValue(model, data, null);
				}
			}
			else
			{
				if (!data.IsNullOrEmpty())
					data = data.Trim();
				if (data == currentValue.ToString())
					return;
				Changed = true;
				Display = data.ToString();
				model.GetType().GetProperty(fieldName).SetValue(model, data, null);
			}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		public override string ToString()
		{
			return string.Format("{0} - {1} - {2} - {3} / {4}", Soid, Changed ? "◊" : ".", FieldName, Data, Display);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		public UpdateResult ToModel()
		{
			UpdateResult updateResult = new UpdateResult();
			updateResult.Changed = Changed;
			updateResult.CreatedBy = CreatedBy;
			updateResult.CreatedID = CreatedID;
			updateResult.CreatedOn = CreatedOn;
			updateResult.Data = Data;
			updateResult.Display = Display;
			updateResult.FieldName = FieldName;
			updateResult.Soid = Soid;
			updateResult.Value = Value;
			return updateResult;
		}
	}
}
