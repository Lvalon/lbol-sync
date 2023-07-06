using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Units;
using LBoL.EntityLib.Exhibits.Shining;

namespace LBoL.EntityLib.Dolls;

[UsedImplicitly]
public sealed class Shanghai : Doll
{
	[UsedImplicitly]
	public DamageInfo Damage1 => DamageInfo.Reaction(Value1);

	public override int? DownCounter => CalculateDamage(Damage1);

	protected override void OnAdded(PlayerUnit owner)
	{
		Usable = owner.HasExhibit<AliceB>();
	}

	protected override IEnumerable<BattleAction> PassiveActions()
	{
		yield return new DollGainMagicAction(this, 1);
	}

	protected override IEnumerable<BattleAction> ActiveActions()
	{
		if (!Battle.BattleShouldEnd)
		{
			yield return new DamageAction(Owner, Battle.FirstAliveEnemy, Damage1, "Simple1");
		}
	}
}
