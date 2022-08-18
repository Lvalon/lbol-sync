using System;

namespace LBoL.Core;

public class ExhibitInfoAttribute : Attribute
{
	public Type WeighterType { get; set; }
}
