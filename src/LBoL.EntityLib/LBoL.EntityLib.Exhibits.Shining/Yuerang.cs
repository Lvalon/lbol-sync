using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Cards;
using LBoL.Core.Units;
using LBoL.EntityLib.Cards.Misfortune;

namespace LBoL.EntityLib.Exhibits.Shining;

[UsedImplicitly]
public sealed class Yuerang : ShiningExhibit
{
	protected override void OnGain(PlayerUnit player)
	{
		base.OnGain(player);
		List<Card> cards = new List<Card> { Library.CreateCard<Yuebiao>() };
		GameRun.AddDeckCards(cards);
		IsPermanentBlackout = true;
		Blackout = true;
	}
}
