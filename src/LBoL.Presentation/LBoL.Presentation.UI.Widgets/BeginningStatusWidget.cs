using LBoL.Base;
using LBoL.Base.Extensions;
using LBoL.Presentation.UI.ExtraWidgets;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace LBoL.Presentation.UI.Widgets;

public class BeginningStatusWidget : MonoBehaviour
{
	[SerializeField]
	private GameObject manaLayout;

	[SerializeField]
	private TextMeshProUGUI healthValue;

	[SerializeField]
	private TextMeshProUGUI goldValue;

	[SerializeField]
	private Image healthIcon;

	[SerializeField]
	private Image goldIcon;

	[SerializeField]
	private BaseManaWidget manaPrefab;

	[SerializeField]
	private AssociationList<ManaColor, Sprite> baseManaSpriteTable;

	private void Awake()
	{
		SimpleTooltipSource.CreateWithGeneralKey(healthIcon.gameObject, "StartGame.StartHp").WithPosition(TooltipDirection.Top, TooltipAlignment.Max);
		SimpleTooltipSource.CreateWithGeneralKey(goldIcon.gameObject, "StartGame.StartMoney").WithPosition(TooltipDirection.Top, TooltipAlignment.Max);
	}

	public void Init(ManaGroup mana, int health, int gold)
	{
		manaLayout.transform.DestroyChildren();
		foreach (ManaColor color in ManaColors.Colors)
		{
			for (int i = 0; i < mana.GetValue(color); i++)
			{
				Object.Instantiate(manaPrefab, manaLayout.transform).SetColor(color, baseManaSpriteTable.GetValueOrDefault(color));
			}
		}
		healthValue.text = health.ToString();
		goldValue.text = gold.ToString();
	}
}
