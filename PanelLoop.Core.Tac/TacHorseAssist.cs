using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;

namespace PanelLoop.Core.Tac;

internal static class TacHorseAssist
{
	private delegate void TimerProc(nint hwnd, uint msg, nuint id, uint time);

	private static class Look
	{
		private static Thread? _thread;

		private static readonly AutoResetEvent Wake = new AutoResetEvent(initialState: false);

		private static (double X, double Y)[] _centres = Array.Empty<(double, double)>();

		private static (double X, double Y)[]? _wings;

		private static double _len;

		private static bool _riding;

		private static bool _flying;

		private static TacMonitorCopy? _monitor;

		private static long _monitorRetryAt;

		internal static void Ask((double X, double Y)[] centres, double len, bool riding, (double X, double Y)[]? wings, bool flying)
		{
			_centres = centres;
			while (true)
			{
				int num = 260461981;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ 0x6D1543DC)) % 8)
					{
					case 7u:
						_riding = riding;
						_flying = flying;
						Volatile.Write(ref _looking, 1);
						num = (int)((num2 * 2106931096) ^ 0xF1D9CDE);
						continue;
					case 5u:
						_len = len;
						num = ((int)num2 * -12875696) ^ 0x5E79796B;
						continue;
					case 4u:
						Wake.Set();
						num = 802755538;
						continue;
					case 3u:
						_thread = new Thread(Run)
						{
							IsBackground = true,
							Priority = ThreadPriority.BelowNormal,
							Name = _003CModule_003E.smethod_2<string>(-2100672977)
						};
						_thread.Start();
						num = 969774904;
						continue;
					case 2u:
					{
						int num3;
						int num4;
						if (_thread != null)
						{
							num3 = -1169618806;
							num4 = -1169618806;
						}
						else
						{
							num3 = -515268827;
							num4 = -515268827;
						}
						num = num3 ^ (int)(num2 * 594232885);
						continue;
					}
					case 1u:
						_wings = wings;
						num = ((int)num2 * -1299514751) ^ -1328818888;
						continue;
					default:
						return;
					case 0u:
						break;
					case 6u:
						return;
					}
					break;
				}
			}
		}

		private static void Run()
		{
			SetThreadDpiAwarenessContext(new IntPtr(-4));
			(double, double)[] wings = default;
			while (true)
			{
				Wake.WaitOne();
				int num = 0;
				try
				{
					num = (Arrows(_centres, _len, _riding) ? 1 : 0);
					if (num == 1)
					{
						while (true)
						{
							IL_00fc:
							int num2 = 1176740712;
							while (true)
							{
								uint num3;
								switch ((num3 = (uint)(num2 ^ 0x45B59B15)) % 6)
								{
								case 4u:
								{
									int num8;
									int num9;
									if (wings.Length == 2)
									{
										num8 = 971057760;
										num9 = 971057760;
									}
									else
									{
										num8 = 1014314244;
										num9 = 1014314244;
									}
									num2 = num8 ^ ((int)num3 * -1742450545);
									continue;
								}
								case 3u:
								{
									int num6;
									int num7;
									if (!WingButtons(wings, _len, _flying))
									{
										num6 = -109110936;
										num7 = -109110936;
									}
									else
									{
										num6 = -1072348929;
										num7 = -1072348929;
									}
									num2 = num6 ^ (int)(num3 * 1069378500);
									continue;
								}
								case 1u:
								{
									wings = _wings;
									int num4;
									int num5;
									if (wings != null)
									{
										num4 = -528636559;
										num5 = -528636559;
									}
									else
									{
										num4 = -1523666672;
										num5 = -1523666672;
									}
									num2 = num4 ^ (int)(num3 * 791169020);
									continue;
								}
								case 0u:
									num |= 2;
									num2 = ((int)num3 * -272779854) ^ 0x11B50AC0;
									continue;
								default:
									goto end_IL_00d3;
								case 2u:
									break;
								case 5u:
									goto end_IL_00d3;
								}
								goto IL_00fc;
								continue;
								end_IL_00d3:
								break;
							}
							break;
						}
					}
				}
				catch
				{
					num = 0;
				}
				Volatile.Write(ref _answer, num);
				while (true)
				{
					IL_0142:
					int num10 = 1869162718;
					while (true)
					{
						uint num3;
						switch ((num3 = (uint)(num10 ^ 0x45B59B15)) % 3)
						{
						case 2u:
							Volatile.Write(ref _looking, 0);
							num10 = ((int)num3 * -847134088) ^ 0x3554B20B;
							continue;
						case 0u:
							goto IL_0142;
						}
						break;
					}
					break;
				}
			}
		}

		private static bool Arrows((double X, double Y)[] centres, double len, bool riding)
		{
			int half = default;
			while (true)
			{
				int num = 1768006525;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ 0x4311DDD9)) % 14)
					{
					case 13u:
					{
						int num10;
						int num11;
						if (riding)
						{
							num10 = 1950422420;
							num11 = 1950422420;
						}
						else
						{
							num10 = 280462116;
							num11 = 280462116;
						}
						num = num10 ^ ((int)num2 * -85866470);
						continue;
					}
					case 10u:
						half = (int)Math.Ceiling(len * 1.4 * 1.15) + TacHorseLook.SearchRadius(len) + 3;
						num = ((int)num2 * -2098143297) ^ -1241177468;
						continue;
					case 9u:
					{
						int num12;
						int num13;
						if (smethod_0(0))
						{
							num12 = 968647759;
							num13 = 968647759;
						}
						else
						{
							num12 = 1449604613;
							num13 = 1449604613;
						}
						num = num12 ^ ((int)num2 * -870283060);
						continue;
					}
					case 8u:
					{
						int num5;
						int num6;
						if (smethod_0(2))
						{
							num5 = -1817368077;
							num6 = -1817368077;
						}
						else
						{
							num5 = -262390992;
							num6 = -262390992;
						}
						num = num5 ^ (int)(num2 * 1156683876);
						continue;
					}
					case 6u:
					{
						int num7;
						int num8;
						if (!smethod_0(1))
						{
							num7 = 721607983;
							num8 = 721607983;
						}
						else
						{
							num7 = 540435790;
							num8 = 540435790;
						}
						num = num7 ^ ((int)num2 * -1283901610);
						continue;
					}
					case 5u:
					{
						int num14;
						if (smethod_0(2))
						{
							num = 638850386;
							num14 = 638850386;
						}
						else
						{
							num = 2110197285;
							num14 = 2110197285;
						}
						continue;
					}
					case 3u:
					{
						int num9;
						if (smethod_0(0))
						{
							num = 262032570;
							num9 = 262032570;
						}
						else
						{
							num = 1273481527;
							num9 = 1273481527;
						}
						continue;
					}
					case 0u:
					{
						int num3;
						int num4;
						if (smethod_0(1))
						{
							num3 = -1945804773;
							num4 = -1945804773;
						}
						else
						{
							num3 = -1185342573;
							num4 = -1185342573;
						}
						num = num3 ^ ((int)num2 * -1987635680);
						continue;
					}
					case 11u:
						break;
					case 1u:
						return smethod_0(3);
					default:
						return false;
					case 4u:
						return smethod_0(3);
					case 7u:
						return true;
					case 12u:
						return true;
					}
					break;
				}
			}
			bool smethod_0(int i)
			{
				int num15 = (int)centres[i].X - half;
				byte[] array = default;
				int num18 = default;
				while (true)
				{
					int num16 = 967836460;
					while (true)
					{
						uint num17;
						switch ((num17 = (uint)(num16 ^ 0x48805FA1)) % 8)
						{
						case 7u:
							array = FromMonitor(num15, num18, half * 2) ?? array;
							num16 = 947601544;
							continue;
						case 5u:
							num18 = (int)centres[i].Y - half;
							num16 = ((int)num17 * -1614304068) ^ 0xC6644CF;
							continue;
						case 4u:
						{
							int num20;
							int num21;
							if (TacKnockAssist.AllBlack(array))
							{
								num20 = -122535154;
								num21 = -122535154;
							}
							else
							{
								num20 = -1178044584;
								num21 = -1178044584;
							}
							num16 = num20 ^ (int)(num17 * 1002728772);
							continue;
						}
						case 2u:
						{
							array = TacKnockAssist.Grab(num15, num18, half * 2, half * 2);
							int num22;
							int num23;
							if (array == null)
							{
								num22 = -576541004;
								num23 = -576541004;
							}
							else
							{
								num22 = -1680181207;
								num23 = -1680181207;
							}
							num16 = num22 ^ (int)(num17 * 49455102);
							continue;
						}
						case 1u:
						{
							int num19;
							if (array != null)
							{
								num16 = 1769990618;
								num19 = 1769990618;
							}
							else
							{
								num16 = 969401345;
								num19 = 969401345;
							}
							continue;
						}
						case 6u:
							break;
						default:
							return false;
						case 3u:
							return PlNative.HorseScore(array, half * 8, half * 2, half * 2, centres[i].X - (double)num15, centres[i].Y - (double)num18, len, TacHorseLook.Pointing[i]) >= 0.9;
						}
						break;
					}
				}
			}
		}

		private static bool WingButtons((double X, double Y)[] centres, double len, bool flying)
		{
			int half = default;
			while (true)
			{
				int num = 869965086;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ 0xC57AF87)) % 9)
					{
					case 8u:
						half = (int)Math.Ceiling(len * 1.7 * 1.15) + TacHorseLook.SearchRadius(len) + 3;
						num = (int)((num2 * 1703840122) ^ 0x70474678);
						continue;
					case 7u:
					{
						int num5;
						int num6;
						if (smethod_1(0))
						{
							num5 = 1368858861;
							num6 = 1368858861;
						}
						else
						{
							num5 = 2053064880;
							num6 = 2053064880;
						}
						num = num5 ^ (int)(num2 * 1944327754);
						continue;
					}
					case 3u:
					{
						int num7;
						if (smethod_1(0))
						{
							num = 1855079594;
							num7 = 1855079594;
						}
						else
						{
							num = 1410814976;
							num7 = 1410814976;
						}
						continue;
					}
					case 2u:
					{
						int num3;
						int num4;
						if (flying)
						{
							num3 = 1453108781;
							num4 = 1453108781;
						}
						else
						{
							num3 = 2119094345;
							num4 = 2119094345;
						}
						num = num3 ^ ((int)num2 * -1735927851);
						continue;
					}
					case 4u:
						break;
					case 0u:
						return smethod_1(1);
					case 1u:
						return smethod_1(1);
					default:
						return true;
					case 6u:
						return false;
					}
					break;
				}
			}
			bool smethod_1(int i)
			{
				int num8 = (int)centres[i].X - half;
				byte[] array = default;
				int num11 = default;
				while (true)
				{
					int num9 = -549991512;
					while (true)
					{
						uint num10;
						switch ((num10 = (uint)(num9 ^ -2094633669)) % 8)
						{
						case 6u:
						{
							int num13;
							int num14;
							if (array != null)
							{
								num13 = -1487294071;
								num14 = -1487294071;
							}
							else
							{
								num13 = -132433572;
								num14 = -132433572;
							}
							num9 = num13 ^ ((int)num10 * -1485676107);
							continue;
						}
						case 5u:
							array = FromMonitor(num8, num11, half * 2) ?? array;
							num9 = -1837688534;
							continue;
						case 4u:
						{
							int num15;
							int num16;
							if (!TacKnockAssist.AllBlack(array))
							{
								num15 = -1806956618;
								num16 = -1806956618;
							}
							else
							{
								num15 = -299103342;
								num16 = -299103342;
							}
							num9 = num15 ^ ((int)num10 * -372937129);
							continue;
						}
						case 3u:
							num11 = (int)centres[i].Y - half;
							array = TacKnockAssist.Grab(num8, num11, half * 2, half * 2);
							num9 = (int)((num10 * 1596811870) ^ 0x80E2A9F);
							continue;
						case 1u:
						{
							int num12;
							if (array != null)
							{
								num9 = -1934213415;
								num12 = -1934213415;
							}
							else
							{
								num9 = -892968533;
								num12 = -892968533;
							}
							continue;
						}
						case 7u:
							break;
						default:
							return false;
						case 2u:
							return PlNative.WingScore(array, half * 8, half * 2, half * 2, centres[i].X - (double)num8, centres[i].Y - (double)num11, len, i) >= 0.9;
						}
						break;
					}
				}
			}
		}

		private static byte[]? FromMonitor(int x, int y, int size)
		{
			byte[] result = default;
			try
			{
				TacMonitorCopy monitor = _monitor;
				if (monitor != null)
				{
					goto IL_0108;
				}
				goto IL_025f;
				IL_0108:
				int num = 1755776781;
				goto IL_01f9;
				IL_01f9:
				byte[] array = default;
				while (true)
				{
					uint num2;
					string error;
					object obj;
					switch ((num2 = (uint)(num ^ 0x117A0678)) % 17)
					{
					case 16u:
						monitor.Dispose();
						_monitor = null;
						num = 1852816669;
						continue;
					case 15u:
						array = new byte[size * size * 4];
						num = 26758498;
						continue;
					case 14u:
					{
						int num11;
						int num12;
						if (x + size <= monitor.Left + monitor.Width)
						{
							num11 = -1147654240;
							num12 = -1147654240;
						}
						else
						{
							num11 = -1517771885;
							num12 = -1517771885;
						}
						num = num11 ^ (int)(num2 * 864090921);
						continue;
					}
					case 13u:
					{
						int num5;
						int num6;
						if (y < monitor.Top)
						{
							num5 = 168660773;
							num6 = 168660773;
						}
						else
						{
							num5 = 453625886;
							num6 = 453625886;
						}
						num = num5 ^ (int)(num2 * 34788577);
						continue;
					}
					case 10u:
					{
						int num13;
						int num14;
						if (y + size > monitor.Top + monitor.Height)
						{
							num13 = 1048526951;
							num14 = 1048526951;
						}
						else
						{
							num13 = 1504597467;
							num14 = 1504597467;
						}
						num = num13 ^ (int)(num2 * 1876794231);
						continue;
					}
					case 8u:
						_monitor = TacMonitorCopy.For(x + size / 2, y + size / 2, out error);
						num = 1960929001;
						continue;
					case 6u:
						break;
					case 5u:
						result = null;
						num = (int)((num2 * 1029553260) ^ 0x64BCA23B);
						continue;
					case 4u:
					{
						int num7;
						int num8;
						if (_monitor == null)
						{
							num7 = -1323478526;
							num8 = -1323478526;
						}
						else
						{
							num7 = -492589364;
							num8 = -492589364;
						}
						num = num7 ^ (int)(num2 * 633625796);
						continue;
					}
					case 3u:
					{
						if (!_monitor.Grab(x, y, size, size, array, 0, out long _, out int _, out error))
						{
							num = (int)(num2 * 554542920) ^ -1213118569;
							continue;
						}
						obj = array;
						goto IL_0271;
					}
					case 2u:
					{
						int num9;
						int num10;
						if (Environment.TickCount64 < _monitorRetryAt)
						{
							num9 = 1034347024;
							num10 = 1034347024;
						}
						else
						{
							num9 = 1356651854;
							num10 = 1356651854;
						}
						num = num9 ^ (int)(num2 * 485878223);
						continue;
					}
					case 1u:
					{
						int num3;
						int num4;
						if (x < monitor.Left)
						{
							num3 = -1287507097;
							num4 = -1287507097;
						}
						else
						{
							num3 = -1161246278;
							num4 = -1161246278;
						}
						num = num3 ^ (int)(num2 * 2123308526);
						continue;
					}
					case 0u:
						_monitorRetryAt = Environment.TickCount64 + 10000L;
						num = (int)(num2 * 1683673146) ^ -1958356277;
						continue;
					case 11u:
						goto IL_025f;
					case 7u:
						goto end_IL_0000;
					default:
						obj = null;
						goto IL_0271;
					case 12u:
						{
							result = null;
							goto end_IL_0000;
						}
						IL_0271:
						result = (byte[])obj;
						goto end_IL_0000;
					}
					break;
				}
				goto IL_0108;
				IL_025f:
				int num15;
				if (_monitor == null)
				{
					num = 671520541;
					num15 = 671520541;
				}
				else
				{
					num = 1728947656;
					num15 = 1728947656;
				}
				goto IL_01f9;
				end_IL_0000:;
			}
			catch
			{
				TacMonitorCopy? monitor2 = _monitor;
				if (monitor2 == null)
				{
					goto IL_028b;
				}
				monitor2.Dispose();
				goto IL_02b4;
				IL_02b4:
				int num16 = 1469546310;
				goto IL_0296;
				IL_028b:
				_monitor = null;
				num16 = 1026920475;
				goto IL_0296;
				IL_0296:
				uint num2;
				switch ((num2 = (uint)(num16 ^ 0x117A0678)) % 3)
				{
				case 1u:
					break;
				case 2u:
					goto IL_02b4;
				default:
					_monitorRetryAt = Environment.TickCount64 + 10000L;
					result = null;
					goto end_IL_0278;
				}
				goto IL_028b;
				end_IL_0278:;
			}
			return result;
		}

		[DllImport("user32.dll")]
		private static extern nint SetThreadDpiAwarenessContext(nint context);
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

	private const int TickMs = 80;

	private const uint InputKeyboard = 1u;

	private const uint KeyeventfExtended = 1u;

	private const uint KeyeventfKeyUp = 2u;

	private const uint KeyeventfScancode = 8u;

	internal static readonly nint Mark = new IntPtr(1347176530);

	private static readonly Dictionary<uint, (ushort Vk, ushort Scan)> Arrows = new Dictionary<uint, (ushort, ushort)>
	{
		[17u] = (38, 72),
		[31u] = (40, 80),
		[30u] = (37, 75),
		[32u] = (39, 77)
	};

	private static readonly Dictionary<uint, (ushort Vk, ushort Scan)> Wings;

	private static TimerProc? _onTick;

	private static bool _riding;

	private static bool _logged;

	private static bool _flying;

	private static bool _flyLogged;

	private static readonly HashSet<uint> Held;

	private static readonly HashSet<uint> Sent;

	private static readonly HashSet<uint> WingHeld;

	private static readonly HashSet<uint> WingSent;

	private static int _answer;

	private static int _looking;

	private static (double X, double Y)[]? _spots;

	private static (double X, double Y)[]? _wingSpots;

	private static long _spotsAt;

	private static int _reading;

	internal const int MissesToStop = 3;

	private static int _misses;

	private static int _wingMisses;

	internal static Action<uint, ushort, bool, bool>? SendForTests;

	internal static bool RidingForTests => _riding;

	internal static bool FlyingForTests => _flying;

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
					int num = 583589966;
					while (true)
					{
						switch ((uint)(num ^ 0x70503589) % 3u)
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
						TacMouseKeeper.Diag(_003CModule_003E.smethod_4<string>(-1163391210) + ex.Message);
						num = 1814112641;
					}
				}
			}
		};
		SetTimer(IntPtr.Zero, UIntPtr.Zero, 80u, _onTick);
	}

	private static void Tick()
	{
		if (!TacHorseLook.Measured)
		{
			goto IL_0010;
		}
		goto IL_01d2;
		IL_0010:
		int num = 1422747827;
		goto IL_017f;
		IL_017f:
		(double, double)[] spots = default;
		int num3 = default;
		(int Left, int Top, int Width, int Height) view = default;
		TacHudFamily family = default;
		double hud = default;
		while (true)
		{
			uint num2;
			(double, double)[] centres;
			object obj;
			(double, double)[] wings;
			switch ((num2 = (uint)(num ^ 0x738CC872)) % 16)
			{
			case 14u:
				break;
			case 13u:
				Seen(seen: false, _003CModule_003E.smethod_5<string>(1860920255));
				num = 432957465;
				continue;
			case 12u:
			{
				int num6;
				int num7;
				if (TacMouseKeeper.TacInFront())
				{
					num6 = 82902947;
					num7 = 82902947;
				}
				else
				{
					num6 = 1015265175;
					num7 = 1015265175;
				}
				num = num6 ^ (int)(num2 * 1670254538);
				continue;
			}
			case 10u:
				goto IL_0060;
			case 9u:
				RefreshSpots();
				spots = _spots;
				num = 1504376738;
				continue;
			case 8u:
			{
				int num4;
				int num5;
				if (num3 >= 0)
				{
					num4 = -1308135104;
					num5 = -1308135104;
				}
				else
				{
					num4 = -1375102520;
					num5 = -1375102520;
				}
				num = num4 ^ (int)(num2 * 2016872918);
				continue;
			}
			case 7u:
			{
				int num10;
				int num11;
				if (!TacKnockAssist.GameView(out view, out family, out hud))
				{
					num10 = -46623329;
					num11 = -46623329;
				}
				else
				{
					num10 = -646401914;
					num11 = -646401914;
				}
				num = num10 ^ ((int)num2 * -2103122898);
				continue;
			}
			case 5u:
				Wing((num3 & 2) != 0);
				num = ((int)num2 * -806095892) ^ 0x7562C44;
				continue;
			case 3u:
			{
				int num12;
				int num13;
				if (Volatile.Read(in _looking) != 1)
				{
					num12 = -1539207619;
					num13 = -1539207619;
				}
				else
				{
					num12 = -2076796683;
					num13 = -2076796683;
				}
				num = num12 ^ (int)(num2 * 856010872);
				continue;
			}
			case 2u:
				Answer((num3 & 1) != 0);
				num = (int)(num2 * 42650893) ^ -1351865459;
				continue;
			case 0u:
			{
				int num8;
				int num9;
				if (spots != null)
				{
					num8 = 1826811969;
					num9 = 1826811969;
				}
				else
				{
					num8 = 194022093;
					num9 = 194022093;
				}
				num = num8 ^ (int)(num2 * 1548406377);
				continue;
			}
			case 4u:
				goto IL_01d2;
			case 1u:
				return;
			default:
				centres = spots.Select(((double X, double Y) s) => ((double)view.Left + s.X * (double)view.Width, (double)view.Top + s.Y * (double)view.Height)).ToArray();
				if (_riding)
				{
					(double, double)[] wingSpots = _wingSpots;
					if (wingSpots != null)
					{
						obj = wingSpots.Select(((double X, double Y) s) => ((double)view.Left + s.X * (double)view.Width, (double)view.Top + s.Y * (double)view.Height)).ToArray();
						goto IL_022a;
					}
				}
				obj = null;
				goto IL_022a;
			case 11u:
				return;
			case 15u:
				return;
				IL_022a:
				wings = ((double, double)[])obj;
				Look.Ask(centres, PlNative.HorseLength(view.Width, view.Height, family, hud), _riding, wings, _flying);
				return;
			}
			break;
			IL_0060:
			int num14;
			if (TacMouseKeeper.Owner())
			{
				num = 865991038;
				num14 = 865991038;
			}
			else
			{
				num = 1419497711;
				num14 = 1419497711;
			}
		}
		goto IL_0010;
		IL_01d2:
		num3 = Interlocked.Exchange(ref _answer, -1);
		num = 671511274;
		goto IL_017f;
	}

	private static void RefreshSpots()
	{
		long tickCount = Environment.TickCount64;
		while (true)
		{
			int num = 1485032959;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0xDF172DB)) % 5)
				{
				case 1u:
				{
					int num3;
					int num4;
					if (tickCount - _spotsAt < 15000L)
					{
						num3 = -253692038;
						num4 = -253692038;
					}
					else
					{
						num3 = -1191849172;
						num4 = -1191849172;
					}
					num = num3 ^ (int)(num2 * 257175209);
					continue;
				}
				case 0u:
				{
					int num5;
					int num6;
					if (Interlocked.Exchange(ref _reading, 1) != 1)
					{
						num5 = -337827662;
						num6 = -337827662;
					}
					else
					{
						num5 = -1717356191;
						num6 = -1717356191;
					}
					num = num5 ^ ((int)num2 * -825874523);
					continue;
				}
				case 3u:
					break;
				default:
					_spotsAt = tickCount;
					Task.Run(() =>
					{
						try
						{
							TacEnvironment tacEnvironment = TacEnvironment.TryLocate();
							(double, double)[] wingSpots = default;
							(double, double)[] array = default;
							string text = default;
							(double, double)[] array2 = default;
							(double, double)[] spots = default;
							if (tacEnvironment != null)
							{
								while (true)
								{
									int num7 = 627241338;
									while (true)
									{
										uint num8;
										switch ((num8 = (uint)(num7 ^ 0xC01180F)) % 17)
										{
										case 16u:
										{
											int num13;
											int num14;
											if (wingSpots != null)
											{
												num13 = -934270065;
												num14 = -934270065;
											}
											else
											{
												num13 = -1352176960;
												num14 = -1352176960;
											}
											num7 = num13 ^ (int)(num8 * 112568446);
											continue;
										}
										case 15u:
											Note(_003CModule_003E.smethod_6<string>(-1298224585) + string.Join(_003CModule_003E.smethod_3<string>(-654881316), array.Select(((double X, double Y) s) =>
											{
												DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(3, 2);
												while (true)
												{
													int num23 = 107707132;
													while (true)
													{
														switch ((uint)(num23 ^ 0xCB05E55) % 5u)
														{
														case 4u:
															defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_6<string>(-1031988872));
															num23 = 1553387179;
															continue;
														case 2u:
															defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_5<string>(-1834158998));
															num23 = 1879190868;
															continue;
														case 1u:
															defaultInterpolatedStringHandler.AppendFormatted(s.X, _003CModule_003E.smethod_5<string>(307467733));
															defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_3<string>(1356338501));
															defaultInterpolatedStringHandler.AppendFormatted(s.Y, _003CModule_003E.smethod_6<string>(-1569488282));
															num23 = 135243091;
															continue;
														case 0u:
															break;
														default:
															return defaultInterpolatedStringHandler.ToStringAndClear();
														}
														break;
													}
												}
											})));
											num7 = 302521688;
											continue;
										case 14u:
											text = TacKeymapProfiles.TryCurrentXml(tacEnvironment);
											num7 = (int)(num8 * 1409615214) ^ -1009192681;
											continue;
										case 13u:
											wingSpots = _wingSpots;
											num7 = (int)(num8 * 2007592412) ^ -1581450303;
											continue;
										case 12u:
											_wingSpots = array;
											num7 = 1413365384;
											continue;
										case 11u:
											_spots = array2;
											num7 = 101107821;
											continue;
										case 10u:
										{
											int num21;
											int num22;
											if (text != null)
											{
												num21 = 829465907;
												num22 = 829465907;
											}
											else
											{
												num21 = 244692988;
												num22 = 244692988;
											}
											num7 = num21 ^ (int)(num8 * 708394598);
											continue;
										}
										case 9u:
										{
											int num17;
											int num18;
											if (wingSpots.SequenceEqual(array))
											{
												num17 = -1860536404;
												num18 = -1860536404;
											}
											else
											{
												num17 = -605823128;
												num18 = -605823128;
											}
											num7 = num17 ^ (int)(num8 * 1190468523);
											continue;
										}
										case 7u:
											spots = _spots;
											num7 = (int)((num8 * 380811938) ^ 0x652DEC0E);
											continue;
										case 6u:
										{
											int num11;
											int num12;
											if (array2 != null)
											{
												num11 = 925206336;
												num12 = 925206336;
											}
											else
											{
												num11 = 891692347;
												num12 = 891692347;
											}
											num7 = num11 ^ (int)(num8 * 1381071825);
											continue;
										}
										case 5u:
										{
											int num19;
											int num20;
											if (spots != null)
											{
												num19 = 2010509643;
												num20 = 2010509643;
											}
											else
											{
												num19 = 315189568;
												num20 = 315189568;
											}
											num7 = num19 ^ (int)(num8 * 870560874);
											continue;
										}
										case 4u:
										{
											int num15;
											int num16;
											if (!spots.SequenceEqual(array2))
											{
												num15 = 1445152064;
												num16 = 1445152064;
											}
											else
											{
												num15 = 1938558486;
												num16 = 1938558486;
											}
											num7 = num15 ^ ((int)num8 * -470818813);
											continue;
										}
										case 3u:
											array2 = ArrowSpots(text);
											num7 = ((int)num8 * -176005442) ^ -1874964164;
											continue;
										case 2u:
											Note(_003CModule_003E.smethod_4<string>(-441522157) + string.Join(_003CModule_003E.smethod_2<string>(1312633739), array2.Select(((double X, double Y) s) =>
											{
												DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(3, 2);
												while (true)
												{
													int num23 = 40137735;
													while (true)
													{
														switch ((uint)(num23 ^ 0x48DC1A36) % 5u)
														{
														case 4u:
															defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_3<string>(1356338501));
															defaultInterpolatedStringHandler.AppendFormatted(s.Y, _003CModule_003E.smethod_2<string>(519375035));
															num23 = 1061146625;
															continue;
														case 3u:
															defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_6<string>(779896645));
															num23 = 1766084438;
															continue;
														case 2u:
															defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_5<string>(493906191));
															defaultInterpolatedStringHandler.AppendFormatted(s.X, _003CModule_003E.smethod_5<string>(307467733));
															num23 = 46026692;
															continue;
														case 0u:
															break;
														default:
															return defaultInterpolatedStringHandler.ToStringAndClear();
														}
														break;
													}
												}
											})));
											num7 = 1635808780;
											continue;
										case 0u:
										{
											array = WingSpots(text);
											int num9;
											int num10;
											if (array != null)
											{
												num9 = 1669518534;
												num10 = 1669518534;
											}
											else
											{
												num9 = 2095493024;
												num10 = 2095493024;
											}
											num7 = num9 ^ ((int)num8 * -248623556);
											continue;
										}
										default:
											return;
										case 8u:
											break;
										case 1u:
											return;
										}
										break;
									}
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
					return;
				case 4u:
					return;
				}
				break;
			}
		}
	}

	internal static (double X, double Y)[]? ArrowSpots(string xml)
	{
		(double, double)[] array = default;
		int i = default;
		(double, double) valueOrDefault = default;
		int num6 = default;
		(double, double)? tuple = default;
		string text = default;
		int[] codes = default;
		while (true)
		{
			int num = -1666982641;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -1954684221)) % 14)
				{
				case 13u:
					num = (int)((num2 * 1216673462) ^ 0x55D87F7A);
					continue;
				case 11u:
					array[i] = valueOrDefault;
					num6 = i;
					num = -312164784;
					continue;
				case 10u:
				{
					tuple = KeymapXml.Spot(text);
					int num7;
					int num8;
					if (tuple.HasValue)
					{
						num7 = 813664897;
						num8 = 813664897;
					}
					else
					{
						num7 = 2136418094;
						num8 = 2136418094;
					}
					num = num7 ^ (int)(num2 * 1836032831);
					continue;
				}
				case 9u:
					i = num6 + 1;
					num = (int)((num2 * 5422202) ^ 0x25832F02);
					continue;
				case 8u:
					text = KeymapXml.Find(xml, (string t) =>
					{
						if (t.StartsWith(_003CModule_003E.smethod_3<string>(76396531), StringComparison.Ordinal))
						{
							DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(24, 1);
							defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_4<string>(-190864390));
							defaultInterpolatedStringHandler.AppendFormatted(codes[i]);
							defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_3<string>(1653684787));
							return Regex.IsMatch(t, defaultInterpolatedStringHandler.ToStringAndClear());
						}
						return false;
					});
					num = -2004579552;
					continue;
				case 7u:
				{
					int num4;
					int num5;
					if (text == null)
					{
						num4 = 2572429;
						num5 = 2572429;
					}
					else
					{
						num4 = 1982858880;
						num5 = 1982858880;
					}
					num = num4 ^ (int)(num2 * 270868241);
					continue;
				}
				case 6u:
					array = new (double, double)[4];
					num = ((int)num2 * -1232508641) ^ -139354762;
					continue;
				case 5u:
					codes = new int[4] { 38, 40, 37, 39 };
					num = (int)((num2 * 542180152) ^ 0xC10AD5);
					continue;
				case 4u:
					valueOrDefault = tuple.GetValueOrDefault();
					num = ((int)num2 * -270249442) ^ -1494725334;
					continue;
				case 3u:
				{
					int num3;
					if (i < 4)
					{
						num = -1968258681;
						num3 = -1968258681;
					}
					else
					{
						num = -2003644965;
						num3 = -2003644965;
					}
					continue;
				}
				case 2u:
					i = 0;
					num = (int)((num2 * 1076287099) ^ 0x4EE91678);
					continue;
				case 12u:
					break;
				default:
					return array;
				case 1u:
					return null;
				}
				break;
			}
		}
	}

	internal static (double X, double Y)[]? WingSpots(string xml)
	{
		(double, double)[] array = default;
		string text = default;
		int[] codes = default;
		int i = default;
		(double, double)? tuple = default;
		(double, double) valueOrDefault = default;
		while (true)
		{
			int num = 2111422142;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x3E77AAF9)) % 14)
				{
				case 13u:
					array = new (double, double)[2];
					num = (int)(num2 * 925919822) ^ -162383044;
					continue;
				case 11u:
				{
					text = KeymapXml.Find(xml, (string t) =>
					{
						if (t.StartsWith(_003CModule_003E.smethod_3<string>(76396531), StringComparison.Ordinal))
						{
							while (true)
							{
								int num7 = 832107245;
								while (true)
								{
									switch ((uint)(num7 ^ 0x9844C98) % 4u)
									{
									case 1u:
										break;
									case 3u:
										goto end_IL_0042;
									case 0u:
									{
										DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(24, 1);
										defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_4<string>(-190864390));
										defaultInterpolatedStringHandler.AppendFormatted(codes[i]);
										defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_3<string>(1653684787));
										return Regex.IsMatch(t, defaultInterpolatedStringHandler.ToStringAndClear());
									}
									default:
										goto end_IL_0061;
									}
									int num8;
									if (t.Contains(_003CModule_003E.smethod_6<string>(-1067184760), StringComparison.Ordinal))
									{
										num7 = 1685118800;
										num8 = 1685118800;
									}
									else
									{
										num7 = 1436869190;
										num8 = 1436869190;
									}
									continue;
									end_IL_0042:
									break;
								}
								continue;
								end_IL_0061:
								break;
							}
						}
						return false;
					});
					int num6;
					if (text != null)
					{
						num = 1968607510;
						num6 = 1968607510;
					}
					else
					{
						num = 1196302475;
						num6 = 1196302475;
					}
					continue;
				}
				case 10u:
					i++;
					num = (int)((num2 * 922765037) ^ 0x11074BE7);
					continue;
				case 9u:
					num = (int)((num2 * 926280002) ^ 0x91A691D);
					continue;
				case 7u:
				{
					tuple = KeymapXml.Spot(text);
					int num4;
					int num5;
					if (!tuple.HasValue)
					{
						num4 = -1736329872;
						num5 = -1736329872;
					}
					else
					{
						num4 = -649089475;
						num5 = -649089475;
					}
					num = num4 ^ (int)(num2 * 1798646453);
					continue;
				}
				case 5u:
					i = 0;
					num = (int)(num2 * 498023920) ^ -1243929483;
					continue;
				case 4u:
				{
					int num3;
					if (i >= 2)
					{
						num = 853340251;
						num3 = 853340251;
					}
					else
					{
						num = 1274770556;
						num3 = 1274770556;
					}
					continue;
				}
				case 3u:
					valueOrDefault = tuple.GetValueOrDefault();
					num = ((int)num2 * -1099597269) ^ -1954023217;
					continue;
				case 2u:
					num = (int)((num2 * 1384015712) ^ 0x70068E7F);
					continue;
				case 1u:
					codes = new int[2] { 33, 34 };
					num = (int)((num2 * 962341863) ^ 0x2CAB80FD);
					continue;
				case 0u:
					array[i] = valueOrDefault;
					num = 1540188801;
					continue;
				case 6u:
					break;
				default:
					return array;
				case 12u:
					return null;
				}
				break;
			}
		}
	}

	private static void Answer(bool arrows)
	{
		if (arrows)
		{
			goto IL_009f;
		}
		goto IL_00e4;
		IL_009f:
		int num = 1399170243;
		goto IL_00a4;
		IL_00a4:
		while (true)
		{
			uint num2;
			switch ((num2 = (uint)(num ^ 0x477C3692)) % 8)
			{
			case 7u:
			{
				int num5;
				int num6;
				if (!_riding)
				{
					num5 = 1299801651;
					num6 = 1299801651;
				}
				else
				{
					num5 = 846386309;
					num6 = 846386309;
				}
				num = num5 ^ (int)(num2 * 1179138053);
				continue;
			}
			case 6u:
			{
				int num3;
				int num4;
				if (++_misses >= 3)
				{
					num3 = -1373618211;
					num4 = -1373618211;
				}
				else
				{
					num3 = -561892180;
					num4 = -561892180;
				}
				num = num3 ^ (int)(num2 * 781539387);
				continue;
			}
			case 5u:
				Stop(_003CModule_003E.smethod_6<string>(1263572865));
				num = 2030061294;
				continue;
			case 1u:
				_misses = 0;
				num = ((int)num2 * -300027611) ^ -991327352;
				continue;
			case 0u:
				break;
			default:
				return;
			case 3u:
				goto IL_00e4;
			case 2u:
				Start();
				return;
			case 4u:
				return;
			}
			break;
		}
		goto IL_009f;
		IL_00e4:
		int num7;
		if (_riding)
		{
			num = 1056293428;
			num7 = 1056293428;
		}
		else
		{
			num = 2030061294;
			num7 = 2030061294;
		}
		goto IL_00a4;
	}

	private static void Wing(bool buttons)
	{
		if (!_riding)
		{
			goto IL_00da;
		}
		goto IL_017b;
		IL_00da:
		int num = -1988032835;
		goto IL_0126;
		IL_0126:
		while (true)
		{
			uint num2;
			switch ((num2 = (uint)(num ^ -849673695)) % 13)
			{
			case 10u:
			{
				int num5;
				int num6;
				if (!_flying)
				{
					num5 = 565296550;
					num6 = 565296550;
				}
				else
				{
					num5 = 123138589;
					num6 = 123138589;
				}
				num = num5 ^ (int)(num2 * 2024511117);
				continue;
			}
			case 9u:
				Fly();
				num = ((int)num2 * -200803051) ^ 0x4AC388D9;
				continue;
			case 8u:
				break;
			case 5u:
				Land(_003CModule_003E.smethod_2<string>(-2041275722));
				num = -1333083372;
				continue;
			case 4u:
			{
				int num7;
				int num8;
				if (_flying)
				{
					num7 = 2058607983;
					num8 = 2058607983;
				}
				else
				{
					num7 = 1251116778;
					num8 = 1251116778;
				}
				num = num7 ^ (int)(num2 * 1264722355);
				continue;
			}
			case 3u:
				_wingMisses = 0;
				num = (int)(num2 * 2078105407) ^ -1605626885;
				continue;
			case 2u:
				goto end_IL_0126;
			case 1u:
			{
				int num3;
				int num4;
				if (++_wingMisses >= 3)
				{
					num3 = 225986159;
					num4 = 225986159;
				}
				else
				{
					num3 = 1263353818;
					num4 = 1263353818;
				}
				num = num3 ^ ((int)num2 * -120532401);
				continue;
			}
			case 0u:
				Land(_003CModule_003E.smethod_5<string>(-476443232));
				num = -61615106;
				continue;
			default:
				return;
			case 12u:
				goto IL_017b;
			case 6u:
				return;
			case 7u:
				return;
			case 11u:
				return;
			}
			int num9;
			if (!_flying)
			{
				num = -1333083372;
				num9 = -1333083372;
			}
			else
			{
				num = -686028045;
				num9 = -686028045;
			}
			continue;
			end_IL_0126:
			break;
		}
		goto IL_00da;
		IL_017b:
		int num10;
		if (!buttons)
		{
			num = -54122429;
			num10 = -54122429;
		}
		else
		{
			num = -1040165720;
			num10 = -1040165720;
		}
		goto IL_0126;
	}

	private static void Fly()
	{
		_flying = true;
		uint current = default;
		while (true)
		{
			int num = 1666632394;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x341552B5)) % 3)
				{
				case 1u:
					goto IL_0008;
				case 0u:
					break;
				default:
				{
					using (List<uint>.Enumerator enumerator = WingHeld.ToList().GetEnumerator())
					{
						while (true)
						{
							IL_00f7:
							int num3;
							int num4;
							if (!enumerator.MoveNext())
							{
								num3 = 1036957059;
								num4 = 1036957059;
							}
							else
							{
								num3 = 1555975864;
								num4 = 1555975864;
							}
							while (true)
							{
								switch ((num2 = (uint)(num3 ^ 0x341552B5)) % 5)
								{
								case 2u:
									WingSent.Add(current);
									num3 = (int)((num2 * 2104302052) ^ 0x4E2101A7);
									continue;
								case 1u:
									current = enumerator.Current;
									Send(current, 0, useVk: false, up: true, extended: false);
									Send(Wings[current].Scan, Wings[current].Vk, useVk: true, up: false, extended: true);
									num3 = 194194784;
									continue;
								case 0u:
									num3 = 1555975864;
									continue;
								default:
									goto end_IL_00c3;
								case 4u:
									break;
								case 3u:
									goto end_IL_00c3;
								}
								goto IL_00f7;
								continue;
								end_IL_00c3:
								break;
							}
							break;
						}
					}
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(59, 1);
					defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_6<string>(1389272465));
					while (true)
					{
						int num5 = 533724724;
						while (true)
						{
							switch ((num2 = (uint)(num5 ^ 0x341552B5)) % 6)
							{
							case 5u:
							{
								int num8;
								int num9;
								if (!_flyLogged)
								{
									num8 = 767404371;
									num9 = 767404371;
								}
								else
								{
									num8 = 642002588;
									num9 = 642002588;
								}
								num5 = num8 ^ (int)(num2 * 501088926);
								continue;
							}
							case 4u:
							{
								int num6;
								int num7;
								if (SendForTests == null)
								{
									num6 = -1561853925;
									num7 = -1561853925;
								}
								else
								{
									num6 = -1812294998;
									num7 = -1812294998;
								}
								num5 = num6 ^ (int)(num2 * 1062336533);
								continue;
							}
							case 1u:
								defaultInterpolatedStringHandler.AppendFormatted(WingHeld.Count);
								defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_3<string>(-2128989138));
								Note(defaultInterpolatedStringHandler.ToStringAndClear());
								num5 = 1813684982;
								continue;
							case 0u:
								_flyLogged = true;
								TacLog.Write(_003CModule_003E.smethod_2<string>(-89493074));
								num5 = 1284825542;
								continue;
							default:
								return;
							case 2u:
								break;
							case 3u:
								return;
							}
							break;
						}
					}
				}
				}
				break;
				IL_0008:
				_wingMisses = 0;
				num = (int)(num2 * 2111046056) ^ -687155305;
			}
		}
	}

	private static void Land(string why)
	{
		_flying = false;
		_wingMisses = 0;
		using (List<uint>.Enumerator enumerator = WingSent.ToList().GetEnumerator())
		{
			uint current = default;
			while (true)
			{
				IL_00ed:
				int num;
				int num2;
				if (!enumerator.MoveNext())
				{
					num = 1890077066;
					num2 = 1890077066;
				}
				else
				{
					num = 2034100732;
					num2 = 2034100732;
				}
				while (true)
				{
					uint num3;
					switch ((num3 = (uint)(num ^ 0x328FD281)) % 6)
					{
					case 5u:
						current = enumerator.Current;
						num = 1424979655;
						continue;
					case 4u:
						Send(current, 0, useVk: false, up: false, extended: false);
						num = (int)(num3 * 1212339711) ^ -10301855;
						continue;
					case 3u:
						num = 2034100732;
						continue;
					case 0u:
					{
						Send(Wings[current].Scan, Wings[current].Vk, useVk: true, up: true, extended: true);
						int num4;
						int num5;
						if (WingHeld.Contains(current))
						{
							num4 = 1456304549;
							num5 = 1456304549;
						}
						else
						{
							num4 = 493595325;
							num5 = 493595325;
						}
						num = num4 ^ ((int)num3 * -387007868);
						continue;
					}
					default:
						goto end_IL_00b5;
					case 2u:
						break;
					case 1u:
						goto end_IL_00b5;
					}
					goto IL_00ed;
					continue;
					end_IL_00b5:
					break;
				}
				break;
			}
		}
		WingSent.Clear();
		Note(_003CModule_003E.smethod_4<string>(1085768538) + why + _003CModule_003E.smethod_5<string>(-1834158998));
	}

	private static void Seen(bool seen, string why)
	{
		if (seen)
		{
			goto IL_002a;
		}
		goto IL_00d3;
		IL_002a:
		int num = -2021924117;
		goto IL_0093;
		IL_0093:
		while (true)
		{
			uint num2;
			switch ((num2 = (uint)(num ^ -1772309577)) % 8)
			{
			case 6u:
				Stop(why);
				num = (int)((num2 * 1811253871) ^ 0x5639A90E);
				continue;
			case 5u:
				break;
			case 4u:
			{
				int num5;
				int num6;
				if (_riding)
				{
					num5 = -2096264106;
					num6 = -2096264106;
				}
				else
				{
					num5 = -835801619;
					num6 = -835801619;
				}
				num = num5 ^ (int)(num2 * 331366128);
				continue;
			}
			case 2u:
				Start();
				num = ((int)num2 * -1628273792) ^ -875318656;
				continue;
			case 0u:
			{
				int num3;
				int num4;
				if (_riding)
				{
					num3 = -932461519;
					num4 = -932461519;
				}
				else
				{
					num3 = -1090793580;
					num4 = -1090793580;
				}
				num = num3 ^ ((int)num2 * -1093276254);
				continue;
			}
			default:
				return;
			case 1u:
				goto IL_00d3;
			case 3u:
				return;
			case 7u:
				return;
			}
			break;
		}
		goto IL_002a;
		IL_00d3:
		int num7;
		if (seen)
		{
			num = -1345144620;
			num7 = -1345144620;
		}
		else
		{
			num = -979396073;
			num7 = -979396073;
		}
		goto IL_0093;
	}

	private static void Start()
	{
		_riding = true;
		_misses = 0;
		using (List<uint>.Enumerator enumerator = Held.ToList().GetEnumerator())
		{
			uint current = default;
			while (true)
			{
				IL_00e6:
				int num;
				int num2;
				if (!enumerator.MoveNext())
				{
					num = -498370455;
					num2 = -498370455;
				}
				else
				{
					num = -1716796992;
					num2 = -1716796992;
				}
				while (true)
				{
					uint num3;
					switch ((num3 = (uint)(num ^ -1607166347)) % 6)
					{
					case 5u:
						num = -1716796992;
						continue;
					case 4u:
						Sent.Add(current);
						num = (int)((num3 * 851095287) ^ 0x6385EE47);
						continue;
					case 3u:
						Send(current, Arrows[current].Vk, useVk: false, up: true, extended: false);
						Send(Arrows[current].Scan, Arrows[current].Vk, useVk: true, up: false, extended: true);
						num = (int)(num3 * 1651148309) ^ -1853414210;
						continue;
					case 1u:
						current = enumerator.Current;
						num = -1025238042;
						continue;
					default:
						goto end_IL_00ae;
					case 2u:
						break;
					case 0u:
						goto end_IL_00ae;
					}
					goto IL_00e6;
					continue;
					end_IL_00ae:
					break;
				}
				break;
			}
		}
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(55, 1);
		while (true)
		{
			int num4 = -1479522492;
			while (true)
			{
				uint num3;
				switch ((num3 = (uint)(num4 ^ -1607166347)) % 6)
				{
				case 5u:
				{
					int num7;
					int num8;
					if (SendForTests == null)
					{
						num7 = 183795589;
						num8 = 183795589;
					}
					else
					{
						num7 = 198764822;
						num8 = 198764822;
					}
					num4 = num7 ^ ((int)num3 * -1588308919);
					continue;
				}
				case 3u:
					_logged = true;
					TacLog.Write(_003CModule_003E.smethod_6<string>(-1549376346));
					num4 = -977052165;
					continue;
				case 2u:
				{
					Note(defaultInterpolatedStringHandler.ToStringAndClear());
					int num5;
					int num6;
					if (!_logged)
					{
						num5 = -807550056;
						num6 = -807550056;
					}
					else
					{
						num5 = -677602413;
						num6 = -677602413;
					}
					num4 = num5 ^ (int)(num3 * 499883197);
					continue;
				}
				case 1u:
					defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_5<string>(1792092635));
					defaultInterpolatedStringHandler.AppendFormatted(Held.Count);
					defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_2<string>(976558101));
					num4 = -1673577219;
					continue;
				default:
					return;
				case 4u:
					break;
				case 0u:
					return;
				}
				break;
			}
		}
	}

	private static void Stop(string why)
	{
		_riding = false;
		uint current = default;
		while (true)
		{
			int num = 1737036232;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x6E97AFFB)) % 3)
				{
				case 1u:
					goto IL_0008;
				case 0u:
					break;
				default:
				{
					using (List<uint>.Enumerator enumerator = Sent.ToList().GetEnumerator())
					{
						while (true)
						{
							IL_0136:
							int num3;
							int num4;
							if (enumerator.MoveNext())
							{
								num3 = 466055994;
								num4 = 466055994;
							}
							else
							{
								num3 = 841803145;
								num4 = 841803145;
							}
							while (true)
							{
								switch ((num2 = (uint)(num3 ^ 0x6E97AFFB)) % 7)
								{
								case 6u:
									current = enumerator.Current;
									num3 = 469443750;
									continue;
								case 5u:
									Send(current, 0, useVk: false, up: false, extended: false);
									num3 = ((int)num2 * -1681623527) ^ -1190899079;
									continue;
								case 4u:
								{
									int num5;
									int num6;
									if (!Held.Contains(current))
									{
										num5 = -748060482;
										num6 = -748060482;
									}
									else
									{
										num5 = -853922060;
										num6 = -853922060;
									}
									num3 = num5 ^ ((int)num2 * -1515185990);
									continue;
								}
								case 2u:
									Send(Arrows[current].Scan, Arrows[current].Vk, useVk: true, up: true, extended: true);
									num3 = (int)((num2 * 1415390073) ^ 0x4FCE419B);
									continue;
								case 0u:
									num3 = 466055994;
									continue;
								default:
									goto end_IL_00fa;
								case 3u:
									break;
								case 1u:
									goto end_IL_00fa;
								}
								goto IL_0136;
								continue;
								end_IL_00fa:
								break;
							}
							break;
						}
					}
					Sent.Clear();
					Note(_003CModule_003E.smethod_3<string>(-601338130) + why + _003CModule_003E.smethod_3<string>(-1107319697));
					while (true)
					{
						int num7 = 942189764;
						while (true)
						{
							switch ((num2 = (uint)(num7 ^ 0x6E97AFFB)) % 4)
							{
							case 3u:
							{
								int num8;
								int num9;
								if (_flying)
								{
									num8 = -964129233;
									num9 = -964129233;
								}
								else
								{
									num8 = -1875382222;
									num9 = -1875382222;
								}
								num7 = num8 ^ ((int)num2 * -160210572);
								continue;
							}
							case 0u:
								Land(why);
								num7 = (int)((num2 * 1812418127) ^ 0x5793F296);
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
				break;
				IL_0008:
				_misses = 0;
				num = ((int)num2 * -1766449054) ^ 0x36179886;
			}
		}
	}

	internal static bool OnKey(uint scan, bool extended, bool down)
	{
		if (!extended)
		{
			goto IL_00f5;
		}
		goto IL_03ac;
		IL_00f5:
		int num = -849118376;
		goto IL_030b;
		IL_030b:
		(ushort, ushort) value2 = default;
		(ushort, ushort) value = default;
		while (true)
		{
			uint num2;
			switch ((num2 = (uint)(num ^ -680545801)) % 32)
			{
			case 31u:
				Send(value2.Item2, value2.Item1, useVk: true, up: true, extended: true);
				num = ((int)num2 * -940757972) ^ 0x6ED8F199;
				continue;
			case 30u:
				WingHeld.Add(scan);
				num = (int)(num2 * 72766438) ^ -132227697;
				continue;
			case 29u:
				num = (int)(num2 * 1560902332) ^ -671183265;
				continue;
			case 28u:
				break;
			case 27u:
				Send(value.Item2, value.Item1, useVk: true, up: false, extended: true);
				num = (int)(num2 * 538084025) ^ -125880192;
				continue;
			case 26u:
				num = ((int)num2 * -1615880560) ^ -1560470093;
				continue;
			case 23u:
				goto IL_00d2;
			case 22u:
				goto end_IL_030b;
			case 21u:
				goto IL_00ff;
			case 20u:
				num = (int)(num2 * 1722765102) ^ -1900067177;
				continue;
			case 19u:
				num = ((int)num2 * -1938199137) ^ 0x1949544D;
				continue;
			case 17u:
				WingHeld.Remove(scan);
				num = -727317701;
				continue;
			case 15u:
			{
				int num7;
				int num8;
				if (Wings.TryGetValue(scan, out value2))
				{
					num7 = 1757812016;
					num8 = 1757812016;
				}
				else
				{
					num7 = 307769591;
					num8 = 307769591;
				}
				num = num7 ^ ((int)num2 * -1526911577);
				continue;
			}
			case 14u:
			{
				int num5;
				int num6;
				if (!down)
				{
					num5 = 885274520;
					num6 = 885274520;
				}
				else
				{
					num5 = 786916919;
					num6 = 786916919;
				}
				num = num5 ^ ((int)num2 * -1740719111);
				continue;
			}
			case 13u:
				Sent.Add(scan);
				num = ((int)num2 * -249881120) ^ -1511091540;
				continue;
			case 12u:
				goto IL_01d0;
			case 11u:
				Held.Remove(scan);
				num = -796029184;
				continue;
			case 10u:
				Held.Add(scan);
				num = (int)(num2 * 1194748475) ^ -1196026934;
				continue;
			case 8u:
				WingSent.Add(scan);
				Send(value2.Item2, value2.Item1, useVk: true, up: false, extended: true);
				num = ((int)num2 * -1369819473) ^ -1962572366;
				continue;
			case 7u:
				goto IL_0259;
			case 6u:
				goto IL_0282;
			case 5u:
			{
				int num3;
				int num4;
				if (!Arrows.TryGetValue(scan, out value))
				{
					num3 = 168598331;
					num4 = 168598331;
				}
				else
				{
					num3 = 616210730;
					num4 = 616210730;
				}
				num = num3 ^ ((int)num2 * -1243310874);
				continue;
			}
			case 3u:
				goto IL_02ce;
			case 1u:
				Send(value.Item2, value.Item1, useVk: true, up: true, extended: true);
				num = ((int)num2 * -605244760) ^ -112754393;
				continue;
			case 9u:
				goto IL_03ac;
			case 0u:
				return false;
			case 2u:
				return false;
			case 4u:
				return true;
			case 16u:
				return false;
			case 18u:
				return false;
			default:
				return true;
			case 25u:
				return false;
			}
			int num9;
			if (Sent.Remove(scan))
			{
				num = -482007402;
				num9 = -482007402;
			}
			else
			{
				num = -1863950187;
				num9 = -1863950187;
			}
			continue;
			IL_02ce:
			int num10;
			if (down)
			{
				num = -97842723;
				num10 = -97842723;
			}
			else
			{
				num = -1069212452;
				num10 = -1069212452;
			}
			continue;
			IL_01d0:
			int num11;
			if (!_flying)
			{
				num = -1859106866;
				num11 = -1859106866;
			}
			else
			{
				num = -584374831;
				num11 = -584374831;
			}
			continue;
			IL_00d2:
			int num12;
			if (!_riding)
			{
				num = -1911704105;
				num12 = -1911704105;
			}
			else
			{
				num = -1283367230;
				num12 = -1283367230;
			}
			continue;
			IL_0282:
			int num13;
			if (down)
			{
				num = -1090572065;
				num13 = -1090572065;
			}
			else
			{
				num = -351879632;
				num13 = -351879632;
			}
			continue;
			IL_0259:
			int num14;
			if (!WingSent.Remove(scan))
			{
				num = -2128094233;
				num14 = -2128094233;
			}
			else
			{
				num = -617572120;
				num14 = -617572120;
			}
			continue;
			IL_00ff:
			int num15;
			if (down)
			{
				num = -42721190;
				num15 = -42721190;
			}
			else
			{
				num = -481771637;
				num15 = -481771637;
			}
			continue;
			end_IL_030b:
			break;
		}
		goto IL_00f5;
		IL_03ac:
		int num16;
		if (extended)
		{
			num = -427539451;
			num16 = -427539451;
		}
		else
		{
			num = -800395566;
			num16 = -800395566;
		}
		goto IL_030b;
	}

	internal static void OnForeground(bool tac)
	{
		if (tac)
		{
			return;
		}
		while (true)
		{
			int num = -892367728;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -1462309014)) % 4)
				{
				case 2u:
				{
					int num3;
					int num4;
					if (_riding)
					{
						num3 = -271685113;
						num4 = -271685113;
					}
					else
					{
						num3 = -752829058;
						num4 = -752829058;
					}
					num = num3 ^ (int)(num2 * 1598807818);
					continue;
				}
				case 1u:
					Stop(_003CModule_003E.smethod_5<string>(-538388090));
					num = -797830982;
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

	internal static void RideForTests(bool on)
	{
		if (on)
		{
			goto IL_0019;
		}
		goto IL_0043;
		IL_0019:
		int num = 314107966;
		goto IL_001e;
		IL_001e:
		while (true)
		{
			uint num2;
			switch ((num2 = (uint)(num ^ 0x5819EB8B)) % 5)
			{
			case 4u:
				Start();
				num = (int)((num2 * 1202365291) ^ 0x160591F1);
				continue;
			case 0u:
				break;
			default:
				return;
			case 1u:
				goto IL_0043;
			case 2u:
				return;
			case 3u:
				return;
			}
			break;
		}
		goto IL_0019;
		IL_0043:
		Stop(_003CModule_003E.smethod_5<string>(-1370478389));
		num = 648595741;
		goto IL_001e;
	}

	internal static void LookForTests(bool arrows)
	{
		Answer(arrows);
	}

	internal static void WingLookForTests(bool buttons)
	{
		Wing(buttons);
	}

	internal static void ResetForTests()
	{
		_riding = false;
		while (true)
		{
			int num = -364813751;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -771182222)) % 8)
				{
				case 6u:
					_misses = 0;
					num = ((int)num2 * -1153310503) ^ -59677655;
					continue;
				case 5u:
					_wingMisses = 0;
					num = ((int)num2 * -2127443133) ^ 0x701684D4;
					continue;
				case 4u:
					Sent.Clear();
					WingHeld.Clear();
					num = ((int)num2 * -23456716) ^ 0x7FFE80;
					continue;
				case 3u:
					_flying = false;
					num = (int)(num2 * 338963111) ^ -1513363751;
					continue;
				case 2u:
					WingSent.Clear();
					num = ((int)num2 * -531899964) ^ -372120163;
					continue;
				case 1u:
					Held.Clear();
					num = (int)(num2 * 644008254) ^ -596938168;
					continue;
				default:
					return;
				case 0u:
					break;
				case 7u:
					return;
				}
				break;
			}
		}
	}

	private static void Note(string line)
	{
		if (SendForTests != null)
		{
			return;
		}
		while (true)
		{
			int num = 924714607;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x3CB46B78)) % 3)
				{
				case 1u:
					goto IL_0009;
				default:
					return;
				case 2u:
					break;
				case 0u:
					return;
				}
				break;
				IL_0009:
				TacMouseKeeper.Diag(line);
				num = ((int)num2 * -607620526) ^ -1470542258;
			}
		}
	}

	private static void Send(uint scan, ushort vk, bool useVk, bool up, bool extended)
	{
		Action<uint, ushort, bool, bool> sendForTests = SendForTests;
		Input[] array = default;
		while (true)
		{
			int num = -1657929718;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -1592646763)) % 8)
				{
				case 7u:
				{
					int num3;
					int num4;
					if (sendForTests == null)
					{
						num3 = 2032396208;
						num4 = 2032396208;
					}
					else
					{
						num3 = 1010914266;
						num4 = 1010914266;
					}
					num = num3 ^ (int)(num2 * 1381161277);
					continue;
				}
				case 6u:
					array = new Input[1];
					num = -709589178;
					continue;
				case 4u:
					sendForTests(scan, (ushort)(useVk ? vk : 0), up, extended);
					num = -244481139;
					continue;
				case 3u:
					array[0].Type = 1u;
					array[0].U.Ki = new KeybdInput
					{
						Vk = (ushort)(useVk ? vk : 0),
						Scan = (ushort)scan,
						Extra = Mark,
						Flags = ((uint)((!useVk) ? 8 : 0) | (extended ? 1u : 0u) | (uint)(up ? 2 : 0))
					};
					num = -220547289;
					continue;
				case 2u:
					SendInput(1u, array, Marshal.SizeOf<Input>());
					num = ((int)num2 * -82746938) ^ -1709602184;
					continue;
				default:
					return;
				case 5u:
					break;
				case 0u:
					return;
				case 1u:
					return;
				}
				break;
			}
		}
	}

	[DllImport("user32.dll")]
	private static extern nuint SetTimer(nint hwnd, nuint id, uint ms, TimerProc proc);

	[DllImport("user32.dll")]
	private static extern uint SendInput(uint count, Input[] inputs, int size);

	static TacHorseAssist()
	{
		while (true)
		{
			int num = -1448664200;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -1136855054)) % 5)
				{
				case 4u:
					_spotsAt = -4611686018427387904L;
					num = ((int)num2 * -1741253083) ^ 0x4834CD8C;
					continue;
				case 2u:
					Sent = new HashSet<uint>();
					WingHeld = new HashSet<uint>();
					WingSent = new HashSet<uint>();
					_answer = -1;
					num = ((int)num2 * -742405422) ^ -418846828;
					continue;
				case 1u:
					Wings = new Dictionary<uint, (ushort, ushort)>
					{
						[16u] = (33, 73),
						[18u] = (34, 81)
					};
					Held = new HashSet<uint>();
					num = (int)(num2 * 1893029833) ^ -1005171086;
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
}
