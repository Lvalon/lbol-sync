using JetBrains.Annotations;
using LBoL.Core.Battle;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Character.Reimu;

[UsedImplicitly]
public sealed class ReimuSakura : Card
{
	public override BattleAction AfterUseAction()
	{
		DecreaseBaseCost(Mana);
		return base.AfterUseAction();
	}
}
