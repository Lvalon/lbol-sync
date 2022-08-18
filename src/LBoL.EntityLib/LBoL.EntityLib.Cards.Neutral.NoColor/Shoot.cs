using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Neutral.NoColor;

[UsedImplicitly]
public sealed class Shoot : Card
{
	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		string gunName = ((!IsUpgraded) ? (consumingMana.MaxColor switch
		{
			ManaColor.Black => "ShootB", 
			ManaColor.Blue => "ShootU", 
			ManaColor.Red => "ShootR", 
			ManaColor.Green => "ShootG", 
			ManaColor.White => "ShootW", 
			ManaColor.Philosophy => "ShootP", 
			_ => "ShootC", 
		}) : (consumingMana.MaxColor switch
		{
			ManaColor.Black => "ShootB1", 
			ManaColor.Blue => "ShootU1", 
			ManaColor.Red => "ShootR1", 
			ManaColor.Green => "ShootG1", 
			ManaColor.White => "ShootW1", 
			ManaColor.Philosophy => "ShootP1", 
			_ => "ShootC1", 
		}));
		yield return AttackAction(selector, gunName);
	}
}
