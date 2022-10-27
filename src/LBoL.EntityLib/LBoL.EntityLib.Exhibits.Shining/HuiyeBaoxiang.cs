using System.Collections;
using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Battle.Interactions;
using LBoL.Core.Cards;
using LBoL.Core.Units;

namespace LBoL.EntityLib.Exhibits.Shining;

[UsedImplicitly]
public sealed class HuiyeBaoxiang : ShiningExhibit
{
	protected override IEnumerator SpecialGain(PlayerUnit player)
	{
		base.OnGain(player);
		List<Exhibit> list = new List<Exhibit>();
		for (int i = 0; i < Value1; i++)
		{
			list.Add(GameRun.CurrentStage.GetEliteEnemyExhibit());
		}
		RewardInteraction interaction = new RewardInteraction(list)
		{
			CanCancel = false,
			Source = this
		};
		yield return GameRun.InteractionViewer.View(interaction);
		List<Card> cards = new List<Card> { Library.CreateCard<Zhukeling>() };
		GameRun.AddDeckCards(cards);
	}

	protected override void OnEnterBattle()
	{
		ReactBattleEvent(Owner.TurnStarted, OnOwnerTurnStarted);
	}

	private IEnumerable<BattleAction> OnOwnerTurnStarted(UnitEventArgs args)
	{
		NotifyActivating();
		ManaGroup value = ManaGroup.Single(ManaColors.Colors.Sample(GameRun.BattleRng));
		yield return new GainManaAction(value);
	}
}
