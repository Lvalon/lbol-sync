using System;
using System.Collections.Generic;
using LBoL.Core;
using LBoL.Presentation.Effect;
using UnityEngine;

namespace LBoL.Presentation.Bullet;

public abstract class Projectile : MonoBehaviour
{
	private const float Tolerance = 0.01f;

	private float _acc;

	private float _angle;

	private float _speed;

	protected string WidgetEffect { get; set; }

	protected string GrazeEffect { get; set; }

	protected string HitBlockEffect { get; set; }

	protected string HitShieldEffect { get; set; }

	protected string HitBodyEffect { get; set; }

	public bool Active { get; private set; }

	private bool FirstTickFlag { get; set; }

	protected int LifeTick { get; set; }

	protected float Timer => (float)LifeTick * (1f / 60f);

	private float Speed
	{
		get
		{
			return _speed;
		}
		set
		{
			_speed = value;
			Flip = value < 0f;
		}
	}

	public float Angle
	{
		get
		{
			return _angle;
		}
		set
		{
			if (Math.Abs(_angle - value) > 0.01f)
			{
				_angle = value;
			}
		}
	}

	private float Acc
	{
		get
		{
			return _acc;
		}
		set
		{
			if (value != 0f)
			{
				HasAcc = true;
			}
			_acc = value;
		}
	}

	private float AccAngle { get; set; }

	private bool HasAcc { get; set; }

	private Vector2 RUnitVector => new Vector2(Mathf.Cos(Angle * (MathF.PI / 180f)), Mathf.Sin(Angle * (MathF.PI / 180f)));

	private bool VelocityUpdating { get; set; }

	private bool Flip { get; set; }

	protected Gun Gun => Launcher.Gun;

	protected Piece Piece => Launcher.Piece;

	public Launcher Launcher { get; set; }

	private Vector2 TargetPosition { get; set; }

	private EffectWidget EffectWidget { get; set; }

	private List<BulletEvent> BulletEvents { get; set; }

	private bool EventExist { get; set; }

	private bool EventRemoving { get; set; }

	private Vector3 Position { get; set; }

	private Vector3 Velocity => RUnitVector * Speed * (1f / 60f);

	protected int HitRemainAmount { get; set; }

	private void SetVelocity()
	{
		transform.rotation = Quaternion.Euler(0f, 0f, Flip ? (Angle + 180f) : Angle);
	}

	private void Move()
	{
		Position += Velocity;
	}

	private void LateUpdate()
	{
		transform.localPosition = Position;
	}

	public virtual void Tick()
	{
		if (!Active)
		{
			Debug.Log("Not active.");
			return;
		}
		Move();
		if (LifeTick > Piece.Life)
		{
			Vanish();
			return;
		}
		if (FirstTickFlag)
		{
			FirstTickFlag = false;
			FirstTick();
			return;
		}
		LifeTick++;
		float num = Speed;
		float num2 = Angle;
		float num3 = Acc;
		float num4 = AccAngle;
		if (EventRemoving)
		{
			EventRemoving = false;
			BulletEvents.RemoveAll((BulletEvent be) => be.EvTimer >= (float)be.EventDuration);
			if (BulletEvents.Count == 0)
			{
				EventExist = false;
			}
		}
		if (EventExist)
		{
			foreach (BulletEvent bulletEvent in BulletEvents)
			{
				if (LifeTick <= bulletEvent.EventStart)
				{
					continue;
				}
				if (!bulletEvent.EvSetup)
				{
					switch (bulletEvent.EventType[0])
					{
					case 1:
						bulletEvent.Delta = EventDataInitiProcess(Speed, bulletEvent.EventNumber, bulletEvent.EventType, Launcher.GroupIndex, Launcher.WayIndex, bulletEvent.EventDuration);
						break;
					case 2:
						bulletEvent.Delta = EventDataInitiProcess(Angle, bulletEvent.EventNumber, bulletEvent.EventType, Launcher.GroupIndex, Launcher.WayIndex, bulletEvent.EventDuration);
						break;
					case 3:
						bulletEvent.Delta = EventDataInitiProcess(Acc, bulletEvent.EventNumber, bulletEvent.EventType, Launcher.GroupIndex, Launcher.WayIndex, bulletEvent.EventDuration);
						break;
					case 4:
						bulletEvent.Delta = EventDataInitiProcess(AccAngle, bulletEvent.EventNumber, bulletEvent.EventType, Launcher.GroupIndex, Launcher.WayIndex, bulletEvent.EventDuration);
						break;
					case 5:
						bulletEvent.Delta = ArrayCalcu(bulletEvent.EventNumber, Launcher.GroupIndex, Launcher.WayIndex);
						break;
					case 9:
						bulletEvent.Delta = ArrayCalcu(bulletEvent.EventNumber, Launcher.GroupIndex, Launcher.WayIndex);
						break;
					case 10:
						bulletEvent.Delta = ArrayCalcu(bulletEvent.EventNumber, Launcher.GroupIndex, Launcher.WayIndex);
						break;
					case 11:
						bulletEvent.Delta = EventDataInitiProcess(Position.x, bulletEvent.EventNumber, bulletEvent.EventType, Launcher.GroupIndex, Launcher.WayIndex, bulletEvent.EventDuration);
						break;
					case 12:
						bulletEvent.Delta = EventDataInitiProcess(Position.y, bulletEvent.EventNumber, bulletEvent.EventType, Launcher.GroupIndex, Launcher.WayIndex, bulletEvent.EventDuration);
						break;
					case 13:
						bulletEvent.Delta = EventDataInitiProcess(transform.localScale.x, bulletEvent.EventNumber, bulletEvent.EventType, Launcher.GroupIndex, Launcher.WayIndex, bulletEvent.EventDuration);
						break;
					case 14:
						bulletEvent.Delta = EventDataInitiProcess(transform.localScale.y, bulletEvent.EventNumber, bulletEvent.EventType, Launcher.GroupIndex, Launcher.WayIndex, bulletEvent.EventDuration);
						break;
					case 15:
						bulletEvent.Delta = EventDataInitiProcess(transform.localScale.x, bulletEvent.EventNumber, bulletEvent.EventType, Launcher.GroupIndex, Launcher.WayIndex, bulletEvent.EventDuration);
						break;
					case 16:
						bulletEvent.Delta = EventDataInitiProcess(Position.x, bulletEvent.EventNumber, bulletEvent.EventType, Launcher.GroupIndex, Launcher.WayIndex, bulletEvent.EventDuration);
						break;
					case 17:
						bulletEvent.Delta = EventDataInitiProcess(Position.y, bulletEvent.EventNumber, bulletEvent.EventType, Launcher.GroupIndex, Launcher.WayIndex, bulletEvent.EventDuration);
						break;
					case 18:
						bulletEvent.Delta = EventDataInitiProcess(Position.x, bulletEvent.EventNumber, bulletEvent.EventType, Launcher.GroupIndex, Launcher.WayIndex, bulletEvent.EventDuration);
						break;
					case 19:
						bulletEvent.Delta = EventDataInitiProcess(Position.y, bulletEvent.EventNumber, bulletEvent.EventType, Launcher.GroupIndex, Launcher.WayIndex, bulletEvent.EventDuration);
						break;
					default:
						throw new InvalidOperationException("unknown bullet event type" + bulletEvent.EventType[0]);
					case 8:
						break;
					}
					bulletEvent.EvSetup = true;
				}
				switch (bulletEvent.EventType[0])
				{
				case 1:
					num += bulletEvent.Delta;
					VelocityUpdating = true;
					break;
				case 2:
					num2 += bulletEvent.Delta;
					VelocityUpdating = true;
					break;
				case 3:
					num3 += bulletEvent.Delta;
					VelocityUpdating = true;
					break;
				case 4:
					num4 += bulletEvent.Delta;
					VelocityUpdating = true;
					break;
				case 5:
					if (HitRemainAmount > 0 || Piece.HitAmount == 0)
					{
						VelocityUpdating = true;
						Vector2 vector8 = TargetPosition - (Vector2)transform.position;
						vector8.Normalize();
						num2 = ((bulletEvent.Delta != 0f) ? (num2 + (0f - Vector3.Cross(vector8, transform.right).z) * bulletEvent.Delta) : (Mathf.Atan2(vector8.y, vector8.x) * 57.29578f));
					}
					break;
				case 8:
					Debug.Log("todo BulletEvent Type 8");
					break;
				case 9:
					if (bulletEvent.Delta >= 0f)
					{
						if ((double)transform.position.y > 4.5 || (double)transform.position.y < -4.5)
						{
							if (bulletEvent.Delta == 0f && bulletEvent.EventType.Length == 2 && bulletEvent.EventType[1] == 1)
							{
								Vector2 vector5 = TargetPosition - (Vector2)transform.position;
								num2 = Mathf.Atan2(vector5.y, vector5.x) * 57.29578f;
							}
							else
							{
								num2 = 0f - num2;
							}
							VelocityUpdating = true;
							bulletEvent.Delta--;
							break;
						}
						if (transform.position.x > 8f && !Gun.BelongToPlayer)
						{
							if (bulletEvent.Delta == 0f && bulletEvent.EventType.Length == 2 && bulletEvent.EventType[1] == 1)
							{
								Vector2 vector6 = TargetPosition - (Vector2)transform.position;
								num2 = Mathf.Atan2(vector6.y, vector6.x) * 57.29578f;
							}
							else
							{
								num2 = 0f - num2 + 180f;
							}
							VelocityUpdating = true;
							bulletEvent.Delta--;
							break;
						}
						if (transform.position.x < -8f && Gun.BelongToPlayer)
						{
							if (bulletEvent.Delta == 0f && bulletEvent.EventType.Length == 2 && bulletEvent.EventType[1] == 1)
							{
								Vector2 vector7 = TargetPosition - (Vector2)transform.position;
								num2 = Mathf.Atan2(vector7.y, vector7.x) * 57.29578f;
							}
							else
							{
								num2 = 0f - num2 + 180f;
							}
							VelocityUpdating = true;
							bulletEvent.Delta--;
							break;
						}
					}
					if (bulletEvent.Delta < 0f)
					{
						bulletEvent.EvTimer = bulletEvent.EventDuration + 1;
					}
					break;
				case 10:
					if (bulletEvent.Delta >= 0f)
					{
						if ((double)transform.position.y > 4.5)
						{
							if (bulletEvent.Delta == 0f && bulletEvent.EventType.Length == 2 && bulletEvent.EventType[1] == 1)
							{
								Vector2 vector = TargetPosition - (Vector2)transform.position;
								num2 = Mathf.Atan2(vector.y, vector.x) * 57.29578f;
							}
							else
							{
								num2 = -90f;
							}
							VelocityUpdating = true;
							bulletEvent.Delta--;
						}
						if ((double)transform.position.y < -4.5)
						{
							if (bulletEvent.Delta == 0f && bulletEvent.EventType.Length == 2 && bulletEvent.EventType[1] == 1)
							{
								Vector2 vector2 = TargetPosition - (Vector2)transform.position;
								num2 = Mathf.Atan2(vector2.y, vector2.x) * 57.29578f;
							}
							else
							{
								num2 = 90f;
							}
							VelocityUpdating = true;
							bulletEvent.Delta--;
						}
						if (transform.position.x > 8f && !Gun.BelongToPlayer)
						{
							if (bulletEvent.Delta == 0f && bulletEvent.EventType.Length == 2 && bulletEvent.EventType[1] == 1)
							{
								Vector2 vector3 = TargetPosition - (Vector2)transform.position;
								num2 = Mathf.Atan2(vector3.y, vector3.x) * 57.29578f;
							}
							else
							{
								num2 = 180f;
							}
							VelocityUpdating = true;
							bulletEvent.Delta--;
						}
						if (transform.position.x < -8f && Gun.BelongToPlayer)
						{
							if (bulletEvent.Delta == 0f && bulletEvent.EventType.Length == 2 && bulletEvent.EventType[1] == 1)
							{
								Vector2 vector4 = TargetPosition - (Vector2)transform.position;
								num2 = Mathf.Atan2(vector4.y, vector4.x) * 57.29578f;
							}
							else
							{
								num2 = 0f;
							}
							VelocityUpdating = true;
							bulletEvent.Delta--;
						}
					}
					else if (bulletEvent.Delta < 0f)
					{
						bulletEvent.EvTimer = bulletEvent.EventDuration + 1;
					}
					break;
				case 11:
					Position += new Vector3(bulletEvent.Delta, 0f, 0f);
					VelocityUpdating = true;
					break;
				case 12:
					Position += new Vector3(0f, bulletEvent.Delta, 0f);
					VelocityUpdating = true;
					break;
				case 13:
					transform.localScale += new Vector3(bulletEvent.Delta, bulletEvent.Delta, 0f);
					VelocityUpdating = true;
					break;
				case 14:
					transform.localScale += new Vector3(0f, bulletEvent.Delta, 0f);
					VelocityUpdating = true;
					break;
				case 15:
					transform.localScale += new Vector3(bulletEvent.Delta, 0f, 0f);
					VelocityUpdating = true;
					break;
				case 16:
					Position += new Vector3(Mathf.Cos(num2 * (MathF.PI / 180f)) * bulletEvent.Delta, Mathf.Sin(num2 * (MathF.PI / 180f)) * bulletEvent.Delta, 0f);
					VelocityUpdating = true;
					break;
				case 17:
					Position += new Vector3(Mathf.Sin(num2 * (MathF.PI / 180f)) * bulletEvent.Delta, Mathf.Cos(num2 * (MathF.PI / 180f)) * bulletEvent.Delta, 0f);
					VelocityUpdating = true;
					break;
				case 18:
					Position += new Vector3(Mathf.Cos(num4 * (MathF.PI / 180f)) * bulletEvent.Delta, Mathf.Sin(num4 * (MathF.PI / 180f)) * bulletEvent.Delta, 0f);
					VelocityUpdating = true;
					break;
				case 19:
					Position += new Vector3(Mathf.Sin(num4 * (MathF.PI / 180f)) * bulletEvent.Delta, Mathf.Cos(num4 * (MathF.PI / 180f)) * bulletEvent.Delta, 0f);
					VelocityUpdating = true;
					break;
				default:
					throw new InvalidOperationException("unknown bullet event type" + bulletEvent.EventType[0]);
				}
				bulletEvent.EvTimer++;
				if (bulletEvent.EvTimer >= (float)bulletEvent.EventDuration)
				{
					EventRemoving = true;
				}
			}
		}
		if (Math.Abs(num3 - Acc) > 0.01f)
		{
			Acc = num3;
		}
		if (Math.Abs(num4 - AccAngle) > 0.01f)
		{
			AccAngle = num4;
		}
		if (HasAcc)
		{
			Vector2 vector9 = num3 * new Vector2(Mathf.Cos(num4 * (MathF.PI / 180f)), Mathf.Sin(num4 * (MathF.PI / 180f)));
			Vector2 vector10 = num * new Vector2(Mathf.Cos(num2 * (MathF.PI / 180f)), Mathf.Sin(num2 * (MathF.PI / 180f)));
			Vector2 vector11 = vector9 + vector10;
			num = vector11.magnitude;
			num2 = Mathf.Atan2(vector11.y, vector11.x) * 57.29578f;
		}
		if (Math.Abs(num - Speed) > 0.01f)
		{
			Speed = num;
		}
		if (Math.Abs(num2 - Angle) > 0.01f)
		{
			Angle = num2;
		}
		if (HasAcc)
		{
			SetVelocity();
		}
		else if (VelocityUpdating)
		{
			SetVelocity();
			VelocityUpdating = false;
		}
	}

	public virtual void Spawn()
	{
		transform.localPosition = new Vector3(Launcher.V2.x, Launcher.V2.y);
		FirstTickFlag = true;
		BulletEvents = Launcher.BulletEvents;
		foreach (BulletEvent bulletEvent in BulletEvents)
		{
			bulletEvent.Delta = 0f;
			bulletEvent.EvTimer = 0f;
		}
		HitRemainAmount = Launcher.Piece.HitAmount;
		EventExist = BulletEvents.Count > 0;
		gameObject.SetActive(value: true);
		Active = true;
	}

	protected virtual void FirstTick()
	{
		EffectWidget = EffectManager.CreateEffect(WidgetEffect, transform, 0f, 0f, local: true);
		ModifyEffect(EffectWidget);
		Speed = Launcher.Speed;
		Angle = Launcher.Angle;
		Acc = Launcher.SpeedAcc;
		AccAngle = Launcher.AccAngle;
		if (Gun.Target != null)
		{
			TargetPosition = Gun.Target.transform.position;
		}
		SetVelocity();
		Position = transform.localPosition;
	}

	protected virtual void Vanish()
	{
	}

	protected virtual void Die()
	{
		if (EffectWidget != null)
		{
			EffectWidget.transform.SetParent(Singleton<EffectManager>.Instance.transform);
			EffectWidget.DieForBullet();
		}
		LifeTick = 0;
		Speed = 0.01f;
		Angle = 0f;
		Acc = 0f;
		AccAngle = 0f;
		SetVelocity();
		BulletEvents?.Clear();
		if (Launcher != null)
		{
			Launcher.Active = false;
			Launcher.DeathPositionV2 = transform.localPosition;
			Launcher.DeathAngle = Angle;
			if (Launcher.Piece.IsParentPieceType3)
			{
				GunManager.DeathRattle(Launcher);
			}
			Launcher = null;
		}
		Active = false;
	}

	protected void ModifyEffect(EffectWidget effect)
	{
		EffectManager.ModifyEffect(effect, Piece.Scale, Launcher.Color);
	}

	private static float EventDataInitiProcess(float currentValue, float[][] eventNumber, int[] eventType, int groupIndex, int wayIndex, int duration)
	{
		if (eventType.Length == 1)
		{
			return ArrayCalcu(eventNumber, groupIndex, wayIndex) / (float)duration;
		}
		return eventType[1] switch
		{
			0 => ArrayCalcu(eventNumber, groupIndex, wayIndex) / (float)duration, 
			1 => (ArrayCalcu(eventNumber, groupIndex, wayIndex) - currentValue) / (float)duration, 
			2 => (ArrayCalcu(eventNumber, groupIndex, wayIndex) - 1f) * currentValue / (float)duration, 
			_ => throw new ArgumentOutOfRangeException(), 
		};
	}

	private static float ArrayCalcu(float[][] ps, int groupID, int wayID)
	{
		return ps.Length switch
		{
			0 => 0f, 
			1 => RandomDataCalcu(ps[0]), 
			2 => RandomDataCalcu(ps[0]) + RandomDataCalcu(ps[1]) * (float)groupID, 
			3 => RandomDataCalcu(ps[0]) + RandomDataCalcu(ps[1]) * (float)groupID + RandomDataCalcu(ps[2]) * (float)groupID * (float)groupID, 
			4 => RandomDataCalcu(ps[0]) + RandomDataCalcu(ps[1]) * (float)groupID + RandomDataCalcu(ps[2]) * (float)groupID * (float)groupID + RandomDataCalcu(ps[3]) * (float)wayID, 
			_ => throw new ArgumentOutOfRangeException(), 
		};
	}

	private static float RandomDataCalcu(float[] ps)
	{
		return ps.Length switch
		{
			0 => 0f, 
			1 => ps[0], 
			2 => ps[0] + UnityEngine.Random.Range(0f - ps[1], ps[1]), 
			_ => throw new ArgumentOutOfRangeException(), 
		};
	}
}
