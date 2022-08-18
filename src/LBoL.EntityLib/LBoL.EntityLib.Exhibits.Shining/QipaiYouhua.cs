using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Units;

namespace LBoL.EntityLib.Exhibits.Shining;

[UsedImplicitly]
public sealed class QipaiYouhua : ShiningExhibit
{
	protected override void OnGain(PlayerUnit player)
	{
		GameRun.GainMoney(Value1, triggerVisual: true, new VisualSourceData
		{
			SourceType = VisualSourceType.Entity,
			Source = this
		});
		GameRun.GainMaxHp(Value2);
		GameRun.UpgradeRandomCards(Value3);
	}
}
