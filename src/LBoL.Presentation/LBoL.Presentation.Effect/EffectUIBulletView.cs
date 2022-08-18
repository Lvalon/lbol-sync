using UnityEngine;

namespace LBoL.Presentation.Effect;

public class EffectUIBulletView : EffectBulletView
{
	protected override void Refresh()
	{
		RectTransform component = GetComponent<RectTransform>();
		component.position = EffectBullet.Position;
		component.localRotation = EffectBullet.Rotation;
	}
}
