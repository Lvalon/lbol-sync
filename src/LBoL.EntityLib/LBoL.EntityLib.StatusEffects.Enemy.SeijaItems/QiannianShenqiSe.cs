using LBoL.Core;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Enemy.SeijaItems;

public sealed class QiannianShenqiSe : StatusEffect
{
	protected override void OnAdded(Unit unit)
	{
		HandleOwnerEvent(Battle.Player.TurnStarting, (UnitEventArgs _) =>
		{
			Count = Limit;
		});
		HandleOwnerEvent(Battle.Predraw, OnPredraw);
		HandleOwnerEvent(Battle.CardDrawn, OnCardDrawn);
		React(PerformAction.Sfx("GuirenItem"));
		React(PerformAction.EffectMessage(unit, "SeijaExhibitManager", "AddExhibit", this));
	}

	private void OnPredraw(CardEventArgs args)
	{
		if (Count <= 0)
		{
			NotifyActivating();
			args.CancelBy(this);
		}
	}

	private void OnCardDrawn(CardEventArgs args)
	{
		if (Count > 0)
		{
			int count = Count - 1;
			Count = count;
		}
	}
}
