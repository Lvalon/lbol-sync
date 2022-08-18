namespace LBoL.Core.Randoms;

public sealed class RandomPoolEntry<T>
{
	public T Elem { get; }

	public float Weight { get; }

	public RandomPoolEntry(T elem, float weight = 1f)
	{
		Elem = elem;
		Weight = weight;
	}

	public void Deconstruct(out T elem, out float weight)
	{
		elem = Elem;
		weight = Weight;
	}
}
