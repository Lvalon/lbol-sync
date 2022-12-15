using System;
using System.Collections.Generic;
using YamlDotNet.Core;
using YamlDotNet.Serialization;
using YamlDotNet.Serialization.EventEmitters;
using Yarn;

namespace LBoL.Core.Dialogs;

public sealed class DialogStorage : IVariableStorage
{
	private sealed class MultilineScalarFlowStyleEmitter : ChainedEventEmitter
	{
		public MultilineScalarFlowStyleEmitter(IEventEmitter nextEmitter)
			: base(nextEmitter)
		{
		}

		public override void Emit(ScalarEventInfo eventInfo, IEmitter emitter)
		{
			if (typeof(string).IsAssignableFrom(eventInfo.Source.Type) && eventInfo.Source.Value is string)
			{
				eventInfo = new ScalarEventInfo(eventInfo.Source)
				{
					Style = ScalarStyle.Literal
				};
			}
			nextEmitter.Emit(eventInfo, emitter);
		}
	}

	private Dictionary<string, object> _storage = new Dictionary<string, object>();

	public void SetValue(string variableName, string stringValue)
	{
		_storage[variableName] = stringValue;
	}

	public void SetValue(string variableName, float floatValue)
	{
		_storage[variableName] = floatValue;
	}

	public void SetValue(string variableName, bool boolValue)
	{
		_storage[variableName] = boolValue;
	}

	public bool TryGetValue<T>(string variableName, out T result)
	{
		if (_storage.TryGetValue(variableName, out var value))
		{
			if (!(value is T val))
			{
				throw new ArgumentException($"Variable {variableName} is present, but is of type {value.GetType()}, not {typeof(T)}");
			}
			result = val;
			return true;
		}
		result = default;
		return false;
	}

	public void Clear()
	{
		_storage.Clear();
	}

	public string Save()
	{
		return new SerializerBuilder().WithEventEmitter((IEventEmitter emitter) => new MultilineScalarFlowStyleEmitter(emitter)).Build().Serialize(_storage);
	}

	public static DialogStorage Restore(string yaml)
	{
		Dictionary<string, object> storage = new Deserializer().Deserialize<Dictionary<string, object>>(yaml);
		return new DialogStorage
		{
			_storage = storage
		};
	}
}
