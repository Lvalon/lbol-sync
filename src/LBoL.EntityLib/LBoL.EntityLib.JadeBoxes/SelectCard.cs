using System.Collections;
using JetBrains.Annotations;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Core.Battle.Interactions;
using LBoL.Core.Cards;
using LBoL.Core.Randoms;
using LBoL.Core.Stations;
using UnityEngine;

namespace LBoL.EntityLib.JadeBoxes;

[UsedImplicitly]
public sealed class SelectCard : JadeBox
{
	protected override void OnGain(GameRunController gameRun)
	{
		GameRun.RemoveGamerunInitialCards();
		gameRun.AddDeckCard(Library.CreateCard<Zhukeling>());
	}

	protected override void OnAdded()
	{
		HandleGameRunEvent(GameRun.StationEntered, (StationEventArgs args) =>
		{
			if (args.Station is EntryStation entryStation && GameRun.Stages.IndexOf(entryStation.Stage) == 0)
			{
				args.Station.PreDialogs.Add(new StationDialogSource("StartupSelectCard", this));
			}
		});
	}

	[RuntimeCommand("select", "")]
	[UsedImplicitly]
	public IEnumerator Select()
	{
		Card[] cards = GameRun.RollCards(GameRun.CardRng, new CardWeightTable(RarityWeightTable.EnemyCard, OwnerWeightTable.Valid, CardTypeWeightTable.CanBeLoot), 3);
		GameRun.UpgradeNewDeckCardOnFlags(cards);
		MiniSelectCardInteraction interaction = new MiniSelectCardInteraction(cards)
		{
			Source = this,
			CanCancel = false
		};
		yield return GameRun.InteractionViewer.View(interaction);
		GameRun.AddDeckCards(new Card[1] { interaction.SelectedCard });
		yield return new WaitForSeconds(0.5f);
	}
}
