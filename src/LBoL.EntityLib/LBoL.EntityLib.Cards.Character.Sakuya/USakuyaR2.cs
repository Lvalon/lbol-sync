using System.Collections.Generic;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Character.Sakuya;

public sealed class USakuyaR2 : Card
{
	private int drawCount;

	protected override int AdditionalDamage
	{
		get
		{
			if (Battle != null)
			{
				return drawCount * Value1;
			}
			return 0;
		}
	}

	public override IEnumerable<BattleAction> OnDraw()
	{
		drawCount++;
		return null;
	}

	protected override void OnEnterBattle(BattleController battle)
	{
		HandleBattleCardsChangedEvents((GameEventArgs _) =>
		{
			NotifyChanged();
		}, hand: true);
	}
}
