using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Attributes;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Neutral.Red;

[UsedImplicitly]
public sealed class FourFlan : Card
{
	[LocalizeProperty(IsDecorated = true)]
	[UsedImplicitly]
	private string ExtraDescription1 { get; set; }

	protected override string GetBaseDescription()
	{
		if (!IsCopy)
		{
			return base.GetBaseDescription();
		}
		return ExtraDescription1;
	}

	protected override void SetGuns()
	{
		CardGuns = new Guns(GunName, Value1);
	}

	protected override void OnEnterBattle(BattleController battle)
	{
		ReactBattleEvent(Battle.BattleStarted, OnBattleStarted);
	}

	private IEnumerable<BattleAction> OnBattleStarted(GameEventArgs args)
	{
		if (!IsCopy)
		{
			List<Card> list = new List<Card>();
			for (int i = 0; i < Value2; i++)
			{
				Card card = CloneBattleCard();
				card.SetTurnCost(Mana);
				card.IsExile = true;
				card.IsEthereal = true;
				list.Add(card);
			}
			yield return new AddCardsToDrawZoneAction(list, DrawZoneTarget.Random);
		}
	}
}
