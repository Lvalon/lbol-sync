using JetBrains.Annotations;
using LBoL.Core;

namespace LBoL.EntityLib.Exhibits.Uncommon;

[UsedImplicitly]
public sealed class JingboliJing : Exhibit
{
	protected override void OnEnterBattle()
	{
		HandleBattleEvent(Battle.Scrying, (ScryEventArgs args) =>
		{
			args.ScryInfo = args.ScryInfo.IncreasedBy(Value1);
			args.AddModifier(this);
		});
	}
}
