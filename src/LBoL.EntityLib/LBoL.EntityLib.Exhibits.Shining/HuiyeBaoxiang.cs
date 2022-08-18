using System.Collections;
using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle.Interactions;
using LBoL.Core.Cards;
using LBoL.Core.Units;
using LBoL.EntityLib.Cards.Other.Misfortune;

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
}
