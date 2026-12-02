using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using PanelLoop.Core.Cloud;

namespace PanelLoop.Core.Tac;

internal static class TacSmoothAim
{
	private delegate nint WndProc(nint hwnd, uint msg, nint wParam, nint lParam);

	private delegate void TimerProc(nint hwnd, uint msg, nuint id, uint time);

	private struct RawInputHeader
	{
		public uint Type;

		public uint Size;

		public nint Device;

		public nint WParam;
	}

	private struct RawInputDevice
	{
		public ushort UsagePage;

		public ushort Usage;

		public uint Flags;

		public nint Target;
	}

	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	private struct WndClassEx
	{
		public uint Size;

		public uint Style;

		public nint WndProc;

		public int ClsExtra;

		public int WndExtra;

		public nint Instance;

		public nint Icon;

		public nint Cursor;

		public nint Background;

		public string? MenuName;

		public string ClassName;

		public nint IconSm;
	}

	private const int CheckMs = 2000;

	private const int RetryMs = 15000;

	private const uint WmInput = 255u;

	private const uint RidInput = 268435459u;

	private const uint RimTypeMouse = 0u;

	private const uint RideVInputSink = 256u;

	private static WndProc? _wnd;

	private static TimerProc? _onCheck;

	private static volatile TacCatchUp? _catch;

	private static TacEnvironment? _env;

	private static int _checking;

	private static int _session;

	private static bool _announced;

	private static long _retryAt = -4611686018427387904L;

	internal static void Install()
	{
		try
		{
			_wnd = OnMessage;
			RawInputDevice[] devices = default;
			nint num3 = default;
			WndClassEx wndClassEx = default;
			WndClassEx wc = default;
			while (true)
			{
				int num = -1586596781;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -446076190)) % 10)
					{
					case 8u:
						devices = new RawInputDevice[1]
						{
							new RawInputDevice
							{
								UsagePage = 1,
								Usage = 2,
								Flags = 256u,
								Target = num3
							}
						};
						num = ((int)num2 * -208403722) ^ -1379922429;
						continue;
					case 7u:
						wndClassEx = new WndClassEx
						{
							Size = (uint)Marshal.SizeOf<WndClassEx>()
						};
						num = ((int)num2 * -710600168) ^ -2076105114;
						continue;
					case 5u:
						_onCheck = (nint _, uint _, nuint _, uint _) =>
						{
							try
							{
								Check();
							}
							catch (Exception ex2)
							{
								while (true)
								{
									int num9 = 1790975547;
									while (true)
									{
										switch ((uint)(num9 ^ 0x5407C21A) % 3u)
										{
										case 1u:
											goto IL_000a;
										default:
											return;
										case 0u:
											break;
										case 2u:
											return;
										}
										break;
										IL_000a:
										TacMouseKeeper.Diag(_003CModule_003E.smethod_2<string>(-1295016613) + ex2.Message);
										num9 = 825015898;
									}
								}
							}
						};
						SetTimer(IntPtr.Zero, UIntPtr.Zero, 2000u, _onCheck);
						num = -1165800118;
						continue;
					case 4u:
						wndClassEx.WndProc = Marshal.GetFunctionPointerForDelegate(_wnd);
						wndClassEx.Instance = GetModuleHandle(null);
						wndClassEx.ClassName = _003CModule_003E.smethod_4<string>(1118319033);
						wc = wndClassEx;
						num = -207804824;
						continue;
					case 3u:
					{
						int num4;
						int num5;
						if (num3 == IntPtr.Zero)
						{
							num4 = 849242965;
							num5 = 849242965;
						}
						else
						{
							num4 = 218518039;
							num5 = 218518039;
						}
						num = num4 ^ ((int)num2 * -1366203422);
						continue;
					}
					case 1u:
					{
						int num6;
						int num7;
						if (RegisterRawInputDevices(devices, 1u, (uint)Marshal.SizeOf<RawInputDevice>()))
						{
							num6 = -480521805;
							num7 = -480521805;
						}
						else
						{
							num6 = -1396094235;
							num7 = -1396094235;
						}
						num = num6 ^ ((int)num2 * -1562035242);
						continue;
					}
					case 0u:
						RegisterClassEx(ref wc);
						num3 = CreateWindowEx(0u, wc.ClassName, "", 0u, 0, 0, 0, 0, new IntPtr(-3), IntPtr.Zero, wc.Instance, IntPtr.Zero);
						num = (int)(num2 * 2011926644) ^ -1624178120;
						continue;
					case 2u:
						break;
					default:
						AppDomain.CurrentDomain.ProcessExit += (object? sender, EventArgs e) =>
						{
							try
							{
								_catch?.Dispose();
							}
							catch
							{
							}
						};
						return;
					case 9u:
						TacMouseKeeper.Diag(_003CModule_003E.smethod_3<string>(-859264910));
						return;
					}
					break;
				}
			}
		}
		catch (Exception ex)
		{
			while (true)
			{
				int num8 = -672731528;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num8 ^ -446076190)) % 3)
					{
					case 2u:
						goto IL_023e;
					default:
						return;
					case 0u:
						break;
					case 1u:
						return;
					}
					break;
					IL_023e:
					TacMouseKeeper.Diag(_003CModule_003E.smethod_5<string>(1446142883) + ex.Message);
					num8 = -1414663602;
				}
			}
		}
	}

	private static void Check()
	{
		bool owner = default;
		while (true)
		{
			int num = 914365494;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x256E1A81)) % 5)
				{
				case 2u:
					Task.Run(() =>
					{
						try
						{
							Work(owner);
						}
						catch (Exception ex)
						{
							TacMouseKeeper.Diag(_003CModule_003E.smethod_3<string>(633992620) + ex.Message);
						}
						finally
						{
							Interlocked.Exchange(ref _checking, 0);
						}
					});
					num = 288639783;
					continue;
				case 1u:
				{
					owner = TacMouseKeeper.Owner();
					int num3;
					int num4;
					if (Interlocked.Exchange(ref _checking, 1) == 1)
					{
						num3 = 269223891;
						num4 = 269223891;
					}
					else
					{
						num3 = 228567159;
						num4 = 228567159;
					}
					num = num3 ^ ((int)num2 * -2132313521);
					continue;
				}
				default:
					return;
				case 3u:
					break;
				case 0u:
					return;
				case 4u:
					return;
				}
				break;
			}
		}
	}

	private static void Work(bool owner)
	{
		if (_env == null)
		{
			goto IL_0214;
		}
		goto IL_03ed;
		IL_0214:
		int num = 1319721686;
		goto IL_036e;
		IL_036e:
		bool flag = default;
		bool flag2 = default;
		TacEnvironment env = default;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = default;
		TacCatchUp tacCatchUp = default;
		while (true)
		{
			uint num2;
			int num6;
			int num5;
			switch ((num2 = (uint)(num ^ 0x3B454403)) % 27)
			{
			case 26u:
			{
				int num9;
				int num10;
				if (!flag)
				{
					num9 = -385732085;
					num10 = -385732085;
				}
				else
				{
					num9 = -858225156;
					num10 = -858225156;
				}
				num = num9 ^ ((int)num2 * -1317192762);
				continue;
			}
			case 25u:
				if (owner & flag2)
				{
					num = (int)((num2 * 166144876) ^ 0x58273A7D);
					continue;
				}
				num6 = 0;
				goto IL_0050;
			case 24u:
				if (env != null)
				{
					num = ((int)num2 * -1081047365) ^ 0x6E4B6237;
					continue;
				}
				num5 = 0;
				goto IL_0072;
			case 23u:
				_env = TacEnvironment.TryLocate();
				num = ((int)num2 * -747466715) ^ 0x4CB77C24;
				continue;
			case 22u:
				TacLog.Write(defaultInterpolatedStringHandler.ToStringAndClear());
				num = ((int)num2 * -1186350311) ^ -614996491;
				continue;
			case 21u:
				_announced = false;
				num = 1139495455;
				continue;
			case 20u:
			{
				TacCatchUp c = tacCatchUp;
				string why;
				if (flag2)
				{
					why = (flag ? _003CModule_003E.smethod_6<string>(1526265228) : _003CModule_003E.smethod_3<string>(-1662938512));
				}
				else
				{
					why = _003CModule_003E.smethod_4<string>(1047059751);
				}
				Stop(c, why);
				num = 1645764458;
				continue;
			}
			case 19u:
				_retryAt = Environment.TickCount64 + 15000L;
				num = ((int)num2 * -657616994) ^ 0x59168133;
				continue;
			case 18u:
				break;
			case 17u:
				goto IL_0147;
			case 16u:
				num5 = (env.IsVmRunning() ? 1 : 0);
				goto IL_0072;
			case 14u:
				num6 = (TacCameraTuning.SmoothAim ? 1 : 0);
				goto IL_0050;
			case 13u:
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(43, 2);
				defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_6<string>(2063764638));
				defaultInterpolatedStringHandler.AppendFormatted(_session);
				num = 968658726;
				continue;
			case 12u:
			{
				int num13;
				int num14;
				if (_session <= 0)
				{
					num13 = 358242286;
					num14 = 358242286;
				}
				else
				{
					num13 = 1187040804;
					num14 = 1187040804;
				}
				num = num13 ^ ((int)num2 * -618171763);
				continue;
			}
			case 11u:
				defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_4<string>(-1431875436));
				defaultInterpolatedStringHandler.AppendFormatted((_session == 1) ? "" : _003CModule_003E.smethod_6<string>(1940618632));
				num = 959901339;
				continue;
			case 10u:
				goto end_IL_036e;
			case 9u:
			{
				int num19;
				int num20;
				if (_catch != null)
				{
					num19 = 1239015544;
					num20 = 1239015544;
				}
				else
				{
					num19 = 1704286872;
					num20 = 1704286872;
				}
				num = num19 ^ (int)(num2 * 194363218);
				continue;
			}
			case 8u:
			{
				int num17;
				int num18;
				if (_announced)
				{
					num17 = 2051853835;
					num18 = 2051853835;
				}
				else
				{
					num17 = 2069048617;
					num18 = 2069048617;
				}
				num = num17 ^ (int)(num2 * 2052616523);
				continue;
			}
			case 7u:
			{
				tacCatchUp = _catch;
				int num15;
				int num16;
				if (tacCatchUp != null)
				{
					num15 = -540294786;
					num16 = -540294786;
				}
				else
				{
					num15 = -1475170243;
					num16 = -1475170243;
				}
				num = num15 ^ ((int)num2 * -1424762433);
				continue;
			}
			case 6u:
			{
				int num11;
				int num12;
				if (Environment.TickCount64 < _retryAt)
				{
					num11 = 1616387099;
					num12 = 1616387099;
				}
				else
				{
					num11 = 646239436;
					num12 = 646239436;
				}
				num = num11 ^ (int)(num2 * 618233785);
				continue;
			}
			case 5u:
				_session = 0;
				num = (int)((num2 * 80520370) ^ 0x67B2347);
				continue;
			case 4u:
			{
				int num7;
				int num8;
				if (!tacCatchUp.Running)
				{
					num7 = 668388683;
					num8 = 668388683;
				}
				else
				{
					num7 = 160145221;
					num8 = 160145221;
				}
				num = num7 ^ (int)(num2 * 371356090);
				continue;
			}
			case 3u:
				Start(_env);
				num = ((int)num2 * -517199262) ^ 0x4391FEEC;
				continue;
			case 2u:
			{
				int num3;
				int num4;
				if (!flag)
				{
					num3 = -107648529;
					num4 = -107648529;
				}
				else
				{
					num3 = -1642239693;
					num4 = -1642239693;
				}
				num = num3 ^ (int)(num2 * 1058846220);
				continue;
			}
			case 1u:
				defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_6<string>(-884940141));
				num = 853152550;
				continue;
			default:
				return;
			case 0u:
				goto IL_03ed;
			case 15u:
				return;
				IL_0072:
				flag2 = (byte)num5 != 0;
				num = 1038764937;
				continue;
				IL_0050:
				flag = (byte)num6 != 0;
				num = 197285891;
				continue;
			}
			int num21;
			if (!flag)
			{
				num = 1336068668;
				num21 = 1336068668;
			}
			else
			{
				num = 1830309201;
				num21 = 1830309201;
			}
			continue;
			IL_0147:
			int num22;
			if (flag2)
			{
				num = 2080271423;
				num22 = 2080271423;
			}
			else
			{
				num = 1569050497;
				num22 = 1569050497;
			}
			continue;
			end_IL_036e:
			break;
		}
		goto IL_0214;
		IL_03ed:
		env = _env;
		num = 1142554393;
		goto IL_036e;
	}

	private static void Start(TacEnvironment env)
	{
		try
		{
			SmoothRecipe recipe = CloudRecipes.Smooth();
			TacAdb tacAdb = default;
			TacAdb.Result result = default;
			string output = default;
			while (true)
			{
				int num = -625935798;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -815022833)) % 6)
					{
					case 5u:
						tacAdb = new TacAdb(env);
						tacAdb.ConnectVerified((string _) =>
						{
						});
						result = tacAdb.Shell(_003CModule_003E.smethod_5<string>(-1268564746), _003CModule_003E.smethod_4<string>(-1888956790));
						num = -1643080578;
						continue;
					case 4u:
					{
						TacCatchUp tacCatchUp = new TacCatchUp(env, tacAdb.Serial, recipe, TacMouseKeeper.Diag);
						tacCatchUp.Start(output);
						_catch = tacCatchUp;
						int num3;
						if (!_announced)
						{
							num = -325424439;
							num3 = -325424439;
						}
						else
						{
							num = -1047406824;
							num3 = -1047406824;
						}
						continue;
					}
					case 2u:
						TacLog.Write(_003CModule_003E.smethod_3<string>(122127841));
						num = -1047406824;
						continue;
					case 1u:
						output = result.Output;
						num = (int)((num2 * 290166137) ^ 0x150B865E);
						continue;
					case 0u:
						break;
					default:
						_announced = true;
						return;
					}
					break;
				}
			}
		}
		catch (Exception ex)
		{
			_retryAt = Environment.TickCount64 + 15000L;
			while (true)
			{
				int num4 = -963801858;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num4 ^ -815022833)) % 3)
					{
					case 1u:
						goto IL_013b;
					default:
						return;
					case 2u:
						break;
					case 0u:
						return;
					}
					break;
					IL_013b:
					TacMouseKeeper.Diag(_003CModule_003E.smethod_6<string>(-221741131) + ex.Message);
					num4 = -372310923;
				}
			}
		}
	}

	private static void Stop(TacCatchUp c, string why)
	{
		_catch = null;
		try
		{
			c.Dispose();
		}
		catch
		{
		}
		_session += c.CatchUps;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(55, 4);
		defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_3<string>(1332079922));
		while (true)
		{
			int num = -1461714985;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -78889768)) % 8)
				{
				case 7u:
					defaultInterpolatedStringHandler.AppendFormatted(why);
					defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_5<string>(-1013298668));
					num = -1249883126;
					continue;
				case 6u:
					defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_6<string>(853257689));
					TacMouseKeeper.Diag(defaultInterpolatedStringHandler.ToStringAndClear());
					num = -1251846719;
					continue;
				case 5u:
					defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_6<string>(-2095447090));
					defaultInterpolatedStringHandler.AppendFormatted(c.CountsAdded);
					num = -320583618;
					continue;
				case 4u:
					defaultInterpolatedStringHandler.AppendFormatted(c.CatchUps);
					num = ((int)num2 * -207707390) ^ 0x6FEC7D05;
					continue;
				case 2u:
					defaultInterpolatedStringHandler.AppendFormatted(c.ReGrips);
					num = (int)((num2 * 471917216) ^ 0x27A5ACB0);
					continue;
				case 0u:
					defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_4<string>(-916429970));
					num = -1744419388;
					continue;
				default:
					return;
				case 3u:
					break;
				case 1u:
					return;
				}
				break;
			}
		}
	}

	private static nint OnMessage(nint hwnd, uint msg, nint wParam, nint lParam)
	{
		if (msg == 255)
		{
			uint size = default;
			uint num3 = default;
			TacCatchUp tacCatchUp = default;
			int num8 = default;
			int num9 = default;
			uint num10 = default;
			while (true)
			{
				int num = -1360971510;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -1959929493)) % 7)
					{
					case 6u:
						break;
					case 5u:
						GetRawInputData(lParam, 268435459u, IntPtr.Zero, ref size, num3);
						num = (int)((num2 * 208201484) ^ 0x6BCE5701);
						continue;
					case 4u:
						goto IL_004f;
					case 3u:
						goto IL_0066;
					case 2u:
						size = 0u;
						num3 = (uint)Marshal.SizeOf<RawInputHeader>();
						num = (int)((num2 * 1446130328) ^ 0x650B1A0);
						continue;
					case 0u:
						goto end_IL_009a;
					default:
						goto IL_00cf;
					}
					if (size >= 1024)
					{
						goto end_IL_00c8;
					}
					num = (int)((num2 * 969396443) ^ 0x7F082B5A);
					continue;
					IL_00cf:
					nint num4 = Marshal.AllocHGlobal((int)size);
					try
					{
						if (GetRawInputData(lParam, 268435459u, num4, ref size, num3) != size)
						{
							goto end_IL_00c8;
						}
						while (true)
						{
							IL_0239:
							int num5 = -972401480;
							while (true)
							{
								switch ((num2 = (uint)(num5 ^ -1959929493)) % 8)
								{
								case 7u:
									tacCatchUp.AddMouse(num8, num9);
									num5 = -1848553954;
									continue;
								case 6u:
								{
									int num13;
									int num14;
									if (num10 == 1347175253)
									{
										num13 = 2114238890;
										num14 = 2114238890;
									}
									else
									{
										num13 = 349777251;
										num14 = 349777251;
									}
									num5 = num13 ^ (int)(num2 * 1458791046);
									continue;
								}
								case 4u:
								{
									int num17;
									int num18;
									if (num8 == 0)
									{
										num17 = -1831236875;
										num18 = -1831236875;
									}
									else
									{
										num17 = -1244644104;
										num18 = -1244644104;
									}
									num5 = num17 ^ (int)(num2 * 1333462943);
									continue;
								}
								case 3u:
								{
									int num15;
									int num16;
									if (Marshal.PtrToStructure<RawInputHeader>(num4).Type != 0)
									{
										num15 = 260760084;
										num16 = 260760084;
									}
									else
									{
										num15 = 522341800;
										num16 = 522341800;
									}
									num5 = num15 ^ ((int)num2 * -1554293874);
									continue;
								}
								case 2u:
								{
									int num19;
									int num20;
									if (num9 == 0)
									{
										num19 = 541475102;
										num20 = 541475102;
									}
									else
									{
										num19 = 1588086332;
										num20 = 1588086332;
									}
									num5 = num19 ^ (int)(num2 * 926176640);
									continue;
								}
								case 1u:
								{
									int num6 = (int)num3;
									ushort num7 = (ushort)Marshal.ReadInt16(num4, num6);
									num8 = Marshal.ReadInt32(num4, num6 + 12);
									num9 = Marshal.ReadInt32(num4, num6 + 16);
									num10 = (uint)Marshal.ReadInt32(num4, num6 + 20);
									int num11;
									int num12;
									if ((num7 & 1) == 0)
									{
										num11 = 2098102818;
										num12 = 2098102818;
									}
									else
									{
										num11 = 1942128457;
										num12 = 1942128457;
									}
									num5 = num11 ^ (int)(num2 * 144122143);
									continue;
								}
								default:
									goto end_IL_0207;
								case 0u:
									break;
								case 5u:
									goto end_IL_0207;
								}
								goto IL_0239;
								continue;
								end_IL_0207:
								break;
							}
							break;
						}
					}
					finally
					{
						Marshal.FreeHGlobal(num4);
					}
					goto end_IL_00c8;
					IL_0066:
					tacCatchUp = _catch;
					if (tacCatchUp == null)
					{
						goto end_IL_00c8;
					}
					num = ((int)num2 * -2034624952) ^ -1785199759;
					continue;
					IL_004f:
					if (size == 0)
					{
						goto end_IL_00c8;
					}
					num = (int)((num2 * 447518952) ^ 0x4AC876F0);
					continue;
					end_IL_009a:
					break;
				}
				continue;
				end_IL_00c8:
				break;
			}
		}
		return DefWindowProc(hwnd, msg, wParam, lParam);
	}

	[DllImport("user32.dll")]
	private static extern uint GetRawInputData(nint raw, uint cmd, nint data, ref uint size, uint header);

	[DllImport("user32.dll")]
	private static extern bool RegisterRawInputDevices(RawInputDevice[] devices, uint count, uint size);

	[DllImport("user32.dll", CharSet = CharSet.Unicode)]
	private static extern ushort RegisterClassEx(ref WndClassEx wc);

	[DllImport("user32.dll", CharSet = CharSet.Unicode)]
	private static extern nint CreateWindowEx(uint ex, string cls, string name, uint style, int x, int y, int w, int h, nint parent, nint menu, nint inst, nint param);

	[DllImport("user32.dll")]
	private static extern nint DefWindowProc(nint hwnd, uint msg, nint wParam, nint lParam);

	[DllImport("user32.dll")]
	private static extern nuint SetTimer(nint hwnd, nuint id, uint ms, TimerProc proc);

	[DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
	private static extern nint GetModuleHandle(string? name);
}
