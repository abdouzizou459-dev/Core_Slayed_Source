using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;

namespace PanelLoop.Core.Tac;

internal static class TacLobbyGate
{
	private delegate void TimerProc(nint hwnd, uint msg, nuint id, uint time);

	private static class Look
	{
		private static Thread? _thread;

		private static readonly AutoResetEvent Wake = new AutoResetEvent(initialState: false);

		private static (int X, int Y, int W, int H) _region;

		private static int _viewW;

		private static int _viewH;

		private static TacMonitorCopy? _monitor;

		private static long _monitorRetryAt;

		internal static void Ask((int X, int Y, int W, int H) region, int viewW, int viewH)
		{
			_region = region;
			while (true)
			{
				int num = 1925430152;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ 0x56DDA5E9)) % 8)
					{
					case 7u:
						_thread = new Thread(Run)
						{
							IsBackground = true,
							Priority = ThreadPriority.BelowNormal,
							Name = _003CModule_003E.smethod_5<string>(-2031827425)
						};
						num = 1176693287;
						continue;
					case 6u:
						_thread.Start();
						num = (int)(num2 * 1351330269) ^ -151991988;
						continue;
					case 5u:
						_viewH = viewH;
						Volatile.Write(ref _looking, 1);
						num = (int)(num2 * 1782967992) ^ -383903059;
						continue;
					case 4u:
					{
						int num3;
						int num4;
						if (_thread == null)
						{
							num3 = 277251326;
							num4 = 277251326;
						}
						else
						{
							num3 = 1966774610;
							num4 = 1966774610;
						}
						num = num3 ^ (int)(num2 * 253164638);
						continue;
					}
					case 3u:
						Wake.Set();
						num = 1796346649;
						continue;
					case 1u:
						_viewW = viewW;
						num = (int)(num2 * 596685409) ^ -22037491;
						continue;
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
		}

		private static void Run()
		{
			SetThreadDpiAwarenessContext(new IntPtr(-4));
			byte[] array = default;
			while (true)
			{
				Wake.WaitOne();
				int num = 0;
				try
				{
					var (x, y, num2, num3) = _region;
					while (true)
					{
						IL_0130:
						int num4 = -2022173335;
						while (true)
						{
							uint num5;
							int num6;
							switch ((num5 = (uint)(num4 ^ -549423327)) % 7)
							{
							case 6u:
							{
								array = TacKnockAssist.Grab(x, y, num2, num3);
								int num10;
								int num11;
								if (array != null)
								{
									num10 = -422949538;
									num11 = -422949538;
								}
								else
								{
									num10 = -861431435;
									num11 = -861431435;
								}
								num4 = num10 ^ ((int)num5 * -17645984);
								continue;
							}
							case 4u:
							{
								int num9;
								if (array == null)
								{
									num4 = -1491952426;
									num9 = -1491952426;
								}
								else
								{
									num4 = -1414158813;
									num9 = -1414158813;
								}
								continue;
							}
							case 3u:
								array = FromMonitor(x, y, num2, num3) ?? array;
								num4 = -1971203467;
								continue;
							case 2u:
								if (!PlNative.LobbyStart(array, num2 * 4, num2, num3, _viewW, _viewH))
								{
									num4 = ((int)num5 * -1710944732) ^ -1977934690;
									continue;
								}
								num6 = 1;
								goto IL_013b;
							case 0u:
							{
								int num7;
								int num8;
								if (TacKnockAssist.AllBlack(array))
								{
									num7 = -1078865516;
									num8 = -1078865516;
								}
								else
								{
									num7 = -482272669;
									num8 = -482272669;
								}
								num4 = num7 ^ ((int)num5 * -1250953494);
								continue;
							}
							case 5u:
								break;
							default:
								{
									num6 = 0;
									goto IL_013b;
								}
								IL_013b:
								num = num6;
								goto end_IL_0102;
							}
							goto IL_0130;
							continue;
							end_IL_0102:
							break;
						}
						break;
					}
				}
				catch
				{
					num = 0;
				}
				Volatile.Write(ref _answer, num);
				Volatile.Write(ref _looking, 0);
			}
		}

		private static byte[]? FromMonitor(int x, int y, int w, int h)
		{
			byte[] result = default;
			try
			{
				TacMonitorCopy monitor = _monitor;
				while (true)
				{
					IL_024b:
					int num = 625681642;
					while (true)
					{
						uint num2;
						object obj;
						string why;
						switch ((num2 = (uint)(num ^ 0x37BB0E7B)) % 16)
						{
						case 15u:
						{
							int num12;
							int num13;
							if (x < monitor.Left)
							{
								num12 = 904115272;
								num13 = 904115272;
							}
							else
							{
								num12 = 1683346793;
								num13 = 1683346793;
							}
							num = num12 ^ (int)(num2 * 617489317);
							continue;
						}
						case 13u:
							_monitorRetryAt = Environment.TickCount64 + 10000L;
							num = ((int)num2 * -148986868) ^ 0xD6741C;
							continue;
						case 12u:
						{
							int num15;
							int num16;
							if (Environment.TickCount64 < _monitorRetryAt)
							{
								num15 = 1894819599;
								num16 = 1894819599;
							}
							else
							{
								num15 = 831277225;
								num16 = 831277225;
							}
							num = num15 ^ (int)(num2 * 1530015056);
							continue;
						}
						case 10u:
							obj = null;
							goto IL_0092;
						case 9u:
						{
							int num8;
							int num9;
							if (y < monitor.Top)
							{
								num8 = 2081516421;
								num9 = 2081516421;
							}
							else
							{
								num8 = 789188794;
								num9 = 789188794;
							}
							num = num8 ^ ((int)num2 * -967241898);
							continue;
						}
						case 8u:
							monitor.Dispose();
							_monitor = null;
							num = 1348243867;
							continue;
						case 7u:
						{
							int num10;
							int num11;
							if (x + w > monitor.Left + monitor.Width)
							{
								num10 = -1088037219;
								num11 = -1088037219;
							}
							else
							{
								num10 = -27661133;
								num11 = -27661133;
							}
							num = num10 ^ (int)(num2 * 97239186);
							continue;
						}
						case 6u:
						{
							int num4;
							int num5;
							if (y + h > monitor.Top + monitor.Height)
							{
								num4 = 1709657189;
								num5 = 1709657189;
							}
							else
							{
								num4 = 1265894365;
								num5 = 1265894365;
							}
							num = num4 ^ (int)(num2 * 2014579001);
							continue;
						}
						case 5u:
						{
							byte[] array = new byte[w * h * 4];
							if (!_monitor.Grab(x, y, w, h, array, 0, out long _, out int _, out why))
							{
								num = 1229205521;
								continue;
							}
							obj = array;
							goto IL_0092;
						}
						case 2u:
						{
							_monitor = TacMonitorCopy.For(x + w / 2, y + h / 2, out why);
							int num14;
							if (_monitor == null)
							{
								num = 125400774;
								num14 = 125400774;
							}
							else
							{
								num = 1828881710;
								num14 = 1828881710;
							}
							continue;
						}
						case 1u:
						{
							int num6;
							int num7;
							if (monitor != null)
							{
								num6 = 666556801;
								num7 = 666556801;
							}
							else
							{
								num6 = 1634664110;
								num7 = 1634664110;
							}
							num = num6 ^ (int)(num2 * 155280485);
							continue;
						}
						case 0u:
						{
							int num3;
							if (_monitor == null)
							{
								num = 400730887;
								num3 = 400730887;
							}
							else
							{
								num = 1828881710;
								num3 = 1828881710;
							}
							continue;
						}
						default:
							goto end_IL_01f8;
						case 14u:
							break;
						case 3u:
							goto end_IL_01f8;
						case 4u:
							result = null;
							goto end_IL_01f8;
						case 11u:
							{
								result = null;
								goto end_IL_01f8;
							}
							IL_0092:
							result = (byte[])obj;
							num = 226682344;
							continue;
						}
						goto IL_024b;
						continue;
						end_IL_01f8:
						break;
					}
					break;
				}
			}
			catch
			{
				while (true)
				{
					IL_02b9:
					int num17 = 66307826;
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)(num17 ^ 0x37BB0E7B)) % 4)
						{
						case 3u:
							_monitor = null;
							_monitorRetryAt = Environment.TickCount64 + 10000L;
							result = null;
							num17 = 1846185345;
							continue;
						case 1u:
						{
							TacMonitorCopy? monitor2 = _monitor;
							if (monitor2 == null)
							{
								goto case 3u;
							}
							monitor2.Dispose();
							num17 = 1036808092;
							continue;
						}
						default:
							goto end_IL_0297;
						case 0u:
							break;
						case 2u:
							goto end_IL_0297;
						}
						goto IL_02b9;
						continue;
						end_IL_0297:
						break;
					}
					break;
				}
			}
			return result;
		}

		[DllImport("user32.dll")]
		private static extern nint SetThreadDpiAwarenessContext(nint context);
	}

	private const int TickMs = 250;

	internal const int SeenToRest = 2;

	private static TimerProc? _onTick;

	private static bool _lobby;

	private static bool _logged;

	private static int _seen;

	private static int _answer = -1;

	private static int _looking;

	private static readonly HashSet<uint> Swallowed = new HashSet<uint>();

	private static HashSet<uint> _mapped = new HashSet<uint>();

	private static long _keysAt = -4611686018427387904L;

	private static int _reading;

	private static bool Testing;

	internal static bool RestingForTests => _lobby;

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
				TacMouseKeeper.Diag(_003CModule_003E.smethod_2<string>(626558382) + ex.Message);
			}
		};
		while (true)
		{
			int num = -984168504;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -1678323382)) % 3)
				{
				case 1u:
					goto IL_0026;
				default:
					return;
				case 0u:
					break;
				case 2u:
					return;
				}
				break;
				IL_0026:
				SetTimer(IntPtr.Zero, UIntPtr.Zero, 250u, _onTick);
				num = (int)((num2 * 1142998887) ^ 0x5823AD0B);
			}
		}
	}

	private static void Tick()
	{
		int num = Interlocked.Exchange(ref _answer, -1);
		(int, int, int, int) view = default;
		while (true)
		{
			int num2 = 1854455365;
			while (true)
			{
				uint num3;
				switch ((num3 = (uint)(num2 ^ 0x432734A1)) % 15)
				{
				case 14u:
					Leave(_003CModule_003E.smethod_3<string>(-1659461166));
					num2 = 883345717;
					continue;
				case 13u:
				{
					int num14;
					if (TacMouseKeeper.Owner())
					{
						num2 = 1091122906;
						num14 = 1091122906;
					}
					else
					{
						num2 = 2049596963;
						num14 = 2049596963;
					}
					continue;
				}
				case 11u:
				{
					int num6;
					int num7;
					if (_lobby)
					{
						num6 = -392574447;
						num7 = -392574447;
					}
					else
					{
						num6 = -97569596;
						num7 = -97569596;
					}
					num2 = num6 ^ (int)(num3 * 1352421581);
					continue;
				}
				case 10u:
					Answer(num == 1);
					num2 = ((int)num3 * -2075635245) ^ -1430912451;
					continue;
				case 9u:
				{
					int num12;
					int num13;
					if (Volatile.Read(in _looking) == 1)
					{
						num12 = 2133760482;
						num13 = 2133760482;
					}
					else
					{
						num12 = 244118437;
						num13 = 244118437;
					}
					num2 = num12 ^ (int)(num3 * 256628705);
					continue;
				}
				case 8u:
				{
					int num8;
					int num9;
					if (!TacMouseKeeper.TacInFront())
					{
						num8 = -15604022;
						num9 = -15604022;
					}
					else
					{
						num8 = -1480240491;
						num9 = -1480240491;
					}
					num2 = num8 ^ ((int)num3 * -1225476373);
					continue;
				}
				case 7u:
					RefreshKeys();
					num2 = 1009513196;
					continue;
				case 6u:
					_seen = 0;
					num2 = 929260820;
					continue;
				case 5u:
				{
					int num10;
					int num11;
					if (!TacKnockAssist.GameView(out view, out TacHudFamily _, out double _))
					{
						num10 = -1795594684;
						num11 = -1795594684;
					}
					else
					{
						num10 = -456672912;
						num11 = -456672912;
					}
					num2 = num10 ^ (int)(num3 * 354941331);
					continue;
				}
				case 3u:
					Look.Ask(TacLobbyLook.Region(view.Item1, view.Item2, view.Item3, view.Item4), view.Item3, view.Item4);
					num2 = 158317747;
					continue;
				case 1u:
				{
					int num4;
					int num5;
					if (num < 0)
					{
						num4 = -479067770;
						num5 = -479067770;
					}
					else
					{
						num4 = -268578336;
						num5 = -268578336;
					}
					num2 = num4 ^ ((int)num3 * -929898161);
					continue;
				}
				default:
					return;
				case 2u:
					break;
				case 0u:
					return;
				case 4u:
					return;
				case 12u:
					return;
				}
				break;
			}
		}
	}

	private static void Answer(bool start)
	{
		if (!start)
		{
			goto IL_0096;
		}
		goto IL_00f4;
		IL_0096:
		int num = 452816774;
		goto IL_00af;
		IL_00af:
		while (true)
		{
			uint num2;
			switch ((num2 = (uint)(num ^ 0xF42F927)) % 9)
			{
			case 8u:
			{
				int num5;
				int num6;
				if (!_lobby)
				{
					num5 = -322891902;
					num6 = -322891902;
				}
				else
				{
					num5 = -241806148;
					num6 = -241806148;
				}
				num = num5 ^ ((int)num2 * -1403895795);
				continue;
			}
			case 7u:
				Leave(_003CModule_003E.smethod_3<string>(-2110482318));
				num = 763720344;
				continue;
			case 6u:
			{
				int num3;
				int num4;
				if (_lobby)
				{
					num3 = -1044786943;
					num4 = -1044786943;
				}
				else
				{
					num3 = -697561102;
					num4 = -697561102;
				}
				num = num3 ^ ((int)num2 * -232522030);
				continue;
			}
			case 4u:
				_seen = 0;
				num = ((int)num2 * -80873501) ^ 0x4135AFE6;
				continue;
			case 3u:
				break;
			case 2u:
				Enter();
				num = (int)((num2 * 2144919079) ^ 0x646D44C2);
				continue;
			default:
				return;
			case 1u:
				goto IL_00f4;
			case 0u:
				return;
			case 5u:
				return;
			}
			break;
		}
		goto IL_0096;
		IL_00f4:
		int num7;
		if (++_seen < 2)
		{
			num = 445941037;
			num7 = 445941037;
		}
		else
		{
			num = 931124609;
			num7 = 931124609;
		}
		goto IL_00af;
	}

	private static void Enter()
	{
		_lobby = true;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = default;
		while (true)
		{
			int num = -429802188;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -105867379)) % 10)
				{
				case 8u:
					_logged = true;
					num = (int)(num2 * 362573913) ^ -1433529772;
					continue;
				case 7u:
				{
					int num5;
					int num6;
					if (!Testing)
					{
						num5 = 1288224283;
						num6 = 1288224283;
					}
					else
					{
						num5 = 560596419;
						num6 = 560596419;
					}
					num = num5 ^ (int)(num2 * 69477324);
					continue;
				}
				case 6u:
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(46, 1);
					num = (int)(num2 * 625678623) ^ -1046415874;
					continue;
				case 4u:
				{
					int num7;
					if (!_logged)
					{
						num = -1867402699;
						num7 = -1867402699;
					}
					else
					{
						num = -1738627586;
						num7 = -1738627586;
					}
					continue;
				}
				case 3u:
					TacLog.Write(_003CModule_003E.smethod_4<string>(-1862525792));
					num = -1738627586;
					continue;
				case 2u:
				{
					int num3;
					int num4;
					if (Testing)
					{
						num3 = 1837368094;
						num4 = 1837368094;
					}
					else
					{
						num3 = 1276181037;
						num4 = 1276181037;
					}
					num = num3 ^ ((int)num2 * -1941090812);
					continue;
				}
				case 1u:
					defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_2<string>(-320698283));
					defaultInterpolatedStringHandler.AppendFormatted(_mapped.Count);
					num = -1076686311;
					continue;
				case 0u:
					defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_3<string>(-977260522));
					TacMouseKeeper.Diag(defaultInterpolatedStringHandler.ToStringAndClear());
					num = -119319633;
					continue;
				default:
					return;
				case 9u:
					break;
				case 5u:
					return;
				}
				break;
			}
		}
	}

	private static void Leave(string why)
	{
		_lobby = false;
		if (Testing)
		{
			return;
		}
		while (true)
		{
			int num = -650419224;
			while (true)
			{
				switch ((uint)(num ^ -493385497) % 3u)
				{
				case 1u:
					goto IL_000f;
				default:
					return;
				case 0u:
					break;
				case 2u:
					return;
				}
				break;
				IL_000f:
				TacMouseKeeper.Diag(_003CModule_003E.smethod_5<string>(1399775201) + why + _003CModule_003E.smethod_3<string>(-1107319697));
				num = -347123897;
			}
		}
	}

	internal static bool OnKey(uint vk, bool down)
	{
		if (!down)
		{
			goto IL_008b;
		}
		goto IL_0162;
		IL_008b:
		int num = -1855272264;
		goto IL_0115;
		IL_0115:
		while (true)
		{
			uint num2;
			switch ((num2 = (uint)(num ^ -285603518)) % 11)
			{
			case 9u:
			{
				int num11;
				int num12;
				if (!Held(91))
				{
					num11 = -1955859972;
					num12 = -1955859972;
				}
				else
				{
					num11 = -1508575359;
					num12 = -1508575359;
				}
				num = num11 ^ ((int)num2 * -1997367363);
				continue;
			}
			case 7u:
				Swallowed.Remove(vk);
				num = -515781688;
				continue;
			case 6u:
			{
				int num7;
				int num8;
				if (Held(92))
				{
					num7 = 1006171083;
					num8 = 1006171083;
				}
				else
				{
					num7 = 1373107365;
					num8 = 1373107365;
				}
				num = num7 ^ ((int)num2 * -1735302019);
				continue;
			}
			case 4u:
				break;
			case 2u:
			{
				int num5;
				int num6;
				if (!Held(18))
				{
					num5 = 1451905299;
					num6 = 1451905299;
				}
				else
				{
					num5 = 1775814460;
					num6 = 1775814460;
				}
				num = num5 ^ (int)(num2 * 1572979190);
				continue;
			}
			case 1u:
			{
				int num9;
				int num10;
				if (_mapped.Contains(vk))
				{
					num9 = -1084025855;
					num10 = -1084025855;
				}
				else
				{
					num9 = -1632263964;
					num10 = -1632263964;
				}
				num = num9 ^ ((int)num2 * -1429774648);
				continue;
			}
			case 0u:
			{
				int num3;
				int num4;
				if (Held(17))
				{
					num3 = -102634234;
					num4 = -102634234;
				}
				else
				{
					num3 = -1844838572;
					num4 = -1844838572;
				}
				num = num3 ^ (int)(num2 * 431351062);
				continue;
			}
			case 10u:
				goto IL_0162;
			default:
				return false;
			case 5u:
				return Swallowed.Remove(vk);
			case 8u:
				Swallowed.Add(vk);
				return true;
			}
			break;
		}
		goto IL_008b;
		IL_0162:
		int num13;
		if (!_lobby)
		{
			num = -513123836;
			num13 = -513123836;
		}
		else
		{
			num = -1852070402;
			num13 = -1852070402;
		}
		goto IL_0115;
	}

	private static bool Held(int vk)
	{
		if (!Testing)
		{
			return (GetAsyncKeyState(vk) & 0x8000) != 0;
		}
		return false;
	}

	private static void RefreshKeys()
	{
		long tickCount = Environment.TickCount64;
		while (true)
		{
			int num = 1449102857;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x2692698)) % 6)
				{
				case 4u:
				{
					int num3;
					int num4;
					if (Interlocked.Exchange(ref _reading, 1) == 1)
					{
						num3 = -1738437928;
						num4 = -1738437928;
					}
					else
					{
						num3 = -27639207;
						num4 = -27639207;
					}
					num = num3 ^ (int)(num2 * 510123130);
					continue;
				}
				case 3u:
					_keysAt = tickCount;
					num = 1495535779;
					continue;
				case 1u:
				{
					int num5;
					int num6;
					if (tickCount - _keysAt < 15000L)
					{
						num5 = 1469766193;
						num6 = 1469766193;
					}
					else
					{
						num5 = 553752411;
						num6 = 553752411;
					}
					num = num5 ^ (int)(num2 * 1010366021);
					continue;
				}
				case 0u:
					break;
				case 2u:
					return;
				default:
					Task.Run(() =>
					{
						try
						{
							TacEnvironment tacEnvironment = TacEnvironment.TryLocate();
							string text = default;
							while (true)
							{
								int num7 = 1547427927;
								while (true)
								{
									uint num8;
									switch ((num8 = (uint)(num7 ^ 0xCFB4630)) % 6)
									{
									case 5u:
										text = TacKeymapProfiles.TryCurrentXml(tacEnvironment);
										num7 = (int)(num8 * 968359435) ^ -763552375;
										continue;
									case 4u:
									{
										int num11;
										int num12;
										if (text != null)
										{
											num11 = 424762828;
											num12 = 424762828;
										}
										else
										{
											num11 = 468778886;
											num12 = 468778886;
										}
										num7 = num11 ^ ((int)num8 * -1571448013);
										continue;
									}
									case 1u:
									{
										int num9;
										int num10;
										if (tacEnvironment == null)
										{
											num9 = -1264263968;
											num10 = -1264263968;
										}
										else
										{
											num9 = -1305839859;
											num10 = -1305839859;
										}
										num7 = num9 ^ (int)(num8 * 950405422);
										continue;
									}
									case 0u:
										_mapped = Keys(text);
										num7 = (int)((num8 * 1164754094) ^ 0x66B57F32);
										continue;
									default:
										return;
									case 3u:
										break;
									case 2u:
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
					return;
				}
				break;
			}
		}
	}

	internal static HashSet<uint> Keys(string xml)
	{
		HashSet<uint> hashSet = new HashSet<uint>();
		IEnumerator enumerator = Regex.Matches(xml, _003CModule_003E.smethod_2<string>(-259173091)).GetEnumerator();
		try
		{
			uint num4 = default;
			bool flag = default;
			bool flag2 = default;
			while (true)
			{
				IL_02df:
				int num;
				int num2;
				if (!enumerator.MoveNext())
				{
					num = 265223543;
					num2 = 265223543;
				}
				else
				{
					num = 1644650512;
					num2 = 1644650512;
				}
				while (true)
				{
					uint num3;
					switch ((num3 = (uint)(num ^ 0x270715D4)) % 21)
					{
					case 20u:
					{
						int num9;
						int num10;
						if (num4 <= 165)
						{
							num9 = 822084264;
							num10 = 822084264;
						}
						else
						{
							num9 = 1053404275;
							num10 = 1053404275;
						}
						num = num9 ^ (int)(num3 * 102475893);
						continue;
					}
					case 19u:
						num4 = uint.Parse(((Match)enumerator.Current).Groups[1].Value);
						num = 1088494450;
						continue;
					case 18u:
						num = ((int)num3 * -1914846872) ^ 0x3BEF2783;
						continue;
					case 17u:
					{
						int num18;
						if (num4 <= 254)
						{
							num = 1589931547;
							num18 = 1589931547;
						}
						else
						{
							num = 2057132215;
							num18 = 2057132215;
						}
						continue;
					}
					case 16u:
					{
						int num13;
						int num14;
						if (num4 - 17 > 1)
						{
							num13 = -708506029;
							num14 = -708506029;
						}
						else
						{
							num13 = -722126119;
							num14 = -722126119;
						}
						num = num13 ^ (int)(num3 * 664674145);
						continue;
					}
					case 15u:
						flag = num4 <= 6;
						num = (int)((num3 * 1470682543) ^ 0x24971CF7);
						continue;
					case 14u:
						hashSet.Add(160u);
						num = ((int)num3 * -786736200) ^ -366880013;
						continue;
					case 13u:
						flag2 = false;
						num = 183409310;
						continue;
					case 12u:
						hashSet.Add(161u);
						num = ((int)num3 * -124613792) ^ 0x53176A0;
						continue;
					case 11u:
					{
						int num15;
						if (flag)
						{
							num = 27432704;
							num15 = 27432704;
						}
						else
						{
							num = 1217104896;
							num15 = 1217104896;
						}
						continue;
					}
					case 10u:
					{
						int num7;
						int num8;
						if (num4 >= 162)
						{
							num7 = 959732675;
							num8 = 959732675;
						}
						else
						{
							num7 = 1977354638;
							num8 = 1977354638;
						}
						num = num7 ^ (int)(num3 * 1006575993);
						continue;
					}
					case 9u:
						flag = flag2;
						num = 1900533240;
						continue;
					case 7u:
					{
						int num19;
						int num20;
						if (num4 - 91 > 1)
						{
							num19 = 483164363;
							num20 = 483164363;
						}
						else
						{
							num19 = 197455735;
							num20 = 197455735;
						}
						num = num19 ^ (int)(num3 * 679101767);
						continue;
					}
					case 6u:
					{
						int num16;
						int num17;
						if (flag)
						{
							num16 = -801480784;
							num17 = -801480784;
						}
						else
						{
							num16 = -1745514156;
							num17 = -1745514156;
						}
						num = num16 ^ (int)(num3 * 1038455688);
						continue;
					}
					case 5u:
						num = 1644650512;
						continue;
					case 4u:
					{
						int num11;
						int num12;
						if (num4 != 16)
						{
							num11 = 326814984;
							num12 = 326814984;
						}
						else
						{
							num11 = 695238274;
							num12 = 695238274;
						}
						num = num11 ^ (int)(num3 * 797696922);
						continue;
					}
					case 3u:
						flag2 = true;
						num = 183409310;
						continue;
					case 2u:
						hashSet.Add(num4);
						num = 27432704;
						continue;
					case 1u:
					{
						int num5;
						int num6;
						if (num4 == 27)
						{
							num5 = -831587219;
							num6 = -831587219;
						}
						else
						{
							num5 = -294921394;
							num6 = -294921394;
						}
						num = num5 ^ ((int)num3 * -257360950);
						continue;
					}
					default:
						goto end_IL_0269;
					case 8u:
						break;
					case 0u:
						goto end_IL_0269;
					}
					goto IL_02df;
					continue;
					end_IL_0269:
					break;
				}
				break;
			}
		}
		finally
		{
			if (enumerator is IDisposable disposable)
			{
				while (true)
				{
					IL_032f:
					int num21 = 1433796704;
					while (true)
					{
						uint num3;
						switch ((num3 = (uint)(num21 ^ 0x270715D4)) % 3)
						{
						case 2u:
							goto IL_02fc;
						default:
							goto end_IL_0311;
						case 0u:
							break;
						case 1u:
							goto end_IL_0311;
						}
						goto IL_032f;
						IL_02fc:
						disposable.Dispose();
						num21 = ((int)num3 * -171979611) ^ 0x748A21DD;
						continue;
						end_IL_0311:
						break;
					}
					break;
				}
			}
		}
		return hashSet;
	}

	internal static void SetForTests(bool lobby, IEnumerable<uint> mapped)
	{
		Testing = true;
		_lobby = lobby;
		_mapped = new HashSet<uint>(mapped);
	}

	internal static void LookForTests(bool start)
	{
		Answer(start);
	}

	internal static void ResetForTests()
	{
		_lobby = false;
		while (true)
		{
			int num = 501834021;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x16F760B7)) % 5)
				{
				case 4u:
					Swallowed.Clear();
					num = ((int)num2 * -511465074) ^ -1740861353;
					continue;
				case 3u:
					_seen = 0;
					num = ((int)num2 * -571317516) ^ -1889030436;
					continue;
				case 2u:
					_mapped = new HashSet<uint>();
					Testing = false;
					num = (int)(num2 * 215350706) ^ -610681939;
					continue;
				default:
					return;
				case 0u:
					break;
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
	private static extern short GetAsyncKeyState(int vk);
}
