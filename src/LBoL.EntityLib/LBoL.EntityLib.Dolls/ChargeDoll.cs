using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Units;
using UnityEngine;

namespace LBoL.EntityLib.Dolls;

[UsedImplicitly]
public sealed class ChargeDoll : Doll
{
	private int _counter;

	public DamageInfo Damage => DamageInfo.Reaction(_counter);

	public override int? UpCounter => _counter;

	public override Color UpCounterColor => Color.cyan;

	public override int? DownCounter => Config.Value1 + OwnerDollLevel;

	public override void Initialize()
	{
		base.Initialize();
		_counter = Config.Value1.GetValueOrDefault();
	}

	protected override IEnumerable<BattleAction> PassiveActions()
	{
		_counter += Config.Value1.GetValueOrDefault();
		NotifyChanged();
		yield break;
	}

	protected override IEnumerable<BattleAction> ActiveActions()
	{
		yield return new DamageAction(Owner, Battle.RandomAliveEnemy, Damage);
	}
}
