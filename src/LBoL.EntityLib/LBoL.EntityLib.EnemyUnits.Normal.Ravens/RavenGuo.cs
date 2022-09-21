using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.EntityLib.Cards.Other.Enemy;

namespace LBoL.EntityLib.EnemyUnits.Normal.Ravens;

[UsedImplicitly]
public sealed class RavenGuo : Raven
{
	protected override IEnumerable<BattleAction> News()
	{
		yield return new EnemyMoveAction(this, GetMove(1));
		yield return PerformAction.Sfx("RavenGuo");
		yield return PerformAction.Animation(this, "shoot3", 0.5f);
		yield return new AddCardsToDiscardAction(Library.CreateCards<HatateNews>(Count2));
	}
}
