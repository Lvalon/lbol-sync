using System.Collections.Generic;
using System.Linq;
using LBoL.Base;
using LBoL.Base.Extensions;
using LBoL.Core.Units;
using LBoL.Presentation.UI.ExtraWidgets;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace LBoL.Presentation.UI.Widgets;

public class StartStatusWidget : MonoBehaviour
{
	[SerializeField]
	private TextMeshProUGUI characterName;

	[SerializeField]
	private TextMeshProUGUI characterSubName;

	[SerializeField]
	private TextMeshProUGUI healthValue;

	[SerializeField]
	private TextMeshProUGUI goldValue;

	[SerializeField]
	private Image healthIcon;

	[SerializeField]
	private Image goldIcon;

	[SerializeField]
	private List<GameObject> characterRateList;

	[SerializeField]
	private AssociationList<ManaColor, GameObject> reviewButtonManaList;

	[SerializeField]
	private GameObject manaLayout;

	[SerializeField]
	private BaseManaWidget manaPrefab;

	private void Awake()
	{
		SimpleTooltipSource.CreateWithGeneralKey(healthIcon.gameObject, "StartGame.StartHp").WithPosition(TooltipDirection.Top, TooltipAlignment.Max);
		SimpleTooltipSource.CreateWithGeneralKey(goldIcon.gameObject, "StartGame.StartMoney").WithPosition(TooltipDirection.Top, TooltipAlignment.Max);
		manaPrefab.gameObject.SetActive(value: false);
	}

	public void SetCharacter(PlayerUnit player)
	{
		characterName.text = player.Name;
		characterSubName.text = player.Title;
		healthValue.text = player.Config.MaxHp.ToString();
		goldValue.text = player.Config.InitialMoney.ToString();
		foreach (ManaColor color in ManaColors.Colors)
		{
			if (reviewButtonManaList.ContainsKey(color))
			{
				reviewButtonManaList[color].SetActive(player.Config.InitialMana.HasColor(color));
			}
		}
	}

	public void SetSetup(ManaGroup totalMana, int rate)
	{
		for (int i = 0; i < characterRateList.Count(); i++)
		{
			characterRateList[i].SetActive(i < rate);
		}
		manaLayout.transform.DestroyChildren();
		foreach (ManaColor color in ManaColors.Colors)
		{
			for (int j = 0; j < totalMana.GetValue(color); j++)
			{
				BaseManaWidget baseManaWidget = Object.Instantiate(manaPrefab, manaLayout.transform);
				baseManaWidget.SetBaseMana(color);
				baseManaWidget.gameObject.SetActive(value: true);
			}
		}
	}
}
