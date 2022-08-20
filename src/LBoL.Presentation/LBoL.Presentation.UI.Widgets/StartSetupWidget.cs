using System.Collections.Generic;
using LBoL.Core;
using LBoL.Core.Units;
using LBoL.Presentation.UI.ExtraWidgets;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace LBoL.Presentation.UI.Widgets;

public class StartSetupWidget : MonoBehaviour
{
	[SerializeField]
	private Button button;

	[SerializeField]
	[FormerlySerializedAs("spellCardIcon")]
	private Image usIcon;

	[SerializeField]
	private ExhibitWidget exhibitWidget;

	[SerializeField]
	private GameObject cursor;

	[SerializeField]
	private TMP_FontAsset activeFont;

	[SerializeField]
	private TMP_FontAsset inactiveFont;

	[SerializeField]
	private Color activeColor;

	[SerializeField]
	private Color inactiveColor;

	[SerializeField]
	private List<TextMeshProUGUI> textList;

	[SerializeField]
	private Button deckButton;

	private UltimateSkill _us;

	private UltimateSkillTooltipSource _usTsSource;

	private bool _initialized;

	public UltimateSkill Us => _us;

	public Button DeckButton => deckButton;

	public Exhibit Exhibit => exhibitWidget.Exhibit;

	private void Awake()
	{
		Initialize();
	}

	private void Initialize()
	{
		if (!_initialized)
		{
			_usTsSource = usIcon.gameObject.AddComponent<UltimateSkillTooltipSource>();
			_usTsSource.enabled = false;
			_initialized = true;
		}
	}

	public void Set(UltimateSkill us, Exhibit exhibit)
	{
		Initialize();
		_us = us;
		usIcon.sprite = ((us != null) ? ResourcesHelper.TryGetSprite<UltimateSkill>(us.Id) : null);
		if (us != null)
		{
			_usTsSource.enabled = true;
			_usTsSource.Skill = us;
		}
		else
		{
			_usTsSource.enabled = false;
		}
		exhibitWidget.Exhibit = exhibit;
	}

	public void SelectThisSkill(bool active)
	{
		cursor.SetActive(active);
		foreach (TextMeshProUGUI text in textList)
		{
			if (active)
			{
				text.color = activeColor;
				text.font = activeFont;
			}
			else
			{
				text.color = inactiveColor;
				text.font = inactiveFont;
			}
		}
	}
}
