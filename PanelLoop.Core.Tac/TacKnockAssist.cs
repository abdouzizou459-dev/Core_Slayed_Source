using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace PanelLoop.Core.Tac;

internal static class TacKnockAssist
{
	private delegate nint HookProc(int code, nint wParam, nint lParam);

	private delegate void TimerProc(nint hwnd, uint msg, nuint id, uint time);

	private delegate bool EnumProc(nint hwnd, nint lParam);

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

	private struct CursorInfo
	{
		public int Size;

		public int Flags;

		public nint Cursor;

		public Point Pos;
	}

	private struct BitmapInfoHeader
	{
		public uint Size;

		public int Width;

		public int Height;

		public ushort Planes;

		public ushort BitCount;

		public uint Compression;

		public uint SizeImage;

		public int XPelsPerMeter;

		public int YPelsPerMeter;

		public uint ClrUsed;

		public uint ClrImportant;
	}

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

	private const int TickMs = 150;

	private const int SettingsMs = 5000;

	private const int ViewMs = 2000;

	private const int IdleLiftMs = 1000;

	private const int CtrlGraceMs = 1000;

	private const int AskMs = 1500;

	private const int WhMouseLl = 14;

	private const int WmMouseMove = 512;

	private const int WmLButtonDown = 513;

	private const int int_0 = 514;

	private const uint LlmhfInjected = 1u;

	private const uint InputMouse = 0u;

	private const uint MouseeventfLeftDown = 2u;

	private const uint MouseeventfLeftUp = 4u;

	private const double AnchorX = 0.516;

	private const double AnchorY = 0.42;

	private static TimerProc? _onTick;

	private static HookProc? _mouse;

	private static nint _hook;

	private static bool _enabled;

	private static bool _assisting;

	private static bool _down;

	private static bool _suppressed;

	private static bool _blackLogged;

	private static bool _logged;

	private static int _seen;

	private static int _missed;

	private static long _settingsAt = -4611686018427387904L;

	private static long _viewAt;

	private static long _startedAt;

	private static long _lastMove;

	private static long _askedAt;

	private static long _lastCtrl;

	private static TacHudFamily _family;

	private static double _hud;

	private static double _reach;

	private static double[] _sizes;

	private static double _found;

	private static double _used;

	private static long _scanAt;

	private static long _nearAt;

	private static (int W, int H) _config;

	private static bool _beta;

	private static Rect _view;

	private static Rect _box;

	private static Point _anchor;

	private static string _viewNote;

	private static HashSet<uint> _menuKeys;

	private static TacMonitorCopy? _monitor;

	private static (int X, int Y, int Size) _monitorArea;

	private static byte[]? _monitorPx;

	private static long _monitorRetryAt;

	private static bool _monitorLogged;

	internal static void Install()
	{
		_onTick = (nint _, uint _, nuint _, uint _) =>
		{
			try
			{
				Tick();
			}
			catch (Exception ex)
			{
				while (true)
				{
					int num = 1530590429;
					while (true)
					{
						switch ((uint)(num ^ 0x66133389) % 3u)
						{
						case 1u:
							goto IL_000a;
						default:
							return;
						case 2u:
							break;
						case 0u:
							return;
						}
						break;
						IL_000a:
						TacMouseKeeper.Diag(_003CModule_003E.smethod_6<string>(-559605815) + ex.Message);
						num = 124209687;
					}
				}
			}
		};
		_mouse = OnMouse;
		SetTimer(IntPtr.Zero, UIntPtr.Zero, 150u, _onTick);
	}

	private static void Tick()
	{
		long tickCount = Environment.TickCount64;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = default;
		double num3 = default;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = default;
		Rect view = default;
		while (true)
		{
			int num = -752368267;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -1108029380)) % 56)
				{
				case 54u:
				{
					int num30;
					int num31;
					if (tickCount - _lastMove > 1000L)
					{
						num30 = -456953469;
						num31 = -456953469;
					}
					else
					{
						num30 = -2041303926;
						num31 = -2041303926;
					}
					num = num30 ^ (int)(num2 * 1136437023);
					continue;
				}
				case 53u:
				{
					_missed = 0;
					int num12;
					if (++_seen != 2)
					{
						num = -408722382;
						num12 = -408722382;
					}
					else
					{
						num = -1690688661;
						num12 = -1690688661;
					}
					continue;
				}
				case 52u:
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(28, 1);
					num = (int)(num2 * 98453430) ^ -1289003693;
					continue;
				case 51u:
				{
					int num22;
					int num23;
					if (++_missed < 2)
					{
						num22 = 2074482321;
						num23 = 2074482321;
					}
					else
					{
						num22 = 1744010955;
						num23 = 1744010955;
					}
					num = num22 ^ ((int)num2 * -2094985500);
					continue;
				}
				case 49u:
				{
					int num43;
					int num44;
					if (_down)
					{
						num43 = 1206814476;
						num44 = 1206814476;
					}
					else
					{
						num43 = 1182388102;
						num44 = 1182388102;
					}
					num = num43 ^ (int)(num2 * 248689990);
					continue;
				}
				case 48u:
					_seen = 0;
					num = -1402616996;
					continue;
				case 47u:
					defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_6<string>(128238237));
					defaultInterpolatedStringHandler.AppendFormatted(num3, _003CModule_003E.smethod_4<string>(-2047449670));
					num = -997293700;
					continue;
				case 46u:
				{
					int num42;
					if (!_assisting)
					{
						num = -1080757757;
						num42 = -1080757757;
					}
					else
					{
						num = -1821705155;
						num42 = -1821705155;
					}
					continue;
				}
				case 45u:
					Lift();
					num = ((int)num2 * -1805803805) ^ 0x57AE5EFF;
					continue;
				case 43u:
					Stop(_003CModule_003E.smethod_2<string>(-797032782));
					num = -1442817837;
					continue;
				case 42u:
				{
					int num33;
					int num34;
					if (_assisting)
					{
						num33 = 369981195;
						num34 = 369981195;
					}
					else
					{
						num33 = 1052775511;
						num34 = 1052775511;
					}
					num = num33 ^ (int)(num2 * 1375060906);
					continue;
				}
				case 40u:
					Stop(_003CModule_003E.smethod_5<string>(298653300));
					num = -1621447978;
					continue;
				case 39u:
					defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(39, 3);
					defaultInterpolatedStringHandler2.AppendLiteral(_003CModule_003E.smethod_6<string>(1710568563));
					num = -2083664699;
					continue;
				case 36u:
				{
					int num15;
					int num16;
					if (_assisting)
					{
						num15 = 715789867;
						num16 = 715789867;
					}
					else
					{
						num15 = 40640859;
						num16 = 40640859;
					}
					num = num15 ^ (int)(num2 * 1708344487);
					continue;
				}
				case 35u:
					_missed = 0;
					num = -185240870;
					continue;
				case 34u:
					TacMouseKeeper.Diag(defaultInterpolatedStringHandler.ToStringAndClear());
					num = (int)(num2 * 1040988402) ^ -1825021697;
					continue;
				case 33u:
					defaultInterpolatedStringHandler2.AppendFormatted(num3, _003CModule_003E.smethod_2<string>(-370612312));
					defaultInterpolatedStringHandler2.AppendLiteral(_003CModule_003E.smethod_5<string>(117285952));
					defaultInterpolatedStringHandler2.AppendFormatted(_used, _003CModule_003E.smethod_2<string>(-370612312));
					defaultInterpolatedStringHandler2.AppendLiteral(_003CModule_003E.smethod_2<string>(-126639481));
					defaultInterpolatedStringHandler2.AppendFormatted(_viewNote);
					TacMouseKeeper.Diag(defaultInterpolatedStringHandler2.ToStringAndClear());
					num = -408722382;
					continue;
				case 32u:
					defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_4<string>(-834714006));
					num = -781058114;
					continue;
				case 31u:
				{
					int num41;
					if (!_assisting)
					{
						num = -1621447978;
						num41 = -1621447978;
					}
					else
					{
						num = -1189334364;
						num41 = -1189334364;
					}
					continue;
				}
				case 30u:
				{
					int num37;
					int num38;
					if (TacMouseKeeper.InGame)
					{
						num37 = -732469882;
						num38 = -732469882;
					}
					else
					{
						num37 = -375176421;
						num38 = -375176421;
					}
					num = num37 ^ (int)(num2 * 1490228189);
					continue;
				}
				case 29u:
				{
					int num28;
					int num29;
					if (!_assisting)
					{
						num28 = -638878372;
						num29 = -638878372;
					}
					else
					{
						num28 = -126106113;
						num29 = -126106113;
					}
					num = num28 ^ (int)(num2 * 1309516447);
					continue;
				}
				case 28u:
				{
					int num25;
					if (!View(tickCount, out view))
					{
						num = -1953761118;
						num25 = -1953761118;
					}
					else
					{
						num = -1646370627;
						num25 = -1646370627;
					}
					continue;
				}
				case 27u:
				{
					int num19;
					int num20;
					if (_seen != 0)
					{
						num19 = -2025335943;
						num20 = -2025335943;
					}
					else
					{
						num19 = -1227286469;
						num20 = -1227286469;
					}
					num = num19 ^ ((int)num2 * -1597778261);
					continue;
				}
				case 25u:
					num3 = GiveUpScore(view, tickCount);
					num = -705461267;
					continue;
				case 24u:
					_suppressed = false;
					num = (int)((num2 * 484897609) ^ 0x32F63368);
					continue;
				case 23u:
					_seen = 0;
					num = -469288698;
					continue;
				case 22u:
				{
					int num10;
					int num11;
					if (_seen >= 2)
					{
						num10 = 446770814;
						num11 = 446770814;
					}
					else
					{
						num10 = 295070597;
						num11 = 295070597;
					}
					num = num10 ^ (int)(num2 * 789593909);
					continue;
				}
				case 21u:
				{
					int num6;
					int num7;
					if (CursorShowing())
					{
						num6 = -287342282;
						num7 = -287342282;
					}
					else
					{
						num6 = -285744465;
						num7 = -285744465;
					}
					num = num6 ^ (int)(num2 * 361646358);
					continue;
				}
				case 20u:
					Start(view, tickCount);
					num = -699014578;
					continue;
				case 19u:
				{
					int num39;
					int num40;
					if (!_assisting)
					{
						num39 = 729965781;
						num40 = 729965781;
					}
					else
					{
						num39 = 1384253171;
						num40 = 1384253171;
					}
					num = num39 ^ ((int)num2 * -1410364517);
					continue;
				}
				case 18u:
					_suppressed = false;
					num = ((int)num2 * -2019109634) ^ -1970097270;
					continue;
				case 17u:
				{
					int num35;
					int num36;
					if (tickCount - _settingsAt <= 5000L)
					{
						num35 = -45549352;
						num36 = -45549352;
					}
					else
					{
						num35 = -1051552094;
						num36 = -1051552094;
					}
					num = num35 ^ (int)(num2 * 1113124574);
					continue;
				}
				case 16u:
					Refresh(tickCount);
					num = (int)(num2 * 2023237131) ^ -260873114;
					continue;
				case 15u:
				{
					int num32;
					if (_suppressed)
					{
						num = -1395724895;
						num32 = -1395724895;
					}
					else
					{
						num = -1352153373;
						num32 = -1352153373;
					}
					continue;
				}
				case 14u:
				{
					int num26;
					int num27;
					if (!TacMouseKeeper.Owner())
					{
						num26 = 1392713635;
						num27 = 1392713635;
					}
					else
					{
						num26 = 1677918953;
						num27 = 1677918953;
					}
					num = num26 ^ (int)(num2 * 1195501576);
					continue;
				}
				case 13u:
				{
					int num24;
					if (TacMouseKeeper.TacInFront())
					{
						num = -1860025273;
						num24 = -1860025273;
					}
					else
					{
						num = -463979199;
						num24 = -463979199;
					}
					continue;
				}
				case 12u:
				{
					int num21;
					if (!_assisting)
					{
						num = -1983319817;
						num21 = -1983319817;
					}
					else
					{
						num = -2056041760;
						num21 = -2056041760;
					}
					continue;
				}
				case 11u:
				{
					int num18;
					if (TacMouseKeeper.FencedToTac())
					{
						num = -1660132577;
						num18 = -1660132577;
					}
					else
					{
						num = -1207058312;
						num18 = -1207058312;
					}
					continue;
				}
				case 10u:
				{
					int num17;
					if (_enabled)
					{
						num = -1475949278;
						num17 = -1475949278;
					}
					else
					{
						num = -2087647405;
						num17 = -2087647405;
					}
					continue;
				}
				case 9u:
				{
					int num13;
					int num14;
					if (tickCount - _askedAt <= 1500L)
					{
						num13 = 292029042;
						num14 = 292029042;
					}
					else
					{
						num13 = 356983980;
						num14 = 356983980;
					}
					num = num13 ^ ((int)num2 * -1612379118);
					continue;
				}
				case 8u:
					Stop(_003CModule_003E.smethod_2<string>(1583298273));
					num = -1612519425;
					continue;
				case 7u:
				{
					int num8;
					int num9;
					if (_seen >= 2)
					{
						num8 = -1125746279;
						num9 = -1125746279;
					}
					else
					{
						num8 = -977487759;
						num9 = -977487759;
					}
					num = num8 ^ (int)(num2 * 1302295600);
					continue;
				}
				case 6u:
					Stop(_003CModule_003E.smethod_6<string>(399501934));
					num = -1257827356;
					continue;
				case 3u:
					_seen = 0;
					num = -918372980;
					continue;
				case 1u:
				{
					int num4;
					int num5;
					if (num3 >= 0.7)
					{
						num4 = 1779944414;
						num5 = 1779944414;
					}
					else
					{
						num4 = 923683255;
						num5 = 923683255;
					}
					num = num4 ^ (int)(num2 * 84029087);
					continue;
				}
				default:
					return;
				case 5u:
					break;
				case 0u:
					return;
				case 2u:
					return;
				case 4u:
					return;
				case 26u:
					return;
				case 37u:
					return;
				case 38u:
					return;
				case 41u:
					return;
				case 44u:
					return;
				case 50u:
					return;
				case 55u:
					return;
				}
				break;
			}
		}
	}

	private static void Refresh(long now)
	{
		_settingsAt = now;
		ProKeymapSettings proKeymapSettings = TacProKeymap.Load();
		string[] array2 = default;
		int num15 = default;
		ProAction proAction = default;
		HashSet<uint> hashSet = default;
		TacScalePreset? lastPicture = default;
		TacHudFamily? tacHudFamily = default;
		TacScalePreset picture = default;
		TacDisplayState tacDisplayState = default;
		double[] array = default;
		while (true)
		{
			int num = -1755624043;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -533135503)) % 13)
				{
				case 12u:
				{
					string id = array2[num15];
					proAction = ProKeys.Actions.FirstOrDefault((ProAction a) => a.Id == id);
					num = -1150109130;
					continue;
				}
				case 11u:
					hashSet = new HashSet<uint> { 9u, 73u, 27u, 77u };
					array2 = new string[3]
					{
						_003CModule_003E.smethod_2<string>(-1192690656),
						_003CModule_003E.smethod_5<string>(-901242805),
						_003CModule_003E.smethod_6<string>(-700636806)
					};
					num = -1896997535;
					continue;
				case 10u:
					_enabled = proKeymapSettings.KnockCamera;
					lastPicture = proKeymapSettings.LastPicture;
					num = ((int)num2 * -313923668) ^ -1869661659;
					continue;
				case 9u:
					num = (int)(num2 * 182026932) ^ -348612099;
					continue;
				case 8u:
					num15++;
					num = -1237843987;
					continue;
				case 7u:
					num15 = 0;
					num = (int)((num2 * 336857890) ^ 0x773AB545);
					continue;
				case 6u:
					_family = tacHudFamily ?? TacHudFamily.Sharp;
					num = ((int)num2 * -1156290294) ^ -1062082347;
					continue;
				case 4u:
				{
					int num17;
					int num18;
					if ((object)proAction != null)
					{
						num17 = 399391927;
						num18 = 399391927;
					}
					else
					{
						num17 = 1020081226;
						num18 = 1020081226;
					}
					num = num17 ^ ((int)num2 * -1001229422);
					continue;
				}
				case 3u:
					hashSet.Add((uint)ProKeys.KeyOf(proKeymapSettings, proAction));
					num = ((int)num2 * -1917225525) ^ 0x3E9E6DC;
					continue;
				case 2u:
					picture = lastPicture ?? TacScalePreset.P2K;
					tacHudFamily = TacPicture.FamilyOf(picture);
					num = ((int)num2 * -1249907549) ^ -231203110;
					continue;
				case 1u:
				{
					int num16;
					if (num15 < array2.Length)
					{
						num = -408637440;
						num16 = -408637440;
					}
					else
					{
						num = -889506746;
						num16 = -889506746;
					}
					continue;
				}
				case 5u:
					break;
				default:
					_menuKeys = hashSet;
					try
					{
						TacEnvironment tacEnvironment = TacEnvironment.TryLocate();
						while (true)
						{
							IL_033a:
							int num3 = -1932049632;
							while (true)
							{
								switch ((num2 = (uint)(num3 ^ -533135503)) % 8)
								{
								case 7u:
									_beta = TacStore.KeepsAndroid(tacEnvironment);
									tacDisplayState = new TacConfigStore(tacEnvironment).Read();
									num3 = (int)((num2 * 879591940) ^ 0x1EFE6917);
									continue;
								case 5u:
									_config = (W: tacDisplayState.Width, H: tacDisplayState.Height);
									num3 = ((int)num2 * -1627047307) ^ 0x44563126;
									continue;
								case 3u:
								{
									int num8;
									int num9;
									if (tacDisplayState.Width > 0)
									{
										num8 = -1251912359;
										num9 = -1251912359;
									}
									else
									{
										num8 = -501829497;
										num9 = -501829497;
									}
									num3 = num8 ^ (int)(num2 * 1297054104);
									continue;
								}
								case 2u:
								{
									int num6;
									int num7;
									if (tacDisplayState == null)
									{
										num6 = 58179097;
										num7 = 58179097;
									}
									else
									{
										num6 = 168547780;
										num7 = 168547780;
									}
									num3 = num6 ^ ((int)num2 * -983931961);
									continue;
								}
								case 1u:
								{
									int num10;
									int num11;
									if (tacEnvironment == null)
									{
										num10 = -2021638199;
										num11 = -2021638199;
									}
									else
									{
										num10 = -1651642480;
										num11 = -1651642480;
									}
									num3 = num10 ^ (int)(num2 * 1639369382);
									continue;
								}
								case 0u:
								{
									int num4;
									int num5;
									if (tacDisplayState.Height > 0)
									{
										num4 = -912540140;
										num5 = -912540140;
									}
									else
									{
										num4 = -143132785;
										num5 = -143132785;
									}
									num3 = num4 ^ (int)(num2 * 787137738);
									continue;
								}
								default:
									goto end_IL_0308;
								case 4u:
									break;
								case 6u:
									goto end_IL_0308;
								}
								goto IL_033a;
								continue;
								end_IL_0308:
								break;
							}
							break;
						}
					}
					catch
					{
					}
					_hud = TacPicture.HudScale(picture, _config.W, _config.H, _beta);
					while (true)
					{
						int num12 = -1530890650;
						while (true)
						{
							switch ((num2 = (uint)(num12 ^ -533135503)) % 5)
							{
							case 2u:
								_sizes = array;
								_found = 0.0;
								num12 = (int)(num2 * 1442402914) ^ -1844812969;
								continue;
							case 1u:
							{
								array = PlNative.KnockSizes(picture, TacPicture.KnockFirstSize(picture, _config.W, _config.H, _beta));
								int num13;
								int num14;
								if (array.SequenceEqual(_sizes))
								{
									num13 = -1220033599;
									num14 = -1220033599;
								}
								else
								{
									num13 = -1834012434;
									num14 = -1834012434;
								}
								num12 = num13 ^ ((int)num2 * -1013587004);
								continue;
							}
							case 0u:
								_used = array[0];
								num12 = ((int)num2 * -1777012354) ^ -2031296675;
								continue;
							default:
								return;
							case 3u:
								break;
							case 4u:
								return;
							}
							break;
						}
					}
				}
				break;
			}
		}
	}

	private static bool View(long now, out Rect view)
	{
		string text = default;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = default;
		int num16 = default;
		Rect rect = default;
		double num7 = default;
		int num3 = default;
		Rect best = default;
		nint num15 = default;
		long bestArea = default;
		long clientArea = default;
		int num10 = default;
		(int, int) config = default;
		double num4 = default;
		Point point = default;
		Point p = default;
		int num9 = default;
		double num8 = default;
		Rect rect2 = default;
		Rect rect3 = default;
		string value = default;
		while (true)
		{
			int num = -1796561081;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -365886181)) % 51)
				{
				case 50u:
					TacMouseKeeper.Diag(_003CModule_003E.smethod_2<string>(-735507590) + text);
					num = -2009344750;
					continue;
				case 49u:
					defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_4<string>(115695724));
					num = -99370003;
					continue;
				case 48u:
					num16 = rect.Left + (int)((num7 - (double)num3) / 2.0);
					num = ((int)num2 * -1344460884) ^ 0x673BE0A8;
					continue;
				case 47u:
					best = default;
					EnumChildWindows(num15, (nint h, nint _) =>
					{
						if (IsWindowVisible(h))
						{
							long num30 = default;
							Rect rect4 = default;
							while (true)
							{
								int num28 = -1497183748;
								while (true)
								{
									uint num29;
									switch ((num29 = (uint)(num28 ^ -1300359041)) % 7)
									{
									case 6u:
									{
										int num35;
										int num36;
										if (num30 <= bestArea)
										{
											num35 = 801116446;
											num36 = 801116446;
										}
										else
										{
											num35 = 29758161;
											num36 = 29758161;
										}
										num28 = num35 ^ (int)(num29 * 587761651);
										continue;
									}
									case 5u:
									{
										int num33;
										int num34;
										if (!GetWindowRect(h, out rect4))
										{
											num33 = -2079108851;
											num34 = -2079108851;
										}
										else
										{
											num33 = -2009424925;
											num34 = -2009424925;
										}
										num28 = num33 ^ ((int)num29 * -814935887);
										continue;
									}
									case 3u:
										num30 = (long)(rect4.Right - rect4.Left) * (long)(rect4.Bottom - rect4.Top);
										num28 = ((int)num29 * -47142364) ^ -1867585821;
										continue;
									case 1u:
										bestArea = num30;
										best = rect4;
										num28 = (int)((num29 * 510843291) ^ 0x20B3F382);
										continue;
									case 0u:
									{
										int num31;
										int num32;
										if (num30 * 10L < clientArea * 3L)
										{
											num31 = -1139572370;
											num32 = -1139572370;
										}
										else
										{
											num31 = -31668069;
											num32 = -31668069;
										}
										num28 = num31 ^ ((int)num29 * -2092054328);
										continue;
									}
									case 2u:
										break;
									default:
										goto end_IL_011e;
									}
									break;
								}
								continue;
								end_IL_011e:
								break;
							}
						}
						return true;
					}, IntPtr.Zero);
					num = ((int)num2 * -691952973) ^ -742631978;
					continue;
				case 46u:
					num10 = (int)Math.Round((double)config.Item2 * num4);
					num = ((int)num2 * -401198468) ^ 0x238BD15E;
					continue;
				case 45u:
					point.Y = 0;
					p = point;
					num = (int)((num2 * 775274029) ^ 0x30EDC96A);
					continue;
				case 44u:
					num9 = rect.Top + (int)((num8 - (double)num10) / 2.0);
					num = ((int)num2 * -1340485211) ^ -1299882668;
					continue;
				case 43u:
					num4 = Math.Min(num7 / (double)config.Item1, num8 / (double)config.Item2);
					num = (int)((num2 * 1387835005) ^ 0x1E8797C3);
					continue;
				case 42u:
					defaultInterpolatedStringHandler.AppendFormatted(rect.Right - rect.Left);
					defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_2<string>(418390518));
					defaultInterpolatedStringHandler.AppendFormatted(rect.Bottom - rect.Top);
					num = -1194361937;
					continue;
				case 41u:
					rect = rect2;
					num = (int)((num2 * 1321331925) ^ 0x2848FB03);
					continue;
				case 40u:
				{
					int num24;
					int num25;
					if (!(text != _viewNote))
					{
						num24 = -66453570;
						num25 = -66453570;
					}
					else
					{
						num24 = -864354252;
						num25 = -864354252;
					}
					num = num24 ^ (int)(num2 * 1114962058);
					continue;
				}
				case 39u:
					config = _config;
					num = -700418665;
					continue;
				case 38u:
				{
					int num19;
					int num20;
					if (now - _viewAt < 2000L)
					{
						num19 = 2086005412;
						num20 = 2086005412;
					}
					else
					{
						num19 = 373780082;
						num20 = 373780082;
					}
					num = num19 ^ ((int)num2 * -272546231);
					continue;
				}
				case 36u:
					rect2.Left = num16;
					num = ((int)num2 * -1044362361) ^ 0x6AB43E2B;
					continue;
				case 35u:
					defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_3<string>(1120050138));
					num = -270756112;
					continue;
				case 34u:
					ClientToScreen(num15, ref p);
					rect2 = new Rect
					{
						Left = p.X
					};
					num = ((int)num2 * -1971806866) ^ -1650936740;
					continue;
				case 33u:
				{
					int num11;
					int num12;
					if (config.Item2 > 0)
					{
						num11 = 1134782952;
						num12 = 1134782952;
					}
					else
					{
						num11 = 389511396;
						num12 = 389511396;
					}
					num = num11 ^ ((int)num2 * -2099209017);
					continue;
				}
				case 32u:
					num8 = rect.Bottom - rect.Top;
					num = (int)(num2 * 912753766) ^ -1736347599;
					continue;
				case 31u:
					bestArea = 0L;
					num = ((int)num2 * -906989147) ^ 0x3DCD50E0;
					continue;
				case 30u:
					text = defaultInterpolatedStringHandler.ToStringAndClear();
					num = ((int)num2 * -290818918) ^ 0x6472290D;
					continue;
				case 29u:
				{
					int num26;
					int num27;
					if (!GetClientRect(num15, out rect3))
					{
						num26 = -740210658;
						num27 = -740210658;
					}
					else
					{
						num26 = -354894369;
						num27 = -354894369;
					}
					num = num26 ^ (int)(num2 * 1116511306);
					continue;
				}
				case 28u:
					rect2.Bottom = num9 + num10;
					num = ((int)num2 * -612955980) ^ 0x5F6EC1B;
					continue;
				case 27u:
					defaultInterpolatedStringHandler.AppendFormatted(rect.Top);
					defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_5<string>(-1032135302));
					num = -553166972;
					continue;
				case 26u:
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(6, 5);
					defaultInterpolatedStringHandler.AppendFormatted(value);
					num = -1537745777;
					continue;
				case 25u:
					point.X = 0;
					num = ((int)num2 * -1884660996) ^ -318082;
					continue;
				case 24u:
					rect = best;
					num = ((int)num2 * -2002388614) ^ 0x7A50E2A;
					continue;
				case 23u:
					_viewNote = text;
					num = ((int)num2 * -1336553087) ^ 0x400ECFA7;
					continue;
				case 22u:
					view = rect;
					num = (int)(num2 * 1961773761) ^ -57211030;
					continue;
				case 21u:
				{
					value = _003CModule_003E.smethod_3<string>(-1958438977);
					int num23;
					if (bestArea <= 0L)
					{
						num = -1516481431;
						num23 = -1516481431;
					}
					else
					{
						num = -1005122897;
						num23 = -1005122897;
					}
					continue;
				}
				case 20u:
					clientArea = (long)rect3.Right * (long)rect3.Bottom;
					num = (int)(num2 * 445521082) ^ -72437853;
					continue;
				case 19u:
					_view = rect;
					num = -646167391;
					continue;
				case 17u:
				{
					int num21;
					int num22;
					if (config.Item1 <= 0)
					{
						num21 = -2089775265;
						num22 = -2089775265;
					}
					else
					{
						num21 = -1944259402;
						num22 = -1944259402;
					}
					num = num21 ^ ((int)num2 * -1293661960);
					continue;
				}
				case 15u:
					rect2.Top = p.Y;
					rect2.Right = p.X + rect3.Right;
					num = ((int)num2 * -1537579032) ^ -1804463167;
					continue;
				case 14u:
					value = _003CModule_003E.smethod_6<string>(-971900503);
					num = -1516481431;
					continue;
				case 13u:
				{
					num15 = TacMouseKeeper.TacMainWindow();
					int num17;
					int num18;
					if (num15 == IntPtr.Zero)
					{
						num17 = -256101908;
						num18 = -256101908;
					}
					else
					{
						num17 = -381957608;
						num18 = -381957608;
					}
					num = num17 ^ (int)(num2 * 880400649);
					continue;
				}
				case 12u:
					defaultInterpolatedStringHandler.AppendFormatted(rect.Left);
					num = (int)((num2 * 874035216) ^ 0xBB014F9);
					continue;
				case 11u:
					rect2.Top = num9;
					rect2.Right = num16 + num3;
					num = ((int)num2 * -1835608411) ^ 0x21B8C426;
					continue;
				case 10u:
					point = default;
					num = -682133026;
					continue;
				case 7u:
					num7 = rect.Right - rect.Left;
					num = ((int)num2 * -288801732) ^ -1770689989;
					continue;
				case 6u:
					rect2 = default;
					num = (int)((num2 * 466155061) ^ 0x3057D609);
					continue;
				case 5u:
				{
					int num13;
					int num14;
					if (rect.Right - rect.Left <= 200)
					{
						num13 = 407946716;
						num14 = 407946716;
					}
					else
					{
						num13 = 696028475;
						num14 = 696028475;
					}
					num = num13 ^ (int)(num2 * 1040898974);
					continue;
				}
				case 4u:
					rect = rect2;
					num = (int)(num2 * 1243322191) ^ -1897836931;
					continue;
				case 3u:
					_viewAt = now;
					view = default;
					num = -2061452497;
					continue;
				case 2u:
				{
					int num5;
					int num6;
					if (_view.Right > _view.Left)
					{
						num5 = -1068754023;
						num6 = -1068754023;
					}
					else
					{
						num5 = -1497514200;
						num6 = -1497514200;
					}
					num = num5 ^ (int)(num2 * 709995042);
					continue;
				}
				case 1u:
					num3 = (int)Math.Round((double)config.Item1 * num4);
					num = ((int)num2 * -659929521) ^ 0x37E58B4E;
					continue;
				case 0u:
					rect2.Bottom = p.Y + rect3.Bottom;
					num = (int)((num2 * 875471933) ^ 0x483D2465);
					continue;
				case 18u:
					break;
				case 8u:
					return false;
				case 9u:
					view = _view;
					return true;
				case 16u:
					return rect.Bottom - rect.Top > 150;
				default:
					return false;
				}
				break;
			}
		}
	}

	internal static bool GameView(out (int Left, int Top, int Width, int Height) view, out TacHudFamily family, out double hud)
	{
		long tickCount = Environment.TickCount64;
		if (tickCount - _settingsAt > 5000L)
		{
			goto IL_002f;
		}
		goto IL_0055;
		IL_002f:
		int num = -258037854;
		goto IL_0034;
		IL_0034:
		while (true)
		{
			uint num2;
			switch ((num2 = (uint)(num ^ -1003187095)) % 4)
			{
			case 3u:
				Refresh(tickCount);
				num = ((int)num2 * -1644027381) ^ 0x474204E1;
				continue;
			case 0u:
				break;
			case 1u:
				goto IL_0055;
			default:
			{
				bool result = View(tickCount, out var view2);
				view = (Left: view2.Left, Top: view2.Top, Width: view2.Right - view2.Left, Height: view2.Bottom - view2.Top);
				return result;
			}
			}
			break;
		}
		goto IL_002f;
		IL_0055:
		family = _family;
		hud = _hud;
		num = -1392901393;
		goto IL_0034;
	}

	private static double GiveUpScore(Rect view, long now)
	{
		double num;
		if (!(_found <= 0.0))
		{
			num = _found;
			goto IL_042c;
		}
		goto IL_05b2;
		IL_05b2:
		int num2 = -1193978871;
		goto IL_0507;
		IL_042c:
		double num3 = num;
		double num4 = ScoreAt(view, num3);
		num2 = -1780674406;
		goto IL_0507;
		IL_0507:
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = default;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = default;
		double num11 = default;
		double num13 = default;
		int num8 = default;
		double num12 = default;
		double[] sizes = default;
		while (true)
		{
			uint num5;
			switch ((num5 = (uint)(num2 ^ -2075953085)) % 38)
			{
			case 37u:
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(38, 3);
				num2 = ((int)num5 * -1314725978) ^ 0x7E1165F1;
				continue;
			case 36u:
				TacMouseKeeper.Diag(defaultInterpolatedStringHandler2.ToStringAndClear());
				num2 = (int)(num5 * 1331907828) ^ -1643510679;
				continue;
			case 35u:
				_nearAt = now;
				num2 = (int)(num5 * 729592646) ^ -1977011160;
				continue;
			case 34u:
				defaultInterpolatedStringHandler.AppendFormatted(num11, _003CModule_003E.smethod_5<string>(1615676378));
				num2 = -1840657914;
				continue;
			case 33u:
				defaultInterpolatedStringHandler2.AppendFormatted(_sizes[0], _003CModule_003E.smethod_2<string>(-370612312));
				defaultInterpolatedStringHandler2.AppendLiteral(_003CModule_003E.smethod_5<string>(-1834158998));
				num2 = -547175311;
				continue;
			case 32u:
				num11 = num13;
				num2 = ((int)num5 * -524776846) ^ -840335651;
				continue;
			case 31u:
			{
				int num22;
				int num23;
				if (now - _scanAt >= 300L)
				{
					num22 = -714933835;
					num23 = -714933835;
				}
				else
				{
					num22 = -962917018;
					num23 = -962917018;
				}
				num2 = num22 ^ ((int)num5 * -586324643);
				continue;
			}
			case 30u:
				num8 = 0;
				num2 = (int)((num5 * 133018455) ^ 0x7AE12304);
				continue;
			case 29u:
				num11 = num3;
				num2 = ((int)num5 * -2063499946) ^ -1781834477;
				continue;
			case 28u:
				defaultInterpolatedStringHandler2.AppendLiteral(_003CModule_003E.smethod_3<string>(-850464397));
				num2 = -988793696;
				continue;
			case 27u:
				num4 = num12;
				num2 = (int)(num5 * 1132183291) ^ -15194618;
				continue;
			case 26u:
				defaultInterpolatedStringHandler.AppendFormatted(num4, _003CModule_003E.smethod_4<string>(-2047449670));
				num2 = -54594789;
				continue;
			case 25u:
				sizes = _sizes;
				num2 = (int)(num5 * 492327815) ^ -174858746;
				continue;
			case 24u:
				defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_4<string>(2047854194));
				num2 = -751494507;
				continue;
			case 23u:
			{
				num12 = ScoreAt(view, num13);
				int num14;
				int num15;
				if (num12 <= num4)
				{
					num14 = 1283201443;
					num15 = 1283201443;
				}
				else
				{
					num14 = 1061677514;
					num15 = 1061677514;
				}
				num2 = num14 ^ ((int)num5 * -1009735474);
				continue;
			}
			case 21u:
			{
				int num24;
				int num25;
				if (now - _nearAt > 30000L)
				{
					num24 = -266426377;
					num25 = -266426377;
				}
				else
				{
					num24 = -1884539834;
					num25 = -1884539834;
				}
				num2 = num24 ^ ((int)num5 * -510278153);
				continue;
			}
			case 20u:
			{
				int num20;
				int num21;
				if (num4 < 0.45)
				{
					num20 = -1270070845;
					num21 = -1270070845;
				}
				else
				{
					num20 = -292836832;
					num21 = -292836832;
				}
				num2 = num20 ^ ((int)num5 * -1023439460);
				continue;
			}
			case 19u:
				defaultInterpolatedStringHandler2.AppendLiteral(_003CModule_003E.smethod_5<string>(124168714));
				num2 = -1088035370;
				continue;
			case 18u:
				_found = num11;
				defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(60, 2);
				num2 = ((int)num5 * -924618476) ^ -1958286422;
				continue;
			case 17u:
				break;
			case 16u:
			{
				int num18;
				int num19;
				if (num4 >= 0.7)
				{
					num18 = -1629843405;
					num19 = -1629843405;
				}
				else
				{
					num18 = -31053146;
					num19 = -31053146;
				}
				num2 = num18 ^ ((int)num5 * -1181236421);
				continue;
			}
			case 15u:
				defaultInterpolatedStringHandler2.AppendFormatted(num11, _003CModule_003E.smethod_4<string>(-2047449670));
				num2 = -1157743027;
				continue;
			case 14u:
			{
				_used = num11;
				int width = view.Right - view.Left;
				int height = view.Bottom - view.Top;
				_reach = PlNative.KnockSpot(width, height, _family, _used).Reach;
				num2 = -29875759;
				continue;
			}
			case 13u:
				defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_3<string>(-1938086336));
				defaultInterpolatedStringHandler.AppendFormatted(_viewNote);
				TacMouseKeeper.Diag(defaultInterpolatedStringHandler.ToStringAndClear());
				num2 = -2088213789;
				continue;
			case 12u:
			{
				int num16;
				int num17;
				if (_found == num11)
				{
					num16 = 135800569;
					num17 = 135800569;
				}
				else
				{
					num16 = 787274647;
					num17 = 787274647;
				}
				num2 = num16 ^ ((int)num5 * -1379602474);
				continue;
			}
			case 11u:
			{
				int num9;
				int num10;
				if (_sizes.Length <= 1)
				{
					num9 = 1300445710;
					num10 = 1300445710;
				}
				else
				{
					num9 = 941402057;
					num10 = 941402057;
				}
				num2 = num9 ^ ((int)num5 * -1998917623);
				continue;
			}
			case 10u:
				num8++;
				num2 = -124639338;
				continue;
			case 8u:
				goto IL_03ea;
			case 7u:
				num2 = ((int)num5 * -183781607) ^ -405676467;
				continue;
			case 6u:
				goto end_IL_0507;
			case 5u:
			{
				int num6;
				int num7;
				if (!_assisting)
				{
					num6 = 1162181876;
					num7 = 1162181876;
				}
				else
				{
					num6 = 518486181;
					num7 = 518486181;
				}
				num2 = num6 ^ ((int)num5 * -2006043116);
				continue;
			}
			case 4u:
				goto IL_046b;
			case 3u:
				_scanAt = now;
				num2 = (int)((num5 * 1655346317) ^ 0x6AA91BB1);
				continue;
			case 2u:
				defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_3<string>(697539252));
				num2 = -862871775;
				continue;
			case 1u:
				goto IL_04be;
			case 0u:
				goto IL_04e3;
			case 9u:
				goto IL_05b2;
			default:
				return num4;
			}
			int num26;
			if (num8 >= sizes.Length)
			{
				num2 = -1088521911;
				num26 = -1088521911;
			}
			else
			{
				num2 = -2040414582;
				num26 = -2040414582;
			}
			continue;
			IL_04e3:
			int num27;
			if (!(num12 >= 0.7))
			{
				num2 = -1808422791;
				num27 = -1808422791;
			}
			else
			{
				num2 = -1088521911;
				num27 = -1088521911;
			}
			continue;
			IL_046b:
			int num28;
			if (num4 < 0.7)
			{
				num2 = -1957284927;
				num28 = -1957284927;
			}
			else
			{
				num2 = -1123857257;
				num28 = -1123857257;
			}
			continue;
			IL_03ea:
			int num29;
			if (num4 >= 0.7)
			{
				num2 = -2088213789;
				num29 = -2088213789;
			}
			else
			{
				num2 = -1442888773;
				num29 = -1442888773;
			}
			continue;
			IL_04be:
			num13 = sizes[num8];
			int num30;
			if (num13 == num3)
			{
				num2 = -1808422791;
				num30 = -1808422791;
			}
			else
			{
				num2 = -1474506750;
				num30 = -1474506750;
			}
			continue;
			end_IL_0507:
			break;
		}
		num = _sizes[0];
		goto IL_042c;
	}

	private static double ScoreAt(Rect view, double hud)
	{
		int width = view.Right - view.Left;
		int height = view.Bottom - view.Top;
		var (num, num2, num3) = PlNative.KnockSpot(width, height, _family, hud);
		byte[] array = default;
		int num7 = default;
		int num12 = default;
		int num8 = default;
		byte[] array2 = default;
		int num6 = default;
		while (true)
		{
			int num4 = 1906636250;
			while (true)
			{
				uint num5;
				switch ((num5 = (uint)(num4 ^ 0x1DDFAFEC)) % 16)
				{
				case 14u:
				{
					int num15;
					if (!AllBlack(array))
					{
						num4 = 2117468662;
						num15 = 2117468662;
					}
					else
					{
						num4 = 2133787551;
						num15 = 2133787551;
					}
					continue;
				}
				case 12u:
					num7 = view.Left + (int)num - num12;
					num8 = view.Top + (int)num2 - num12;
					num4 = ((int)num5 * -1294400832) ^ -1821043308;
					continue;
				case 11u:
				{
					int num16;
					int num17;
					if (array2 != null)
					{
						num16 = 1116382190;
						num17 = 1116382190;
					}
					else
					{
						num16 = 2004876805;
						num17 = 2004876805;
					}
					num4 = num16 ^ ((int)num5 * -794812023);
					continue;
				}
				case 10u:
				{
					int num11;
					if (!_blackLogged)
					{
						num4 = 304614715;
						num11 = 304614715;
					}
					else
					{
						num4 = 726763697;
						num11 = 726763697;
					}
					continue;
				}
				case 9u:
					array = Grab(num7, num8, num6, num6);
					num4 = ((int)num5 * -1722667704) ^ -208585338;
					continue;
				case 8u:
					num6 = num12 * 2;
					num4 = ((int)num5 * -496928851) ^ 0x7D94794D;
					continue;
				case 7u:
				{
					int num13;
					int num14;
					if (AllBlack(array))
					{
						num13 = -1438035835;
						num14 = -1438035835;
					}
					else
					{
						num13 = -1946377331;
						num14 = -1946377331;
					}
					num4 = num13 ^ (int)(num5 * 874791716);
					continue;
				}
				case 6u:
					num12 = (int)Math.Ceiling(num3 * 1.25) + TacKnockLook.SearchRadius(num3) + 3;
					num4 = ((int)num5 * -2113643279) ^ 0x228FDBF6;
					continue;
				case 5u:
					_blackLogged = true;
					TacMouseKeeper.Diag(_003CModule_003E.smethod_6<string>(1635643681));
					num4 = 726763697;
					continue;
				case 3u:
					array2 = MonitorGrab(num7, num8, num6);
					num4 = ((int)num5 * -2046227695) ^ 0x54569D4;
					continue;
				case 2u:
				{
					int num9;
					int num10;
					if (array != null)
					{
						num9 = 559029844;
						num10 = 559029844;
					}
					else
					{
						num9 = 758964069;
						num10 = 758964069;
					}
					num4 = num9 ^ ((int)num5 * -1629332701);
					continue;
				}
				case 1u:
					array = array2;
					num4 = (int)((num5 * 1604568868) ^ 0x156ABD68);
					continue;
				case 0u:
					num4 = ((int)num5 * -1834771653) ^ -2135449455;
					continue;
				case 4u:
					break;
				default:
					return PlNative.KnockScore(array, num6 * 4, num6, num6, (double)view.Left + num - (double)num7, (double)view.Top + num2 - (double)num8, num3);
				case 15u:
					return -1.0;
				}
				break;
			}
		}
	}

	private static byte[]? MonitorGrab(int x, int y, int size)
	{
		byte[] result = default;
		try
		{
			TacMonitorCopy monitor = _monitor;
			byte[] array = default;
			int frames = default;
			string error = default;
			(int, int, int) monitorArea = default;
			string why = default;
			int num25 = default;
			int num3 = default;
			while (true)
			{
				IL_04a9:
				int num = -1159547144;
				while (true)
				{
					uint num2;
					object obj;
					switch ((num2 = (uint)(num ^ -1403713329)) % 33)
					{
					case 31u:
						array = new byte[size * size * 4];
						num = -1615812838;
						continue;
					case 30u:
					{
						int num6;
						int num7;
						if (y + size > monitor.Top + monitor.Height)
						{
							num6 = -1351587372;
							num7 = -1351587372;
						}
						else
						{
							num6 = -310684184;
							num7 = -310684184;
						}
						num = num6 ^ ((int)num2 * -1818176352);
						continue;
					}
					case 29u:
					{
						int num23;
						int num24;
						if (_monitor.Grab(x, y, size, size, array, 0, out long _, out frames, out error))
						{
							num23 = 328564193;
							num24 = 328564193;
						}
						else
						{
							num23 = 611347817;
							num24 = 611347817;
						}
						num = num23 ^ ((int)num2 * -1145116128);
						continue;
					}
					case 28u:
					{
						int num8;
						int num9;
						if (monitorArea.Item1 != frames)
						{
							num8 = -1841524770;
							num9 = -1841524770;
						}
						else
						{
							num8 = -2044668564;
							num9 = -2044668564;
						}
						num = num8 ^ ((int)num2 * -1582989862);
						continue;
					}
					case 27u:
						_monitorRetryAt = Environment.TickCount64 + 10000L;
						num = ((int)num2 * -1987357406) ^ 0x71982AFA;
						continue;
					case 26u:
						_monitorLogged = true;
						TacMouseKeeper.Diag(_003CModule_003E.smethod_3<string>(-152377095));
						num = -205381688;
						continue;
					case 24u:
					{
						_monitor = TacMonitorCopy.For(x + size / 2, y + size / 2, out why);
						int num19;
						if (_monitor != null)
						{
							num = -981690419;
							num19 = -981690419;
						}
						else
						{
							num = -1096393166;
							num19 = -1096393166;
						}
						continue;
					}
					case 23u:
						_monitorRetryAt = Environment.TickCount64 + 10000L;
						num = ((int)num2 * -450019865) ^ 0x3E670440;
						continue;
					case 22u:
						TacMouseKeeper.Diag(_003CModule_003E.smethod_3<string>(1461364756) + why);
						num = -2017043538;
						continue;
					case 21u:
					{
						int num28;
						int num29;
						if (Environment.TickCount64 < _monitorRetryAt)
						{
							num28 = -578443990;
							num29 = -578443990;
						}
						else
						{
							num28 = -114832980;
							num29 = -114832980;
						}
						num = num28 ^ ((int)num2 * -1848023797);
						continue;
					}
					case 20u:
						_monitor.Dispose();
						num = ((int)num2 * -1438225782) ^ -1557871158;
						continue;
					case 19u:
					{
						int num22;
						if (_monitor != null)
						{
							num = -981690419;
							num22 = -981690419;
						}
						else
						{
							num = -522361625;
							num22 = -522361625;
						}
						continue;
					}
					case 18u:
						result = array;
						num = -404765337;
						continue;
					case 17u:
						_monitor = null;
						num = (int)((num2 * 1285897230) ^ 0x28BB99F6);
						continue;
					case 16u:
					{
						int num16;
						if (error != null)
						{
							num = -749951801;
							num16 = -749951801;
						}
						else
						{
							num = -1984439736;
							num16 = -1984439736;
						}
						continue;
					}
					case 15u:
					{
						int num12;
						int num13;
						if (x + size > monitor.Left + monitor.Width)
						{
							num12 = 909372334;
							num13 = 909372334;
						}
						else
						{
							num12 = 744930565;
							num13 = 744930565;
						}
						num = num12 ^ (int)(num2 * 967295570);
						continue;
					}
					case 14u:
						monitorArea = _monitorArea;
						num = -976593512;
						continue;
					case 12u:
						if (monitorArea.Item3 != num25)
						{
							num = (int)(num2 * 1480574680) ^ -895320032;
							continue;
						}
						obj = _monitorPx;
						goto IL_04bb;
					case 11u:
					{
						int num26;
						int num27;
						if (AllBlack(array))
						{
							num26 = -1869322118;
							num27 = -1869322118;
						}
						else
						{
							num26 = -616064320;
							num27 = -616064320;
						}
						num = num26 ^ ((int)num2 * -461204362);
						continue;
					}
					case 10u:
						frames = x;
						num3 = y;
						num25 = size;
						num = ((int)num2 * -1746636092) ^ -405145516;
						continue;
					case 8u:
					{
						int num20;
						int num21;
						if (y >= monitor.Top)
						{
							num20 = -1368823731;
							num21 = -1368823731;
						}
						else
						{
							num20 = -882549341;
							num21 = -882549341;
						}
						num = num20 ^ ((int)num2 * -1152678799);
						continue;
					}
					case 7u:
					{
						_monitorArea = (X: x, Y: y, Size: size);
						_monitorPx = array;
						int num17;
						int num18;
						if (!_monitorLogged)
						{
							num17 = -811285186;
							num18 = -811285186;
						}
						else
						{
							num17 = -2059874622;
							num18 = -2059874622;
						}
						num = num17 ^ (int)(num2 * 1467923539);
						continue;
					}
					case 6u:
					{
						int num14;
						int num15;
						if (monitor == null)
						{
							num14 = -1758442668;
							num15 = -1758442668;
						}
						else
						{
							num14 = -1948924729;
							num15 = -1948924729;
						}
						num = num14 ^ ((int)num2 * -1459882204);
						continue;
					}
					case 4u:
					{
						int num10;
						int num11;
						if (x >= monitor.Left)
						{
							num10 = 721960368;
							num11 = 721960368;
						}
						else
						{
							num10 = 1176425420;
							num11 = 1176425420;
						}
						num = num10 ^ ((int)num2 * -1889815330);
						continue;
					}
					case 3u:
						monitor.Dispose();
						num = -1943483786;
						continue;
					case 2u:
					{
						int num4;
						int num5;
						if (monitorArea.Item2 != num3)
						{
							num4 = -75740266;
							num5 = -75740266;
						}
						else
						{
							num4 = -1981999742;
							num5 = -1981999742;
						}
						num = num4 ^ (int)(num2 * 953272774);
						continue;
					}
					case 1u:
						result = null;
						num = ((int)num2 * -1858599164) ^ -1517128650;
						continue;
					case 0u:
						_monitor = null;
						num = (int)(num2 * 968624623) ^ -1025977556;
						continue;
					case 5u:
						break;
					default:
						obj = null;
						goto IL_04bb;
					case 13u:
						goto end_IL_0412;
					case 25u:
						result = null;
						goto end_IL_0412;
					case 32u:
						goto end_IL_0412;
						IL_04bb:
						result = (byte[])obj;
						goto end_IL_0412;
					}
					goto IL_04a9;
					continue;
					end_IL_0412:
					break;
				}
				break;
			}
		}
		catch (Exception ex)
		{
			while (true)
			{
				IL_0556:
				int num30 = -415382355;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num30 ^ -1403713329)) % 5)
					{
					case 3u:
						_monitor = null;
						_monitorRetryAt = Environment.TickCount64 + 10000L;
						num30 = -873957365;
						continue;
					case 1u:
					{
						TacMonitorCopy? monitor2 = _monitor;
						if (monitor2 == null)
						{
							goto case 3u;
						}
						monitor2.Dispose();
						num30 = -1684786255;
						continue;
					}
					case 0u:
						TacMouseKeeper.Diag(_003CModule_003E.smethod_6<string>(1610503761) + ex.Message);
						num30 = -1507161165;
						continue;
					case 4u:
						break;
					default:
						result = null;
						goto end_IL_0530;
					}
					goto IL_0556;
					continue;
					end_IL_0530:
					break;
				}
				break;
			}
		}
		return result;
	}

	internal static bool AllBlack(byte[] bgra)
	{
		int num = 0;
		while (true)
		{
			int num2;
			int num3;
			if (num >= bgra.Length)
			{
				num2 = -1405080916;
				num3 = -1405080916;
			}
			else
			{
				num2 = -2134135892;
				num3 = -2134135892;
			}
			while (true)
			{
				switch ((uint)(num2 ^ -997048165) % 6u)
				{
				case 5u:
					num += 4;
					num2 = -576083759;
					continue;
				case 3u:
				{
					int num4;
					if ((bgra[num] | bgra[num + 1] | bgra[num + 2]) != 0)
					{
						num2 = -1004333049;
						num4 = -1004333049;
					}
					else
					{
						num2 = -284674376;
						num4 = -284674376;
					}
					continue;
				}
				case 2u:
					num2 = -2134135892;
					continue;
				case 0u:
					break;
				default:
					return true;
				case 4u:
					return false;
				}
				break;
			}
		}
	}

	private static void Start(Rect view, long now)
	{
		int num = view.Right - view.Left;
		int num2 = view.Bottom - view.Top;
		Point anchor = default;
		Rect box = default;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = default;
		int val = default;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = default;
		while (true)
		{
			int num3 = 1029193741;
			while (true)
			{
				uint num4;
				switch ((num4 = (uint)(num3 ^ 0x51481F77)) % 22)
				{
				case 21u:
					box.Top = Math.Max(view.Top + (int)((double)num2 * 0.15), _anchor.Y - (int)((double)num2 * 0.25));
					num3 = ((int)num4 * -1289674323) ^ -632904121;
					continue;
				case 20u:
					_down = false;
					num3 = ((int)num4 * -2067553570) ^ -1307939453;
					continue;
				case 19u:
					defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_3<string>(1356338501));
					defaultInterpolatedStringHandler.AppendFormatted(_anchor.Y);
					num3 = 1253014731;
					continue;
				case 18u:
					_assisting = true;
					_startedAt = (_lastMove = now);
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(27, 2);
					defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_2<string>(347567081));
					num3 = 10098813;
					continue;
				case 17u:
				{
					anchor.Y = view.Top + (int)((double)num2 * 0.42);
					_anchor = anchor;
					double item = PlNative.KnockSpot(num, num2, _family, _used).Y;
					val = Math.Min(_anchor.Y + (int)((double)num2 * 0.18), view.Top + (int)(item - _reach * 3.0));
					box = default;
					num3 = ((int)num4 * -369482334) ^ -362061725;
					continue;
				}
				case 16u:
					defaultInterpolatedStringHandler.AppendFormatted(_anchor.X);
					num3 = (int)((num4 * 797673504) ^ 0x3FB5CE6E);
					continue;
				case 15u:
					defaultInterpolatedStringHandler2.AppendLiteral(_003CModule_003E.smethod_5<string>(-1610771175));
					defaultInterpolatedStringHandler2.AppendFormatted(Marshal.GetLastWin32Error());
					defaultInterpolatedStringHandler2.AppendLiteral(_003CModule_003E.smethod_6<string>(779896645));
					num3 = 1008935420;
					continue;
				case 13u:
					_logged = true;
					TacLog.Write(_003CModule_003E.smethod_4<string>(1013891875));
					num3 = 473456982;
					continue;
				case 12u:
				{
					TacMouseKeeper.Diag(defaultInterpolatedStringHandler.ToStringAndClear());
					int num7;
					int num8;
					if (_logged)
					{
						num7 = 435900150;
						num8 = 435900150;
					}
					else
					{
						num7 = 64440438;
						num8 = 64440438;
					}
					num3 = num7 ^ ((int)num4 * -1796854512);
					continue;
				}
				case 10u:
					defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(34, 1);
					num3 = ((int)num4 * -1919643086) ^ 0x359E93F4;
					continue;
				case 9u:
					SetCursorPos(_anchor.X, _anchor.Y);
					num3 = 1843520443;
					continue;
				case 7u:
					TacMouseKeeper.Diag(defaultInterpolatedStringHandler2.ToStringAndClear());
					num3 = (int)(num4 * 1160764336) ^ -1396498353;
					continue;
				case 6u:
					box.Left = _anchor.X - (int)((double)num * 0.18);
					num3 = ((int)num4 * -1118838625) ^ -1160015988;
					continue;
				case 5u:
					box.Right = _anchor.X + (int)((double)num * 0.18);
					num3 = (int)(num4 * 2071807976) ^ -116449440;
					continue;
				case 4u:
					defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_3<string>(-1107319697));
					num3 = 1741972141;
					continue;
				case 3u:
				{
					int num5;
					int num6;
					if (_hook == IntPtr.Zero)
					{
						num5 = -642748010;
						num6 = -642748010;
					}
					else
					{
						num5 = -2107483269;
						num6 = -2107483269;
					}
					num3 = num5 ^ (int)(num4 * 972877693);
					continue;
				}
				case 2u:
					anchor.X = view.Left + (int)((double)num * 0.516);
					num3 = (int)((num4 * 1188129022) ^ 0x7EF322E);
					continue;
				case 1u:
					box.Bottom = Math.Max(_anchor.Y + 10, val);
					_box = box;
					num3 = ((int)num4 * -1127201566) ^ -270216189;
					continue;
				case 0u:
					_hook = SetWindowsHookEx(14, _mouse, GetModuleHandle(null), 0u);
					num3 = ((int)num4 * -586983306) ^ 0x547A8B68;
					continue;
				default:
					return;
				case 14u:
					break;
				case 8u:
					_suppressed = true;
					return;
				case 11u:
					return;
				}
				break;
			}
		}
	}

	private static void Stop(string why)
	{
		if (_down)
		{
			goto IL_006d;
		}
		goto IL_00ae;
		IL_006d:
		int num = 1564467712;
		goto IL_0072;
		IL_0072:
		while (true)
		{
			uint num2;
			switch ((num2 = (uint)(num ^ 0x30B18F81)) % 7)
			{
			case 6u:
				Lift();
				num = ((int)num2 * -1356024079) ^ 0x589A619E;
				continue;
			case 5u:
				_hook = IntPtr.Zero;
				num = ((int)num2 * -1104388587) ^ -392727163;
				continue;
			case 4u:
				_assisting = false;
				num = 1039223498;
				continue;
			case 2u:
				UnhookWindowsHookEx(_hook);
				num = (int)(num2 * 962277120) ^ -341211354;
				continue;
			case 0u:
				break;
			case 1u:
				goto IL_00ae;
			default:
				TacMouseKeeper.Diag(_003CModule_003E.smethod_3<string>(-2004038834) + why + _003CModule_003E.smethod_4<string>(-834714006));
				return;
			}
			break;
		}
		goto IL_006d;
		IL_00ae:
		int num3;
		if (_hook == IntPtr.Zero)
		{
			num = 1297238070;
			num3 = 1297238070;
		}
		else
		{
			num = 695502579;
			num3 = 695502579;
		}
		goto IL_0072;
	}

	private static nint OnMouse(int code, nint wParam, nint lParam)
	{
		if (code >= 0)
		{
			Point point = default;
			Point point2 = default;
			bool flag = default;
			int num11 = default;
			while (true)
			{
				int num = 1008065628;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ 0x720C365)) % 24)
					{
					case 23u:
						break;
					case 21u:
					{
						int num16;
						int num17;
						if ((Marshal.ReadInt32(lParam, 12) & 1) != 0)
						{
							num16 = 1089133544;
							num17 = 1089133544;
						}
						else
						{
							num16 = 168515284;
							num17 = 168515284;
						}
						num = num16 ^ ((int)num2 * -37456533);
						continue;
					}
					case 20u:
						goto IL_0060;
					case 19u:
					{
						int num5;
						int num6;
						if (point.X > _box.Right)
						{
							num5 = -983166493;
							num6 = -983166493;
						}
						else
						{
							num5 = -1374915994;
							num6 = -1374915994;
						}
						num = num5 ^ (int)(num2 * 832291539);
						continue;
					}
					case 18u:
					{
						int num18;
						int num19;
						if (point.Y >= _box.Top)
						{
							num18 = 469639289;
							num19 = 469639289;
						}
						else
						{
							num18 = 272597240;
							num19 = 272597240;
						}
						num = num18 ^ ((int)num2 * -854534219);
						continue;
					}
					case 17u:
					{
						int num7;
						int num8;
						if (!_assisting)
						{
							num7 = 17457170;
							num8 = 17457170;
						}
						else
						{
							num7 = 1000519453;
							num8 = 1000519453;
						}
						num = num7 ^ ((int)num2 * -1857624499);
						continue;
					}
					case 15u:
					{
						int num14;
						int num15;
						if (point.X >= _box.Left)
						{
							num14 = -633397695;
							num15 = -633397695;
						}
						else
						{
							num14 = -491471747;
							num15 = -491471747;
						}
						num = num14 ^ ((int)num2 * -1501903327);
						continue;
					}
					case 14u:
					{
						int num9;
						int num10;
						if (point.Y <= _box.Bottom)
						{
							num9 = -1384065936;
							num10 = -1384065936;
						}
						else
						{
							num9 = -402685580;
							num10 = -402685580;
						}
						num = num9 ^ (int)(num2 * 1730796537);
						continue;
					}
					case 13u:
						point = point2;
						num = ((int)num2 * -315977497) ^ -1729693483;
						continue;
					case 12u:
						flag = false;
						num = 1048652354;
						continue;
					case 11u:
						_lastMove = Environment.TickCount64;
						num = ((int)num2 * -675337914) ^ 0x25147526;
						continue;
					case 8u:
						point2 = new Point
						{
							X = Marshal.ReadInt32(lParam, 0),
							Y = Marshal.ReadInt32(lParam, 4)
						};
						num = 1566660664;
						continue;
					case 7u:
						goto IL_01f8;
					case 6u:
						num11 = (int)wParam;
						num = 1138264401;
						continue;
					case 5u:
						flag = true;
						num = (int)((num2 * 1813705325) ^ 0x30A990DB);
						continue;
					case 4u:
					{
						int num12;
						int num13;
						if ((uint)(num11 - 513) <= 1u)
						{
							num12 = 637645724;
							num13 = 637645724;
						}
						else
						{
							num12 = 1049715933;
							num13 = 1049715933;
						}
						num = num12 ^ ((int)num2 * -983339187);
						continue;
					}
					case 2u:
						Lift();
						num = ((int)num2 * -1998891283) ^ -1095711361;
						continue;
					case 1u:
					{
						int num3;
						int num4;
						if (!_down)
						{
							num3 = 940260036;
							num4 = 940260036;
						}
						else
						{
							num3 = 1007492348;
							num4 = 1007492348;
						}
						num = num3 ^ (int)(num2 * 280545070);
						continue;
					}
					case 22u:
						goto end_IL_029b;
					case 0u:
						SetCursorPos(_anchor.X, _anchor.Y);
						Press();
						return new IntPtr(1);
					default:
						return CallNextHookEx(IntPtr.Zero, code, wParam, lParam);
					case 9u:
						return new IntPtr(1);
					case 16u:
						return CallNextHookEx(IntPtr.Zero, code, wParam, lParam);
					case 10u:
						goto end_IL_030e;
					}
					int num20;
					if (_down)
					{
						num = 1173852391;
						num20 = 1173852391;
					}
					else
					{
						num = 153828901;
						num20 = 153828901;
					}
					continue;
					IL_01f8:
					int num21;
					if (flag)
					{
						num = 1738409564;
						num21 = 1738409564;
					}
					else
					{
						num = 1965819025;
						num21 = 1965819025;
					}
					continue;
					IL_0060:
					int num22;
					if (num11 != 512)
					{
						num = 679753725;
						num22 = 679753725;
					}
					else
					{
						num = 1675788005;
						num22 = 1675788005;
					}
					continue;
					end_IL_029b:
					break;
				}
				continue;
				end_IL_030e:
				break;
			}
		}
		return CallNextHookEx(IntPtr.Zero, code, wParam, lParam);
	}

	private static void Press()
	{
		Button(2u);
		_down = true;
	}

	private static void Lift()
	{
		Button(4u);
		_down = false;
	}

	private static void Button(uint flags)
	{
		Input[] array = new Input[1];
		array[0].Type = 0u;
		while (true)
		{
			int num = -1408102695;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -1619417263)) % 3)
				{
				case 1u:
					goto IL_0016;
				case 2u:
					break;
				default:
					SendInput(1u, array, Marshal.SizeOf<Input>());
					return;
				}
				break;
				IL_0016:
				array[0].U.Mi = new MouseInput
				{
					Flags = flags
				};
				num = ((int)num2 * -425737819) ^ 0xA619566;
			}
		}
	}

	internal static void OnKey(uint vk)
	{
		long tickCount = Environment.TickCount64;
		bool flag = default;
		bool flag2 = default;
		while (true)
		{
			int num = -1264458387;
			while (true)
			{
				uint num2;
				string why;
				switch ((num2 = (uint)(num ^ -405655491)) % 25)
				{
				case 24u:
				{
					int num15;
					int num16;
					if (vk - 162 <= 1)
					{
						num15 = -1699161012;
						num16 = -1699161012;
					}
					else
					{
						num15 = -2112300229;
						num16 = -2112300229;
					}
					num = num15 ^ (int)(num2 * 1911091485);
					continue;
				}
				case 23u:
				{
					int num14;
					if (!_assisting)
					{
						num = -1819425511;
						num14 = -1819425511;
					}
					else
					{
						num = -82723064;
						num14 = -82723064;
					}
					continue;
				}
				case 21u:
				{
					int num17;
					int num18;
					if (tickCount - _startedAt < 1000L)
					{
						num17 = 269620106;
						num18 = 269620106;
					}
					else
					{
						num17 = 1680585272;
						num18 = 1680585272;
					}
					num = num17 ^ ((int)num2 * -1255065105);
					continue;
				}
				case 20u:
				{
					int num7;
					if (flag = flag2)
					{
						num = -1525613627;
						num7 = -1525613627;
					}
					else
					{
						num = -290482476;
						num7 = -290482476;
					}
					continue;
				}
				case 19u:
					flag2 = true;
					num = -212248411;
					continue;
				case 18u:
				{
					int num5;
					int num6;
					if (_suppressed)
					{
						num5 = 216803992;
						num6 = 216803992;
					}
					else
					{
						num5 = 292097322;
						num6 = 292097322;
					}
					num = num5 ^ ((int)num2 * -216243885);
					continue;
				}
				case 15u:
				{
					int num20;
					if (flag)
					{
						num = -1969964528;
						num20 = -1969964528;
					}
					else
					{
						num = -22078715;
						num20 = -22078715;
					}
					continue;
				}
				case 14u:
				{
					int num10;
					int num11;
					if (_menuKeys.Contains((uint)PhysicalKeys.FromPressed((int)vk)))
					{
						num10 = 1307164224;
						num11 = 1307164224;
					}
					else
					{
						num10 = 1864741778;
						num11 = 1864741778;
					}
					num = num10 ^ ((int)num2 * -2061694234);
					continue;
				}
				case 13u:
					_askedAt = tickCount;
					num = -518309971;
					continue;
				case 12u:
					_suppressed = true;
					num = -1876108482;
					continue;
				case 11u:
					if (!flag)
					{
						num = ((int)num2 * -1868134273) ^ -1085792906;
						continue;
					}
					why = _003CModule_003E.smethod_2<string>(622302508);
					goto IL_017e;
				case 10u:
					_suppressed = false;
					TacMouseKeeper.Diag(_003CModule_003E.smethod_5<string>(360598158));
					num = -207483238;
					continue;
				case 7u:
				{
					int num19;
					if (!flag)
					{
						num = -466557288;
						num19 = -466557288;
					}
					else
					{
						num = -1097091261;
						num19 = -1097091261;
					}
					continue;
				}
				case 6u:
				{
					bool flag3 = tickCount - _lastCtrl > 400L;
					_lastCtrl = tickCount;
					int num12;
					int num13;
					if (flag3)
					{
						num12 = 1953236;
						num13 = 1953236;
					}
					else
					{
						num12 = 2006984654;
						num13 = 2006984654;
					}
					num = num12 ^ ((int)num2 * -1388862304);
					continue;
				}
				case 5u:
					flag2 = false;
					num = -209801992;
					continue;
				case 4u:
				{
					int num8;
					int num9;
					if (!flag)
					{
						num8 = -1564419067;
						num9 = -1564419067;
					}
					else
					{
						num8 = -1857852816;
						num9 = -1857852816;
					}
					num = num8 ^ ((int)num2 * -1418985743);
					continue;
				}
				case 3u:
					why = _003CModule_003E.smethod_3<string>(459619364);
					goto IL_017e;
				case 1u:
				{
					int num3;
					int num4;
					if (vk != 17)
					{
						num3 = 576012035;
						num4 = 576012035;
					}
					else
					{
						num3 = 629434858;
						num4 = 629434858;
					}
					num = num3 ^ (int)(num2 * 289506879);
					continue;
				}
				case 0u:
					num = ((int)num2 * -1638596046) ^ 0x57FD3148;
					continue;
				default:
					return;
				case 17u:
					break;
				case 2u:
					return;
				case 8u:
					return;
				case 9u:
					return;
				case 16u:
					return;
				case 22u:
					return;
					IL_017e:
					Stop(why);
					num = -1470580798;
					continue;
				}
				break;
			}
		}
	}

	internal static void OnForeground(bool tac)
	{
		if (tac)
		{
			return;
		}
		while (true)
		{
			int num = 1388656826;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x3CB556AF)) % 4)
				{
				case 2u:
					Stop(_003CModule_003E.smethod_5<string>(-538388090));
					num = 1661759424;
					continue;
				case 1u:
				{
					int num3;
					int num4;
					if (_assisting)
					{
						num3 = -761794194;
						num4 = -761794194;
					}
					else
					{
						num3 = -1436565817;
						num4 = -1436565817;
					}
					num = num3 ^ (int)(num2 * 1151100331);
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

	private static bool CursorShowing()
	{
		CursorInfo cursorInfo = default;
		CursorInfo info = default;
		while (true)
		{
			int num = 361469983;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x6A5F3BF8)) % 6)
				{
				case 4u:
				{
					int num3;
					int num4;
					if (GetCursorInfo(ref info))
					{
						num3 = -977116826;
						num4 = -977116826;
					}
					else
					{
						num3 = -1615236053;
						num4 = -1615236053;
					}
					num = num3 ^ (int)(num2 * 910979368);
					continue;
				}
				case 2u:
					info = cursorInfo;
					num = ((int)num2 * -941268676) ^ 0x6DE42F54;
					continue;
				case 1u:
					cursorInfo.Size = Marshal.SizeOf<CursorInfo>();
					num = (int)((num2 * 1382490458) ^ 0x131DD2EE);
					continue;
				case 5u:
					break;
				case 0u:
					return (info.Flags & 1) != 0;
				default:
					return false;
				}
				break;
			}
		}
	}

	internal static byte[]? Grab(int x, int y, int w, int h)
	{
		nint dC = GetDC(IntPtr.Zero);
		BitmapInfoHeader bitmapInfoHeader = default;
		BitmapInfoHeader bmi = default;
		nint num4 = default;
		byte[] array = default;
		while (true)
		{
			int num = -965760538;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -687846145)) % 7)
				{
				case 5u:
					bitmapInfoHeader.Size = 40u;
					bitmapInfoHeader.Width = w;
					bitmapInfoHeader.Height = -h;
					bitmapInfoHeader.Planes = 1;
					bitmapInfoHeader.BitCount = 32;
					bmi = bitmapInfoHeader;
					num = ((int)num2 * -526033230) ^ -1086215160;
					continue;
				case 4u:
				{
					int num11;
					int num12;
					if (dC != IntPtr.Zero)
					{
						num11 = 1511961001;
						num12 = 1511961001;
					}
					else
					{
						num11 = 1224092279;
						num12 = 1224092279;
					}
					num = num11 ^ (int)(num2 * 1067111174);
					continue;
				}
				case 1u:
					bitmapInfoHeader = default;
					num = (int)(num2 * 949958479) ^ -943085604;
					continue;
				case 0u:
					num4 = CreateCompatibleDC(dC);
					num = -2074605336;
					continue;
				case 3u:
					break;
				case 2u:
					return null;
				default:
				{
					nint num3 = CreateDIBSection(dC, ref bmi, 0u, out var bits, IntPtr.Zero, 0u);
					nint obj = SelectObject(num4, num3);
					try
					{
						if (num3 != IntPtr.Zero)
						{
							while (true)
							{
								int num5 = -175995869;
								while (true)
								{
									switch ((num2 = (uint)(num5 ^ -687846145)) % 6)
									{
									case 4u:
										array = new byte[w * h * 4];
										num5 = -407240556;
										continue;
									case 3u:
										Marshal.Copy(bits, array, 0, array.Length);
										num5 = ((int)num2 * -500772153) ^ 0x3D35B0F6;
										continue;
									case 2u:
									{
										int num6;
										int num7;
										if (!BitBlt(num4, 0, 0, w, h, dC, x, y, 13369376u))
										{
											num6 = -1965859912;
											num7 = -1965859912;
										}
										else
										{
											num6 = -742708833;
											num7 = -742708833;
										}
										num5 = num6 ^ ((int)num2 * -234775806);
										continue;
									}
									case 5u:
										break;
									default:
										return array;
									case 1u:
										goto end_IL_018d;
									}
									break;
								}
								continue;
								end_IL_018d:
								break;
							}
						}
						return null;
					}
					finally
					{
						SelectObject(num4, obj);
						while (true)
						{
							IL_0223:
							int num8 = -773119385;
							while (true)
							{
								switch ((num2 = (uint)(num8 ^ -687846145)) % 5)
								{
								case 3u:
								{
									int num9;
									int num10;
									if (num3 == IntPtr.Zero)
									{
										num9 = 1075875329;
										num10 = 1075875329;
									}
									else
									{
										num9 = 1772264322;
										num10 = 1772264322;
									}
									num8 = num9 ^ ((int)num2 * -1566032898);
									continue;
								}
								case 1u:
									DeleteDC(num4);
									num8 = -876453799;
									continue;
								case 0u:
									DeleteObject(num3);
									num8 = ((int)num2 * -276695042) ^ -1162600329;
									continue;
								case 4u:
									break;
								default:
									ReleaseDC(IntPtr.Zero, dC);
									goto end_IL_01fd;
								}
								goto IL_0223;
								continue;
								end_IL_01fd:
								break;
							}
							break;
						}
					}
				}
				}
				break;
			}
		}
	}

	[DllImport("user32.dll", SetLastError = true)]
	private static extern nint SetWindowsHookEx(int id, HookProc proc, nint module, uint thread);

	[DllImport("user32.dll")]
	private static extern bool UnhookWindowsHookEx(nint hook);

	[DllImport("user32.dll")]
	private static extern nint CallNextHookEx(nint hook, int code, nint wParam, nint lParam);

	[DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
	private static extern nint GetModuleHandle(string? name);

	[DllImport("user32.dll")]
	private static extern nuint SetTimer(nint hwnd, nuint id, uint ms, TimerProc proc);

	[DllImport("user32.dll")]
	private static extern bool SetCursorPos(int x, int y);

	[DllImport("user32.dll")]
	private static extern uint SendInput(uint count, Input[] inputs, int size);

	[DllImport("user32.dll")]
	private static extern bool GetCursorInfo(ref CursorInfo info);

	[DllImport("user32.dll")]
	private static extern bool GetClientRect(nint hwnd, out Rect rect);

	[DllImport("user32.dll")]
	private static extern bool ClientToScreen(nint hwnd, ref Point p);

	[DllImport("user32.dll")]
	private static extern bool GetWindowRect(nint hwnd, out Rect rect);

	[DllImport("user32.dll")]
	private static extern bool IsWindowVisible(nint hwnd);

	[DllImport("user32.dll")]
	private static extern bool EnumChildWindows(nint parent, EnumProc proc, nint lParam);

	[DllImport("user32.dll")]
	private static extern nint GetDC(nint hwnd);

	[DllImport("user32.dll")]
	private static extern int ReleaseDC(nint hwnd, nint dc);

	[DllImport("gdi32.dll")]
	private static extern nint CreateCompatibleDC(nint dc);

	[DllImport("gdi32.dll")]
	private static extern bool DeleteDC(nint dc);

	[DllImport("gdi32.dll")]
	private static extern nint CreateDIBSection(nint dc, ref BitmapInfoHeader bmi, uint usage, out nint bits, nint section, uint offset);

	[DllImport("gdi32.dll")]
	private static extern nint SelectObject(nint dc, nint obj);

	[DllImport("gdi32.dll")]
	private static extern bool DeleteObject(nint obj);

	[DllImport("gdi32.dll")]
	private static extern bool BitBlt(nint dest, int x, int y, int w, int h, nint src, int sx, int sy, uint rop);

	static TacKnockAssist()
	{
		while (true)
		{
			int num = 1131947178;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x2FBD9EBF)) % 8)
				{
				case 7u:
					_askedAt = -4611686018427387904L;
					_lastCtrl = -4611686018427387904L;
					_family = TacHudFamily.Sharp;
					num = ((int)num2 * -908713654) ^ -1980220382;
					continue;
				case 5u:
					_viewAt = -4611686018427387904L;
					num = (int)((num2 * 620332200) ^ 0x33A50378);
					continue;
				case 4u:
					_menuKeys = new HashSet<uint> { 9u, 73u, 27u, 77u };
					_monitorRetryAt = -4611686018427387904L;
					num = (int)((num2 * 2085132952) ^ 0x3FEF4D6F);
					continue;
				case 3u:
					_hud = 1.0;
					_sizes = new double[1] { 1.0 };
					num = (int)((num2 * 1358997793) ^ 0x2CC405EE);
					continue;
				case 2u:
					_used = 1.0;
					num = ((int)num2 * -1182005303) ^ -610356260;
					continue;
				case 1u:
					_scanAt = -4611686018427387904L;
					_nearAt = -4611686018427387904L;
					_viewNote = "";
					num = ((int)num2 * -1658880714) ^ -2069183771;
					continue;
				default:
					return;
				case 6u:
					break;
				case 0u:
					return;
				}
				break;
			}
		}
	}
}
