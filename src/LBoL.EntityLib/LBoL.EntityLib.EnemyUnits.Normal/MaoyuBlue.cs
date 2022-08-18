using System;
using JetBrains.Annotations;
using LBoL.Core.StatusEffects;

namespace LBoL.EntityLib.EnemyUnits.Normal;

[UsedImplicitly]
public sealed class MaoyuBlue : MaoyuOrigin
{
	protected override Type DebuffType => typeof(Weak);
}
