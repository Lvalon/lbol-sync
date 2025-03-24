using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;

namespace LBoL.EntityLib.Exhibits.Mythic;

[UsedImplicitly]
public sealed class FoyushiBo : MythicExhibit
{
	protected override void OnEnterBattle()
	{
		HandleBattleEvent(Battle.CardUsing, OnCardUsing);
	}

	private void OnCardUsing(CardUsingEventArgs args)
	{
		if (args.Card.CardType == CardType.Defense)
		{
			NotifyActivating();
			args.PlayTwice = true;
			args.AddModifier(this);
		}
	}
}
