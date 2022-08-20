using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core.Attributes;

namespace LBoL.Core.GapOptions;

[Localizable]
public abstract class GapOption
{
	public abstract GapOptionType Type { get; }

	[UsedImplicitly]
	[LocalizeProperty]
	public string Name { get; internal set; }

	[UsedImplicitly]
	[LocalizeProperty(Name = "Description")]
	internal string BaseDescription { get; set; }

	public string Description => GetBaseDescription()?.RuntimeFormat(this) ?? ("<" + GetType().Name + ".Description>");

	protected virtual string GetBaseDescription()
	{
		return BaseDescription;
	}
}
