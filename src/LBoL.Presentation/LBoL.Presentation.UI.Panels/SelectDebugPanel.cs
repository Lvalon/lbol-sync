using System;
using System.Collections.Generic;
using LBoL.Base;
using LBoL.Base.Extensions;
using LBoL.ConfigData;
using LBoL.Core;
using LBoL.Core.Stations;
using LBoL.Core.Units;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace LBoL.Presentation.UI.Panels;

public class SelectDebugPanel : UiPanel<SelectDebugContentStation>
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
	private Button buttonTemplate;

	[SerializeField]
	private Button selectNormal;

	[SerializeField]
	private Button selectRealName;

	[SerializeField]
	private Button selectAdventure;

	private SelectDebugContentStation Station { get; set; }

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
			if (enemyGroupConfig == null)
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
			Button button = UnityEngine.Object.Instantiate(buttonTemplate, layout);
			string text = enemyGroupConfig.Name;
			button.transform.Find("Text").GetComponent<TextMeshProUGUI>().text = text;
			button.onClick.AddListener(() =>
			{
				Station.SetEnemy(entry);
				Hide();
			});
			button.gameObject.SetActive(value: true);
		}
	}

	private void CreateAdventureButtons()
	{
		foreach (Type adv in Library.EnumerateAdventureTypes())
		{
			Button button = UnityEngine.Object.Instantiate(buttonTemplate, layout);
			string text = adv.Name;
			AdventureConfig adventureConfig = AdventureConfig.FromId(text);
			if (adventureConfig != null)
			{
				text = adventureConfig.HostName + ": " + adventureConfig.Title;
			}
			button.transform.Find("Text").GetComponent<TextMeshProUGUI>().text = text;
			button.onClick.AddListener(() =>
			{
				Station.SetAdventure(adv);
				Hide();
			});
			button.gameObject.SetActive(value: true);
		}
	}

	private static IEnumerable<EnemyGroupEntry> EnumerateEnemyUnitEntries()
	{
		foreach (var (type, enemyUnitConfig) in Library.EnumerateEnemyUnitTypes())
		{
			if (enemyUnitConfig == null)
			{
				Debug.LogWarning("Cannot find EnemyConfig for " + type.Name + ", skipped");
			}
			else if (!enemyUnitConfig.OnlyLore)
			{
				yield return new EnemyGroupEntry(enemyUnitConfig.Id, enemyUnitConfig.Type, rollBossExhibit: false, "Single", new Vector2(-3f, 0.5f)) { type };
			}
		}
	}

	private void SelectNormal()
	{
		_selectionType = SelectionType.Normal;
		selectNormal.enabled = false;
		selectRealName.enabled = true;
		selectAdventure.enabled = true;
		layout.DestroyChildren();
		CreateEnemyButtons();
	}

	private void SelectRealName()
	{
		_selectionType = SelectionType.RealName;
		selectNormal.enabled = true;
		selectRealName.enabled = false;
		selectAdventure.enabled = true;
		layout.DestroyChildren();
		CreateEnemyButtons();
	}

	private void SelectAdventure()
	{
		_selectionType = SelectionType.Adventure;
		selectNormal.enabled = true;
		selectRealName.enabled = true;
		selectAdventure.enabled = false;
		layout.DestroyChildren();
		CreateAdventureButtons();
	}

	protected override void OnShowing(SelectDebugContentStation payload)
	{
		Station = payload;
		SelectNormal();
	}

	protected override void OnHided()
	{
		Station = null;
		layout.DestroyChildren();
	}
}
