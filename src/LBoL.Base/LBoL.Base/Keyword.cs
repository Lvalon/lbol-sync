using System;

namespace LBoL.Base;

[Flags]
public enum Keyword : ulong
{
	None = 0uL,
	[Keyword(AutoAppend = false)]
	Basic = 1uL,
	[Keyword(AutoAppend = false)]
	Yinyang = 2uL,
	[Keyword(AutoAppend = false, IsVerbose = true)]
	Ability = 4uL,
	[Keyword(AutoAppend = false, IsVerbose = true)]
	Misfortune = 8uL,
	Unremovable = 0x10uL,
	Tool = 0x20uL,
	[Keyword(AutoAppend = false)]
	Gadgets = 0x40uL,
	Copy = 0x80uL,
	[Keyword(IsVerbose = true)]
	Accuracy = 0x100uL,
	[Keyword(AutoAppend = false, IsVerbose = true)]
	Block = 0x200uL,
	[Keyword(AutoAppend = false, IsVerbose = true)]
	Shield = 0x400uL,
	[Keyword(AutoAppend = false, IsVerbose = true)]
	Philosophy = 0x800uL,
	[Keyword(AutoAppend = false, IsVerbose = true)]
	HybridCost = 0x1000uL,
	[Keyword(AutoAppend = false, IsVerbose = true)]
	Upgrade = 0x2000uL,
	[Keyword(AutoAppend = false, IsVerbose = true)]
	Power = 0x4000uL,
	Forbidden = 0x8000uL,
	Exile = 0x10000uL,
	Echo = 0x20000uL,
	EternalEcho = 0x40000uL,
	Ethereal = 0x80000uL,
	Initial = 0x100000uL,
	Retain = 0x200000uL,
	TempRetain = 0x400000uL,
	Replenish = 0x800000uL,
	Purified = 0x1000000uL,
	AutoExile = 0x2000000uL,
	FollowCard = 0x4000000uL,
	DreamCard = 0x8000000uL,
	[Keyword(AutoAppend = false, IsVerbose = true)]
	Debut = 0x10000000uL,
	[Keyword(AutoAppend = false)]
	Instinct = 0x20000000uL,
	[Keyword(AutoAppend = false)]
	XCost = 0x40000000uL,
	[Keyword(AutoAppend = false)]
	Synergy = 0x80000000uL,
	[Keyword(AutoAppend = false)]
	Scry = 0x1000000000uL,
	[Keyword(AutoAppend = false)]
	Purify = 0x2000000000uL,
	[Keyword(AutoAppend = false)]
	Expel = 0x4000000000uL,
	[Keyword(AutoAppend = false)]
	Morph = 0x8000000000uL,
	[Keyword(AutoAppend = false)]
	TempMorph = 0x10000000000uL,
	[Keyword(AutoAppend = false)]
	Overdrive = 0x20000000000uL,
	[Keyword(AutoAppend = false)]
	Grow = 0x40000000000uL,
	[Keyword(AutoAppend = false)]
	Plentiful = 0x80000000000uL,
	[Keyword(AutoAppend = false)]
	Overdraft = 0x100000000000uL,
	[Keyword(AutoAppend = false)]
	CopyHint = 0x200000000000uL,
	[Keyword(AutoAppend = false)]
	Battlefield = 0x400000000000uL,
	[Keyword(AutoAppend = false)]
	NaturalTurn = 0x800000000000uL,
	[Keyword(AutoAppend = false)]
	FriendCard = 0x1000000000000uL,
	[Keyword(AutoAppend = false)]
	Friend = 0x2000000000000uL,
	[Keyword(AutoAppend = false)]
	FriendSummoned = 0x4000000000000uL,
	[Keyword(AutoAppend = false)]
	Loyalty = 0x8000000000000uL,
	[Keyword(AutoAppend = false)]
	Mood = 0x10000000000000uL,
	[Keyword(AutoAppend = false)]
	FollowAttack = 0x20000000000000uL,
	[Keyword(AutoAppend = false)]
	Dream = 0x40000000000000uL,
	[Keyword(AutoAppend = false)]
	Deploy = 0x100000000000000uL,
	[Keyword(AutoAppend = false)]
	Promote = 0x200000000000000uL,
	[Keyword(AutoAppend = false)]
	Kicker = 0x400000000000000uL,
	Disposable = 0x4000000000000000uL,
	[Keyword(AutoAppend = false, Hidden = true)]
	GamerunInitial = 9223372036854775808uL
}
