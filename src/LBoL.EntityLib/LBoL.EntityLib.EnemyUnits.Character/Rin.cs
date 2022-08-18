using System;
using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Randoms;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;
using LBoL.EntityLib.EnemyUnits.Normal;
using LBoL.EntityLib.StatusEffects.Enemy;
using UnityEngine;

namespace LBoL.EntityLib.EnemyUnits.Character;

[UsedImplicitly]
public sealed class Rin : EnemyUnit<IRinView>
{
	private enum MoveType
	{
		Shoot,
		Defend,
		Summon,
		Explode,
		Spell,
		SpellNoGuihuo
	}

	public class RinOrbData
	{
		public RinOrbColor Color { get; }

		public int OrbitIndex { get; }

		public RinOrbData(RinOrbColor color, int orbitIndex)
		{
			Color = color;
			OrbitIndex = orbitIndex;
		}
	}

	public enum RinOrbColor
	{
		None,
		Red,
		Green,
		Blue
	}

	private readonly Queue<RinOrbData> _rinOrbs = new Queue<RinOrbData>(3);

	private const int SpellInterval = 4;

	private int _rinOrbIndex = 2;

	private int _summonRootIndex = -1;

	private readonly RepeatableRandomPool<MoveType> _pool = new RepeatableRandomPool<MoveType>
	{
		{
			MoveType.Shoot,
			2f
		},
		MoveType.Defend
	};

	private MoveType Last { get; set; }

	private MoveType Next { get; set; }

	private string Spell => GetSpellCardName(null, 3);

	private StatusEffect SummonSe { get; set; }

	protected override void OnEnterBattle(BattleController battle)
	{
		Next = MoveType.Summon;
		CountDown = 4;
		List<RinOrbColor> list = new List<RinOrbColor>
		{
			RinOrbColor.Red,
			RinOrbColor.Blue,
			RinOrbColor.Green
		};
		list.Shuffle(EnemyMoveRng);
		_rinOrbs.Enqueue(new RinOrbData(list[0], 0));
		_rinOrbs.Enqueue(new RinOrbData(list[1], 1));
		_rinOrbs.Enqueue(new RinOrbData(list[2], 2));
		foreach (RinOrbData rinOrb in _rinOrbs)
		{
			View?.SetOrb(GetEffectName(rinOrb.Color), rinOrb.OrbitIndex);
		}
		ReactBattleEvent(Battle.BattleStarted, OnBattleStarted);
		ReactBattleEvent(Battle.EnemyDied, OnEnemyDied);
	}

	private IEnumerable<BattleAction> OnBattleStarted(GameEventArgs arg)
	{
		Rin target = this;
		int? level = 3;
		int? limit = Count1;
		yield return new ApplyStatusEffectAction<RinSummon>(target, level, null, null, limit);
		SummonSe = GetStatusEffect<RinSummon>();
		IReadOnlyList<Exhibit> exhibits = Battle.Player.Exhibits;
		int index = UnityEngine.Random.Range(0, exhibits.Count);
		Exhibit exhibit = exhibits[index];
		string content = string.Format("Chat.Rin1".Localize(), exhibit.Name);
		yield return PerformAction.Chat(this, content, 3.5f, 0.5f);
	}

	private IEnumerable<BattleAction> OnEnemyDied(DieEventArgs arg)
	{
		if (!IsAlive)
		{
			yield break;
		}
		Unit unit = arg.Unit;
		if (unit is Guihuo)
		{
			RinOrbColor color = GetColor(unit);
			if (color == RinOrbColor.None)
			{
				throw new InvalidOperationException("Died guihuo enemy has no color set.");
			}
			if (_rinOrbs.Count >= 3)
			{
				throw new InvalidOperationException("Rin can only holds 3 orbs.");
			}
			_rinOrbIndex++;
			_rinOrbIndex %= 3;
			_rinOrbs.Enqueue(new RinOrbData(color, _rinOrbIndex));
		}
		yield return new WaitForCoroutineAction(View?.RecycleOrb());
		yield return new ApplyStatusEffectAction<RinAura>(this, Power);
		int num = AllAliveEnemies.Count((EnemyUnit e) => e is Guihuo);
		if (Next == MoveType.Explode && num <= 1)
		{
			if (!IsInTurn)
			{
				yield return PerformAction.Chat(this, "Chat.Rin2".Localize(), 3f, 1f);
				Next = _pool.Without(Last).Sample(EnemyMoveRng);
				UpdateTurnMoves();
			}
		}
		else if (Next == MoveType.Spell && num == 0 && CountDown <= 0 && !IsInTurn)
		{
			yield return PerformAction.Chat(this, "Chat.Rin2".Localize(), 3f, 1f);
			Next = MoveType.SpellNoGuihuo;
			UpdateTurnMoves();
		}
	}

	private IEnumerable<BattleAction> Summon()
	{
		yield return new EnemyMoveAction(this, GetMove(1));
		yield return PerformAction.Animation(this, "shoot3");
		int summonAmountMax = SummonSe.Level;
		int num = AllAliveEnemies.Count((EnemyUnit enemyUnit) => enemyUnit is Guihuo);
		if (summonAmountMax + num > 3)
		{
			Debug.LogError("Rin is Trying to summon too many guihuos, which should not happen.");
			summonAmountMax = 3 - num;
		}
		for (int i = 0; i < summonAmountMax; i++)
		{
			RinOrbData rinOrbData = _rinOrbs.Dequeue();
			int summonIndex = -1;
			for (int num2 = 0; num2 < 3; num2++)
			{
				_summonRootIndex++;
				_summonRootIndex %= 3;
				if (AllAliveEnemies.All((EnemyUnit enemyUnit) => enemyUnit.RootIndex != _summonRootIndex))
				{
					summonIndex = _summonRootIndex;
					break;
				}
			}
			if (summonIndex < 0)
			{
				throw new InvalidOperationException("Rin trying to summon when there is no place. (3 Guihuo alive.)");
			}
			SummonSe.Level--;
			yield return new SpawnEnemyAction(this, GetGuihuoType(rinOrbData.Color), summonIndex);
			EnemyUnit enemy = AllAliveEnemies.FirstOrDefault((EnemyUnit enemyUnit) => enemyUnit.RootIndex == summonIndex);
			yield return new WaitForCoroutineAction(View?.MoveOrbToEnemy(enemy));
		}
	}

	private IEnumerable<BattleAction> Explode()
	{
		List<EnemyUnit> allGuihuo = AllAliveEnemies.Where((EnemyUnit enemy) => enemy is Guihuo).ToList();
		if (allGuihuo.Count < 1)
		{
			yield break;
		}
		yield return new EnemyMoveAction(this, GetMove(2));
		yield return PerformAction.Animation(this, "skill1", 0.3f);
		EnemyUnit lowestHpGuihuo = allGuihuo.First();
		foreach (EnemyUnit item in allGuihuo.Where((EnemyUnit enemy) => enemy.Hp < lowestHpGuihuo.Hp))
		{
			lowestHpGuihuo = item;
		}
		yield return new ForceKillAction(this, lowestHpGuihuo);
	}

	private IEnumerable<BattleAction> SpellActions(bool noGuihuo)
	{
		CountDown = 4;
		yield return new EnemyMoveAction(this, Spell);
		yield return PerformAction.Spell(this, "死灰复燃");
		if (noGuihuo)
		{
			yield return new DamageAction(this, Battle.Player, DamageInfo.Attack(Damage2), "ERinShoot2");
		}
		else
		{
			List<EnemyUnit> list = AllAliveEnemies.Where((EnemyUnit enemy) => enemy is Guihuo).ToList();
			if (list.Count == 0)
			{
				Debug.LogError("There is no guihuo alive, Rin should use SpellNoGuihuo.");
			}
			else
			{
				foreach (EnemyUnit guihuo in list)
				{
					yield return PerformAction.Animation(this, "skill1", 0.3f);
					yield return new ForceKillAction(this, guihuo);
				}
			}
		}
		yield return PerformAction.Animation(this, "shoot3", 0.3f);
		int num = Count2 - SummonSe.Level;
		if (num > 0)
		{
			Rin target = this;
			int? level = num;
			int? limit = Count1;
			yield return new ApplyStatusEffectAction<RinSummon>(target, level, null, null, limit);
			SummonSe.Count = SummonSe.Limit + 1;
		}
	}

	protected override IEnumerable<IEnemyMove> GetTurnMoves()
	{
		yield return Next switch
		{
			MoveType.Shoot => AttackMove(GetMove(0), "ERinShoot1", Damage1), 
			MoveType.Defend => DefendMove(this, GetMove(4), 0, 0, Defend, cast: true, PerformAction.Animation(this, "defend", 0.5f)), 
			MoveType.Summon => new SimpleEnemyMove(Intention.Spawn(), Summon()), 
			MoveType.Explode => new SimpleEnemyMove(Intention.ExplodeAlly(), Explode()), 
			MoveType.Spell => new SimpleEnemyMove(Intention.SpellCard(Spell), SpellActions(noGuihuo: false)), 
			MoveType.SpellNoGuihuo => new SimpleEnemyMove(Intention.SpellCard(Spell, Damage2), SpellActions(noGuihuo: true)), 
			_ => throw new ArgumentOutOfRangeException(), 
		};
		if (CountDown == 1)
		{
			yield return new SimpleEnemyMove(Intention.CountDown(CountDown));
		}
	}

	protected override void UpdateMoveCounters()
	{
		int countDown = CountDown - 1;
		CountDown = countDown;
		int num = AllAliveEnemies.Count((EnemyUnit enemy) => enemy is Guihuo);
		if (CountDown <= 0)
		{
			Next = ((num >= 1) ? MoveType.Spell : MoveType.SpellNoGuihuo);
			return;
		}
		if (SummonSe.Level > 0 && num <= 2)
		{
			Next = MoveType.Summon;
			return;
		}
		Last = Next;
		switch (num)
		{
		case 3:
			Next = MoveType.Explode;
			break;
		case 2:
		{
			float num2 = EnemyMoveRng.NextFloat(0f, 1f);
			Next = ((num2 > 0.8f) ? MoveType.Explode : _pool.Without(Last).Sample(EnemyMoveRng));
			break;
		}
		default:
			Next = _pool.Without(Last).Sample(EnemyMoveRng);
			break;
		}
	}

	private static Type GetGuihuoType(RinOrbColor color)
	{
		return color switch
		{
			RinOrbColor.None => null, 
			RinOrbColor.Red => typeof(GuihuoRed), 
			RinOrbColor.Blue => typeof(GuihuoBlue), 
			RinOrbColor.Green => typeof(GuihuoGreen), 
			_ => throw new ArgumentOutOfRangeException("color", color, null), 
		};
	}

	private static RinOrbColor GetColor(Unit unit)
	{
		if (!(unit is GuihuoRed))
		{
			if (!(unit is GuihuoGreen))
			{
				if (unit is GuihuoBlue)
				{
					return RinOrbColor.Blue;
				}
				return RinOrbColor.None;
			}
			return RinOrbColor.Green;
		}
		return RinOrbColor.Red;
	}

	private static string GetEffectName(RinOrbColor color)
	{
		return "GuihuoTrail" + color;
	}
}
