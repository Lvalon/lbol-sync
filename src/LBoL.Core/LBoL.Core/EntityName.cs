using System;

namespace LBoL.Core;

public class EntityName : IFormattable
{
	private readonly string _qualifiedId;

	private readonly string _fallback;

	public EntityName(string qualifiedId, string fallback)
	{
		_qualifiedId = qualifiedId;
		_fallback = fallback;
	}

	public string ToString(string format)
	{
		return EntityNameTable.TryGet(_qualifiedId, format) ?? _fallback;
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
