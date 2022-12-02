using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.EntityLib.StatusEffects.Neutral.TwoColor;

namespace LBoL.EntityLib.Cards.Neutral.TwoColor;

[UsedImplicitly]
public sealed class KaguyaTreeSee : Card
{
	protected override void OnEnterBattle(BattleController battle)
	{
		HandleBattleEvent(Battle.Player.DamageReceived, (DamageEventArgs _) =>
		{
			DecreaseBaseCost(Mana);
		});
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		IEnumerable<Card> enumerable = Battle.ExileZone.Where((Card c) => c.IsExile);
		foreach (Card item in enumerable)
		{
			yield return new MoveCardToDrawZoneAction(item, DrawZoneTarget.Random);
		}
		yield return BuffAction<KaguyaTreeSeeSe>();
	}
}
