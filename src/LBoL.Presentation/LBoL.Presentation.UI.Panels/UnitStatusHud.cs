using LBoL.Core;
using LBoL.Core.Units;
using LBoL.Presentation.UI.Widgets;
using LBoL.Presentation.Units;
using UnityEngine;

namespace LBoL.Presentation.UI.Panels;

[AddComponentMenu(null)]
public class UnitStatusHud : UiPanel
{
	[SerializeField]
	private Transform root;

	[SerializeField]
	private UnitStatusWidget statusTemplate;

	[SerializeField]
	private UnitInfoWidget unitInfoTemplate;

	[SerializeField]
	private ChatWidget chatTemplate;

	public override PanelLayer Layer => PanelLayer.Bottom;

	public static string SeRemoveStr { get; set; }

	public static string SeAmuletStr { get; set; }

	public void HideAll()
	{
		root.gameObject.SetActive(value: false);
	}

	public void RevealAll()
	{
		root.gameObject.SetActive(value: true);
	}

	public override void OnLocaleChanged()
	{
		SeRemoveStr = "UI.SeRemove".Localize();
		SeAmuletStr = "UI.SeAmulet".Localize();
	}

	public UnitStatusWidget CreateStatusWidget(Unit unit)
	{
		UnitStatusWidget unitStatusWidget = Object.Instantiate(statusTemplate, root);
		unitStatusWidget.Unit = unit;
		return unitStatusWidget;
	}

	public UnitInfoWidget CreateInfoWidget(Unit unit)
	{
		UnitInfoWidget unitInfoWidget = Object.Instantiate(unitInfoTemplate, root);
		unitInfoWidget.Unit = unit;
		return unitInfoWidget;
	}

	public ChatWidget CreateChatWidget(UnitView unitView)
	{
		ChatWidget chatWidget = Object.Instantiate(chatTemplate, root);
		chatWidget.TargetTransform = unitView.ChatPoint;
		return chatWidget;
	}
}
