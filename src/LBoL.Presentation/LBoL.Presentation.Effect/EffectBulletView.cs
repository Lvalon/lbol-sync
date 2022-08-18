using UnityEngine;

namespace LBoL.Presentation.Effect;

public class EffectBulletView : MonoBehaviour
{
	public Transform widgetRoot;

	public EffectBullet EffectBullet { get; set; }

	public void SetEffectBullet(EffectBullet eb)
	{
		EffectBullet = eb;
		eb.EffectBulletView = this;
		eb.Calculation();
		Refresh();
		name = eb.EffectName + "(EffectBullet)";
	}

	private void LateUpdate()
	{
		Refresh();
	}

	protected virtual void Refresh()
	{
		Transform transform = base.transform;
		transform.localPosition = EffectBullet.Position;
		transform.localRotation = EffectBullet.Rotation;
	}

	public void Die()
	{
		Object.Destroy(gameObject);
	}
}
