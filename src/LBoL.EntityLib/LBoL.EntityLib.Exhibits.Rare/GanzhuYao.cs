using JetBrains.Annotations;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Core.Units;

namespace LBoL.EntityLib.Exhibits.Rare;

[UsedImplicitly]
public sealed class GanzhuYao : Exhibit
{
	public override string OverrideIconName
	{
		get
		{
			if (Counter != 0)
			{
				return Id + "Inactive";
			}
			return Id;
		}
	}

	public override bool ShowCounter => false;

	protected override void OnAdded(PlayerUnit player)
	{
		HandleGameRunEvent(Owner.Dying, OnDying);
	}

	private void OnDying(DieEventArgs args)
	{
		if (Counter == 0)
		{
			NotifyActivating();
			int num = ((double)(args.Unit.MaxHp * Value1) / 100.0).RoundToInt();
			GameRun.SetHpAndMaxHp(num, num);
			args.CancelBy(this);
			Counter = 1;
		}
	}
}
