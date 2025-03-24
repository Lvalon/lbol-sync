using System;
using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;
using LBoL.EntityLib.Exhibits.Seija;

namespace LBoL.EntityLib.StatusEffects.Enemy.Seija;

[UsedImplicitly]
public sealed class ShendengSe : SeijaSe
{
	protected override Type ExhibitType => typeof(Shendeng);

	private int Counter { get; set; }

	private List<Type> Types { get; set; }

	protected override void OnAdded(Unit unit)
	{
		base.OnAdded(unit);
		Counter = 0;
		Types = new List<Type>
		{
			typeof(Weak),
			typeof(Fragil),
			typeof(Vulnerable)
		};
		ReactOwnerEvent(Battle.AllEnemyTurnEnded, OnAllEnemyTurnEnded);
		React(PerformAction.Sfx("GuirenItem"));
		React(PerformAction.EffectMessage(unit, "SeijaExhibitManager", "AddExhibit", this));
	}

	private IEnumerable<BattleAction> OnAllEnemyTurnEnded(GameEventArgs args)
	{
		if (!Battle.BattleShouldEnd)
		{
			if (Counter % 3 == 0)
			{
				Types.Shuffle(GameRun.EnemyBattleRng);
			}
			NotifyActivating();
			Type type = Types[Counter % 3];
			PlayerUnit player = Battle.Player;
			int? duration = Level;
			yield return new ApplyStatusEffectAction(type, player, null, duration, null, null, 0f, startAutoDecreasing: false);
			int counter = Counter + 1;
			Counter = counter;
		}
	}
}
