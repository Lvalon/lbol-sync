using System;
using JetBrains.Annotations;
using LBoL.EntityLib.StatusEffects.Enemy.Seija;

namespace LBoL.EntityLib.Exhibits.Seija;

[UsedImplicitly]
public sealed class MadokaBow : SeijaExhibit
{
	protected override Type SeType => typeof(MadokaBowSe);

	protected override void GenerateEffect()
	{
		base.GenerateEffect();
		_effect.Level = 2;
	}
}
