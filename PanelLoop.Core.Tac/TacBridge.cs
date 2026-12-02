using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using System.Threading;

namespace PanelLoop.Core.Tac;

public sealed class TacBridge
{
	public const string AdbServerPort = "5039";

	private static readonly string[] VmProcesses = new string[2]
	{
		_003CModule_003E.smethod_5<string>(-761172029),
		_003CModule_003E.smethod_2<string>(1513076352)
	};

	private readonly TacEnvironment _env;

	private static readonly object TraceGate;

	private static string _lastTrace;

	private static DateTime _lastTraceAt;

	private static bool _serverStarted;

	public string? Endpoint { get; private set; }

	public TacBridge(TacEnvironment env)
	{
		_env = env;
	}

	public string? Discover()
	{
		HashSet<int> hashSet = new HashSet<int>();
		IEnumerator<string> enumerator = VmProcesses.Concat(TacEnvironment.VmProcesses).Distinct(StringComparer.OrdinalIgnoreCase).GetEnumerator();
		int num3 = default;
		try
		{
			Process[] processesByName = default;
			while (true)
			{
				uint num2;
				if (enumerator.MoveNext())
				{
					while (true)
					{
						processesByName = Process.GetProcessesByName(enumerator.Current);
						int num = -699964373;
						while (true)
						{
							switch ((num2 = (uint)(num ^ -492206612)) % 5)
							{
							case 4u:
								num3 = 0;
								num = (int)(num2 * 21409189) ^ -1827245644;
								continue;
							case 2u:
								num = -28324466;
								continue;
							case 3u:
								break;
							case 1u:
								goto end_IL_006c;
							default:
								goto IL_0112;
							}
							break;
						}
						continue;
						end_IL_006c:
						break;
					}
					goto IL_0080;
				}
				int num4 = -606337687;
				goto IL_00e9;
				IL_0112:
				Process process = processesByName[num3];
				Process process2 = process;
				try
				{
					hashSet.Add(process.Id);
				}
				finally
				{
					if (process2 != null)
					{
						while (true)
						{
							IL_00d6:
							int num5 = -790481808;
							while (true)
							{
								switch ((num2 = (uint)(num5 ^ -492206612)) % 3)
								{
								case 2u:
									goto IL_00a3;
								default:
									goto end_IL_00b8;
								case 0u:
									break;
								case 1u:
									goto end_IL_00b8;
								}
								goto IL_00d6;
								IL_00a3:
								((IDisposable)process2).Dispose();
								num5 = ((int)num2 * -1872610793) ^ -41565564;
								continue;
								end_IL_00b8:
								break;
							}
							break;
						}
					}
				}
				num3++;
				goto IL_00e4;
				IL_00e4:
				num4 = -1472313669;
				goto IL_00e9;
				IL_0080:
				if (num3 >= processesByName.Length)
				{
					num4 = -130385562;
					goto IL_00e9;
				}
				goto IL_0112;
				IL_00e9:
				switch ((num2 = (uint)(num4 ^ -492206612)) % 4)
				{
				case 3u:
					break;
				case 0u:
					goto IL_00e4;
				default:
					goto end_IL_0129;
				case 2u:
					continue;
				case 1u:
					goto end_IL_0129;
				}
				goto IL_0080;
				continue;
				end_IL_0129:
				break;
			}
		}
		finally
		{
			if (enumerator != null)
			{
				while (true)
				{
					IL_016f:
					int num6 = -795403340;
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)(num6 ^ -492206612)) % 3)
						{
						case 1u:
							goto IL_013d;
						default:
							goto end_IL_0151;
						case 0u:
							break;
						case 2u:
							goto end_IL_0151;
						}
						goto IL_016f;
						IL_013d:
						enumerator.Dispose();
						num6 = (int)((num2 * 1741087209) ^ 0x69556B3);
						continue;
						end_IL_0151:
						break;
					}
					break;
				}
			}
		}
		if (hashSet.Count == 0)
		{
			goto IL_0208;
		}
		goto IL_04c6;
		IL_04c6:
		List<(int, int)> listeners = TcpListeners.All().ToList();
		int num7 = -343541589;
		goto IL_0447;
		IL_0208:
		num7 = -1282015844;
		goto IL_0447;
		IL_0447:
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = default;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = default;
		int[] array2 = default;
		int[] array = default;
		string text4 = default;
		string result = default;
		int port = default;
		while (true)
		{
			uint num2;
			switch ((num2 = (uint)(num7 ^ -492206612)) % 27)
			{
			case 25u:
				defaultInterpolatedStringHandler2.AppendLiteral(_003CModule_003E.smethod_3<string>(-654881316));
				num7 = -940746804;
				continue;
			case 23u:
				num3 = 0;
				num7 = ((int)num2 * -1972193040) ^ -1879607841;
				continue;
			case 22u:
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(93, 2);
				num7 = (int)(num2 * 79846283) ^ -1016110648;
				continue;
			case 21u:
				EnsureServer(_env);
				array2 = array;
				num7 = -1693357204;
				continue;
			case 20u:
				defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_4<string>(1398471426));
				num7 = -743480110;
				continue;
			case 19u:
				break;
			case 18u:
				defaultInterpolatedStringHandler.AppendFormatted(string.Join(',', hashSet.OrderBy((int x) => x)));
				num7 = -1949910362;
				continue;
			case 17u:
				defaultInterpolatedStringHandler2.AppendFormatted(string.Join(',', array));
				num7 = ((int)num2 * -1390834731) ^ 0x1A32202E;
				continue;
			case 15u:
			{
				array = Candidates(listeners, hashSet);
				int num10;
				int num11;
				if (array.Length == 0)
				{
					num10 = -2062920257;
					num11 = -2062920257;
				}
				else
				{
					num10 = -1773659161;
					num11 = -1773659161;
				}
				num7 = num10 ^ (int)(num2 * 996138161);
				continue;
			}
			case 14u:
				TraceDiscovery(_003CModule_003E.smethod_2<string>(-210600502) + text4);
				result = (Endpoint = text4);
				num7 = -1602424955;
				continue;
			case 13u:
				TraceDiscovery(_003CModule_003E.smethod_6<string>(1965758552));
				num7 = -1358290589;
				continue;
			case 12u:
			{
				text4 = Reach(port);
				int num8;
				int num9;
				if (text4 == null)
				{
					num8 = -1643893430;
					num9 = -1643893430;
				}
				else
				{
					num8 = -1560104063;
					num9 = -1560104063;
				}
				num7 = num8 ^ (int)(num2 * 1450699084);
				continue;
			}
			case 11u:
				result = (Endpoint = null);
				num7 = (int)((num2 * 523607076) ^ 0x79645D09);
				continue;
			case 9u:
				defaultInterpolatedStringHandler.AppendFormatted(Shared(listeners));
				defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_4<string>(-834714006));
				num7 = -175304739;
				continue;
			case 8u:
				TraceDiscovery(defaultInterpolatedStringHandler2.ToStringAndClear());
				num7 = (int)((num2 * 1435191118) ^ 0x7BC7E182);
				continue;
			case 7u:
				num3++;
				num7 = -1304629793;
				continue;
			case 6u:
				goto IL_038d;
			case 5u:
				defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_6<string>(1167051413));
				num7 = -1425148326;
				continue;
			case 4u:
				port = array2[num3];
				num7 = -1351481802;
				continue;
			case 2u:
				defaultInterpolatedStringHandler2.AppendLiteral(_003CModule_003E.smethod_2<string>(886213269));
				num7 = -1792211351;
				continue;
			case 1u:
				result = (Endpoint = null);
				num7 = ((int)num2 * -648041040) ^ -1437477795;
				continue;
			case 0u:
				defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(60, 2);
				defaultInterpolatedStringHandler2.AppendLiteral(_003CModule_003E.smethod_5<string>(354319280));
				defaultInterpolatedStringHandler2.AppendFormatted((array.Length == 1) ? "" : _003CModule_003E.smethod_5<string>(-111776865));
				num7 = -713057925;
				continue;
			case 26u:
				goto IL_04c6;
			case 3u:
				TraceDiscovery(defaultInterpolatedStringHandler.ToStringAndClear());
				return Endpoint = null;
			case 10u:
				return result;
			case 16u:
				return result;
			default:
				return result;
			}
			break;
			IL_038d:
			int num12;
			if (num3 >= array2.Length)
			{
				num7 = -1963746173;
				num12 = -1963746173;
			}
			else
			{
				num7 = -1040125420;
				num12 = -1040125420;
			}
		}
		goto IL_0208;
	}

	internal static bool IsAdbPort(int port)
	{
		if (port >= 15000)
		{
			goto IL_0052;
		}
		goto IL_00d2;
		IL_0052:
		int num = -1645946275;
		goto IL_0092;
		IL_0092:
		bool result = default;
		while (true)
		{
			uint num2;
			switch ((num2 = (uint)(num ^ -776534502)) % 8)
			{
			case 7u:
			{
				int num5;
				int num6;
				if (port <= 15999)
				{
					num5 = -91436304;
					num6 = -91436304;
				}
				else
				{
					num5 = -968528649;
					num6 = -968528649;
				}
				num = num5 ^ ((int)num2 * -865517872);
				continue;
			}
			case 5u:
				num = ((int)num2 * -2147017503) ^ 0x174EAD9F;
				continue;
			case 4u:
				break;
			case 3u:
			{
				int num3;
				int num4;
				if (port <= 5800)
				{
					num3 = -1911309985;
					num4 = -1911309985;
				}
				else
				{
					num3 = -2089194691;
					num4 = -2089194691;
				}
				num = num3 ^ (int)(num2 * 167379749);
				continue;
			}
			case 2u:
				result = true;
				num = -239703765;
				continue;
			case 0u:
				result = false;
				num = -239703765;
				continue;
			case 6u:
				goto IL_00d2;
			default:
				return result;
			}
			break;
		}
		goto IL_0052;
		IL_00d2:
		int num7;
		if (port < 5500)
		{
			num = -1216531678;
			num7 = -1216531678;
		}
		else
		{
			num = -1828574487;
			num7 = -1828574487;
		}
		goto IL_0092;
	}

	internal static int[] Candidates(IEnumerable<(int Port, int Pid)> listeners, ICollection<int> tacPids)
	{
		ICollection<int> tacPids2 = default;
		while (true)
		{
			int num = -184701406;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -1053247619)) % 3)
				{
				case 1u:
					goto IL_0008;
				case 2u:
					break;
				default:
					return (from l in listeners
						where IsAdbPort(l.Port)
						group l by l.Port into g
						where g.All(((int Port, int Pid) l) => tacPids2.Contains(l.Pid))
						select g.Key into p
						orderby (p < 15000) ? 1 : 0, p
						select p).ToArray();
				}
				break;
				IL_0008:
				tacPids2 = tacPids;
				num = (int)((num2 * 1049261892) ^ 0x1E39DF58);
			}
		}
	}

	private static string Shared(IEnumerable<(int Port, int Pid)> listeners)
	{
		List<string> list = new List<string>();
		IEnumerator<IGrouping<int, (int, int)>> enumerator = (from l in listeners
			where IsAdbPort(l.Port)
			group l by l.Port into g
			orderby g.Key
			select g).Take(6).GetEnumerator();
		try
		{
			IGrouping<int, (int, int)> current = default;
			while (true)
			{
				IL_017c:
				int num;
				int num2;
				if (!enumerator.MoveNext())
				{
					num = 1263198561;
					num2 = 1263198561;
				}
				else
				{
					num = 1624024675;
					num2 = 1624024675;
				}
				while (true)
				{
					uint num3;
					switch ((num3 = (uint)(num ^ 0x66743E9D)) % 5)
					{
					case 4u:
						num = 1624024675;
						continue;
					case 3u:
					{
						DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(2, 1);
						defaultInterpolatedStringHandler.AppendFormatted(current.Key);
						defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_6<string>(1945646616));
						list.Add(defaultInterpolatedStringHandler.ToStringAndClear() + string.Join(_003CModule_003E.smethod_3<string>(1110689580), current.Select(((int Port, int Pid) l) => l.Pid).Distinct().Select((int pid) =>
						{
							string result = default;
							try
							{
								Process processById = Process.GetProcessById(pid);
								try
								{
									DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(1, 2);
									while (true)
									{
										IL_0087:
										int num5 = 1931993421;
										while (true)
										{
											uint num6;
											switch ((num6 = (uint)(num5 ^ 0xAB67085)) % 5)
											{
											case 4u:
												defaultInterpolatedStringHandler2.AppendFormatted(pid);
												result = defaultInterpolatedStringHandler2.ToStringAndClear();
												num5 = ((int)num6 * -1762857776) ^ -1870420263;
												continue;
											case 3u:
												defaultInterpolatedStringHandler2.AppendLiteral(_003CModule_003E.smethod_4<string>(1155800817));
												num5 = 386584452;
												continue;
											case 1u:
												defaultInterpolatedStringHandler2.AppendFormatted(processById.ProcessName);
												num5 = ((int)num6 * -378217595) ^ -1688752391;
												continue;
											default:
												goto end_IL_0062;
											case 2u:
												break;
											case 0u:
												goto end_IL_0062;
											}
											goto IL_0087;
											continue;
											end_IL_0062:
											break;
										}
										break;
									}
								}
								finally
								{
									if (processById != null)
									{
										while (true)
										{
											IL_00c5:
											int num7 = 1685165598;
											while (true)
											{
												uint num6;
												switch ((num6 = (uint)(num7 ^ 0xAB67085)) % 3)
												{
												case 1u:
													goto IL_0095;
												default:
													goto end_IL_00a8;
												case 0u:
													break;
												case 2u:
													goto end_IL_00a8;
												}
												goto IL_00c5;
												IL_0095:
												((IDisposable)processById).Dispose();
												num7 = ((int)num6 * -179542075) ^ 0x1ACC8E9F;
												continue;
												end_IL_00a8:
												break;
											}
											break;
										}
									}
								}
							}
							catch
							{
								result = pid.ToString();
							}
							return result;
						})));
						num = 2075541356;
						continue;
					}
					case 1u:
						current = enumerator.Current;
						num = 1424088093;
						continue;
					default:
						goto end_IL_0147;
					case 0u:
						break;
					case 2u:
						goto end_IL_0147;
					}
					goto IL_017c;
					continue;
					end_IL_0147:
					break;
				}
				break;
			}
		}
		finally
		{
			if (enumerator != null)
			{
				while (true)
				{
					IL_01c2:
					int num4 = 1832944019;
					while (true)
					{
						uint num3;
						switch ((num3 = (uint)(num4 ^ 0x66743E9D)) % 3)
						{
						case 1u:
							goto IL_0190;
						default:
							goto end_IL_01a4;
						case 0u:
							break;
						case 2u:
							goto end_IL_01a4;
						}
						goto IL_01c2;
						IL_0190:
						enumerator.Dispose();
						num4 = (int)((num3 * 153444728) ^ 0x58E3E530);
						continue;
						end_IL_01a4:
						break;
					}
					break;
				}
			}
		}
		if (list.Count != 0)
		{
			uint num3 = 592539098u;
			return string.Join(_003CModule_003E.smethod_5<string>(827298187), list);
		}
		return _003CModule_003E.smethod_4<string>(241638109);
	}

	private static void TraceDiscovery(string state)
	{
		object traceGate = TraceGate;
		bool lockTaken = false;
		try
		{
			Monitor.Enter(traceGate, ref lockTaken);
			DateTime utcNow = default;
			while (true)
			{
				int num = -870041502;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -305633093)) % 7)
					{
					case 6u:
						utcNow = DateTime.UtcNow;
						num = (int)(num2 * 1721055910) ^ -110459276;
						continue;
					case 5u:
					{
						int num5;
						int num6;
						if (!(state == _lastTrace))
						{
							num5 = 1045598642;
							num6 = 1045598642;
						}
						else
						{
							num5 = 1192961508;
							num6 = 1192961508;
						}
						num = num5 ^ (int)(num2 * 1365202986);
						continue;
					}
					case 3u:
					{
						int num3;
						int num4;
						if (!(utcNow - _lastTraceAt < TimeSpan.FromMinutes(1.0)))
						{
							num3 = -1701449936;
							num4 = -1701449936;
						}
						else
						{
							num3 = -1246058337;
							num4 = -1246058337;
						}
						num = num3 ^ ((int)num2 * -487888008);
						continue;
					}
					case 2u:
						_lastTrace = state;
						num = -923113983;
						continue;
					case 0u:
						break;
					default:
						_lastTraceAt = utcNow;
						TacLog.Write(_003CModule_003E.smethod_6<string>(338176370) + state + _003CModule_003E.smethod_6<string>(277840562));
						return;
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
					IL_0136:
					int num7 = -641569509;
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)(num7 ^ -305633093)) % 3)
						{
						case 2u:
							goto IL_0106;
						default:
							goto end_IL_0119;
						case 0u:
							break;
						case 1u:
							goto end_IL_0119;
						}
						goto IL_0136;
						IL_0106:
						Monitor.Exit(traceGate);
						num7 = (int)((num2 * 1372017085) ^ 0x579E2C5D);
						continue;
						end_IL_0119:
						break;
					}
					break;
				}
			}
		}
	}

	private string? Reach(int port)
	{
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(10, 1);
		Dictionary<string, string> dictionary = default;
		string text2 = default;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = default;
		int num4 = default;
		int num6 = default;
		string[] array = default;
		string text3 = default;
		string text = default;
		int num7 = default;
		while (true)
		{
			int num = -1218667890;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -821798111)) % 27)
				{
				case 26u:
				{
					int num11;
					int num12;
					if (!dictionary.ContainsKey(text2))
					{
						num11 = -2023813313;
						num12 = -2023813313;
					}
					else
					{
						num11 = -569329170;
						num12 = -569329170;
					}
					num = num11 ^ (int)(num2 * 502121578);
					continue;
				}
				case 25u:
					defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(9, 1);
					defaultInterpolatedStringHandler2.AppendLiteral(_003CModule_003E.smethod_6<string>(1689466871));
					num = -931423944;
					continue;
				case 24u:
				{
					int num14;
					if (num4 < 3)
					{
						num = -1111001423;
						num14 = -1111001423;
					}
					else
					{
						num = -408799232;
						num14 = -408799232;
					}
					continue;
				}
				case 23u:
					defaultInterpolatedStringHandler2.AppendFormatted(port - 1);
					num = ((int)num2 * -47547949) ^ -1461676995;
					continue;
				case 22u:
				{
					int num9;
					if (num6 >= array.Length)
					{
						num = -1541170237;
						num9 = -1541170237;
					}
					else
					{
						num = -149056448;
						num9 = -149056448;
					}
					continue;
				}
				case 21u:
					dictionary = Devices();
					num = -1200907310;
					continue;
				case 19u:
					num6 = 0;
					num = (int)(num2 * 751201691) ^ -1237599129;
					continue;
				case 18u:
					defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_5<string>(-1882942216));
					defaultInterpolatedStringHandler.AppendFormatted(port);
					num = -429851917;
					continue;
				case 16u:
					array = new string[2] { text2, text3 };
					num = -1381027794;
					continue;
				case 15u:
					Thread.Sleep(1500);
					num4++;
					num = (int)((num2 * 923339913) ^ 0x1D5B3C79);
					continue;
				case 14u:
					text3 = defaultInterpolatedStringHandler2.ToStringAndClear();
					num = (int)((num2 * 1834852601) ^ 0x5436297C);
					continue;
				case 13u:
					text = array[num6];
					num = -99569071;
					continue;
				case 12u:
					Run(_003CModule_003E.smethod_5<string>(-1416846071), text2, raw: true);
					num = -363189793;
					continue;
				case 11u:
					text2 = defaultInterpolatedStringHandler.ToStringAndClear();
					num = (int)(num2 * 791575168) ^ -640061183;
					continue;
				case 10u:
					Run(_003CModule_003E.smethod_4<string>(-179196223), text2, raw: true);
					num = -764114659;
					continue;
				case 9u:
					Thread.Sleep(500);
					num7++;
					num = -1877719496;
					continue;
				case 8u:
				{
					int num13;
					if (dictionary.GetValueOrDefault(text2) != _003CModule_003E.smethod_2<string>(734528226))
					{
						num = -492246895;
						num13 = -492246895;
					}
					else
					{
						num = -1169683543;
						num13 = -1169683543;
					}
					continue;
				}
				case 6u:
				{
					int num10;
					if (num7 >= 10)
					{
						num = -1169683543;
						num10 = -1169683543;
					}
					else
					{
						num = -995353574;
						num10 = -995353574;
					}
					continue;
				}
				case 5u:
					num4 = 0;
					num = (int)((num2 * 970460991) ^ 0x37BE71E5);
					continue;
				case 4u:
				{
					int num8;
					if (!(dictionary.GetValueOrDefault(text) == _003CModule_003E.smethod_6<string>(-1535529589)))
					{
						num = -1276875973;
						num8 = -1276875973;
					}
					else
					{
						num = -532568635;
						num8 = -532568635;
					}
					continue;
				}
				case 3u:
					num7 = 0;
					num = ((int)num2 * -978379808) ^ 0x1BFC0EB8;
					continue;
				case 2u:
					num6++;
					num = -1379759758;
					continue;
				case 1u:
				{
					int num5;
					if (!(Shell(text, _003CModule_003E.smethod_3<string>(589464243), _003CModule_003E.smethod_6<string>(-224462960)).Trim() == _003CModule_003E.smethod_5<string>(-1596401767)))
					{
						num = -1276875973;
						num5 = -1276875973;
					}
					else
					{
						num = -1351353289;
						num5 = -1351353289;
					}
					continue;
				}
				case 0u:
				{
					int num3;
					if (!((dictionary = Devices()).GetValueOrDefault(text2) == _003CModule_003E.smethod_2<string>(734528226)))
					{
						num = -831142188;
						num3 = -831142188;
					}
					else
					{
						num = -1169683543;
						num3 = -1169683543;
					}
					continue;
				}
				case 7u:
					break;
				case 17u:
					return text;
				default:
					return null;
				}
				break;
			}
		}
	}

	private Dictionary<string, string> Devices()
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>(StringComparer.Ordinal);
		IEnumerator enumerator = Regex.Matches(Run(_003CModule_003E.smethod_5<string>(-1782840225), "", raw: false, 15000), _003CModule_003E.smethod_4<string>(-1815227984), RegexOptions.Multiline).GetEnumerator();
		try
		{
			Match match = default;
			while (true)
			{
				IL_00d4:
				int num;
				int num2;
				if (!enumerator.MoveNext())
				{
					num = -1691691840;
					num2 = -1691691840;
				}
				else
				{
					num = -1704171837;
					num2 = -1704171837;
				}
				while (true)
				{
					uint num3;
					switch ((num3 = (uint)(num ^ -1929675332)) % 5)
					{
					case 4u:
						num = -1704171837;
						continue;
					case 2u:
						match = (Match)enumerator.Current;
						num = -802870496;
						continue;
					case 1u:
						dictionary[match.Groups[1].Value] = match.Groups[2].Value;
						num = (int)((num3 * 947997925) ^ 0x7E4D3196);
						continue;
					default:
						goto end_IL_009f;
					case 3u:
						break;
					case 0u:
						goto end_IL_009f;
					}
					goto IL_00d4;
					continue;
					end_IL_009f:
					break;
				}
				break;
			}
		}
		finally
		{
			IDisposable disposable = enumerator as IDisposable;
			while (true)
			{
				IL_0147:
				int num4 = -1467349085;
				while (true)
				{
					uint num3;
					switch ((num3 = (uint)(num4 ^ -1929675332)) % 4)
					{
					case 3u:
					{
						int num5;
						int num6;
						if (disposable != null)
						{
							num5 = -835482369;
							num6 = -835482369;
						}
						else
						{
							num5 = -617946636;
							num6 = -617946636;
						}
						num4 = num5 ^ ((int)num3 * -1731968573);
						continue;
					}
					case 2u:
						disposable.Dispose();
						num4 = (int)(num3 * 1208293385) ^ -159936089;
						continue;
					default:
						goto end_IL_0125;
					case 0u:
						break;
					case 1u:
						goto end_IL_0125;
					}
					goto IL_0147;
					continue;
					end_IL_0125:
					break;
				}
				break;
			}
		}
		return dictionary;
	}

	internal static void EnsureServer(TacEnvironment env)
	{
		if (_serverStarted)
		{
			uint num = 594498670u;
			return;
		}
		try
		{
			ProcessStartInfo processStartInfo = new ProcessStartInfo(env.Adb, _003CModule_003E.smethod_6<string>(-219434976));
			processStartInfo.UseShellExecute = false;
			processStartInfo.CreateNoWindow = true;
			processStartInfo.WorkingDirectory = Path.GetDirectoryName(env.Adb);
			processStartInfo.Environment[_003CModule_003E.smethod_5<string>(81544355)] = _003CModule_003E.smethod_6<string>(589328131);
			Process process = Process.Start(processStartInfo);
			try
			{
				if (process != null)
				{
					while (true)
					{
						IL_00a3:
						int num2 = -800466446;
						while (true)
						{
							uint num;
							switch ((num = (uint)(num2 ^ -845743037)) % 3)
							{
							case 1u:
								goto IL_006d;
							default:
								goto end_IL_0086;
							case 0u:
								break;
							case 2u:
								goto end_IL_0086;
							}
							goto IL_00a3;
							IL_006d:
							process.WaitForExit(15000);
							num2 = (int)(num * 1269815624) ^ -223720602;
							continue;
							end_IL_0086:
							break;
						}
						break;
					}
				}
			}
			finally
			{
				if (process != null)
				{
					while (true)
					{
						IL_00e1:
						int num3 = -1258910735;
						while (true)
						{
							uint num;
							switch ((num = (uint)(num3 ^ -845743037)) % 3)
							{
							case 1u:
								goto IL_00b1;
							default:
								goto end_IL_00c4;
							case 2u:
								break;
							case 0u:
								goto end_IL_00c4;
							}
							goto IL_00e1;
							IL_00b1:
							((IDisposable)process).Dispose();
							num3 = ((int)num * -2060291450) ^ -1072912414;
							continue;
							end_IL_00c4:
							break;
						}
						break;
					}
				}
			}
		}
		catch
		{
		}
		_serverStarted = true;
	}

	internal static bool LostConnection(string output)
	{
		return Regex.IsMatch(output, _003CModule_003E.smethod_6<string>(51828721), RegexOptions.IgnoreCase);
	}

	public string Require()
	{
		string endpoint = Endpoint;
		while (true)
		{
			int num = 929234773;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0xE26BD6)) % 5)
				{
				case 4u:
					TacConfigStore.RequireAdbReachable(_env);
					num = 1035460168;
					continue;
				case 2u:
				{
					int num3;
					int num4;
					if (endpoint == null)
					{
						num3 = -2029361085;
						num4 = -2029361085;
					}
					else
					{
						num3 = -136366671;
						num4 = -136366671;
					}
					num = num3 ^ ((int)num2 * -827806353);
					continue;
				}
				case 3u:
					break;
				default:
					return Discover() ?? throw new TacException(_003CModule_003E.smethod_5<string>(-15418197));
				case 1u:
					return endpoint;
				}
				break;
			}
		}
	}

	private string Run(string a, string b, bool raw = false, int timeoutMs = 120000)
	{
		ProcessStartInfo processStartInfo = new ProcessStartInfo(_env.Adb)
		{
			RedirectStandardOutput = true,
			RedirectStandardError = true,
			UseShellExecute = false,
			CreateNoWindow = true
		};
		while (true)
		{
			int num = 499753107;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x45E8A51E)) % 5)
				{
				case 3u:
				{
					int num4;
					int num5;
					if (b.Length <= 0)
					{
						num4 = -1823517159;
						num5 = -1823517159;
					}
					else
					{
						num4 = -1392897488;
						num5 = -1392897488;
					}
					num = num4 ^ ((int)num2 * -575676608);
					continue;
				}
				case 2u:
					processStartInfo.ArgumentList.Add(a);
					num = (int)((num2 * 44669884) ^ 0x26E90A64);
					continue;
				case 1u:
					processStartInfo.ArgumentList.Add(b);
					num = ((int)num2 * -1753328409) ^ -2005969765;
					continue;
				case 4u:
					break;
				default:
				{
					processStartInfo.Environment[_003CModule_003E.smethod_5<string>(81544355)] = _003CModule_003E.smethod_2<string>(-1977807574);
					Process process = Process.Start(processStartInfo);
					try
					{
						string result = process.StandardOutput.ReadToEnd() + process.StandardError.ReadToEnd();
						process.WaitForExit(timeoutMs);
						return result;
					}
					finally
					{
						if (process != null)
						{
							while (true)
							{
								IL_013e:
								int num3 = 459624654;
								while (true)
								{
									switch ((num2 = (uint)(num3 ^ 0x45E8A51E)) % 3)
									{
									case 1u:
										goto IL_010e;
									default:
										goto end_IL_0121;
									case 2u:
										break;
									case 0u:
										goto end_IL_0121;
									}
									goto IL_013e;
									IL_010e:
									((IDisposable)process).Dispose();
									num3 = ((int)num2 * -1597918022) ^ -1243211292;
									continue;
									end_IL_0121:
									break;
								}
								break;
							}
						}
					}
				}
				}
				break;
			}
		}
	}

	private string Shell(string endpoint, params string[] args)
	{
		ProcessStartInfo processStartInfo = new ProcessStartInfo(_env.Adb)
		{
			RedirectStandardOutput = true,
			RedirectStandardError = true,
			UseShellExecute = false,
			CreateNoWindow = true
		};
		processStartInfo.ArgumentList.Add(_003CModule_003E.smethod_6<string>(-676734081));
		int num4 = default;
		string[] array = default;
		string item = default;
		while (true)
		{
			int num = -1138672859;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -303445615)) % 9)
				{
				case 8u:
				{
					int num5;
					if (num4 < array.Length)
					{
						num = -1086029261;
						num5 = -1086029261;
					}
					else
					{
						num = -1341113180;
						num5 = -1341113180;
					}
					continue;
				}
				case 5u:
					processStartInfo.ArgumentList.Add(item);
					num = ((int)num2 * -555312379) ^ -1304137118;
					continue;
				case 4u:
					num = ((int)num2 * -516341920) ^ 0x134E7C1F;
					continue;
				case 3u:
					num4 = 0;
					num = ((int)num2 * -1503523651) ^ -395920378;
					continue;
				case 2u:
					num4++;
					num = ((int)num2 * -695241518) ^ -262551853;
					continue;
				case 1u:
					processStartInfo.ArgumentList.Add(endpoint);
					processStartInfo.ArgumentList.Add(_003CModule_003E.smethod_2<string>(-1137734256));
					array = args;
					num = -571877625;
					continue;
				case 0u:
					item = array[num4];
					num = -1184450240;
					continue;
				case 6u:
					break;
				default:
				{
					processStartInfo.Environment[_003CModule_003E.smethod_3<string>(174682390)] = _003CModule_003E.smethod_5<string>(-750545944);
					Process process = Process.Start(processStartInfo);
					try
					{
						string result = process.StandardOutput.ReadToEnd() + process.StandardError.ReadToEnd();
						process.WaitForExit(180000);
						return result;
					}
					finally
					{
						if (process != null)
						{
							while (true)
							{
								IL_01b6:
								int num3 = -1473936877;
								while (true)
								{
									switch ((num2 = (uint)(num3 ^ -303445615)) % 3)
									{
									case 1u:
										goto IL_0184;
									default:
										goto end_IL_0198;
									case 0u:
										break;
									case 2u:
										goto end_IL_0198;
									}
									goto IL_01b6;
									IL_0184:
									((IDisposable)process).Dispose();
									num3 = ((int)num2 * -1000008845) ^ 0x72C9B0D6;
									continue;
									end_IL_0198:
									break;
								}
								break;
							}
						}
					}
				}
				}
				break;
			}
		}
	}

	public string Sh(params string[] args)
	{
		string text = Shell(Require(), args);
		if (!LostConnection(text))
		{
			goto IL_0016;
		}
		goto IL_003a;
		IL_0016:
		int num = 1108624095;
		goto IL_001b;
		IL_001b:
		switch ((uint)(num ^ 0x1A821722) % 4u)
		{
		case 0u:
			break;
		case 3u:
			goto IL_003a;
		case 1u:
			return text;
		default:
			return Shell(Require(), args);
		}
		goto IL_0016;
		IL_003a:
		Endpoint = null;
		num = 1919110968;
		goto IL_001b;
	}

	public string Push(string local, string remote, int timeoutMs = 900000)
	{
		string text = PushOnce(Require(), local, remote, timeoutMs);
		while (true)
		{
			int num = -320252341;
			while (true)
			{
				uint num2;
				int num3;
				switch ((num2 = (uint)(num ^ -842600710)) % 4)
				{
				case 1u:
				{
					int num4;
					if (!LostConnection(text))
					{
						num3 = 1499109525;
						num4 = 1499109525;
					}
					else
					{
						num3 = 884714728;
						num4 = 884714728;
					}
					goto IL_0030;
				}
				case 0u:
					break;
				default:
					Endpoint = null;
					return PushOnce(Require(), local, remote, timeoutMs);
				case 3u:
					return text;
				}
				break;
				IL_0030:
				num = num3 ^ ((int)num2 * -623957412);
			}
		}
	}

	private string PushOnce(string endpoint, string local, string remote, int timeoutMs)
	{
		ProcessStartInfo processStartInfo = new ProcessStartInfo(_env.Adb);
		processStartInfo.RedirectStandardOutput = true;
		processStartInfo.RedirectStandardError = true;
		processStartInfo.UseShellExecute = false;
		processStartInfo.CreateNoWindow = true;
		processStartInfo.ArgumentList.Add(_003CModule_003E.smethod_5<string>(450677948));
		processStartInfo.ArgumentList.Add(endpoint);
		processStartInfo.ArgumentList.Add(_003CModule_003E.smethod_2<string>(-1350944491));
		processStartInfo.ArgumentList.Add(local);
		processStartInfo.ArgumentList.Add(remote);
		processStartInfo.Environment[_003CModule_003E.smethod_6<string>(850535860)] = _003CModule_003E.smethod_4<string>(-828571232);
		Process process = Process.Start(processStartInfo);
		try
		{
			string result = process.StandardOutput.ReadToEnd() + process.StandardError.ReadToEnd();
			process.WaitForExit(timeoutMs);
			return result;
		}
		finally
		{
			if (process != null)
			{
				while (true)
				{
					IL_00fb:
					int num = 329038669;
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)(num ^ 0x6009C232)) % 3)
						{
						case 2u:
							goto IL_00cb;
						default:
							goto end_IL_00de;
						case 0u:
							break;
						case 1u:
							goto end_IL_00de;
						}
						goto IL_00fb;
						IL_00cb:
						((IDisposable)process).Dispose();
						num = ((int)num2 * -153577229) ^ 0x6C2D93B7;
						continue;
						end_IL_00de:
						break;
					}
					break;
				}
			}
		}
	}

	public bool IsRunning(string package)
	{
		return Regex.IsMatch(Sh(_003CModule_003E.smethod_4<string>(-48338067), package).Trim(), _003CModule_003E.smethod_5<string>(1009993322));
	}

	public void Sync()
	{
		if (!Sh(_003CModule_003E.smethod_3<string>(122985025)).Contains(_003CModule_003E.smethod_2<string>(-467340955), StringComparison.Ordinal))
		{
			goto IL_002b;
		}
		goto IL_004f;
		IL_002b:
		int num = 1815264666;
		goto IL_0030;
		IL_0030:
		switch ((uint)(num ^ 0x27191825) % 4u)
		{
		case 2u:
			break;
		default:
			return;
		case 0u:
			goto IL_004f;
		case 3u:
			throw new TacException(_003CModule_003E.smethod_6<string>(945820117));
		case 1u:
			return;
		}
		goto IL_002b;
		IL_004f:
		Thread.Sleep(1200);
		num = 399895576;
		goto IL_0030;
	}

	public void ForceStop(string package)
	{
		Sh(_003CModule_003E.smethod_3<string>(603505080), _003CModule_003E.smethod_4<string>(974565707), package);
	}

	static TacBridge()
	{
		while (true)
		{
			int num = -602741027;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -74895402)) % 3)
				{
				case 1u:
					goto IL_0027;
				default:
					return;
				case 2u:
					break;
				case 0u:
					return;
				}
				break;
				IL_0027:
				TraceGate = new object();
				_lastTrace = "";
				num = (int)(num2 * 361737896) ^ -879119712;
			}
		}
	}
}
