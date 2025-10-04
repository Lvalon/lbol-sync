using System.Collections.Generic;
using System.Linq;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;
using LBoL.EntityLib.EnemyUnits.Character;
using LBoL.EntityLib.EnemyUnits.Normal.Guihuos;
using UnityEngine;

namespace LBoL.EntityLib.StatusEffects.Enemy;

public abstract class DeathExplode : StatusEffect
{
	public const int Multiplier = 2;

	protected override void OnAdded(Unit unit)
	{
		if (!(unit is EnemyUnit))
		{
			Debug.LogError("Cannot add DeathExplode to " + unit.GetType().Name);
		}
		ReactOwnerEvent(Owner.Dying, OnDying);
	}

	private IEnumerable<BattleAction> OnDying(DieEventArgs args)
	{
		DieCause dieCause = args.DieCause;
		if (dieCause == DieCause.Explode || dieCause == DieCause.ServantDie || (Owner.HasStatusEffect<Servant>() && Battle.EnemyGroup.Dyings.FirstOrDefault((EnemyUnit e) => e is Rin) != null))
		{
			yield break;
		}
		NotifyActivating();
		args.CancelBy(this);
		string text = "GuihuoExplode";
		Unit owner = Owner;
		if (!(owner is GuihuoRed))
		{
			if (!(owner is GuihuoGreen))
			{
				if (owner is GuihuoBlue)
				{
					text += "B";
				}
			}
			else
			{
				text += "G";
			}
		}
		else
		{
			text += "R";
		}
		int num = Level;
		if (args.DieCause == DieCause.ForceKill && args.Source != Battle.Player)
		{
			text += "2";
			num *= 2;
		}
		else
		{
			text += "1";
		}
		yield return new ExplodeAction((EnemyUnit)Owner, Battle.Player, DamageInfo.Attack(num), DieCause.Explode, args.DieSource, text);
	}
}
