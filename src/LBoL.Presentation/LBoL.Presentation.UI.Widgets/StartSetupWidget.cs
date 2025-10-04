using System.Collections.Generic;
using LBoL.Core;
using LBoL.Core.Units;
using LBoL.Presentation.InputSystemExtend;
using LBoL.Presentation.UI.ExtraWidgets;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace LBoL.Presentation.UI.Widgets;

public class StartSetupWidget : MonoBehaviour
{
	[SerializeField]
	private Button button;

	[SerializeField]
	private Image usIcon;

	[SerializeField]
	private ExhibitWidget exhibitWidget;

	[SerializeField]
	private GameObject cursor;

	[SerializeField]
	private List<TextMeshProUGUI> spellText;

	[SerializeField]
	private List<TextMeshProUGUI> textList;

	[SerializeField]
	private List<TextMeshProUGUI> inactiveTextList;

	[SerializeField]
	private Button deckButton;

	[SerializeField]
	private Sprite fallbackSprite;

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
			usIcon.gameObject.GetComponentInParent<GamepadButtonCursor>().OnSelectChanged.AddListener(_usTsSource.OnGamepadSelectedChanged);
			_initialized = true;
		}
	}

	public void Set(UltimateSkill us, Exhibit exhibit)
	{
		Initialize();
		_us = us;
		usIcon.sprite = ((us != null) ? ResourcesHelper.TryGetSprite<UltimateSkill>(us.Id) : null);
		if (usIcon.sprite == null)
		{
			usIcon.sprite = fallbackSprite;
		}
		if (us != null)
		{
			_usTsSource.enabled = true;
			_usTsSource.Skill = us;
			foreach (TextMeshProUGUI item in spellText)
			{
				item.text = "StartGame.SkillSpellCard".LocalizeFormat(us.Config.PowerCost);
			}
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
			text.gameObject.SetActive(active);
		}
		foreach (TextMeshProUGUI inactiveText in inactiveTextList)
		{
			inactiveText.gameObject.SetActive(!active);
		}
	}
}
