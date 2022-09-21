using LBoL.Base;
using LBoL.Core.Attributes;

namespace LBoL.Core.GapOptions;

[Localizable]
public abstract class GapOption
{
	public abstract GapOptionType Type { get; }

	public string Name => LocalizeProperty("Name");

	protected string BaseDescription => LocalizeProperty("Description", decorated: true);

	public string Description => GetBaseDescription()?.RuntimeFormat(this) ?? ("<" + GetType().Name + ".Description>");

	protected string LocalizeProperty(string key, bool decorated = false, bool required = true)
	{
		return TypeFactory<GapOption>.LocalizeProperty(Type.ToString(), key, decorated, required);
	}

	protected virtual string GetBaseDescription()
	{
		return BaseDescription;
	}
}
