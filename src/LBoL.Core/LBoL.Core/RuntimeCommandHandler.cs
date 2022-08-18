using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using JetBrains.Annotations;
using UnityEngine;

namespace LBoL.Core;

public sealed class RuntimeCommandHandler
{
	private abstract class ArgumentConverter
	{
		private class NullableConverter : ArgumentConverter
		{
			private readonly ArgumentConverter _innerConverter;

			public override string TypeName => _innerConverter.TypeName + "?";

			public NullableConverter(ArgumentConverter innerInnerConverter)
			{
				_innerConverter = innerInnerConverter;
			}

			public override object ConvertString(string s)
			{
				if (!string.Equals(s, "null", StringComparison.OrdinalIgnoreCase))
				{
					return _innerConverter.ConvertString(s);
				}
				return null;
			}
		}

		private class BooleanConverter : ArgumentConverter
		{
			public override string TypeName => "bool";

			public override object ConvertString(string s)
			{
				return bool.Parse(s);
			}
		}

		private class CharConverter : ArgumentConverter
		{
			public override string TypeName => "char";

			public override object ConvertString(string s)
			{
				return char.Parse(s);
			}
		}

		private class SByteConverter : ArgumentConverter
		{
			public override string TypeName => "sbyte";

			public override object ConvertString(string s)
			{
				return sbyte.Parse(s, NumberStyles.Integer, CultureInfo.InvariantCulture);
			}
		}

		private class ByteConverter : ArgumentConverter
		{
			public override string TypeName => "byte";

			public override object ConvertString(string s)
			{
				return byte.Parse(s);
			}
		}

		private class Int16Converter : ArgumentConverter
		{
			public override string TypeName => "short";

			public override object ConvertString(string s)
			{
				return short.Parse(s, NumberStyles.Integer, CultureInfo.InvariantCulture);
			}
		}

		private class UInt16Converter : ArgumentConverter
		{
			public override string TypeName => "ushort";

			public override object ConvertString(string s)
			{
				return ushort.Parse(s, NumberStyles.Integer, CultureInfo.InvariantCulture);
			}
		}

		private class Int32Converter : ArgumentConverter
		{
			public override string TypeName => "int";

			public override object ConvertString(string s)
			{
				return int.Parse(s, NumberStyles.Integer, CultureInfo.InvariantCulture);
			}
		}

		private class UInt32Converter : ArgumentConverter
		{
			public override string TypeName => "uint";

			public override object ConvertString(string s)
			{
				return uint.Parse(s, NumberStyles.Integer, CultureInfo.InvariantCulture);
			}
		}

		private class Int64Converter : ArgumentConverter
		{
			public override string TypeName => "long";

			public override object ConvertString(string s)
			{
				return long.Parse(s, NumberStyles.Integer, CultureInfo.InvariantCulture);
			}
		}

		private class UInt64Converter : ArgumentConverter
		{
			public override string TypeName => "ulong";

			public override object ConvertString(string s)
			{
				return ulong.Parse(s, NumberStyles.Integer, CultureInfo.InvariantCulture);
			}
		}

		private class DecimalConverter : ArgumentConverter
		{
			public override string TypeName => "decimal";

			public override object ConvertString(string s)
			{
				return decimal.Parse(s, NumberStyles.Float, CultureInfo.InvariantCulture);
			}
		}

		private class SingleConverter : ArgumentConverter
		{
			public override string TypeName => "float";

			public override object ConvertString(string s)
			{
				return float.Parse(s, NumberStyles.Float, CultureInfo.InvariantCulture);
			}
		}

		private class DoubleConverter : ArgumentConverter
		{
			public override string TypeName => "double";

			public override object ConvertString(string s)
			{
				return double.Parse(s, NumberStyles.Float, CultureInfo.InvariantCulture);
			}
		}

		private class StringConverter : ArgumentConverter
		{
			public override string TypeName => "string";

			public override object ConvertString(string s)
			{
				return s;
			}
		}

		private static readonly Dictionary<Type, ArgumentConverter> ConverterTable = new Dictionary<Type, ArgumentConverter>();

		public abstract string TypeName { get; }

		public static ArgumentConverter GetConverter(Type type)
		{
			if (ConverterTable.TryGetValue(type, out var value))
			{
				return value;
			}
			value = ((!type.IsGenericType || !(type.GetGenericTypeDefinition() == typeof(Nullable<>))) ? (Type.GetTypeCode(type) switch
			{
				TypeCode.Empty => throw new ArgumentNullException(), 
				TypeCode.Boolean => (ArgumentConverter)new BooleanConverter(), 
				TypeCode.Char => new CharConverter(), 
				TypeCode.SByte => new SByteConverter(), 
				TypeCode.Byte => new ByteConverter(), 
				TypeCode.Int16 => new Int16Converter(), 
				TypeCode.UInt16 => new UInt16Converter(), 
				TypeCode.Int32 => new Int32Converter(), 
				TypeCode.UInt32 => new UInt32Converter(), 
				TypeCode.Int64 => new Int64Converter(), 
				TypeCode.UInt64 => new UInt64Converter(), 
				TypeCode.Single => new SingleConverter(), 
				TypeCode.Double => new DoubleConverter(), 
				TypeCode.Decimal => new DecimalConverter(), 
				TypeCode.String => new StringConverter(), 
				_ => throw new NotSupportedException(type.FullName + " is not supported in commands"), 
			}) : new NullableConverter(GetConverter(type.GetGenericArguments()[0])));
			ConverterTable.Add(type, value);
			return value;
		}

		public abstract object ConvertString(string s);
	}

	private sealed class ArgumentHandler
	{
		private readonly ArgumentConverter _converter;

		private readonly object _defaultValue;

		public string Name { get; }

		public bool HasDefaultValue { get; }

		public Type Type { get; }

		public bool IsParams { get; }

		public string TypeName => _converter.TypeName;

		public ArgumentHandler(string name, Type type, bool isParam)
		{
			Name = name;
			Type = type;
			IsParams = isParam;
			_converter = ArgumentConverter.GetConverter(type);
			HasDefaultValue = false;
		}

		public ArgumentHandler(string name, Type type, bool isParam, object defaultValue)
		{
			Name = name;
			Type = type;
			IsParams = isParam;
			_converter = ArgumentConverter.GetConverter(type);
			_defaultValue = defaultValue;
			HasDefaultValue = true;
		}

		public object Convert([CanBeNull] object value)
		{
			if (value != null)
			{
				if (!(value is string s))
				{
					throw new ArgumentOutOfRangeException("value", value, null);
				}
				return _converter.ConvertString(s);
			}
			if (!HasDefaultValue)
			{
				throw new ArgumentException("Parameter <" + Name + "> value not provided and has no default value");
			}
			return _defaultValue;
		}
	}

	private sealed class Handler
	{
		private readonly MethodInfo _method;

		private readonly MethodInvoker _invoker;

		private readonly List<ArgumentHandler> _argHandlers = new List<ArgumentHandler>();

		public string Name { get; }

		public string Description { get; }

		public string Hint { get; }

		public Handler(string name, string description, Type type, MethodInfo method, MethodInvoker invoker)
		{
			Type returnType = method.ReturnType;
			if (method.IsGenericMethod)
			{
				throw new ArgumentException(type.FullName + method.Name + " is generic");
			}
			if (returnType != typeof(void) && returnType != typeof(IEnumerator))
			{
				throw new ArgumentException($"Return type of {type.FullName}{method.Name} is neither void nor IEnumerator: {returnType}");
			}
			ParameterInfo[] parameters = method.GetParameters();
			foreach (ParameterInfo parameterInfo in parameters)
			{
				ArgumentHandler item;
				if (parameterInfo.GetCustomAttribute<ParamArrayAttribute>() != null)
				{
					Type elementType = parameterInfo.ParameterType.GetElementType();
					item = new ArgumentHandler(parameterInfo.Name, elementType, isParam: true);
				}
				else
				{
					item = ((!parameterInfo.HasDefaultValue) ? new ArgumentHandler(parameterInfo.Name, parameterInfo.ParameterType, isParam: false) : new ArgumentHandler(parameterInfo.Name, parameterInfo.ParameterType, isParam: false, parameterInfo.DefaultValue));
				}
				_argHandlers.Add(item);
			}
			Name = name;
			Description = description;
			StringBuilder stringBuilder = new StringBuilder(name);
			foreach (ArgumentHandler argHandler in _argHandlers)
			{
				if (argHandler.HasDefaultValue)
				{
					stringBuilder.Append(" [").Append(argHandler.Name).Append(": ")
						.Append(argHandler.TypeName)
						.Append(']');
				}
				else if (argHandler.IsParams)
				{
					stringBuilder.Append(" {").Append(argHandler.Name).Append(": ")
						.Append(argHandler.TypeName)
						.Append("}");
				}
				else
				{
					stringBuilder.Append(' ').Append(argHandler.Name).Append(": ")
						.Append(argHandler.TypeName);
				}
			}
			Hint = stringBuilder.ToString();
			_method = method;
			_invoker = invoker;
		}

		public bool Handle(IReadOnlyList<object> args, out IEnumerator result)
		{
			bool flag = _argHandlers.Count > 0 && _argHandlers.Last().IsParams;
			if (args.Count > _argHandlers.Count && !flag)
			{
				throw new ArgumentException("Too many argument passed to command " + Name);
			}
			object[] array = new object[_argHandlers.Count];
			if (flag)
			{
				for (int i = 0; i < _argHandlers.Count - 1; i++)
				{
					array[i] = _argHandlers[i].Convert((i < args.Count) ? args[i] : null);
				}
				ArgumentHandler argumentHandler = _argHandlers.Last();
				int num = args.Count - _argHandlers.Count + 1;
				Array array2 = Array.CreateInstance(argumentHandler.Type, num);
				int num2 = 0;
				int num3 = _argHandlers.Count - 1;
				while (num2 < num)
				{
					array2.SetValue(argumentHandler.Convert(args[num3]), num2);
					num2++;
					num3++;
				}
				array[_argHandlers.Count - 1] = array2;
			}
			else
			{
				for (int j = 0; j < _argHandlers.Count; j++)
				{
					array[j] = _argHandlers[j].Convert((j < args.Count) ? args[j] : null);
				}
			}
			object obj = _invoker(_method, array);
			result = (IEnumerator)obj;
			return true;
		}
	}

	private delegate object MethodInvoker(MethodInfo method, object[] args);

	private readonly Dictionary<string, Handler> _handlerTable = new Dictionary<string, Handler>();

	private static List<string> SplitCommandText(string input)
	{
		StringReader stringReader = new StringReader(input.Normalize());
		List<string> list = new List<string>();
		StringBuilder stringBuilder = new StringBuilder();
		int num;
		while ((num = stringReader.Read()) != -1)
		{
			if (char.IsWhiteSpace((char)num))
			{
				if (stringBuilder.Length > 0)
				{
					list.Add(stringBuilder.ToString());
					stringBuilder.Clear();
				}
			}
			else if (num == 34)
			{
				while (true)
				{
					num = stringReader.Read();
					switch (num)
					{
					case -1:
						list.Add(stringBuilder.ToString());
						return list;
					case 92:
					{
						int num2 = stringReader.Peek();
						if (num2 == 92 || num2 == 34)
						{
							stringReader.Read();
							stringBuilder.Append((char)num2);
						}
						else
						{
							stringBuilder.Append((char)num);
						}
						continue;
					}
					default:
						stringBuilder.Append((char)num);
						continue;
					case 34:
						break;
					}
					break;
				}
				list.Add(stringBuilder.ToString());
				stringBuilder.Clear();
			}
			else
			{
				stringBuilder.Append((char)num);
			}
		}
		if (stringBuilder.Length > 0)
		{
			list.Add(stringBuilder.ToString());
		}
		return list;
	}

	public bool TryHandleCommand(string command, out IEnumerator result)
	{
		result = null;
		List<string> list = SplitCommandText(command);
		if (list.Count < 1)
		{
			return false;
		}
		if (!_handlerTable.TryGetValue(list[0], out var value))
		{
			return false;
		}
		try
		{
			object[] args = list.Skip(1).Cast<object>().ToArray();
			return value.Handle(args, out result);
		}
		catch (TargetInvocationException ex)
		{
			Debug.LogError("Run command \"" + command + "\" failed in handler: " + ex.Message);
			Debug.LogException(ex.InnerException);
			return true;
		}
		catch (Exception ex2)
		{
			Debug.LogError($"Run command \"{command}\" failed: {ex2.Message}\n{ex2}");
			Debug.LogException(ex2);
			return false;
		}
	}

	private void Register(Type type, BindingFlags bindingFlags, MethodInvoker invoker)
	{
		MethodInfo[] methods = type.GetMethods(bindingFlags);
		foreach (MethodInfo methodInfo in methods)
		{
			RuntimeCommandAttribute customAttribute = methodInfo.GetCustomAttribute<RuntimeCommandAttribute>();
			if (customAttribute != null)
			{
				string text = customAttribute.Name ?? methodInfo.Name;
				if (_handlerTable.ContainsKey(text))
				{
					throw new ArgumentException("Duplicated command handler " + text);
				}
				_handlerTable.Add(text, new Handler(text, customAttribute.Description, type, methodInfo, invoker));
			}
		}
	}

	public void Register<T>()
	{
		Register(typeof(T));
	}

	public void Register(Type type)
	{
		Register(type, BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic, (MethodInfo method, object[] args) => method.Invoke(null, args));
	}

	public void Register(object handlerSource)
	{
		Register(handlerSource.GetType(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, (MethodInfo method, object[] args) => method.Invoke(handlerSource, args));
	}

	public static RuntimeCommandHandler Create<T>()
	{
		RuntimeCommandHandler runtimeCommandHandler = new RuntimeCommandHandler();
		runtimeCommandHandler.Register<T>();
		return runtimeCommandHandler;
	}

	public static RuntimeCommandHandler Create(Type type)
	{
		RuntimeCommandHandler runtimeCommandHandler = new RuntimeCommandHandler();
		runtimeCommandHandler.Register(type);
		return runtimeCommandHandler;
	}

	public static RuntimeCommandHandler Merge(RuntimeCommandHandler handler1, RuntimeCommandHandler handler2)
	{
		RuntimeCommandHandler runtimeCommandHandler = new RuntimeCommandHandler();
		string key;
		Handler value;
		foreach (KeyValuePair<string, Handler> item in handler1._handlerTable)
		{
			item.Deconstruct(out key, out value);
			string key2 = key;
			Handler value2 = value;
			runtimeCommandHandler._handlerTable.TryAdd(key2, value2);
		}
		foreach (KeyValuePair<string, Handler> item2 in handler2._handlerTable)
		{
			item2.Deconstruct(out key, out value);
			string key3 = key;
			Handler value3 = value;
			runtimeCommandHandler._handlerTable.TryAdd(key3, value3);
		}
		return runtimeCommandHandler;
	}

	public static RuntimeCommandHandler Create(object handlerInstance)
	{
		RuntimeCommandHandler runtimeCommandHandler = new RuntimeCommandHandler();
		runtimeCommandHandler.Register(handlerInstance);
		return runtimeCommandHandler;
	}

	public IEnumerable<(string name, string hint, string description)> EnumerateCommands()
	{
		foreach (var (_, handler2) in _handlerTable)
		{
			yield return (name: handler2.Name, hint: handler2.Hint, description: handler2.Description);
		}
	}
}
