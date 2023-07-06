using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Units;

namespace LBoL.EntityLib.Exhibits.Shining;

[UsedImplicitly]
public sealed class FengshouGuolan : ShiningExhibit
{
	protected override void OnAdded(PlayerUnit player)
	{
		HandleGameRunEvent(GameRun.DeckCardsAdded, OnDeckCardAdded);
	}

	private void OnDeckCardAdded(CardsEventArgs args)
	{
		NotifyActivating();
		GameRun.GainPower(args.Cards.Length * Value1, triggerVisual: true);
	}
}
