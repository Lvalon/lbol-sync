using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.Core.StatusEffects;

namespace LBoL.EntityLib.Cards.Character.Sakuya;

[UsedImplicitly]
public sealed class TimeWalk : Card
{
	private string ExtraDescription1 => LocalizeProperty("ExtraDescription1", decorated: true);

	private bool Active
	{
		get
		{
			if (Battle != null)
			{
				return !Battle.BattleCardUsageHistory.Any((Card card) => card is TimeWalk);
			}
			return true;
		}
	}

	protected override string GetBaseDescription()
	{
		if (!Active)
		{
			return ExtraDescription1;
		}
		return base.GetBaseDescription();
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		if (Active)
		{
			yield return PerformAction.Effect(Battle.Player, "ExtraTime");
			yield return PerformAction.Sfx("ExtraTurnLaunch");
			yield return PerformAction.Animation(Battle.Player, "spell", 1.6f);
			yield return BuffAction<ExtraTurn>(1);
			yield return new RequestEndPlayerTurnAction();
		}
	}
}
