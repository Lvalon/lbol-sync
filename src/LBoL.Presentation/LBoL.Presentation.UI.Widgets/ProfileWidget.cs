using System;
using DG.Tweening;
using LBoL.Core;
using LBoL.Core.SaveData;
using LBoL.Presentation.I10N;
using LBoL.Presentation.UI.Panels;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace LBoL.Presentation.UI.Widgets;

public class ProfileWidget : MonoBehaviour
{
	[SerializeField]
	private GameObject content;

	[SerializeField]
	private GameObject emptyContent;

	[SerializeField]
	private TextMeshProUGUI nameText;

	[SerializeField]
	private TextMeshProUGUI levelText;

	[SerializeField]
	private TextMeshProUGUI playedTimeText;

	[SerializeField]
	private TextMeshProUGUI createTimeText;

	[SerializeField]
	private TextMeshProUGUI gameRunInfoText;

	[SerializeField]
	private Button editButton;

	[SerializeField]
	private Button deleteButton;

	[SerializeField]
	private Image headImage;

	[FormerlySerializedAs("scoll")]
	[SerializeField]
	private RectTransform scroll;

	[FormerlySerializedAs("scollPaper")]
	[SerializeField]
	private RectTransform scrollPaper;

	private ProfileSaveData _profile;

	private GameRunSaveData _gameRun;

	public ProfileSaveData Profile => _profile;

	public GameRunSaveData GameRun => _gameRun;

	private void Awake()
	{
		content.SetActive(value: false);
		emptyContent.SetActive(value: true);
	}

	public void Init(UnityAction delete, UnityAction edit)
	{
		deleteButton.onClick.AddListener(delete);
		editButton.onClick.AddListener(edit);
	}

	public void SetSaveData(ProfileSaveData profileSaveData, GameRunSaveData gameRunSaveData)
	{
		if (_profile == profileSaveData)
		{
			return;
		}
		_profile = profileSaveData;
		if (profileSaveData == null)
		{
			content.SetActive(value: false);
			emptyContent.SetActive(value: true);
			headImage.sprite = UiManager.GetPanel<ProfilePanel>().GetHeadSprite(null);
			return;
		}
		content.SetActive(value: true);
		emptyContent.SetActive(value: false);
		nameText.text = profileSaveData.Name;
		levelText.text = string.Format("{0} {1}", "Game.UnlockLevel".Localize(), ExpHelper.GetLevelForTotalExp(profileSaveData.Exp));
		if (Utils.TryParseIso8601Timestamp(profileSaveData.CreationTimestamp, out var result))
		{
			createTimeText.text = result.ToLocalTime().ToString(L10nManager.Info.Culture);
		}
		int num = profileSaveData.TotalPlaySeconds;
		if (gameRunSaveData != null)
		{
			num += gameRunSaveData.PlayedSeconds;
		}
		playedTimeText.text = TimeSpan.FromSeconds(num).ToString("h\\:mm\\:ss");
		if (gameRunSaveData != null)
		{
			try
			{
				Library.CreatePlayerUnit(gameRunSaveData.Player.Name);
				headImage.sprite = UiManager.GetPanel<ProfilePanel>().GetHeadSprite(gameRunSaveData.Player.Name);
				if (Utils.TryParseIso8601Timestamp(gameRunSaveData.SaveTimestamp, out var result2))
				{
					gameRunInfoText.text = result2.ToLocalTime().ToString("F");
				}
				else
				{
					gameRunInfoText.text = "";
				}
				return;
			}
			catch (Exception)
			{
				gameRunInfoText.text = "";
				return;
			}
		}
		gameRunInfoText.text = "";
	}

	public void Animate(float delay, bool isOut)
	{
		transform.DOKill();
		if (isOut)
		{
			scroll.DOSizeDelta(Vector2.zero, 0.4f).From(new Vector2(-2100f, 0f)).SetDelay(delay)
				.SetUpdate(isIndependentUpdate: true)
				.SetTarget(transform);
			scrollPaper.DOScaleX(0f, 0.4f).From(1f).SetDelay(delay)
				.SetUpdate(isIndependentUpdate: true)
				.SetTarget(transform);
			content.GetComponent<CanvasGroup>().DOFade(0f, 0.1f).From(1f)
				.SetDelay(delay)
				.SetUpdate(isIndependentUpdate: true)
				.SetTarget(transform);
			emptyContent.GetComponent<CanvasGroup>().DOFade(0f, 0.1f).From(1f)
				.SetDelay(delay)
				.SetUpdate(isIndependentUpdate: true)
				.SetTarget(transform);
		}
		else
		{
			scrollPaper.DOScaleX(1f, 0.6f).From(0f).SetDelay(delay)
				.SetUpdate(isIndependentUpdate: true)
				.SetTarget(transform);
			content.GetComponent<CanvasGroup>().DOFade(1f, 0.2f).From(0f)
				.SetDelay(delay + 0.5f)
				.SetUpdate(isIndependentUpdate: true)
				.SetTarget(transform);
			emptyContent.GetComponent<CanvasGroup>().DOFade(1f, 0.2f).From(0f)
				.SetDelay(delay + 0.5f)
				.SetUpdate(isIndependentUpdate: true)
				.SetTarget(transform);
			scroll.DOSizeDelta(new Vector2(-2100f, 0f), 0.6f).From(Vector2.zero).SetDelay(delay)
				.SetUpdate(isIndependentUpdate: true)
				.SetTarget(transform);
		}
	}
}
