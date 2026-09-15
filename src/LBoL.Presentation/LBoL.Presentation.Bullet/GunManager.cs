using System;
using System.Collections.Generic;
using System.IO;
using Cysharp.Threading.Tasks;
using LBoL.Base.Extensions;
using LBoL.ConfigData;
using LBoL.Core;
using UnityEngine;

namespace LBoL.Presentation.Bullet;

public class GunManager : Singleton<GunManager>
{
	private bool _initialized;

	private bool _poolFilling;

	private int _bulletPoolTarget;

	private int _laserPoolTarget;

	private Gun _gunTemplate;

	private Bullet _bulletTemplate;

	private Laser _laserTemplate;

	private ObjectPool<Bullet> _bulletPool;

	private ObjectPool<Laser> _laserPool;

	private static readonly List<Launcher> LoadedLaunchers = new List<Launcher>();

	private static readonly List<Launcher> ShootingLaunchers = new List<Launcher>();

	private static readonly List<Gun> ActiveGuns = new List<Gun>();

	private static readonly List<Gun> DeadGuns = new List<Gun>();

	public static readonly List<Laser> AttackingLasers = new List<Laser>();

	private static GunManager GetInstance()
	{
		GunManager instance = Singleton<GunManager>.Instance;
		if (instance._initialized)
		{
			return instance;
		}
		throw new InvalidOperationException("GunManager is not initialized, call 'InitializeAsync()' is required");
	}

	public static void ClearAll()
	{
		foreach (Gun activeGun in ActiveGuns)
		{
			if ((bool)activeGun && (bool)activeGun.gameObject)
			{
				UnityEngine.Object.Destroy(activeGun.gameObject);
			}
		}
		ActiveGuns.Clear();
		foreach (Gun deadGun in DeadGuns)
		{
			if ((bool)deadGun && (bool)deadGun.gameObject)
			{
				UnityEngine.Object.Destroy(deadGun.gameObject);
			}
		}
		DeadGuns.Clear();
		LoadedLaunchers.Clear();
		ShootingLaunchers.Clear();
		AttackingLasers.Clear();
		Singleton<GunManager>.Instance?._bulletPool?.DestroyAll();
		Singleton<GunManager>.Instance?._laserPool?.DestroyAll();
	}

	public static void RecycleBullet(Bullet bullet)
	{
		Singleton<GunManager>.Instance?._bulletPool?.RecycleClone(bullet);
	}

	public static void RecycleLaser(Laser laser)
	{
		Singleton<GunManager>.Instance?._laserPool?.RecycleClone(laser);
	}

	public void Tick()
	{
		if (LoadedLaunchers.Count > 0)
		{
			foreach (Launcher loadedLauncher in LoadedLaunchers)
			{
				loadedLauncher.Tick--;
				if (loadedLauncher.Tick < 1)
				{
					ShootingLaunchers.Add(loadedLauncher);
				}
			}
			if (ShootingLaunchers.Count > 0)
			{
				foreach (Launcher shootingLauncher in ShootingLaunchers)
				{
					LoadedLaunchers.Remove(shootingLauncher);
					LauncherShoot(shootingLauncher);
				}
				ShootingLaunchers.Clear();
			}
		}
		foreach (Laser attackingLaser in AttackingLasers)
		{
			attackingLaser.TryToAttack();
		}
		DeadGuns.Clear();
		foreach (Gun activeGun in ActiveGuns)
		{
			if (!activeGun)
			{
				DeadGuns.Add(activeGun);
			}
		}
		foreach (Gun deadGun in DeadGuns)
		{
			ActiveGuns.Remove(deadGun);
		}
		foreach (Gun activeGun2 in ActiveGuns)
		{
			foreach (Launcher launcher in activeGun2.Launchers)
			{
				Projectile projectile = launcher.Projectile;
				if (projectile != null && projectile.Active)
				{
					projectile.Tick();
				}
			}
			if (activeGun2.ChildLaunchers.Count <= 0)
			{
				continue;
			}
			foreach (Launcher childLauncher in activeGun2.ChildLaunchers)
			{
				Projectile projectile2 = childLauncher.Projectile;
				if (projectile2 != null && projectile2.Active)
				{
					projectile2.Tick();
				}
			}
		}
		if (_poolFilling)
		{
			int val = 5;
			if (_bulletPool.Count < _bulletPoolTarget)
			{
				_bulletPool.AddClone(Math.Min(val, _bulletPoolTarget - _bulletPool.Count));
			}
			if (_laserPool.Count < _laserPoolTarget)
			{
				_laserPool.AddClone(Math.Min(val, _laserPoolTarget - _laserPool.Count));
			}
			if (_bulletPool.Count >= _bulletPoolTarget && _laserPool.Count >= _laserPoolTarget)
			{
				_poolFilling = false;
			}
		}
	}

	public static Gun CreateGun(string gunName)
	{
		return GetInstance().InternalCreateGun(gunName);
	}

	private Gun InternalCreateGun(string gunName)
	{
		GunConfig gunConfig = GunConfig.FromName(gunName);
		if (gunConfig == null)
		{
			Debug.LogWarning("No such gun named: " + gunName + ". Use Simple1 gun instead.");
			gunConfig = GunConfig.FromName("Simple1");
		}
		Gun gun = UnityEngine.Object.Instantiate(_gunTemplate, transform);
		gun.SetGun(gunConfig);
		gun.gameObject.name = gun.Name + "(Gun)";
		ActiveGuns.Add(gun);
		return gun;
	}

	public static Gun GunShoot(Gun gun, bool instant = false)
	{
		return GetInstance().InternalGunShoot(gun, instant);
	}

	private Gun InternalGunShoot(Gun gun, bool instant)
	{
		if (gun.NoPiece)
		{
			gun.ShootEnd = gun.ForceShowEndStartTime.GetValueOrDefault();
			return gun;
		}
		int gunStartTick = Mathf.FloorToInt((instant ? 0f : gun.StartTime) * 60f);
		int num = 0;
		foreach (Piece piece in gun.Pieces)
		{
			if (piece.ShootType == 0 || piece.ShootType == 1)
			{
				CalcLauncher(gun, gunStartTick, piece);
			}
		}
		foreach (Launcher launcher in gun.Launchers)
		{
			if (!launcher.Piece.IsParentPieceType2)
			{
				continue;
			}
			foreach (Piece item in launcher.Piece.ChildPiecesType2)
			{
				CalcLauncher(gun, gunStartTick, item, launcher);
			}
		}
		foreach (Launcher launcher2 in gun.Launchers)
		{
			LoadedLaunchers.Add(launcher2);
			if (launcher2.Piece.ShootType == 0)
			{
				int num2 = ((launcher2.Piece.ShootEnd > 0) ? launcher2.Piece.ShootEnd : launcher2.Delay);
				if (num < num2)
				{
					num = num2;
				}
			}
		}
		if (gun.ChildLaunchers.Count > 0)
		{
			foreach (Launcher childLauncher in gun.ChildLaunchers)
			{
				LoadedLaunchers.Add(childLauncher);
			}
		}
		GameObject gameObject = gun.gameObject;
		gameObject.SetActive(value: true);
		UnityEngine.Object.Destroy(gameObject, 10f);
		gun.ShootEnd = gun.ForceShowEndStartTime ?? ((float)num * (1f / 60f));
		return gun;
	}

	public static void DeathRattle(Launcher launcher)
	{
		Gun gun = launcher.Gun;
		foreach (Piece item in launcher.Piece.ChildPiecesType3)
		{
			CalcLauncher(gun, 0, item, launcher);
		}
		foreach (Launcher childLauncher in gun.ChildLaunchers)
		{
			if (childLauncher.Active && !LoadedLaunchers.Contains(childLauncher))
			{
				LoadedLaunchers.Add(childLauncher);
			}
		}
	}

	private static void CalcLauncher(Gun gun, int gunStartTick, Piece piece, Launcher parentLauncher = null)
	{
		gun.transform.position.Deconstruct(out var x, out var y, out var z);
		float x2 = x;
		float y2 = y;
		Vector2 vector = new Vector2(x2, y2);
		gun.Target.transform.position.Deconstruct(out z, out y, out x);
		float x3 = z;
		float y3 = y;
		Vector2 vector2 = new Vector2(x3, y3) + gun.Target.BoxCollider.offset;
		float num = 0f;
		for (int i = 0; i < piece.Group; i++)
		{
			float num2 = ArrayWayCalculate(piece.Way, i);
			for (int j = 0; (float)j < num2; j++)
			{
				float x4 = ArrayCalculate(piece.X, i, j);
				float y4 = ArrayCalculate(piece.Y, i, j);
				Vector2 vector3 = new Vector2(x4, y4);
				Vector2 vector4 = vector + vector3;
				Vector2 vector5 = vector2 - vector4;
				Vector2 to;
				Vector2 vector6;
				switch (piece.RootType)
				{
				case 0:
					to = vector5;
					vector6 = vector3;
					break;
				case 1:
					to = -vector3;
					vector6 = vector2 + vector3 - vector;
					break;
				case 2:
					to = vector5;
					vector6 = vector3 - vector;
					break;
				default:
					throw new ArgumentOutOfRangeException();
				}
				switch (piece.Aim)
				{
				case 0:
				case 3:
					num = Vector2.SignedAngle(Vector2.right, to);
					break;
				case 2:
				case 5:
					if (i == 0)
					{
						num = Vector2.SignedAngle(Vector2.right, to);
					}
					break;
				}
				float num3 = ArrayCalculate(piece.Scale, i, j);
				if (num3 == 0f)
				{
					num3 = 1f;
				}
				int num4 = ArrayCalculate(piece.Life, i, j);
				if (num4 == 0)
				{
					num4 = 300;
				}
				float num5 = ArrayCalculate(piece.Range, i, j);
				float num6 = ArrayCalculate(piece.GAngle, i, j) - num5 / 2f + num5 / num2 / 2f;
				float num7 = ArrayCalculate(piece.Radius, i, j);
				float num8 = ArrayCalculate(piece.RadiusA, i, j);
				float speed = ArrayCalculate(piece.StartSpeed, i, j);
				float startAcc = ArrayCalculate(piece.StartAcc, i, j) / 60f;
				float startAccAngle = ArrayCalculate(piece.StartAccAngle, i, j);
				int delay = gunStartTick + piece.StartTime + i * piece.GInterval;
				float num9 = num + num6 + num5 / num2 * (float)j;
				float x5 = (float)Math.Cos((double)num9 * Math.PI / 180.0) * num7;
				float y5 = (float)Math.Sin((double)num9 * Math.PI / 180.0) * num7;
				Vector2 v = vector6 + new Vector2(x5, y5);
				float angle = Mathf.Repeat(num9 + num8, 360f);
				int color = CalculateColor(piece.Color, i, j);
				if (piece.FollowPiece != 0)
				{
					int index = piece.FollowPiece;
					if (index >= piece.Id)
					{
						throw new InvalidOperationException("只能Follow比自己Id小的piece, 错误piece Id: " + piece.Id);
					}
					if (PieceConfig.FromId(piece.FollowPiece) == null)
					{
						throw new InvalidOperationException("Follow的piece Id不存在, 错误piece Id: " + piece.Id);
					}
					Piece piece2 = gun.Pieces.Find((Piece p) => p.Id == index);
					if (piece2 != null)
					{
						foreach (Launcher launcher in gun.Launchers)
						{
							if (launcher.Piece == piece2 && ((launcher.GroupIndex == i) & (launcher.WayIndex == j)))
							{
								v = launcher.V2;
								angle = launcher.Angle;
							}
						}
					}
				}
				Launcher item = new Launcher(gun, piece, parentLauncher, v, delay, speed, angle, startAcc, startAccAngle, i, j, color, piece.Aim, num3, num4);
				if (parentLauncher == null)
				{
					gun.Launchers.Add(item);
				}
				else
				{
					gun.ChildLaunchers.Add(item);
				}
			}
		}
	}

	private void LauncherShoot(Launcher launcher)
	{
		Launcher parentLauncher = launcher.ParentLauncher;
		if (parentLauncher != null)
		{
			if (parentLauncher.Active)
			{
				if (parentLauncher.Piece.IsParentPieceType2 && launcher.Piece.ShootType == 2)
				{
					Projectile projectile = parentLauncher.Projectile;
					Vector2 vector = projectile.transform.localPosition;
					launcher.V2 += vector;
					int aim = launcher.Aim;
					if (aim == 3 || aim == 4 || aim == 5)
					{
						launcher.Angle += projectile.Angle;
					}
					if (launcher.Piece.AddParentAngle)
					{
						launcher.Angle += projectile.Angle;
					}
					SpawnProjectile(launcher);
				}
			}
			else if (parentLauncher.Piece.IsParentPieceType3 && launcher.Piece.ShootType == 3)
			{
				Vector2 deathPositionV = parentLauncher.DeathPositionV2;
				launcher.V2 += deathPositionV;
				int aim = launcher.Aim;
				if (aim == 3 || aim == 4 || aim == 5)
				{
					launcher.Angle += parentLauncher.DeathAngle;
				}
				if (launcher.Piece.AddParentAngle)
				{
					launcher.Angle += parentLauncher.DeathAngle;
				}
				SpawnProjectile(launcher);
			}
		}
		else
		{
			SpawnProjectile(launcher);
		}
	}

	private void SpawnProjectile(Launcher launcher)
	{
		if (launcher.Piece.Type)
		{
			LaserConfig laserConfig = LaserConfig.FromName(launcher.Piece.ProjectileName);
			if (laserConfig != null)
			{
				Laser clone = _laserPool.GetClone(launcher.Gun.transform);
				clone.Set(laserConfig);
				launcher.Projectile = clone;
				clone.Launcher = launcher;
				clone.Spawn();
			}
			else
			{
				Debug.LogError("No such Laser '" + launcher.Piece.ProjectileName + "'");
			}
		}
		else
		{
			BulletConfig bulletConfig = BulletConfig.FromName(launcher.Piece.ProjectileName);
			if (bulletConfig != null)
			{
				Bullet clone2 = _bulletPool.GetClone(launcher.Gun.transform);
				clone2.Set(bulletConfig);
				launcher.Projectile = clone2;
				clone2.Launcher = launcher;
				clone2.Spawn();
			}
			else
			{
				Debug.LogError("No such Bullet named: " + launcher.Piece.ProjectileName);
			}
		}
	}

	private static int CalculateColor(int[][] color, int groupID, int wayID)
	{
		switch (color.Length)
		{
		case 0:
			return 0;
		case 1:
			return color[0][0];
		case 2:
			switch (color[0][0])
			{
			case 1:
				return color[1][groupID % color[1].Length];
			case 2:
				return color[1][wayID % color[1].Length];
			case 3:
			{
				int num = UnityEngine.Random.Range(0, color[1].Length);
				return color[1][num];
			}
			default:
				throw new ArgumentOutOfRangeException();
			}
		default:
			throw new ArgumentOutOfRangeException();
		}
	}

	private static float ArrayCalculate(float[][] ps, int groupID, int wayID)
	{
		return ps.Length switch
		{
			0 => 0f, 
			1 => RandomDataCalcu(ps[0]), 
			2 => RandomDataCalcu(ps[0]) + RandomDataCalcu(ps[1]) * (float)groupID, 
			3 => RandomDataCalcu(ps[0]) + RandomDataCalcu(ps[1]) * (float)groupID + RandomDataCalcu(ps[2]) * (float)groupID * (float)groupID, 
			4 => RandomDataCalcu(ps[0]) + RandomDataCalcu(ps[1]) * (float)groupID + RandomDataCalcu(ps[2]) * (float)groupID * (float)groupID + RandomDataCalcu(ps[3]) * (float)wayID, 
			_ => throw new ArgumentOutOfRangeException(), 
		};
	}

	private static int ArrayCalculate(int[][] ps, int groupID, int wayID)
	{
		return ps.Length switch
		{
			0 => 0, 
			1 => RandomDataCalcu(ps[0]), 
			2 => RandomDataCalcu(ps[0]) + RandomDataCalcu(ps[1]) * groupID, 
			3 => RandomDataCalcu(ps[0]) + RandomDataCalcu(ps[1]) * groupID + RandomDataCalcu(ps[2]) * groupID * groupID, 
			4 => RandomDataCalcu(ps[0]) + RandomDataCalcu(ps[1]) * groupID + RandomDataCalcu(ps[2]) * groupID * groupID + RandomDataCalcu(ps[3]) * wayID, 
			_ => throw new ArgumentOutOfRangeException(), 
		};
	}

	private static float ArrayWayCalculate(int[][] ps, int groupID)
	{
		return ps.Length switch
		{
			0 => 1, 
			1 => RandomDataCalcu(ps[0]), 
			2 => RandomDataCalcu(ps[0]) + RandomDataCalcu(ps[1]) * groupID, 
			_ => throw new ArgumentOutOfRangeException(), 
		};
	}

	private static float RandomDataCalcu(float[] ps)
	{
		return ps.Length switch
		{
			0 => 0f, 
			1 => ps[0], 
			2 => ps[0] + UnityEngine.Random.Range(0f - ps[1], ps[1]), 
			_ => throw new ArgumentOutOfRangeException(), 
		};
	}

	private static int RandomDataCalcu(int[] ps)
	{
		return ps.Length switch
		{
			0 => 0, 
			1 => ps[0], 
			2 => ps[0] + UnityEngine.Random.Range(-ps[1], ps[1]), 
			_ => throw new ArgumentOutOfRangeException(), 
		};
	}

	public static UniTask InitializeAsync()
	{
		return Singleton<GunManager>.Instance.InternalInitializeAsync();
	}

	private async UniTask InternalInitializeAsync()
	{
		if (!_initialized)
		{
			_gunTemplate = (Gun)(await Resources.LoadAsync<Gun>("Template/GunTemplate"));
			if (!_gunTemplate)
			{
				throw new NullReferenceException("Gun Template Lost!");
			}
			_bulletTemplate = (Bullet)(await Resources.LoadAsync<Bullet>("Template/BulletTemplate"));
			if (!_bulletTemplate)
			{
				throw new NullReferenceException("Bullet Template Lost!");
			}
			if (!_bulletTemplate.CompareTag("Bullet"))
			{
				throw new InvalidDataException("Bullet Template tag error.");
			}
			_laserTemplate = (Laser)(await Resources.LoadAsync<Laser>("Template/LaserTemplate"));
			if (!_laserTemplate)
			{
				throw new NullReferenceException("Laser Template Lost!");
			}
			Transform transform = new GameObject("BulletPool").transform;
			transform.SetParent(base.transform);
			_bulletPool = new ObjectPool<Bullet>(_bulletTemplate, transform);
			_bulletPool.AddClone(30);
			_bulletPoolTarget = 2000;
			_laserPool = new ObjectPool<Laser>(_laserTemplate, transform);
			_laserPool.AddClone(Mathf.Min(30, 100));
			_laserPoolTarget = 100;
			_poolFilling = true;
			_initialized = true;
		}
	}
}
