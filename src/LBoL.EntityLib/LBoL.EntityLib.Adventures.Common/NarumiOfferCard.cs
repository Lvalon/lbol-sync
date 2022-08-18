using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Adventures;
using UnityEngine;
using Yarn;

namespace LBoL.EntityLib.Adventures.Common;

public sealed class NarumiOfferCard : Adventure
{
	private const int MaxhpCommon = 1;

	private const int MaxhpUncommon = 5;

	private const int MaxhpRare = 10;

	private const int HealPercentageUncommon = 30;

	private string desc;

	protected override void InitVariables(IVariableStorage storage)
	{
		storage.SetValue("$maxhpCommon", 1f);
		storage.SetValue("$maxhpUncommon", 5f);
		storage.SetValue("$maxhpRare", 10f);
		storage.SetValue("$healPercentageUncommon", 30f);
	}

	[UsedImplicitly]
	[RuntimeCommand("cotinueCommon", "")]
	public void CotinueCommon()
	{
		GameRun.GainMaxHp(1);
	}

	[UsedImplicitly]
	[RuntimeCommand("cotinueUncommon", "")]
	public void CotinueUncommon()
	{
		GameRun.GainMaxHp(5, triggerVisual: false);
		GameRun.Heal(Mathf.RoundToInt((float)(GameRun.Player.MaxHp * 30) / 100f));
	}

	[UsedImplicitly]
	[RuntimeCommand("cotinueRare", "")]
	public void CotinueRare()
	{
		GameRun.GainMaxHp(10, triggerVisual: false);
		GameRun.HealToMaxHp();
	}
}
