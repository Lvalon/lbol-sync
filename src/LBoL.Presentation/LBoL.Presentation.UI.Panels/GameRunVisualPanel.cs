using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using LBoL.Base.Extensions;
using LBoL.ConfigData;
using LBoL.Core;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.EntityLib.Cards.Adventure;
using LBoL.Presentation.UI.ExtraWidgets;
using LBoL.Presentation.UI.Widgets;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UI.Extensions;

namespace LBoL.Presentation.UI.Panels;

public class GameRunVisualPanel : UiPanel
{
	[SerializeField]
	private CardWidget cardPrefab;

	[SerializeField]
	private CardFlyBrief cardFlyBrief;

	[SerializeField]
	private GameObject cardFlyTrail;

	[SerializeField]
	private GameObject cardUpgrade;

	[SerializeField]
	private Transform cardFlyLayer;

	public override PanelLayer Layer => PanelLayer.Top;

	private static Button DeckButton => UiManager.GetPanel<SystemBoard>().deckButton;

	protected override void OnEnterBattle()
	{
		Battle.ActionViewer.Register<GainMoneyAction>(ViewGainMoney);
	}

	protected override void OnLeaveBattle()
	{
		Battle.ActionViewer.Unregister<GainMoneyAction>(ViewGainMoney);
	}

	private IEnumerator ViewGainMoney(GainMoneyAction action)
	{
		Vector3 vector;
		switch (action.SpecialSource)
		{
		case SpecialSourceType.None:
		{
			PlayBoard panel = UiManager.GetPanel<PlayBoard>();
			GameEntity source = action.Source;
			vector = panel.FindActionSourceWorldPosition(source) ?? Vector3.zero;
			break;
		}
		case SpecialSourceType.DrawZone:
			vector = UiManager.GetPanel<PlayBoard>().CardUi.DrawZonePos;
			break;
		case SpecialSourceType.DisCardZone:
			vector = UiManager.GetPanel<PlayBoard>().CardUi.DiscardZonePos;
			break;
		default:
			vector = Vector3.zero;
			break;
		}
		UiManager.GetPanel<SystemBoard>().CreateMoneyGainVisual(vector, action.Money, transform);
		yield return new WaitForSeconds(1f);
		if (action.Source is GainTreasure)
		{
			GameRun.Stats.TotalGainTreasure += action.Money;
			Debug.Log(GameRun.Stats.TotalGainTreasure);
			if (GameRun.Stats.TotalGainTreasure >= 800 && GameRun.IsAutoSeed && GameRun.JadeBoxes.Empty())
			{
				GameMaster.UnlockAchievement(AchievementKey.MikeAdventure);
			}
		}
	}

	public void PlayAddToDeckEffect(IEnumerable<Card> cards, IEnumerable<CardWidget> sourceWidgets = null, float waitingTime = 0f)
	{
		List<Card> list = cards.ToList();
		using IEnumerator<CardWidget> enumerator = (sourceWidgets ?? Enumerable.Empty<CardWidget>()).GetEnumerator();
		int count = list.Count;
		int num = 0;
		foreach (var item3 in list.WithIndices())
		{
			int item = item3.index;
			Card item2 = item3.elem;
			Transform parent = Utils.CreateGameObject(cardFlyLayer, "CardFlyParent").transform;
			CardWidget widget = (enumerator.MoveNext() ? enumerator.Current : null);
			if (widget != null)
			{
				if (widget.Card != item2)
				{
					Debug.LogError("$[GameRunVisualPanel] Source widget card " + item2.DebugName + " is not the card adding (" + item2.DebugName + ")");
					widget.Card = item2;
				}
				parent.position = widget.transform.position;
				widget.transform.SetParent(parent);
			}
			else
			{
				parent.localPosition = new Vector3((count - 1) * -200 + num * 400, 0f, 0f);
				num++;
				widget = UnityEngine.Object.Instantiate(cardPrefab, parent);
				widget.Card = item2;
			}
			if (widget.TryGetComponent<ShowingCard>(out var component))
			{
				component.enabled = false;
			}
			Transform target = widget.transform;
			GameObject gameObject = UnityEngine.Object.Instantiate(cardFlyTrail, parent);
			AudioManager.PlayUi("CardFly");
			int num2 = UnityEngine.Random.Range(100, 200);
			DOTween.Sequence().Append(gameObject.GetOrAddComponent<CanvasGroup>().DOFade(1f, 0.2f).From(0f)).AppendInterval(waitingTime + 0.05f * (float)item)
				.Append(parent.DOMove(DeckButton.transform.position, 0.4f).SetEase(Ease.InSine).OnComplete(() =>
				{
					UnityEngine.Object.Destroy(widget.gameObject);
				}))
				.Join(target.DOLocalRotate(new Vector3(0f, 0f, -500f), 0.2f, RotateMode.FastBeyond360))
				.Join(target.DOScale(new Vector3(0.2f, 0.2f, 0f), 0.2f))
				.Join(target.DOLocalMoveY(num2, 0.2f).SetEase(Ease.OutSine).SetRelative(isRelative: true)
					.SetLoops(2, LoopType.Yoyo))
				.Join(gameObject.transform.DOLocalMoveY(num2, 0.2f).SetEase(Ease.OutSine).SetRelative(isRelative: true)
					.SetLoops(2, LoopType.Yoyo))
				.AppendCallback(() =>
				{
					ImageBlink(DeckButton.image);
					UiManager.GetPanel<SystemBoard>().OnDeckChanged();
				})
				.AppendInterval(2f)
				.AppendCallback(() =>
				{
					UnityEngine.Object.Destroy(parent.gameObject);
				})
				.SetUpdate(isIndependentUpdate: true)
				.SetLink(base.gameObject);
		}
	}

	public void ViewRemoveDeckCards(IEnumerable<Card> cards)
	{
		List<Card> list = cards.ToList();
		int count = list.Count;
		foreach (var item3 in list.WithIndices())
		{
			int item = item3.index;
			Card item2 = item3.elem;
			CardWidget cardWidget = UnityEngine.Object.Instantiate(cardPrefab, cardFlyLayer);
			cardWidget.Card = item2;
			cardWidget.RectTransform.localPosition = new Vector3(((float)item + (float)(1 - count) / 2f) * 400f, 0f, 0f);
			cardWidget.Remove();
		}
	}

	public void DebugCardFly(int count)
	{
		Card[] cards = (from t in Library.EnumerateCardTypes().SampleMany(count, UnityEngine.Random.Range)
			select Library.CreateCard(t.cardType)).ToArray();
		PlayAddToDeckEffect(cards);
	}

	private static void ImageBlink(Component image)
	{
		Transform trans = image.transform;
		trans.DOKill();
		trans.DOScale(new Vector3(1.2f, 1.2f, 1f), 0.05f).From(Vector3.one).OnComplete(() =>
		{
			trans.DOScale(Vector3.one, 0.05f);
		})
			.SetUpdate(isIndependentUpdate: true)
			.SetAutoKill(autoKillOnCompletion: true);
	}

	public void PlayUpgradeDeckCardsEffect(Card[] cards, float waitingTime = 0f)
	{
		int num = cards.Length;
		Sequence sequence = DOTween.Sequence();
		foreach (var item3 in cards.WithIndices())
		{
			int item = item3.index;
			Card item2 = item3.elem;
			CardWidget cardWidget = UnityEngine.Object.Instantiate(cardPrefab, cardFlyLayer);
			UnityEngine.Object.Instantiate(cardUpgrade, cardWidget.transform);
			cardWidget.Card = item2;
			Transform transform = cardWidget.transform;
			transform.localPosition = new Vector3((num - 1) * -200 + item * 400, 0f, 0f);
			Transform transform2 = Utils.CreateGameObject(cardFlyLayer, "CardParent").transform;
			transform2.localPosition = transform.localPosition;
			transform.SetParent(transform2);
			transform.DOScale(1f, 0.4f).From(0f).SetAutoKill(autoKillOnCompletion: true)
				.SetTarget(this)
				.SetEase(Ease.OutCubic);
			AudioManager.PlayUi("UpgradeCardTemp");
			sequence.Join(transform.GetComponent<CanvasGroup>().DOFade(0f, 0.4f).From(1f));
			UnityEngine.Object.Destroy(cardWidget.gameObject, 2f);
			UnityEngine.Object.Destroy(transform2.gameObject, 2f);
		}
		sequence.SetUpdate(isIndependentUpdate: true).SetAutoKill(autoKillOnCompletion: true).SetTarget(this)
			.SetDelay(waitingTime);
	}
}
