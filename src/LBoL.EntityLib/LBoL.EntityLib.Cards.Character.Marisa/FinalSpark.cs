using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.Core.StatusEffects;

namespace LBoL.EntityLib.Cards.Character.Marisa;

[UsedImplicitly]
public sealed class FinalSpark : Card
{
	public override ManaGroup? PlentifulMana => Mana;

	private string ExtraDescription1 => LocalizeProperty("ExtraDescription1", decorated: true);

	protected override string GetBaseDescription()
	{
		if (!PlentifulHappenThisTurn)
		{
			return base.GetBaseDescription();
		}
		return ExtraDescription1;
	}

	protected override void OnEnterBattle(BattleController battle)
	{
		ReactBattleEvent(Battle.Player.StatusEffectAdded, OnStatusEffectAdded);
	}

	private IEnumerable<BattleAction> OnStatusEffectAdded(StatusEffectApplyEventArgs args)
	{
		if (IsUpgraded && args.Effect is Burst && Zone == CardZone.Discard)
		{
			yield return new MoveCardAction(this, CardZone.Hand);
		}
	}
}
