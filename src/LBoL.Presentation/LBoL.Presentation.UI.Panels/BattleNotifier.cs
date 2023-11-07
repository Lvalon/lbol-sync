using DG.Tweening;
using LBoL.Core;
using TMPro;
using UnityEngine;

namespace LBoL.Presentation.UI.Panels;

public class BattleNotifier : UiPanel
{
	[SerializeField]
	private Transform battleRoot;

	[SerializeField]
	private Transform turnRoot;

	[SerializeField]
	private Transform turnIcon;

	[SerializeField]
	private Transform turnBg;

	[SerializeField]
	private TextMeshProUGUI playerTitle;

	[SerializeField]
	private TextMeshProUGUI enemyTitle;

	[SerializeField]
	private TextMeshProUGUI roundCounter;

	[SerializeField]
	private GameObject extraTurnParticle;

	private CanvasGroup _battleCanvasGroup;

	private CanvasGroup _turnCanvasGroup;

	public override PanelLayer Layer => PanelLayer.Top;

	public void Awake()
	{
		_battleCanvasGroup = battleRoot.GetComponent<CanvasGroup>();
		_turnCanvasGroup = turnRoot.GetComponent<CanvasGroup>();
		battleRoot.gameObject.SetActive(value: false);
		turnRoot.gameObject.SetActive(value: false);
		playerTitle.gameObject.SetActive(value: false);
		enemyTitle.gameObject.SetActive(value: false);
	}

	public YieldInstruction ShowBattleStart()
	{
		battleRoot.gameObject.SetActive(value: true);
		return DOTween.Sequence().Append(battleRoot.DOScale(Vector3.one, 0.2f).From(new Vector3(1.5f, 1.5f, 1.5f))).Join(_battleCanvasGroup.DOFade(1f, 0.2f).From(0f))
			.AppendInterval(0.5f)
			.Append(battleRoot.DOScale(new Vector3(1.5f, 1.5f, 1.5f), 0.2f))
			.Join(_battleCanvasGroup.DOFade(0f, 0.2f))
			.OnComplete(() =>
			{
				battleRoot.gameObject.SetActive(value: false);
			})
			.SetLink(gameObject)
			.SetUpdate(isIndependentUpdate: true)
			.WaitForCompletion();
	}

	public YieldInstruction ShowPlayerTurn(int counter, bool isExtra)
	{
		turnRoot.gameObject.SetActive(value: true);
		_turnCanvasGroup.alpha = 0f;
		playerTitle.gameObject.SetActive(value: true);
		roundCounter.text = (isExtra ? "Game.ExtraTurn".Localize() : string.Format("Game.RoundCounter".Localize(), counter));
		if (isExtra)
		{
			extraTurnParticle.GetComponent<ParticleSystem>().Play();
			AudioManager.PlayUi("ExtraTurn");
		}
		else
		{
			AudioManager.PlayUi("PlayerTurn");
		}
		return DoShowTurn();
	}

	public YieldInstruction ShowEnemyTurn(int counter)
	{
		turnRoot.gameObject.SetActive(value: true);
		_turnCanvasGroup.alpha = 0f;
		enemyTitle.gameObject.SetActive(value: true);
		roundCounter.text = string.Format("Game.RoundCounter".Localize(), counter);
		return DoShowTurn();
	}

	private YieldInstruction DoShowTurn()
	{
		return DOTween.Sequence().Append(_turnCanvasGroup.DOFade(1f, 0.2f)).Join(turnIcon.DOScale(1f, 0.3f).From(1.2f))
			.Join(turnIcon.DOLocalRotate(new Vector3(0f, 0f, -40f), 0.5f).From(Vector3.zero).SetEase(Ease.OutSine))
			.Join(turnBg.DOScale(new Vector3(1f, 0f, 1f), 0.5f).From(new Vector3(0.8f, 1f, 1f)))
			.AppendInterval(0.5f)
			.Join(turnIcon.DOScale(1.2f, 0.3f).From(1f))
			.Join(_turnCanvasGroup.DOFade(0f, 0.3f))
			.OnComplete(() =>
			{
				playerTitle.gameObject.SetActive(value: false);
				enemyTitle.gameObject.SetActive(value: false);
				turnRoot.gameObject.SetActive(value: false);
			})
			.SetLink(gameObject)
			.SetUpdate(isIndependentUpdate: true)
			.WaitForCompletion();
	}
}
