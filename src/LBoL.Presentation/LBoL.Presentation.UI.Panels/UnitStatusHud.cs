using LBoL.Core.Units;
using LBoL.Presentation.UI.Widgets;
using LBoL.Presentation.Units;
using UnityEngine;

namespace LBoL.Presentation.UI.Panels;

[AddComponentMenu(null)]
public class UnitStatusHud : UiPanel
{
	[SerializeField]
	private Transform mainLayer;

	[SerializeField]
	private Transform chatLayer;

	[SerializeField]
	private UnitStatusWidget statusTemplate;

	[SerializeField]
	private UnitInfoWidget unitInfoTemplate;

	[SerializeField]
	private DollInfoWidget dollInfoTemplate;

	[SerializeField]
	private ChatWidget chatTemplate;

	public override PanelLayer Layer => PanelLayer.Bottom;

	public void HideAll()
	{
		mainLayer.gameObject.SetActive(value: false);
		chatLayer.gameObject.SetActive(value: false);
	}

	public void RevealAll()
	{
		mainLayer.gameObject.SetActive(value: true);
		chatLayer.gameObject.SetActive(value: true);
	}

	public UnitStatusWidget CreateStatusWidget(Unit unit)
	{
		UnitStatusWidget unitStatusWidget = Object.Instantiate(statusTemplate, mainLayer);
		unitStatusWidget.Unit = unit;
		return unitStatusWidget;
	}

	public UnitInfoWidget CreateInfoWidget(Unit unit)
	{
		UnitInfoWidget unitInfoWidget = Object.Instantiate(unitInfoTemplate, mainLayer);
		unitInfoWidget.Unit = unit;
		return unitInfoWidget;
	}

	public DollInfoWidget CreateDollWidget(Doll doll)
	{
		DollInfoWidget dollInfoWidget = Object.Instantiate(dollInfoTemplate, mainLayer);
		dollInfoWidget.Doll = doll;
		return dollInfoWidget;
	}

	public ChatWidget CreateChatWidget(UnitView unitView)
	{
		ChatWidget chatWidget = Object.Instantiate(chatTemplate, chatLayer);
		chatWidget.TargetTransform = unitView.ChatPoint;
		return chatWidget;
	}

	public void StatusToFront(Transform widget)
	{
		widget.SetParent(transform);
		widget.SetParent(mainLayer);
	}
}
