using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.Core.StatusEffects;

namespace LBoL.EntityLib.Cards.Neutral.TwoColor;

[UsedImplicitly]
public sealed class TigerNeijin : Card
{
	protected override void OnEnterBattle(BattleController battle)
	{
		ReactBattleEvent(Battle.Player.DamageReceived, OnDamageReceived);
	}

	private IEnumerable<BattleAction> OnDamageReceived(DamageEventArgs args)
	{
		if (args.DamageInfo.Damage > 0f && Zone == CardZone.Discard)
		{
			yield return new MoveCardAction(this, CardZone.Hand);
			NotifyActivating();
		}
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		yield return BuffAction<Firepower>(Value1);
		DeltaValue1 += Value2;
	}
}
