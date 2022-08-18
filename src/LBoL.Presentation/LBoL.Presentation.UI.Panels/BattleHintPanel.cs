using DG.Tweening;
using LBoL.Base.Extensions;
using LBoL.Core.SaveData;
using LBoL.Presentation.UI.Dialogs;
using LBoL.Presentation.UI.ExtraWidgets;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace LBoL.Presentation.UI.Panels;

public class BattleHintPanel : UiPanel, IInputActionHandler
{
	[SerializeField]
	private RawImage bg;

	[SerializeField]
	private CanvasGroup introGroup;

	[SerializeField]
	private CanvasGroup basicBattleGroup;

	[SerializeField]
	private CanvasGroup manaGroup;

	[SerializeField]
	private CanvasGroup manaPanelGroup;

	[SerializeField]
	private CanvasGroup blockShieldGroup;

	[SerializeField]
	private CanvasGroup intentionGroup;

	[SerializeField]
	private CanvasGroup ultimateSkillGroup;

	[SerializeField]
	private GameObject navigationRoot;

	[SerializeField]
	private TextMeshProUGUI pageInfoText;

	[SerializeField]
	private Button showPrevButton;

	[SerializeField]
	private Button showNextButton;

	[SerializeField]
	private Button detailedButton;

	[SerializeField]
	private Button briefButton;

	[SerializeField]
	private Button dontShowButton;

	private CanvasGroup[] _detailedGroups;

	private CanvasGroup[] _briefGroups;

	private bool _detailed;

	private int _currentGroupIndex;

	private const float BgFinalAlpha = 0.95f;

	private const float PageTweenDeltaX = 500f;

	private const float PageTweenDuration = 0.2f;

	private void Awake()
	{
		_detailedGroups = new CanvasGroup[6] { basicBattleGroup, manaGroup, manaPanelGroup, blockShieldGroup, intentionGroup, ultimateSkillGroup };
		_briefGroups = new CanvasGroup[4] { manaGroup, manaPanelGroup, blockShieldGroup, ultimateSkillGroup };
		showPrevButton.onClick.AddListener(ShowPrevPage);
		showNextButton.onClick.AddListener(ShowNextPage);
	}

	public override void OnLocaleChanged()
	{
		SimpleTooltipSource.CreateWithTooltipKey(detailedButton.gameObject, "DetailedHint").WithPosition(TooltipDirection.Top, TooltipAlignment.Max);
		detailedButton.onClick.AddListener(OnDetailedClick);
		SimpleTooltipSource.CreateWithTooltipKey(briefButton.gameObject, "BriefHint").WithPosition(TooltipDirection.Top, TooltipAlignment.Max);
		briefButton.onClick.AddListener(OnBriefClick);
		SimpleTooltipSource.CreateWithTooltipKey(dontShowButton.gameObject, "DontShowHint").WithPosition(TooltipDirection.Top, TooltipAlignment.Max);
		dontShowButton.onClick.AddListener(OnDontShowClick);
	}

	protected override void OnShowing()
	{
		bg.color = Color.black.WithA(0f);
		introGroup.alpha = 0f;
		navigationRoot.SetActive(value: false);
		CanvasGroup[] detailedGroups = _detailedGroups;
		for (int i = 0; i < detailedGroups.Length; i++)
		{
			detailedGroups[i].gameObject.SetActive(value: false);
		}
		_currentGroupIndex = -1;
	}

	private void OnDetailedClick()
	{
		GameMaster.HintLevel = HintLevel.Detailed;
		_detailed = true;
		detailedButton.interactable = false;
		briefButton.interactable = false;
		dontShowButton.interactable = false;
		ShowNextPage();
	}

	private void OnBriefClick()
	{
		GameMaster.HintLevel = HintLevel.Brief;
		_detailed = false;
		detailedButton.interactable = false;
		briefButton.interactable = false;
		dontShowButton.interactable = false;
		ShowNextPage();
	}

	private void OnDontShowClick()
	{
		UiManager.GetDialog<MessageDialog>().Show(new MessageContent
		{
			TextKey = "DontShowHintWarning",
			Buttons = DialogButtons.ConfirmCancel,
			OnConfirm = () =>
			{
				GameMaster.HintLevel = HintLevel.DontShow;
				Hide();
			}
		});
	}

	private void ShowNextPage()
	{
		CanvasGroup[] array = (_detailed ? _detailedGroups : _briefGroups);
		if (_currentGroupIndex == array.Length - 1)
		{
			UiManager.GetDialog<MessageDialog>().Show(new MessageContent
			{
				TextKey = "CloseBattleHint",
				Buttons = DialogButtons.ConfirmCancel,
				OnConfirm = () =>
				{
					Hide();
				}
			});
			return;
		}
		if (_currentGroupIndex < 0)
		{
			introGroup.DOFade(0f, 0.2f).SetUpdate(isIndependentUpdate: true).OnComplete(() =>
			{
				introGroup.gameObject.SetActive(value: false);
			});
		}
		else
		{
			CanvasGroup current = array[_currentGroupIndex];
			DOTween.Sequence().Join(current.DOFade(0f, 0.2f)).Join(current.transform.DOLocalMoveX(-500f, 0.2f).From(0f))
				.SetUpdate(isIndependentUpdate: true)
				.OnComplete(() =>
				{
					current.gameObject.SetActive(value: false);
				});
		}
		_currentGroupIndex++;
		navigationRoot.SetActive(value: true);
		pageInfoText.text = $"{_currentGroupIndex + 1}/{array.Length}";
		CanvasGroup obj = array[_currentGroupIndex];
		obj.gameObject.SetActive(value: true);
		obj.DOFade(1f, 0.2f).From(0f).SetUpdate(isIndependentUpdate: true);
		obj.transform.DOLocalMoveX(0f, 0.2f).From(500f).SetUpdate(isIndependentUpdate: true);
		showPrevButton.interactable = true;
	}

	private void ShowPrevPage()
	{
		CanvasGroup[] array = (_detailed ? _detailedGroups : _briefGroups);
		if (_currentGroupIndex >= 0)
		{
			CanvasGroup current = array[_currentGroupIndex];
			DOTween.Sequence().Join(current.DOFade(0f, 0.2f)).Join(current.transform.DOLocalMoveX(500f, 0.2f).From(0f))
				.SetUpdate(isIndependentUpdate: true)
				.OnComplete(() =>
				{
					current.gameObject.SetActive(value: false);
				});
			_currentGroupIndex--;
			if (_currentGroupIndex < 0)
			{
				navigationRoot.SetActive(value: false);
				introGroup.gameObject.SetActive(value: true);
				introGroup.DOFade(1f, 0.2f).From(0f).SetUpdate(isIndependentUpdate: true)
					.OnComplete(() =>
					{
						detailedButton.interactable = true;
						briefButton.interactable = true;
						dontShowButton.interactable = true;
					});
				showPrevButton.interactable = _currentGroupIndex > 0;
			}
			else
			{
				pageInfoText.text = $"{_currentGroupIndex + 1}/{array.Length}";
				CanvasGroup obj = array[_currentGroupIndex];
				obj.gameObject.SetActive(value: true);
				obj.DOFade(1f, 0.2f).From(0f).SetUpdate(isIndependentUpdate: true);
				obj.transform.DOLocalMoveX(0f, 0.2f).From(-500f).SetUpdate(isIndependentUpdate: true);
			}
			showNextButton.interactable = true;
		}
		else
		{
			Debug.LogError($"Cannot show prev page while currentGroupIndex = {_currentGroupIndex}");
		}
	}

	public void StartBattleHint()
	{
		bg.DOFade(0.95f, 0.2f).SetUpdate(isIndependentUpdate: true);
		introGroup.gameObject.SetActive(value: true);
		introGroup.DOFade(1f, 0.2f).From(0f).SetUpdate(isIndependentUpdate: true);
		detailedButton.interactable = true;
		briefButton.interactable = true;
		dontShowButton.interactable = true;
	}
}
