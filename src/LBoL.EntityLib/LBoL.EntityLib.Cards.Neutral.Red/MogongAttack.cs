using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Neutral.Red;

[UsedImplicitly]
public sealed class MogongAttack : Card
{
	private int CopiedDamage { get; set; }

	protected override int AdditionalDamage
	{
		get
		{
			if (Battle == null)
			{
				return 0;
			}
			return CopiedDamage;
		}
	}

	protected override void OnEnterBattle(BattleController battle)
	{
		HandleBattleEvent(Battle.CardUsed, OnCardUsed);
	}

	private void OnCardUsed(CardUsingEventArgs args)
	{
		if (Zone == CardZone.Hand && args.Card.CardType == CardType.Attack)
		{
			CopiedDamage = args.Card.RawDamage;
			NotifyChanged();
		}
	}

	public override void OnLeaveHand()
	{
		base.OnLeaveHand();
		CopiedDamage = 0;
		NotifyChanged();
	}
}
