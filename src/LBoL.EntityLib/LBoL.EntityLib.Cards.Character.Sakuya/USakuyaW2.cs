using System.Collections.Generic;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.Core.Units;

namespace LBoL.EntityLib.Cards.Character.Sakuya;

public sealed class USakuyaW2 : Card
{
	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		int blocktotal = Battle.Player.Block;
		Unit[] enemy = selector.GetUnits(Battle);
		yield return new LoseBlockShieldAction(Battle.Player, Battle.Player.Block, 0);
		yield return new DamageAction(Battle.Player, enemy, DamageInfo.Attack(blocktotal), GunName);
		yield return new DamageAction(Battle.Player, enemy, DamageInfo.Attack(blocktotal), GunName);
	}
}
