using System;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;

namespace PanelLoop.Core.Tac;

internal static class TacMouseAccel
{
	private delegate void TimerProc(nint hwnd, uint msg, nuint id, uint time);

	private const int TickMs = 100;

	private const int SpiGetMouse = 3;

	private const int SpiSetMouse = 4;

	private const int SpiGetMouseSpeed = 112;

	private const int SpiSetMouseSpeed = 113;

	internal const int OneToOne = 10;

	private static (int T1, int T2, int Accel, int Speed)? _theirs;

	private static bool _cursorCamera;

	private static long _layoutAt = -4611686018427387904L;

	private static int _reading;

	private static TimerProc? _onTick;

	internal static Func<(int T1, int T2, int Accel, int Speed)>? ReadForTests;

	internal static Action<(int T1, int T2, int Accel, int Speed)>? WriteForTests;

	internal static string? RestoreFileForTests;

	private static string RestoreFile => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), _003CModule_003E.smethod_5<string>(928004062), _003CModule_003E.smethod_3<string>(-91319172));

	private static string Restore => RestoreFileForTests ?? RestoreFile;

	internal static void Install()
	{
		RestoreLeftover();
		_onTick = (nint _, uint _, nuint _, uint _) =>
		{
			try
			{
				Tick();
			}
			catch (Exception ex)
			{
				TacMouseKeeper.Diag(_003CModule_003E.smethod_4<string>(372504024) + ex.Message);
			}
		};
		SetTimer(IntPtr.Zero, UIntPtr.Zero, 100u, _onTick);
		AppDomain.CurrentDomain.ProcessExit += (object? sender, EventArgs e) =>
		{
			try
			{
				Leave(_003CModule_003E.smethod_3<string>(803982736));
			}
			catch
			{
			}
		};
	}

	private static void Tick()
	{
		if (TacMouseKeeper.Owner())
		{
			goto IL_006f;
		}
		goto IL_0135;
		IL_006f:
		int num = -1932380197;
		goto IL_00d8;
		IL_00d8:
		bool flag = default;
		while (true)
		{
			uint num2;
			string why;
			switch ((num2 = (uint)(num ^ -1114024548)) % 11)
			{
			case 9u:
				break;
			case 8u:
				Enter();
				num = (int)(num2 * 1958454191) ^ -211945833;
				continue;
			case 7u:
				if (!flag)
				{
					num = -1881358250;
					continue;
				}
				why = _003CModule_003E.smethod_4<string>(85599235);
				goto IL_0063;
			case 5u:
				goto end_IL_00d8;
			case 4u:
				RefreshLayout();
				num = ((int)num2 * -952231608) ^ -807550319;
				continue;
			case 3u:
			{
				int num3;
				int num4;
				if (_cursorCamera)
				{
					num3 = -206561545;
					num4 = -206561545;
				}
				else
				{
					num3 = -1389024039;
					num4 = -1389024039;
				}
				num = num3 ^ ((int)num2 * -2070024020);
				continue;
			}
			case 2u:
				why = _003CModule_003E.smethod_6<string>(-1513933019);
				goto IL_0063;
			case 0u:
				goto IL_00be;
			default:
				return;
			case 1u:
				goto IL_0116;
			case 6u:
				return;
			case 10u:
				return;
				IL_0063:
				Leave(why);
				num = -2143502387;
				continue;
			}
			if (TacMouseKeeper.TacInFront())
			{
				num = ((int)num2 * -1959544887) ^ 0x1ED09E2A;
				continue;
			}
			goto IL_0135;
			IL_00be:
			int num5;
			if (flag)
			{
				num = -1361973784;
				num5 = -1361973784;
			}
			else
			{
				num = -1109819095;
				num5 = -1109819095;
			}
			continue;
			end_IL_00d8:
			break;
		}
		goto IL_006f;
		IL_012c:
		int num6;
		flag = (byte)num6 != 0;
		int num7;
		if (num6 == 0)
		{
			num = -278417367;
			num7 = -278417367;
		}
		else
		{
			num = -1050713885;
			num7 = -1050713885;
		}
		goto IL_00d8;
		IL_0116:
		num6 = (TacMouseKeeper.FencedToTac() ? 1 : 0);
		goto IL_012c;
		IL_0135:
		num6 = 0;
		goto IL_012c;
	}

	private static void RefreshLayout()
	{
		long tickCount = Environment.TickCount64;
		if (tickCount - _layoutAt < 15000L)
		{
			return;
		}
		while (true)
		{
			int num = -908018820;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -367610041)) % 6)
				{
				case 2u:
					_layoutAt = tickCount;
					num = -657444595;
					continue;
				case 1u:
				{
					int num3;
					int num4;
					if (Interlocked.Exchange(ref _reading, 1) != 1)
					{
						num3 = -1937256847;
						num4 = -1937256847;
					}
					else
					{
						num3 = -1866568626;
						num4 = -1866568626;
					}
					num = num3 ^ ((int)num2 * -1674498250);
					continue;
				}
				case 0u:
					Task.Run(() =>
					{
						try
						{
							TacEnvironment tacEnvironment = TacEnvironment.TryLocate();
							bool flag = default;
							string text = default;
							while (true)
							{
								int num5 = -655735889;
								while (true)
								{
									uint num6;
									switch ((num6 = (uint)(num5 ^ -577497021)) % 8)
									{
									case 7u:
										_cursorCamera = flag;
										num5 = -1744041178;
										continue;
									case 6u:
									{
										int num9;
										int num10;
										if (text == null)
										{
											num9 = -1978658054;
											num10 = -1978658054;
										}
										else
										{
											num9 = -1686121620;
											num10 = -1686121620;
										}
										num5 = num9 ^ (int)(num6 * 507748418);
										continue;
									}
									case 4u:
									{
										int num7;
										int num8;
										if (tacEnvironment != null)
										{
											num7 = 553981421;
											num8 = 553981421;
										}
										else
										{
											num7 = 963404474;
											num8 = 963404474;
										}
										num5 = num7 ^ (int)(num6 * 1316216453);
										continue;
									}
									case 3u:
									{
										int num11;
										int num12;
										if ((flag = CursorCamera(text)) == _cursorCamera)
										{
											num11 = -257624824;
											num12 = -257624824;
										}
										else
										{
											num11 = -106583994;
											num12 = -106583994;
										}
										num5 = num11 ^ ((int)num6 * -779996972);
										continue;
									}
									case 2u:
										text = TacKeymapProfiles.TryCurrentXml(tacEnvironment);
										num5 = ((int)num6 * -1122557379) ^ -137077625;
										continue;
									case 1u:
										TacMouseKeeper.Diag(_003CModule_003E.smethod_2<string>(1938710325) + (flag ? _003CModule_003E.smethod_6<string>(1148424111) : _003CModule_003E.smethod_3<string>(1653899083)));
										num5 = -1484082124;
										continue;
									default:
										return;
									case 0u:
										break;
									case 5u:
										return;
									}
									break;
								}
							}
						}
						catch
						{
						}
						finally
						{
							Interlocked.Exchange(ref _reading, 0);
						}
					});
					num = -938778068;
					continue;
				default:
					return;
				case 4u:
					break;
				case 5u:
					return;
				case 3u:
					return;
				}
				break;
			}
		}
	}

	internal static bool CursorCamera(string xml)
	{
		string value = Regex.Match(xml, _003CModule_003E.smethod_4<string>(1250419710)).Value;
		while (true)
		{
			int num = 1487363784;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x6CA36631)) % 5)
				{
				case 3u:
				{
					int num5;
					int num6;
					if (value.Length <= 0)
					{
						num5 = -12065046;
						num6 = -12065046;
					}
					else
					{
						num5 = -1488068289;
						num6 = -1488068289;
					}
					num = num5 ^ ((int)num2 * -1207703064);
					continue;
				}
				case 1u:
				{
					int num3;
					int num4;
					if (value != null)
					{
						num3 = -1342685191;
						num4 = -1342685191;
					}
					else
					{
						num3 = -174748537;
						num4 = -174748537;
					}
					num = num3 ^ ((int)num2 * -1957920499);
					continue;
				}
				case 2u:
					break;
				default:
					return false;
				case 4u:
					return Regex.IsMatch(value, _003CModule_003E.smethod_3<string>(-1158802766));
				}
				break;
			}
		}
	}

	internal static void Enter()
	{
		(int, int, int, int)? theirs = _theirs;
		(int, int, int, int) value = default;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = default;
		while (true)
		{
			int num = 140595695;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x58C2B05B)) % 7)
				{
				case 3u:
				{
					int num6;
					int num7;
					if (value.Item4 == 10)
					{
						num6 = 941977759;
						num7 = 941977759;
					}
					else
					{
						num6 = 1341073545;
						num7 = 1341073545;
					}
					num = num6 ^ (int)(num2 * 779955082);
					continue;
				}
				case 2u:
				{
					int num4;
					int num5;
					if (theirs.HasValue)
					{
						num4 = -1048516167;
						num5 = -1048516167;
					}
					else
					{
						num4 = -1124887756;
						num5 = -1124887756;
					}
					num = num4 ^ (int)(num2 * 1578050489);
					continue;
				}
				case 1u:
				{
					value = Read();
					int num8;
					if (value.Item3 != 0)
					{
						num = 302708103;
						num8 = 302708103;
					}
					else
					{
						num = 683881344;
						num8 = 683881344;
					}
					continue;
				}
				case 0u:
					break;
				default:
					try
					{
						Directory.CreateDirectory(Path.GetDirectoryName(Restore));
						string restore = Restore;
						DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(3, 4);
						defaultInterpolatedStringHandler.AppendFormatted(value.Item1);
						defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_4<string>(115695724));
						defaultInterpolatedStringHandler.AppendFormatted(value.Item2);
						defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_5<string>(-1647720540));
						defaultInterpolatedStringHandler.AppendFormatted(value.Item3);
						defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_4<string>(115695724));
						defaultInterpolatedStringHandler.AppendFormatted(value.Item4);
						File.WriteAllText(restore, defaultInterpolatedStringHandler.ToStringAndClear());
					}
					catch
					{
					}
					_theirs = value;
					Write((T1: value.Item1, T2: value.Item2, Accel: 0, Speed: 10));
					while (true)
					{
						int num3 = 623542373;
						while (true)
						{
							switch ((num2 = (uint)(num3 ^ 0x58C2B05B)) % 7)
							{
							case 6u:
								defaultInterpolatedStringHandler2.AppendLiteral(_003CModule_003E.smethod_3<string>(-1856890068));
								num3 = 1156174574;
								continue;
							case 5u:
								TacMouseKeeper.Diag(defaultInterpolatedStringHandler2.ToStringAndClear());
								num3 = (int)((num2 * 1801299743) ^ 0x49F6FE24);
								continue;
							case 4u:
								defaultInterpolatedStringHandler2.AppendLiteral(_003CModule_003E.smethod_4<string>(-834714006));
								num3 = 1766469923;
								continue;
							case 3u:
								defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(53, 2);
								defaultInterpolatedStringHandler2.AppendLiteral(_003CModule_003E.smethod_3<string>(-1224540968));
								defaultInterpolatedStringHandler2.AppendFormatted(value.Item3);
								num3 = 528226468;
								continue;
							case 1u:
								defaultInterpolatedStringHandler2.AppendFormatted(value.Item4);
								num3 = (int)(num2 * 501775677) ^ -987822363;
								continue;
							default:
								return;
							case 0u:
								break;
							case 2u:
								return;
							}
							break;
						}
					}
				case 5u:
					return;
				case 6u:
					return;
				}
				break;
			}
		}
	}

	internal static void Leave(string why)
	{
		(int, int, int, int)? theirs = _theirs;
		(int, int, int, int) tuple = default;
		(int, int, int, int) valueOrDefault = default;
		while (true)
		{
			int num = -1837796202;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -356683297)) % 10)
				{
				case 9u:
				{
					int num7;
					int num8;
					if (tuple.Item3 != 0)
					{
						num7 = -591814719;
						num8 = -591814719;
					}
					else
					{
						num7 = -1760310339;
						num8 = -1760310339;
					}
					num = num7 ^ (int)(num2 * 1040038068);
					continue;
				}
				case 7u:
					num = ((int)num2 * -363139313) ^ 0x6C3B9BA5;
					continue;
				case 5u:
					_theirs = null;
					tuple = Read();
					num = -1033017072;
					continue;
				case 4u:
				{
					int num3;
					int num4;
					if (tuple.Item4 == 10)
					{
						num3 = -1766589248;
						num4 = -1766589248;
					}
					else
					{
						num3 = -1978679241;
						num4 = -1978679241;
					}
					num = num3 ^ ((int)num2 * -164157589);
					continue;
				}
				case 3u:
				{
					int num5;
					int num6;
					if (!theirs.HasValue)
					{
						num5 = -1550807005;
						num6 = -1550807005;
					}
					else
					{
						num5 = -1745353819;
						num6 = -1745353819;
					}
					num = num5 ^ ((int)num2 * -1441153274);
					continue;
				}
				case 2u:
					valueOrDefault = theirs.GetValueOrDefault();
					num = ((int)num2 * -1659832319) ^ 0x19C24A54;
					continue;
				case 1u:
					Write(valueOrDefault);
					num = ((int)num2 * -1874859507) ^ 0x3B1EE06C;
					continue;
				case 6u:
					break;
				default:
					try
					{
						File.Delete(Restore);
					}
					catch
					{
					}
					TacMouseKeeper.Diag(_003CModule_003E.smethod_4<string>(-1071234082) + why + _003CModule_003E.smethod_5<string>(-1834158998));
					return;
				case 8u:
					return;
				}
				break;
			}
		}
	}

	internal static void RestoreLeftover()
	{
		try
		{
			if (File.Exists(Restore))
			{
				goto IL_007f;
			}
			goto IL_015b;
			IL_007f:
			int[] array = (from s in File.ReadAllText(Restore).Split(',')
				select int.Parse(s.Trim())).ToArray();
			int num = -1083481197;
			goto IL_0121;
			IL_015b:
			num = -1262644163;
			goto IL_0121;
			IL_0121:
			(int, int, int, int) tuple = default;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -1727308680)) % 10)
				{
				case 9u:
					tuple = Read();
					num = (int)((num2 * 461355077) ^ 0x3A5970C9);
					continue;
				case 8u:
				{
					int num5;
					int num6;
					if (tuple.Item3 == 0)
					{
						num5 = -2110788794;
						num6 = -2110788794;
					}
					else
					{
						num5 = -1295932638;
						num6 = -1295932638;
					}
					num = num5 ^ ((int)num2 * -1570303148);
					continue;
				}
				case 7u:
				{
					int num7;
					int num8;
					if (array.Length != 4)
					{
						num7 = -817142941;
						num8 = -817142941;
					}
					else
					{
						num7 = -1863233658;
						num8 = -1863233658;
					}
					num = num7 ^ (int)(num2 * 1051450747);
					continue;
				}
				case 6u:
					break;
				case 4u:
				{
					int num3;
					int num4;
					if (tuple.Item4 == 10)
					{
						num3 = -867408056;
						num4 = -867408056;
					}
					else
					{
						num3 = -1245809030;
						num4 = -1245809030;
					}
					num = num3 ^ ((int)num2 * -759741464);
					continue;
				}
				case 2u:
					File.Delete(Restore);
					num = -1002808013;
					continue;
				case 0u:
					Write((T1: array[0], T2: array[1], Accel: array[2], Speed: array[3]));
					num = (int)(num2 * 720269550) ^ -1662162678;
					continue;
				default:
					return;
				case 5u:
					goto IL_015b;
				case 1u:
					return;
				case 3u:
					return;
				}
				break;
			}
			goto IL_007f;
		}
		catch
		{
		}
	}

	private static (int T1, int T2, int Accel, int Speed) Read()
	{
		Func<(int, int, int, int)> readForTests = ReadForTests;
		if (readForTests != null)
		{
			goto IL_001d;
		}
		goto IL_0047;
		IL_001d:
		int num = -1888486595;
		goto IL_0022;
		IL_0022:
		int value = default;
		int[] array = default;
		while (true)
		{
			uint num2;
			switch ((num2 = (uint)(num ^ -1538689427)) % 5)
			{
			case 3u:
				value = 10;
				num = ((int)num2 * -861027163) ^ 0x78A9BF3B;
				continue;
			case 0u:
				break;
			case 1u:
				goto IL_0047;
			case 2u:
				return readForTests();
			default:
				SystemParametersInfo(112, 0, ref value, 0);
				return (T1: array[0], T2: array[1], Accel: array[2], Speed: value);
			}
			break;
		}
		goto IL_001d;
		IL_0047:
		array = new int[3];
		SystemParametersInfo(3, 0, array, 0);
		num = -1680155866;
		goto IL_0022;
	}

	private static void Write((int T1, int T2, int Accel, int Speed) v)
	{
		Action<(int, int, int, int)> writeForTests = WriteForTests;
		if (writeForTests != null)
		{
			goto IL_0009;
		}
		goto IL_0049;
		IL_0009:
		int num = -1160418820;
		goto IL_0024;
		IL_0024:
		while (true)
		{
			uint num2;
			switch ((num2 = (uint)(num ^ -1131828925)) % 5)
			{
			case 4u:
				break;
			case 1u:
				writeForTests(v);
				num = (int)(num2 * 1503345228) ^ -240280817;
				continue;
			case 2u:
				goto IL_0049;
			default:
				SystemParametersInfo(113, 0, Math.Clamp(v.Speed, 1, 20), 0);
				return;
			case 3u:
				return;
			}
			break;
		}
		goto IL_0009;
		IL_0049:
		SystemParametersInfo(4, 0, new int[3] { v.T1, v.T2, v.Accel }, 0);
		num = -1269769118;
		goto IL_0024;
	}

	internal static void ResetForTests(bool cursorCamera = false)
	{
		_theirs = null;
		_cursorCamera = cursorCamera;
	}

	[DllImport("user32.dll")]
	private static extern nuint SetTimer(nint hwnd, nuint id, uint ms, TimerProc proc);

	[DllImport("user32.dll", SetLastError = true)]
	private static extern bool SystemParametersInfo(int action, int param, int[] value, int winIni);

	[DllImport("user32.dll", SetLastError = true)]
	private static extern bool SystemParametersInfo(int action, int param, ref int value, int winIni);

	[DllImport("user32.dll", SetLastError = true)]
	private static extern bool SystemParametersInfo(int action, int param, nint value, int winIni);
}
