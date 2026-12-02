using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Management;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using System.Threading;
using Microsoft.Win32;

namespace PanelLoop.Core.Tac;

public static class TacGpuUse
{
	public sealed class GpuTally
	{
		private readonly Dictionary<ulong, (double Sum, int N)> _byLuid = new Dictionary<ulong, (double, int)>();

		private int _samples;

		public void Add(Dictionary<ulong, double>? sample)
		{
			if (sample == null)
			{
				goto IL_0003;
			}
			goto IL_002a;
			IL_0003:
			int num = 117947537;
			goto IL_0008;
			IL_0008:
			uint num2;
			switch ((num2 = (uint)(num ^ 0x5B1A06EC)) % 4)
			{
			case 2u:
				break;
			case 0u:
				goto IL_002a;
			case 1u:
				return;
			default:
			{
				using Dictionary<ulong, double>.Enumerator enumerator = sample.GetEnumerator();
				KeyValuePair<ulong, double> current = default;
				double value = default;
				ulong key = default;
				while (true)
				{
					int num3;
					int num4;
					if (!enumerator.MoveNext())
					{
						num3 = 637553166;
						num4 = 637553166;
					}
					else
					{
						num3 = 2121866925;
						num4 = 2121866925;
					}
					while (true)
					{
						switch ((num2 = (uint)(num3 ^ 0x5B1A06EC)) % 6)
						{
						case 5u:
						{
							current.Deconstruct(out var key2, out value);
							key = key2;
							num3 = (int)((num2 * 374782692) ^ 0x646936BE);
							continue;
						}
						case 4u:
						{
							double num5 = value;
							var (num6, num7) = _byLuid.GetValueOrDefault(key);
							_byLuid[key] = (num6 + num5, num7 + 1);
							num3 = ((int)num2 * -2047844009) ^ -880426887;
							continue;
						}
						case 3u:
							current = enumerator.Current;
							num3 = 1818028943;
							continue;
						case 2u:
							num3 = 2121866925;
							continue;
						default:
							return;
						case 1u:
							break;
						case 0u:
							return;
						}
						break;
					}
				}
			}
			}
			goto IL_0003;
			IL_002a:
			_samples++;
			num = 1412954987;
			goto IL_0008;
		}

		public GpuUse Result(IReadOnlyList<GpuAdapter> adapters)
		{
			if (_samples == 0)
			{
				goto IL_0020;
			}
			goto IL_00a7;
			IL_0020:
			int num = 1545613607;
			goto IL_0071;
			IL_0071:
			ulong luid = default;
			double item = default;
			while (true)
			{
				GpuAdapter gpuAdapter;
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
				switch ((uint)(num ^ 0x4FFDEB6C) % 6u)
				{
				case 3u:
					break;
				case 1u:
				{
					_byLuid.MaxBy((KeyValuePair<ulong, (double Sum, int N)> kv) => kv.Value.Sum).Deconstruct(out ulong key, out (double, int) value);
					(double, int) tuple = value;
					luid = key;
					item = tuple.Item1;
					num = 484067122;
					continue;
				}
				case 0u:
					goto IL_00a7;
				case 2u:
					return new GpuUse(null, 0.0, _samples, adapters);
				default:
					gpuAdapter = adapters.FirstOrDefault((GpuAdapter x) => x.Luid == luid);
					if ((object)gpuAdapter == null)
					{
						gpuAdapter = adapters.FirstOrDefault((GpuAdapter x) => (x.Luid & 0xFFFFFFFFL) == (luid & 0xFFFFFFFFL) && x.Luid > 0L);
						if ((object)gpuAdapter == null)
						{
							goto IL_0100;
						}
					}
					else if ((object)gpuAdapter == null)
					{
						goto IL_0100;
					}
					goto IL_014e;
				case 5u:
					{
						return new GpuUse(null, 0.0, 0, adapters);
					}
					IL_0100:
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(4, 1);
					defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_4<string>(-1200865235));
					defaultInterpolatedStringHandler.AppendFormatted(luid, _003CModule_003E.smethod_2<string>(1957676777));
					gpuAdapter = new GpuAdapter(defaultInterpolatedStringHandler.ToStringAndClear(), luid, 0, 0L);
					goto IL_014e;
					IL_014e:
					return new GpuUse(gpuAdapter, item / (double)_samples, _samples, adapters);
				}
				break;
			}
			goto IL_0020;
			IL_00a7:
			int num2;
			if (_byLuid.Count != 0)
			{
				num = 1581909765;
				num2 = 1581909765;
			}
			else
			{
				num = 355482700;
				num2 = 355482700;
			}
			goto IL_0071;
		}
	}

	public static readonly string[] RenderProcesses = new string[3]
	{
		_003CModule_003E.smethod_5<string>(-1366735066),
		_003CModule_003E.smethod_2<string>(-1289419299),
		_003CModule_003E.smethod_3<string>(-944498569)
	};

	public static readonly string[] HyperVRenderProcesses;

	private static readonly Regex Instance;

	internal static bool DrawingEngine(string engtype)
	{
		if (!(engtype == _003CModule_003E.smethod_5<string>(-1857222820)))
		{
			goto IL_00e9;
		}
		goto IL_012f;
		IL_00e9:
		int num = 1532554127;
		goto IL_00f7;
		IL_00f7:
		bool flag = default;
		while (true)
		{
			switch ((uint)(num ^ 0x734FD7) % 10u)
			{
			case 9u:
				break;
			case 6u:
				goto IL_0048;
			case 5u:
				goto IL_0076;
			case 4u:
				goto IL_0092;
			case 3u:
				goto IL_00be;
			case 2u:
				goto end_IL_00f7;
			case 1u:
				flag = false;
				num = 797269470;
				continue;
			case 0u:
				goto IL_012f;
			default:
				return true;
			case 8u:
				return engtype.StartsWith(_003CModule_003E.smethod_3<string>(-53662644), StringComparison.Ordinal);
			}
			int num2;
			if (!(engtype == _003CModule_003E.smethod_6<string>(514650688)))
			{
				num = 313526536;
				num2 = 313526536;
			}
			else
			{
				num = 1892805549;
				num2 = 1892805549;
			}
			continue;
			IL_00be:
			int num3;
			if (!(engtype == _003CModule_003E.smethod_4<string>(75767693)))
			{
				num = 634475506;
				num3 = 634475506;
			}
			else
			{
				num = 1892805549;
				num3 = 1892805549;
			}
			continue;
			IL_0076:
			int num4;
			if (!flag)
			{
				num = 822004021;
				num4 = 822004021;
			}
			else
			{
				num = 345482790;
				num4 = 345482790;
			}
			continue;
			IL_0048:
			int num5;
			if (!(engtype == _003CModule_003E.smethod_6<string>(-299140403)))
			{
				num = 1266285450;
				num5 = 1266285450;
			}
			else
			{
				num = 1892805549;
				num5 = 1892805549;
			}
			continue;
			IL_0092:
			int num6;
			if (!engtype.StartsWith(_003CModule_003E.smethod_3<string>(1494341005), StringComparison.Ordinal))
			{
				num = 1874677579;
				num6 = 1874677579;
			}
			else
			{
				num = 345482790;
				num6 = 345482790;
			}
			continue;
			end_IL_00f7:
			break;
		}
		goto IL_00e9;
		IL_012f:
		flag = true;
		num = 797269470;
		goto IL_00f7;
	}

	public static List<GpuAdapter> Adapters()
	{
		List<GpuAdapter> list = new List<GpuAdapter>();
		try
		{
			RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(_003CModule_003E.smethod_2<string>(526730324));
			try
			{
				if (registryKey == null)
				{
					goto IL_002f;
				}
				object obj = registryKey.GetSubKeyNames();
				if (obj == null)
				{
					goto IL_030e;
				}
				goto IL_0314;
				IL_030e:
				obj = Array.Empty<string>();
				goto IL_0314;
				IL_0314:
				string[] array = (string[])obj;
				int num = 836271908;
				goto IL_0034;
				IL_0034:
				string name = default;
				string text = default;
				object value = default;
				long num7 = default;
				ulong luid = default;
				int vendorId = default;
				long dedicatedMb = default;
				int num3 = default;
				while (true)
				{
					int num19;
					uint num2;
					switch ((num2 = (uint)(num ^ 0x61E4FE12)) % 6)
					{
					case 0u:
						break;
					default:
					{
						RegistryKey registryKey2 = registryKey.OpenSubKey(name);
						try
						{
							object? obj2;
							if (registryKey2 != null)
							{
								obj2 = registryKey2.GetValue(_003CModule_003E.smethod_6<string>(-1243411639));
								goto IL_0112;
							}
							goto IL_0254;
							IL_0254:
							int num4 = 723852612;
							goto IL_0205;
							IL_0112:
							text = obj2 as string;
							int num5;
							if (text != null)
							{
								num4 = 141779724;
								num5 = 141779724;
							}
							else
							{
								num4 = 1082992085;
								num5 = 1082992085;
							}
							goto IL_0205;
							IL_0205:
							while (true)
							{
								long num6;
								long num8;
								int num10;
								switch ((num2 = (uint)(num4 ^ 0x61E4FE12)) % 15)
								{
								case 14u:
									num6 = 0L;
									goto IL_008c;
								case 13u:
									break;
								case 12u:
								{
									long num13 = (long)value;
									num8 = num13 / 1048576L;
									goto IL_00e5;
								}
								case 11u:
									num10 = 0;
									goto IL_00f2;
								case 10u:
									goto end_IL_0205;
								case 9u:
								{
									int num14;
									int num15;
									if (!(value is long))
									{
										num14 = -1236541770;
										num15 = -1236541770;
									}
									else
									{
										num14 = -1118924890;
										num15 = -1118924890;
									}
									num4 = num14 ^ (int)(num2 * 1815766249);
									continue;
								}
								case 8u:
								{
									int num11;
									int num12;
									if (text.Length == 0)
									{
										num11 = 555201065;
										num12 = 555201065;
									}
									else
									{
										num11 = 1269084201;
										num12 = 1269084201;
									}
									num4 = num11 ^ ((int)num2 * -1547381982);
									continue;
								}
								case 6u:
								{
									int num9 = (int)value;
									num10 = num9;
									goto IL_00f2;
								}
								case 5u:
									num8 = 0L;
									goto IL_00e5;
								case 4u:
									goto IL_01b0;
								case 3u:
									num7 = (long)value;
									num4 = ((int)num2 * -2034335888) ^ 0x7BDAB910;
									continue;
								case 2u:
									num6 = num7;
									goto IL_008c;
								case 7u:
									goto IL_0254;
								default:
									list.Add(new GpuAdapter(text, luid, vendorId, dedicatedMb));
									goto end_IL_0066;
								case 1u:
									goto end_IL_0066;
									IL_00f2:
									vendorId = num10;
									value = registryKey2.GetValue(_003CModule_003E.smethod_5<string>(590868743));
									num4 = 883511330;
									continue;
									IL_008c:
									luid = (ulong)num6;
									num4 = 1584512077;
									continue;
									IL_00e5:
									dedicatedMb = num8;
									num4 = 1113799157;
									continue;
								}
								value = registryKey2.GetValue(_003CModule_003E.smethod_4<string>(1770163566));
								int num16;
								if (!(value is int))
								{
									num4 = 510710462;
									num16 = 510710462;
								}
								else
								{
									num4 = 1505699030;
									num16 = 1505699030;
								}
								continue;
								IL_01b0:
								value = registryKey2.GetValue(_003CModule_003E.smethod_5<string>(-248104318));
								int num17;
								if (!(value is long))
								{
									num4 = 2138509542;
									num17 = 2138509542;
								}
								else
								{
									num4 = 1482613887;
									num17 = 1482613887;
								}
								continue;
								end_IL_0205:
								break;
							}
							obj2 = null;
							goto IL_0112;
							end_IL_0066:;
						}
						finally
						{
							if (registryKey2 != null)
							{
								while (true)
								{
									IL_02b1:
									int num18 = 526092657;
									while (true)
									{
										switch ((num2 = (uint)(num18 ^ 0x61E4FE12)) % 3)
										{
										case 1u:
											goto IL_027e;
										default:
											goto end_IL_0293;
										case 2u:
											break;
										case 0u:
											goto end_IL_0293;
										}
										goto IL_02b1;
										IL_027e:
										((IDisposable)registryKey2).Dispose();
										num18 = (int)((num2 * 2064219511) ^ 0x3FD063B4);
										continue;
										end_IL_0293:
										break;
									}
									break;
								}
							}
						}
						num3++;
						goto IL_02e2;
					}
					case 4u:
						if (num3 >= array.Length)
						{
							num19 = 202164297;
							goto IL_02c4;
						}
						goto case 3u;
					case 3u:
						name = array[num3];
						num = 1421272457;
						continue;
					case 2u:
						num3 = 0;
						num = (int)(num2 * 923320272) ^ -1644509666;
						continue;
					case 1u:
						goto IL_030d;
						IL_02e2:
						num19 = 1668138743;
						goto IL_02c4;
						IL_02c4:
						switch ((num2 = (uint)(num19 ^ 0x61E4FE12)) % 3)
						{
						case 1u:
							break;
						default:
							goto end_IL_001b;
						case 2u:
							goto IL_02e2;
						case 0u:
							goto end_IL_001b;
						}
						goto case 4u;
					}
					break;
				}
				goto IL_002f;
				IL_002f:
				num = 977652741;
				goto IL_0034;
				IL_030d:
				obj = null;
				goto IL_030e;
				end_IL_001b:;
			}
			finally
			{
				if (registryKey != null)
				{
					while (true)
					{
						IL_035e:
						int num20 = 1345083346;
						while (true)
						{
							uint num2;
							switch ((num2 = (uint)(num20 ^ 0x61E4FE12)) % 3)
							{
							case 1u:
								goto IL_032c;
							default:
								goto end_IL_0340;
							case 0u:
								break;
							case 2u:
								goto end_IL_0340;
							}
							goto IL_035e;
							IL_032c:
							((IDisposable)registryKey).Dispose();
							num20 = (int)((num2 * 2026367972) ^ 0x56F4F7DA);
							continue;
							end_IL_0340:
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
		return list;
	}

	public static Dictionary<ulong, double>? SampleOnce(IEnumerable<string>? processes = null)
	{
		HashSet<int> hashSet = new HashSet<int>();
		IEnumerator<string> enumerator = (processes ?? (TacEnvironment.AnyProcess(_003CModule_003E.smethod_2<string>(1513076352)) ? HyperVRenderProcesses : RenderProcesses)).GetEnumerator();
		try
		{
			Process[] processesByName = default;
			int num3 = default;
			while (true)
			{
				int num;
				if (!enumerator.MoveNext())
				{
					num = -840961527;
					goto IL_00c8;
				}
				goto IL_00fd;
				IL_00c8:
				uint num2;
				switch ((num2 = (uint)(num ^ -1059206755)) % 4)
				{
				case 3u:
					break;
				default:
					goto end_IL_0115;
				case 1u:
					goto IL_00f1;
				case 2u:
					continue;
				case 0u:
					goto end_IL_0115;
				}
				goto IL_00c3;
				IL_00fd:
				processesByName = Process.GetProcessesByName(enumerator.Current);
				num3 = 0;
				goto IL_00f1;
				IL_00f1:
				if (num3 < processesByName.Length)
				{
					Process process;
					while (true)
					{
						process = processesByName[num3];
						int num4 = -643950587;
						while (true)
						{
							switch ((num2 = (uint)(num4 ^ -1059206755)) % 4)
							{
							case 3u:
								num4 = -353005221;
								continue;
							case 1u:
								break;
							default:
								goto end_IL_005b;
							case 2u:
								goto IL_00fd;
							}
							break;
						}
						continue;
						end_IL_005b:
						break;
					}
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
								IL_00b5:
								int num5 = -683993527;
								while (true)
								{
									switch ((num2 = (uint)(num5 ^ -1059206755)) % 3)
									{
									case 1u:
										goto IL_0082;
									default:
										goto end_IL_0097;
									case 2u:
										break;
									case 0u:
										goto end_IL_0097;
									}
									goto IL_00b5;
									IL_0082:
									((IDisposable)process2).Dispose();
									num5 = ((int)num2 * -1529116777) ^ -77585415;
									continue;
									end_IL_0097:
									break;
								}
								break;
							}
						}
					}
					num3++;
					goto IL_00c3;
				}
				num = -211501745;
				goto IL_00c8;
				IL_00c3:
				num = -1725997564;
				goto IL_00c8;
				continue;
				end_IL_0115:
				break;
			}
		}
		finally
		{
			if (enumerator != null)
			{
				while (true)
				{
					IL_0158:
					int num6 = -339293043;
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)(num6 ^ -1059206755)) % 3)
						{
						case 1u:
							goto IL_0126;
						default:
							goto end_IL_013a;
						case 0u:
							break;
						case 2u:
							goto end_IL_013a;
						}
						goto IL_0158;
						IL_0126:
						enumerator.Dispose();
						num6 = (int)((num2 * 1810970263) ^ 0x4B6152B8);
						continue;
						end_IL_013a:
						break;
					}
					break;
				}
			}
		}
		Dictionary<ulong, double> dictionary = new Dictionary<ulong, double>();
		if (hashSet.Count == 0)
		{
			uint num2 = 644217724u;
			return null;
		}
		try
		{
			Dictionary<(ulong, string), double> dictionary2 = new Dictionary<(ulong, string), double>();
			ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher(_003CModule_003E.smethod_3<string>(741507584));
			try
			{
				ManagementObjectCollection.ManagementObjectEnumerator enumerator2 = managementObjectSearcher.Get().GetEnumerator();
				try
				{
					ulong item = default;
					double num8 = default;
					while (enumerator2.MoveNext())
					{
						ManagementObject managementObject = (ManagementObject)enumerator2.Current;
						ManagementObject managementObject2 = managementObject;
						try
						{
							Match match = Instance.Match((managementObject[_003CModule_003E.smethod_2<string>(583999642)] as string) ?? "");
							while (true)
							{
								IL_032b:
								int num7 = -96471471;
								while (true)
								{
									uint num2;
									switch ((num2 = (uint)(num7 ^ -1059206755)) % 8)
									{
									case 6u:
									{
										int num13;
										int num14;
										if (DrawingEngine(match.Groups[4].Value))
										{
											num13 = -1206540940;
											num14 = -1206540940;
										}
										else
										{
											num13 = -2013342722;
											num14 = -2013342722;
										}
										num7 = num13 ^ (int)(num2 * 29040878);
										continue;
									}
									case 5u:
										item = (Convert.ToUInt64(match.Groups[2].Value, 16) << 32) | Convert.ToUInt64(match.Groups[3].Value, 16);
										num7 = -1700875001;
										continue;
									case 4u:
									{
										int num11;
										int num12;
										if (!match.Success)
										{
											num11 = 1931594146;
											num12 = 1931594146;
										}
										else
										{
											num11 = 1513860964;
											num12 = 1513860964;
										}
										num7 = num11 ^ (int)(num2 * 2034950966);
										continue;
									}
									case 2u:
										num8 = Convert.ToDouble(managementObject[_003CModule_003E.smethod_3<string>(1469308085)] ?? ((object)0));
										num7 = -1948726242;
										continue;
									case 1u:
									{
										int num9;
										int num10;
										if (hashSet.Contains(int.Parse(match.Groups[1].Value)))
										{
											num9 = 661615894;
											num10 = 661615894;
										}
										else
										{
											num9 = 110558215;
											num10 = 110558215;
										}
										num7 = num9 ^ (int)(num2 * 402355325);
										continue;
									}
									case 0u:
										break;
									default:
										dictionary2[(item, match.Groups[4].Value)] = dictionary2.GetValueOrDefault((item, match.Groups[4].Value)) + num8;
										goto end_IL_02f9;
									case 7u:
										goto end_IL_02f9;
									}
									goto IL_032b;
									continue;
									end_IL_02f9:
									break;
								}
								break;
							}
						}
						finally
						{
							if (managementObject2 != null)
							{
								while (true)
								{
									IL_03b2:
									int num15 = -306844321;
									while (true)
									{
										uint num2;
										switch ((num2 = (uint)(num15 ^ -1059206755)) % 3)
										{
										case 1u:
											goto IL_037f;
										default:
											goto end_IL_0394;
										case 0u:
											break;
										case 2u:
											goto end_IL_0394;
										}
										goto IL_03b2;
										IL_037f:
										((IDisposable)managementObject2).Dispose();
										num15 = ((int)num2 * -1762631908) ^ 0x75E536DF;
										continue;
										end_IL_0394:
										break;
									}
									break;
								}
							}
						}
					}
				}
				finally
				{
					if (enumerator2 != null)
					{
						while (true)
						{
							IL_0401:
							int num16 = -1088860725;
							while (true)
							{
								uint num2;
								switch ((num2 = (uint)(num16 ^ -1059206755)) % 3)
								{
								case 1u:
									goto IL_03ce;
								default:
									goto end_IL_03e3;
								case 0u:
									break;
								case 2u:
									goto end_IL_03e3;
								}
								goto IL_0401;
								IL_03ce:
								((IDisposable)enumerator2).Dispose();
								num16 = ((int)num2 * -651944290) ^ -1825333997;
								continue;
								end_IL_03e3:
								break;
							}
							break;
						}
					}
				}
				using Dictionary<(ulong, string), double>.Enumerator enumerator3 = dictionary2.GetEnumerator();
				(ulong, string) key = default;
				double value = default;
				while (true)
				{
					IL_04ae:
					int num17;
					int num18;
					if (!enumerator3.MoveNext())
					{
						num17 = -329543783;
						num18 = -329543783;
					}
					else
					{
						num17 = -2054138753;
						num18 = -2054138753;
					}
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)(num17 ^ -1059206755)) % 5)
						{
						case 4u:
							enumerator3.Current.Deconstruct(out key, out value);
							num17 = -1719114235;
							continue;
						case 3u:
							num17 = -2054138753;
							continue;
						case 1u:
						{
							ulong item2 = key.Item1;
							double val = value;
							dictionary[item2] = Math.Max(dictionary.GetValueOrDefault(item2), val);
							num17 = ((int)num2 * -122379161) ^ 0x690DE9F1;
							continue;
						}
						default:
							goto end_IL_0479;
						case 0u:
							break;
						case 2u:
							goto end_IL_0479;
						}
						goto IL_04ae;
						continue;
						end_IL_0479:
						break;
					}
					break;
				}
			}
			finally
			{
				if (managementObjectSearcher != null)
				{
					while (true)
					{
						IL_0507:
						int num19 = -1342151749;
						while (true)
						{
							uint num2;
							switch ((num2 = (uint)(num19 ^ -1059206755)) % 3)
							{
							case 1u:
								goto IL_04d4;
							default:
								goto end_IL_04e9;
							case 0u:
								break;
							case 2u:
								goto end_IL_04e9;
							}
							goto IL_0507;
							IL_04d4:
							((IDisposable)managementObjectSearcher).Dispose();
							num19 = (int)((num2 * 930202764) ^ 0x4E58E325);
							continue;
							end_IL_04e9:
							break;
						}
						break;
					}
				}
			}
		}
		catch
		{
			Dictionary<ulong, double> result = default;
			while (true)
			{
				int num20 = -1462401528;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num20 ^ -1059206755)) % 3)
					{
					case 1u:
						goto IL_0514;
					case 0u:
						break;
					default:
						return result;
					}
					break;
					IL_0514:
					result = null;
					num20 = (int)((num2 * 904150545) ^ 0x2B9E3133);
				}
			}
		}
		return dictionary;
	}

	public static GpuUse Measure(IEnumerable<string>? processes = null)
	{
		object obj;
		if (processes != null)
		{
			obj = processes.ToArray();
			goto IL_000c;
		}
		goto IL_0049;
		IL_0049:
		int num = 559454619;
		goto IL_0028;
		IL_000c:
		string[] processes2 = (string[])obj;
		num = 365404198;
		goto IL_0028;
		IL_0028:
		while (true)
		{
			uint num2;
			switch ((num2 = (uint)(num ^ 0x23E9E278)) % 4)
			{
			case 3u:
				break;
			case 2u:
				SampleOnce(processes2);
				num = ((int)num2 * -1154739538) ^ 0x41CB2985;
				continue;
			case 0u:
				goto IL_0049;
			default:
			{
				Thread.Sleep(1500);
				GpuTally gpuTally = new GpuTally();
				gpuTally.Add(SampleOnce(processes2));
				return gpuTally.Result(Adapters());
			}
			}
			break;
		}
		obj = null;
		goto IL_000c;
	}

	static TacGpuUse()
	{
		while (true)
		{
			int num = -1922512432;
			while (true)
			{
				switch ((uint)(num ^ -589506063) % 4u)
				{
				case 1u:
					HyperVRenderProcesses = new string[3]
					{
						_003CModule_003E.smethod_6<string>(-1228327687),
						_003CModule_003E.smethod_4<string>(-1154794430),
						_003CModule_003E.smethod_3<string>(2137682188)
					};
					num = -1688817783;
					continue;
				case 0u:
					Instance = new Regex(_003CModule_003E.smethod_3<string>(852631347), RegexOptions.Compiled);
					num = -675522782;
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
