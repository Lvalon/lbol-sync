using System.Linq;
using LBoL.Base;
using LBoL.Base.Extensions;
using LBoL.ConfigData;
using LBoL.Core;
using LBoL.Core.Adventures;
using LBoL.Core.Stations;
using LBoL.Core.Units;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace LBoL.Presentation.UI.Panels;

public class SelectDebugPanel : UiPanel<BattleAdvTestStation>
{
	private enum SelectionType
	{
		Normal,
		RealName,
		Adventure
	}

	private SelectionType _selectionType;

	[SerializeField]
	private Transform layout;

	[SerializeField]
	private Transform advLayout;

	[SerializeField]
	private Button buttonTemplate;

	[SerializeField]
	private Button selectNormal;

	[SerializeField]
	private Button selectRealName;

	[SerializeField]
	private Button selectAdventure;

	private BattleAdvTestStation Station { get; set; }

	public void Awake()
	{
		buttonTemplate.gameObject.SetActive(value: false);
		selectNormal.onClick.AddListener(SelectNormal);
		selectRealName.onClick.AddListener(SelectRealName);
		selectAdventure.onClick.AddListener(SelectAdventure);
		selectNormal.enabled = false;
	}

	private void CreateEnemyButtons()
	{
		foreach (EnemyGroupEntry entry in Library.EnumerateEnemyGroupEntries())
		{
			EnemyGroupConfig enemyGroupConfig = EnemyGroupConfig.FromId(entry.Id);
			if (enemyGroupConfig == null || enemyGroupConfig.IsSub)
			{
				continue;
			}
			switch (_selectionType)
			{
			case SelectionType.Normal:
				if (enemyGroupConfig.EnemyType != EnemyType.Normal)
				{
					continue;
				}
				break;
			case SelectionType.RealName:
				if (enemyGroupConfig.EnemyType == EnemyType.Normal)
				{
					continue;
				}
				break;
			}
			Button button = Object.Instantiate(buttonTemplate, layout);
			string text = enemyGroupConfig.Name;
			button.transform.Find("Text").GetComponent<TextMeshProUGUI>().text = text;
			button.onClick.AddListener(() =>
			{
				Station.SetEnemy(entry);
				Hide();
			});
			button.gameObject.SetActive(value: true);
		}
		layout.gameObject.SetActive(value: true);
		advLayout.gameObject.SetActive(value: false);
	}

	private void CreateAdventureButtons()
	{
		foreach (Adventure adv in from a in Library.EnumerateAdventureTypes().Select(Library.CreateAdventure)
			orderby a.Config.No
			select a)
		{
			Button button = Object.Instantiate(buttonTemplate, advLayout);
			TextMeshProUGUI componentInChildren = button.transform.GetComponentInChildren<TextMeshProUGUI>();
			componentInChildren.text = adv.Config.No + ". " + adv.HostName + ": " + adv.Title;
			componentInChildren.alignment = TextAlignmentOptions.Left;
			button.onClick.AddListener(() =>
			{
				Station.SetAdventure(adv);
				Hide();
			});
			button.gameObject.SetActive(value: true);
		}
		layout.gameObject.SetActive(value: false);
		advLayout.gameObject.SetActive(value: true);
	}

	private void SelectNormal()
	{
		_selectionType = SelectionType.Normal;
		selectNormal.enabled = false;
		selectRealName.enabled = true;
		selectAdventure.enabled = true;
		ClearContent();
		CreateEnemyButtons();
	}

	private void SelectRealName()
	{
		_selectionType = SelectionType.RealName;
		selectNormal.enabled = true;
		selectRealName.enabled = false;
		selectAdventure.enabled = true;
		ClearContent();
		CreateEnemyButtons();
	}

	private void SelectAdventure()
	{
		_selectionType = SelectionType.Adventure;
		selectNormal.enabled = true;
		selectRealName.enabled = true;
		selectAdventure.enabled = false;
		ClearContent();
		CreateAdventureButtons();
	}

	protected override void OnShowing(BattleAdvTestStation payload)
	{
		Station = payload;
		SelectNormal();
	}

	protected override void OnHided()
	{
		Station = null;
		ClearContent();
	}

	private void ClearContent()
	{
		layout.DestroyChildren();
		advLayout.DestroyChildren();
	}
}
