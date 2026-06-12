using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;

namespace NCSF.Portal.CommonLayer.Core.Extensions
{
	public static class StringHelper
	{
		/// <summary>
		/// Returns the string converted to upper case with '_' separating words based on
		/// initial camel casing.
		/// </summary>
		/// <param name="s"></param>
		/// <returns></returns>
		public static string ToConstantCasing(this string s)
		{
			StringBuilder sb = new StringBuilder();
			bool newWord = true;
			bool wasUpper = false;
			foreach (char c in s)
			{
				if (char.IsUpper(c))
				{
					if (!newWord && !wasUpper)
						sb.Append("_");
					sb.Append(c.ToString());
					newWord = false;
					wasUpper = true;
				}
				else
				{
					sb.Append(c.ToString().ToUpper());
					wasUpper = false;
				}
			}
			return s;
		}

		/// <summary>
		/// Returns the string with every character underscore '_' character removed and the character
		/// following the underscore converted to upper case.
		/// </summary>
		/// <param name="s"></param>
		/// <returns></returns>
		public static string ToCamelCasing(this string s, bool allowSpaces = false)
		{
			if (s == null)
				return null;
			bool isFirstLetter = true;
			StringBuilder sb = new StringBuilder();
			for (int i = 0; i < s.Length; i++)
			{
				switch (s[i])
				{
					case '_':
					case '\'':
					case ' ':
						isFirstLetter = true;
						if (allowSpaces)
							sb.Append(" ");
						break;
					case '-':
						isFirstLetter = true;
						sb.Append("-");
						break;
					default:
						if (isFirstLetter)
							sb.Append(s[i].ToString().ToUpper());
						else
							sb.Append(s[i].ToString().ToLower());
						isFirstLetter = false;
						break;
				}
			}
			return sb.ToString();
		}

		/// <summary>
		/// Returns the string with every character underscore '_' character removed and the character
		/// following the underscore converted to upper case.
		/// </summary>
		/// <param name="s"></param>
		/// <returns></returns>
		public static string ToNameCasing(this string s)
		{
			if (s == null)
				return null;
			s = s.Trim();
			bool isFirstLetter = true;
			StringBuilder sb = new StringBuilder();
			for (int i = 0; i < s.Length; i++)
			{
				switch (s[i])
				{
					case '_':
						isFirstLetter = true;
						break;
					case '-':
						isFirstLetter = true;
						sb.Append("-");
						break;
					case ' ':
						isFirstLetter = true;
						sb.Append(" ");
						break;
					default:
						if (isFirstLetter)
							sb.Append(s[i].ToString().ToUpper());
						else
							sb.Append(s[i].ToString().ToLower());
						isFirstLetter = false;
						break;
				}
			}
			return sb.ToString();
		}

		/// <summary>
		/// Returns a Camel case string into words
		/// </summary>
		/// <param name="s"></param>
		/// <returns></returns>
		public static string ToWords(this string s)
		{
			if (s == null)
				return null;
			bool isFirstLetter = true;
			StringBuilder sb = new StringBuilder();
			for (int i = 0; i < s.Length; i++)
			{
				if (char.IsUpper(s[i]))
				{
					if (!isFirstLetter)
						sb.Append(" ");
					isFirstLetter = true;
				}
				else
					isFirstLetter = false;
				sb.Append(s[i]);
			}
			return sb.ToString();
		}

		/// <summary>
		/// Returns the string with the first character converted to lower case.
		/// </summary>
		/// <param name="s"></param>
		/// <returns></returns>
		public static string ToVariableCase(this string s)
		{
			return s.IsNullOrEmpty() ? s : s[0].ToString().ToLower() + (s.Length > 1 ? s.Substring(1) : string.Empty);
		}

		/// <summary>
		/// Returns the string with the first character converted to upper case.
		/// </summary>
		/// <param name="s"></param>
		/// <returns></returns>
		public static string ToMethodCase(this string s)
		{
			return s.IsNullOrEmpty() ? s : s[0].ToString().ToUpper() + (s.Length > 1 ? s.Substring(1) : string.Empty);
		}

		/// <summary>
		/// If the string is string.Empty then returns null, otherwise returns the string as is.
		/// </summary>
		/// <param name="s"></param>
		/// <returns></returns>
		public static string ToNonEmpty(this string s)
		{
			return s == string.Empty ? null : s;
		}

		/// <summary>
		/// Returns a plural version of the end of the string.
		/// </summary>
		/// <param name="s"></param>
		/// <returns></returns>
		public static string ToPlural(this string s)
		{
			if (s.IsNullOrEmpty())
				return s;
			if (s.EndsWith("ay") || s.EndsWith("ey"))
				return s + "s";
			if (s.EndsWith("y"))
				return s.SubstringToLast("y") + "ies";
			if (s.ToLower().EndsWith("us"))
				return s;
			if (s.EndsWith("s"))
				return s + "es";
			return s + "s";
		}

		/// <summary>
		/// Returns a singular version of the end of the string.
		/// </summary>
		/// <param name="s"></param>
		/// <param name="pluralize"></param>
		/// <returns></returns>
		public static string ToSingular(this string s)
		{
			if (s.IsNullOrEmpty())
				return s;
			if (s.EndsWith("ies"))
				return s.SubstringToLast("ies") + "y";
			if (s.EndsWith("es"))
				return s.SubstringToLast("es");
			if (s.EndsWith("s"))
				return s.SubstringToLast("s");
			return s;
		}

		/// <summary>
		/// Returns an Enum of the provided type that shares a name with this string.  If no such Enum
		/// exists, and exception is thrown.
		/// </summary>
		/// <typeparam name="T">The Enum type to conver to.</typeparam>
		/// <param name="s"></param>
		/// <returns></returns>
		public static T ToEnum<T>(this string s)
		{
			if (!Enum.IsDefined(typeof(T), s))
				throw new Exception(string.Format("Cannot convert \"{0}\" to the enum {1}.  Value does not exist.", s, typeof(T).FullName));

			return (T)Enum.Parse(typeof(T), s);
		}

		/// <summary>
		/// Returns an Enum of the provided type that shares a name with this string.  If no such Enum
		/// exists, the default for the provided Enum will be returned instead.
		/// </summary>
		/// <typeparam name="T">The Enum type to conver to.</typeparam>
		/// <param name="s"></param>
		/// <returns></returns>
		public static T ToEnumOrDefault<T>(this string s)
		{
			return Enum.IsDefined(typeof(T), s) ? ToEnum<T>(s) : (T)default(T);
		}

		/// <summary>
		/// Convenience method for string.IsNullOrEmpty()
		/// </summary>
		/// <param name="s"></param>
		/// <returns></returns>

		public static bool IsNullOrEmpty(this string s)
		{
			if (s == null)
				return true;
			if (s.Trim().Length == 0)
				return true;
			return false;
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="s"></param>
		/// <returns></returns>
		public static string SimplifyValue(this string s)
		{
			if (s == null)
				return null;
			if (s.Trim().Length == 0)
				return null;
			return s.Trim();
		}

		/// <summary>
		/// Covenience method for string.Format()
		/// </summary>
		/// <param name="s"></param>
		/// <param name="values"></param>
		/// <returns></returns>
		public static string Format(this string s, params object[] values)
		{
			return string.Format(s, values);
		}

		/// <summary>
		/// Returns a Base64 encoded message of the input string
		/// </summary>
		/// <param name="data">The string to encode</param>
		/// <returns></returns>
		public static string Base64Encode(this string s)
		{
			if (s == null)
				return null;
			byte[] encData_byte = new byte[s.Length];
			encData_byte = System.Text.Encoding.UTF8.GetBytes(s);
			string encodedData = Convert.ToBase64String(encData_byte);
			return encodedData;
		}

		/// <summary>
		/// Returns a Base64 decoded message of the input string
		/// </summary>
		/// <param name="s"></param>
		/// <returns></returns>
		public static string Base64Decode(this string s)
		{
			if (s == null)
				return null;
			System.Text.UTF8Encoding encoder = new System.Text.UTF8Encoding();
			System.Text.Decoder utf8Decode = encoder.GetDecoder();

			byte[] todecode_byte = Convert.FromBase64String(s);
			int charCount = utf8Decode.GetCharCount(todecode_byte, 0, todecode_byte.Length);
			char[] decoded_char = new char[charCount];
			utf8Decode.GetChars(todecode_byte, 0, todecode_byte.Length, decoded_char, 0);
			string result = new String(decoded_char);
			return result;
		}

		/// <summary>
		/// Returns the string stripped of all characters that are not digits.
		/// </summary>
		/// <param name="s"></param>
		/// <returns></returns>
		public static string DigitsOnly(this string s)
		{
			if (s.IsNullOrEmpty())
				return s;
			StringBuilder result = new StringBuilder();
			foreach (char c in s)
				if (char.IsDigit(c))
					result.Append(c);
			return result.ToString();
		}

		/// <summary>
		/// Determines if this string is one of C#'s reserved keyword.
		/// </summary>
		/// <param name="s"></param>
		/// <returns></returns>
		public static bool IsReservedKeyword(this string s)
		{
			return new[]
			{
				"abstract", "as", "base", "bool", "break", "byte", "case", "catch", "char", "checked", "class",
				"const", "continue", "decimal", "default", "delegate", "do", "double", "else", "enum", "event",
				"explicit", "extern", "false", "finally", "fixed", "float", "for", "foreach", "goto", "if",
				"implicit", "in", "int", "interface", "internal", "is", "lock", "long", "namespace", "new",
				"null", "object", "operator", "out", "override", "params", "private", "protected", "public",
				"readonly", "ref", "return", "sbyte", "sealed", "short", "sizeof", "stackalloc", "static",
				"string", "struct", "switch", "this", "throw", "true", "try", "typeof", "uint", "ulong",
				"unchecked", "unsafe", "ushort", "using", "virtual", "volatile", "void", "while"
			}.Contains(s);
		}

		/// <summary>
		/// Returns the caption for a Camel Case string, following the rules:
		/// - a series of capital letters will remain together
		/// - if a series of captial letter is followed by a lower case, the last capital will be attached to the next word
		/// - numbers will be separated from letters
		/// </summary>
		/// <param name="s"></param>
		/// <returns></returns>
		public static string ToCaption(this string s)
		{
			if (s == null)
				return null;
			bool wasCap = false;
			bool wasNbr = false;
			StringBuilder sb = new StringBuilder();
			int index = 0;
			foreach (char c in s)
			{
				char nextChar = index < s.Length - 1 ? s[index + 1] : ' ';
				if (index > 0 && char.IsUpper(c))
				{
					if (!wasCap)
						sb.Append(" ");
					else if (char.IsLower(nextChar))
						sb.Append(" ");
				}
				if (index > 0 && char.IsNumber(c) && !wasNbr)
					sb.Append(" ");
				wasCap = char.IsUpper(c);
				wasNbr = char.IsNumber(c);
				sb.Append(c);
				index++;
			}
			return sb.ToString();
		}

		/// <summary>
		/// Returns the given string trimmed to the prescribed max length
		/// </summary>
		/// <param name="s"></param>
		/// <param name="maxLength">The maximum length of the string. If the string is longer, it will be trimmed to the maximum length, including an added ellipse.</param>
		/// <returns></returns>
		public static string TrimmedAt(this string s, int maxLength)
		{
			if (s == null)
				return null;
			if (maxLength < 1)
				return s;
			string newString = s;
			if (s.Length > maxLength)
				newString = s.Substring(0, maxLength - 1) + "…";
			return newString;
		}

		/// <summary>
		/// Returns the given string trimmed to the prescribed max length
		/// </summary>
		/// <param name="s"></param>
		/// <param name="maxLength">The maximum length of the string. If the string is longer, it will be trimmed to the maximum length, including an added ellipse.</param>
		/// <returns></returns>
		public static string CodedOrTrimmedAt(this string s, int maxLength)
		{
			if (s.IndexOf('|') > 0)
				return s.SubstringTo("|", false);
			if (maxLength < 1)
				return s;
			string newString = s;
			if (s.Length > maxLength)
				newString = s.Substring(0, maxLength - 1).Trim() + "…";
			return newString;
		}

		/// <summary>
		/// Returns the given string trimmed to the prescribed max length
		/// </summary>
		/// <param name="s"></param>
		/// <param name="maxLength">The maximum length of the string. If the string is longer, it will be trimmed to the maximum length, including an added ellipse.</param>
		/// <returns></returns>
		public static string AfterCode(this string s, int maxLength)
		{
			if (s.IndexOf('|') > 0)
				return s.SubstringFrom("|", false);
			if (maxLength < 1)
				return s;
			string newString = s;
			if (s.Length > maxLength)
				newString = s.Substring(0, maxLength - 1).Trim() + "…";
			return newString;
		}

		/// <summary>
		/// Parses a string in format "MM/YY" to the date at the end of the specified month and year
		/// </summary>
		/// <param name="mmyy"></param>
		/// <returns></returns>
		public static DateTime ParseToDate(this string mmyy)
		{
			if (mmyy == null)
				throw new Exception("No data to parse");
			string[] bits = mmyy.Split('/');
			if (bits.Length != 2)
				throw new Exception("Invalid format");
			int month = int.Parse(bits[0]);
			int year = 2000 + int.Parse(bits[1]);
			return new DateTime(year, month, 1).AddMonths(2).AddDays(-1);
		}

		#region Substring Extensions
		/// <summary>
		/// Returns a substring from the start of the string up to the first occurence of the given end.
		/// The end is not included.  If the given end is not found then the entire string is returned.
		/// </summary>
		/// <param name="s"></param>
		/// <param name="end"></param>
		/// <returns></returns>
		public static string SubstringTo(this string s, string end)
		{
			return SubstringTo(s, end, false);
		}

		/// <summary>
		/// Returns a substring from the start of the string up to the first occurence of the given end.
		/// If the given end is not found then the entire string is returned.
		/// If includeEnd is set to true then the end will be included as well.
		/// </summary>
		/// <param name="s"></param>
		/// <param name="end"></param>
		/// <param name="includeEnd"></param>
		/// <returns></returns>
		public static string SubstringTo(this string s, string end, bool includeEnd)
		{
			if (s == null)
				return null;
			int index = s.IndexOf(end);
			if (index == -1) return s;
			if (includeEnd) index += end.Length;
			return s.Substring(0, index);
		}

		/// <summary>
		/// Returns a substring from the first occurence of the given start to the end of the string.
		/// The start is not included.  If the given start is not found then the entire string is returned.
		/// </summary>
		/// <param name="s"></param>
		/// <param name="start"></param>
		/// <returns></returns>
		public static string SubstringFrom(this string s, string start)
		{
			return SubstringFrom(s, start, false);
		}

		/// <summary>
		/// Returns a substring from the first occurence of the given start to the end of the string.
		/// If includeStart is set to true then the start will be included as well.
		/// If the given start is not found then the entire string is returned.
		/// </summary>
		/// <param name="s"></param>
		/// <param name="start"></param>
		/// <param name="includeStart"></param>
		/// <returns></returns>
		public static string SubstringFrom(this string s, string start, bool includeStart)
		{
			if (s == null)
				return null;
			int index = s.IndexOf(start);
			if (index == -1) return s;
			if (!includeStart) index += start.Length;
			return s.Substring(index);
		}

		/// <summary>
		/// Returns a substring from the start of the string up to the last occurence of the given end.
		/// The end is not included.  If the given end is not found then the entire string is returned.
		/// </summary>
		/// <param name="s"></param>
		/// <param name="end"></param>
		/// <returns></returns>
		public static string SubstringToLast(this string s, string end)
		{
			return SubstringToLast(s, end, false);
		}

		/// <summary>
		/// Returns a substring from the start of the string up to the last occurence of the given end.
		/// If includeEnd is set to true then the end will be included as well.
		/// If the given end is not found then the entire string is returned.
		/// </summary>
		/// <param name="s"></param>
		/// <param name="end"></param>
		/// <param name="includeEnd"></param>
		/// <returns></returns>
		public static string SubstringToLast(this string s, string end, bool includeEnd)
		{
			int index = s.LastIndexOf(end);
			if (index == -1) return s;
			if (includeEnd) index += end.Length;
			return s.Substring(0, index);
		}

		/// <summary>
		/// Returns a substring from the last occurence of the given start to the end of the string.
		/// The start is not included.  If the given start is not found then the entire string is returned.
		/// </summary>
		/// <param name="s"></param>
		/// <param name="start"></param>
		/// <returns></returns>
		public static string SubstringFromLast(this string s, string start)
		{
			return SubstringFromLast(s, start, false);
		}

		/// <summary>
		/// Returns a substring from the last occurence of the given start to the end of the string.
		/// If includeStart is set to true then the start will be included as well.
		/// If the given start is not found then the entire string is returned.
		/// </summary>
		/// <param name="s"></param>
		/// <param name="start"></param>
		/// <param name="includeStart"></param>
		/// <returns></returns>
		public static string SubstringFromLast(this string s, string start, bool includeStart)
		{
			if (s == null)
				return null;
			int index = s.LastIndexOf(start);
			if (index == -1) return s;
			if (!includeStart) index += start.Length;
			return s.Substring(index);
		}

		/// <summary>
		/// Returns a substring from the first occurance of the given start to
		/// the first occurance of the given end.
		/// If the given start or end are not found string.Empty is returned.
		/// If the given start is the same or after the given end string.Empty is returned
		/// </summary>
		/// <param name="s"></param>
		/// <param name="start"></param>
		/// <param name="end"></param>
		/// <returns></returns>
		public static string SubstringBetween(this string s, string start, string end)
		{
			if (s == null)
				return null;
			if (s.IndexOf(start) == -1 || s.IndexOf(end) == -1)
				return string.Empty;
			if (s.IndexOf(start) >= s.IndexOf(end))
				return string.Empty;
			return s.SubstringFrom(start).SubstringTo(end);
		}
		#endregion

		/// <summary>
		/// Trims the html content provided by parsing out the tag and considering the text only.
		/// Additionally, the 
		/// </summary>
		/// <param name="html"></param>
		/// <param name="length"></param>
		/// <returns></returns>
		public static string TrimHtml(this string html, int length)
		{
			if (html.IsNullOrEmpty())
				return null;
			if (html.Length < length)
				return html;
			StringBuilder output = new StringBuilder();
			Stack<string> tags = new Stack<string>();
			List<string> words = new List<string>();
			string buffer = "";
			string mode = null;
			foreach (char c in html)
			{
				switch (c)
				{
					case '<':
						buffer = "";
						mode = "tag opening";
						break;
					case '>':
						if (mode == "tag opening")
							tags.Push(buffer);
						mode = "text";
						break;
					case '/':
						if (mode == "tag opening")
							mode = "tag closing";
						break;
					case ' ':
						if (mode == "tag opening")
						{
							tags.Push(buffer);
							mode = "tag attribute";
						}
						if (mode == "text" && output.Length > length)
						{
							output.Append("…");
							while (tags.Count > 0)
							{
								string tag = tags.Pop();
								output.AppendFormat("</{0}>", tag);
							}
							return output.ToString();
						}
						break;
					default:
						buffer += c.ToString();
						break;
				}
				output.Append(c.ToString());
			}
			return output.ToString();
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="s"></param>
		/// <returns></returns>
		public static string EscapeHtml(this string s)
		{
			if (s == null)
				return null;
			return s.Replace("<", "[[").Replace(">", "]]");
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="s"></param>
		/// <returns></returns>
		public static string UnescapeHtml(this string s)
		{
			if (s == null)
				return null;
			return s.Replace("[[", "<").Replace("]]", ">");
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="ip"></param>
		/// <returns></returns>
		public static long TransformIP(this string ip)
		{
			if (ip.IsNullOrEmpty())
				return 0;
			long vn = 0;
			try
			{
				string[] bits = ip.Split('.');
				vn = int.Parse(bits[3]);
				vn += int.Parse(bits[2]) * 255;
				vn += int.Parse(bits[1]) * 255 * 255;
				vn += int.Parse(bits[0]) * 255 * 255 * 255;
			}
			catch
			{
				vn = -1;
			}
			return vn;
		}

		/// <summary>
		/// Converts a string containing 10 digits into a phone number in format (xxx) xxx-xxxx
		/// </summary>
		/// <param name="s"></param>
		/// <returns></returns>
		public static string ToPhoneNumber(this string s)
		{
			if (s == null)
				return null;
			string number = s.DigitsOnly();
			if (number.Length != 10)
				return null;
			return string.Format("({0}) {1}-{2}", number.Substring(0, 3), number.Substring(3, 3), number.Substring(6));
		}

		/// <summary>
		/// Converts a string an email address to lower case
		/// </summary>
		/// <param name="s"></param>
		/// <returns></returns>
		public static string ToEmailAddress(this string s)
		{
			if (s.IsNullOrEmpty())
				return null;
			s = s.Trim();
			if (s.IndexOf('@') < 0)
				return "Error [missing @]" + s;
			if (s.Split('@').Length > 2)
				return "Error [too many @]" + s;
			return s.Trim().ToLower();
		}

		/// <summary>
		/// Converts a string containing 5 or 9 digits into a zip code in format xxxxx-xxxx
		/// </summary>
		/// <param name="s"></param>
		/// <returns></returns>
		public static string ToZipCode(this string s)
		{
			if (s == null)
				return null;
			string number = s.DigitsOnly();
			if (number.Length == 0)
				return null;
			if (number.Length < 5)
				return number.PadRight(5, 'x');
			if (number.Length == 5)
				return number;
			if (number.Length < 9)
				return string.Format("{0}-{1}", number.Substring(0, 5), number.Substring(5)).PadRight(10, 'x');
			return string.Format("{0}-{1}", number.Substring(0, 5), number.Substring(5));
		}

		/// <summary>
		/// Converts a string containing 9 digits into a zip code in format xxx-xx-xxxx
		/// </summary>
		/// <param name="s"></param>
		/// <returns></returns>
		public static string ToSSN(this string s)
		{
			if (s == null)
				return null;
			string number = s.DigitsOnly();
			if (number.Length < 9)
				return null;
			return string.Format("{0}-{1}-{2}", number.Substring(0, 3), number.Substring(3, 2), number.Substring(5));
		}

		/// <summary>
		/// Converts a string containing 9 digits into a zip code in format xxx-xx-xxxx
		/// </summary>
		/// <param name="s"></param>
		/// <returns></returns>
		public static string ToSSNx(this string s)
		{
			if (s == null)
				return null;
			string number = s.DigitsOnly();
			if (number.Length > 9)
				return null;
			if (number.Length < 9)
				number = number.PadLeft(9, 'x');
			return string.Format("{0}-{1}-{2}", number.Substring(0, 3), number.Substring(3, 2), number.Substring(5));
		}

		/// <summary>
		/// Converts a string containing 9 digits into a zip code in format xxx-xx-xxxx
		/// </summary>
		/// <param name="s"></param>
		/// <returns></returns>
		public static string ToEIN(this string s)
		{
			if (s == null)
				return null;
			string number = s.DigitsOnly();
			if (number.Length < 9)
				return null;
			return string.Format("{0}-{1}", number.Substring(0, 3), number.Substring(3));
		}

		/// <summary>
		/// Converts a string containing 9 digits into a zip code in format xxx-xx-xxxx
		/// </summary>
		/// <param name="s"></param>
		/// <returns></returns>
		public static string ToEINx(this string s)
		{
			if (s == null)
				return null;
			string number = s.DigitsOnly();
			if (number.Length > 9)
				return null;
			if (number.Length < 9)
				number = number.PadLeft(9, 'x');
			return string.Format("{0}-{1}", number.Substring(0, 2), number.Substring(2));
		}

		/// <summary>
		/// Formats a string according to the format string and using the substrings of prescribed length in the array, starting at position 0.
		/// </summary>
		/// <param name="s"></param>
		/// <param name="format">A valid format string, as used in string.Format</param>
		/// <param name="lengths">An array of string length</param>
		/// <returns></returns>
		public static string ChunkFormat(this string s, string format, List<int> lengths)
		{
			if (s == null)
				return null;
			try
			{
				string[] args = new string[lengths.Count];
				int start = 0;
				for (int i = 0; i < lengths.Count; i++)
				{
					args[i] = s.Substring(start, lengths[i]);
					start += lengths[i];
				}
				return string.Format(format, args);
			}
			catch
			{
				return s;
			}
		}

		/// <summary>
		/// Replaces New Lines with <br/>
		/// </summary>
		/// <param name="s"></param>
		/// <returns></returns>
		public static string ToHtml(this string s)
		{
			if (s == null)
				return null;
			return s
				.Replace(Environment.NewLine, "<br/>");
		}

		/// <summary>
		/// Transforms a string containing digits into a phone number in the format (000) 000-0000. If more digits are present, they will available in the extension
		/// </summary>
		/// <param name="s">the raw string</param>
		/// <param name="extension">the extension to be returned</param>
		/// <returns>the formated phone number</returns>
		public static string FormatPhoneNumber(this string s, out string extension)
		{
			extension = null;
			if (s == null)
				return null;
			string digits = s.DigitsOnly();
			if (digits.Length < 10)
				throw new Exception("Not enought digits");
			if (digits.Length > 10)
				extension = digits.Substring(10);
			return string.Format("({0}) {1}-{2}", digits.Substring(0, 3), digits.Substring(3, 3), digits.Substring(6, 4));
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="s"></param>
		/// <returns></returns>
		public static bool IsGuid(this string s)
		{
			if (s == null)
				return false;
			string[] bits = s.Split('-');
			if (bits.Length != 5)
				return false;
			if (bits[0].Length != 8)
				return false;
			if (bits[1].Length != 4)
				return false;
			if (bits[2].Length != 4)
				return false;
			if (bits[3].Length != 4)
				return false;
			if (bits[4].Length != 12)
				return false;
			string chars = s.Replace("-", "").ToLower();
			List<char> hexadecimal = new List<char>() { 'a', 'b', 'c', 'd', 'e', 'f' };
			foreach (char c in chars)
			{
				if (!char.IsDigit(c) && !hexadecimal.Contains(c))
					return false;
			}
			return true;
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="s"></param>
		/// <returns></returns>
		public static System.Net.Mail.MailAddress ToMailAddress(this string s)
		{
			if (s == null)
				return null;
			if (s.IndexOf("<") < 0)
			{
				return new System.Net.Mail.MailAddress(s);
			}
			else
			{
				string name = s.SubstringTo("<", false).Trim();
				string email = s.SubstringFrom("<", false).Trim(' ', '>');
				return new System.Net.Mail.MailAddress(email, name);
			}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="s"></param>
		/// <returns></returns>
		public static IEnumerable<System.Net.Mail.MailAddress> ToEmailAddresses(this string s)
		{
			if (s == null)
				yield return null;
			else
			{
				string[] addresses = s.Split(',');
				foreach (string address in addresses)
				{
					yield return address.ToMailAddress();
				}
			}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="s"></param>
		/// <returns></returns>
		public static Dictionary<string, string> ToNameValuePairs(this string s)
		{
			if (s == null)
				return null;
			Dictionary<string, string> nameValuePairs = new Dictionary<string, string>();
			string[] bits = s.Split('&');
			foreach (string bit in bits)
			{
				string[] pair = bit.Split('=');
				if (pair.Length == 2)
					nameValuePairs.Add(pair[0], pair[1]);
			}
			return nameValuePairs;
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="s"></param>
		/// <returns></returns>
		public static DateTime? GetTimeNullable(this string s)
		{
			if (s.IsNullOrEmpty())
				return null;
			string[] bits = s.Split(':');
			DateTime time = new DateTime();
			int hours = 0;
			if (int.TryParse(bits[0].Trim(), out hours))
			{
				time = time.AddHours(hours);
				int minutes = 0;
				if (bits.Length > 1 && int.TryParse(bits[1].Trim(), out minutes))
				{
					time = time.AddMinutes(minutes);
				}
			}
			return time;
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="s"></param>
		/// <returns></returns>
		public static DateTime GetTime(this string s)
		{
			if (s.IsNullOrEmpty())
				return new DateTime();
			string[] bits = s.Split(':');
			DateTime time = new DateTime();
			int hours = 0;
			if (int.TryParse(bits[0].Trim(), out hours))
			{
				time = time.AddHours(hours);
				int minutes = 0;
				if (bits.Length > 1 && int.TryParse(bits[1].Trim(), out minutes))
				{
					time = time.AddMinutes(minutes);
				}
			}
			return time;
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="s"></param>
		/// <returns></returns>
		public static string ObscurePassword(this string s)
		{
			if (s.IsNullOrEmpty())
				return "●●●●";
			return "".PadLeft(s.Length, '●');
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="s"></param>
		/// <returns></returns>
		public static string FormatMSST(this float s)
		{
			try
			{
				int minutes = (int)s / 60;
				int seconds = (int)s % 60;
				int tenths = (int)((s - (int)s) * 10);
				return string.Format("{0}:{1:00}.{2}", minutes, seconds, tenths);
			}
			catch
			{
				return "0:00.0";
			}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="s"></param>
		/// <returns></returns>
		public static IEnumerable<NameValuePair> ParseNameValuePairs(this string s)
		{
			s = s.Trim('[', ']');
			string[] bits = s.Split('{');
			foreach (string pair in bits)
			{
				if (pair.IndexOf(',') < 0)
					continue;
				string[] nvp = pair.Trim('}', ',', ' ').Split(',');
				yield return new NameValuePair() { Name = nvp[0].SubstringFrom(":").Trim('"'), Value = nvp[1].SubstringFrom(":").Trim('"') };
			}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="s"></param>
		/// <returns></returns>
		public static string ToPascalCase(this string s)
		{
			var result = new StringBuilder();
			var nonWordChars = new Regex(@"[^a-zA-Z0-9]+");
			var tokens = nonWordChars.Split(s);
			foreach (var token in tokens)
			{
				result.Append(PascalCaseSingleWord(token));
			}

			return result.ToString();
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="s"></param>
		/// <returns></returns>
		static string PascalCaseSingleWord(string s)
		{
			var match = Regex.Match(s, @"^(?<word>\d+|^[a-z]+|[A-Z]+|[A-Z][a-z]+|\d[a-z]+)+$");
			var groups = match.Groups["word"];

			var textInfo = Thread.CurrentThread.CurrentCulture.TextInfo;
			var result = new StringBuilder();
			foreach (var capture in groups.Captures.Cast<Capture>())
			{
				result.Append(textInfo.ToTitleCase(capture.Value.ToLower()));
			}
			return result.ToString();
		}

		public class NameValuePair
		{
			public string Name;
			public string Value;
		}
	}
}
