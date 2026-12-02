using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json.Nodes;

namespace PanelLoop.Core.Tac;

public static class TacFrameGen
{
	public readonly record struct Choice(bool On, int Multiplier, bool LowDelay)
	{
		public bool Generates
		{
			get
			{
				if (On)
				{
					return Multiplier != 1;
				}
				return false;
			}
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_003CModule_003E.smethod_5<string>(-342047450));
			stringBuilder.Append(_003CModule_003E.smethod_6<string>(2131187146));
			while (true)
			{
				int num = 231493158;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ 0x789F9513)) % 5)
					{
					case 3u:
						stringBuilder.Append(' ');
						num = (int)(num2 * 664700451) ^ -492634688;
						continue;
					case 2u:
					{
						int num3;
						int num4;
						if (PrintMembers(stringBuilder))
						{
							num3 = 1449208818;
							num4 = 1449208818;
						}
						else
						{
							num3 = 889033993;
							num4 = 889033993;
						}
						num = num3 ^ (int)(num2 * 195659321);
						continue;
					}
					case 1u:
						stringBuilder.Append('}');
						num = 649287086;
						continue;
					case 0u:
						break;
					default:
						return stringBuilder.ToString();
					}
					break;
				}
			}
		}

		[CompilerGenerated]
		private bool PrintMembers(StringBuilder builder)
		{
			builder.Append(_003CModule_003E.smethod_3<string>(-1371904030));
			while (true)
			{
				int num = -2055429182;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -1091199101)) % 5)
					{
					case 4u:
						builder.Append(LowDelay.ToString());
						num = ((int)num2 * -1508152871) ^ -860778725;
						continue;
					case 3u:
						builder.Append(_003CModule_003E.smethod_2<string>(-791805430));
						num = -1842734709;
						continue;
					case 1u:
						builder.Append(On.ToString());
						builder.Append(_003CModule_003E.smethod_3<string>(-1666201562));
						builder.Append(Multiplier.ToString());
						num = -193837628;
						continue;
					case 0u:
						break;
					default:
						builder.Append(_003CModule_003E.smethod_3<string>(99369334));
						builder.Append(Generates.ToString());
						return true;
					}
					break;
				}
			}
		}

		[CompilerGenerated]
		public bool Equals(Choice other)
		{
			if (EqualityComparer<bool>.Default.Equals(On__BackingField, other.On__BackingField))
			{
				while (true)
				{
					int num = 309453551;
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)(num ^ 0x3FADC480)) % 4)
						{
						case 3u:
						{
							int num3;
							int num4;
							if (!EqualityComparer<int>.Default.Equals(Multiplier__BackingField, other.Multiplier__BackingField))
							{
								num3 = 418005031;
								num4 = 418005031;
							}
							else
							{
								num3 = 1485478588;
								num4 = 1485478588;
							}
							num = num3 ^ ((int)num2 * -363095442);
							continue;
						}
						case 0u:
							break;
						case 2u:
							return EqualityComparer<bool>.Default.Equals(LowDelay__BackingField, other.LowDelay__BackingField);
						default:
							goto end_IL_0072;
						}
						break;
					}
					continue;
					end_IL_0072:
					break;
				}
			}
			return false;
		}
	}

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

	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	private struct MonitorInfoEx
	{
		public int Size;

		public Rect Monitor;

		public Rect Work;

		public uint Flags;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
		public string Device;
	}

	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	private struct DevMode
	{
		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
		public string DeviceName;

		public short SpecVersion;

		public short DriverVersion;

		public short Size;

		public short DriverExtra;

		public int Fields;

		public int PositionX;

		public int PositionY;

		public int Orientation;

		public int FixedOutput;

		public short Color;

		public short Duplex;

		public short short_0;

		public short TTOption;

		public short Collate;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
		public string FormName;

		public short LogPixels;

		public int BitsPerPel;

		public int PelsWidth;

		public int PelsHeight;

		public int DisplayFlags;

		public int DisplayFrequency;
	}

	public const int GameFps = 120;

	public const int Auto = 0;

	public const int Off = 1;

	internal static string? ChoiceFileForTests;

	internal static string? NvidiaFileForTests;

	public const int OwnMin = 60;

	public const int OwnMax = 300;

	public const int Own = 0;

	public const bool OwnAvailable = false;

	private static readonly int[] CommonRates = new int[19]
	{
		60, 75, 90, 100, 120, 144, 160, 165, 170, 175,
		180, 200, 240, 280, 300, 360, 480, 500, 540
	};

	private static string ChoiceFile => ChoiceFileForTests ?? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), _003CModule_003E.smethod_5<string>(928004062), _003CModule_003E.smethod_2<string>(-1765568817));

	public static Choice Current
	{
		get
		{
			Choice result = default;
			try
			{
				if (!File.Exists(ChoiceFile))
				{
					goto IL_0068;
				}
				goto IL_00e2;
				IL_0068:
				int num = 124147503;
				goto IL_006d;
				IL_006d:
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ 0x7B3C1F01)) % 6)
					{
					case 2u:
						result = new Choice(On: false, 1, LowDelay: true);
						num = (int)((num2 * 1365045709) ^ 0x6910EBCA);
						continue;
					case 0u:
						break;
					default:
						goto end_IL_0000;
					case 1u:
						goto IL_0097;
					case 5u:
						goto IL_00e2;
					case 3u:
						goto end_IL_0000;
					case 4u:
						goto end_IL_0000;
					}
					break;
				}
				goto IL_0068;
				IL_0097:
				string[] array = default;
				int num3 = ((array[0].Trim() == _003CModule_003E.smethod_2<string>(-344290571)) ? 1 : 0);
				goto IL_0012;
				IL_0012:
				int multiplier = ((array.Length <= 1 || !int.TryParse(array[1].Trim(), out var result2) || result2 < 0 || result2 > 6) ? 1 : result2);
				bool lowDelay = array.Length < 3 || array[2].Trim() != _003CModule_003E.smethod_2<string>(1036926834);
				result = new Choice((byte)num3 != 0, multiplier, lowDelay);
				num = 976259003;
				goto IL_006d;
				IL_00e2:
				array = File.ReadAllLines(ChoiceFile);
				if (array.Length == 0)
				{
					num3 = 0;
					goto IL_0012;
				}
				num = 2039866618;
				goto IL_006d;
				end_IL_0000:;
			}
			catch
			{
				while (true)
				{
					IL_0133:
					int num4 = 1775369158;
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)(num4 ^ 0x7B3C1F01)) % 3)
						{
						case 1u:
							goto IL_00fd;
						default:
							goto end_IL_0115;
						case 2u:
							break;
						case 0u:
							goto end_IL_0115;
						}
						goto IL_0133;
						IL_00fd:
						result = new Choice(On: false, 1, LowDelay: true);
						num4 = ((int)num2 * -982466727) ^ 0x789FF492;
						continue;
						end_IL_0115:
						break;
					}
					break;
				}
			}
			return result;
		}
		set
		{
			try
			{
				Directory.CreateDirectory(Path.GetDirectoryName(ChoiceFile));
				File.WriteAllLines(ChoiceFile, new string[3]
				{
					value.On ? _003CModule_003E.smethod_2<string>(-344290571) : _003CModule_003E.smethod_2<string>(2001022014),
					value.Multiplier.ToString(),
					value.LowDelay ? _003CModule_003E.smethod_2<string>(823716599) : _003CModule_003E.smethod_3<string>(-1154336783)
				});
			}
			catch
			{
			}
		}
	}

	private static string NvidiaFile => NvidiaFileForTests ?? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), _003CModule_003E.smethod_3<string>(739661763), _003CModule_003E.smethod_2<string>(-242334576));

	public static bool NvidiaRecording
	{
		get
		{
			bool result = default;
			try
			{
				int num;
				if (!File.Exists(NvidiaFile))
				{
					num = 0;
					goto IL_002d;
				}
				goto IL_0050;
				IL_0050:
				int num2 = -1533031012;
				goto IL_0033;
				IL_002d:
				result = (byte)num != 0;
				num2 = -1101447291;
				goto IL_0033;
				IL_0033:
				uint num3;
				switch ((num3 = (uint)(num2 ^ -307075960)) % 3)
				{
				case 1u:
					break;
				default:
					goto end_IL_0000;
				case 0u:
					goto IL_0050;
				case 2u:
					goto end_IL_0000;
				}
				num = ((File.ReadAllText(NvidiaFile).Trim() == _003CModule_003E.smethod_6<string>(-1525721060)) ? 1 : 0);
				goto IL_002d;
				end_IL_0000:;
			}
			catch
			{
				while (true)
				{
					IL_0088:
					int num4 = -1734225518;
					while (true)
					{
						uint num3;
						switch ((num3 = (uint)(num4 ^ -307075960)) % 3)
						{
						case 1u:
							goto IL_005c;
						default:
							goto end_IL_006b;
						case 2u:
							break;
						case 0u:
							goto end_IL_006b;
						}
						goto IL_0088;
						IL_005c:
						result = false;
						num4 = ((int)num3 * -2029209703) ^ -1179832817;
						continue;
						end_IL_006b:
						break;
					}
					break;
				}
			}
			return result;
		}
		set
		{
			try
			{
				Directory.CreateDirectory(Path.GetDirectoryName(NvidiaFile));
				while (true)
				{
					int num = -623681912;
					while (true)
					{
						string nvidiaFile;
						string contents;
						switch ((uint)(num ^ -1373464801) % 3u)
						{
						case 1u:
							nvidiaFile = NvidiaFile;
							contents = (value ? _003CModule_003E.smethod_4<string>(-1071241841) : _003CModule_003E.smethod_6<string>(1422983719));
							goto IL_0030;
						default:
							return;
						case 0u:
							break;
						case 2u:
							return;
						}
						break;
						IL_0030:
						File.WriteAllText(nvidiaFile, contents);
						num = -1794289306;
					}
				}
			}
			catch
			{
			}
		}
	}

	public static Choice ForPlay
	{
		get
		{
			if (!NvidiaRecording)
			{
				goto IL_0007;
			}
			goto IL_002b;
			IL_0007:
			int num = 1594779337;
			goto IL_000c;
			IL_000c:
			Choice result = default;
			switch ((uint)(num ^ 0x7DCE72FB) % 4u)
			{
			case 3u:
				break;
			case 1u:
				goto IL_002b;
			default:
				return result;
			case 2u:
				return Current;
			}
			goto IL_0007;
			IL_002b:
			result = Current with
			{
				On = false
			};
			num = 607847771;
			goto IL_000c;
		}
	}

	public static string ExePath(TacEnvironment env)
	{
		return Path.Combine(env.AppDir, _003CModule_003E.smethod_3<string>(209075868), _003CModule_003E.smethod_5<string>(472534002));
	}

	public static bool Available(TacEnvironment env)
	{
		return File.Exists(ExePath(env));
	}

	public static IReadOnlyList<FrameGenStop> Stops(int screenHz)
	{
		List<FrameGenStop> list = new List<FrameGenStop>
		{
			new FrameGenStop(120, 1, screenHz <= 120, BeyondScreen: false)
		};
		int num3 = default;
		int[] array = default;
		int num5 = default;
		while (true)
		{
			int num = -2114381805;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -835617886)) % 12)
				{
				case 11u:
					num3++;
					num = -1450344618;
					continue;
				case 10u:
					list.Add(new FrameGenStop(screenHz, 0, SweetSpot: true, BeyondScreen: false));
					num = ((int)num2 * -1636932876) ^ 0x24F8C954;
					continue;
				case 9u:
				{
					int num8;
					int num9;
					if (screenHz <= 120)
					{
						num8 = -1140313604;
						num9 = -1140313604;
					}
					else
					{
						num8 = -117241204;
						num9 = -117241204;
					}
					num = num8 ^ ((int)num2 * -159538384);
					continue;
				}
				case 8u:
				{
					int num4;
					if (num3 < array.Length)
					{
						num = -1361992146;
						num4 = -1361992146;
					}
					else
					{
						num = -2103209995;
						num4 = -2103209995;
					}
					continue;
				}
				case 6u:
					num3 = 0;
					num = ((int)num2 * -2074137990) ^ 0x3029A0C7;
					continue;
				case 5u:
					num = ((int)num2 * -661292085) ^ -1769916227;
					continue;
				case 3u:
					list.Add(new FrameGenStop(120 * num5, num5, SweetSpot: false, 120 * num5 > screenHz));
					num = ((int)num2 * -132006512) ^ 0x3A0D45FD;
					continue;
				case 2u:
					array = new int[2] { 2, 3 };
					num = -1741364216;
					continue;
				case 1u:
				{
					int num6;
					int num7;
					if (120 * num5 == screenHz)
					{
						num6 = -1375809568;
						num7 = -1375809568;
					}
					else
					{
						num6 = -1213062060;
						num7 = -1213062060;
					}
					num = num6 ^ ((int)num2 * -1509878399);
					continue;
				}
				case 0u:
					num5 = array[num3];
					num = -1502153969;
					continue;
				case 4u:
					break;
				default:
					return list.OrderBy((FrameGenStop s) => s.Fps).ToList();
				}
				break;
			}
		}
	}

	internal static void Pin(JsonObject host, JsonObject local, Choice choice)
	{
		local[_003CModule_003E.smethod_4<string>(-1507433108)] = choice.Generates;
		while (true)
		{
			int num = -298293377;
			while (true)
			{
				switch ((uint)(num ^ -1223990802) % 4u)
				{
				case 3u:
					host[_003CModule_003E.smethod_2<string>(854479195)] = (choice.Generates ? choice.Multiplier : 0);
					num = -478495094;
					continue;
				case 1u:
					local[_003CModule_003E.smethod_5<string>(-1653999418)] = choice.LowDelay;
					num = -1327367251;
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

	public static bool SwitchedOffByTac(JsonObject host)
	{
		JsonValue jsonValue = host[_003CModule_003E.smethod_3<string>(-1872776726)] as JsonValue;
		bool value = default;
		while (true)
		{
			int num = 38654787;
			while (true)
			{
				uint num2;
				int num3;
				switch ((num2 = (uint)(num ^ 0x6DBB2047)) % 3)
				{
				case 1u:
					if (jsonValue != null)
					{
						goto IL_001b;
					}
					num3 = 0;
					goto IL_0057;
				case 2u:
					break;
				default:
					{
						num3 = (jsonValue.TryGetValue<bool>(out value) ? 1 : 0);
						goto IL_0057;
					}
					IL_0057:
					return (byte)((uint)num3 & (value ? 1u : 0u)) != 0;
				}
				break;
				IL_001b:
				num = ((int)num2 * -754665484) ^ 0x55081725;
			}
		}
	}

	public static string Describe(int multiplier)
	{
		if (multiplier != 0)
		{
			goto IL_0098;
		}
		goto IL_00d3;
		IL_0098:
		int num = 331937083;
		goto IL_009d;
		IL_009d:
		string result = default;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = default;
		while (true)
		{
			uint num2;
			switch ((num2 = (uint)(num ^ 0x29D0738D)) % 9)
			{
			case 8u:
			{
				int num3;
				int num4;
				if (multiplier != 1)
				{
					num3 = -641952342;
					num4 = -641952342;
				}
				else
				{
					num3 = -1994485955;
					num4 = -1994485955;
				}
				num = num3 ^ (int)(num2 * 1372913025);
				continue;
			}
			case 6u:
				num = ((int)num2 * -425471809) ^ -399419694;
				continue;
			case 5u:
				result = _003CModule_003E.smethod_4<string>(465880396);
				num = 1768390415;
				continue;
			case 3u:
				defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_3<string>(279494349));
				defaultInterpolatedStringHandler.AppendFormatted(multiplier);
				result = defaultInterpolatedStringHandler.ToStringAndClear();
				num = 718220875;
				continue;
			case 2u:
				num = ((int)num2 * -607884386) ^ 0x16732077;
				continue;
			case 1u:
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 1);
				num = 2060059873;
				continue;
			case 0u:
				break;
			case 4u:
				goto IL_00d3;
			default:
				return result;
			}
			break;
		}
		goto IL_0098;
		IL_00d3:
		result = _003CModule_003E.smethod_3<string>(241837821);
		num = 718220875;
		goto IL_009d;
	}

	public static int ScreenHz(nint window = 0)
	{
		try
		{
			if (window == IntPtr.Zero)
			{
				goto IL_013e;
			}
			nint num = MonitorFromWindow(window, 1u);
			goto IL_0191;
			IL_018a:
			Point p = default;
			num = MonitorFromPoint(p, 1u);
			goto IL_0191;
			IL_013e:
			int num2 = -572091049;
			goto IL_0143;
			IL_0143:
			DevMode dm = default;
			nint num6 = default;
			MonitorInfoEx mi = default;
			MonitorInfoEx monitorInfoEx = default;
			DevMode devMode = default;
			while (true)
			{
				uint num3;
				switch ((num3 = (uint)(num2 ^ -1252161372)) % 13)
				{
				case 12u:
					p = default;
					num2 = (int)((num3 * 1714288159) ^ 0x36A3BD86);
					continue;
				case 11u:
				{
					int num9;
					int num10;
					if (dm.DisplayFrequency <= 1)
					{
						num9 = -472583683;
						num10 = -472583683;
					}
					else
					{
						num9 = -2025778873;
						num10 = -2025778873;
					}
					num2 = num9 ^ (int)(num3 * 473437530);
					continue;
				}
				case 10u:
				{
					int num7;
					int num8;
					if (num6 != IntPtr.Zero)
					{
						num7 = 671127799;
						num8 = 671127799;
					}
					else
					{
						num7 = 55567431;
						num8 = 55567431;
					}
					num2 = num7 ^ ((int)num3 * -1444498000);
					continue;
				}
				case 9u:
				{
					int num11;
					int num12;
					if (!GetMonitorInfo(num6, ref mi))
					{
						num11 = -1277288696;
						num12 = -1277288696;
					}
					else
					{
						num11 = -2129819719;
						num12 = -2129819719;
					}
					num2 = num11 ^ (int)(num3 * 374357941);
					continue;
				}
				case 8u:
					monitorInfoEx.Size = Marshal.SizeOf<MonitorInfoEx>();
					mi = monitorInfoEx;
					num2 = ((int)num3 * -1599758109) ^ 0x6E2C6090;
					continue;
				case 7u:
					devMode = new DevMode
					{
						Size = (short)Marshal.SizeOf<DevMode>()
					};
					num2 = -1200453429;
					continue;
				case 6u:
				{
					int num4;
					int num5;
					if (!EnumDisplaySettings(mi.Device, -1, ref dm))
					{
						num4 = -910857750;
						num5 = -910857750;
					}
					else
					{
						num4 = -1938085542;
						num5 = -1938085542;
					}
					num2 = num4 ^ ((int)num3 * -175573695);
					continue;
				}
				case 5u:
					dm = devMode;
					num2 = (int)(num3 * 1031999537) ^ -1620870070;
					continue;
				case 3u:
					break;
				case 4u:
					goto IL_018a;
				case 0u:
					return 60;
				default:
					return Common(dm.DisplayFrequency);
				case 2u:
					return 60;
				}
				break;
			}
			goto IL_013e;
			IL_0191:
			num6 = num;
			monitorInfoEx = default;
			num2 = -1171969571;
			goto IL_0143;
		}
		catch
		{
			return 60;
		}
	}

	internal static int Common(int hz)
	{
		if (!CommonRates.Contains(hz + 1))
		{
			return hz;
		}
		return hz + 1;
	}

	[DllImport("user32.dll")]
	private static extern nint MonitorFromWindow(nint hwnd, uint flags);

	[DllImport("user32.dll")]
	private static extern nint MonitorFromPoint(Point p, uint flags);

	[DllImport("user32.dll", CharSet = CharSet.Unicode)]
	private static extern bool GetMonitorInfo(nint monitor, ref MonitorInfoEx mi);

	[DllImport("user32.dll", CharSet = CharSet.Unicode)]
	private static extern bool EnumDisplaySettings(string device, int mode, ref DevMode dm);
}
