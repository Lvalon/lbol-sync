using System;
using LBoL.Base;

namespace LBoL.Core;

public class KeywordDisplayWord : IDisplayWord, IEquatable<IDisplayWord>
{
	public Keyword Keyword { get; }

	public string Name { get; }

	public string Description { get; }

	public bool IsAutoAppend { get; }

	public bool IsVerbose { get; }

	public bool IsHidden { get; }

	internal KeywordDisplayWord(Keyword keyword, string name, string description, bool isAutoAppend, bool isVerbose, bool isHidden)
	{
		Keyword = keyword;
		Name = name;
		Description = description;
		IsAutoAppend = isAutoAppend;
		IsVerbose = isVerbose;
		IsHidden = isHidden;
	}

	public bool Equals(IDisplayWord other)
	{
		if (other is KeywordDisplayWord keywordDisplayWord)
		{
			return Keyword == keywordDisplayWord.Keyword;
		}
		return false;
	}
}
