using System.Collections.Generic;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;
using LBoL.EntityLib.Cards.Enemy;

namespace LBoL.EntityLib.StatusEffects.Enemy.SeijaItems;

public sealed class QiannianShenqiSe : StatusEffect
{
	private bool _loseLifeVersion;

	public override bool ForceNotShowDownText { get; set; } = true;

	private string ExtraDescription => LocalizeProperty("ExtraDescription", decorated: true);

	public bool LoseLifeVersion
	{
		get
		{
			return _loseLifeVersion;
		}
		set
		{
			_loseLifeVersion = value;
			ForceNotShowDownText = !value;
			NotifyChanged();
		}
	}

	protected override string GetBaseDescription()
	{
		if (!LoseLifeVersion)
		{
			return base.GetBaseDescription();
		}
		return ExtraDescription;
	}

	protected override void OnAdded(Unit unit)
	{
		HandleOwnerEvent(Battle.Player.TurnStarting, (UnitEventArgs _) =>
		{
			Count = Limit;
		});
		HandleOwnerEvent(Battle.Predraw, OnPredraw);
		ReactOwnerEvent(Battle.CardDrawn, OnCardDrawn);
		React(PerformAction.Sfx("GuirenItem"));
		React(PerformAction.EffectMessage(unit, "SeijaExhibitManager", "AddExhibit", this));
		IEnumerable<QiannianShenqiCard> cards = Library.CreateCards<QiannianShenqiCard>(1);
		if (Battle.HandZone.Count == Battle.MaxHand)
		{
			React(new AddCardsToDrawZoneAction(cards, DrawZoneTarget.Top));
		}
		else
		{
			React(new AddCardsToHandAction(cards));
		}
	}

	private void OnPredraw(CardEventArgs args)
	{
		if (!LoseLifeVersion && Count <= 0)
		{
			NotifyActivating();
			args.CancelBy(this);
		}
	}

	private IEnumerable<BattleAction> OnCardDrawn(CardEventArgs args)
	{
		if (Count > 0)
		{
			int count = Count - 1;
			Count = count;
		}
		else if (LoseLifeVersion)
		{
			NotifyActivating();
			yield return DamageAction.LoseLife(Battle.Player, Level, "Poison");
		}
	}
}
