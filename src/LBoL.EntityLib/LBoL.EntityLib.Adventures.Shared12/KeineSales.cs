using System;
using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base.Extensions;
using LBoL.ConfigData;
using LBoL.Core;
using LBoL.Core.Adventures;
using LBoL.Core.Randoms;
using LBoL.EntityLib.Exhibits.Adventure;
using Yarn;

namespace LBoL.EntityLib.Adventures.Shared12;

[AdventureInfo(WeighterType = typeof(KeineSalesWeighter))]
public sealed class KeineSales : Adventure
{
	private class KeineSalesWeighter : IAdventureWeighter
	{
		public float WeightFor(Type type, GameRunController gameRun)
		{
			return (gameRun.Money >= 100 && gameRun.AdventureHistory.Count > 2) ? 1 : 0;
		}
	}

	private int junkoNo;

	private int[] _threeQuestions;

	private int[] _threeArtifacts;

	private int[] _threeCharacters;

	private string junkoTitle;

	private readonly string[] _charaTitle = new string[3];

	private readonly string[] _charaName = new string[3];

	private readonly string[] _questionTitles = new string[3];

	private int singleDigit;

	private int whoToAsk;

	private bool teacherCheck;

	private AdventureConfig lastAdvHost;

	private AdventureConfig last2AdvHost;

	private AdventureConfig last3AdvHost;

	protected override void InitVariables(IVariableStorage storage)
	{
		int num = GameRun.CurrentStage.Level switch
		{
			1 => 1, 
			2 => 2, 
			3 => 3, 
			_ => 1, 
		};
		_threeQuestions = new UniqueRandomPool<int>
		{
			0,
			1,
			2
		}.SampleMany(GameRun.AdventureRng, 3);
		storage.SetValue("$question1No", _threeQuestions[0]);
		storage.SetValue("$question2No", _threeQuestions[1]);
		storage.SetValue("$question3No", _threeQuestions[2]);
		_threeArtifacts = new UniqueRandomPool<int>
		{
			0,
			1,
			2
		}.SampleMany(GameRun.AdventureRng, 3);
		Exhibit exhibit = _threeArtifacts[0] switch
		{
			0 => (Exhibit)LBoL.Core.Library.CreateExhibit<Dianshiji>(), 
			1 => LBoL.Core.Library.CreateExhibit<Xiyiji>(), 
			2 => LBoL.Core.Library.CreateExhibit<Bingxiang>(), 
			_ => throw new ArgumentOutOfRangeException(), 
		};
		Exhibit exhibit2 = _threeArtifacts[1] switch
		{
			0 => (Exhibit)LBoL.Core.Library.CreateExhibit<Dianshiji>(), 
			1 => LBoL.Core.Library.CreateExhibit<Xiyiji>(), 
			2 => LBoL.Core.Library.CreateExhibit<Bingxiang>(), 
			_ => throw new ArgumentOutOfRangeException(), 
		};
		Exhibit exhibit3 = _threeArtifacts[2] switch
		{
			0 => (Exhibit)LBoL.Core.Library.CreateExhibit<Dianshiji>(), 
			1 => LBoL.Core.Library.CreateExhibit<Xiyiji>(), 
			2 => LBoL.Core.Library.CreateExhibit<Bingxiang>(), 
			_ => throw new ArgumentOutOfRangeException(), 
		};
		storage.SetValue("$stageNo", num);
		storage.SetValue("$artifactA", exhibit.Id);
		storage.SetValue("$artifactAName", exhibit.Name);
		storage.SetValue("$artifactANo", _threeArtifacts[0]);
		storage.SetValue("$artifactB", exhibit2.Id);
		storage.SetValue("$artifactBName", exhibit2.Name);
		storage.SetValue("$artifactBNo", _threeArtifacts[1]);
		storage.SetValue("$artifactC", exhibit3.Id);
		storage.SetValue("$artifactCName", exhibit3.Name);
		storage.SetValue("$artifactCNo", _threeArtifacts[2]);
		Exhibit exhibit4 = _threeQuestions[0] switch
		{
			0 => exhibit, 
			1 => exhibit2, 
			2 => exhibit3, 
			_ => throw new ArgumentOutOfRangeException(), 
		};
		Exhibit exhibit5 = _threeQuestions[1] switch
		{
			0 => exhibit, 
			1 => exhibit2, 
			2 => exhibit3, 
			_ => throw new ArgumentOutOfRangeException(), 
		};
		Exhibit exhibit6 = _threeQuestions[2] switch
		{
			0 => exhibit, 
			1 => exhibit2, 
			2 => exhibit3, 
			_ => throw new ArgumentOutOfRangeException(), 
		};
		storage.SetValue("$position1Artifact", exhibit4.Id);
		storage.SetValue("$position2Artifact", exhibit5.Id);
		storage.SetValue("$position3Artifact", exhibit6.Id);
		storage.SetValue("$teacherCheck", teacherCheck);
		singleDigit = GameRun.Player.Hp % 10;
		storage.SetValue("$singleDigit", singleDigit);
		List<Type> adventureHistory = GameRun.AdventureHistory;
		int count = adventureHistory.Count;
		_charaTitle[0] = LBoL.Core.Library.CreateEnemyUnit("Eirin").Title;
		_charaName[0] = LBoL.Core.Library.CreateEnemyUnit("Eirin").Name;
		_charaTitle[1] = LBoL.Core.Library.CreateEnemyUnit("Kaguya").Title;
		_charaName[1] = LBoL.Core.Library.CreateEnemyUnit("Kaguya").Name;
		_charaTitle[2] = GameRun.Player.Title;
		_charaName[2] = GameRun.Player.Name;
		if (count >= 1)
		{
			string name = adventureHistory[count - 1].Name;
			lastAdvHost = AdventureConfig.FromId(name);
			if (lastAdvHost.Id == "JunkoColorless")
			{
				junkoNo = 1;
			}
			_charaTitle[0] = LBoL.Core.Library.CreateEnemyUnit(lastAdvHost.HostId).Title;
			_charaName[0] = LBoL.Core.Library.CreateEnemyUnit(lastAdvHost.HostId).Name;
		}
		if (count >= 2)
		{
			string name2 = adventureHistory[count - 2].Name;
			last2AdvHost = AdventureConfig.FromId(name2);
			if (last2AdvHost.Id == "JunkoColorless")
			{
				junkoNo = 2;
			}
			_charaTitle[1] = LBoL.Core.Library.CreateEnemyUnit(last2AdvHost.HostId).Title;
			_charaName[1] = LBoL.Core.Library.CreateEnemyUnit(last2AdvHost.HostId).Name;
		}
		if (count >= 3)
		{
			string name3 = adventureHistory[count - 3].Name;
			last3AdvHost = AdventureConfig.FromId(name3);
			if (last3AdvHost.Id == "JunkoColorless")
			{
				junkoNo = 3;
			}
			_charaTitle[2] = LBoL.Core.Library.CreateEnemyUnit(last3AdvHost.HostId).Title;
			_charaName[2] = LBoL.Core.Library.CreateEnemyUnit(last3AdvHost.HostId).Name;
		}
		_threeCharacters = new UniqueRandomPool<int>
		{
			0,
			1,
			2
		}.SampleMany(GameRun.AdventureRng, 3);
		string stringValue = _threeCharacters[0] switch
		{
			0 => _charaTitle[0], 
			1 => _charaTitle[1], 
			2 => _charaTitle[2], 
			_ => throw new ArgumentOutOfRangeException(), 
		};
		string stringValue2 = _threeCharacters[1] switch
		{
			0 => _charaTitle[0], 
			1 => _charaTitle[1], 
			2 => _charaTitle[2], 
			_ => throw new ArgumentOutOfRangeException(), 
		};
		string stringValue3 = _threeCharacters[2] switch
		{
			0 => _charaTitle[0], 
			1 => _charaTitle[1], 
			2 => _charaTitle[2], 
			_ => throw new ArgumentOutOfRangeException(), 
		};
		storage.SetValue("$characterA", stringValue);
		storage.SetValue("$characterB", stringValue2);
		storage.SetValue("$characterC", stringValue3);
		whoToAsk = GameRun.AdventureRng.NextInt(0, 2);
		storage.SetValue("$charToAsk", whoToAsk switch
		{
			0 => _charaName[0], 
			1 => _charaName[1], 
			2 => _charaName[2], 
			_ => throw new ArgumentOutOfRangeException(), 
		});
	}

	[RuntimeCommand("setJunko", "")]
	[UsedImplicitly]
	public void SetJunko(string title)
	{
		junkoTitle = title;
		switch (junkoNo)
		{
		case 1:
			FindJunko(0);
			break;
		case 2:
			FindJunko(1);
			break;
		case 3:
			FindJunko(2);
			break;
		default:
			throw new ArgumentException();
		case 0:
			break;
		}
	}

	private void FindJunko(int index)
	{
		switch (CollectionsExtensions.IndexOf(_threeCharacters, index))
		{
		case 0:
			Storage.SetValue("$characterA", junkoTitle);
			break;
		case 1:
			Storage.SetValue("$characterB", junkoTitle);
			break;
		case 2:
			Storage.SetValue("$characterC", junkoTitle);
			break;
		default:
			throw new ArgumentException();
		}
	}

	[RuntimeCommand("rollQuestions", "")]
	[UsedImplicitly]
	public void RollQuestions()
	{
		for (int i = 0; i < 3; i++)
		{
			_questionTitles[i] = Storage.GetValue<string>($"$question{i + 1}Source");
		}
		Storage.SetValue("$question1", _questionTitles[_threeQuestions[0]]);
		Storage.SetValue("$question2", _questionTitles[_threeQuestions[1]]);
		Storage.SetValue("$question3", _questionTitles[_threeQuestions[2]]);
	}

	[RuntimeCommand("mathCheck", "")]
	[UsedImplicitly]
	public void MathCheck(int answer)
	{
		int num = answer + singleDigit;
		teacherCheck = num == 2 || num == 3 || num == 5 || num == 7 || num == 11 || num == 13;
		Storage.SetValue("$teacherCheck", teacherCheck);
	}

	[RuntimeCommand("historyCheck", "")]
	[UsedImplicitly]
	public void HistoryCheck(int answer)
	{
		if (_threeCharacters[answer] == whoToAsk)
		{
			teacherCheck = true;
		}
		Storage.SetValue("$teacherCheck", teacherCheck);
	}

	[RuntimeCommand("applianceCheck", "")]
	[UsedImplicitly]
	public void ApplianceCheck(int answer)
	{
		if (answer == _threeArtifacts[2])
		{
			teacherCheck = true;
		}
		Storage.SetValue("$teacherCheck", teacherCheck);
	}
}
