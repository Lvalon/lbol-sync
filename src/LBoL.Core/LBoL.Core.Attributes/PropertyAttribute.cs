using System;

namespace LBoL.Core.Attributes;

public class PropertyAttribute : Attribute
{
	public string Name { get; set; }

	public bool IsRequired { get; set; } = true;

	public bool IsDecorated { get; set; }
}
