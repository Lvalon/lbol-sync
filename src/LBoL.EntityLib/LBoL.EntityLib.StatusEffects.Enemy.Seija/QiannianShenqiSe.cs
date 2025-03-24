using System;
using System.Collections.Generic;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Units;
using LBoL.EntityLib.Cards.Enemy;
using LBoL.EntityLib.Exhibits.Seija;

namespace LBoL.EntityLib.StatusEffects.Enemy.Seija;

public sealed class QiannianShenqiSe : SeijaSe
{
	private bool _loseLifeVersion;

	protected override Type ExhibitType => typeof(QiannianShenqi);

	public override bool ForceNotShowDownText { get; set; } = true;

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
		base.OnAdded(unit);
		HandleOwnerEvent(Battle.Player.TurnStarting, (UnitEventArgs _) =>
		{
			Count = Limit;
			Highlight = false;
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
			if (Count <= 0)
			{
				Highlight = true;
			}
		}
		else if (LoseLifeVersion)
		{
			NotifyActivating();
			yield return DamageAction.LoseLife(Battle.Player, Level, "Poison");
		}
	}
}
