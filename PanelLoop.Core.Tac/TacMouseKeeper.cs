using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;

namespace PanelLoop.Core.Tac;

internal static class TacMouseKeeper
{
	private delegate nint HookProc(int code, nint wParam, nint lParam);

	private delegate void TimerProc(nint hwnd, uint msg, nuint id, uint time);

	private delegate void WinEventProc(nint hook, uint evt, nint hwnd, int idObject, int idChild, uint thread, uint time);

	private struct Point
	{
		public int X;

		public int Y;
	}

	private struct Rect
	{
		public int Left;

		public int Top;

		public int Right;

		public int Bottom;
	}

	private delegate bool EnumWindowsProc(nint hwnd, nint lParam);

	private struct MouseInput
	{
		public int Dx;

		public int Dy;

		public uint Data;

		public uint Flags;

		public uint Time;

		public nint Extra;
	}

	private struct KeybdInput
	{
		public ushort Vk;

		public ushort Scan;

		public uint Flags;

		public uint Time;

		public nint Extra;
	}

	[StructLayout(LayoutKind.Explicit)]
	private struct InputUnion
	{
		[FieldOffset(0)]
		public MouseInput Mi;

		[FieldOffset(0)]
		public KeybdInput Ki;
	}

	private struct Input
	{
		public uint Type;

		public InputUnion U;
	}

	private const int WhKeyboardLl = 13;

	private const int WhMouseLl = 14;

	private const int WmKeyDown = 256;

	private const int WmKeyUp = 257;

	private const int WmSysKeyDown = 260;

	private const int WmSysKeyUp = 261;

	private const uint LlkhfInjected = 16u;

	private const uint LlmhfInjected = 1u;

	private const uint KeyeventfKeyUp = 2u;

	private const uint InputKeyboard = 1u;

	private const uint EventSystemForeground = 3u;

	private const uint WineventOutOfContext = 0u;

	private const uint GaRoot = 2u;

	private const ushort VkControl = 17;

	private const uint VkF9 = 120u;

	private const int CtrlSettleMs = 500;

	private const int CtrlWithinMs = 700;

	private const int ClickWithinMs = 900;

	private const int SwitchWithinMs = 1500;

	private const int TrailMs = 30;

	private static HookProc? _keys;

	private static HookProc? _mouse;

	private static TimerProc? _onCtrlSettle;

	private static TimerProc? _onRestore;

	private static TimerProc? _onTrail;

	private static TimerProc? _onHousekeeping;

	private static WinEventProc? _onForeground;

	private static nint _keyHook;

	private static nint _mouseHook;

	private static nint _fgHook;

	private static nuint _trailTimer;

	private static Mutex? _mutex;

	private static bool _owner;

	private static bool _free;

	private static bool _left;

	private static bool _logged;

	private static long _ctrl = -4611686018427387904L;

	private static long _clickOnTac;

	private static long _switch;

	private static long _clickToTac;

	private static long _injected;

	private static long _lastLock;

	private static long _leftAt;

	private static uint _tacPid;

	private static Point _restoreTo;

	private static readonly (long T, Point P)[] Trail;

	private static int _trailNext;

	private static int _guardTick;

	private const int ReleaseGapMs = 400;

	private const int MaxBounces = 2;

	private const int EpisodeQuietMs = 30000;

	private static long _lastRelease;

	private static int _releaseStep;

	private static nint _bounceBackTo;

	private static TimerProc? _onBounceBack;

	private static bool _releasedLogged;

	private static long _bouncedAt;

	private static nint _tacWindow;

	private static long _tacWindowAt;

	private static bool _ctrlWhileHeld;

	private static long _tacCheckedAt;

	private static bool _tacRunning;

	private static readonly Dictionary<uint, string> Names;

	private static int _diag;

	internal static bool InGame => !_free;

	internal static void Install()
	{
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(38, 2);
		while (true)
		{
			int num = -1982343798;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -25377767)) % 18)
				{
				case 16u:
					SetTimer(IntPtr.Zero, UIntPtr.Zero, 2000u, _onHousekeeping);
					TacKnockAssist.Install();
					num = (int)((num2 * 1052249969) ^ 0xD6EB876);
					continue;
				case 15u:
					SetThreadDpiAwarenessContext(new IntPtr(-4));
					num = -760734272;
					continue;
				case 14u:
					_onRestore = (nint _, uint _, nuint id, uint _) =>
					{
						KillTimer(IntPtr.Zero, id);
						SetCursorPos(_restoreTo.X, _restoreTo.Y);
					};
					_onTrail = (nint _, uint _, nuint _, uint _) =>
					{
						Sample();
						while (true)
						{
							int num5 = 1488960566;
							while (true)
							{
								uint num6;
								switch ((num6 = (uint)(num5 ^ 0x72980263)) % 4)
								{
								case 3u:
									Guard();
									num5 = ((int)num6 * -1841980187) ^ -1912269532;
									continue;
								case 1u:
								{
									int num7;
									int num8;
									if (++_guardTick % 3 == 0)
									{
										num7 = 349815328;
										num8 = 349815328;
									}
									else
									{
										num7 = 662546211;
										num8 = 662546211;
									}
									num5 = num7 ^ (int)(num6 * 1115942164);
									continue;
								}
								default:
									return;
								case 2u:
									break;
								case 0u:
									return;
								}
								break;
							}
						}
					};
					_onHousekeeping = (nint _, uint _, nuint _, uint _) =>
					{
						if (_free)
						{
							while (true)
							{
								int num5 = -1395827817;
								while (true)
								{
									uint num6;
									switch ((num6 = (uint)(num5 ^ -1310523210)) % 4)
									{
									case 2u:
										SetFree(free: false, _003CModule_003E.smethod_6<string>(649416500));
										num5 = -503817543;
										continue;
									case 1u:
									{
										int num7;
										int num8;
										if (!TacRunning())
										{
											num7 = 783661672;
											num8 = 783661672;
										}
										else
										{
											num7 = 1290781989;
											num8 = 1290781989;
										}
										num5 = num7 ^ (int)(num6 * 20490268);
										continue;
									}
									default:
										return;
									case 0u:
										break;
									case 3u:
										return;
									}
									break;
								}
							}
						}
					};
					num = -1048509088;
					continue;
				case 13u:
					TacHorseAssist.Install();
					TacLobbyGate.Install();
					num = ((int)num2 * -2097840062) ^ 0x3A03C5F8;
					continue;
				case 12u:
				{
					int num3;
					int num4;
					if (Environment.IsPrivilegedProcess)
					{
						num3 = -2066276470;
						num4 = -2066276470;
					}
					else
					{
						num3 = -1676852190;
						num4 = -1676852190;
					}
					num = num3 ^ (int)(num2 * 1489928131);
					continue;
				}
				case 11u:
					defaultInterpolatedStringHandler.AppendFormatted(TacCameraTuning.AutoCapture);
					Diag(defaultInterpolatedStringHandler.ToStringAndClear());
					num = ((int)num2 * -1504646349) ^ 0xE5961A0;
					continue;
				case 10u:
					TacSmoothAim.Install();
					num = (int)(num2 * 1972518004) ^ -1042361733;
					continue;
				case 9u:
					HookKeys();
					num = ((int)num2 * -935504485) ^ 0x288689F1;
					continue;
				case 8u:
					_onCtrlSettle = (nint _, uint _, nuint id, uint _) =>
					{
						KillTimer(IntPtr.Zero, id);
						while (true)
						{
							int num5 = -621797021;
							while (true)
							{
								uint num6;
								switch ((num6 = (uint)(num5 ^ -800670099)) % 3)
								{
								case 2u:
									goto IL_000e;
								default:
									return;
								case 0u:
									break;
								case 1u:
									return;
								}
								break;
								IL_000e:
								CtrlSettled();
								num5 = (int)(num6 * 392990345) ^ -1026987574;
							}
						}
					};
					num = -194730575;
					continue;
				case 7u:
					_fgHook = SetWinEventHook(3u, 3u, IntPtr.Zero, _onForeground, 0u, 0u, 0u);
					num = (int)(num2 * 235822003) ^ -1201142308;
					continue;
				case 6u:
					_mouse = OnMouse;
					_onForeground = OnForeground;
					num = -314152751;
					continue;
				case 5u:
					TacMouseAccel.Install();
					num = (int)(num2 * 2120530310) ^ -987297327;
					continue;
				case 3u:
					_keys = OnKey;
					num = -1908303223;
					continue;
				case 2u:
					_mutex = new Mutex(initiallyOwned: false, _003CModule_003E.smethod_3<string>(-2094809956));
					num = -319765827;
					continue;
				case 1u:
					defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_4<string>(902079422));
					defaultInterpolatedStringHandler.AppendFormatted(Environment.IsPrivilegedProcess);
					defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_5<string>(1824574774));
					num = -1874307128;
					continue;
				case 4u:
					break;
				default:
					TacCameraFix.Install();
					return;
				case 17u:
					return;
				}
				break;
			}
		}
	}

	private static void HookKeys()
	{
		if (_keyHook != IntPtr.Zero)
		{
			goto IL_0060;
		}
		goto IL_00a4;
		IL_0060:
		int num = -2070473191;
		goto IL_007f;
		IL_007f:
		while (true)
		{
			uint num2;
			switch ((num2 = (uint)(num ^ -409954466)) % 5)
			{
			case 3u:
				Diag(_003CModule_003E.smethod_6<string>(43257387) + ((_keyHook == IntPtr.Zero) ? (_003CModule_003E.smethod_6<string>(580756797) + Marshal.GetLastWin32Error()) : _003CModule_003E.smethod_2<string>(844810988)));
				num = -1412109040;
				continue;
			case 2u:
				break;
			case 1u:
				UnhookWindowsHookEx(_keyHook);
				num = ((int)num2 * -27716128) ^ 0x17431EE4;
				continue;
			default:
				return;
			case 0u:
				goto IL_00a4;
			case 4u:
				return;
			}
			break;
		}
		goto IL_0060;
		IL_00a4:
		_keyHook = SetWindowsHookEx(13, _keys, GetModuleHandle(null), 0u);
		num = -1142882933;
		goto IL_007f;
	}

	private static bool Active()
	{
		if (_keys != null)
		{
			while (true)
			{
				int num = -1720753768;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -1471362295)) % 4)
					{
					case 1u:
					{
						int num3;
						int num4;
						if (!TacCameraTuning.AutoCapture)
						{
							num3 = 233771025;
							num4 = 233771025;
						}
						else
						{
							num3 = 651560100;
							num4 = 651560100;
						}
						num = num3 ^ ((int)num2 * -1211749714);
						continue;
					}
					case 0u:
						break;
					case 3u:
						return Owner();
					default:
						goto end_IL_0050;
					}
					break;
				}
				continue;
				end_IL_0050:
				break;
			}
		}
		return false;
	}

	internal static void OnNotice(uint tacPid)
	{
		if (_keys == null)
		{
			goto IL_00af;
		}
		goto IL_026f;
		IL_00af:
		int num = -1791609318;
		goto IL_01ea;
		IL_01ea:
		long tickCount = default;
		string text = default;
		bool flag = default;
		while (true)
		{
			uint num2;
			switch ((num2 = (uint)(num ^ -1509217304)) % 25)
			{
			case 24u:
				_lastLock = tickCount;
				num = ((int)num2 * -193246158) ^ -1598036712;
				continue;
			case 23u:
				break;
			case 22u:
				goto IL_006b;
			case 21u:
				goto IL_0090;
			case 19u:
				goto end_IL_01ea;
			case 18u:
				SetFree(free: false, _003CModule_003E.smethod_2<string>(323188296));
				num = -1034055164;
				continue;
			case 14u:
			{
				int num5;
				int num6;
				if (tickCount - _clickOnTac < 900L)
				{
					num5 = 593428951;
					num6 = 593428951;
				}
				else
				{
					num5 = 158292608;
					num6 = 158292608;
				}
				num = num5 ^ ((int)num2 * -851335530);
				continue;
			}
			case 13u:
				ReleaseBehind(tickCount);
				num = ((int)num2 * -1571393518) ^ -359983749;
				continue;
			case 11u:
			{
				int num3;
				int num4;
				if (!Active())
				{
					num3 = -1729478269;
					num4 = -1729478269;
				}
				else
				{
					num3 = -1914298991;
					num4 = -1914298991;
				}
				num = num3 ^ (int)(num2 * 1838746068);
				continue;
			}
			case 10u:
				goto IL_014c;
			case 9u:
				Diag(_003CModule_003E.smethod_5<string>(-1624536699) + text + _003CModule_003E.smethod_3<string>(1699284644));
				num = -1905091425;
				continue;
			case 8u:
				goto IL_019d;
			case 7u:
				_tacPid = tacPid;
				num = ((int)num2 * -1345819580) ^ 0x20A044BB;
				continue;
			case 2u:
				GiveBack(tickCount);
				num = -1551073413;
				continue;
			case 1u:
				tickCount = Environment.TickCount64;
				num = -1175197082;
				continue;
			default:
				return;
			case 5u:
				goto IL_026f;
			case 0u:
				return;
			case 3u:
				return;
			case 4u:
				return;
			case 6u:
				SetFree(free: false, _003CModule_003E.smethod_5<string>(-972002096));
				return;
			case 12u:
				return;
			case 15u:
				SetFree(free: false, _003CModule_003E.smethod_4<string>(1203114143));
				HookKeys();
				return;
			case 16u:
				return;
			case 17u:
				return;
			case 20u:
				return;
			}
			text = ForegroundName();
			int num7;
			if (tickCount - _injected >= 700L)
			{
				num = -1033902055;
				num7 = -1033902055;
			}
			else
			{
				num = -620259098;
				num7 = -620259098;
			}
			continue;
			IL_019d:
			int num8;
			if (_free)
			{
				num = -1712251941;
				num8 = -1712251941;
			}
			else
			{
				num = -590536049;
				num8 = -590536049;
			}
			continue;
			IL_0090:
			int num9;
			if (flag)
			{
				num = -1189608293;
				num9 = -1189608293;
			}
			else
			{
				num = -203352165;
				num9 = -203352165;
			}
			continue;
			IL_006b:
			int num10;
			if (flag = TacInFront())
			{
				num = -1438347324;
				num10 = -1438347324;
			}
			else
			{
				num = -819600568;
				num10 = -819600568;
			}
			continue;
			IL_014c:
			int num11;
			if (tickCount - _ctrl < 700L)
			{
				num = -1450400119;
				num11 = -1450400119;
			}
			else
			{
				num = -1180906513;
				num11 = -1180906513;
			}
			continue;
			end_IL_01ea:
			break;
		}
		goto IL_00af;
		IL_026f:
		int num12;
		if (tacPid == _tacPid)
		{
			num = -1157041853;
			num12 = -1157041853;
		}
		else
		{
			num = -1105786174;
			num12 = -1105786174;
		}
		goto IL_01ea;
	}

	private static void Guard()
	{
		long tickCount = Environment.TickCount64;
		bool flag = default;
		while (true)
		{
			int num = -719831776;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -970060215)) % 17)
				{
				case 16u:
				{
					int num8;
					int num9;
					if (!Active())
					{
						num8 = -874865664;
						num9 = -874865664;
					}
					else
					{
						num8 = -401067020;
						num9 = -401067020;
					}
					num = num8 ^ (int)(num2 * 917887215);
					continue;
				}
				case 15u:
				{
					int num6;
					int num7;
					if (!TacInFront())
					{
						num6 = -2023784072;
						num7 = -2023784072;
					}
					else
					{
						num6 = -846940389;
						num7 = -846940389;
					}
					num = num6 ^ ((int)num2 * -238464326);
					continue;
				}
				case 14u:
				{
					int num13;
					if (TacInFront())
					{
						num = -297850500;
						num13 = -297850500;
					}
					else
					{
						num = -1839033677;
						num13 = -1839033677;
					}
					continue;
				}
				case 12u:
				{
					int num5;
					if (tickCount - _lastRelease < ((_releaseStep <= 2) ? 400 : 0))
					{
						num = -1857941965;
						num5 = -1857941965;
					}
					else
					{
						num = -1502687494;
						num5 = -1502687494;
					}
					continue;
				}
				case 10u:
				{
					int num11;
					int num12;
					if (!_free)
					{
						num11 = 151820278;
						num12 = 151820278;
					}
					else
					{
						num11 = 613975759;
						num12 = 613975759;
					}
					num = num11 ^ ((int)num2 * -206182221);
					continue;
				}
				case 9u:
				{
					int num14;
					int num15;
					if (tickCount - _lastRelease > 30000L)
					{
						num14 = -1781849996;
						num15 = -1781849996;
					}
					else
					{
						num14 = -863948642;
						num15 = -863948642;
					}
					num = num14 ^ (int)(num2 * 1665827879);
					continue;
				}
				case 8u:
					flag = tickCount - _bouncedAt < 800L;
					num = (int)(num2 * 1110062424) ^ -930834021;
					continue;
				case 6u:
					_releaseStep = 0;
					num = (int)(num2 * 254168617) ^ -85725557;
					continue;
				case 5u:
				{
					int num10;
					if (!FencedToTac())
					{
						num = -1697744275;
						num10 = -1697744275;
					}
					else
					{
						num = -1012535243;
						num10 = -1012535243;
					}
					continue;
				}
				case 4u:
					ReleaseBehind(tickCount);
					num = -1704151489;
					continue;
				case 0u:
				{
					int num3;
					int num4;
					if (!flag)
					{
						num3 = -1894430200;
						num4 = -1894430200;
					}
					else
					{
						num3 = -258940230;
						num4 = -258940230;
					}
					num = num3 ^ ((int)num2 * -781882436);
					continue;
				}
				default:
					return;
				case 7u:
					break;
				case 1u:
					return;
				case 2u:
					_releaseStep = 0;
					return;
				case 3u:
					return;
				case 11u:
					return;
				case 13u:
					return;
				}
				break;
			}
		}
	}

	private static void ReleaseBehind(long now)
	{
		_lastRelease = now;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = default;
		bool flag = default;
		while (true)
		{
			int num = -713024751;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -943207332)) % 20)
				{
				case 19u:
				{
					int num5;
					int num6;
					if (FencedToTac())
					{
						num5 = -1361358263;
						num6 = -1361358263;
					}
					else
					{
						num5 = -225155645;
						num6 = -225155645;
					}
					num = num5 ^ ((int)num2 * -2085323410);
					continue;
				}
				case 18u:
				{
					int num10;
					if (_releaseStep++ == 0)
					{
						num = -23415831;
						num10 = -23415831;
					}
					else
					{
						num = -821247398;
						num10 = -821247398;
					}
					continue;
				}
				case 17u:
				{
					int num7;
					int num8;
					if (_releasedLogged)
					{
						num7 = 1574130125;
						num8 = 1574130125;
					}
					else
					{
						num7 = 1555963873;
						num8 = 1555963873;
					}
					num = num7 ^ (int)(num2 * 100107965);
					continue;
				}
				case 16u:
					defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_5<string>(1068194857));
					defaultInterpolatedStringHandler.AppendFormatted(ForegroundName());
					defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_4<string>(1526265954));
					num = -1527621069;
					continue;
				case 15u:
					Diag(_003CModule_003E.smethod_3<string>(-1731725468) + ForegroundName() + _003CModule_003E.smethod_2<string>(1466631700));
					num = -991823561;
					continue;
				case 13u:
					flag = FencedToTac();
					ClipCursor(IntPtr.Zero);
					num = ((int)num2 * -605399646) ^ 0x16C38CFE;
					continue;
				case 12u:
					_releasedLogged = true;
					num = ((int)num2 * -71297969) ^ 0x79DF3144;
					continue;
				case 9u:
				{
					int num9;
					if (_releaseStep++ == 3)
					{
						num = -288520898;
						num9 = -288520898;
					}
					else
					{
						num = -601282254;
						num9 = -601282254;
					}
					continue;
				}
				case 8u:
					TacLog.Write(_003CModule_003E.smethod_3<string>(165321832));
					num = -1183286608;
					continue;
				case 7u:
					ClipCursor(IntPtr.Zero);
					num = ((int)num2 * -1958622945) ^ -515760696;
					continue;
				case 6u:
					_injected = now;
					num = -1052631137;
					continue;
				case 5u:
					defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_2<string>(-1426023802));
					defaultInterpolatedStringHandler.AppendFormatted(flag ? _003CModule_003E.smethod_3<string>(-31892774) : _003CModule_003E.smethod_6<string>(2012247603));
					num = -1123299428;
					continue;
				case 4u:
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(35, 2);
					num = (int)(num2 * 123044035) ^ -2113559275;
					continue;
				case 3u:
					Diag(defaultInterpolatedStringHandler.ToStringAndClear());
					num = (int)(num2 * 2057914017) ^ -731719086;
					continue;
				case 2u:
					Diag(_003CModule_003E.smethod_6<string>(1932047298));
					num = -601282254;
					continue;
				case 1u:
				{
					int num3;
					int num4;
					if (_releaseStep <= 2)
					{
						num3 = 985058805;
						num4 = 985058805;
					}
					else
					{
						num3 = 108536284;
						num4 = 108536284;
					}
					num = num3 ^ ((int)num2 * -729501633);
					continue;
				}
				case 10u:
					break;
				case 0u:
					return;
				default:
					Bounce();
					return;
				case 14u:
					return;
				}
				break;
			}
		}
	}

	private static void Bounce()
	{
		nint foregroundWindow = GetForegroundWindow();
		nint num = TacMainWindow();
		while (true)
		{
			int num2 = 1672143805;
			while (true)
			{
				uint num3;
				switch ((num3 = (uint)(num2 ^ 0x6C0EC381)) % 11)
				{
				case 10u:
				{
					uint currentThreadId = GetCurrentThreadId();
					uint windowThreadProcessId = GetWindowThreadProcessId(foregroundWindow, out var _);
					AttachThreadInput(currentThreadId, windowThreadProcessId, on: true);
					SetForegroundWindow(num);
					AttachThreadInput(currentThreadId, windowThreadProcessId, on: false);
					num2 = (int)((num3 * 327756621) ^ 0x2AA23599);
					continue;
				}
				case 7u:
					_onBounceBack = (nint _, uint _, nuint id, uint _) =>
					{
						KillTimer(IntPtr.Zero, id);
						uint windowThreadProcessId2 = default;
						while (true)
						{
							int num10 = -2060743779;
							while (true)
							{
								uint num11;
								switch ((num11 = (uint)(num10 ^ -1956443454)) % 3)
								{
								case 1u:
									goto IL_000e;
								case 0u:
									break;
								default:
								{
									uint currentThreadId2 = GetCurrentThreadId();
									AttachThreadInput(currentThreadId2, windowThreadProcessId2, on: true);
									SetForegroundWindow(_bounceBackTo);
									AttachThreadInput(currentThreadId2, windowThreadProcessId2, on: false);
									Diag(_003CModule_003E.smethod_2<string>(-267684839) + ForegroundName() + _003CModule_003E.smethod_4<string>(1838359220));
									return;
								}
								}
								break;
								IL_000e:
								windowThreadProcessId2 = GetWindowThreadProcessId(GetForegroundWindow(), out var _);
								num10 = (int)((num11 * 174868216) ^ 0x4B1667EA);
							}
						}
					};
					num2 = 1182981582;
					continue;
				case 6u:
				{
					int num6;
					int num7;
					if (num != IntPtr.Zero)
					{
						num6 = 823009811;
						num7 = 823009811;
					}
					else
					{
						num6 = 811512708;
						num7 = 811512708;
					}
					num2 = num6 ^ (int)(num3 * 833704616);
					continue;
				}
				case 5u:
					_bounceBackTo = foregroundWindow;
					num2 = ((int)num3 * -180604952) ^ 0x1BB17B53;
					continue;
				case 4u:
				{
					int num8;
					int num9;
					if (_onBounceBack == null)
					{
						num8 = -117358074;
						num9 = -117358074;
					}
					else
					{
						num8 = -1367459222;
						num9 = -1367459222;
					}
					num2 = num8 ^ ((int)num3 * -1497437926);
					continue;
				}
				case 3u:
					_bouncedAt = Environment.TickCount64;
					num2 = 1104489688;
					continue;
				case 2u:
				{
					int num4;
					int num5;
					if (foregroundWindow == IntPtr.Zero)
					{
						num4 = 449181692;
						num5 = 449181692;
					}
					else
					{
						num4 = 362625576;
						num5 = 362625576;
					}
					num2 = num4 ^ ((int)num3 * -1279785988);
					continue;
				}
				case 0u:
					SetTimer(IntPtr.Zero, UIntPtr.Zero, 120u, _onBounceBack);
					num2 = 1633857628;
					continue;
				default:
					return;
				case 9u:
					break;
				case 1u:
					return;
				case 8u:
					return;
				}
				break;
			}
		}
	}

	internal static bool FencedToTac()
	{
		if (GetClipCursor(out var rect))
		{
			Rect rect2 = default;
			nint num3 = default;
			while (true)
			{
				int num = 1346983763;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ 0x78C8C3AE)) % 11)
					{
					case 10u:
					{
						int num14;
						int num15;
						if (rect.Left >= rect2.Left - 2)
						{
							num14 = -598911100;
							num15 = -598911100;
						}
						else
						{
							num14 = -827348919;
							num15 = -827348919;
						}
						num = num14 ^ ((int)num2 * -1051793278);
						continue;
					}
					case 9u:
					{
						int num6;
						int num7;
						if (rect.Right <= rect2.Right + 2)
						{
							num6 = 413634075;
							num7 = 413634075;
						}
						else
						{
							num6 = 1697972107;
							num7 = 1697972107;
						}
						num = num6 ^ (int)(num2 * 206223878);
						continue;
					}
					case 7u:
					{
						int num10;
						int num11;
						if (num3 != IntPtr.Zero)
						{
							num10 = 2027061433;
							num11 = 2027061433;
						}
						else
						{
							num10 = 1443205477;
							num11 = 1443205477;
						}
						num = num10 ^ (int)(num2 * 1857212524);
						continue;
					}
					case 5u:
					{
						int num8;
						int num9;
						if (GetWindowRect(num3, out rect2))
						{
							num8 = 309932944;
							num9 = 309932944;
						}
						else
						{
							num8 = 220662911;
							num9 = 220662911;
						}
						num = num8 ^ (int)(num2 * 262303378);
						continue;
					}
					case 2u:
					{
						int num12;
						int num13;
						if (rect.Top >= rect2.Top - 2)
						{
							num12 = -497549271;
							num13 = -497549271;
						}
						else
						{
							num12 = -444199027;
							num13 = -444199027;
						}
						num = num12 ^ ((int)num2 * -3580094);
						continue;
					}
					case 1u:
					{
						int num4;
						int num5;
						if (rect.Right - rect.Left >= GetSystemMetrics(78) - 2)
						{
							num4 = -1038366178;
							num5 = -1038366178;
						}
						else
						{
							num4 = -79691285;
							num5 = -79691285;
						}
						num = num4 ^ (int)(num2 * 1258796092);
						continue;
					}
					case 0u:
						num3 = TacMainWindow();
						num = 1357544507;
						continue;
					case 4u:
						break;
					default:
						return false;
					case 6u:
						return rect.Bottom <= rect2.Bottom + 2;
					case 8u:
						goto end_IL_0183;
					}
					break;
				}
				continue;
				end_IL_0183:
				break;
			}
		}
		return false;
	}

	internal static nint TacMainWindow()
	{
		long bestArea;
		nint best = default;
		long tickCount = default;
		while (true)
		{
			int num = 152252940;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x1E797861)) % 7)
				{
				case 6u:
					bestArea = 0L;
					EnumWindows((nint h, nint _) =>
					{
						if (!IsWindowVisible(h))
						{
							goto IL_002d;
						}
						goto IL_00ff;
						IL_002d:
						int num7 = 2078223882;
						goto IL_00c9;
						IL_00c9:
						long num13 = default;
						uint pid = default;
						Rect rect = default;
						while (true)
						{
							uint num8;
							switch ((num8 = (uint)(num7 ^ 0x7604C7EB)) % 9)
							{
							case 7u:
								bestArea = num13;
								best = h;
								num7 = ((int)num8 * -2028489797) ^ 0x12CF9F76;
								continue;
							case 6u:
								break;
							case 4u:
							{
								int num11;
								int num12;
								if (IsTac(pid))
								{
									num11 = 1942671914;
									num12 = 1942671914;
								}
								else
								{
									num11 = 382159349;
									num12 = 382159349;
								}
								num7 = num11 ^ ((int)num8 * -714863460);
								continue;
							}
							case 1u:
							{
								int num9;
								int num10;
								if (!GetWindowRect(h, out rect))
								{
									num9 = 1111099034;
									num10 = 1111099034;
								}
								else
								{
									num9 = 1840068755;
									num10 = 1840068755;
								}
								num7 = num9 ^ ((int)num8 * -1897129745);
								continue;
							}
							case 0u:
								goto IL_008b;
							case 2u:
								goto IL_00ff;
							case 3u:
								return true;
							default:
								return true;
							case 8u:
								return true;
							}
							break;
							IL_008b:
							num13 = (long)(rect.Right - rect.Left) * (long)(rect.Bottom - rect.Top);
							int num14;
							if (num13 > bestArea)
							{
								num7 = 1923657478;
								num14 = 1923657478;
							}
							else
							{
								num7 = 1297531753;
								num14 = 1297531753;
							}
						}
						goto IL_002d;
						IL_00ff:
						GetWindowThreadProcessId(h, out pid);
						num7 = 28693940;
						goto IL_00c9;
					}, IntPtr.Zero);
					num = ((int)num2 * -1710053669) ^ -163428341;
					continue;
				case 3u:
				{
					tickCount = Environment.TickCount64;
					int num5;
					int num6;
					if (tickCount - _tacWindowAt >= 2000L)
					{
						num5 = 1621009354;
						num6 = 1621009354;
					}
					else
					{
						num5 = 294579529;
						num6 = 294579529;
					}
					num = num5 ^ ((int)num2 * -1933370070);
					continue;
				}
				case 1u:
				{
					int num3;
					int num4;
					if (IsWindow(_tacWindow))
					{
						num3 = -1017889449;
						num4 = -1017889449;
					}
					else
					{
						num3 = -1490856230;
						num4 = -1490856230;
					}
					num = num3 ^ (int)(num2 * 881299077);
					continue;
				}
				case 0u:
					_tacWindowAt = tickCount;
					best = IntPtr.Zero;
					num = 243725763;
					continue;
				case 4u:
					break;
				case 2u:
					return _tacWindow;
				default:
					return _tacWindow = best;
				}
				break;
			}
		}
	}

	private static void OnForeground(nint hook, uint evt, nint hwnd, int idObject, int idChild, uint thread, uint time)
	{
		if (hwnd == IntPtr.Zero)
		{
			goto IL_0035;
		}
		goto IL_0283;
		IL_0035:
		int num = -1253738866;
		goto IL_0215;
		IL_0215:
		uint pid = default;
		long tickCount = default;
		bool flag = default;
		while (true)
		{
			uint num2;
			int num7;
			switch ((num2 = (uint)(num ^ -99311266)) % 23)
			{
			case 21u:
				TacKnockAssist.OnForeground(IsTac(pid));
				TacHorseAssist.OnForeground(IsTac(pid));
				num = (int)(num2 * 1325194691) ^ -1213458421;
				continue;
			case 20u:
				break;
			case 19u:
				goto IL_003f;
			case 18u:
				tickCount = Environment.TickCount64;
				num = (int)(num2 * 1679248597) ^ -2072895489;
				continue;
			case 17u:
				if (tickCount - _switch >= 1500L)
				{
					num = (int)((num2 * 1941101059) ^ 0x6F8903E9);
					continue;
				}
				num7 = 1;
				goto IL_009f;
			case 16u:
				num7 = ((tickCount - _clickToTac < 1500L) ? 1 : 0);
				goto IL_009f;
			case 15u:
			{
				int num5;
				int num6;
				if (!Active())
				{
					num5 = -1264152254;
					num6 = -1264152254;
				}
				else
				{
					num5 = -1833424025;
					num6 = -1833424025;
				}
				num = num5 ^ ((int)num2 * -1872974194);
				continue;
			}
			case 14u:
			{
				int num8;
				int num9;
				if (_switch > _leftAt)
				{
					num8 = -56923146;
					num9 = -56923146;
				}
				else
				{
					num8 = -1551078941;
					num9 = -1551078941;
				}
				num = num8 ^ ((int)num2 * -819116515);
				continue;
			}
			case 11u:
				goto IL_0119;
			case 10u:
				goto IL_013c;
			case 8u:
				goto IL_0160;
			case 7u:
				Diag(_003CModule_003E.smethod_6<string>(-1504124490));
				num = -1331170875;
				continue;
			case 6u:
				if (_clickToTac > _leftAt)
				{
					num = -839392077;
					continue;
				}
				num7 = 0;
				goto IL_009f;
			case 5u:
				goto IL_01c6;
			case 4u:
			{
				int num3;
				int num4;
				if (tickCount - _bouncedAt > 800L)
				{
					num3 = -307381305;
					num4 = -307381305;
				}
				else
				{
					num3 = -842264337;
					num4 = -842264337;
				}
				num = num3 ^ ((int)num2 * -1008186375);
				continue;
			}
			case 3u:
				SetFree(free: false, _003CModule_003E.smethod_2<string>(400580525));
				num = -1898457388;
				continue;
			case 9u:
				goto IL_0283;
			case 0u:
				return;
			case 1u:
				return;
			case 2u:
				return;
			case 12u:
				return;
			case 13u:
				return;
			default:
				{
					_leftAt = Environment.TickCount64;
					_left = true;
					SetFree(free: true, _003CModule_003E.smethod_2<string>(-421497819) + NameOf(pid));
					return;
				}
				IL_009f:
				flag = (byte)num7 != 0;
				num = -335861436;
				continue;
			}
			break;
			IL_01c6:
			int num10 = (_left ? 1 : 0);
			goto IL_017a;
			IL_0160:
			if (_free)
			{
				num = (int)((num2 * 1004321277) ^ 0x4A37A624);
				continue;
			}
			num10 = 0;
			goto IL_017a;
			IL_003f:
			int num11;
			if (!TacRunning())
			{
				num = -1800138686;
				num11 = -1800138686;
			}
			else
			{
				num = -1760551252;
				num11 = -1760551252;
			}
			continue;
			IL_013c:
			int num12;
			if (IsTac(pid))
			{
				num = -659317854;
				num12 = -659317854;
			}
			else
			{
				num = -1276503757;
				num12 = -1276503757;
			}
			continue;
			IL_017a:
			int num13;
			if (((uint)num10 & (flag ? 1u : 0u)) != 0)
			{
				num = -321509627;
				num13 = -321509627;
			}
			else
			{
				num = -104511636;
				num13 = -104511636;
			}
			continue;
			IL_0119:
			int num14;
			if (!_free)
			{
				num = -1331170875;
				num14 = -1331170875;
			}
			else
			{
				num = -941001359;
				num14 = -941001359;
			}
		}
		goto IL_0035;
		IL_0283:
		GetWindowThreadProcessId(hwnd, out pid);
		num = -1140838969;
		goto IL_0215;
	}

	private static void CtrlSettled()
	{
		if (!Active())
		{
			return;
		}
		while (true)
		{
			int num = -824524789;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -659758863)) % 7)
				{
				case 6u:
				{
					int num6;
					int num7;
					if (TacInFront())
					{
						num6 = 1067532211;
						num7 = 1067532211;
					}
					else
					{
						num6 = 766003925;
						num7 = 766003925;
					}
					num = num6 ^ ((int)num2 * -1340330288);
					continue;
				}
				case 5u:
				{
					int num5;
					if (_ctrlWhileHeld)
					{
						num = -515778069;
						num5 = -515778069;
					}
					else
					{
						num = -446076072;
						num5 = -446076072;
					}
					continue;
				}
				case 2u:
				{
					int num3;
					int num4;
					if (_lastLock < _ctrl)
					{
						num3 = 187966067;
						num4 = 187966067;
					}
					else
					{
						num3 = 914429547;
						num4 = 914429547;
					}
					num = num3 ^ (int)(num2 * 1020709375);
					continue;
				}
				case 3u:
					break;
				case 1u:
					SetFree(free: true, _003CModule_003E.smethod_2<string>(323188296));
					return;
				default:
					Diag(_003CModule_003E.smethod_3<string>(494012842));
					return;
				case 0u:
					return;
				}
				break;
			}
		}
	}

	private static void GiveBack(long now)
	{
		Point restoreTo = PositionBefore(now - 120L);
		while (true)
		{
			int num = -1161218217;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -2041385284)) % 9)
				{
				case 8u:
					_logged = true;
					num = ((int)num2 * -1141815573) ^ 0x611555EC;
					continue;
				case 7u:
					_injected = now;
					num = (int)((num2 * 385944189) ^ 0x54102D5A);
					continue;
				case 6u:
				{
					int num4;
					int num5;
					if (restoreTo.X == int.MinValue)
					{
						num4 = -621964293;
						num5 = -621964293;
					}
					else
					{
						num4 = -678861428;
						num5 = -678861428;
					}
					num = num4 ^ ((int)num2 * -794191269);
					continue;
				}
				case 5u:
					SendCtrl();
					num = (int)((num2 * 1148990943) ^ 0x11D2A781);
					continue;
				case 4u:
					_restoreTo = restoreTo;
					SetTimer(IntPtr.Zero, UIntPtr.Zero, 60u, _onRestore);
					num = ((int)num2 * -111160128) ^ -153531291;
					continue;
				case 2u:
					TacLog.Write(_003CModule_003E.smethod_4<string>(1464830455));
					num = -1857566959;
					continue;
				case 1u:
				{
					Diag(_003CModule_003E.smethod_4<string>(1707501064));
					int num3;
					if (_logged)
					{
						num = -1857566959;
						num3 = -1857566959;
					}
					else
					{
						num = -1622005544;
						num3 = -1622005544;
					}
					continue;
				}
				default:
					return;
				case 0u:
					break;
				case 3u:
					return;
				}
				break;
			}
		}
	}

	private static void SetFree(bool free, string why)
	{
		if (!free)
		{
			goto IL_016d;
		}
		goto IL_0332;
		IL_016d:
		int num = 1201020013;
		goto IL_02ad;
		IL_02ad:
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = default;
		while (true)
		{
			uint num2;
			switch ((num2 = (uint)(num ^ 0x636FB652)) % 25)
			{
			case 24u:
				Diag(defaultInterpolatedStringHandler.ToStringAndClear());
				num = (int)((num2 * 765483870) ^ 0x3986402A);
				continue;
			case 23u:
				_left = false;
				num = (int)(num2 * 797146354) ^ -410762486;
				continue;
			case 22u:
				break;
			case 21u:
				KillTimer(IntPtr.Zero, _trailTimer);
				num = (int)(num2 * 1343647873) ^ -1944408506;
				continue;
			case 20u:
				_trailTimer = UIntPtr.Zero;
				num = ((int)num2 * -1543410163) ^ -1267831135;
				continue;
			case 19u:
				_trailTimer = SetTimer(IntPtr.Zero, UIntPtr.Zero, 30u, _onTrail);
				num = ((int)num2 * -849523407) ^ -1398788164;
				continue;
			case 18u:
				UnhookWindowsHookEx(_mouseHook);
				num = (int)(num2 * 339266842) ^ -735269482;
				continue;
			case 16u:
				_mouseHook = SetWindowsHookEx(14, _mouse, GetModuleHandle(null), 0u);
				num = (int)(num2 * 1644628452) ^ -773740901;
				continue;
			case 15u:
			{
				int num5;
				int num6;
				if (!free)
				{
					num5 = -1308576250;
					num6 = -1308576250;
				}
				else
				{
					num5 = -973369727;
					num6 = -973369727;
				}
				num = num5 ^ ((int)num2 * -1613680908);
				continue;
			}
			case 14u:
				defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_3<string>(1389314750));
				num = 429133784;
				continue;
			case 12u:
				goto end_IL_02ad;
			case 11u:
				defaultInterpolatedStringHandler.AppendFormatted(free ? _003CModule_003E.smethod_2<string>(-113871859) : _003CModule_003E.smethod_6<string>(-1242916761));
				defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_2<string>(-951030743));
				num = 161023334;
				continue;
			case 10u:
			{
				int num3;
				int num4;
				if (_mouseHook != IntPtr.Zero)
				{
					num3 = 1959635544;
					num4 = 1959635544;
				}
				else
				{
					num3 = 772811381;
					num4 = 772811381;
				}
				num = num3 ^ (int)(num2 * 2095322073);
				continue;
			}
			case 9u:
				_free = free;
				num = 1551936606;
				continue;
			case 8u:
				Sample();
				num = 358789058;
				continue;
			case 7u:
				goto IL_0201;
			case 6u:
				goto IL_0229;
			case 5u:
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(11, 2);
				num = (int)(num2 * 1838726246) ^ -1091306459;
				continue;
			case 4u:
				defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_4<string>(-834714006));
				num = 375855599;
				continue;
			case 3u:
				defaultInterpolatedStringHandler.AppendFormatted(why);
				num = ((int)num2 * -1609570948) ^ 0x3B951147;
				continue;
			case 1u:
				_mouseHook = IntPtr.Zero;
				num = ((int)num2 * -891401969) ^ 0x5ACC7075;
				continue;
			default:
				return;
			case 2u:
				goto IL_0332;
			case 0u:
				return;
			case 13u:
				return;
			case 17u:
				return;
			}
			int num7;
			if (_trailTimer == UIntPtr.Zero)
			{
				num = 464000432;
				num7 = 464000432;
			}
			else
			{
				num = 1494195667;
				num7 = 1494195667;
			}
			continue;
			IL_0229:
			int num8;
			if (_mouseHook == IntPtr.Zero)
			{
				num = 741050955;
				num8 = 741050955;
			}
			else
			{
				num = 58251853;
				num8 = 58251853;
			}
			continue;
			IL_0201:
			int num9;
			if (_trailTimer == UIntPtr.Zero)
			{
				num = 1059755591;
				num9 = 1059755591;
			}
			else
			{
				num = 1075993273;
				num9 = 1075993273;
			}
			continue;
			end_IL_02ad:
			break;
		}
		goto IL_016d;
		IL_0332:
		int num10;
		if (_free != free)
		{
			num = 2057859607;
			num10 = 2057859607;
		}
		else
		{
			num = 1477629508;
			num10 = 1477629508;
		}
		goto IL_02ad;
	}

	private static void Sample()
	{
		if (GetCursorPos(out var p))
		{
			Trail[_trailNext] = (T: Environment.TickCount64, P: p);
			_trailNext = (_trailNext + 1) % Trail.Length;
		}
	}

	private static Point PositionBefore(long t)
	{
		(long, Point) tuple = (long.MinValue, new Point
		{
			X = int.MinValue
		});
		int num3 = default;
		(long, Point) tuple2 = default;
		(long, Point)[] trail = default;
		while (true)
		{
			int num = -1515034952;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -1060171877)) % 10)
				{
				case 9u:
					num3++;
					num = -950532939;
					continue;
				case 8u:
				{
					tuple2 = trail[num3];
					int num9;
					if (tuple2.Item1 == 0L)
					{
						num = -118014732;
						num9 = -118014732;
					}
					else
					{
						num = -1077294537;
						num9 = -1077294537;
					}
					continue;
				}
				case 6u:
					tuple = tuple2;
					num = ((int)num2 * -864204429) ^ -2107777278;
					continue;
				case 5u:
				{
					int num5;
					int num6;
					if (tuple2.Item1 <= tuple.Item1)
					{
						num5 = -1298402797;
						num6 = -1298402797;
					}
					else
					{
						num5 = -1095915570;
						num6 = -1095915570;
					}
					num = num5 ^ ((int)num2 * -1164525405);
					continue;
				}
				case 4u:
					num = ((int)num2 * -1959470838) ^ 0x11C93CA1;
					continue;
				case 2u:
				{
					int num7;
					int num8;
					if (tuple2.Item1 <= t)
					{
						num7 = -1527276406;
						num8 = -1527276406;
					}
					else
					{
						num7 = -1750169848;
						num8 = -1750169848;
					}
					num = num7 ^ ((int)num2 * -1203168835);
					continue;
				}
				case 1u:
					trail = Trail;
					num3 = 0;
					num = ((int)num2 * -1071436877) ^ 0x4F18CCE0;
					continue;
				case 0u:
				{
					int num4;
					if (num3 >= trail.Length)
					{
						num = -1880282194;
						num4 = -1880282194;
					}
					else
					{
						num = -1267676791;
						num4 = -1267676791;
					}
					continue;
				}
				case 3u:
					break;
				default:
					return tuple.Item2;
				}
				break;
			}
		}
	}

	private static bool TacRunning()
	{
		long tickCount = Environment.TickCount64;
		if (tickCount - _tacCheckedAt < 2000L)
		{
			goto IL_0018;
		}
		goto IL_003c;
		IL_0018:
		int num = 1357781365;
		goto IL_001d;
		IL_001d:
		switch ((uint)(num ^ 0x64640814) % 4u)
		{
		case 0u:
			break;
		case 3u:
			goto IL_003c;
		case 1u:
			return _tacRunning;
		default:
			return _tacRunning = TacEnvironment.AnyProcess(_003CModule_003E.smethod_6<string>(-1228327687));
		}
		goto IL_0018;
		IL_003c:
		_tacCheckedAt = tickCount;
		num = 326268006;
		goto IL_001d;
	}

	private static string NameOf(uint pid)
	{
		if (Names.TryGetValue(pid, out string value))
		{
			uint num = 128100004u;
			return value;
		}
		try
		{
			Process processById = Process.GetProcessById((int)pid);
			try
			{
				value = processById.ProcessName;
			}
			finally
			{
				if (processById != null)
				{
					while (true)
					{
						IL_005d:
						int num2 = -1761094436;
						while (true)
						{
							uint num;
							switch ((num = (uint)(num2 ^ -962766318)) % 3)
							{
							case 1u:
								goto IL_002d;
							default:
								goto end_IL_0040;
							case 2u:
								break;
							case 0u:
								goto end_IL_0040;
							}
							goto IL_005d;
							IL_002d:
							((IDisposable)processById).Dispose();
							num2 = ((int)num * -769229764) ^ -49975662;
							continue;
							end_IL_0040:
							break;
						}
						break;
					}
				}
			}
		}
		catch
		{
			while (true)
			{
				IL_0097:
				int num3 = -427804729;
				while (true)
				{
					uint num;
					switch ((num = (uint)(num3 ^ -962766318)) % 3)
					{
					case 2u:
						goto IL_006a;
					default:
						goto end_IL_007a;
					case 0u:
						break;
					case 1u:
						goto end_IL_007a;
					}
					goto IL_0097;
					IL_006a:
					value = _003CModule_003E.smethod_4<string>(528542898);
					num3 = -126006401;
					continue;
					end_IL_007a:
					break;
				}
				break;
			}
		}
		if (Names.Count > 256)
		{
			goto IL_00cc;
		}
		goto IL_00f2;
		IL_00f2:
		string result = (Names[pid] = value);
		int num4 = -1570519869;
		goto IL_00d1;
		IL_00d1:
		while (true)
		{
			uint num;
			switch ((num = (uint)(num4 ^ -962766318)) % 4)
			{
			case 3u:
				Names.Clear();
				num4 = (int)((num * 1456976686) ^ 0x64D473F4);
				continue;
			case 2u:
				break;
			case 0u:
				goto IL_00f2;
			default:
				return result;
			}
			break;
		}
		goto IL_00cc;
		IL_00cc:
		num4 = -1117017675;
		goto IL_00d1;
	}

	private static bool IsTac(uint pid)
	{
		if (pid != 0)
		{
			while (true)
			{
				int num = -789967499;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -46755667)) % 5)
					{
					case 3u:
					{
						int num3;
						int num4;
						if (pid == _tacPid)
						{
							num3 = -1822897910;
							num4 = -1822897910;
						}
						else
						{
							num3 = -666633755;
							num4 = -666633755;
						}
						num = num3 ^ (int)(num2 * 44152713);
						continue;
					}
					case 0u:
						break;
					case 2u:
						return NameOf(pid).Equals(_003CModule_003E.smethod_3<string>(589678539), StringComparison.OrdinalIgnoreCase);
					case 4u:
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
		return false;
	}

	internal static bool TacInFront()
	{
		nint foregroundWindow = GetForegroundWindow();
		uint pid = default;
		while (true)
		{
			int num = 868229647;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x6A4CF96)) % 5)
				{
				case 3u:
				{
					int num3;
					int num4;
					if (foregroundWindow != IntPtr.Zero)
					{
						num3 = 1052979687;
						num4 = 1052979687;
					}
					else
					{
						num3 = 119345553;
						num4 = 119345553;
					}
					num = num3 ^ ((int)num2 * -1156845540);
					continue;
				}
				case 1u:
					GetWindowThreadProcessId(foregroundWindow, out pid);
					num = 895749511;
					continue;
				case 2u:
					break;
				case 0u:
					return false;
				default:
					return IsTac(pid);
				}
				break;
			}
		}
	}

	private static string ForegroundName()
	{
		nint foregroundWindow = GetForegroundWindow();
		uint pid = default;
		while (true)
		{
			int num = -960105010;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -404486082)) % 5)
				{
				case 4u:
				{
					int num3;
					int num4;
					if (foregroundWindow != IntPtr.Zero)
					{
						num3 = -1966399920;
						num4 = -1966399920;
					}
					else
					{
						num3 = -725375461;
						num4 = -725375461;
					}
					num = num3 ^ (int)(num2 * 535535460);
					continue;
				}
				case 1u:
					GetWindowThreadProcessId(foregroundWindow, out pid);
					num = -1779687571;
					continue;
				case 0u:
					break;
				case 2u:
					return _003CModule_003E.smethod_5<string>(-1428076040);
				default:
					return NameOf(pid);
				}
				break;
			}
		}
	}

	internal static bool Owner()
	{
		if (!_owner)
		{
			while (true)
			{
				int num = 383963934;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ 0x314FDA24)) % 4)
					{
					case 2u:
					{
						int num3;
						int num4;
						if (_mutex != null)
						{
							num3 = -1738495083;
							num4 = -1738495083;
						}
						else
						{
							num3 = -2004104425;
							num4 = -2004104425;
						}
						num = num3 ^ (int)(num2 * 914189046);
						continue;
					}
					case 0u:
						break;
					default:
						try
						{
							_owner = _mutex.WaitOne(0);
						}
						catch (AbandonedMutexException)
						{
							_owner = true;
						}
						return _owner;
					case 3u:
						goto end_IL_0050;
					}
					break;
				}
				continue;
				end_IL_0050:
				break;
			}
		}
		return _owner;
	}

	private static nint OnKey(int code, nint wParam, nint lParam)
	{
		if (code >= 0)
		{
			goto IL_02f1;
		}
		goto IL_082c;
		IL_02f1:
		int num = 559933884;
		goto IL_071e;
		IL_071e:
		bool flag = default;
		uint num15 = default;
		uint num10 = default;
		bool flag2 = default;
		long tickCount = default;
		uint num28 = default;
		while (true)
		{
			uint num2;
			int num9;
			int ctrlWhileHeld;
			switch ((num2 = (uint)(num ^ 0x7E3F5CA7)) % 59)
			{
			case 58u:
				flag = false;
				num = 1942442203;
				continue;
			case 57u:
				if (Active())
				{
					num = (int)((num2 * 1120976761) ^ 0x371B9CF6);
					continue;
				}
				goto IL_0042;
			case 56u:
				_switch = Environment.TickCount64;
				num = ((int)num2 * -570647966) ^ -1451376537;
				continue;
			case 55u:
			{
				int num24;
				int num25;
				if (num15 - 164 > 1)
				{
					num24 = -425870896;
					num25 = -425870896;
				}
				else
				{
					num24 = -437865560;
					num25 = -437865560;
				}
				num = num24 ^ ((int)num2 * -1247903779);
				continue;
			}
			case 54u:
			{
				int num31;
				int num32;
				if (num10 - 164 <= 1)
				{
					num31 = 1229040408;
					num32 = 1229040408;
				}
				else
				{
					num31 = 608434932;
					num32 = 608434932;
				}
				num = num31 ^ (int)(num2 * 1000154889);
				continue;
			}
			case 53u:
			{
				int num11;
				int num12;
				if (num10 == 18)
				{
					num11 = -202546008;
					num12 = -202546008;
				}
				else
				{
					num11 = -123124183;
					num12 = -123124183;
				}
				num = num11 ^ (int)(num2 * 307467743);
				continue;
			}
			case 52u:
				flag = true;
				num = 1626009135;
				continue;
			case 51u:
				flag2 = true;
				num = 3653500;
				continue;
			case 50u:
			{
				bool flag3 = tickCount - _ctrl > 400L;
				_ctrl = tickCount;
				int num43;
				int num44;
				if (!flag3)
				{
					num43 = -1534106635;
					num44 = -1534106635;
				}
				else
				{
					num43 = -575749846;
					num44 = -575749846;
				}
				num = num43 ^ ((int)num2 * -1311446806);
				continue;
			}
			case 49u:
				flag = false;
				num = 2003463340;
				continue;
			case 48u:
				if (TacInFront())
				{
					num = (int)(num2 * 1285014587) ^ -347945088;
					continue;
				}
				goto IL_0042;
			case 47u:
			{
				int num20;
				int num21;
				if (_onCtrlSettle != null)
				{
					num20 = -425688788;
					num21 = -425688788;
				}
				else
				{
					num20 = -1129539335;
					num21 = -1129539335;
				}
				num = num20 ^ (int)(num2 * 463428274);
				continue;
			}
			case 46u:
				num15 = (uint)Marshal.ReadInt32(lParam);
				num = ((int)num2 * -1463317305) ^ -122512400;
				continue;
			case 45u:
				break;
			case 44u:
				num9 = ((wParam == 261) ? 1 : 0);
				goto IL_01ea;
			case 42u:
			{
				int num47;
				int num48;
				if (wParam == 256)
				{
					num47 = 1884782478;
					num48 = 1884782478;
				}
				else
				{
					num47 = 263307364;
					num48 = 263307364;
				}
				num = num47 ^ ((int)num2 * -1771879889);
				continue;
			}
			case 41u:
				num = (int)(num2 * 1818877897) ^ -86516614;
				continue;
			case 40u:
				goto IL_0236;
			case 39u:
				if (!_free)
				{
					num = (int)(num2 * 1996434804) ^ -1372660293;
					continue;
				}
				goto IL_0042;
			case 38u:
				flag = flag2;
				num = 204228488;
				continue;
			case 37u:
				num10 = (uint)Marshal.ReadInt32(lParam);
				num = 1854629511;
				continue;
			case 36u:
			{
				int num39;
				int num40;
				if (wParam != 256)
				{
					num39 = -514608031;
					num40 = -514608031;
				}
				else
				{
					num39 = -592228997;
					num40 = -592228997;
				}
				num = num39 ^ (int)(num2 * 2002309600);
				continue;
			}
			case 35u:
				num = ((int)num2 * -256016834) ^ 0x55DEA53C;
				continue;
			case 34u:
				TacKnockAssist.OnKey(num10);
				tickCount = Environment.TickCount64;
				num = (int)((num2 * 1913591322) ^ 0x5153F0F6);
				continue;
			case 32u:
				goto end_IL_071e;
			case 31u:
				flag = true;
				num = 733345439;
				continue;
			case 30u:
				num = ((int)num2 * -1686124532) ^ 0x3D31CEBB;
				continue;
			case 29u:
				goto IL_031a;
			case 28u:
			{
				int num29;
				int num30;
				if (!TacHorseAssist.OnKey((uint)Marshal.ReadInt32(lParam, 4), (num28 & 1) != 0, wParam == 256))
				{
					num29 = -252590626;
					num30 = -252590626;
				}
				else
				{
					num29 = -1378514869;
					num30 = -1378514869;
				}
				num = num29 ^ ((int)num2 * -871825755);
				continue;
			}
			case 26u:
				num = ((int)num2 * -1043491458) ^ 0xB641ED;
				continue;
			case 25u:
			{
				int num18;
				int num19;
				if (num10 != 17)
				{
					num18 = -1136949517;
					num19 = -1136949517;
				}
				else
				{
					num18 = -195012323;
					num19 = -195012323;
				}
				num = num18 ^ (int)(num2 * 10524164);
				continue;
			}
			case 24u:
			{
				int num13;
				int num14;
				if (!TacLobbyGate.OnKey((uint)Marshal.ReadInt32(lParam), wParam == 256))
				{
					num13 = 261911863;
					num14 = 261911863;
				}
				else
				{
					num13 = 895123581;
					num14 = 895123581;
				}
				num = num13 ^ (int)(num2 * 170203986);
				continue;
			}
			case 23u:
				goto IL_03f7;
			case 22u:
			{
				int num5;
				int num6;
				if (TacInFront())
				{
					num5 = -656214267;
					num6 = -656214267;
				}
				else
				{
					num5 = -983356663;
					num6 = -983356663;
				}
				num = num5 ^ ((int)num2 * -902176758);
				continue;
			}
			case 21u:
			{
				int num45;
				int num46;
				if ((Marshal.ReadInt32(lParam, 8) & 0x10) != 0)
				{
					num45 = 1498454664;
					num46 = 1498454664;
				}
				else
				{
					num45 = 1806136032;
					num46 = 1806136032;
				}
				num = num45 ^ (int)(num2 * 974854655);
				continue;
			}
			case 20u:
				ctrlWhileHeld = (FencedToTac() ? 1 : 0);
				goto IL_0043;
			case 19u:
				if (code >= 0)
				{
					num = 2035421510;
					continue;
				}
				num9 = 0;
				goto IL_01ea;
			case 17u:
			{
				int num41;
				int num42;
				if (wParam != 260)
				{
					num41 = 1725363881;
					num42 = 1725363881;
				}
				else
				{
					num41 = 504658431;
					num42 = 504658431;
				}
				num = num41 ^ ((int)num2 * -1018621701);
				continue;
			}
			case 16u:
				goto IL_04bf;
			case 15u:
				flag2 = false;
				num = 3653500;
				continue;
			case 14u:
				goto IL_04ee;
			case 13u:
			{
				int num37;
				int num38;
				if (flag)
				{
					num37 = 1911777992;
					num38 = 1911777992;
				}
				else
				{
					num37 = 1230480358;
					num38 = 1230480358;
				}
				num = num37 ^ (int)(num2 * 408424195);
				continue;
			}
			case 12u:
			{
				int num35;
				int num36;
				if (num10 != 9)
				{
					num35 = 185612741;
					num36 = 185612741;
				}
				else
				{
					num35 = 1440831290;
					num36 = 1440831290;
				}
				num = num35 ^ (int)(num2 * 2146577874);
				continue;
			}
			case 11u:
			{
				int num33;
				int num34;
				if (wParam == 257)
				{
					num33 = 273489883;
					num34 = 273489883;
				}
				else
				{
					num33 = 698021609;
					num34 = 698021609;
				}
				num = num33 ^ ((int)num2 * -2144124496);
				continue;
			}
			case 10u:
			{
				int num26;
				int num27;
				if (num10 - 162 <= 1)
				{
					num26 = 1361205097;
					num27 = 1361205097;
				}
				else
				{
					num26 = 1102463925;
					num27 = 1102463925;
				}
				num = num26 ^ (int)(num2 * 91443859);
				continue;
			}
			case 9u:
			{
				int num22;
				int num23;
				if ((Marshal.ReadInt32(lParam, 8) & 0x10) != 0)
				{
					num22 = 1842560184;
					num23 = 1842560184;
				}
				else
				{
					num22 = 483458642;
					num23 = 483458642;
				}
				num = num22 ^ ((int)num2 * -865872379);
				continue;
			}
			case 8u:
			{
				int num16;
				int num17;
				if (num15 != 18)
				{
					num16 = -805205824;
					num17 = -805205824;
				}
				else
				{
					num16 = -342792829;
					num17 = -342792829;
				}
				num = num16 ^ (int)(num2 * 797934885);
				continue;
			}
			case 6u:
				_switch = tickCount;
				num = ((int)num2 * -1057449389) ^ 0x1A506732;
				continue;
			case 5u:
				SetTimer(IntPtr.Zero, UIntPtr.Zero, 500u, _onCtrlSettle);
				num = ((int)num2 * -1284516130) ^ -1281825109;
				continue;
			case 4u:
				goto IL_065e;
			case 3u:
				if (wParam != 257)
				{
					num = (int)((num2 * 1604568735) ^ 0x58B2A9FA);
					continue;
				}
				num9 = 1;
				goto IL_01ea;
			case 2u:
			{
				int num7;
				int num8;
				if ((Marshal.ReadInt32(lParam, 8) & 0x10) != 0)
				{
					num7 = -1284105513;
					num8 = -1284105513;
				}
				else
				{
					num7 = -368215689;
					num8 = -368215689;
				}
				num = num7 ^ (int)(num2 * 744331236);
				continue;
			}
			case 1u:
			{
				int num3;
				int num4;
				if (Marshal.ReadInt32(lParam) != 120)
				{
					num3 = -1626650593;
					num4 = -1626650593;
				}
				else
				{
					num3 = -281736452;
					num4 = -281736452;
				}
				num = num3 ^ (int)(num2 * 757014410);
				continue;
			}
			case 0u:
				goto IL_06f9;
			case 33u:
				goto IL_082c;
			default:
				return CallNextHookEx(IntPtr.Zero, code, wParam, lParam);
			case 18u:
				return new IntPtr(1);
			case 27u:
				return new IntPtr(1);
			case 43u:
				{
					return new IntPtr(1);
				}
				IL_01ea:
				flag = (byte)num9 != 0;
				num = 885941213;
				continue;
				IL_0042:
				ctrlWhileHeld = 0;
				goto IL_0043;
				IL_0043:
				_ctrlWhileHeld = (byte)ctrlWhileHeld != 0;
				num = 857663685;
				continue;
			}
			int num49;
			if (num10 <= 18)
			{
				num = 1785424194;
				num49 = 1785424194;
			}
			else
			{
				num = 1539139500;
				num49 = 1539139500;
			}
			continue;
			IL_06f9:
			num28 = (uint)Marshal.ReadInt32(lParam, 8);
			int num50;
			if ((num28 & 0x10) != 0)
			{
				num = 1563041645;
				num50 = 1563041645;
			}
			else
			{
				num = 1210421456;
				num50 = 1210421456;
			}
			continue;
			IL_04bf:
			int num51;
			if ((num28 & 0x10) == 0)
			{
				num = 2026741952;
				num51 = 2026741952;
			}
			else
			{
				num = 1422573769;
				num51 = 1422573769;
			}
			continue;
			IL_031a:
			int num52;
			if (num10 - 91 > 1)
			{
				num = 962160031;
				num52 = 962160031;
			}
			else
			{
				num = 1575363040;
				num52 = 1575363040;
			}
			continue;
			IL_065e:
			int num53;
			if (flag)
			{
				num = 373900757;
				num53 = 373900757;
			}
			else
			{
				num = 2132459095;
				num53 = 2132459095;
			}
			continue;
			IL_03f7:
			int num54;
			if (!flag)
			{
				num = 2132459095;
				num54 = 2132459095;
			}
			else
			{
				num = 1370057094;
				num54 = 1370057094;
			}
			continue;
			IL_0236:
			int num55;
			if (code >= 0)
			{
				num = 1804740117;
				num55 = 1804740117;
			}
			else
			{
				num = 2076482166;
				num55 = 2076482166;
			}
			continue;
			IL_04ee:
			int num56;
			if (flag)
			{
				num = 649431498;
				num56 = 649431498;
			}
			else
			{
				num = 15790126;
				num56 = 15790126;
			}
			continue;
			end_IL_071e:
			break;
		}
		goto IL_02f1;
		IL_082c:
		int num57;
		if (code < 0)
		{
			num = 1422573769;
			num57 = 1422573769;
		}
		else
		{
			num = 1302925371;
			num57 = 1302925371;
		}
		goto IL_071e;
	}

	private static nint OnMouse(int code, nint wParam, nint lParam)
	{
		bool flag;
		if (flag = code >= 0)
		{
			goto IL_012a;
		}
		goto IL_034e;
		IL_012a:
		int num = 954022713;
		goto IL_02cc;
		IL_02cc:
		int num3 = default;
		long tickCount = default;
		nint ancestor = default;
		uint pid = default;
		Point p = default;
		bool flag2 = default;
		while (true)
		{
			uint num2;
			switch ((num2 = (uint)(num ^ 0x35423247)) % 24)
			{
			case 22u:
			{
				num3 = (int)wParam;
				int num10;
				int num11;
				if (num3 > 516)
				{
					num10 = 333835816;
					num11 = 333835816;
				}
				else
				{
					num10 = 891777053;
					num11 = 891777053;
				}
				num = num10 ^ ((int)num2 * -1755335497);
				continue;
			}
			case 21u:
				break;
			case 20u:
			{
				int num8;
				int num9;
				if (num3 == 523)
				{
					num8 = 1718519510;
					num9 = 1718519510;
				}
				else
				{
					num8 = 1863954960;
					num9 = 1863954960;
				}
				num = num8 ^ (int)(num2 * 898862465);
				continue;
			}
			case 19u:
				tickCount = Environment.TickCount64;
				num = (int)(num2 * 1441519824) ^ -1208753395;
				continue;
			case 18u:
				num = ((int)num2 * -2010946402) ^ -146137220;
				continue;
			case 17u:
				GetWindowThreadProcessId(ancestor, out pid);
				num = ((int)num2 * -1972532894) ^ 0x6BFC3686;
				continue;
			case 16u:
				p.X = Marshal.ReadInt32(lParam, 0);
				p.Y = Marshal.ReadInt32(lParam, 4);
				ancestor = GetAncestor(WindowFromPoint(p), 2u);
				num = ((int)num2 * -1079833537) ^ 0x5C1DF124;
				continue;
			case 14u:
				goto end_IL_02cc;
			case 13u:
				flag2 = true;
				num = 1336924310;
				continue;
			case 12u:
				flag = flag2;
				num = 1452721280;
				continue;
			case 11u:
			{
				int num12;
				int num13;
				if (ancestor != IntPtr.Zero)
				{
					num12 = -1274274845;
					num13 = -1274274845;
				}
				else
				{
					num12 = -1556030347;
					num13 = -1556030347;
				}
				num = num12 ^ ((int)num2 * -729990761);
				continue;
			}
			case 10u:
				goto IL_0179;
			case 9u:
				num = ((int)num2 * -2090103186) ^ -1493127054;
				continue;
			case 8u:
			{
				int num16;
				int num17;
				if ((Marshal.ReadInt32(lParam, 12) & 1) == 0)
				{
					num16 = 1151138096;
					num17 = 1151138096;
				}
				else
				{
					num16 = 135784832;
					num17 = 135784832;
				}
				num = num16 ^ (int)(num2 * 1264336724);
				continue;
			}
			case 7u:
				p = default;
				num = ((int)num2 * -1232090470) ^ -1042431359;
				continue;
			case 6u:
			{
				int num14;
				int num15;
				if (num3 != 516)
				{
					num14 = -1531004916;
					num15 = -1531004916;
				}
				else
				{
					num14 = -1694744416;
					num15 = -1694744416;
				}
				num = num14 ^ ((int)num2 * -1352895813);
				continue;
			}
			case 5u:
				_clickToTac = tickCount;
				num = (int)((num2 * 594603864) ^ 0x2233DE78);
				continue;
			case 4u:
				_clickOnTac = (_clickToTac = tickCount);
				num = ((int)num2 * -2119687699) ^ 0x34C604E1;
				continue;
			case 3u:
				flag2 = false;
				num = 738769795;
				continue;
			case 2u:
			{
				int num6;
				int num7;
				if (IsTac(pid))
				{
					num6 = -2000982827;
					num7 = -2000982827;
				}
				else
				{
					num6 = -1556945277;
					num7 = -1556945277;
				}
				num = num6 ^ (int)(num2 * 380401279);
				continue;
			}
			case 1u:
				num = (int)((num2 * 477929091) ^ 0x7BE09D70);
				continue;
			case 0u:
			{
				int num4;
				int num5;
				if (num3 == 513)
				{
					num4 = -574871230;
					num5 = -574871230;
				}
				else
				{
					num4 = -33305199;
					num5 = -33305199;
				}
				num = num4 ^ ((int)num2 * -1476901569);
				continue;
			}
			case 15u:
				goto IL_034e;
			default:
				return CallNextHookEx(IntPtr.Zero, code, wParam, lParam);
			}
			int num18;
			if (num3 != 519)
			{
				num = 1089852779;
				num18 = 1089852779;
			}
			else
			{
				num = 271335418;
				num18 = 271335418;
			}
			continue;
			IL_0179:
			int num19;
			if (!Taskbar(ancestor))
			{
				num = 1597062912;
				num19 = 1597062912;
			}
			else
			{
				num = 2056275850;
				num19 = 2056275850;
			}
			continue;
			end_IL_02cc:
			break;
		}
		goto IL_012a;
		IL_034e:
		int num20;
		if (flag)
		{
			num = 1429437799;
			num20 = 1429437799;
		}
		else
		{
			num = 1597062912;
			num20 = 1597062912;
		}
		goto IL_02cc;
	}

	private static bool Taskbar(nint hwnd)
	{
		StringBuilder stringBuilder = new StringBuilder(64);
		string text = default;
		bool result = default;
		while (true)
		{
			int num = 68734386;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x61E3600D)) % 8)
				{
				case 7u:
				{
					GetClassName(hwnd, stringBuilder, stringBuilder.Capacity);
					text = stringBuilder.ToString();
					int num5;
					if (text == _003CModule_003E.smethod_6<string>(-434153654))
					{
						num = 1797005680;
						num5 = 1797005680;
					}
					else
					{
						num = 1484445031;
						num5 = 1484445031;
					}
					continue;
				}
				case 6u:
				{
					int num4;
					if (!(text == _003CModule_003E.smethod_6<string>(-1509152474)))
					{
						num = 1498142501;
						num4 = 1498142501;
					}
					else
					{
						num = 1797005680;
						num4 = 1797005680;
					}
					continue;
				}
				case 5u:
					result = true;
					num = 2106788140;
					continue;
				case 2u:
				{
					int num3;
					if (text == _003CModule_003E.smethod_5<string>(-682322208))
					{
						num = 1797005680;
						num3 = 1797005680;
					}
					else
					{
						num = 1380479851;
						num3 = 1380479851;
					}
					continue;
				}
				case 1u:
					num = (int)(num2 * 2030980510) ^ -760029953;
					continue;
				case 0u:
					result = false;
					num = 1736381345;
					continue;
				case 3u:
					break;
				default:
					return result;
				}
				break;
			}
		}
	}

	private static void SendCtrl()
	{
		Input[] array = new Input[2];
		while (true)
		{
			int num = 7901305;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x4A644D8)) % 6)
				{
				case 5u:
					array[0].Type = 1u;
					num = ((int)num2 * -248098626) ^ -20575766;
					continue;
				case 3u:
					array[1].Type = 1u;
					num = ((int)num2 * -804334042) ^ 0x371C166F;
					continue;
				case 1u:
					array[1].U.Ki = new KeybdInput
					{
						Vk = 17,
						Scan = 29,
						Flags = 2u
					};
					SendInput(2u, array, Marshal.SizeOf<Input>());
					num = ((int)num2 * -177020938) ^ -278976248;
					continue;
				case 0u:
					array[0].U.Ki = new KeybdInput
					{
						Vk = 17,
						Scan = 29
					};
					num = (int)((num2 * 1237057552) ^ 0x54E82F59);
					continue;
				default:
					return;
				case 2u:
					break;
				case 4u:
					return;
				}
				break;
			}
		}
	}

	internal static void Diag(string line)
	{
	}

	[DllImport("user32.dll")]
	private static extern bool EnumWindows(EnumWindowsProc proc, nint lParam);

	[DllImport("user32.dll")]
	private static extern bool IsWindowVisible(nint hwnd);

	[DllImport("user32.dll")]
	private static extern bool IsWindow(nint hwnd);

	[DllImport("user32.dll")]
	private static extern bool GetWindowRect(nint hwnd, out Rect rect);

	[DllImport("user32.dll")]
	private static extern bool GetClipCursor(out Rect rect);

	[DllImport("user32.dll")]
	private static extern bool ClipCursor(nint rect);

	[DllImport("user32.dll")]
	private static extern int GetSystemMetrics(int index);

	[DllImport("user32.dll")]
	private static extern bool SetForegroundWindow(nint hwnd);

	[DllImport("user32.dll")]
	private static extern bool AttachThreadInput(uint attach, uint to, bool on);

	[DllImport("kernel32.dll")]
	private static extern uint GetCurrentThreadId();

	[DllImport("user32.dll")]
	private static extern nint SetThreadDpiAwarenessContext(nint context);

	[DllImport("user32.dll", SetLastError = true)]
	private static extern nint SetWindowsHookEx(int id, HookProc proc, nint module, uint thread);

	[DllImport("user32.dll")]
	private static extern bool UnhookWindowsHookEx(nint hook);

	[DllImport("user32.dll")]
	private static extern nint CallNextHookEx(nint hook, int code, nint wParam, nint lParam);

	[DllImport("user32.dll")]
	private static extern nint SetWinEventHook(uint min, uint max, nint module, WinEventProc proc, uint pid, uint thread, uint flags);

	[DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
	private static extern nint GetModuleHandle(string? name);

	[DllImport("user32.dll")]
	private static extern nuint SetTimer(nint hwnd, nuint id, uint ms, TimerProc proc);

	[DllImport("user32.dll")]
	private static extern bool KillTimer(nint hwnd, nuint id);

	[DllImport("user32.dll")]
	private static extern bool GetCursorPos(out Point p);

	[DllImport("user32.dll")]
	private static extern bool SetCursorPos(int x, int y);

	[DllImport("user32.dll")]
	private static extern uint SendInput(uint count, Input[] inputs, int size);

	[DllImport("user32.dll")]
	private static extern nint GetForegroundWindow();

	[DllImport("user32.dll")]
	private static extern uint GetWindowThreadProcessId(nint hwnd, out uint pid);

	[DllImport("user32.dll")]
	private static extern nint WindowFromPoint(Point p);

	[DllImport("user32.dll")]
	private static extern nint GetAncestor(nint hwnd, uint flags);

	[DllImport("user32.dll", CharSet = CharSet.Unicode)]
	private static extern int GetClassName(nint hwnd, StringBuilder name, int max);

	static TacMouseKeeper()
	{
		while (true)
		{
			int num = -906212119;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -956304221)) % 10)
				{
				case 9u:
					_lastRelease = -4611686018427387904L;
					num = (int)((num2 * 101467975) ^ 0x4A09E77F);
					continue;
				case 8u:
					_tacCheckedAt = -4611686018427387904L;
					num = (int)((num2 * 192525698) ^ 0x88A5AAD);
					continue;
				case 7u:
					_lastLock = -4611686018427387904L;
					num = (int)((num2 * 1379843417) ^ 0x4A1AF235);
					continue;
				case 6u:
					_clickOnTac = -4611686018427387904L;
					_switch = -4611686018427387904L;
					_clickToTac = -4611686018427387904L;
					_injected = -4611686018427387904L;
					num = ((int)num2 * -1169992976) ^ -2098338874;
					continue;
				case 5u:
					_bouncedAt = -4611686018427387904L;
					num = (int)((num2 * 279332936) ^ 0x73ADFD69);
					continue;
				case 4u:
					_tacWindowAt = -4611686018427387904L;
					num = ((int)num2 * -442605201) ^ -710926525;
					continue;
				case 3u:
					_leftAt = -4611686018427387904L;
					Trail = new (long, Point)[64];
					num = (int)(num2 * 833268390) ^ -434436542;
					continue;
				case 0u:
					Names = new Dictionary<uint, string>();
					num = (int)((num2 * 1389537839) ^ 0x5A67DF2A);
					continue;
				default:
					return;
				case 2u:
					break;
				case 1u:
					return;
				}
				break;
			}
		}
	}
}
