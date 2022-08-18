using System;

namespace LBoL.Core;

[AttributeUsage(AttributeTargets.Method)]
public class RuntimeCommandAttribute : Attribute
{
	public string Name { get; }

	public string Description { get; }

	public RuntimeCommandAttribute(string name, string description = "")
	{
		Name = name;
		Description = description;
	}
}
