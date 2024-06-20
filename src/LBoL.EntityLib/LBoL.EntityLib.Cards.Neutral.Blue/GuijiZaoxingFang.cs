using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Neutral.Blue;

[UsedImplicitly]
public sealed class GuijiZaoxingFang : Card
{
	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		CardGuns = new Guns(GunName, Value1);
		foreach (GunPair gunPair in CardGuns.GunPairs)
		{
			yield return AttackAction(selector, gunPair);
		}
		if (GameRun.BattleCardRng.NextInt(0, 1) == 0)
		{
			yield return new AddCardsToDiscardAction(Library.CreateCard<GuijiZaoxingYuan>(IsUpgraded));
		}
		else
		{
			yield return new AddCardsToDiscardAction(Library.CreateCard<GuijiZaoxingHu>(IsUpgraded));
		}
	}

	public override IEnumerable<BattleAction> AfterUseAction()
	{
		yield return EchoCloneAction();
		yield return new RemoveCardAction(this);
	}
}
