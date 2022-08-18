using System.Collections.Generic;
using DG.Tweening;
using LBoL.Core.Cards;
using LBoL.Presentation.UI.Panels;
using LBoL.Presentation.UI.Widgets;
using UnityEngine;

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

	private const float DelayTime = 0.05f;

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
				bool flag = MuseumPanel.IsCardRevealed(enumerator.Current?.Id);
				cardsWidgets[i].TooltipEnabled = flag;
				cardsWidgets[i].IsReveal = flag;
				cardsWidgets[i].GetComponent<ShowingCard>().enabled = flag;
				cardsWidgets[i].Card = enumerator.Current;
				cardLockMaskList[i].SetActive(MuseumPanel.IsCardLocked(enumerator.Current?.Id));
				cardsWidgets[i].name = $"Card[{index},{i}] ({enumerator.Current.DebugName})";
				cardsWidgets[i].gameObject.SetActive(!MuseumPanel.IsCardLocked(enumerator.Current?.Id));
				cardsWidgets[i].GetComponent<ShowingCard>().SetScale(0.8f, 1f);
				i++;
			}
		}
		for (; i < cardsWidgets.Length; i++)
		{
			cardsWidgets[i].Card = null;
			cardsWidgets[i].name = $"Card[{index},{i}] (null)";
			cardsWidgets[i].gameObject.SetActive(value: false);
			cardLockMaskList[i].SetActive(value: false);
		}
	}

	public override void actionOnGet()
	{
		gameObject.SetActive(value: true);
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
