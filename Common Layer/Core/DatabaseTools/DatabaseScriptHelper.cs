using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using System.Linq;

namespace NCSF.Portal.CommonLayer.Core.DatabaseTools
{
	public static class DatabaseScriptHelper
	{
		/// <summary>
		/// Returns a string of all the scripts in this collection separated by GO commands.
		/// </summary>
		/// <param name="source"></param>
		/// <returns></returns>
		public static string GetFullScript(this IEnumerable<DatabaseScript> source)
		{
			return string.Join(Environment.NewLine + "GO" + Environment.NewLine, source.Select(s => s.Script));
		}

		/// <summary>
		/// Executes each script in this collection and returns a collection of error messages.
		/// </summary>
		/// <param name="source"></param>
		/// <returns></returns>
		public static IEnumerable<Tuple<string, Exception>> Execute(this IEnumerable<DatabaseScript> source)
		{
			var errors = new List<Tuple<string, Exception>>();

			foreach (var grouping in source.GroupBy(s => s.DatabaseConnection.GetConnectionString()))
			{
				using (var connection = new SqlConnection(grouping.Key))
				{
					connection.Open();
					using (var command = new SqlCommand())
					{
						foreach (DatabaseScript script in grouping)
						{
							command.CommandText = script.Script;
							command.Connection = connection;
							try
							{
								command.ExecuteNonQuery();
							}
							catch (Exception ex)
							{
								errors.Add(Tuple.Create(command.CommandText, ex));
							}
						}
					}
				}
			}

			return errors;
		}
	}
}