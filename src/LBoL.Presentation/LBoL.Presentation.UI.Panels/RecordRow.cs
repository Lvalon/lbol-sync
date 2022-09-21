using System;
using LBoL.Core;
using LBoL.Core.SaveData;
using LBoL.Presentation.I10N;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace LBoL.Presentation.UI.Panels;

[DisallowMultipleComponent]
public sealed class RecordRow : MonoBehaviour, IPointerDownHandler, IEventSystemHandler
{
	[SerializeField]
	private Image avatarImage;

	[SerializeField]
	private TextMeshProUGUI timestampText;

	[SerializeField]
	private TextMeshProUGUI gameResultText;

	[SerializeField]
	private GameObject selectedIndicator;

	private GameRunRecordSaveData _record;

	public GameRunRecordSaveData Record => _record;

	public bool IsSelected
	{
		get
		{
			return selectedIndicator.activeSelf;
		}
		set
		{
			selectedIndicator.SetActive(value);
		}
	}

	public event Action Click;

	public void Set(GameRunRecordSaveData record)
	{
		_record = record;
		avatarImage.sprite = ResourcesHelper.LoadCharacterAvatarSprite(record.Player);
		timestampText.text = (Utils.TryParseIso8601Timestamp(record.SaveTimestamp, out var result) ? result.ToLocalTime().ToString(L10nManager.Info.Culture) : "<Error>");
		gameResultText.text = $"Tooltip.Difficulty{record.Difficulty}.Name".Localize();
	}

	public void OnPointerDown(PointerEventData eventData)
	{
		Click?.Invoke();
	}
}
