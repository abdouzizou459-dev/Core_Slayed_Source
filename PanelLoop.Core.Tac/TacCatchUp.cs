using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using System.Threading;
using PanelLoop.Core.Cloud;

namespace PanelLoop.Core.Tac;

public sealed class TacCatchUp : IDisposable
{
	private struct Point
	{
		public int X;

		public int Y;
	}

	private struct CursorInfo
	{
		public int Size;

		public int Flags;

		public nint Handle;

		public Point Pos;
	}

	private struct Rect
	{
		public int Left;

		public int Top;

		public int Right;

		public int Bottom;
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

	public const uint Mark = 1347175253u;

	[CompilerGenerated]
	private Action<long, int, int>? m_Sent;

	private readonly TacEnvironment _env;

	private readonly string _serial;

	private readonly SmoothRecipe _r;

	private readonly Action<string>? _log;

	private readonly object _gate = new object();

	private readonly Queue<(long T, int Dx, int Dy)> _moves = new Queue<(long, int, int)>();

	private readonly List<(long Due, int Dx, int Dy)> _due = new List<(long, int, int)>();

	private readonly AutoResetEvent _wake = new AutoResetEvent(initialState: false);

	private Process? _stream;

	private Thread? _sender;

	private volatile bool _running;

	private int _regrips;

	private int _catchUps;

	private long _added;

	private int _maxX = 2300;

	private int _maxY = 1440;

	private int _contacts;

	private int _lastContacts;

	private int _cx = -1;

	private int _cy = -1;

	private bool _press;

	private bool _atAnchor;

	private long _lastDrop = -4611686018427387904L;

	private static readonly Regex Line = new Regex(_003CModule_003E.smethod_4<string>(1947092527), RegexOptions.Compiled);

	public bool Enabled { get; set; } = true;

	public bool Running
	{
		get
		{
			if (_running)
			{
				Process stream = default;
				while (true)
				{
					int num = 895686388;
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)(num ^ 0x79B3816E)) % 6)
						{
						case 4u:
							stream = _stream;
							num = ((int)num2 * -990448060) ^ 0x544BA149;
							continue;
						case 3u:
						{
							int num3;
							int num4;
							if (stream != null)
							{
								num3 = 1698803728;
								num4 = 1698803728;
							}
							else
							{
								num3 = 1856045722;
								num4 = 1856045722;
							}
							num = num3 ^ (int)(num2 * 1824390101);
							continue;
						}
						case 0u:
							break;
						case 1u:
							return !stream.HasExited;
						case 5u:
							return false;
						default:
							goto end_IL_006d;
						}
						break;
					}
					continue;
					end_IL_006d:
					break;
				}
			}
			return false;
		}
	}

	public int ReGrips => _regrips;

	public int CatchUps => _catchUps;

	public long CountsAdded => Interlocked.Read(in _added);

	public event Action<long, int, int>? Sent
	{
		[CompilerGenerated]
		add
		{
			Action<long, int, int> action = this.m_Sent;
			Action<long, int, int> action2 = default;
			Action<long, int, int> value2 = default;
			while (true)
			{
				int num = 509405515;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ 0x5DD78883)) % 6)
					{
					case 5u:
					{
						int num3;
						int num4;
						if ((object)action != action2)
						{
							num3 = 1001650361;
							num4 = 1001650361;
						}
						else
						{
							num3 = 1013213984;
							num4 = 1013213984;
						}
						num = num3 ^ ((int)num2 * -753385606);
						continue;
					}
					case 2u:
						action2 = action;
						num = 608967818;
						continue;
					case 1u:
						value2 = (Action<long, int, int>)Delegate.Combine(action2, value);
						num = (int)(num2 * 1465608676) ^ -1994574135;
						continue;
					case 0u:
						action = Interlocked.CompareExchange(ref this.m_Sent, value2, action2);
						num = (int)(num2 * 109801801) ^ -79361968;
						continue;
					default:
						return;
					case 4u:
						break;
					case 3u:
						return;
					}
					break;
				}
			}
		}
		[CompilerGenerated]
		remove
		{
			Action<long, int, int> action = this.m_Sent;
			Action<long, int, int> action2 = default;
			while (true)
			{
				int num = -1111370225;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -793083563)) % 4)
					{
					case 2u:
						action2 = action;
						num = -1757615880;
						continue;
					case 1u:
					{
						Action<long, int, int> value2 = (Action<long, int, int>)Delegate.Remove(action2, value);
						action = Interlocked.CompareExchange(ref this.m_Sent, value2, action2);
						int num3;
						int num4;
						if ((object)action == action2)
						{
							num3 = 579394487;
							num4 = 579394487;
						}
						else
						{
							num3 = 1114900533;
							num4 = 1114900533;
						}
						num = num3 ^ ((int)num2 * -1358409118);
						continue;
					}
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

	public TacCatchUp(TacEnvironment env, string serial, SmoothRecipe recipe, Action<string>? log = null)
	{
		_env = env;
		_serial = serial;
		_r = recipe;
		_log = log;
	}

	public void Start(string devices)
	{
		var (text, num, num2) = TouchDevice(devices);
		ProcessStartInfo processStartInfo = default;
		int num7 = default;
		string[] array = default;
		int maxX = default;
		string item = default;
		while (true)
		{
			int num3 = -1065774367;
			while (true)
			{
				uint num4;
				switch ((num4 = (uint)(num3 ^ -765243717)) % 21)
				{
				case 20u:
					_stream.BeginErrorReadLine();
					num3 = (int)(num4 * 2127239029) ^ -96623346;
					continue;
				case 19u:
					_stream = new Process
					{
						StartInfo = processStartInfo
					};
					num3 = (int)(num4 * 1005788948) ^ -1174271271;
					continue;
				case 18u:
				{
					int num5;
					int num6;
					if (text != null)
					{
						num5 = 938497664;
						num6 = 938497664;
					}
					else
					{
						num5 = 113551029;
						num6 = 113551029;
					}
					num3 = num5 ^ ((int)num4 * -300043588);
					continue;
				}
				case 17u:
				{
					int num8;
					if (num7 < array.Length)
					{
						num3 = -1547923453;
						num8 = -1547923453;
					}
					else
					{
						num3 = -381203131;
						num8 = -381203131;
					}
					continue;
				}
				case 16u:
					num3 = (int)((num4 * 550238654) ^ 0x4E55DD01);
					continue;
				case 15u:
					array = new string[6]
					{
						_003CModule_003E.smethod_2<string>(-711313786),
						_serial,
						_003CModule_003E.smethod_2<string>(-1137734256),
						_003CModule_003E.smethod_4<string>(-820584074),
						_003CModule_003E.smethod_2<string>(754651137),
						text
					};
					num7 = 0;
					num3 = -1032771250;
					continue;
				case 14u:
					_sender = new Thread(SendLoop)
					{
						IsBackground = true,
						Priority = ThreadPriority.AboveNormal,
						Name = _003CModule_003E.smethod_2<string>(2033912547)
					};
					num3 = -1614605933;
					continue;
				case 13u:
					_maxX = maxX;
					_maxY = num7;
					_running = true;
					num3 = (int)(num4 * 590675522) ^ -1090240713;
					continue;
				case 12u:
					_sender.Start();
					num3 = ((int)num4 * -1851858109) ^ 0x33234A50;
					continue;
				case 11u:
					maxX = num;
					num7 = num2;
					num3 = -605718571;
					continue;
				case 10u:
					processStartInfo.Environment[_003CModule_003E.smethod_6<string>(850535860)] = _003CModule_003E.smethod_2<string>(-1977807574);
					num3 = -1871179213;
					continue;
				case 8u:
					processStartInfo = new ProcessStartInfo(_env.Adb)
					{
						RedirectStandardOutput = true,
						RedirectStandardError = true,
						UseShellExecute = false,
						CreateNoWindow = true
					};
					num3 = (int)(num4 * 2053222842) ^ -1617920713;
					continue;
				case 7u:
					item = array[num7];
					num3 = -1438941447;
					continue;
				case 6u:
					_stream.BeginOutputReadLine();
					num3 = ((int)num4 * -1750575025) ^ 0x419827C;
					continue;
				case 5u:
					_stream.OutputDataReceived += (object sender, DataReceivedEventArgs e) =>
					{
						string data = e.Data;
						while (true)
						{
							int num9 = -1699023426;
							while (true)
							{
								uint num10;
								switch ((num10 = (uint)(num9 ^ -1872232160)) % 4)
								{
								case 2u:
								{
									int num11;
									int num12;
									if (data != null)
									{
										num11 = -748660897;
										num12 = -748660897;
									}
									else
									{
										num11 = -1663772459;
										num12 = -1663772459;
									}
									num9 = num11 ^ ((int)num10 * -883882079);
									continue;
								}
								case 1u:
									OnTouchLine(data, Stopwatch.GetTimestamp());
									num9 = ((int)num10 * -1658785813) ^ -1375439936;
									continue;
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
					};
					num3 = ((int)num4 * -1840041729) ^ -224938568;
					continue;
				case 3u:
					num7++;
					num3 = (int)((num4 * 1317420119) ^ 0x83040D7);
					continue;
				case 1u:
					processStartInfo.ArgumentList.Add(item);
					num3 = ((int)num4 * -845195033) ^ 0x6877CA35;
					continue;
				case 0u:
					_stream.ErrorDataReceived += (object sender, DataReceivedEventArgs e) =>
					{
					};
					_stream.Start();
					num3 = -107461111;
					continue;
				case 9u:
					break;
				default:
				{
					Action<string>? log = _log;
					if (log != null)
					{
						DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(23, 3);
						defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_6<string>(1282447606));
						defaultInterpolatedStringHandler.AppendFormatted(text);
						defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_5<string>(-802468601));
						defaultInterpolatedStringHandler.AppendFormatted(num);
						defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_5<string>(-87989140));
						defaultInterpolatedStringHandler.AppendFormatted(num2);
						defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_4<string>(-834714006));
						log(defaultInterpolatedStringHandler.ToStringAndClear());
					}
					return;
				}
				case 4u:
					throw new TacException(_003CModule_003E.smethod_4<string>(-806454142));
				}
				break;
			}
		}
	}

	internal void UseScreen(int maxX, int maxY)
	{
		_maxX = maxX;
		while (true)
		{
			int num = -358247504;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -851710019)) % 3)
				{
				case 1u:
					goto IL_000d;
				default:
					return;
				case 0u:
					break;
				case 2u:
					return;
				}
				break;
				IL_000d:
				_maxY = maxY;
				num = (int)(num2 * 1428804925) ^ -363599279;
			}
		}
	}

	public void AddMouse(int dx, int dy)
	{
		long timestamp = Stopwatch.GetTimestamp();
		long num4 = default;
		while (true)
		{
			int num = -1529319380;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -1316893980)) % 3)
				{
				case 1u:
					goto IL_0008;
				case 2u:
					break;
				default:
				{
					object gate = _gate;
					bool lockTaken = false;
					try
					{
						Monitor.Enter(gate, ref lockTaken);
						while (true)
						{
							int num3 = -2093935091;
							while (true)
							{
								switch ((num2 = (uint)(num3 ^ -1316893980)) % 7)
								{
								case 5u:
									_moves.Dequeue();
									num3 = -551948475;
									continue;
								case 3u:
									_moves.Enqueue((timestamp, dx, dy));
									num3 = ((int)num2 * -775128402) ^ -588764535;
									continue;
								case 2u:
								{
									int num7;
									if (_moves.Count <= 0)
									{
										num3 = -1572778006;
										num7 = -1572778006;
									}
									else
									{
										num3 = -715653093;
										num7 = -715653093;
									}
									continue;
								}
								case 1u:
								{
									int num5;
									int num6;
									if (timestamp - _moves.Peek().T <= num4)
									{
										num5 = -1896473076;
										num6 = -1896473076;
									}
									else
									{
										num5 = -1652509674;
										num6 = -1652509674;
									}
									num3 = num5 ^ (int)(num2 * 1386957850);
									continue;
								}
								case 0u:
									num3 = ((int)num2 * -73774430) ^ -1040609021;
									continue;
								default:
									return;
								case 6u:
									break;
								case 4u:
									return;
								}
								break;
							}
						}
					}
					finally
					{
						if (lockTaken)
						{
							while (true)
							{
								IL_0189:
								int num8 = -1978956182;
								while (true)
								{
									switch ((num2 = (uint)(num8 ^ -1316893980)) % 3)
									{
									case 1u:
										goto IL_0157;
									default:
										goto end_IL_016b;
									case 0u:
										break;
									case 2u:
										goto end_IL_016b;
									}
									goto IL_0189;
									IL_0157:
									Monitor.Exit(gate);
									num8 = ((int)num2 * -467086116) ^ -926433017;
									continue;
									end_IL_016b:
									break;
								}
								break;
							}
						}
					}
				}
				}
				break;
				IL_0008:
				num4 = Ticks(_r.SpeedWindowMs * 2.0 + 50.0);
				num = ((int)num2 * -527809615) ^ 0xDB30B03;
			}
		}
	}

	internal void OnTouchLine(string line, long at)
	{
		Match match = Line.Match(line);
		int num3 = default;
		string value = default;
		while (true)
		{
			int num = 57511146;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x5C1B98D9)) % 30)
				{
				case 29u:
				{
					int num14;
					int num15;
					if (!match.Success)
					{
						num14 = -1538527954;
						num15 = -1538527954;
					}
					else
					{
						num14 = -1615426708;
						num15 = -1615426708;
					}
					num = num14 ^ ((int)num2 * -1525939589);
					continue;
				}
				case 26u:
				{
					_contacts++;
					int num20;
					int num21;
					if (_cy >= 0)
					{
						num20 = -670040729;
						num21 = -670040729;
					}
					else
					{
						num20 = -568051033;
						num21 = -568051033;
					}
					num = num20 ^ ((int)num2 * -1637066524);
					continue;
				}
				case 25u:
					_cy = num3;
					num = 1428128064;
					continue;
				case 23u:
				{
					int num19;
					if (value == _003CModule_003E.smethod_5<string>(-236270465))
					{
						num = 1874455648;
						num19 = 1874455648;
					}
					else
					{
						num = 2069727677;
						num19 = 2069727677;
					}
					continue;
				}
				case 21u:
					_atAnchor = true;
					num = (int)((num2 * 1264608397) ^ 0x1A2F0790);
					continue;
				case 20u:
					_lastDrop = at;
					num = (int)(num2 * 1984829714) ^ -355017682;
					continue;
				case 19u:
				{
					int num9;
					if (_contacts < _lastContacts)
					{
						num = 1501729205;
						num9 = 1501729205;
					}
					else
					{
						num = 390130102;
						num9 = 390130102;
					}
					continue;
				}
				case 18u:
					num3 = (int)uint.Parse(match.Groups[2].Value, NumberStyles.HexNumber);
					num = 130651654;
					continue;
				case 17u:
				{
					int num5;
					if (value == _003CModule_003E.smethod_5<string>(229825680))
					{
						num = 504400900;
						num5 = 504400900;
					}
					else
					{
						num = 1852237008;
						num5 = 1852237008;
					}
					continue;
				}
				case 15u:
				{
					int num13;
					if (_press)
					{
						num = 1767230948;
						num13 = 1767230948;
					}
					else
					{
						num = 396425203;
						num13 = 396425203;
					}
					continue;
				}
				case 14u:
				{
					int num10;
					if (value == _003CModule_003E.smethod_3<string>(401610195))
					{
						num = 607975218;
						num10 = 607975218;
					}
					else
					{
						num = 1429403732;
						num10 = 1429403732;
					}
					continue;
				}
				case 13u:
				{
					value = match.Groups[1].Value;
					int num6;
					if (value == _003CModule_003E.smethod_5<string>(-988907059))
					{
						num = 1510406546;
						num6 = 1510406546;
					}
					else
					{
						num = 31833248;
						num6 = 31833248;
					}
					continue;
				}
				case 12u:
				{
					int num17;
					int num18;
					if (at - _lastDrop <= Ticks(_r.RegripMs))
					{
						num17 = -2086356144;
						num18 = -2086356144;
					}
					else
					{
						num17 = -1647751037;
						num18 = -1647751037;
					}
					num = num17 ^ (int)(num2 * 672706648);
					continue;
				}
				case 10u:
					_lastContacts = _contacts;
					num = 262448901;
					continue;
				case 9u:
				{
					int num16;
					if (value == _003CModule_003E.smethod_5<string>(36504460))
					{
						num = 286846647;
						num16 = 286846647;
					}
					else
					{
						num = 1998137547;
						num16 = 1998137547;
					}
					continue;
				}
				case 7u:
				{
					int num11;
					int num12;
					if (!_atAnchor)
					{
						num11 = -1755657124;
						num12 = -1755657124;
					}
					else
					{
						num11 = -524453124;
						num12 = -524453124;
					}
					num = num11 ^ ((int)num2 * -1493263525);
					continue;
				}
				case 6u:
				{
					int num7;
					int num8;
					if (!NearAnchor(_cx, _cy))
					{
						num7 = 1344697133;
						num8 = 1344697133;
					}
					else
					{
						num7 = 1142064448;
						num8 = 1142064448;
					}
					num = num7 ^ ((int)num2 * -1182582437);
					continue;
				}
				case 5u:
					OnReGrip(at);
					num = (int)((num2 * 261688962) ^ 0x75A6D381);
					continue;
				case 3u:
				{
					int num4;
					if (_cx < 0)
					{
						num = 847436743;
						num4 = 847436743;
					}
					else
					{
						num = 715072449;
						num4 = 715072449;
					}
					continue;
				}
				case 2u:
					_contacts = 0;
					num = (int)(num2 * 281268713) ^ -581003678;
					continue;
				case 1u:
					_atAnchor = false;
					_press = false;
					num = ((int)num2 * -2055180228) ^ 0x708990AD;
					continue;
				case 0u:
					_cy = -1;
					_cx = -1;
					num = 1717007599;
					continue;
				default:
					return;
				case 24u:
					break;
				case 4u:
					return;
				case 8u:
					_cx = num3;
					return;
				case 11u:
					return;
				case 16u:
					return;
				case 22u:
					return;
				case 27u:
					_press = true;
					return;
				case 28u:
					return;
				}
				break;
			}
		}
	}

	private bool NearAnchor(int x, int y)
	{
		if (Math.Abs((double)x - _r.AnchorX * (double)_maxX) <= (double)_maxX * _r.ReachX)
		{
			return Math.Abs((double)y - _r.AnchorY * (double)_maxY) <= (double)_maxY * _r.ReachY;
		}
		return false;
	}

	private void OnReGrip(long at)
	{
		Interlocked.Increment(ref _regrips);
		object gate = default;
		int num4 = default;
		int num3 = default;
		while (true)
		{
			int num = 1597414294;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x783F381C)) % 8)
				{
				case 5u:
					gate = _gate;
					num = 124754243;
					continue;
				case 4u:
				{
					int num9;
					int num10;
					if (num4 != 0)
					{
						num9 = 69532797;
						num10 = 69532797;
					}
					else
					{
						num9 = 1654416376;
						num10 = 1654416376;
					}
					num = num9 ^ ((int)num2 * -1334783875);
					continue;
				}
				case 2u:
				{
					int num6;
					int num7;
					if (!Enabled)
					{
						num6 = 930754695;
						num7 = 930754695;
					}
					else
					{
						num6 = 1249715621;
						num7 = 1249715621;
					}
					num = num6 ^ ((int)num2 * -381366348);
					continue;
				}
				case 1u:
				{
					(num3, num4) = Swallowed(at);
					int num8;
					if (num3 != 0)
					{
						num = 7113505;
						num8 = 7113505;
					}
					else
					{
						num = 1176147856;
						num8 = 1176147856;
					}
					continue;
				}
				case 6u:
					break;
				case 0u:
					return;
				case 3u:
					return;
				default:
				{
					bool lockTaken = false;
					try
					{
						Monitor.Enter(gate, ref lockTaken);
						_due.Add((at + Ticks(_r.DelayMs), num3, num4));
					}
					finally
					{
						if (lockTaken)
						{
							while (true)
							{
								IL_013e:
								int num5 = 1575907326;
								while (true)
								{
									switch ((num2 = (uint)(num5 ^ 0x783F381C)) % 3)
									{
									case 1u:
										goto IL_010c;
									default:
										goto end_IL_0120;
									case 2u:
										break;
									case 0u:
										goto end_IL_0120;
									}
									goto IL_013e;
									IL_010c:
									Monitor.Exit(gate);
									num5 = (int)(num2 * 1323000691) ^ -2103466019;
									continue;
									end_IL_0120:
									break;
								}
								break;
							}
						}
					}
					_wake.Set();
					return;
				}
				}
				break;
			}
		}
	}

	internal (int Dx, int Dy) Swallowed(long at)
	{
		long num = at - Ticks(_r.SpeedWindowMs);
		double num2 = 0.0;
		double num11 = default;
		object gate = default;
		int num10 = default;
		int num12 = default;
		long num7 = default;
		while (true)
		{
			int num3 = 1221223388;
			while (true)
			{
				uint num4;
				switch ((num4 = (uint)(num3 ^ 0x75F0506F)) % 4)
				{
				case 3u:
					num11 = 0.0;
					num3 = ((int)num4 * -433688509) ^ -791605757;
					continue;
				case 1u:
					gate = _gate;
					num3 = ((int)num4 * -561540952) ^ 0x29EF09FD;
					continue;
				case 0u:
					break;
				default:
				{
					bool lockTaken = false;
					try
					{
						Monitor.Enter(gate, ref lockTaken);
						using Queue<(long, int, int)>.Enumerator enumerator = _moves.GetEnumerator();
						while (true)
						{
							IL_0164:
							int num5;
							int num6;
							if (!enumerator.MoveNext())
							{
								num5 = 1310718701;
								num6 = 1310718701;
							}
							else
							{
								num5 = 1318701266;
								num6 = 1318701266;
							}
							while (true)
							{
								switch ((num4 = (uint)(num5 ^ 0x75F0506F)) % 6)
								{
								case 3u:
									num5 = 1318701266;
									continue;
								case 2u:
									num2 += (double)num10;
									num11 += (double)num12;
									num5 = (int)(num4 * 2132709704) ^ -264059178;
									continue;
								case 1u:
								{
									(num7, num10, num12) = enumerator.Current;
									int num13;
									if (num7 > num)
									{
										num5 = 2132968169;
										num13 = 2132968169;
									}
									else
									{
										num5 = 554296390;
										num13 = 554296390;
									}
									continue;
								}
								case 0u:
								{
									int num8;
									int num9;
									if (num7 <= at)
									{
										num8 = 1038258019;
										num9 = 1038258019;
									}
									else
									{
										num8 = 1678834504;
										num9 = 1678834504;
									}
									num5 = num8 ^ (int)(num4 * 1959225965);
									continue;
								}
								default:
									goto end_IL_012b;
								case 5u:
									break;
								case 4u:
									goto end_IL_012b;
								}
								goto IL_0164;
								continue;
								end_IL_012b:
								break;
							}
							break;
						}
					}
					finally
					{
						if (lockTaken)
						{
							while (true)
							{
								IL_01bb:
								int num14 = 2010654517;
								while (true)
								{
									switch ((num4 = (uint)(num14 ^ 0x75F0506F)) % 3)
									{
									case 2u:
										goto IL_0188;
									default:
										goto end_IL_019d;
									case 0u:
										break;
									case 1u:
										goto end_IL_019d;
									}
									goto IL_01bb;
									IL_0188:
									Monitor.Exit(gate);
									num14 = ((int)num4 * -138436296) ^ -887938907;
									continue;
									end_IL_019d:
									break;
								}
								break;
							}
						}
					}
					double num15 = _r.LostMs / _r.SpeedWindowMs;
					return (Dx: (int)Math.Round(num2 * num15), Dy: (int)Math.Round(num11 * num15));
				}
				}
				break;
			}
		}
	}

	private void SendLoop()
	{
		Input[] array = new Input[1];
		bool flag = default;
		object gate = default;
		(long, int, int) item = default;
		long num6 = default;
		while (true)
		{
			int num = -1790651549;
			while (true)
			{
				int num5;
				int num7;
				bool lockTaken;
				uint num2;
				switch ((num2 = (uint)(num ^ -1657418896)) % 6)
				{
				case 5u:
					array[0].Type = 0u;
					num = ((int)num2 * -426868247) ^ -1437758593;
					continue;
				case 3u:
					flag = false;
					gate = _gate;
					num = ((int)num2 * -1461837923) ^ -890030720;
					continue;
				case 2u:
					goto IL_016a;
				case 0u:
					item = default;
					num = -1252031215;
					continue;
				default:
					lockTaken = false;
					try
					{
						Monitor.Enter(gate, ref lockTaken);
						if (_due.Count > 0)
						{
							while (true)
							{
								IL_0209:
								int num3 = -41829585;
								while (true)
								{
									switch ((num2 = (uint)(num3 ^ -1657418896)) % 4)
									{
									case 3u:
										item = _due.MinBy(((long Due, int Dx, int Dy) d) => d.Due);
										num3 = -1352845222;
										continue;
									case 2u:
										flag = true;
										num3 = (int)((num2 * 1864578200) ^ 0x70ACD43D);
										continue;
									default:
										goto end_IL_01e7;
									case 0u:
										break;
									case 1u:
										goto end_IL_01e7;
									}
									goto IL_0209;
									continue;
									end_IL_01e7:
									break;
								}
								break;
							}
						}
					}
					finally
					{
						if (lockTaken)
						{
							while (true)
							{
								IL_024b:
								int num4 = -928377414;
								while (true)
								{
									switch ((num2 = (uint)(num4 ^ -1657418896)) % 3)
									{
									case 2u:
										goto IL_0218;
									default:
										goto end_IL_022d;
									case 0u:
										break;
									case 1u:
										goto end_IL_022d;
									}
									goto IL_024b;
									IL_0218:
									Monitor.Exit(gate);
									num4 = (int)((num2 * 652323343) ^ 0xA711A83);
									continue;
									end_IL_022d:
									break;
								}
								break;
							}
						}
					}
					if (!flag)
					{
						goto IL_028f;
					}
					goto IL_034e;
				case 4u:
					break;
					IL_0137:
					num5 = -1918344395;
					goto IL_013c;
					IL_034e:
					num6 = item.Item1 - Stopwatch.GetTimestamp();
					num7 = -701797699;
					goto IL_0313;
					IL_0313:
					while (true)
					{
						switch ((num2 = (uint)(num7 ^ -1657418896)) % 10)
						{
						case 4u:
							break;
						case 9u:
							_wake.WaitOne(TimeSpan.FromMilliseconds(Ms(num6) - 1.5));
							num7 = ((int)num2 * -1458925556) ^ 0x5EA9E996;
							continue;
						case 8u:
							goto IL_028f;
						case 3u:
							Thread.SpinWait(20);
							num7 = -143063020;
							continue;
						case 2u:
							goto IL_02a4;
						case 1u:
						{
							int num8;
							int num9;
							if (num6 <= Ticks(2.0))
							{
								num8 = 152190664;
								num9 = 152190664;
							}
							else
							{
								num8 = 1046078901;
								num9 = 1046078901;
							}
							num7 = num8 ^ ((int)num2 * -1429608884);
							continue;
						}
						case 0u:
							gate = _gate;
							num7 = ((int)num2 * -874224801) ^ 0x5B5D4ECB;
							continue;
						case 7u:
							goto IL_034e;
						default:
							goto IL_0362;
						case 6u:
							_wake.WaitOne(200);
							break;
						}
						break;
						IL_02a4:
						int num10;
						if (Stopwatch.GetTimestamp() < item.Item1)
						{
							num7 = -1310062895;
							num10 = -1310062895;
						}
						else
						{
							num7 = -883963320;
							num10 = -883963320;
						}
					}
					goto IL_016a;
					IL_0362:
					lockTaken = false;
					try
					{
						Monitor.Enter(gate, ref lockTaken);
						_due.Remove(item);
					}
					finally
					{
						if (lockTaken)
						{
							while (true)
							{
								IL_03b6:
								int num11 = -719830807;
								while (true)
								{
									switch ((num2 = (uint)(num11 ^ -1657418896)) % 3)
									{
									case 1u:
										goto IL_0383;
									default:
										goto end_IL_0398;
									case 2u:
										break;
									case 0u:
										goto end_IL_0398;
									}
									goto IL_03b6;
									IL_0383:
									Monitor.Exit(gate);
									num11 = ((int)num2 * -213017253) ^ 0x64B93F43;
									continue;
									end_IL_0398:
									break;
								}
								break;
							}
						}
					}
					if (KeepCursorInFence(_r.Recentre))
					{
						goto IL_0137;
					}
					goto IL_016a;
					IL_028f:
					num7 = -1168465634;
					goto IL_0313;
					IL_016a:
					if (!_running)
					{
						num5 = -549386504;
						goto IL_013c;
					}
					goto case 0u;
					IL_013c:
					while (true)
					{
						switch ((num2 = (uint)(num5 ^ -1657418896)) % 6)
						{
						case 5u:
							array[0].U.Mi = new MouseInput
							{
								Dx = item.Item2,
								Dy = item.Item3,
								Flags = 1u,
								Extra = 1347175253
							};
							num5 = ((int)num2 * -1507877131) ^ -1384388024;
							continue;
						case 3u:
						{
							int num12;
							int num13;
							if (SendInput(1u, array, Marshal.SizeOf<Input>()) == 1)
							{
								num12 = -502469088;
								num13 = -502469088;
							}
							else
							{
								num12 = -591949735;
								num13 = -591949735;
							}
							num5 = num12 ^ ((int)num2 * -199320525);
							continue;
						}
						case 1u:
						{
							Interlocked.Increment(ref _catchUps);
							Interlocked.Add(ref _added, Math.Abs(item.Item2) + Math.Abs(item.Item3));
							Action<long, int, int>? action = this.m_Sent;
							if (action != null)
							{
								action(Stopwatch.GetTimestamp(), item.Item2, item.Item3);
								num5 = -235206502;
								continue;
							}
							goto IL_016a;
						}
						case 0u:
							break;
						default:
							return;
						case 2u:
							goto IL_016a;
						case 4u:
							return;
						}
						break;
					}
					goto IL_0137;
				}
				break;
			}
		}
	}

	private static bool KeepCursorInFence(double recentre)
	{
		if (GetClipCursor(out var rect))
		{
			int num4 = default;
			int num3 = default;
			CursorInfo info = default;
			CursorInfo cursorInfo = default;
			Point p = default;
			while (true)
			{
				int num = 763140086;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ 0x54DC756C)) % 14)
					{
					case 13u:
						SetCursorPos(num4, num3);
						num = 1776483311;
						continue;
					case 12u:
						info = cursorInfo;
						num = (int)(num2 * 775371664) ^ -1605818837;
						continue;
					case 11u:
					{
						int num9;
						int num10;
						if (!GetCursorPos(out p))
						{
							num9 = -637291277;
							num10 = -637291277;
						}
						else
						{
							num9 = -179928321;
							num10 = -179928321;
						}
						num = num9 ^ (int)(num2 * 318169860);
						continue;
					}
					case 8u:
					{
						int num7;
						int num8;
						if (rect.Right - rect.Left >= GetSystemMetrics(78) - 2)
						{
							num7 = -1031508903;
							num8 = -1031508903;
						}
						else
						{
							num7 = -930112025;
							num8 = -930112025;
						}
						num = num7 ^ ((int)num2 * -193311045);
						continue;
					}
					case 6u:
					{
						int num13;
						int num14;
						if ((info.Flags & 1) == 0)
						{
							num13 = -378296172;
							num14 = -378296172;
						}
						else
						{
							num13 = -249716815;
							num14 = -249716815;
						}
						num = num13 ^ (int)(num2 * 1562566108);
						continue;
					}
					case 5u:
						cursorInfo = new CursorInfo
						{
							Size = Marshal.SizeOf<CursorInfo>()
						};
						num = 999256346;
						continue;
					case 4u:
					{
						int num15;
						int num16;
						if ((double)Math.Abs(p.Y - num3) <= (double)(rect.Bottom - rect.Top) * recentre)
						{
							num15 = 1121201917;
							num16 = 1121201917;
						}
						else
						{
							num15 = 173355405;
							num16 = 173355405;
						}
						num = num15 ^ ((int)num2 * -2112352633);
						continue;
					}
					case 2u:
						num4 = (rect.Left + rect.Right) / 2;
						num = 869529874;
						continue;
					case 1u:
					{
						int num11;
						int num12;
						if (GetCursorInfo(ref info))
						{
							num11 = -1045760094;
							num12 = -1045760094;
						}
						else
						{
							num11 = -868725070;
							num12 = -868725070;
						}
						num = num11 ^ (int)(num2 * 214484170);
						continue;
					}
					case 0u:
					{
						num3 = (rect.Top + rect.Bottom) / 2;
						int num5;
						int num6;
						if (!((double)Math.Abs(p.X - num4) > (double)(rect.Right - rect.Left) * recentre))
						{
							num5 = -727120688;
							num6 = -727120688;
						}
						else
						{
							num5 = -1496288771;
							num6 = -1496288771;
						}
						num = num5 ^ (int)(num2 * 707891983);
						continue;
					}
					case 10u:
						break;
					case 7u:
						return false;
					default:
						return true;
					case 3u:
						goto end_IL_0216;
					}
					break;
				}
				continue;
				end_IL_0216:
				break;
			}
		}
		return false;
	}

	public void Dispose()
	{
		_running = false;
		_wake.Set();
		try
		{
			Process stream = _stream;
			while (true)
			{
				IL_00ac:
				int num = 1137512741;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ 0x76ED33DD)) % 5)
					{
					case 4u:
					{
						int num5;
						int num6;
						if (stream.HasExited)
						{
							num5 = 2004973176;
							num6 = 2004973176;
						}
						else
						{
							num5 = 774967643;
							num6 = 774967643;
						}
						num = num5 ^ (int)(num2 * 1617375684);
						continue;
					}
					case 2u:
					{
						int num3;
						int num4;
						if (stream == null)
						{
							num3 = -1092687248;
							num4 = -1092687248;
						}
						else
						{
							num3 = -791205237;
							num4 = -791205237;
						}
						num = num3 ^ ((int)num2 * -151481074);
						continue;
					}
					case 1u:
						_stream.Kill(entireProcessTree: true);
						num = ((int)num2 * -618308159) ^ -597585794;
						continue;
					default:
						goto end_IL_0087;
					case 0u:
						break;
					case 3u:
						goto end_IL_0087;
					}
					goto IL_00ac;
					continue;
					end_IL_0087:
					break;
				}
				break;
			}
		}
		catch
		{
		}
		((TacCatchUp)(object)_stream)?.method_0();
		_sender?.Join(500);
	}

	internal static (string? Dev, int MaxX, int MaxY) TouchDevice(string listing)
	{
		string item = null;
		int num3 = default;
		Match match3 = default;
		int num9 = default;
		int num4 = default;
		string[] array = default;
		int num6 = default;
		Match match = default;
		int num5 = default;
		Match match2 = default;
		while (true)
		{
			int num = 1397504466;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x21549407)) % 15)
				{
				case 14u:
					num3 = 0;
					num = (int)(num2 * 2109980983) ^ -1315708897;
					continue;
				case 13u:
					item = match3.Groups[1].Value;
					num = ((int)num2 * -852350747) ^ 0x4967E537;
					continue;
				case 12u:
					num9++;
					num = 1412658671;
					continue;
				case 10u:
					num4 = 0;
					num = (int)((num2 * 1199437589) ^ 0x4ECC202D);
					continue;
				case 9u:
					array = Regex.Split(listing, _003CModule_003E.smethod_6<string>(-1384937508));
					num9 = 0;
					num = 1412658671;
					continue;
				case 8u:
					num4 = num6;
					num = (int)(num2 * 1647679986) ^ -354261227;
					continue;
				case 7u:
				{
					int num12;
					int num13;
					if (!match.Success)
					{
						num12 = 463368770;
						num13 = 463368770;
					}
					else
					{
						num12 = 231266730;
						num13 = 231266730;
					}
					num = num12 ^ (int)(num2 * 2045518085);
					continue;
				}
				case 6u:
					num5 = int.Parse(match.Groups[1].Value);
					num6 = int.Parse(match2.Groups[1].Value);
					num = ((int)num2 * -1371033887) ^ -1005703929;
					continue;
				case 5u:
				{
					string input = array[num9];
					match3 = Regex.Match(input, _003CModule_003E.smethod_4<string>(-254761654));
					match = Regex.Match(input, _003CModule_003E.smethod_2<string>(-889505551));
					match2 = Regex.Match(input, _003CModule_003E.smethod_3<string>(-1581527948));
					int num15;
					if (!match3.Success)
					{
						num = 541049199;
						num15 = 541049199;
					}
					else
					{
						num = 2030310926;
						num15 = 2030310926;
					}
					continue;
				}
				case 3u:
					num3 = num5;
					num = (int)((num2 * 245032759) ^ 0x165FEB7);
					continue;
				case 2u:
				{
					int num14;
					if (num9 >= array.Length)
					{
						num = 601672049;
						num14 = 601672049;
					}
					else
					{
						num = 1212013010;
						num14 = 1212013010;
					}
					continue;
				}
				case 1u:
				{
					int num10;
					int num11;
					if (!match2.Success)
					{
						num10 = -1647819665;
						num11 = -1647819665;
					}
					else
					{
						num10 = -1584505149;
						num11 = -1584505149;
					}
					num = num10 ^ ((int)num2 * -1828546478);
					continue;
				}
				case 0u:
				{
					int num7;
					int num8;
					if ((long)num5 * (long)num6 <= (long)num3 * (long)num4)
					{
						num7 = 369266631;
						num8 = 369266631;
					}
					else
					{
						num7 = 886476552;
						num8 = 886476552;
					}
					num = num7 ^ ((int)num2 * -1605932534);
					continue;
				}
				case 11u:
					break;
				default:
					return (Dev: item, MaxX: num3, MaxY: num4);
				}
				break;
			}
		}
	}

	private static long Ticks(double ms)
	{
		return (long)(ms * (double)Stopwatch.Frequency / 1000.0);
	}

	private static double Ms(long ticks)
	{
		return (double)ticks * 1000.0 / (double)Stopwatch.Frequency;
	}

	[DllImport("user32.dll")]
	private static extern bool GetCursorInfo(ref CursorInfo info);

	[DllImport("user32.dll")]
	private static extern uint SendInput(uint count, Input[] inputs, int size);

	[DllImport("user32.dll")]
	private static extern bool GetCursorPos(out Point p);

	[DllImport("user32.dll")]
	private static extern bool SetCursorPos(int x, int y);

	[DllImport("user32.dll")]
	private static extern bool GetClipCursor(out Rect rect);

	[DllImport("user32.dll")]
	private static extern int GetSystemMetrics(int index);

	void method_0()
	{
		((Component)this).Dispose();
	}
}
