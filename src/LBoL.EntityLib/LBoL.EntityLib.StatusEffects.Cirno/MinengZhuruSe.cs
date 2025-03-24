using System;
using JetBrains.Annotations;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Cirno;

[UsedImplicitly]
public sealed class MinengZhuruSe : StatusEffect
{
	protected override void OnAdded(Unit unit)
	{
		Battle.FriendPassiveTimes += Level;
	}

	public override bool Stack(StatusEffect other)
	{
		bool flag = base.Stack(other);
		if (flag)
		{
			Battle.FriendPassiveTimes += other.Level;
		}
		return flag;
	}

	protected override void OnRemoved(Unit unit)
	{
		Battle.FriendPassiveTimes = Math.Max(1, Battle.FriendPassiveTimes - Level);
	}
}
