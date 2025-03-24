using System;
using System.Linq;
using DG.Tweening;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Core.Helpers;
using LBoL.Core.SaveData;
using LBoL.EntityLib.Exhibits;
using LBoL.Presentation.I10N;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace LBoL.Presentation.UI.Panels;

[DisallowMultipleComponent]
public sealed class RecordRow : MonoBehaviour, IPointerClickHandler, IEventSystemHandler, IPointerEnterHandler, IPointerExitHandler
{
	[SerializeField]
	private Image avatarImage;

	[SerializeField]
	private TextMeshProUGUI gameResultText;

	[SerializeField]
	private TextMeshProUGUI difficultyText;

	[SerializeField]
	private TextMeshProUGUI timestampText;

	[SerializeField]
	private GameObject selectedIndicator;

	[SerializeField]
	private Image exhibitIcon;

	[SerializeField]
	private RectTransform root;

	[SerializeField]
	private Image cover;

	[SerializeField]
	private float unselectedDeltaX;

	public GameRunRecordSaveData Record { get; private set; }

	public event Action Click;

	private void Awake()
	{
		cover.color = Color.black.WithA(0.5f);
	}

	private void OnDestroy()
	{
		cover.DOKill();
		root.DOKill();
	}

	public void Set(Sprite avatar, GameRunRecordSaveData record)
	{
		Record = record;
		if (avatar != null)
		{
			avatarImage.sprite = avatar;
		}
		difficultyText.text = ((record.Puzzles != PuzzleFlag.None) ? $"{record.Difficulty} ({PuzzleFlags.EnumerateComponents(record.Puzzles).Count()})" : record.Difficulty.ToString());
		timestampText.text = (Utils.TryParseIso8601Timestamp(record.SaveTimestamp, out var result) ? result.ToLocalTime().ToString(L10nManager.Info.Culture) : "<Error>");
		TextMeshProUGUI textMeshProUGUI = gameResultText;
		textMeshProUGUI.text = record.ResultType switch
		{
			GameResultType.Failure => UiUtils.WrapByColor("GameResult.Lose".Localize(), GlobalConfig.GameResultFail), 
			GameResultType.NormalEnd => UiUtils.WrapByColor("GameResult.Win".Localize(), GlobalConfig.GameResultNormal), 
			GameResultType.TrueEndFail => UiUtils.WrapByColor("GameResult.Win".Localize(), GlobalConfig.GameResultNormal), 
			GameResultType.TrueEnd => UiUtils.WrapByColor("GameResult.TrueEnd".Localize(), GlobalConfig.GameResultTrue), 
			_ => throw new ArgumentOutOfRangeException(), 
		};
		if (record.Exhibits.Length != 0)
		{
			exhibitIcon.gameObject.SetActive(value: true);
			Exhibit exhibit = Library.TryCreateExhibit(record.Exhibits[0]);
			if (exhibit == null)
			{
				exhibit = Library.CreateExhibit<KongZhanpinhe>();
			}
			exhibitIcon.sprite = ResourcesHelper.TryGetSprite<Exhibit>(exhibit.Id);
		}
		else
		{
			exhibitIcon.gameObject.SetActive(value: false);
		}
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		cover.DOKill();
		cover.DOFade(0f, 0.2f);
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		cover.DOKill();
		cover.DOFade(0.5f, 0.2f);
	}

	public void OnPointerClick(PointerEventData eventData)
	{
		Click?.Invoke();
	}

	public void SetSelected(bool selected, bool tween)
	{
		selectedIndicator.SetActive(selected);
		cover.gameObject.SetActive(!selected);
		root.DOKill();
		if (tween)
		{
			root.DOAnchorPosX(selected ? 0f : unselectedDeltaX, 0.2f);
		}
		else
		{
			root.anchoredPosition = root.anchoredPosition.WithX(selected ? 0f : unselectedDeltaX);
		}
	}
}
