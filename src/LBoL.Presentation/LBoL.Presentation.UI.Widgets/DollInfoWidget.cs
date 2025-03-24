using System;
using System.Collections.Generic;
using LBoL.Base;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Core.Units;
using LBoL.Presentation.UI.Panels;
using LBoL.Presentation.Units;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace LBoL.Presentation.UI.Widgets;

public class DollInfoWidget : MonoBehaviour, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler, IPointerEnterHandler, IPointerExitHandler
{
	[SerializeField]
	private Image magicIcon;

	[SerializeField]
	private TextMeshProUGUI magicText;

	[SerializeField]
	private TextMeshProUGUI upCounterText;

	[SerializeField]
	private TextMeshProUGUI downCounterText;

	[SerializeField]
	private List<Sprite> magicSprites;

	private ScenePositionTier _scenePositionTier;

	private Doll _doll;

	private bool _pendingUse;

	public Doll Doll
	{
		get
		{
			return _doll;
		}
		set
		{
			_doll = value;
			Refresh();
		}
	}

	public Transform TargetTransform
	{
		get
		{
			return _scenePositionTier.TargetTransform;
		}
		set
		{
			_scenePositionTier.TargetTransform = value;
		}
	}

	private void Awake()
	{
		_scenePositionTier = GetComponent<ScenePositionTier>() ?? gameObject.AddComponent<ScenePositionTier>();
	}

	public void Refresh()
	{
		if (_doll == null)
		{
			return;
		}
		int? upCounter = _doll.UpCounter;
		if (upCounter.HasValue)
		{
			int valueOrDefault = upCounter.GetValueOrDefault();
			upCounterText.text = valueOrDefault.ToString();
			upCounterText.color = _doll.UpCounterColor;
		}
		else
		{
			upCounterText.text = "";
		}
		upCounter = _doll.DownCounter;
		if (upCounter.HasValue)
		{
			int valueOrDefault2 = upCounter.GetValueOrDefault();
			downCounterText.text = valueOrDefault2.ToString();
			downCounterText.color = _doll.DownCounterColor;
		}
		else
		{
			downCounterText.text = "";
		}
		if (_doll.HasMagic)
		{
			int magicIconIndex = GetMagicIconIndex(_doll.Magic, _doll.MaxMagic);
			Sprite sprite = magicSprites.TryGetValue(magicIconIndex);
			if (sprite != null)
			{
				magicIcon.gameObject.SetActive(value: true);
				magicIcon.sprite = sprite;
				magicText.gameObject.SetActive(value: false);
			}
			else
			{
				magicIcon.gameObject.SetActive(value: false);
				magicText.gameObject.SetActive(value: true);
				magicText.text = _doll.Magic + "/" + _doll.MaxMagic;
			}
		}
		else
		{
			magicIcon.gameObject.SetActive(value: false);
			magicText.gameObject.SetActive(value: false);
		}
	}

	private int GetMagicIconIndex(int molecule, int denominator)
	{
		switch (denominator)
		{
		case 1:
			switch (molecule)
			{
			case 0:
				return 0;
			case 1:
				return 1;
			}
			break;
		case 2:
			switch (molecule)
			{
			case 0:
				return 2;
			case 1:
				return 3;
			case 2:
				return 4;
			}
			break;
		case 3:
			switch (molecule)
			{
			case 0:
				return 5;
			case 1:
				return 6;
			case 2:
				return 7;
			case 3:
				return 8;
			}
			break;
		case 4:
			switch (molecule)
			{
			case 0:
				return 9;
			case 1:
				return 10;
			case 2:
				return 11;
			case 3:
				return 12;
			case 4:
				return 13;
			}
			break;
		}
		return -1;
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		AudioManager.Button(2);
		if (_pendingUse || !Doll.Usable || (Doll.HasMagic && Doll.Magic < Doll.MagicCost))
		{
			return;
		}
		TargetType targetType = Doll.TargetType;
		if (targetType == TargetType.SingleEnemy)
		{
			return;
		}
		foreach (UnitView item in GameDirector.EnumeratePotentialTargets(targetType))
		{
			item.SelectingVisible = true;
		}
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		if (Doll.TargetType == TargetType.SingleEnemy)
		{
			return;
		}
		foreach (UnitView item in GameDirector.EnumeratePotentialTargets(Doll.TargetType))
		{
			item.SelectingVisible = false;
		}
	}

	public void OnPointerDown(PointerEventData eventData)
	{
		if (eventData.button == PointerEventData.InputButton.Left && !UiManager.GetPanel<PlayBoard>().IsTempLockedFromMinimize)
		{
			StartUsingDoll(fromClick: true);
		}
	}

	public void OnPointerUp(PointerEventData eventData)
	{
		if (eventData.button == PointerEventData.InputButton.Left)
		{
			UiManager.GetPanel<PlayBoard>().OnPointerUp(eventData);
		}
	}

	public void UseDollFromKey()
	{
		StartUsingDoll(fromClick: false);
	}

	private void StartUsingDoll(bool fromClick)
	{
		if (_pendingUse || !Doll.Usable || !Doll.Owner.IsInTurn)
		{
			return;
		}
		if (Doll.HasMagic && Doll.Magic < Doll.MagicCost)
		{
			UiManager.GetPanel<PlayBoard>().ShowLowMagic();
			AudioManager.PlayUi("UltCantUse");
			return;
		}
		AudioManager.PlayUi("UltClick");
		_pendingUse = true;
		if (Doll.TargetType == TargetType.SingleEnemy)
		{
			UiManager.GetPanel<PlayBoard>().EnableSelector(Doll, transform.position, fromClick);
			return;
		}
		UnitSelector selector = Doll.TargetType switch
		{
			TargetType.Nobody => UnitSelector.Nobody, 
			TargetType.AllEnemies => UnitSelector.AllEnemies, 
			TargetType.RandomEnemy => UnitSelector.RandomEnemy, 
			TargetType.Self => UnitSelector.Self, 
			TargetType.All => UnitSelector.All, 
			_ => throw new ArgumentOutOfRangeException(), 
		};
		UiManager.GetPanel<PlayBoard>().RequestUseDoll(Doll, selector);
		foreach (UnitView item in GameDirector.EnumeratePotentialTargets(Doll.TargetType))
		{
			item.SelectingVisible = false;
		}
	}

	public void CancelUse()
	{
		_pendingUse = false;
	}

	public void ConsumeMagic()
	{
		_pendingUse = false;
	}
}
