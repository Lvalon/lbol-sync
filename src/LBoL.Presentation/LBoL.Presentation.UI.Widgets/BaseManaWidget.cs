using System.Collections.Generic;
using DG.Tweening;
using LBoL.Base;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace LBoL.Presentation.UI.Widgets;

public class BaseManaWidget : MonoBehaviour
{
	[SerializeField]
	private GameObject baseManaGroup;

	[SerializeField]
	private GameObject battleManaGroup;

	[SerializeField]
	private Image baseManaImage;

	[SerializeField]
	private Image baseManaLockImage;

	[SerializeField]
	private Image battleManaImage;

	[SerializeField]
	private TextMeshProUGUI battleManaAmountTmp;

	[SerializeField]
	private AssociationList<ManaColor, Sprite> baseManaSpriteTable;

	[SerializeField]
	private AssociationList<ManaColor, Sprite> lockTable;

	[SerializeField]
	private AssociationList<ManaColor, Sprite> battleManaTable;

	private bool _isLocked;

	public ManaColor ManaColor { get; private set; }

	public int BattleManaAmount { get; private set; }

	public bool IsLocked
	{
		get
		{
			return _isLocked;
		}
		set
		{
			if (_isLocked != value)
			{
				_isLocked = value;
				baseManaLockImage.DOKill();
				if (value)
				{
					LockPresentation();
				}
				else
				{
					UnlockPresentation();
				}
				baseManaLockImage.DOFade(value ? 0.5f : 0f, 0.2f).SetAutoKill(autoKillOnCompletion: true).SetUpdate(isIndependentUpdate: true);
			}
		}
	}

	public Vector3 CenterWorldPosition
	{
		get
		{
			RectTransform rectTransform = (RectTransform)transform;
			Vector2 center = rectTransform.rect.center;
			return rectTransform.TransformPoint(center);
		}
	}

	private void LockPresentation()
	{
		baseManaImage.DOFade(0f, 0.2f).SetAutoKill(autoKillOnCompletion: true).SetUpdate(isIndependentUpdate: true);
		baseManaLockImage.DOFade(1f, 0.2f).SetAutoKill(autoKillOnCompletion: true).SetUpdate(isIndependentUpdate: true);
	}

	private void UnlockPresentation()
	{
		baseManaImage.DOFade(1f, 0.2f).SetAutoKill(autoKillOnCompletion: true).SetUpdate(isIndependentUpdate: true);
		baseManaLockImage.DOFade(0f, 0.2f).SetAutoKill(autoKillOnCompletion: true).SetUpdate(isIndependentUpdate: true);
	}

	public void SetBaseMana(ManaColor color)
	{
		baseManaGroup.SetActive(value: true);
		battleManaGroup.SetActive(value: false);
		ManaColor = color;
		baseManaImage.sprite = baseManaSpriteTable.GetValueOrDefault(color);
		baseManaLockImage.sprite = lockTable.GetValueOrDefault(color);
	}

	public void SetBattleMana(ManaColor color, int amount)
	{
		baseManaGroup.SetActive(value: false);
		battleManaGroup.SetActive(value: true);
		ManaColor = color;
		BattleManaAmount = amount;
		battleManaImage.sprite = battleManaTable.GetValueOrDefault(color);
		battleManaAmountTmp.text = amount.ToString();
		battleManaAmountTmp.gameObject.SetActive(amount > 1);
	}
}
