using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.SaveData;
using LBoL.Core.Units;
using LBoL.Presentation.UI.ExtraWidgets;
using LBoL.Presentation.Units;
using UnityEngine;
using UnityEngine.InputSystem;

namespace LBoL.Presentation.UI.Widgets;

public class TargetSelector : MonoBehaviour
{
	[SerializeField]
	private Transform cardUsingPosition;

	[SerializeField]
	private RectTransform root;

	[SerializeField]
	private CurveLine curveLine;

	private RectTransform _parent;

	private TargetType _targetType;

	private HandCard _activeHand;

	private UltimateSkill _activeUs;

	private Doll _activeDoll;

	private TargetSelectorStatus _status;

	private bool _targetSelecting;

	private bool _hidingCursor;

	private Vector2 _arrowTailPosition;

	private Vector2 _prevMousePosition = Vector2.zero;

	private Vector2 _currentMousePosition = Vector2.zero;

	private readonly List<UnitView> _potentialTargets = new List<UnitView>();

	private bool _singleEnemyAutoSelect;

	public bool PlayBoardHasPointer { get; set; }

	private void Awake()
	{
		_parent = (RectTransform)transform.parent;
		root.gameObject.SetActive(value: false);
	}

	private void OnEnable()
	{
		_singleEnemyAutoSelect = GameMaster.SingleEnemyAutoSelect;
		GameMaster.SettingsChanged += OnSettingChanged;
	}

	private void OnDisable()
	{
		GameMaster.SettingsChanged -= OnSettingChanged;
	}

	private void OnSettingChanged(GameSettingsSaveData data)
	{
		_singleEnemyAutoSelect = data.SingleEnemyAutoSelect;
	}

	private void Update()
	{
		if (_status != TargetSelectorStatus.None && PlayBoardHasPointer)
		{
			UpdateMousePosition(forced: false);
		}
	}

	private void UpdateMousePosition(bool forced)
	{
		Mouse current = Mouse.current;
		if (current == null)
		{
			return;
		}
		Vector2 vector = current.position.ReadValue();
		if (vector != Vector2.zero)
		{
			RectTransformUtility.ScreenPointToLocalPointInRectangle(_parent, vector, CameraController.UiCamera, out _currentMousePosition);
			if (forced || _currentMousePosition != _prevMousePosition)
			{
				UpdatePointerPosition(_currentMousePosition);
				_prevMousePosition = _currentMousePosition;
			}
		}
	}

	public void ForceUpdate()
	{
		if (_status != TargetSelectorStatus.None)
		{
			UpdateMousePosition(forced: true);
		}
	}

	private void UpdatePointerPosition(Vector2 position)
	{
		if (_targetSelecting && _targetType == TargetType.SingleEnemy)
		{
			UpdateSingleEnemy();
			SetCurveLine(_arrowTailPosition, position);
		}
		else
		{
			_activeHand.ActiveHandPosition = position;
		}
	}

	private void UpdateSingleEnemy()
	{
		Unit pendingTarget = null;
		if (_singleEnemyAutoSelect && _potentialTargets.Count == 1)
		{
			UnitView unitView = _potentialTargets[0];
			unitView.SelectingVisible = true;
			pendingTarget = unitView.Unit;
		}
		else
		{
			Ray ray = CameraController.MainCamera.ScreenPointToRay(Mouse.current.position.ReadValue());
			bool flag = false;
			foreach (UnitView potentialTarget in _potentialTargets)
			{
				if (!flag && potentialTarget.SelectorCollider != null)
				{
					flag = (potentialTarget.SelectingVisible = potentialTarget.SelectorCollider.Raycast(ray, out var _, float.PositiveInfinity));
					if (flag)
					{
						pendingTarget = potentialTarget.Unit;
					}
				}
				else
				{
					potentialTarget.SelectingVisible = false;
				}
			}
		}
		if (_activeHand != null)
		{
			_activeHand.Card.PendingTarget = pendingTarget;
		}
		else if (_activeUs != null)
		{
			_activeUs.PendingTarget = pendingTarget;
		}
	}

	private EnemyUnit GetPointedEnemy(Vector2 screenPosition)
	{
		if (_singleEnemyAutoSelect && _potentialTargets.Count == 1 && _potentialTargets[0].Unit is EnemyUnit result)
		{
			return result;
		}
		Ray ray = CameraController.MainCamera.ScreenPointToRay(screenPosition);
		foreach (UnitView potentialTarget in _potentialTargets)
		{
			if (potentialTarget.SelectorCollider != null && potentialTarget.SelectorCollider.Raycast(ray, out var _, float.PositiveInfinity))
			{
				return (EnemyUnit)potentialTarget.Unit;
			}
		}
		return null;
	}

	private void SetCurveLine(Vector3 startPosition, Vector3 endPosition)
	{
		curveLine.SetLine(startPosition, endPosition);
	}

	private void SetPotentialTargets()
	{
		_potentialTargets.AddRange(GameDirector.EnumeratePotentialTargets(_targetType));
	}

	private void ClearPotentialTargets()
	{
		foreach (UnitView potentialTarget in _potentialTargets)
		{
			potentialTarget.SelectingVisible = false;
		}
		_potentialTargets.Clear();
	}

	public void EnableSelector(HandCard hand)
	{
		if (hand == null || hand.Card == null)
		{
			throw new ArgumentNullException("hand");
		}
		_activeHand = hand;
		_targetType = _activeHand.Card.Config.TargetType.Value;
		_arrowTailPosition = cardUsingPosition.localPosition;
		SetPotentialTargets();
		hand.ActiveHandRotation = Quaternion.identity;
		root.gameObject.SetActive(value: true);
		_status = TargetSelectorStatus.Card;
		_targetSelecting = false;
		UpdateMousePosition(forced: false);
	}

	public void EnableSelector(UltimateSkill us, Vector3 fromWorldPosition)
	{
		if (us.TargetType != TargetType.SingleEnemy)
		{
			throw new InvalidOperationException($"Cannot enable selector for US type {us.TargetType}");
		}
		_activeUs = us;
		_targetType = us.TargetType;
		_arrowTailPosition = transform.InverseTransformPoint(fromWorldPosition);
		SetPotentialTargets();
		curveLine.gameObject.SetActive(value: true);
		_hidingCursor = true;
		Cursor.visible = false;
		root.gameObject.SetActive(value: true);
		_status = TargetSelectorStatus.Us;
		_targetSelecting = true;
		UpdateMousePosition(forced: true);
	}

	public void EnableSelector(Doll doll, Vector3 fromWorldPosition)
	{
		if (doll.TargetType != TargetType.SingleEnemy)
		{
			throw new InvalidOperationException($"Cannot enable selector for doll type {doll.TargetType}");
		}
		_activeDoll = doll;
		_targetType = doll.TargetType;
		_arrowTailPosition = transform.InverseTransformPoint(fromWorldPosition);
		SetPotentialTargets();
		curveLine.gameObject.SetActive(value: true);
		_hidingCursor = true;
		Cursor.visible = false;
		root.gameObject.SetActive(value: true);
		_status = TargetSelectorStatus.Doll;
		_targetSelecting = true;
		UpdateMousePosition(forced: true);
	}

	public void EnterUseZone(HandCard hand)
	{
		_targetSelecting = true;
		if (hand.Card.Config.TargetType == TargetType.SingleEnemy)
		{
			curveLine.gameObject.SetActive(value: true);
			_hidingCursor = true;
			Cursor.visible = false;
			hand.ActiveHandPosition = cardUsingPosition.localPosition;
		}
		else
		{
			curveLine.gameObject.SetActive(value: false);
			_hidingCursor = false;
			Cursor.visible = true;
		}
		TargetType targetType = _targetType;
		if (targetType != TargetType.All && targetType != TargetType.AllEnemies && targetType != TargetType.RandomEnemy && targetType != TargetType.Self)
		{
			return;
		}
		foreach (UnitView potentialTarget in _potentialTargets)
		{
			potentialTarget.SelectingVisible = true;
		}
	}

	public void LeaveUseZone()
	{
		TargetType targetType = _targetType;
		if (targetType != TargetType.All && targetType != TargetType.AllEnemies && targetType != TargetType.RandomEnemy && targetType != TargetType.Self)
		{
			return;
		}
		foreach (UnitView potentialTarget in _potentialTargets)
		{
			potentialTarget.SelectingVisible = false;
		}
	}

	public void DisableSelector()
	{
		root.gameObject.SetActive(value: false);
		curveLine.gameObject.SetActive(value: false);
		_hidingCursor = false;
		Cursor.visible = true;
		_targetSelecting = false;
		if (_status == TargetSelectorStatus.Card)
		{
			_activeHand.Card.PendingTarget = null;
			_activeHand.Card.PendingManaUsage = null;
			_activeHand = null;
		}
		else if (_status == TargetSelectorStatus.Us)
		{
			_activeUs.PendingTarget = null;
			_activeUs = null;
		}
		ClearPotentialTargets();
		_status = TargetSelectorStatus.None;
	}

	[return: MaybeNull]
	public UnitSelector GetConfirmUseSelector(Vector2 screenPosition)
	{
		UnitSelector result = null;
		switch (_targetType)
		{
		case TargetType.SingleEnemy:
		{
			EnemyUnit pointedEnemy = GetPointedEnemy(screenPosition);
			if (pointedEnemy != null)
			{
				result = new UnitSelector(pointedEnemy);
			}
			break;
		}
		case TargetType.Nobody:
			result = UnitSelector.Nobody;
			break;
		case TargetType.AllEnemies:
			result = UnitSelector.AllEnemies;
			break;
		case TargetType.RandomEnemy:
			result = UnitSelector.RandomEnemy;
			break;
		case TargetType.Self:
			result = UnitSelector.Self;
			break;
		case TargetType.All:
			result = UnitSelector.All;
			break;
		default:
			throw new ArgumentOutOfRangeException();
		}
		return result;
	}

	public void SetCursorVisible()
	{
		Cursor.visible = !_hidingCursor;
	}
}
