using System;
using System.Collections.Generic;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Units;
using LBoL.EntityLib.Cards.Enemy;

namespace LBoL.EntityLib.EnemyUnits.Character;

public abstract class LightFairy : EnemyUnit
{
	protected enum MoveType
	{
		Shoot,
		Light,
		Spell
	}

	private MoveType Next { get; set; }

	protected string LightMove => GetSpellCardName(1, 2);

	protected string SpellCard => GetSpellCardName(3, 4);

	protected virtual int AttackTimes => 1;

	public void Spell()
	{
		Next = MoveType.Spell;
	}

	public void Shoot()
	{
		Next = MoveType.Shoot;
	}

	public void Light()
	{
		Next = MoveType.Light;
	}

	protected virtual IEnumerable<BattleAction> LightActions()
	{
		yield return new EnemyMoveAction(this, LightMove);
		yield return PerformAction.Animation(this, "shoot3");
		yield return new AddCardsToDiscardAction(Library.CreateCard<Riguang>());
	}

	protected virtual IEnumerable<BattleAction> SpellActions()
	{
		yield return PerformAction.Spell(this, "阳光直射");
		yield return new EnemyMoveAction(this, SpellCard);
		yield return PerformAction.Animation(this, "shoot3", 0.5f);
		yield return new AddCardsToDiscardAction(Library.CreateCards<Riguang>(Count1));
		yield return PerformAction.Chat(this, "Chat.SunnySpell".LocalizeWithChar(GameRun), 2.5f, 0.2f);
	}

	protected override IEnumerable<IEnemyMove> GetTurnMoves()
	{
		yield return Next switch
		{
			MoveType.Shoot => AttackMove(GetMove(0), Gun1, Damage1 + EnemyBattleRng.NextInt(0, Damage2), AttackTimes), 
			MoveType.Light => new SimpleEnemyMove(Intention.AddCard(), LightActions()), 
			MoveType.Spell => new SimpleEnemyMove(Intention.SpellCard(SpellCard), SpellActions()), 
			_ => throw new ArgumentOutOfRangeException(), 
		};
	}

	protected override void UpdateMoveCounters()
	{
		Next = Next switch
		{
			MoveType.Shoot => MoveType.Light, 
			MoveType.Light => MoveType.Shoot, 
			MoveType.Spell => MoveType.Shoot, 
			_ => throw new ArgumentOutOfRangeException(), 
		};
	}
}
