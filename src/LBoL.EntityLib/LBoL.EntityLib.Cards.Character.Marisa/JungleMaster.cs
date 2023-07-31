using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Character.Marisa;

[UsedImplicitly]
public sealed class JungleMaster : Card
{
	protected override void OnEnterBattle(BattleController battle)
	{
		ReactBattleEvent(Battle.BattleStarted, OnBattleStarted);
	}

	private IEnumerable<BattleAction> OnBattleStarted(GameEventArgs args)
	{
		if (this == Battle.EnumerateAllCards().First((Card card) => card is JungleMaster))
		{
			List<Card> list = Battle.DrawZone.Where((Card card) => card is JungleMaster).ToList();
			int block = list.Sum((Card card) => card.Value1);
			yield return new ExileManyCardAction(list);
			yield return DefenseAction(0, block, BlockShieldType.Direct, cast: false);
		}
	}
}
