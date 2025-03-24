using System;
using System.Collections.Generic;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Units;
using LBoL.EntityLib.Exhibits.Seija;

namespace LBoL.EntityLib.StatusEffects.Enemy.Seija;

public sealed class SingleJiandaoSe : SeijaSe
{
	protected override Type ExhibitType => typeof(SingleJiandao);

	protected override void OnAdded(Unit unit)
	{
		base.OnAdded(unit);
		ReactOwnerEvent(Battle.CardUsed, OnCardUsed);
		React(PerformAction.Sfx("GuirenItem"));
		React(PerformAction.EffectMessage(unit, "SeijaExhibitManager", "AddExhibit", this));
	}

	private IEnumerable<BattleAction> OnCardUsed(CardUsingEventArgs args)
	{
		if (Battle.Player.IsInTurn)
		{
			NotifyActivating();
			yield return new DamageAction(Owner, Battle.Player, DamageInfo.Reaction(Level), "ZhengxieHit");
		}
	}
}
