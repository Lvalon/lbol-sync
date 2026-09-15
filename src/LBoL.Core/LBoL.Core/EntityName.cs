using System;

namespace LBoL.Core;

public class EntityName : IFormattable
{
	private readonly string _qualifiedId;

	private readonly string _fallback;

	public bool Colored { get; internal set; }

	public EntityName(string qualifiedId, string fallback)
	{
		_qualifiedId = qualifiedId;
		_fallback = fallback;
	}

	public string ToString(string format)
	{
		string text = EntityNameTable.TryGet(_qualifiedId, format) ?? _fallback;
		if (!Colored)
		{
			return text;
		}
		return StringDecorator.GetEntityName(text);
	}

	internal EntityName WithColor()
	{
		EntityName entityName = (EntityName)MemberwiseClone();
		entityName.Colored = true;
		return entityName;
	}

	public override string ToString()
	{
		return ToString(string.Empty, null);
	}

	public string ToString(string format, IFormatProvider formatProvider)
	{
		return ToString(format);
	}
}
