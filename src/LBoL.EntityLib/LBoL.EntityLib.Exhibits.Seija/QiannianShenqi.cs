using System;
using JetBrains.Annotations;
using LBoL.EntityLib.StatusEffects.Enemy.Seija;

namespace LBoL.EntityLib.Exhibits.Seija;

[UsedImplicitly]
public sealed class QiannianShenqi : SeijaExhibit
{
	protected override Type SeType => typeof(QiannianShenqiSe);

	protected override void GenerateEffect()
	{
		base.GenerateEffect();
		_effect.Level = 2;
		_effect.Limit = 10;
	}
}
