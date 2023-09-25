using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Units;

namespace LBoL.EntityLib.Exhibits.Shining;

[UsedImplicitly]
public sealed class FengshouGuolan : ShiningExhibit
{
	protected override void OnGain(PlayerUnit player)
	{
		base.OnGain(player);
		GameRun.GainMaxHp(Value1);
	}

	protected override void OnAdded(PlayerUnit player)
	{
		HandleGameRunEvent(GameRun.DeckCardsAdded, OnDeckCardAdded);
	}

	private void OnDeckCardAdded(CardsEventArgs args)
	{
		NotifyActivating();
		GameRun.GainMaxHp(Value2 * args.Cards.Length);
	}
}
