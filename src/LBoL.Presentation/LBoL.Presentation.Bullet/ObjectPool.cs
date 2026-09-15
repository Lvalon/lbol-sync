using System.Collections.Generic;
using UnityEngine;

namespace LBoL.Presentation.Bullet;

public class ObjectPool<T> : Object where T : MonoBehaviour
{
	private Vector3 _sourceScale;

	private Quaternion _sourceRotation;

	private Transform PoolTrans { get; }

	private T Source { get; }

	private Queue<T> Clones { get; } = new Queue<T>();

	public int Count => Clones.Count;

	public ObjectPool(T source, Transform poolTrans)
	{
		Source = source;
		PoolTrans = poolTrans;
		_sourceScale = source.transform.localScale;
		_sourceRotation = source.transform.localRotation;
	}

	private void ResetTransform(Transform trans)
	{
		trans.localPosition = Vector3.zero;
		trans.localRotation = _sourceRotation;
		trans.localScale = _sourceScale;
	}

	public T GetClone(Transform parent)
	{
		T val;
		while (Clones.Count > 0)
		{
			val = Clones.Dequeue();
			if (val != null)
			{
				val.transform.SetParent(parent, worldPositionStays: false);
				ResetTransform(val.transform);
				return val;
			}
		}
		val = Object.Instantiate(Source, PoolTrans);
		val.transform.SetParent(parent, worldPositionStays: false);
		ResetTransform(val.transform);
		return val;
	}

	public void RecycleClone(T clone)
	{
		clone.transform.SetParent(PoolTrans, worldPositionStays: false);
		ResetTransform(clone.transform);
		Clones.Enqueue(clone);
		clone.gameObject.SetActive(value: false);
	}

	public void AddClone()
	{
		T val = Object.Instantiate(Source, PoolTrans);
		ResetTransform(val.transform);
		val.gameObject.SetActive(value: false);
		Clones.Enqueue(val);
	}

	public void AddClone(int amount)
	{
		for (int i = 0; i < amount; i++)
		{
			AddClone();
		}
	}

	public void Clear()
	{
		Clones.Clear();
	}

	public void DestroyAll()
	{
		foreach (T clone in Clones)
		{
			if (clone != null)
			{
				Object.Destroy(clone.gameObject);
			}
		}
		Clones.Clear();
	}
}
