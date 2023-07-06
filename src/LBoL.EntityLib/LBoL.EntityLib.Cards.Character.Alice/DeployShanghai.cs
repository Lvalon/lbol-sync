using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.EntityLib.Dolls;

namespace LBoL.EntityLib.Cards.Character.Alice;

[UsedImplicitly]
public sealed class DeployShanghai : Card
{
	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		Shanghai doll = Library.CreateDoll<Shanghai>();
		yield return new CreateDollAction(doll);
		if (Battle.Player.Dolls.Contains(doll))
		{
			yield return new TriggerDollActiveAction(doll, remove: false);
		}
	}
}
