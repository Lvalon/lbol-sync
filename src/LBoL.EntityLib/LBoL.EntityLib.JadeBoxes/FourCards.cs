using JetBrains.Annotations;
using LBoL.Core;

namespace LBoL.EntityLib.JadeBoxes;

[UsedImplicitly]
public sealed class FourCards : JadeBox
{
	protected override void OnAdded()
	{
		GameRun.LootCardCommonDupeCount += Value1;
		GameRun.LootCardUncommonDupeCount += Value2;
	}
}
