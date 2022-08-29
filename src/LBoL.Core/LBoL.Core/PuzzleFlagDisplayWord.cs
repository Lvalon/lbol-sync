using System;

namespace LBoL.Core;

public sealed class PuzzleFlagDisplayWord : IDisplayWord, IEquatable<IDisplayWord>
{
	private readonly PuzzleFlag _flag;

	public string Name { get; }

	public string Description { get; }

	public bool IsVerbose => false;

	internal PuzzleFlagDisplayWord(PuzzleFlag flag, string name, string description)
	{
		_flag = flag;
		Name = name;
		Description = description;
	}

	public bool Equals(IDisplayWord other)
	{
		if (other is PuzzleFlagDisplayWord puzzleFlagDisplayWord)
		{
			return puzzleFlagDisplayWord._flag == _flag;
		}
		return false;
	}
}
