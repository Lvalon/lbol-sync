using System;
using JetBrains.Annotations;
using LBoL.Core.StatusEffects;

namespace LBoL.EntityLib.EnemyUnits.Normal;

[UsedImplicitly]
public sealed class GuihuoGreen : Guihuo
{
	protected override Type DebuffType => typeof(Fragil);

	protected override string SkillVFX => "GuihuoGskill";
}
