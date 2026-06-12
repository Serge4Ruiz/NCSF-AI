using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Core
{
	public static class EnumerableHelper
	{
		/// <summary>
		/// Applies the specified Action to each item in the collection.
		/// </summary>
		/// <typeparam name="TSource"></typeparam>
		/// <param name="source"></param>
		/// <param name="action"></param>
		public static void ForEach<TSource>(this IEnumerable<TSource> source, Action<TSource> action)
		{
			foreach (TSource o in source)
				action(o);
		}

		/// <summary>
		/// Gathers the given elements recursively with related elements of the same type guided by the relator which defines that relationship.
		/// </summary>
		/// <typeparam name="TSource"></typeparam>
		/// <param name="source"></param>
		/// <param name="selector">Defines the relationship.</param>
		/// <returns></returns>
		public static IEnumerable<TSource> IncludeRelatives<TSource>(this IEnumerable<TSource> source, Func<TSource, TSource> relator) where TSource : class
		{
			IEnumerable<TSource> children = source.Select(relator).Where(child => child != null);
			return children.Any() ? source.Concat(children.IncludeRelatives(relator)) : source;
		}

		/// <summary>
		/// Gathers the given elements recursively with related elements of the same type guided by the relator which defines that relationship.
		/// </summary>
		/// <typeparam name="TSource"></typeparam>
		/// <param name="source"></param>
		/// <param name="selector">Defines the relationship.</param>
		/// <returns></returns>
		public static IEnumerable<TSource> IncludeRelatives<TSource>(this IEnumerable<TSource> source, Func<TSource, IEnumerable<TSource>> relator) where TSource : class
		{
			IEnumerable<TSource> children = source.SelectMany(relator).Where(child => child != null);
			return children.Any() ? source.Concat(children.IncludeRelatives(relator)) : source;
		}

		/// <summary>
		/// Gathers the given elements recursively with related elements of the same type guided by the relator which defines that relationship.
		/// </summary>
		/// <typeparam name="TSource"></typeparam>
		/// <param name="source"></param>
		/// <param name="relator">Defines the relationship.</param>
		/// <param name="predicate">Defines which relatives and their brances should be excluded.</param>
		/// <returns></returns>
		public static IEnumerable<TSource> IncludeRelatives<TSource>(this IEnumerable<TSource> source, Func<TSource, TSource> relator, Func<TSource, bool> predicate) where TSource : class
		{
			IEnumerable<TSource> children = source.Select(relator).Where(child => child != null).Where(predicate);
			return children.Any() ? source.Concat(children.IncludeRelatives(relator, predicate)) : source;
		}

		/// <summary>
		/// Gathers the given elements recursively with related elements of the same type guided by the relator which defines that relationship.
		/// </summary>
		/// <typeparam name="TSource"></typeparam>
		/// <param name="source"></param>
		/// <param name="relator">Defines the relationship.</param>
		/// <param name="predicate">Defines which relatives and their brances should be excluded.</param>
		/// <returns></returns>
		public static IEnumerable<TSource> IncludeRelatives<TSource>(this IEnumerable<TSource> source, Func<TSource, IEnumerable<TSource>> relator, Func<TSource, bool> predicate) where TSource : class
		{
			IEnumerable<TSource> children = source.SelectMany(relator).Where(child => child != null).Where(predicate);
			return children.Any() ? source.Concat(children.IncludeRelatives(relator, predicate)) : source;
		}

		/// <summary>
		/// Calls ToString() on each item in the collection and returns a string of all results.
		/// </summary>
		/// <typeparam name="TSource"></typeparam>
		/// <param name="source"></param>
		/// <returns></returns>
		public static string ContentsToString<TSource>(this IEnumerable<TSource> source)
		{
			StringBuilder sb = new StringBuilder();
			foreach (TSource item in source)
				sb.AppendLine(item.ToString());
			return sb.ToString();
		}

		/// <summary>
		/// Determines whether two sequences are equal by comparing their elements by using a specified
		/// function to determine equality.
		/// </summary>
		/// <typeparam name="TSource"></typeparam>
		/// <param name="source"></param>
		/// <param name="second">An IEnumerable to compare to the first sequence.</param>
		/// <param name="equalsFunc">The function to determine equality.</param>
		/// <returns></returns>
		public static bool SequenceEqual<TSource>(this IEnumerable<TSource> source, IEnumerable<TSource> second, Func<TSource, TSource, bool> equalsFunc)
		{
			if (source.Count() != second.Count())
				return false;

			for (int index = 0; index < source.Count(); index++)
				if (!equalsFunc(source.ElementAt(index), second.ElementAt(index)))
					return false;

			return true;
		}

		/// <summary>
		/// Returns distinct elements from a sequence by using a specified function to determine equality.
		/// </summary>
		/// <typeparam name="TSource"></typeparam>
		/// <param name="source"></param>
		/// <param name="equalsFunc">The function to determine equality.</param>
		/// <returns></returns>
		public static IEnumerable<TSource> Distinct<TSource>(this IEnumerable<TSource> source, Func<TSource, TSource, bool> equalsFunc)
		{
			List<TSource> distinctList = new List<TSource>();
			foreach (TSource item in source)
				if (!distinctList.Any(otherItem => equalsFunc(item, otherItem)))
				{
					distinctList.Add(item);
					yield return item;
				}
		}

		/// <summary>
		/// Produces the set interesection of two sequences by using a function to compare values.
		/// </summary>
		/// <typeparam name="TSource"></typeparam>
		/// <param name="source"></param>
		/// <param name="second">An System.Collections.Generics.IEnumerable whose distinct elements that also appear in the first sequence will be returned.</param>
		/// <param name="equalsFunc">The function to determine equality.</param>
		/// <returns></returns>
		public static IEnumerable<TSource> Intersect<TSource>(this IEnumerable<TSource> source, IEnumerable<TSource> second, Func<TSource, TSource, bool> equalsFunc)
		{
			return source.Where(item1 => second.Any(item2 => equalsFunc(item1, item2)));
		}

		/// <summary>
		/// Concatenates a sequence and an additional item.
		/// </summary>
		/// <typeparam name="TSource"></typeparam>
		/// <param name="source"></param>
		/// <param name="second">The item to concatenate to the first sequence.</param>
		/// <returns></returns>
		public static IEnumerable<TSource> Concat<TSource>(this IEnumerable<TSource> source, TSource second)
		{
			return source.Concat(second, false);
		}

		/// <summary>
		/// Concatenates a sequence and an additional item.  The additional item can optionally be inserted
		/// first instead of at the end.
		/// </summary>
		/// <typeparam name="TSource"></typeparam>
		/// <param name="list"></param>
		/// <param name="second">The item to concatenate to the first sequence.</param>
		/// <param name="itemFirst">Determines if the item should be inserted before the first sequence.</param>
		/// <returns></returns>
		public static IEnumerable<TSource> Concat<TSource>(this IEnumerable<TSource> source, TSource second, bool itemFirst)
		{
			return itemFirst ? new List<TSource> { second }.Concat(source) : source.Concat(new List<TSource> { second });
		}

		/// <summary>
		/// Produces the set union of two sequences by using a specified function to determine equality.
		/// </summary>
		/// <typeparam name="TSource"></typeparam>
		/// <param name="source"></param>
		/// <param name="second">An System.Collections.Generic.IEnumerable whose distinct elements form the second set for the union.</param>
		/// <param name="equalsFunc">The function to determine equality.</param>
		/// <returns></returns>
		public static IEnumerable<TSource> Union<TSource>(this IEnumerable<TSource> source, IEnumerable<TSource> second, Func<TSource, TSource, bool> equalsFunc)
		{
			return source.Concat(second.Where(item2 => source.All(item1 => !equalsFunc(item1, item2))));
		}

		/// <summary>
		/// Produces the set union of a sequence and an additional item by using the default equality comparer.
		/// </summary>
		/// <typeparam name="TSource"></typeparam>
		/// <param name="source"></param>
		/// <param name="second">An item which if distinct will form the second set for the union.</param>
		/// <returns></returns>
		public static IEnumerable<TSource> Union<TSource>(this IEnumerable<TSource> source, TSource second)
		{
			return source.Union(new List<TSource> { second });
		}

		/// <summary>
		/// Produces the set union of a sequence and an additional item by using a specified IEqualityComparer.
		/// </summary>
		/// <typeparam name="TSource"></typeparam>
		/// <param name="source"></param>
		/// <param name="second">An item which if distinct will form the second set for the union.</param>
		/// <param name="comparer">The IEqualityComparer to compare values.</param>
		/// <returns></returns>
		public static IEnumerable<TSource> Union<TSource>(this IEnumerable<TSource> source, TSource second, IEqualityComparer<TSource> comparer)
		{
			return source.Union(new List<TSource> { second }, comparer);
		}

		/// <summary>
		/// Produces the set union of a sequence and an additional item by using a specified function to determine equality.
		/// </summary>
		/// <typeparam name="TSource"></typeparam>
		/// <param name="source"></param>
		/// <param name="second">An item which if distinct will form the second set for the union.</param>
		/// <param name="equalsFunc">The function to determine equality.</param>
		/// <returns></returns>
		public static IEnumerable<TSource> Union<TSource>(this IEnumerable<TSource> source, TSource second, Func<TSource, TSource, bool> equalsFunc)
		{
			return source.Union(new List<TSource> { second }, equalsFunc);
		}

		/// <summary>
		/// Produces the set differences of two sequences by using a specified function to compare values.
		/// </summary>
		/// <typeparam name="TSource"></typeparam>
		/// <param name="source"></param>
		/// <param name="second">An System.Collections.Generic.IEnumerable whose elements that also occur in the first sequence will cause those elements to be removed from the return sequence.</param>
		/// <param name="equalsFunc">The function to determine equality.</param>
		/// <returns></returns>
		public static IEnumerable<TSource> Except<TSource>(this IEnumerable<TSource> source, IEnumerable<TSource> second, Func<TSource, TSource, bool> equalsFunc)
		{
			return source.Where(item1 => second.All(item2 => !equalsFunc(item1, item2)));
		}

		/// <summary>
		/// Produces the set differences of a sequence and an additional item by using the default equality comparer to compare values.
		/// </summary>
		/// <typeparam name="TSource"></typeparam>
		/// <param name="source"></param>
		/// <param name="second">An item whose presence in the first sequence will cause that element to be removed from the returned sequence.</param>
		/// <returns></returns>
		public static IEnumerable<TSource> Except<TSource>(this IEnumerable<TSource> source, TSource second)
		{
			return source.Except(new List<TSource> { second });
		}

		/// <summary>
		/// Produces the set differences of a sequence and an additional item by using a specified IEqualityComparer to compare values.
		/// </summary>
		/// <typeparam name="TSource"></typeparam>
		/// <param name="source"></param>
		/// <param name="second">An item whose presence in the first sequence will cause that element to be removed from the returned sequence.</param>
		/// <param name="comparer">The IEqualityComparer to compare values.</param>
		/// <returns></returns>
		public static IEnumerable<TSource> Except<TSource>(this IEnumerable<TSource> source, TSource second, IEqualityComparer<TSource> comparer)
		{
			return source.Except(new List<TSource> { second }, comparer);
		}

		/// <summary>
		/// Produces the set differences of a sequence and an additional item by using a specified function to compare values.
		/// </summary>
		/// <typeparam name="TSource"></typeparam>
		/// <param name="source"></param>
		/// <param name="second">An item whose presence in the first sequence will cause that element to be removed from the returned sequence.</param>
		/// <param name="equalsFunc">The function to determine equality.</param>
		/// <returns></returns>
		public static IEnumerable<TSource> Except<TSource>(this IEnumerable<TSource> source, TSource second, Func<TSource, TSource, bool> equalsFunc)
		{
			return source.Except(new List<TSource> { second }, equalsFunc);
		}
	}
}
