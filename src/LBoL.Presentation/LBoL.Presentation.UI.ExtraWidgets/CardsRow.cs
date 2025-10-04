using System.Collections.Generic;
using DG.Tweening;
using LBoL.Core.Cards;
using LBoL.Presentation.InputSystemExtend;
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
				CardWidget obj = cardsWidgets[i];
				bool flag = MuseumPanel.IsCardRevealed(enumerator.Current);
				Card current = enumerator.Current;
				bool flag2 = current != null && current.Config.DebugLevel == 1 && !GameMaster.ShowAllCardsInMuseum;
				if (GameMaster.ShowAllCardsInMuseum)
				{
					flag2 = false;
				}
				obj.TooltipEnabled = flag;
				obj.NotReveal = !flag;
				obj.NotReadyInMuseum = flag2;
				GamepadCardController component = obj.GetComponent<GamepadCardController>();
				component.GetGamepadButton(GamepadButtonKey.X).enabled = flag && !flag2;
				component.KeyTipNormal.SetActive(flag && !flag2);
				obj.GetComponent<ShowingCard>().enabled = flag && !flag2;
				obj.Card = enumerator.Current;
				cardLockMaskList[i].SetActive(MuseumPanel.IsCardLocked(enumerator.Current?.Id));
				obj.name = $"Card[{index},{i}] ({enumerator.Current.DebugName})";
				obj.gameObject.SetActive(!MuseumPanel.IsCardLocked(enumerator.Current?.Id));
				obj.GetComponent<ShowingCard>().SetScale(0.8f, 0.95f);
				i++;
			}
		}
		for (; i < cardsWidgets.Length; i++)
		{
			CardWidget obj2 = cardsWidgets[i];
			obj2.Card = null;
			obj2.name = $"Card[{index},{i}] (null)";
			obj2.gameObject.SetActive(value: false);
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
