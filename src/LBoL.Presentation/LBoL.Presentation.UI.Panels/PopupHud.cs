using System.Collections;
using System.Collections.Generic;
using LBoL.Base;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Presentation.UI.ExtraWidgets;
using UnityEngine;

namespace LBoL.Presentation.UI.Panels;

public class PopupHud : UiPanel
{
	private class PopSource
	{
		public int PopValue { get; }

		public Color PopColor { get; }

		public PopSource(int popValue, Color popColor)
		{
			PopValue = popValue;
			PopColor = popColor;
		}
	}

	[SerializeField]
	private DamagePopup damagePopup;

	private const float Interval = 0.1f;

	private static readonly Color BlockColor = new Color32(108, 216, 209, byte.MaxValue);

	private static readonly Color ShieldColor = new Color32(76, 182, 242, byte.MaxValue);

	private static readonly Color PlayerHitColor = new Color32(byte.MaxValue, 77, 77, byte.MaxValue);

	private static readonly Color EnemyHitColor = Color.white;

	private static readonly Color HealColor = new Color32(153, 245, 125, byte.MaxValue);

	public override PanelLayer Layer => PanelLayer.Base;

	public static PopupHud Instance { get; private set; }

	public void Awake()
	{
		Instance = this;
		damagePopup.gameObject.SetActive(value: false);
	}

	public void DamagePopupFromScene(DamageInfo damage, Vector3 worldPosition, bool sourceIsPlayer = false)
	{
		StartCoroutine(DamagePopupRunner(damage, worldPosition, sourceIsPlayer));
	}

	private IEnumerator DamagePopupRunner(DamageInfo damage, Vector3 worldPosition, bool sourceIsPlayer)
	{
		List<PopSource> list = new List<PopSource>();
		if (damage.DamageBlocked > 0f)
		{
			list.Add(new PopSource(damage.DamageBlocked.RoundToInt(), BlockColor));
		}
		if (damage.DamageShielded > 0f)
		{
			list.Add(new PopSource(damage.DamageShielded.RoundToInt(), ShieldColor));
		}
		if (damage.Damage > 0f || list.Count == 0)
		{
			List<PopSource> list2 = list;
			int popValue = damage.Damage.RoundToInt();
			Color popColor;
			if (damage.DamageType != DamageType.HpLose)
			{
				popColor = (sourceIsPlayer ? EnemyHitColor : PlayerHitColor);
			}
			else
			{
				popColor = PlayerHitColor;
			}
			list2.Add(new PopSource(popValue, popColor));
		}
		foreach (PopSource item in list)
		{
			PopupFromScene(item.PopValue, item.PopColor, worldPosition);
			yield return new WaitForSeconds(0.1f);
		}
	}

	public void HealPopupFromScene(int healAmount, Vector3 worldPosition)
	{
		PopupFromScene(healAmount, HealColor, worldPosition);
	}

	private void PopupFromScene(int popValue, Color color, Vector3 worldPosition)
	{
		DamagePopup damagePopup = Object.Instantiate(this.damagePopup, transform);
		damagePopup.transform.localPosition = CameraController.ScenePositionToLocalPositionInRectTransform(worldPosition, (RectTransform)transform);
		damagePopup.tmp.text = popValue.ToString();
		damagePopup.tmp.color = color;
		damagePopup.Show();
	}
}
