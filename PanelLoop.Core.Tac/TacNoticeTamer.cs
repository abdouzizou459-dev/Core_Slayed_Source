using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;

namespace PanelLoop.Core.Tac;

public static class TacNoticeTamer
{
	private delegate void WinEventProc(nint hook, uint evt, nint hwnd, int idObject, int idChild, uint thread, uint time);

	private struct Rect
	{
		public int Left;

		public int Top;

		public int Right;

		public int Bottom;
	}

	private struct Msg
	{
		public nint Hwnd;

		public uint Message;

		public nint WParam;

		public nint LParam;

		public uint Time;

		public int X;

		public int Y;
	}

	private const uint EventObjectShow = 32770u;

	private const uint EventObjectLocationChange = 32779u;

	private const uint WineventOutOfContext = 0u;

	private const uint WineventSkipOwnProcess = 2u;

	private const int ObjidWindow = 0;

	private const int GwlStyle = -16;

	private const int GwlExStyle = -20;

	private const long WsChild = 1073741824L;

	private const long WsCaption = 12582912L;

	private const long WsExTopmost = 8L;

	private const long WsExTransparent = 32L;

	private const long WsExToolWindow = 128L;

	private const long WsExLayered = 524288L;

	private const long WsExNoActivate = 134217728L;

	private static readonly nint HwndNoTopmost = new IntPtr(-2);

	private const uint SwpNoSize = 1u;

	private const uint SwpNoMove = 2u;

	private const uint SwpNoActivate = 16u;

	private const uint SwpNoOwnerZOrder = 512u;

	private static int _started;

	private static WinEventProc? _proc;

	private static readonly Dictionary<uint, bool> TacPids = new Dictionary<uint, bool>();

	private static readonly HashSet<nint> Done;

	private static bool _logged;

	private static int _spied;

	private const int SwHide = 0;

	private const uint GaRoot = 2u;

	private static string SpyFile => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), _003CModule_003E.smethod_2<string>(1051637412), _003CModule_003E.smethod_5<string>(1406657963));

	public static void Start()
	{
		if (!OperatingSystem.IsWindows())
		{
			return;
		}
		while (true)
		{
			int num = -1897489227;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -835902900)) % 5)
				{
				case 4u:
				{
					Thread thread = new Thread(Loop);
					thread.IsBackground = true;
					thread.Name = _003CModule_003E.smethod_6<string>(73177852);
					thread.Start();
					num = -1216238666;
					continue;
				}
				case 1u:
				{
					int num3;
					int num4;
					if (Interlocked.Exchange(ref _started, 1) != 1)
					{
						num3 = -1190935431;
						num4 = -1190935431;
					}
					else
					{
						num3 = -2016993083;
						num4 = -2016993083;
					}
					num = num3 ^ (int)(num2 * 1633366343);
					continue;
				}
				default:
					return;
				case 2u:
					break;
				case 0u:
					return;
				case 3u:
					return;
				}
				break;
			}
		}
	}

	private static void Loop()
	{
		try
		{
			_proc = OnEvent;
			nint num = SetWinEventHook(32770u, 32770u, IntPtr.Zero, _proc, 0u, 0u, 2u);
			nint num4 = default;
			Msg msg = default;
			while (true)
			{
				int num2 = 690387106;
				while (true)
				{
					uint num3;
					switch ((num3 = (uint)(num2 ^ 0x2F37AF57)) % 13)
					{
					case 12u:
					{
						int num7;
						int num8;
						if (num4 == IntPtr.Zero)
						{
							num7 = 1611214088;
							num8 = 1611214088;
						}
						else
						{
							num7 = 1157883048;
							num8 = 1157883048;
						}
						num2 = num7 ^ ((int)num3 * -2043479371);
						continue;
					}
					case 11u:
						num2 = (int)(num3 * 1829748871) ^ -907816254;
						continue;
					case 10u:
					{
						int num9;
						if (GetMessage(out msg, IntPtr.Zero, 0u, 0u) > 0)
						{
							num2 = 2022708489;
							num9 = 2022708489;
						}
						else
						{
							num2 = 1592479460;
							num9 = 1592479460;
						}
						continue;
					}
					case 8u:
						UnhookWinEvent(num4);
						num2 = ((int)num3 * -874578045) ^ -903380829;
						continue;
					case 6u:
						TacMouseKeeper.Install();
						num2 = 1144231772;
						continue;
					case 4u:
						DispatchMessage(ref msg);
						num2 = ((int)num3 * -1881349133) ^ 0x6AE178A;
						continue;
					case 3u:
						TranslateMessage(ref msg);
						num2 = (int)(num3 * 1414306464) ^ -855459262;
						continue;
					case 2u:
					{
						int num5;
						int num6;
						if (num == IntPtr.Zero)
						{
							num5 = 1870730371;
							num6 = 1870730371;
						}
						else
						{
							num5 = 780073279;
							num6 = 780073279;
						}
						num2 = num5 ^ (int)(num3 * 1220333867);
						continue;
					}
					case 1u:
						num4 = SetWinEventHook(32779u, 32779u, IntPtr.Zero, _proc, 0u, 0u, 2u);
						num2 = ((int)num3 * -273135684) ^ 0x5AA91F21;
						continue;
					case 0u:
						UnhookWinEvent(num);
						num2 = 946921830;
						continue;
					default:
						return;
					case 7u:
						break;
					case 5u:
						return;
					case 9u:
						TacLog.Write(_003CModule_003E.smethod_3<string>(1171747503));
						return;
					}
					break;
				}
			}
		}
		catch (Exception ex)
		{
			TacLog.Write(_003CModule_003E.smethod_3<string>(822703852) + ex.Message);
		}
	}

	private static void OnEvent(nint hook, uint evt, nint hwnd, int idObject, int idChild, uint thread, uint time)
	{
		if (idObject != 0)
		{
			return;
		}
		Rect rect = default;
		bool flag = default;
		while (true)
		{
			int num = 2001005292;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0xCF26759)) % 5)
				{
				case 2u:
				{
					int num17;
					int num18;
					if (idChild == 0)
					{
						num17 = -68541293;
						num18 = -68541293;
					}
					else
					{
						num17 = -1530367816;
						num18 = -1530367816;
					}
					num = num17 ^ (int)(num2 * 2027252906);
					continue;
				}
				case 1u:
				{
					int num15;
					int num16;
					if (hwnd == IntPtr.Zero)
					{
						num15 = -1361861878;
						num16 = -1361861878;
					}
					else
					{
						num15 = -1822067347;
						num16 = -1822067347;
					}
					num = num15 ^ ((int)num2 * -1395701936);
					continue;
				}
				case 4u:
					break;
				default:
					try
					{
						GetWindowThreadProcessId(hwnd, out var pid);
						while (true)
						{
							int num3 = 1270621505;
							while (true)
							{
								switch ((num2 = (uint)(num3 ^ 0xCF26759)) % 14)
								{
								case 12u:
									TacMouseKeeper.OnNotice(pid);
									num3 = (int)((num2 * 1109993224) ^ 0x566973BC);
									continue;
								case 11u:
								{
									int num5;
									int num6;
									if (rect.Right - rect.Left >= (rect.Bottom - rect.Top) * 6)
									{
										num5 = 1873591334;
										num6 = 1873591334;
									}
									else
									{
										num5 = 1876746701;
										num6 = 1876746701;
									}
									num3 = num5 ^ ((int)num2 * -1977514005);
									continue;
								}
								case 10u:
									Tame(hwnd);
									num3 = 1422024536;
									continue;
								case 7u:
								{
									int num7;
									int num8;
									if (Done.Contains(hwnd))
									{
										num7 = 48206231;
										num8 = 48206231;
									}
									else
									{
										num7 = 614845438;
										num8 = 614845438;
									}
									num3 = num7 ^ ((int)num2 * -307551614);
									continue;
								}
								case 5u:
								{
									int num11;
									int num12;
									if ((evt == 32770) | flag)
									{
										num11 = -2109739139;
										num12 = -2109739139;
									}
									else
									{
										num11 = -477982459;
										num12 = -477982459;
									}
									num3 = num11 ^ (int)(num2 * 1987245954);
									continue;
								}
								case 4u:
								{
									int num13;
									int num14;
									if (!IsTac(pid))
									{
										num13 = -2078638187;
										num14 = -2078638187;
									}
									else
									{
										num13 = -1182098228;
										num14 = -1182098228;
									}
									num3 = num13 ^ (int)(num2 * 382392049);
									continue;
								}
								case 3u:
								{
									int num9;
									int num10;
									if (GetWindowRect(hwnd, out rect))
									{
										num9 = -1323404450;
										num10 = -1323404450;
									}
									else
									{
										num9 = -1295166200;
										num10 = -1295166200;
									}
									num3 = num9 ^ ((int)num2 * -1974649020);
									continue;
								}
								case 2u:
								{
									int num4;
									if (!flag)
									{
										num3 = 190241519;
										num4 = 190241519;
									}
									else
									{
										num3 = 757322441;
										num4 = 757322441;
									}
									continue;
								}
								case 1u:
									flag = IsNotice(hwnd);
									num3 = 51606912;
									continue;
								case 0u:
									Spy(hwnd, evt, flag);
									num3 = ((int)num2 * -2067552326) ^ 0x126F33CB;
									continue;
								default:
									return;
								case 9u:
									break;
								case 6u:
									return;
								case 8u:
									return;
								case 13u:
									return;
								}
								break;
							}
						}
					}
					catch
					{
						return;
					}
				case 0u:
					return;
				}
				break;
			}
		}
	}

	internal static bool IsNotice(nint hwnd)
	{
		long num = ((IntPtr)GetWindowLongPtrW(hwnd, -16)).ToInt64();
		long num2 = ((IntPtr)GetWindowLongPtrW(hwnd, -20)).ToInt64();
		if ((num & 0x40C00000L) != 0L)
		{
			goto IL_0074;
		}
		goto IL_011b;
		IL_0074:
		int num3 = -1292662579;
		goto IL_00cd;
		IL_00cd:
		StringBuilder stringBuilder = default;
		Rect rect = default;
		while (true)
		{
			uint num4;
			switch ((num4 = (uint)(num3 ^ -1129793399)) % 11)
			{
			case 9u:
				stringBuilder = new StringBuilder(128);
				num3 = -2094869768;
				continue;
			case 8u:
				GetClassName(hwnd, stringBuilder, stringBuilder.Capacity);
				num3 = ((int)num4 * -701807242) ^ 0x2D7B784B;
				continue;
			case 6u:
				break;
			case 4u:
				goto IL_007b;
			case 3u:
				goto IL_009e;
			case 5u:
				goto IL_011b;
			case 0u:
				return false;
			case 1u:
				return false;
			case 2u:
				return false;
			default:
			{
				int w = rect.Right - rect.Left;
				int h = rect.Bottom - rect.Top;
				return IsNoticeSize(w, h);
			}
			case 10u:
				return false;
			}
			break;
			IL_009e:
			int num5;
			if (!stringBuilder.ToString().Contains(_003CModule_003E.smethod_3<string>(1085656660), StringComparison.Ordinal))
			{
				num3 = -984907796;
				num5 = -984907796;
			}
			else
			{
				num3 = -534635262;
				num5 = -534635262;
			}
			continue;
			IL_007b:
			int num6;
			if (GetWindowRect(hwnd, out rect))
			{
				num3 = -862780799;
				num6 = -862780799;
			}
			else
			{
				num3 = -398412544;
				num6 = -398412544;
			}
		}
		goto IL_0074;
		IL_011b:
		int num7;
		if ((num2 & 0x80088L) == 524424L)
		{
			num3 = -1861112738;
			num7 = -1861112738;
		}
		else
		{
			num3 = -213310337;
			num7 = -213310337;
		}
		goto IL_00cd;
	}

	internal static bool IsNoticeSize(int w, int h)
	{
		if (h >= 30)
		{
			while (true)
			{
				int num = -1514674855;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -1331594828)) % 6)
					{
					case 5u:
					{
						int num7;
						int num8;
						if (w < 250)
						{
							num7 = -1436156886;
							num8 = -1436156886;
						}
						else
						{
							num7 = -1794179780;
							num8 = -1794179780;
						}
						num = num7 ^ ((int)num2 * -959245362);
						continue;
					}
					case 2u:
					{
						int num5;
						int num6;
						if (w > 1900)
						{
							num5 = 301865278;
							num6 = 301865278;
						}
						else
						{
							num5 = 245981548;
							num6 = 245981548;
						}
						num = num5 ^ ((int)num2 * -134215025);
						continue;
					}
					case 1u:
					{
						int num3;
						int num4;
						if (h <= 260)
						{
							num3 = 1923205915;
							num4 = 1923205915;
						}
						else
						{
							num3 = 1379034452;
							num4 = 1379034452;
						}
						num = num3 ^ (int)(num2 * 143365812);
						continue;
					}
					case 3u:
						break;
					case 0u:
						return (double)w >= (double)h * 3.5;
					default:
						goto end_IL_00af;
					}
					break;
				}
				continue;
				end_IL_00af:
				break;
			}
		}
		return false;
	}

	private static void Tame(nint hwnd)
	{
		nint windowLongPtrW = GetWindowLongPtrW(hwnd, -20);
		long num4 = default;
		while (true)
		{
			int num = 689697810;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x1B84B726)) % 12)
				{
				case 11u:
					SetWindowPos(hwnd, HwndNoTopmost, 0, 0, 0, 0, 531u);
					num = ((int)num2 * -1951407921) ^ -1151966114;
					continue;
				case 10u:
					_logged = true;
					num = (int)((num2 * 1355503775) ^ 0x7DA043D7);
					continue;
				case 9u:
					ShowWindow(hwnd, 0);
					num = ((int)num2 * -1307096181) ^ 0x193B2077;
					continue;
				case 8u:
				{
					int num5;
					int num6;
					if (Done.Count > 256)
					{
						num5 = -1157279037;
						num6 = -1157279037;
					}
					else
					{
						num5 = -222204898;
						num6 = -222204898;
					}
					num = num5 ^ (int)(num2 * 788480835);
					continue;
				}
				case 6u:
					Done.Add(hwnd);
					num = ((int)num2 * -1223637500) ^ -763606878;
					continue;
				case 5u:
					SetWindowLongPtrW(hwnd, -20, new IntPtr(num4 | 0x20L));
					num = ((int)num2 * -1772263111) ^ 0x3B292748;
					continue;
				case 4u:
					num4 = ((IntPtr)windowLongPtrW).ToInt64();
					num = (int)((num2 * 570310060) ^ 0x60C61087);
					continue;
				case 3u:
					TacLog.Write(_003CModule_003E.smethod_4<string>(1188984211));
					num = 935948569;
					continue;
				case 1u:
					Done.Clear();
					num = ((int)num2 * -502134757) ^ 0x96CC6A1;
					continue;
				case 0u:
				{
					int num3;
					if (_logged)
					{
						num = 935948569;
						num3 = 935948569;
					}
					else
					{
						num = 883401120;
						num3 = 883401120;
					}
					continue;
				}
				default:
					return;
				case 2u:
					break;
				case 7u:
					return;
				}
				break;
			}
		}
	}

	private static void Spy(nint hwnd, uint evt, bool notice)
	{
	}

	private static bool IsTac(uint pid)
	{
		if (TacPids.TryGetValue(pid, out var value))
		{
			uint num = 364496386u;
			return value;
		}
		try
		{
			Process processById = Process.GetProcessById((int)pid);
			try
			{
				value = string.Equals(processById.ProcessName, _003CModule_003E.smethod_3<string>(589678539), StringComparison.OrdinalIgnoreCase);
			}
			finally
			{
				if (processById != null)
				{
					while (true)
					{
						IL_006d:
						int num2 = -1180728335;
						while (true)
						{
							uint num;
							switch ((num = (uint)(num2 ^ -170554594)) % 3)
							{
							case 1u:
								goto IL_003d;
							default:
								goto end_IL_0050;
							case 0u:
								break;
							case 2u:
								goto end_IL_0050;
							}
							goto IL_006d;
							IL_003d:
							((IDisposable)processById).Dispose();
							num2 = ((int)num * -371836124) ^ 0x368D3274;
							continue;
							end_IL_0050:
							break;
						}
						break;
					}
				}
			}
		}
		catch
		{
			value = false;
		}
		if (TacPids.Count > 512)
		{
			while (true)
			{
				int num3 = -898437469;
				while (true)
				{
					uint num;
					switch ((num = (uint)(num3 ^ -170554594)) % 3)
					{
					case 1u:
						TacPids.Clear();
						num3 = ((int)num * -1966127051) ^ -1832076691;
						continue;
					case 0u:
						break;
					default:
						goto end_IL_00c3;
					}
					break;
				}
				continue;
				end_IL_00c3:
				break;
			}
		}
		TacPids[pid] = value;
		return value;
	}

	[DllImport("user32.dll")]
	private static extern nint SetWinEventHook(uint min, uint max, nint module, WinEventProc proc, uint pid, uint thread, uint flags);

	[DllImport("user32.dll")]
	private static extern bool UnhookWinEvent(nint hook);

	[DllImport("user32.dll")]
	private static extern int GetMessage(out Msg msg, nint hwnd, uint min, uint max);

	[DllImport("user32.dll")]
	private static extern bool TranslateMessage(ref Msg msg);

	[DllImport("user32.dll")]
	private static extern nint DispatchMessage(ref Msg msg);

	[DllImport("user32.dll")]
	private static extern uint GetWindowThreadProcessId(nint hwnd, out uint pid);

	[DllImport("user32.dll")]
	private static extern nint GetWindowLongPtrW(nint hwnd, int index);

	[DllImport("user32.dll")]
	private static extern nint SetWindowLongPtrW(nint hwnd, int index, nint value);

	[DllImport("user32.dll")]
	private static extern bool GetWindowRect(nint hwnd, out Rect rect);

	[DllImport("user32.dll")]
	private static extern bool SetWindowPos(nint hwnd, nint after, int x, int y, int cx, int cy, uint flags);

	[DllImport("user32.dll")]
	private static extern bool ShowWindow(nint hwnd, int cmd);

	[DllImport("user32.dll")]
	private static extern bool IsWindowVisible(nint hwnd);

	[DllImport("user32.dll")]
	private static extern nint GetAncestor(nint hwnd, uint flags);

	[DllImport("user32.dll", CharSet = CharSet.Unicode)]
	private static extern int GetClassName(nint hwnd, StringBuilder name, int max);

	static TacNoticeTamer()
	{
		while (true)
		{
			int num = -1145995241;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -1528003170)) % 3)
				{
				case 2u:
					goto IL_0018;
				default:
					return;
				case 0u:
					break;
				case 1u:
					return;
				}
				break;
				IL_0018:
				Done = new HashSet<nint>();
				num = (int)((num2 * 732270796) ^ 0x730AC089);
			}
		}
	}
}
