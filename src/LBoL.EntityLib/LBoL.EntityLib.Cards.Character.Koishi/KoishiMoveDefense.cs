using JetBrains.Annotations;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Character.Koishi;

[UsedImplicitly]
public sealed class KoishiMoveDefense : Card
{
	public string InputString { get; set; }

	protected override string GetBaseDescription()
	{
		if (Battle != null)
		{
			return base.GetBaseDescription() + InputString;
		}
		return base.GetBaseDescription();
	}
}
