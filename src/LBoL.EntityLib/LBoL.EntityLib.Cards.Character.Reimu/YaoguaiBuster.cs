using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Cards;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.Cards.Character.Reimu;

[UsedImplicitly]
public sealed class YaoguaiBuster : Card
{
	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		if (IsUpgraded)
		{
			CardGuns = new Guns(new string[3] { Config.GunNameBurst, Config.GunName, Config.GunNameBurst });
		}
		else
		{
			CardGuns = new Guns(new string[2] { Config.GunName, Config.GunNameBurst });
		}
		foreach (GunPair gunPair in CardGuns.GunPairs)
		{
			yield return AttackAction(selector, gunPair);
		}
		EnemyUnit selectedEnemy = selector.SelectedEnemy;
		if (selectedEnemy.IsAlive)
		{
			yield return DebuffAction<Weak>(selectedEnemy, 0, Value2);
		}
	}
}
