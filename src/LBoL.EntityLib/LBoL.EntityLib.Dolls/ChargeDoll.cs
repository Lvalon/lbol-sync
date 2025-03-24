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

	[UsedImplicitly]
	public new DamageInfo Damage => DamageInfo.Reaction(_counter);

	public override int? UpCounter => _counter;

	public override Color UpCounterColor => Color.cyan;

	public override int? DownCounter => Value1;

	public override void Initialize()
	{
		base.Initialize();
		_counter = Config.Value1.GetValueOrDefault();
	}

	protected override IEnumerable<BattleAction> PassiveActions()
	{
		NotifyPassiveActivating();
		_counter += Value1;
		NotifyChanged();
		yield return PerformAction.Doll(this, null, "", 0.1f, "ChargeDoll charge");
	}

	protected override IEnumerable<BattleAction> ActiveActions()
	{
		NotifyActiveActivating();
		yield return new DamageAction(Owner, Battle.RandomAliveEnemy, Damage);
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector)
	{
		NotifyActiveActivating();
		yield return new DamageAction(Owner, Battle.RandomAliveEnemy, Damage);
	}
}
