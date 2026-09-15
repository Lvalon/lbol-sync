using System.Collections.Generic;
using DG.Tweening;
using LBoL.Core.Cards;
using LBoL.Presentation.InputSystemExtend;
using LBoL.Presentation.UI.Panels;
using LBoL.Presentation.UI.Widgets;
using UnityEngine;
using UnityEngine.UI;

namespace LBoL.Presentation.UI.ExtraWidgets;

public class CardsRow : RecyclableScrollRectWidget.RecyclableCell
{
	[SerializeField]
	private CardWidget[] cardsWidgets;

	[SerializeField]
	private CanvasGroup root;

	[SerializeField]
	private List<GameObject> cardLockMaskList;

	private IEnumerable<Card> _tempCards;

	private GamepadCardController[] _gamepadControllers;

	private ShowingCard[] _showingCards;

	private const float DelayTime = 0.05f;

	private void Awake()
	{
		InitializeCachedComponents();
	}

	private void InitializeCachedComponents()
	{
		if (_gamepadControllers == null)
		{
			_gamepadControllers = new GamepadCardController[cardsWidgets.Length];
			_showingCards = new ShowingCard[cardsWidgets.Length];
			for (int i = 0; i < cardsWidgets.Length; i++)
			{
				_gamepadControllers[i] = cardsWidgets[i].GetComponent<GamepadCardController>();
				_showingCards[i] = cardsWidgets[i].GetComponent<ShowingCard>();
			}
		}
	}

	public void SetCards(int index, IEnumerable<Card> cards)
	{
		_tempCards = cards;
		root.DOFade(1f, 0.2f).From(0f).SetDelay(0.05f)
			.OnPlay(() =>
			{
				SetCardsDelay(index);
			});
	}

	private void SetCardsDelay(int index)
	{
		int i = 0;
		using (IEnumerator<Card> enumerator = _tempCards.GetEnumerator())
		{
			while (enumerator.MoveNext() && i < cardsWidgets.Length)
			{
				CardWidget cardWidget = cardsWidgets[i];
				bool flag = MuseumPanel.IsCardRevealed(enumerator.Current);
				Card current = enumerator.Current;
				bool flag2 = current != null && current.Config.DebugLevel == 1 && !GameMaster.ShowAllCardsInMuseum;
				if (GameMaster.ShowAllCardsInMuseum)
				{
					flag2 = false;
				}
				cardWidget.TooltipEnabled = flag;
				cardWidget.NotReveal = !flag;
				cardWidget.NotReadyInMuseum = flag2;
				_gamepadControllers[i].GetGamepadButton(GamepadButtonKey.X).enabled = flag && !flag2;
				_gamepadControllers[i].KeyTipNormal.SetActive(flag && !flag2);
				_showingCards[i].enabled = flag && !flag2;
				cardWidget.Card = enumerator.Current;
				cardLockMaskList[i].SetActive(MuseumPanel.IsCardLocked(enumerator.Current?.Id));
				cardWidget.name = $"Card[{index},{i}] ({enumerator.Current.DebugName})";
				cardWidget.gameObject.SetActive(!MuseumPanel.IsCardLocked(enumerator.Current?.Id));
				_showingCards[i].SetScale(0.8f, 0.95f);
				_gamepadControllers[i].CardCursor.GetComponent<Selectable>().navigation = new Navigation
				{
					mode = Navigation.Mode.Automatic
				};
				if (cardWidget.gameObject.GetComponent<GamepadScrollRectItem>() == null)
				{
					cardWidget.gameObject.AddComponent<GamepadScrollRectItem>();
				}
				i++;
			}
		}
		for (; i < cardsWidgets.Length; i++)
		{
			CardWidget obj = cardsWidgets[i];
			obj.Card = null;
			obj.name = $"Card[{index},{i}] (null)";
			obj.gameObject.SetActive(value: false);
			cardLockMaskList[i].SetActive(value: false);
		}
	}

	public override void actionOnGet()
	{
		gameObject.SetActive(value: true);
		InitializeCachedComponents();
		for (int i = 0; i < _gamepadControllers.Length; i++)
		{
			if ((bool)_gamepadControllers[i])
			{
				_gamepadControllers[i].KeyTipNormal.SetActive(value: false);
			}
		}
	}

	public override void actionOnRelease()
	{
		root.alpha = 0f;
		root.DOKill();
		gameObject.SetActive(value: false);
	}

	public override void actionOnDestroy()
	{
		Object.Destroy(transform.gameObject);
	}

	public override void ShowWithDelay(float delay)
	{
		root.gameObject.SetActive(value: false);
		root.DOFade(1f, 0.2f).From(0f).SetDelay(delay)
			.OnPlay(() =>
			{
				root.gameObject.SetActive(value: true);
			});
	}
}
