using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Reflection;
using System.Data;
using NCSF.Portal.CommonLayer.Core.Extensions;

namespace NCSF.Portal.CommonLayer.Core
{
	public static class TypeHelper
	{
		/// <summary>
		/// 
		/// </summary>
		/// <typeparam name="T"></typeparam>
		/// <param name="type"></param>
		/// <param name="memberName"></param>
		/// <returns></returns>
		public static T GetCustomAttribute<T>(this Type type, string memberName) where T : Attribute
		{
			return type.GetMember(memberName).First().GetCustomAttribute<T>();
		}

		/// <summary>
		/// 
		/// </summary>
		/// <typeparam name="T"></typeparam>
		/// <param name="memberInfo"></param>
		/// <returns></returns>
		public static T GetCustomAttribute<T>(this MemberInfo memberInfo) where T : Attribute
		{
			return (T)Attribute.GetCustomAttribute(memberInfo, typeof(T));
		}

		/// <summary>
		/// Returns the Type.Name property converted to its primitive version (Int32 -> int) when
		/// applicable.  Otherwise, the value of the Type.Name property is returned.
		/// </summary>
		/// <param name="type"></param>
		/// <returns></returns>
		public static string GetPrimitiveName(this Type type)
		{
			switch (type.Name.ToLower())
			{
				case "boolean": return "bool";
				case "byte": return "byte";
				case "int16": return "short";
				case "int32": return "int";
				case "int64": return "long";
				case "decimal": return "decimal";
				case "single": return "float";
				case "double": return "double";
				case "char": return "char";
				case "string": return "string";
				default: return type.Name;
			}
		}

		/// <summary>
		/// Returns the corresponding SqlDbType for this Type, or SqlDbType.VarChar if none is found.
		/// </summary>
		/// <param name="type"></param>
		/// <returns></returns>
		public static SqlDbType GetSqlDbType(this Type type)
		{
			switch (type.GetPrimitiveName().ToLower())
			{
				case "bool": return SqlDbType.Bit;
				case "short": return SqlDbType.SmallInt;
				case "int": return SqlDbType.Int;
				case "long": return SqlDbType.BigInt;
				case "decimal": return SqlDbType.Decimal;
				case "double": return SqlDbType.Float;
				case "datetime": return SqlDbType.DateTime;
				case "string": return SqlDbType.VarChar;
				default: return SqlDbType.VarChar;
			}
		}

		/// <summary>
		/// Determines whether this type is, extends, or implements the given masterType.  This is a
		/// wrapper around Type's IsAssignableFrom() which I always find confusing.
		/// </summary>
		/// <param name="type"></param>
		/// <param name="masterType"></param>
		/// <returns></returns>
		public static bool IsExtendsOrImplements(this Type type, Type masterType)
		{
			return masterType.IsAssignableFrom(type);
		}

		/// <summary>
		/// Determines whether this type is of the provided generic type definition.
		/// </summary>
		/// <param name="type"></param>
		/// <param name="genericTypeDefinition"></param>
		/// <returns></returns>
		public static bool IsOfGenericTypeDefinition(this Type type, Type genericTypeDefinition)
		{
			return type.IsOfGenericTypeDefinition(genericTypeDefinition, false);
		}

		/// <summary>
		/// Determines whether this type is of the provided generic type definition.  If extensive is set to
		/// true then interfaces and base classes will be checked as well.
		/// </summary>
		/// <param name="type"></param>
		/// <param name="genericTypeDefinition"></param>
		/// <param name="extensive">Designates whether interfaces and base classes should be checked as well.</param>
		/// <returns></returns>
		public static bool IsOfGenericTypeDefinition(this Type type, Type genericTypeDefinition, bool extensive)
		{
			if (!extensive)
				return type.IsGenericType && type.GetGenericTypeDefinition() == genericTypeDefinition;

			return type.FindGenericTypeImplementation(genericTypeDefinition) != null;
		}

		/// <summary>
		/// Finds the generic type implementation for the provided generic type definition on the given type.
		/// </summary>
		/// <param name="type"></param>
		/// <param name="genericTypeDefinition"></param>
		/// <returns></returns>
		public static Type FindGenericTypeImplementation(this Type type, Type genericTypeDefinition)
		{
			if (!genericTypeDefinition.IsGenericTypeDefinition)
				return null;

			Queue<Type> types = new Queue<Type>(type.GetInterfaces().Concat(type));
			while (types.Count > 0)
			{
				Type current = types.Dequeue();
				if (current.IsOfGenericTypeDefinition(genericTypeDefinition))
					return current;

				if (current.BaseType != null)
					types.Enqueue(current.BaseType);
			}

			return null;
		}

		/// <summary>
		/// Creates an instance of this type while bypassing all constructors for that type.  This is done
		/// through System.Runtime.Serialization.FormatterServices.GetUninitializedObject(Type type).
		/// </summary>
		/// <param name="type"></param>
		/// <returns></returns>
		public static object CreateInstance(this Type type)
		{
			return System.Runtime.Serialization.FormatterServices.GetUninitializedObject(type);
		}

		/// <summary>
		/// Creates an instance of this type for the given arguments -- if any.  Instantiation will be
		/// attempted by any public, non-public, declared, or inherited constructor which accepts the given arguments.
		/// </summary>
		/// <param name="type"></param>
		/// <param name="arguments">The arguments to pass into the constructor.</param>
		/// <returns></returns>
		public static object InvokeConstructor(this Type type, params object[] arguments)
		{
			return InvokeConstructor(type, BindingFlags.Default, arguments);
		}

		/// <summary>
		/// Creates an instance of this type for the given arguments -- if any.  Instantiation will be
		/// attempted by the constructor that meets the provided restrictions and accepts the given arguments.
		/// </summary>
		/// <param name="type"></param>
		/// <param name="restrictions">Restrictions for this constructor: Public, NonPublic, DeclaredOnly.</param>
		/// <param name="arguments">The arguments to pass into the constructor.</param>
		/// <returns></returns>
		public static object InvokeConstructor(this Type type, BindingFlags restrictions, params object[] arguments)
		{
			return InvokeMember(type, string.Empty, null, restrictions, arguments);
		}

		/// <summary>
		/// Invokes the member (field, property, method, or event) by the given name on the target with the provided
		/// arguments.  Invocation will be attempted for any public, non-public, declared, or inherited member that
		/// matches the provided name.  If the member is a field or property and no arguments are provided, then a
		/// get invocation will occur.  If arguments are provided, a set invocation will occur instead.
		/// 
		/// If memberName and target are null, then the method will attempt to invoke a constructor.
		/// </summary>
		/// <param name="type"></param>
		/// <param name="memberName">The name of the member to invoke.</param>
		/// <param name="target">An object of this type to invoke on.</param>
		/// <param name="arguments">Arguments to provide to the invocation.</param>
		/// <returns></returns>
		public static object InvokeMember(this Type type, string memberName, object target, params object[] arguments)
		{
			return InvokeMember(type, memberName, target, BindingFlags.Default, arguments);
		}

		/// <summary>
		/// Invokes the member (field, property, method, or event) by the given name on the target with the provided
		/// arguments.  Invocation will be attempted for the member that meets the provided restrictions and matches 
		/// the provided name.  If the member is a field or property and no arguments are provided, then a get 
		/// invocation will occur.  If arguments are provided, a set invocation will occur instead.
		/// 
		/// If memberName and target are null, then the method will attempt to invoke a constructor.
		/// </summary>
		/// <param name="type"></param>
		/// <param name="memberName">The name of the member to invoke.</param>
		/// <param name="target">An object of this type to invoke on.</param>
		/// <param name="restrictions">Restrictions for this member: Static, Instance, Public, NonPublic, DeclaredOnly.</param>
		/// <param name="arguments">Arguments to provide to the invocation.</param>
		/// <returns></returns>
		public static object InvokeMember(this Type type, string memberName, object target, BindingFlags restrictions, params object[] arguments)
		{
			bool isConstructor = memberName.IsNullOrEmpty();
			bool isStatic = (!isConstructor && target == null);
			if (isConstructor && target != null)
				throw new Exception("The memberName must be defined if the target is not null.  If this is a constructor then target should be null.");
			if (isConstructor && restrictions.HasFlag(BindingFlags.Static))
				throw new Exception("Cannot invoke a static member if the memberName is null or empty.");
			if (isStatic && restrictions.HasFlag(BindingFlags.Instance))
				throw new Exception("Cannot invoke an instance member if target is null.");

			BindingFlags bindingFlags = BindingFlags.Static | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
			if (restrictions.HasFlag(BindingFlags.DeclaredOnly))
				bindingFlags = bindingFlags.AddFlag(BindingFlags.DeclaredOnly);
			if (restrictions.HasFlag(BindingFlags.Static) && !restrictions.HasFlag(BindingFlags.Instance))
				bindingFlags = bindingFlags.RemoveFlag(~BindingFlags.Instance);
			if (restrictions.HasFlag(BindingFlags.Instance) && !restrictions.HasFlag(BindingFlags.Static))
				bindingFlags = bindingFlags.RemoveFlag(BindingFlags.Static);
			if (restrictions.HasFlag(BindingFlags.Public) && !restrictions.HasFlag(BindingFlags.NonPublic))
				bindingFlags = bindingFlags.RemoveFlag(BindingFlags.NonPublic);
			if (restrictions.HasFlag(BindingFlags.NonPublic) && !restrictions.HasFlag(BindingFlags.Public))
				bindingFlags = bindingFlags.RemoveFlag(BindingFlags.Public);

			if (isConstructor)
				bindingFlags = bindingFlags.AddFlag(BindingFlags.CreateInstance);
			else if (type.GetEvent(memberName, bindingFlags) != null)
			{
				MulticastDelegate eventDelegate = (MulticastDelegate)target.GetType().GetField(memberName, bindingFlags).GetValue(target);
				if (eventDelegate != null)
					foreach (Delegate listener in eventDelegate.GetInvocationList())
						listener.Method.Invoke(listener.Target, arguments);
				return null;
			}
			else if (type.GetField(memberName, bindingFlags) != null)
				bindingFlags = bindingFlags.AddFlag(arguments.Any() ? BindingFlags.SetField : BindingFlags.GetField);
			else if (type.GetProperty(memberName, bindingFlags) != null)
				bindingFlags = bindingFlags.AddFlag(arguments.Any() ? BindingFlags.SetProperty : BindingFlags.GetProperty);
			else if (type.GetMethods(bindingFlags).Any(MethodInfo => MethodInfo.Name == memberName))
				bindingFlags = bindingFlags.AddFlag(BindingFlags.InvokeMethod);
			else
				throw new Exception("Could not find a field, property, method, or event with the given name and restrictions");

			return type.InvokeMember(memberName, bindingFlags, null, target, arguments);
		}
	}
}
