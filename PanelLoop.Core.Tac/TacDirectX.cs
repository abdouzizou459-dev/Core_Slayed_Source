using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography;

namespace PanelLoop.Core.Tac;

public static class TacDirectX
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass16_0
	{
		public string dir;

		internal bool _003CFindBackup_003Eb__0(string f)
		{
			return IsTencent(Path.Combine(dir, f));
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass22_0
	{
		public byte[] free;

		internal bool _003CRestFree_003Eb__0(string t)
		{
			if (File.Exists(t))
			{
				while (true)
				{
					int num = 1504203406;
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)(num ^ 0x4C904993)) % 4)
						{
						case 1u:
						{
							int num3;
							int num4;
							if (IsTencent(t))
							{
								num3 = -226671168;
								num4 = -226671168;
							}
							else
							{
								num3 = -166354855;
								num4 = -166354855;
							}
							num = num3 ^ ((int)num2 * -2042299123);
							continue;
						}
						case 0u:
							break;
						case 3u:
							return !SameBytes(free, t);
						default:
							goto end_IL_0052;
						}
						break;
					}
					continue;
					end_IL_0052:
					break;
				}
			}
			return false;
		}
	}

	[CompilerGenerated]
	private sealed class _003CGlProxyTargets_003Ed__29 : IEnumerable<string>, IEnumerable, IEnumerator<string>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private string _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		private TacEnvironment env;

		public TacEnvironment _003C_003E3__env;

		string IEnumerator<string>.Current => _003C_003E2__current;

		object IEnumerator.Current => _003C_003E2__current;

		public _003CGlProxyTargets_003Ed__29(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
			_003C_003El__initialThreadId = Environment.CurrentManagedThreadId;
		}

		void IDisposable.Dispose()
		{
			_003C_003E1__state = -2;
		}

		private bool MoveNext()
		{
			int num;
			string text = default;
			switch (_003C_003E1__state)
			{
			case 0:
				_003C_003E1__state = -1;
				num = -600683353;
				goto IL_00f4;
			default:
				goto IL_0045;
			case 1:
				goto IL_00d2;
			case 2:
				goto IL_013a;
				IL_00f4:
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -1450966555)) % 13)
					{
					case 11u:
						_003C_003E1__state = 1;
						num = (int)(num2 * 1495651323) ^ -260510883;
						continue;
					case 10u:
						break;
					case 7u:
						goto IL_0045;
					case 6u:
					{
						int num3;
						int num4;
						if (Directory.Exists(Path.GetDirectoryName(text)))
						{
							num3 = 1076070039;
							num4 = 1076070039;
						}
						else
						{
							num3 = 1879851138;
							num4 = 1879851138;
						}
						num = num3 ^ ((int)num2 * -479317418);
						continue;
					}
					case 5u:
						text = GlProxyTarget(env);
						num = (int)(num2 * 311510961) ^ -476215817;
						continue;
					case 3u:
						goto IL_0098;
					case 1u:
						goto IL_00d2;
					case 0u:
						_003C_003E2__current = text;
						num = ((int)num2 * -882121466) ^ -770782708;
						continue;
					case 8u:
						goto IL_013a;
					case 2u:
						_003C_003E2__current = smethod_0(env);
						_003C_003E1__state = 2;
						return true;
					case 4u:
						return false;
					case 9u:
						return true;
					default:
						return false;
					}
					break;
					IL_0098:
					int num5;
					if (!File.Exists(Path.Combine(env.AppDir, _003CModule_003E.smethod_6<string>(243634430))))
					{
						num = -1685728988;
						num5 = -1685728988;
					}
					else
					{
						num = -149941800;
						num5 = -149941800;
					}
				}
				goto case 0;
				IL_013a:
				_003C_003E1__state = -1;
				num = -1685728988;
				goto IL_00f4;
				IL_00d2:
				_003C_003E1__state = -1;
				num = -484670558;
				goto IL_00f4;
				IL_0045:
				num = -2064804511;
				goto IL_00f4;
			}
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}

		IEnumerator<string> IEnumerable<string>.GetEnumerator()
		{
			if (_003C_003E1__state == -2)
			{
				goto IL_0077;
			}
			goto IL_00a9;
			IL_0077:
			int num = 390436517;
			goto IL_007c;
			IL_007c:
			_003CGlProxyTargets_003Ed__29 obj = default;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x10B9ABEA)) % 7)
				{
				case 5u:
					obj.env = _003C_003E3__env;
					num = 806102807;
					continue;
				case 4u:
					_003C_003E1__state = 0;
					obj = this;
					num = ((int)num2 * -1693561284) ^ 0x11E51EF7;
					continue;
				case 2u:
					num = ((int)num2 * -1912301286) ^ -1113223165;
					continue;
				case 1u:
				{
					int num3;
					int num4;
					if (_003C_003El__initialThreadId == Environment.CurrentManagedThreadId)
					{
						num3 = -180296014;
						num4 = -180296014;
					}
					else
					{
						num3 = -294412456;
						num4 = -294412456;
					}
					num = num3 ^ ((int)num2 * -1293922615);
					continue;
				}
				case 0u:
					break;
				case 6u:
					goto IL_00a9;
				default:
					return obj;
				}
				break;
			}
			goto IL_0077;
			IL_00a9:
			obj = new _003CGlProxyTargets_003Ed__29(0);
			num = 1032436745;
			goto IL_007c;
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<string>)this).GetEnumerator();
		}
	}

	private static readonly string[] Swapped = new string[2]
	{
		_003CModule_003E.smethod_4<string>(-2053600203),
		_003CModule_003E.smethod_5<string>(-1107605646)
	};

	private static readonly string[] Extras = new string[9]
	{
		_003CModule_003E.smethod_6<string>(-1606742886),
		_003CModule_003E.smethod_4<string>(340547633),
		_003CModule_003E.smethod_5<string>(-165391155),
		_003CModule_003E.smethod_4<string>(-1172613130),
		_003CModule_003E.smethod_3<string>(-1021657446),
		_003CModule_003E.smethod_5<string>(1764681606),
		_003CModule_003E.smethod_6<string>(-1199971060),
		_003CModule_003E.smethod_4<string>(1820532761),
		_003CModule_003E.smethod_3<string>(537338286)
	};

	internal static string? WatermarkDirForTests;

	internal static bool AssumeClosedForTests;

	internal static string? GlPayloadForTests;

	public static string WatermarkDir => WatermarkDirForTests ?? Path.Combine(AppContext.BaseDirectory, _003CModule_003E.smethod_2<string>(60850529));

	public static bool WatermarkPresent => Swapped.All((string f) => File.Exists(Path.Combine(WatermarkDir, f)));

	private static string LegacyBackupDir => Path.Combine(TacEnvironment.BackupRoot, _003CModule_003E.smethod_3<string>(-2057796316));

	private static string GlProxyPayload => GlPayloadForTests ?? Path.Combine(WatermarkDir, _003CModule_003E.smethod_3<string>(1405975749));

	public static string RendererDir(TacEnvironment env)
	{
		return Path.Combine(env.AppDir, _003CModule_003E.smethod_6<string>(1222111798));
	}

	private static bool SameBytes(byte[] want, string file)
	{
		try
		{
			return new FileInfo(file).Length == want.Length && SHA256.HashData(File.ReadAllBytes(file)).AsSpan().SequenceEqual(SHA256.HashData(want));
		}
		catch
		{
			return false;
		}
	}

	private static string BackupDir(TacEnvironment env)
	{
		return Path.Combine(TacEnvironment.BackupRoot, _003CModule_003E.smethod_5<string>(-1387263333) + env.Version);
	}

	private static bool IsBridge(string dll)
	{
		if (!File.Exists(dll))
		{
			goto IL_0017;
		}
		goto IL_004b;
		IL_0017:
		int num = 1757350548;
		goto IL_001c;
		IL_001c:
		switch ((uint)(num ^ 0x7A17897E) % 5u)
		{
		case 4u:
			break;
		case 3u:
			goto IL_004b;
		case 0u:
			return new FileInfo(dll).Length < 4194304L;
		case 1u:
			return false;
		default:
			return false;
		}
		goto IL_0017;
		IL_004b:
		int num2;
		if (!string.IsNullOrWhiteSpace(FileVersionInfo.GetVersionInfo(dll).FileVersion))
		{
			num = 19832548;
			num2 = 19832548;
		}
		else
		{
			num = 1967433777;
			num2 = 1967433777;
		}
		goto IL_001c;
	}

	private static bool IsTencent(string dll)
	{
		if (File.Exists(dll))
		{
			return !string.IsNullOrWhiteSpace(FileVersionInfo.GetVersionInfo(dll).FileVersion);
		}
		return false;
	}

	public static bool IsActive(TacEnvironment env)
	{
		string path = RendererDir(env);
		while (true)
		{
			int num = -678242569;
			while (true)
			{
				switch ((uint)(num ^ -1149147876) % 5u)
				{
				case 1u:
				{
					int num3;
					if (!IsBridge(Path.Combine(path, _003CModule_003E.smethod_6<string>(-767811875))))
					{
						num = -1084999960;
						num3 = -1084999960;
					}
					else
					{
						num = -603075570;
						num3 = -603075570;
					}
					continue;
				}
				case 0u:
				{
					int num2;
					if (File.Exists(Path.Combine(path, _003CModule_003E.smethod_4<string>(6337277))))
					{
						num = -478478573;
						num2 = -478478573;
					}
					else
					{
						num = -1084999960;
						num2 = -1084999960;
					}
					continue;
				}
				case 2u:
					break;
				case 3u:
					return !File.Exists(Path.Combine(path, _003CModule_003E.smethod_2<string>(520161532)));
				default:
					return false;
				}
				break;
			}
		}
	}

	public static bool IsLite(TacEnvironment env)
	{
		string path = RendererDir(env);
		if (IsActive(env))
		{
			return File.Exists(Path.Combine(path, _003CModule_003E.smethod_2<string>(-545889643)));
		}
		return false;
	}

	private static string? FindBackup(TacEnvironment env)
	{
		string[] array = new string[2]
		{
			BackupDir(env),
			LegacyBackupDir
		};
		int num3 = default;
		_003C_003Ec__DisplayClass16_0 obj = default;
		while (true)
		{
			int num = 755846090;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x66FB5A29)) % 8)
				{
				case 6u:
				{
					int num5;
					if (num3 < array.Length)
					{
						num = 2031350528;
						num5 = 2031350528;
					}
					else
					{
						num = 830609278;
						num5 = 830609278;
					}
					continue;
				}
				case 5u:
					num3++;
					num = 1116480423;
					continue;
				case 3u:
					num3 = 0;
					num = (int)((num2 * 1702163520) ^ 0x1F8DC279);
					continue;
				case 1u:
				{
					obj = new _003C_003Ec__DisplayClass16_0();
					obj.dir = array[num3];
					int num4;
					if (!Swapped.All(obj._003CFindBackup_003Eb__0))
					{
						num = 334845308;
						num4 = 334845308;
					}
					else
					{
						num = 1079775237;
						num4 = 1079775237;
					}
					continue;
				}
				case 0u:
					num = ((int)num2 * -1150411884) ^ 0x5DAB50E7;
					continue;
				case 2u:
					break;
				case 4u:
					return obj.dir;
				default:
					return null;
				}
				break;
			}
		}
	}

	private static void RequireClosed()
	{
		if (AssumeClosedForTests)
		{
			return;
		}
		while (true)
		{
			int num = -344190027;
			while (true)
			{
				switch ((uint)(num ^ -1560486810) % 4u)
				{
				case 3u:
				{
					int num2;
					if (!TacEnvironment.VmProcesses.Any(TacEnvironment.AnyProcess))
					{
						num = -440442861;
						num2 = -440442861;
					}
					else
					{
						num = -1476029434;
						num2 = -1476029434;
					}
					continue;
				}
				default:
					return;
				case 2u:
					break;
				case 0u:
					throw new TacException(_003CModule_003E.smethod_3<string>(2085341935));
				case 1u:
					return;
				}
				break;
			}
		}
	}

	public static bool IsVulkanWatermark(TacEnvironment env)
	{
		string path = RendererDir(env);
		if (IsBridge(Path.Combine(path, _003CModule_003E.smethod_3<string>(56818231))))
		{
			return File.Exists(Path.Combine(path, _003CModule_003E.smethod_6<string>(-1878006583)));
		}
		return false;
	}

	public static bool VulkanWatermarkCurrent(TacEnvironment env, IReadOnlyDictionary<string, byte[]>? files = null)
	{
		if (!IsVulkanWatermark(env))
		{
			return false;
		}
		try
		{
			string r = RendererDir(env);
			return Swapped.All((string f) => SameBytes((files == null) ? File.ReadAllBytes(Path.Combine(WatermarkDir, f)) : files[f], Path.Combine(r, f)));
		}
		catch
		{
			return false;
		}
	}

	public static void InstallWatermark(TacEnvironment env, Action<string> log, IReadOnlyDictionary<string, byte[]>? files = null)
	{
		if (files != null)
		{
			goto IL_0030;
		}
		goto IL_00b5;
		IL_0030:
		Install(env, log, passthrough: true, lite: false, files ?? Swapped.ToDictionary((string f) => f, (string f) => File.ReadAllBytes(Path.Combine(WatermarkDir, f)), StringComparer.OrdinalIgnoreCase));
		int num = -2054810388;
		goto IL_0090;
		IL_00b5:
		num = -1166447315;
		goto IL_0090;
		IL_0090:
		while (true)
		{
			uint num2;
			switch ((num2 = (uint)(num ^ -1964615483)) % 5)
			{
			case 2u:
			{
				int num3;
				int num4;
				if (!WatermarkPresent)
				{
					num3 = -759840137;
					num4 = -759840137;
				}
				else
				{
					num3 = -1750851682;
					num4 = -1750851682;
				}
				num = num3 ^ ((int)num2 * -1344189771);
				continue;
			}
			case 1u:
				break;
			default:
				return;
			case 0u:
				goto IL_00b5;
			case 4u:
				throw new TacException(_003CModule_003E.smethod_3<string>(1999251092));
			case 3u:
				return;
			}
			break;
		}
		goto IL_0030;
	}

	public static bool RestFree(TacEnvironment env, Action<string> log)
	{
		bool result = false;
		_003C_003Ec__DisplayClass22_0 obj = default;
		while (true)
		{
			int num = -190948011;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -1478345095)) % 12)
				{
				case 9u:
					obj = new _003C_003Ec__DisplayClass22_0();
					num = (int)((num2 * 1845282251) ^ 0x753F78F1);
					continue;
				case 8u:
				{
					int num4;
					int num5;
					if (!IsVulkanWatermark(env))
					{
						num4 = 71454748;
						num5 = 71454748;
					}
					else
					{
						num4 = 1266631839;
						num5 = 1266631839;
					}
					num = num4 ^ ((int)num2 * -616829389);
					continue;
				}
				case 7u:
				{
					obj.free = File.ReadAllBytes(GlProxyPayload);
					int num10;
					int num11;
					if (!GlProxyTargets(env).Any(obj._003CRestFree_003Eb__0))
					{
						num10 = 1772162145;
						num11 = 1772162145;
					}
					else
					{
						num10 = 678886537;
						num11 = 678886537;
					}
					num = num10 ^ ((int)num2 * -1851378034);
					continue;
				}
				case 6u:
				{
					int num6;
					int num7;
					if (!WatermarkPresent)
					{
						num6 = -2144760972;
						num7 = -2144760972;
					}
					else
					{
						num6 = -1369725000;
						num7 = -1369725000;
					}
					num = num6 ^ (int)(num2 * 1673251062);
					continue;
				}
				case 5u:
				{
					int num8;
					int num9;
					if (!VulkanWatermarkCurrent(env))
					{
						num8 = -306218173;
						num9 = -306218173;
					}
					else
					{
						num8 = -188669606;
						num9 = -188669606;
					}
					num = num8 ^ ((int)num2 * -1907943606);
					continue;
				}
				case 4u:
					result = true;
					num = (int)(num2 * 126994483) ^ -652563521;
					continue;
				case 3u:
					result = true;
					num = ((int)num2 * -2069172991) ^ 0x140757EF;
					continue;
				case 2u:
					InstallGlWatermark(env, log);
					num = (int)(num2 * 1384706151) ^ -1893569805;
					continue;
				case 1u:
				{
					int num3;
					if (File.Exists(GlProxyPayload))
					{
						num = -1425518408;
						num3 = -1425518408;
					}
					else
					{
						num = -970882357;
						num3 = -970882357;
					}
					continue;
				}
				case 0u:
					InstallWatermark(env, log);
					num = (int)((num2 * 743067911) ^ 0x23A27546);
					continue;
				case 11u:
					break;
				default:
					return result;
				}
				break;
			}
		}
	}

	private static void Install(TacEnvironment env, Action<string> log, bool passthrough, bool lite, IReadOnlyDictionary<string, byte[]> files)
	{
		string r = default;
		string[] array = default;
		int num6 = default;
		string text2 = default;
		string text = default;
		string path = default;
		string path2 = default;
		string path3 = default;
		while (true)
		{
			int num = -2094969598;
			while (true)
			{
				uint num2;
				string text3;
				bool num3;
				Action<string> action;
				string obj;
				switch ((num2 = (uint)(num ^ -1418920596)) % 51)
				{
				case 50u:
					if (!passthrough)
					{
						num = -817841774;
						continue;
					}
					text3 = _003CModule_003E.smethod_2<string>(109608099);
					goto IL_0022;
				case 48u:
				{
					int num23;
					int num24;
					if (!Swapped.All((string f) => IsTencent(Path.Combine(r, f))))
					{
						num23 = -767958871;
						num24 = -767958871;
					}
					else
					{
						num23 = -699304125;
						num24 = -699304125;
					}
					num = num23 ^ ((int)num2 * -1643982524);
					continue;
				}
				case 47u:
				{
					int num8;
					int num9;
					if (Directory.Exists(r))
					{
						num8 = -427345659;
						num9 = -427345659;
					}
					else
					{
						num8 = -614816717;
						num9 = -614816717;
					}
					num = num8 ^ (int)(num2 * 479102283);
					continue;
				}
				case 46u:
				{
					int num17;
					int num18;
					if (!(passthrough & lite))
					{
						num17 = 1255086781;
						num18 = 1255086781;
					}
					else
					{
						num17 = 852073351;
						num18 = 852073351;
					}
					num = num17 ^ ((int)num2 * -1092467517);
					continue;
				}
				case 44u:
					array = Extras;
					num6 = 0;
					num = -15665020;
					continue;
				case 42u:
					array = Swapped;
					num = -1031381677;
					continue;
				case 41u:
				{
					int num12;
					if (num6 < array.Length)
					{
						num = -2120901478;
						num12 = -2120901478;
					}
					else
					{
						num = -352313911;
						num12 = -352313911;
					}
					continue;
				}
				case 40u:
					num6 = 0;
					num = (int)(num2 * 755551180) ^ -480059062;
					continue;
				case 39u:
				{
					int num20;
					if (FindBackup(env) == null)
					{
						num = -1237286832;
						num20 = -1237286832;
					}
					else
					{
						num = -1796382727;
						num20 = -1796382727;
					}
					continue;
				}
				case 38u:
					if (IsActive(env))
					{
						num = (int)(num2 * 1363877553) ^ -1429082128;
						continue;
					}
					goto IL_01ab;
				case 37u:
					num = ((int)num2 * -1779568973) ^ 0x3C4C6461;
					continue;
				case 36u:
				{
					int num13;
					if (num6 >= array.Length)
					{
						num = -270291663;
						num13 = -270291663;
					}
					else
					{
						num = -201510070;
						num13 = -201510070;
					}
					continue;
				}
				case 35u:
					num = ((int)num2 * -967501110) ^ -2016620913;
					continue;
				case 34u:
					num6++;
					num = -547074306;
					continue;
				case 33u:
					Directory.CreateDirectory(text2);
					array = Swapped;
					num = ((int)num2 * -2039709658) ^ 0x45C05ADD;
					continue;
				case 32u:
				{
					string text4 = array[num6];
					File.WriteAllBytes(Path.Combine(r, text4), files[text4]);
					num = -865651316;
					continue;
				}
				case 31u:
					text3 = _003CModule_003E.smethod_2<string>(507393910);
					goto IL_0022;
				case 30u:
				{
					int num4;
					int num5;
					if (!SameBytes(files[text], Path.Combine(r, text)))
					{
						num4 = 16461164;
						num5 = 16461164;
					}
					else
					{
						num4 = 1548586849;
						num5 = 1548586849;
					}
					num = num4 ^ (int)(num2 * 873496870);
					continue;
				}
				case 29u:
					File.Copy(Path.Combine(r, path), Path.Combine(text2, path), overwrite: true);
					num = (int)((num2 * 1784345300) ^ 0x12DB88B);
					continue;
				case 28u:
					num6++;
					num = (int)((num2 * 1765820325) ^ 0x136436B9);
					continue;
				case 27u:
					log(_003CModule_003E.smethod_5<string>(-1086957360) + text2);
					num = -1796382727;
					continue;
				case 25u:
					File.Delete(path2);
					num = ((int)num2 * -1455087201) ^ -1284912745;
					continue;
				case 24u:
					path3 = array[num6];
					num = -1572051064;
					continue;
				case 22u:
					text = array[num6];
					num = -1066411619;
					continue;
				case 21u:
				{
					int num21;
					int num22;
					if (!passthrough)
					{
						num21 = -278208932;
						num22 = -278208932;
					}
					else
					{
						num21 = -1494031188;
						num22 = -1494031188;
					}
					num = num21 ^ ((int)num2 * -1545433911);
					continue;
				}
				case 20u:
					num6++;
					num = -474892967;
					continue;
				case 19u:
					text2 = BackupDir(env);
					num = -1342073753;
					continue;
				case 18u:
					path = array[num6];
					num = -798438667;
					continue;
				case 17u:
				{
					RequireClosed();
					int num19;
					if (Swapped.All(files.ContainsKey))
					{
						num = -1331749181;
						num19 = -1331749181;
					}
					else
					{
						num = -2087522533;
						num19 = -2087522533;
					}
					continue;
				}
				case 15u:
					path2 = Path.Combine(r, path3);
					num = (int)(num2 * 1026306384) ^ -1589661115;
					continue;
				case 14u:
					num3 = IsLite(env) != lite;
					goto IL_01a6;
				case 13u:
					num6++;
					num = ((int)num2 * -1033500114) ^ -5207612;
					continue;
				case 12u:
				{
					int num15;
					int num16;
					if (passthrough)
					{
						num15 = 58285750;
						num16 = 58285750;
					}
					else
					{
						num15 = 443911873;
						num16 = 443911873;
					}
					num = num15 ^ ((int)num2 * -1652544819);
					continue;
				}
				case 11u:
					array = Swapped;
					num = (int)(num2 * 127756831) ^ -868842320;
					continue;
				case 10u:
				{
					int num14;
					if (num6 < array.Length)
					{
						num = -956254409;
						num14 = -956254409;
					}
					else
					{
						num = -1205315448;
						num14 = -1205315448;
					}
					continue;
				}
				case 9u:
					r = RendererDir(env);
					num = -2124697646;
					continue;
				case 8u:
				{
					string? text5 = FindBackup(env);
					if (text5 != null)
					{
						File.Copy(Path.Combine(text5, _003CModule_003E.smethod_4<string>(-1158483198)), Path.Combine(r, _003CModule_003E.smethod_2<string>(232658483)), overwrite: true);
						File.WriteAllText(Path.Combine(r, _003CModule_003E.smethod_3<string>(-1577276261)), _003CModule_003E.smethod_4<string>(-1272749657));
						num = -1517539752;
						continue;
					}
					throw new TacException(_003CModule_003E.smethod_2<string>(-650945053));
				}
				case 7u:
					if (!lite)
					{
						num = (int)((num2 * 1079283279) ^ 0x67AE6153);
						continue;
					}
					text3 = _003CModule_003E.smethod_3<string>(-1603940706);
					goto IL_0022;
				case 5u:
					num6 = 0;
					num = (int)((num2 * 1425141177) ^ 0x4AB75266);
					continue;
				case 4u:
				{
					int num10;
					int num11;
					if (File.Exists(path2))
					{
						num10 = 1504374235;
						num11 = 1504374235;
					}
					else
					{
						num10 = 727087358;
						num11 = 727087358;
					}
					num = num10 ^ (int)(num2 * 1957475740);
					continue;
				}
				case 2u:
				{
					int num7;
					if (num6 < array.Length)
					{
						num = -659609832;
						num7 = -659609832;
					}
					else
					{
						num = -1133002864;
						num7 = -1133002864;
					}
					continue;
				}
				case 1u:
					num6 = 0;
					num = ((int)num2 * -856338812) ^ 0x1D35595F;
					continue;
				case 0u:
					if (!passthrough)
					{
						num = ((int)num2 * -1448628998) ^ 0x507DAFFB;
						continue;
					}
					num3 = !IsVulkanWatermark(env);
					goto IL_01a6;
				default:
					return;
				case 6u:
					break;
				case 3u:
					throw new TacException(_003CModule_003E.smethod_5<string>(-341203528));
				case 23u:
					throw new TacException(_003CModule_003E.smethod_5<string>(1802838739));
				case 26u:
					throw new TacException(_003CModule_003E.smethod_5<string>(-907401664) + env.Version + _003CModule_003E.smethod_3<string>(-1010451067));
				case 43u:
					throw new ArgumentException(_003CModule_003E.smethod_6<string>(-1325423221));
				case 45u:
					throw new TacException(_003CModule_003E.smethod_2<string>(-1046602927) + text + _003CModule_003E.smethod_3<string>(-1010451067));
				case 49u:
					throw new TacException(_003CModule_003E.smethod_3<string>(-253151663));
				case 16u:
					return;
					IL_01a6:
					if (!num3)
					{
						goto case 50u;
					}
					goto IL_01ab;
					IL_01ab:
					num = -1708003514;
					continue;
					IL_0022:
					TacLog.Write(text3 + _003CModule_003E.smethod_6<string>(1929493704) + r);
					action = log;
					if (passthrough)
					{
						obj = _003CModule_003E.smethod_3<string>(576412043);
					}
					else
					{
						obj = (lite ? _003CModule_003E.smethod_4<string>(-1245107174) : _003CModule_003E.smethod_5<string>(-1370358370));
					}
					action(obj);
					num = -1468279130;
					continue;
				}
				break;
			}
		}
	}

	private static string GlProxyTarget(TacEnvironment env)
	{
		return Path.Combine(env.AppDir, _003CModule_003E.smethod_3<string>(1691341315), _003CModule_003E.smethod_5<string>(1067107108));
	}

	private static string smethod_0(TacEnvironment env)
	{
		return Path.Combine(env.AppDir, _003CModule_003E.smethod_4<string>(-236333332));
	}

	[IteratorStateMachine(typeof(_003CGlProxyTargets_003Ed__29))]
	private static IEnumerable<string> GlProxyTargets(TacEnvironment env)
	{
		//yield-return decompiler failed: Unable to find new state assignment for yield return
		return new _003CGlProxyTargets_003Ed__29(-2)
		{
			_003C_003E3__env = env
		};
	}

	public static bool GlWatermarkIn(TacEnvironment env, byte[]? payload = null)
	{
		if (payload == null)
		{
			while (true)
			{
				int num = 2044740250;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ 0x54B7DDAB)) % 4)
					{
					case 1u:
					{
						int num3;
						int num4;
						if (!File.Exists(GlProxyPayload))
						{
							num3 = 1783684671;
							num4 = 1783684671;
						}
						else
						{
							num3 = 1566503873;
							num4 = 1566503873;
						}
						num = num3 ^ ((int)num2 * -23664290);
						continue;
					}
					case 3u:
						break;
					case 2u:
						return true;
					default:
						goto end_IL_0051;
					}
					break;
				}
				continue;
				end_IL_0051:
				break;
			}
		}
		bool result = default;
		try
		{
			byte[] want = default;
			while (true)
			{
				IL_009a:
				int num5 = 1680801661;
				while (true)
				{
					uint num2;
					byte[]? obj;
					switch ((num2 = (uint)(num5 ^ 0x54B7DDAB)) % 3)
					{
					case 2u:
						obj = payload ?? File.ReadAllBytes(GlProxyPayload);
						goto IL_0073;
					case 0u:
						break;
					default:
						result = GlProxyTargets(env).All((string t) =>
						{
							if (File.Exists(t))
							{
								while (true)
								{
									int num7 = 1487128783;
									while (true)
									{
										uint num8;
										switch ((num8 = (uint)(num7 ^ 0x25EDF980)) % 5)
										{
										case 1u:
										{
											int num9;
											int num10;
											if (IsTencent(t))
											{
												num9 = 2026622821;
												num10 = 2026622821;
											}
											else
											{
												num9 = 151946901;
												num10 = 151946901;
											}
											num7 = num9 ^ ((int)num8 * -1343786235);
											continue;
										}
										case 0u:
											break;
										case 2u:
											return SameBytes(want, t);
										case 3u:
											return true;
										default:
											goto end_IL_0056;
										}
										break;
									}
									continue;
									end_IL_0056:
									break;
								}
							}
							return false;
						});
						goto end_IL_007d;
					}
					goto IL_009a;
					IL_0073:
					want = obj;
					num5 = 234698534;
					continue;
					end_IL_007d:
					break;
				}
				break;
			}
		}
		catch
		{
			while (true)
			{
				IL_00ea:
				int num6 = 1153958391;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num6 ^ 0x54B7DDAB)) % 3)
					{
					case 2u:
						goto IL_00be;
					default:
						goto end_IL_00cd;
					case 0u:
						break;
					case 1u:
						goto end_IL_00cd;
					}
					goto IL_00ea;
					IL_00be:
					result = false;
					num6 = ((int)num2 * -2028750556) ^ -1895683958;
					continue;
					end_IL_00cd:
					break;
				}
				break;
			}
		}
		return result;
	}

	public static void InstallGlWatermark(TacEnvironment env, Action<string> log, byte[]? payload = null)
	{
		if (payload == null)
		{
			goto IL_0060;
		}
		goto IL_00cf;
		IL_0060:
		int num = -1608322621;
		goto IL_0098;
		IL_0098:
		List<string> list = default;
		byte[] array = default;
		string current = default;
		bool result = default;
		while (true)
		{
			uint num2;
			switch ((num2 = (uint)(num ^ -2134885911)) % 9)
			{
			case 8u:
			{
				int num12;
				int num13;
				if (!File.Exists(GlProxyPayload))
				{
					num12 = -1606807714;
					num13 = -1606807714;
				}
				else
				{
					num12 = -174102684;
					num13 = -174102684;
				}
				num = num12 ^ (int)(num2 * 2066181829);
				continue;
			}
			case 7u:
			{
				int num14;
				int num15;
				if (list.Count != 0)
				{
					num14 = 731557173;
					num15 = 731557173;
				}
				else
				{
					num14 = 1636368137;
					num15 = 1636368137;
				}
				num = num14 ^ (int)(num2 * 162745531);
				continue;
			}
			case 5u:
				break;
			case 3u:
				log(_003CModule_003E.smethod_6<string>(-763031330));
				num = -566664707;
				continue;
			case 0u:
				RequireClosed();
				array = payload ?? File.ReadAllBytes(GlProxyPayload);
				num = -441019409;
				continue;
			case 6u:
				goto IL_00cf;
			case 1u:
				log(_003CModule_003E.smethod_6<string>(-1576822421));
				return;
			default:
			{
				using List<string>.Enumerator enumerator = list.GetEnumerator();
				while (true)
				{
					IL_032f:
					if (enumerator.MoveNext())
					{
						while (true)
						{
							current = enumerator.Current;
							int num3;
							int num4;
							if (!File.Exists(current))
							{
								num3 = -1909017404;
								num4 = -1909017404;
							}
							else
							{
								num3 = -1004517351;
								num4 = -1004517351;
							}
							while (true)
							{
								switch ((num2 = (uint)(num3 ^ -2134885911)) % 8)
								{
								case 7u:
									if (!SameBytes(array, current))
									{
										num3 = (int)(num2 * 1519937729) ^ -1310901169;
										continue;
									}
									goto IL_032f;
								case 5u:
									break;
								case 3u:
									num3 = -1748938275;
									continue;
								case 2u:
									log(_003CModule_003E.smethod_2<string>(1331600191));
									num3 = -1793616505;
									continue;
								case 0u:
								{
									int num5;
									int num6;
									if (IsTencent(current))
									{
										num5 = -106688965;
										num6 = -106688965;
									}
									else
									{
										num5 = -1099140844;
										num6 = -1099140844;
									}
									num3 = num5 ^ (int)(num2 * 2035648771);
									continue;
								}
								case 4u:
									goto end_IL_0193;
								default:
									goto end_IL_01d4;
								case 6u:
									goto IL_032f;
								}
								int num7;
								if (File.Exists(current))
								{
									num3 = -1951228018;
									num7 = -1951228018;
								}
								else
								{
									num3 = -1980991512;
									num7 = -1980991512;
								}
								continue;
								end_IL_0193:
								break;
							}
							continue;
							end_IL_01d4:
							break;
						}
						bool flag = current == smethod_0(env);
						try
						{
							if (flag)
							{
								goto IL_023d;
							}
							goto IL_0268;
							IL_023d:
							int num8 = -828089753;
							goto IL_0242;
							IL_0242:
							while (true)
							{
								switch ((num2 = (uint)(num8 ^ -2134885911)) % 5)
								{
								case 4u:
								{
									int num9;
									int num10;
									if (File.Exists(current))
									{
										num9 = 1982896381;
										num10 = 1982896381;
									}
									else
									{
										num9 = 1267600257;
										num10 = 1267600257;
									}
									num8 = num9 ^ (int)(num2 * 1058835413);
									continue;
								}
								case 2u:
									SetAside(current);
									num8 = ((int)num2 * -2093075694) ^ 0x32DF9123;
									continue;
								case 0u:
									break;
								default:
									goto end_IL_01f7;
								case 1u:
									goto IL_0268;
								case 3u:
									goto end_IL_01f7;
								}
								break;
							}
							goto IL_023d;
							IL_0268:
							File.WriteAllBytes(current, array);
							num8 = -1581886889;
							goto IL_0242;
							end_IL_01f7:;
						}
						catch (Exception ex) when (((Func<bool>)delegate
						{
							// Could not convert BlockContainer to single expression
							if (result = flag)
							{
								result = ((ex is IOException || ex is UnauthorizedAccessException) ? true : false);
							}
							return result;
						}).Invoke())
						{
							TacLog.Write(_003CModule_003E.smethod_3<string>(-1927951437) + ex.Message);
							continue;
						}
						if (new FileInfo(current).Length != array.Length)
						{
							goto IL_02e1;
						}
						goto IL_030c;
					}
					int num11 = -998372310;
					goto IL_02e6;
					IL_02e1:
					num11 = -1128664146;
					goto IL_02e6;
					IL_030c:
					TacLog.Write(_003CModule_003E.smethod_6<string>(-521935537) + current);
					num11 = -431354004;
					goto IL_02e6;
					IL_02e6:
					switch ((num2 = (uint)(num11 ^ -2134885911)) % 5)
					{
					case 0u:
						break;
					default:
						return;
					case 3u:
						goto IL_030c;
					case 2u:
						continue;
					case 4u:
						throw new TacException(_003CModule_003E.smethod_6<string>(553063283));
					case 1u:
						return;
					}
					goto IL_02e1;
				}
			}
			case 4u:
				return;
			}
			break;
		}
		goto IL_0060;
		IL_00cf:
		list = GlProxyTargets(env).ToList();
		num = -1948838309;
		goto IL_0098;
	}

	public static void RemoveGlWatermark(TacEnvironment env, Action<string> log)
	{
		bool flag = false;
		string[] array = new string[2]
		{
			GlProxyTarget(env),
			smethod_0(env)
		};
		int num = 0;
		string text = default;
		int num4 = default;
		string[] array2 = default;
		while (true)
		{
			int num2 = -1829391847;
			while (true)
			{
				int num6;
				int num5;
				uint num3;
				switch ((num3 = (uint)(num2 ^ -47767005)) % 11)
				{
				case 6u:
					break;
				case 10u:
					if (File.Exists(text))
					{
						num2 = ((int)num3 * -1929383388) ^ 0x69D0D73;
						continue;
					}
					goto IL_0110;
				case 9u:
					goto IL_00d4;
				case 1u:
					text = array[num];
					num2 = -1596158264;
					continue;
				case 5u:
					if (num4 >= array2.Length)
					{
						num6 = -165835634;
						goto IL_0153;
					}
					goto default;
				default:
				{
					string path = array2[num4];
					try
					{
						File.Delete(Path.Combine(env.AppDir, path));
					}
					catch
					{
					}
					num4++;
					goto IL_0171;
				}
				case 7u:
					RequireClosed();
					num2 = ((int)num3 * -1766520696) ^ -1790992820;
					continue;
				case 4u:
					array2 = new string[2]
					{
						_003CModule_003E.smethod_3<string>(1931881365),
						_003CModule_003E.smethod_5<string>(148680342)
					};
					num2 = -1870624638;
					continue;
				case 3u:
					if (!IsTencent(text))
					{
						num2 = (int)(num3 * 1171556616) ^ -937936656;
						continue;
					}
					goto IL_0110;
				case 2u:
					num4 = 0;
					num2 = ((int)num3 * -1118159070) ^ 0x2B7ED8C1;
					continue;
				case 0u:
					{
						if (text == smethod_0(env))
						{
							num2 = ((int)num3 * -1151632844) ^ -1139992528;
							continue;
						}
						goto IL_0182;
					}
					IL_0110:
					num++;
					num5 = -1127481686;
					goto IL_00df;
					IL_00df:
					while (true)
					{
						switch ((num3 = (uint)(num5 ^ -47767005)) % 7)
						{
						case 6u:
							flag = true;
							num5 = (int)(num3 * 602045403) ^ -1890962792;
							continue;
						case 4u:
						{
							int num7;
							int num8;
							if (flag)
							{
								num7 = 1027817320;
								num8 = 1027817320;
							}
							else
							{
								num7 = 1241111758;
								num8 = 1241111758;
							}
							num5 = num7 ^ ((int)num3 * -1637044179);
							continue;
						}
						case 3u:
							break;
						case 1u:
							log(_003CModule_003E.smethod_4<string>(1160099207));
							num5 = -1685675315;
							continue;
						case 0u:
							goto IL_00d4;
						default:
							return;
						case 2u:
							goto IL_0110;
						case 5u:
							return;
						}
						break;
					}
					goto IL_00b6;
					IL_00d4:
					if (num >= array.Length)
					{
						num5 = -467224884;
						goto IL_00df;
					}
					goto case 1u;
					IL_0171:
					num6 = -1592162298;
					goto IL_0153;
					IL_0153:
					switch ((num3 = (uint)(num6 ^ -47767005)) % 3)
					{
					case 1u:
						break;
					case 0u:
						goto IL_0171;
					default:
						goto IL_0182;
					}
					goto case 5u;
					IL_0182:
					try
					{
						File.Delete(text);
					}
					catch (Exception ex) when ((ex is IOException || ex is UnauthorizedAccessException) ? true : false)
					{
						SetAside(text);
					}
					TacLog.Write(_003CModule_003E.smethod_3<string>(-314209586) + text);
					goto IL_00b6;
					IL_00b6:
					num5 = -1851440468;
					goto IL_00df;
				}
				break;
			}
		}
	}

	private static void SetAside(string file)
	{
		try
		{
			File.Delete(file);
			return;
		}
		catch (Exception ex) when ((ex is IOException || ex is UnauthorizedAccessException) ? true : false)
		{
		}
		string text = file + _003CModule_003E.smethod_3<string>(-652261154) + DateTime.Now.ToString(_003CModule_003E.smethod_6<string>(1226318261));
		while (true)
		{
			int num = 1328310588;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x33926C76)) % 4)
				{
				case 2u:
					File.Move(file, text);
					num = ((int)num2 * -150425356) ^ 0x776AFF2F;
					continue;
				case 1u:
					MoveFileEx(text, null, 4);
					num = (int)(num2 * 888539758) ^ -306579680;
					continue;
				default:
					return;
				case 3u:
					break;
				case 0u:
					return;
				}
				break;
			}
		}
	}

	[DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	private static extern bool MoveFileEx(string existing, string? replacement, int flags);

	public static void Remove(TacEnvironment env, Action<string> log)
	{
		bool flag2 = default;
		bool flag = default;
		string[] array = default;
		string r = default;
		int num3 = default;
		string path = default;
		string path3 = default;
		while (true)
		{
			int num = -1382729988;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -393230148)) % 23)
				{
				case 22u:
				{
					int num10;
					int num11;
					if (!flag2)
					{
						num10 = 1864279054;
						num11 = 1864279054;
					}
					else
					{
						num10 = 1931742262;
						num11 = 1931742262;
					}
					num = num10 ^ ((int)num2 * -1626656067);
					continue;
				}
				case 20u:
				{
					RequireClosed();
					int num9;
					if (!flag)
					{
						num = -114167489;
						num9 = -114167489;
					}
					else
					{
						num = -847842863;
						num9 = -847842863;
					}
					continue;
				}
				case 19u:
					array = Swapped;
					num = (int)((num2 * 533560239) ^ 0x6167F35B);
					continue;
				case 18u:
				{
					flag2 = Extras.Any((string f) => File.Exists(Path.Combine(r, f)));
					int num13;
					int num14;
					if (!flag)
					{
						num13 = 1605049395;
						num14 = 1605049395;
					}
					else
					{
						num13 = 702752517;
						num14 = 702752517;
					}
					num = num13 ^ (int)(num2 * 21126110);
					continue;
				}
				case 17u:
					num3++;
					num = -1433350798;
					continue;
				case 16u:
				{
					int num5;
					int num6;
					if (!Swapped.All((string f) => IsTencent(Path.Combine(r, f))))
					{
						num5 = -1795546067;
						num6 = -1795546067;
					}
					else
					{
						num5 = -1114864233;
						num6 = -1114864233;
					}
					num = num5 ^ (int)(num2 * 45232314);
					continue;
				}
				case 14u:
				{
					string path2 = array[num3];
					File.Copy(Path.Combine(path, path2), Path.Combine(r, path2), overwrite: true);
					num3++;
					num = -2077882004;
					continue;
				}
				case 13u:
					num3 = 0;
					num = ((int)num2 * -1758861458) ^ 0x4ABC9151;
					continue;
				case 12u:
					num3 = 0;
					num = ((int)num2 * -207178148) ^ 0x7101CAEC;
					continue;
				case 11u:
				{
					string path4 = array[num3];
					path3 = Path.Combine(r, path4);
					num = -1044638328;
					continue;
				}
				case 10u:
					array = Extras;
					num = -275312781;
					continue;
				case 9u:
					TacLog.Write(_003CModule_003E.smethod_3<string>(1310524348) + r);
					num = -1121040497;
					continue;
				case 8u:
					num = (int)(num2 * 1004392015) ^ -938808093;
					continue;
				case 6u:
					File.Delete(path3);
					num = ((int)num2 * -1837671289) ^ 0x388555BE;
					continue;
				case 5u:
				{
					int num12;
					if (num3 >= array.Length)
					{
						num = -1946175396;
						num12 = -1946175396;
					}
					else
					{
						num = -1811901556;
						num12 = -1811901556;
					}
					continue;
				}
				case 4u:
				{
					int num7;
					int num8;
					if (File.Exists(path3))
					{
						num7 = 2010603909;
						num8 = 2010603909;
					}
					else
					{
						num7 = 594651937;
						num8 = 594651937;
					}
					num = num7 ^ ((int)num2 * -1279219677);
					continue;
				}
				case 3u:
				{
					int num4;
					if (num3 < array.Length)
					{
						num = -699963329;
						num4 = -699963329;
					}
					else
					{
						num = -2140838184;
						num4 = -2140838184;
					}
					continue;
				}
				case 2u:
					r = RendererDir(env);
					flag = Swapped.Any((string f) => IsBridge(Path.Combine(r, f)));
					num = (int)(num2 * 39935978) ^ -2064965580;
					continue;
				case 1u:
				{
					string? text = FindBackup(env);
					if (text != null)
					{
						path = text;
						num = -1576015403;
						continue;
					}
					throw new TacException(_003CModule_003E.smethod_6<string>(417555154));
				}
				case 21u:
					break;
				case 0u:
					return;
				case 7u:
					throw new TacException(_003CModule_003E.smethod_3<string>(-804090199));
				default:
					log(_003CModule_003E.smethod_3<string>(-2134526601));
					return;
				}
				break;
			}
		}
	}
}
