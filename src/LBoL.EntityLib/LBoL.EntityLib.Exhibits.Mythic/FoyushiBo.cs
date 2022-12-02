using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Units;

namespace LBoL.EntityLib.Exhibits.Mythic;

[UsedImplicitly]
public sealed class FoyushiBo : Exhibit
{
	protected override void OnAdded(PlayerUnit player)
	{
		if (GameRun.Difficulty == GameDifficulty.Easy)
		{
			GameRun.TrueEndingBlockers.Add(this);
		}
	}

	protected override void OnRemoved(PlayerUnit player)
	{
		GameRun.TrueEndingBlockers.Remove(this);
	}

	protected override void OnEnterBattle()
	{
		ReactBattleEvent(Battle.CardUsed, OnCardUsed);
	}

	private IEnumerable<BattleAction> OnCardUsed(CardUsingEventArgs args)
	{
		if (args.Card.CardType == CardType.Defense)
		{
			NotifyActivating();
			ManaGroup value = ManaGroup.Single(ManaColors.Colors.Sample(GameRun.BattleRng));
			yield return new GainManaAction(value);
		}
	}
}
