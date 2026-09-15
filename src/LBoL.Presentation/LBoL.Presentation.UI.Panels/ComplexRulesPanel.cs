using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using LBoL.Base.Extensions;
using LBoL.ConfigData;
using LBoL.Core;
using LBoL.Presentation.InputSystemExtend;
using LBoL.Presentation.UI.ExtraWidgets;
using LBoL.Presentation.UI.Widgets;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace LBoL.Presentation.UI.Panels;

public class ComplexRulesPanel : UiPanel, IInputActionHandler
{
	[UsedImplicitly]
	private sealed class StringTableEntry
	{
		public string Name;

		public string Description;
	}

	[SerializeField]
	private Transform titleRoot;

	[SerializeField]
	private RectTransform rightContent;

	[SerializeField]
	private RectTransform entityContent;

	[SerializeField]
	private TextMeshProUGUI descriptionText;

	[SerializeField]
	private GameObject titleTemplate;

	[SerializeField]
	private CardWidget cardTemplate;

	[SerializeField]
	private MuseumExhibitWidget exhibitTemplate;

	[SerializeField]
	private Button bgButton;

	[SerializeField]
	private Vector2 entitySpacing;

	private Dictionary<string, StringTableEntry> _stringTable;

	private readonly List<GameObject> _entityList = new List<GameObject>();

	private CanvasGroup _canvasGroup;

	private bool _cardDetailVisible;

	public override async UniTask CustomLocalizationAsync()
	{
		_stringTable = await Localization.LoadFileAsync<StringTableEntry>("Rule");
		foreach (StringTableEntry value in _stringTable.Values)
		{
			value.Description = StringDecorator.Decorate(RuntimeFormatter.FormatWithBuiltins(value.Description));
		}
	}

	public override void OnLocaleChanged()
	{
		CustomLocalizationAsync();
		LoadRule();
	}

	protected override void OnShowing()
	{
		descriptionText.text = "";
		_entityList.Clear();
		entityContent.DestroyChildren();
		_canvasGroup.interactable = true;
		LoadRule();
		UiManager.PushActionHandler(this);
	}

	protected override void OnHiding()
	{
		_canvasGroup.interactable = false;
		UiManager.PopActionHandler(this);
	}

	void IInputActionHandler.OnCancel()
	{
		if (Singleton<InputDeviceManager>.Instance.CurrentInputDevice == InputDeviceType.Gamepad)
		{
			AudioManager.Button(1);
		}
		Hide();
	}

	private void Awake()
	{
		bgButton.onClick.AddListener(Hide);
		rightContent.sizeDelta = Vector2.zero;
		titleTemplate.SetActive(value: false);
		cardTemplate.gameObject.SetActive(value: false);
		exhibitTemplate.gameObject.SetActive(value: false);
		_canvasGroup = GetComponent<CanvasGroup>();
	}

	private void Update()
	{
		if (IsVisible)
		{
			CardDetailPanel panel = UiManager.GetPanel<CardDetailPanel>();
			bool flag = panel != null && panel.IsVisible;
			if (flag != _cardDetailVisible)
			{
				_cardDetailVisible = flag;
				_canvasGroup.interactable = !flag;
			}
		}
	}

	private void LoadRule()
	{
		titleRoot.transform.DestroyChildren();
		foreach (RuleConfig config in RuleConfig.AllConfig())
		{
			int num = RuleConfig.AllConfig().IndexOf(config);
			GameObject gameObject = Object.Instantiate(titleTemplate, titleRoot);
			gameObject.SetActive(value: true);
			_stringTable.TryGetValue(config.Id, out var value);
			gameObject.GetComponentInChildren<TextMeshProUGUI>().text = ((value != null) ? value.Name : "");
			gameObject.GetComponent<Button>().onClick.AddListener(() =>
			{
				SetDescription(config);
			});
			if (num == 0)
			{
				gameObject.AddComponent<GamepadNavigationOrigin>();
			}
		}
		RuleConfig ruleConfig = RuleConfig.FromId("General");
		if (ruleConfig != null)
		{
			SetDescription(ruleConfig);
		}
	}

	private void SetDescription(RuleConfig ruleConfig)
	{
		_stringTable.TryGetValue(ruleConfig.Id, out var value);
		descriptionText.text = ((value != null) ? value.Description : "");
		_entityList.Clear();
		entityContent.DestroyChildren();
		foreach (string cardId in ruleConfig.CardIds)
		{
			CardWidget cardWidget = Object.Instantiate(cardTemplate, entityContent);
			cardWidget.Card = Library.CreateCard(cardId);
			cardWidget.GetComponent<ShowingCard>().SetScale(1f, 1.2f);
			cardWidget.gameObject.SetActive(value: true);
			_entityList.Add(cardWidget.gameObject);
		}
		foreach (string exhibitId in ruleConfig.ExhibitIds)
		{
			MuseumExhibitWidget museumExhibitWidget = Object.Instantiate(exhibitTemplate, entityContent);
			museumExhibitWidget.Exhibit = Library.CreateExhibit(exhibitId);
			museumExhibitWidget.gameObject.SetActive(value: true);
			_entityList.Add(museumExhibitWidget.gameObject);
		}
		SetContentSize();
	}

	private void SetContentSize()
	{
		RectTransform component = descriptionText.GetComponent<RectTransform>();
		descriptionText.margin.Deconstruct(out var x, out var y, out var z, out var w);
		float num = x;
		float num2 = y;
		float num3 = z;
		float num4 = w;
		descriptionText.GetPreferredValues(component.rect.width - num - num3, component.rect.height - num2 - num4).Deconstruct(out w, out z);
		float num5 = z + num2 + num4;
		component.sizeDelta = new Vector2(0f, num5);
		float num6 = 100f;
		int num7 = ((_entityList.Count > 0) ? 1 : 0);
		float num8 = cardTemplate.GetComponent<RectTransform>().rect.height + entitySpacing.y;
		float width = entityContent.rect.width;
		foreach (GameObject entity in _entityList)
		{
			RectTransform component2 = entity.GetComponent<RectTransform>();
			if (num6 + component2.rect.width + entitySpacing.x > width)
			{
				num6 = 100f;
				num7++;
			}
			component2.anchoredPosition = new Vector2(num6 + component2.rect.width / 2f, (float)(-(num7 - 1)) * num8 - component2.rect.height / 2f);
			num6 += component2.rect.width + entitySpacing.x;
		}
		float num9 = num8 * (float)num7;
		entityContent.sizeDelta = new Vector2(0f, num9);
		rightContent.sizeDelta = new Vector2(0f, num5 + num9);
	}
}
