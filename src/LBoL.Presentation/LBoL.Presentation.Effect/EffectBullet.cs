using LBoL.Base.Extensions;
using LBoL.Core;
using UnityEngine;

namespace LBoL.Presentation.Effect;

public abstract class EffectBullet
{
	public EffectBulletView EffectBulletView { get; set; }

	public Vector3 Position { get; set; }

	public Quaternion Rotation { get; set; }

	public bool Active { get; set; }

	public float Time { get; set; }

	public bool FirstTickFlag { get; set; } = true;

	public string EffectName { get; set; }

	public void Tick()
	{
		if (FirstTickFlag)
		{
			FirstTick();
		}
		Time += 1f / 60f;
		Calculation();
	}

	public virtual void FirstTick()
	{
		if (!EffectName.IsNullOrEmpty())
		{
			EffectManager.CreateEffect(EffectName, EffectBulletView.widgetRoot, 0f, 0f, local: true);
		}
		FirstTickFlag = false;
	}

	public virtual void Calculation()
	{
	}

	protected virtual void Die()
	{
		Active = false;
		Singleton<EffectManager>.Instance.Remove(this);
		EffectBulletView.Die();
	}
}
