using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;
using UnityEngine.UI;

namespace LBoL.Presentation.UI.Widgets;

public class RecyclableScrollRectWidget : MonoBehaviour
{
	public interface IRecyclableScrollRectDataSource
	{
		int GetItemCount();

		void SetCell(RecyclableCell cell, int index);
	}

	public abstract class RecyclableCell : MonoBehaviour
	{
		public abstract void actionOnGet();

		public abstract void actionOnRelease();

		public abstract void actionOnDestroy();

		public abstract void ShowWithDelay(float delay);
	}

	private IRecyclableScrollRectDataSource _dataSource;

	public int minPoolSize = 10;

	public float recyclingThreshold = 0.2f;

	public RectTransform prototypeCell;

	public ScrollRect scrollRect;

	private readonly Dictionary<int, RecyclableCell> _cellsDic = new Dictionary<int, RecyclableCell>();

	private ObjectPool<RecyclableCell> _cellsPool;

	private Vector2 _lastScrollRectVec;

	private float _lastScrollRectTime;

	public void ReloadData(IRecyclableScrollRectDataSource d)
	{
		if (_cellsPool == null)
		{
			InitCellPool();
		}
		scrollRect.StopMovement();
		_dataSource = d;
		foreach (int key in _cellsDic.Keys)
		{
			_cellsPool.Release(_cellsDic[key]);
		}
		_cellsDic.Clear();
		scrollRect.content.sizeDelta = new Vector2(scrollRect.viewport.rect.width, prototypeCell.rect.height * (float)_dataSource.GetItemCount());
		for (int i = 0; i < minPoolSize && i != _dataSource.GetItemCount(); i++)
		{
			RecyclableCell recyclableCell = _cellsPool.Get();
			_cellsDic.Add(i, recyclableCell);
			recyclableCell.transform.SetParent(scrollRect.content, worldPositionStays: false);
			recyclableCell.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, (float)(-i) * prototypeCell.rect.height);
			_dataSource.SetCell(recyclableCell.GetComponent<RecyclableCell>(), i);
		}
		_lastScrollRectVec = scrollRect.normalizedPosition;
		_lastScrollRectTime = Time.time;
	}

	public void OnValueChangedListener(Vector2 vec)
	{
		if (_dataSource == null)
		{
			return;
		}
		float num = Math.Max(0f, (1f - vec.y) * (float)_dataSource.GetItemCount() - recyclingThreshold * (float)minPoolSize);
		float num2 = Math.Min(_dataSource.GetItemCount(), num + (float)minPoolSize);
		for (int i = 0; i < _dataSource.GetItemCount(); i++)
		{
			if (_cellsDic.ContainsKey(i) && ((float)i < num || (float)i >= num2))
			{
				_cellsPool.Release(_cellsDic[i]);
				_cellsDic.Remove(i);
			}
			if (!_cellsDic.ContainsKey(i) && (float)i >= num && (float)i < num2)
			{
				RecyclableCell recyclableCell = _cellsPool.Get();
				_cellsDic.Add(i, recyclableCell);
				recyclableCell.transform.SetParent(scrollRect.content, worldPositionStays: false);
				recyclableCell.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, (float)(-i) * prototypeCell.rect.height);
				_dataSource.SetCell(recyclableCell.GetComponent<RecyclableCell>(), i);
			}
		}
		_lastScrollRectVec = vec;
		_lastScrollRectTime = Time.time;
	}

	private void Awake()
	{
		if (scrollRect == null)
		{
			scrollRect = gameObject.AddComponent<ScrollRect>();
		}
		scrollRect.onValueChanged.AddListener(OnValueChangedListener);
		prototypeCell.gameObject.SetActive(value: false);
		scrollRect.horizontal = false;
		scrollRect.vertical = true;
		if ((bool)scrollRect.verticalScrollbar)
		{
			scrollRect.verticalScrollbar.value = 1f;
		}
		if (_cellsPool == null)
		{
			InitCellPool();
		}
	}

	private void InitCellPool()
	{
		int i = 0;
		_cellsPool = new ObjectPool<RecyclableCell>(() =>
		{
			GameObject gameObject = UnityEngine.Object.Instantiate(prototypeCell, scrollRect.content.transform).gameObject;
			gameObject.SetActive(value: true);
			gameObject.name = $"Cell {++i}";
			return gameObject.GetComponent<RecyclableCell>();
		}, (RecyclableCell widget) =>
		{
			widget.actionOnGet();
		}, (RecyclableCell widget) =>
		{
			widget.actionOnRelease();
		}, (RecyclableCell widget) =>
		{
			widget.actionOnDestroy();
		}, collectionCheck: true, 10, minPoolSize * 2);
	}

	public void ShowWithDelay()
	{
		foreach (var (num2, recyclableCell2) in _cellsDic)
		{
			recyclableCell2.ShowWithDelay((float)num2 * 0.2f);
		}
	}
}
