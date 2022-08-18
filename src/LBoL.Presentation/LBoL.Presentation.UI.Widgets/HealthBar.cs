using System;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using LBoL.Base.Extensions;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace LBoL.Presentation.UI.Widgets;

public class HealthBar : MonoBehaviour
{
	[SerializeField]
	private Image healthImage;

	[SerializeField]
	private Image shieldImage;

	[SerializeField]
	private Image blockImage;

	[SerializeField]
	private TextMeshProUGUI healthTmp;

	[SerializeField]
	private TextMeshProUGUI shieldTmp;

	[SerializeField]
	private TextMeshProUGUI blockTmp;

	[SerializeField]
	private Transform shieldParent;

	[SerializeField]
	private Transform blockParent;

	[SerializeField]
	private CanvasGroup shieldCg;

	[SerializeField]
	private CanvasGroup blockCg;

	private int _hp;

	private int _maxHp;

	private int _shield;

	private int _block;

	private const float MinPercentOfShieldAndBlock = 0.3f;

	private const float MaxPercentOfShieldAndBlock = 0.6f;

	private void Awake()
	{
		blockImage.fillAmount = 0f;
		shieldImage.fillAmount = 0f;
		healthImage.fillAmount = 1f;
		shieldParent.gameObject.SetActive(value: false);
		blockParent.gameObject.SetActive(value: false);
	}

	private void OnDestroy()
	{
		DOTween.Kill(this);
	}

	public void SetHp(int hp, int maxHp, int shield, int block)
	{
		healthTmp.text = $"{hp}/{maxHp}";
		blockTmp.text = block.ToString();
		shieldTmp.text = shield.ToString();
		if (_shield < 1 && shield > 0)
		{
			shieldCg.DOKill();
			shieldParent.gameObject.SetActive(value: true);
			shieldCg.DOFade(1f, 0.4f).From(0f);
		}
		if (_shield > 0 && shield < 1)
		{
			shieldCg.DOKill();
			TweenerCore<float, float, FloatOptions> tweenerCore = shieldCg.DOFade(0f, 0.4f).From(1f);
			tweenerCore.onComplete = (TweenCallback)Delegate.Combine(tweenerCore.onComplete, (TweenCallback)(() =>
			{
				shieldParent.gameObject.SetActive(value: false);
			}));
		}
		if (_block < 1 && block > 0)
		{
			blockParent.gameObject.SetActive(value: true);
			blockCg.DOKill();
			blockCg.DOFade(1f, 0.4f).From(0f);
		}
		if (_block > 0 && block < 1)
		{
			blockCg.DOKill();
			TweenerCore<float, float, FloatOptions> tweenerCore2 = blockCg.DOFade(0f, 0.4f).From(1f);
			tweenerCore2.onComplete = (TweenCallback)Delegate.Combine(tweenerCore2.onComplete, (TweenCallback)(() =>
			{
				blockParent.gameObject.SetActive(value: false);
			}));
		}
		_hp = hp;
		_maxHp = maxHp;
		_shield = shield;
		_block = block;
	}

	public void TweenHp(int hp, int maxHp, int shield, int block)
	{
		int curHp = _hp;
		float num = (float)hp / (float)maxHp;
		float num2 = 0.3f;
		if (1f - num > 0.3f)
		{
			num2 = 1f - num;
		}
		if (1f - num > 0.6f)
		{
			num2 = 0.6f;
		}
		float num3 = num;
		float num4 = 0f;
		float endValue = 0f;
		if (shield + block != 0)
		{
			float num5 = num2 * (float)(shield + block) / ((float)(shield + block) + 20f);
			float num6 = num5 * (float)shield / (float)(shield + block);
			float num7 = num5 * (float)block / (float)(shield + block);
			if (num5 > 1f - num)
			{
				num3 = 1f - num5;
			}
			num4 = num3 + num6;
			endValue = num4 + num7;
		}
		float lerp = 0f;
		Sequence s = DOTween.Sequence();
		s.Insert(0.1f, healthImage.DOFillAmount(num3, 0.2f));
		s.Insert(0.05f, shieldImage.DOFillAmount(num4, 0.2f));
		s.Insert(0f, blockImage.DOFillAmount(endValue, 0.2f));
		s.Insert(0f, DOTween.To(() => lerp, (float v) =>
		{
			lerp = v;
			SetHp(v.Lerp(curHp, hp).RoundToInt(), maxHp, shield, block);
		}, 1f, 0.5f).SetTarget(this));
	}
}
