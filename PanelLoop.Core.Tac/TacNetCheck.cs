using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;

namespace PanelLoop.Core.Tac;

public static class TacNetCheck
{
	private struct Rect
	{
		public int Left;

		public int Top;

		public int Right;

		public int Bottom;
	}

	private delegate bool EnumProc(nint hwnd, nint lParam);

	public const string OfferLine = "NAT: DHCP offered IP address";

	public static readonly TimeSpan LateCheck = TimeSpan.FromSeconds(70.0);

	public static readonly TimeSpan Grace;

	public static readonly TimeSpan ConnectPatience;

	private const uint WmClose = 16u;

	private const uint GwOwner = 4u;

	private static string AutoRestartFile => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), _003CModule_003E.smethod_3<string>(739661763), _003CModule_003E.smethod_4<string>(-69243672));

	public static bool AutoRestart
	{
		get
		{
			bool result = default;
			try
			{
				int num;
				if (!File.Exists(AutoRestartFile))
				{
					num = 1;
					goto IL_002d;
				}
				goto IL_004e;
				IL_004e:
				int num2 = 994201250;
				goto IL_0033;
				IL_002d:
				result = (byte)num != 0;
				num2 = 1393810203;
				goto IL_0033;
				IL_0033:
				switch ((uint)(num2 ^ 0x5B7D9710) % 3u)
				{
				case 2u:
					break;
				default:
					goto end_IL_0000;
				case 0u:
					goto IL_004e;
				case 1u:
					goto end_IL_0000;
				}
				num = ((File.ReadAllText(AutoRestartFile).Trim() != _003CModule_003E.smethod_3<string>(1306272661)) ? 1 : 0);
				goto IL_002d;
				end_IL_0000:;
			}
			catch
			{
				result = true;
			}
			return result;
		}
		set
		{
			try
			{
				if (value)
				{
					goto IL_0003;
				}
				goto IL_0065;
				IL_0003:
				int num = -188552346;
				goto IL_003c;
				IL_003c:
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -1172807053)) % 6)
					{
					case 5u:
						break;
					case 2u:
						File.WriteAllText(AutoRestartFile, _003CModule_003E.smethod_2<string>(2001022014));
						num = -1122736524;
						continue;
					case 1u:
						File.Delete(AutoRestartFile);
						num = (int)((num2 * 1980505558) ^ 0x5E725939);
						continue;
					default:
						return;
					case 0u:
						goto IL_0065;
					case 3u:
						return;
					case 4u:
						return;
					}
					break;
				}
				goto IL_0003;
				IL_0065:
				Directory.CreateDirectory(Path.GetDirectoryName(AutoRestartFile));
				num = -368914099;
				goto IL_003c;
			}
			catch
			{
			}
		}
	}

	public static bool Offline(TacEnvironment env, DateTime? bootedAt)
	{
		if (bootedAt.HasValue)
		{
			DateTime valueOrDefault3 = default;
			DateTime valueOrDefault2 = default;
			DateTime? dateTime = default;
			string text = default;
			bool result = default;
			while (true)
			{
				int num = 1424758332;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ 0x2717A6ED)) % 8)
					{
					case 4u:
						break;
					case 2u:
						goto IL_003b;
					case 1u:
						valueOrDefault3 = bootedAt.GetValueOrDefault();
						num = ((int)num2 * -1485662962) ^ -2065507845;
						continue;
					case 0u:
					{
						int num16;
						int num17;
						if (DateTime.Now - valueOrDefault3 < Grace)
						{
							num16 = -1047452880;
							num17 = -1047452880;
						}
						else
						{
							num16 = -1272661879;
							num17 = -1272661879;
						}
						num = num16 ^ (int)(num2 * 1830556467);
						continue;
					}
					case 6u:
						goto end_IL_00b4;
					case 3u:
						return false;
					default:
						try
						{
							string path = Path.Combine(env.Root, _003CModule_003E.smethod_5<string>(1856453029), _003CModule_003E.smethod_4<string>(-297784349), _003CModule_003E.smethod_4<string>(-1248194079));
							if (File.Exists(path))
							{
								goto IL_0182;
							}
							goto IL_01b5;
							IL_0182:
							int num3 = 1726583865;
							goto IL_0187;
							IL_0187:
							while (true)
							{
								switch ((num2 = (uint)(num3 ^ 0x2717A6ED)) % 7)
								{
								case 6u:
									num3 = (int)((num2 * 1192687768) ^ 0xC30FAD0);
									continue;
								case 5u:
								{
									dateTime = env.VmStartTime();
									int num14;
									int num15;
									if (dateTime.HasValue)
									{
										num14 = -1612206973;
										num15 = -1612206973;
									}
									else
									{
										num14 = -1037441569;
										num15 = -1037441569;
									}
									num3 = num14 ^ ((int)num2 * -958515995);
									continue;
								}
								case 3u:
									valueOrDefault2 = dateTime.GetValueOrDefault();
									num3 = ((int)num2 * -2100021320) ^ -1778336406;
									continue;
								case 0u:
									break;
								case 4u:
									goto IL_01b5;
								default:
								{
									FileStream fileStream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
									try
									{
										StreamReader streamReader = new StreamReader(fileStream, Encoding.UTF8);
										try
										{
											dateTime = LogStart(streamReader.ReadLine());
											while (true)
											{
												IL_0323:
												int num4 = 604354741;
												while (true)
												{
													switch ((num2 = (uint)(num4 ^ 0x2717A6ED)) % 11)
													{
													case 10u:
													{
														DateTime valueOrDefault = dateTime.GetValueOrDefault();
														int num9;
														int num10;
														if (Math.Abs((valueOrDefault - valueOrDefault2).TotalMinutes) <= 2.0)
														{
															num9 = 1412186930;
															num10 = 1412186930;
														}
														else
														{
															num9 = 1682821664;
															num10 = 1682821664;
														}
														num4 = num9 ^ ((int)num2 * -251509117);
														continue;
													}
													case 9u:
														text = streamReader.ReadLine();
														num4 = 277505977;
														continue;
													case 8u:
													{
														int num7;
														int num8;
														if (text != null)
														{
															num7 = -1226288192;
															num8 = -1226288192;
														}
														else
														{
															num7 = -1709420088;
															num8 = -1709420088;
														}
														num4 = num7 ^ ((int)num2 * -4151045);
														continue;
													}
													case 5u:
														result = false;
														num4 = ((int)num2 * -1989152468) ^ 0x31F4699D;
														continue;
													case 4u:
													{
														int num11;
														if (text.Contains(_003CModule_003E.smethod_3<string>(550521939), StringComparison.Ordinal))
														{
															num4 = 910138359;
															num11 = 910138359;
														}
														else
														{
															num4 = 1750491964;
															num11 = 1750491964;
														}
														continue;
													}
													case 3u:
													{
														int num5;
														int num6;
														if (dateTime.HasValue)
														{
															num5 = 1016645039;
															num6 = 1016645039;
														}
														else
														{
															num5 = 2119557942;
															num6 = 2119557942;
														}
														num4 = num5 ^ ((int)num2 * -1077174263);
														continue;
													}
													case 1u:
														result = true;
														num4 = 1024107409;
														continue;
													default:
														goto end_IL_02e4;
													case 0u:
														break;
													case 2u:
														goto end_IL_02e4;
													case 6u:
														result = false;
														goto end_IL_02e4;
													case 7u:
														goto end_IL_02e4;
													}
													goto IL_0323;
													continue;
													end_IL_02e4:
													break;
												}
												break;
											}
										}
										finally
										{
											if (streamReader != null)
											{
												while (true)
												{
													IL_0375:
													int num12 = 1143491304;
													while (true)
													{
														switch ((num2 = (uint)(num12 ^ 0x2717A6ED)) % 3)
														{
														case 1u:
															goto IL_0342;
														default:
															goto end_IL_0357;
														case 0u:
															break;
														case 2u:
															goto end_IL_0357;
														}
														goto IL_0375;
														IL_0342:
														((IDisposable)streamReader).Dispose();
														num12 = ((int)num2 * -890641839) ^ -1522261403;
														continue;
														end_IL_0357:
														break;
													}
													break;
												}
											}
										}
									}
									finally
									{
										if (fileStream != null)
										{
											while (true)
											{
												IL_03b4:
												int num13 = 196388550;
												while (true)
												{
													switch ((num2 = (uint)(num13 ^ 0x2717A6ED)) % 3)
													{
													case 1u:
														goto IL_0382;
													default:
														goto end_IL_0396;
													case 0u:
														break;
													case 2u:
														goto end_IL_0396;
													}
													goto IL_03b4;
													IL_0382:
													((IDisposable)fileStream).Dispose();
													num13 = ((int)num2 * -1044394085) ^ 0xEB01437;
													continue;
													end_IL_0396:
													break;
												}
												break;
											}
										}
									}
									goto end_IL_00f0;
								}
								case 2u:
									goto end_IL_00f0;
								}
								break;
							}
							goto IL_0182;
							IL_01b5:
							result = false;
							num3 = 1831352390;
							goto IL_0187;
							end_IL_00f0:;
						}
						catch
						{
							result = false;
						}
						return result;
					case 5u:
						goto end_IL_00e6;
					}
					int num18;
					if (TacEnvironment.AnyProcess(_003CModule_003E.smethod_4<string>(-1154794430)))
					{
						num = 1418101750;
						num18 = 1418101750;
					}
					else
					{
						num = 428583455;
						num18 = 428583455;
					}
					continue;
					IL_003b:
					int num19;
					if (TacEnvironment.AnyProcess(_003CModule_003E.smethod_5<string>(-761172029)))
					{
						num = 1233048082;
						num19 = 1233048082;
					}
					else
					{
						num = 1418101750;
						num19 = 1418101750;
					}
					continue;
					end_IL_00b4:
					break;
				}
				continue;
				end_IL_00e6:
				break;
			}
		}
		return false;
	}

	internal static bool NetFailed(IEnumerable<string> lines)
	{
		bool result = false;
		IEnumerator<string> enumerator = lines.GetEnumerator();
		try
		{
			string current = default;
			while (true)
			{
				IL_00f7:
				int num;
				int num2;
				if (!enumerator.MoveNext())
				{
					num = -1653565057;
					num2 = -1653565057;
				}
				else
				{
					num = -833809683;
					num2 = -833809683;
				}
				while (true)
				{
					uint num3;
					switch ((num3 = (uint)(num ^ -1905691636)) % 8)
					{
					case 7u:
						num = ((int)num3 * -153842996) ^ 0x2F816325;
						continue;
					case 6u:
						result = false;
						num = (int)((num3 * 54142951) ^ 0x63D35759);
						continue;
					case 4u:
						result = true;
						num = (int)((num3 * 1456885720) ^ 0x570EDD91);
						continue;
					case 2u:
						num = -833809683;
						continue;
					case 1u:
					{
						current = enumerator.Current;
						int num5;
						if (current.Contains(_003CModule_003E.smethod_4<string>(-2112581696), StringComparison.Ordinal))
						{
							num = -405692926;
							num5 = -405692926;
						}
						else
						{
							num = -342662172;
							num5 = -342662172;
						}
						continue;
					}
					case 0u:
					{
						int num4;
						if (!current.Contains(_003CModule_003E.smethod_6<string>(-1626607383), StringComparison.Ordinal))
						{
							num = -439099919;
							num4 = -439099919;
						}
						else
						{
							num = -1051559320;
							num4 = -1051559320;
						}
						continue;
					}
					default:
						goto end_IL_00b7;
					case 5u:
						break;
					case 3u:
						goto end_IL_00b7;
					}
					goto IL_00f7;
					continue;
					end_IL_00b7:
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
					IL_013b:
					int num6 = -905738502;
					while (true)
					{
						uint num3;
						switch ((num3 = (uint)(num6 ^ -1905691636)) % 3)
						{
						case 2u:
							goto IL_010b;
						default:
							goto end_IL_011e;
						case 0u:
							break;
						case 1u:
							goto end_IL_011e;
						}
						goto IL_013b;
						IL_010b:
						enumerator.Dispose();
						num6 = ((int)num3 * -168151329) ^ 0x7D7917A2;
						continue;
						end_IL_011e:
						break;
					}
					break;
				}
			}
		}
		return result;
	}

	internal static bool GiveUpConnecting(TimeSpan connecting, bool netFailed)
	{
		if (netFailed)
		{
			return connecting >= ConnectPatience;
		}
		return false;
	}

	internal static DateTime? LogStart(string? line)
	{
		Match match = Regex.Match(line ?? "", _003CModule_003E.smethod_3<string>(484783737));
		if (match.Success)
		{
			goto IL_0068;
		}
		goto IL_0090;
		IL_0090:
		DateTime? result = null;
		int num = -1065729144;
		goto IL_006d;
		IL_006d:
		DateTime result2 = default;
		while (true)
		{
			switch ((uint)(num ^ -1669838984) % 5u)
			{
			case 4u:
				break;
			case 2u:
				goto end_IL_006d;
			case 0u:
				goto IL_0090;
			default:
				return result2.ToLocalTime();
			case 3u:
				return result;
			}
			int num2;
			if (!DateTime.TryParseExact(match.Groups[1].Value, _003CModule_003E.smethod_3<string>(1051394635), CultureInfo.InvariantCulture, DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal, out result2))
			{
				num = -373392343;
				num2 = -373392343;
			}
			else
			{
				num = -311520216;
				num2 = -311520216;
			}
			continue;
			end_IL_006d:
			break;
		}
		goto IL_0068;
		IL_0068:
		num = -1938905469;
		goto IL_006d;
	}

	internal static DateTime? BootedAt(IEnumerable<string> lines, DateTime? vmStart)
	{
		DateTime? result = null;
		IEnumerator<string> enumerator = lines.GetEnumerator();
		try
		{
			DateTime valueOrDefault = default;
			DateTime? dateTime = default;
			string current = default;
			while (true)
			{
				IL_01bf:
				int num;
				int num2;
				if (!enumerator.MoveNext())
				{
					num = -1433832572;
					num2 = -1433832572;
				}
				else
				{
					num = -1367453057;
					num2 = -1367453057;
				}
				while (true)
				{
					uint num3;
					switch ((num3 = (uint)(num ^ -1700945647)) % 11)
					{
					case 10u:
						num = -1367453057;
						continue;
					case 9u:
						result = valueOrDefault;
						num = -835225723;
						continue;
					case 8u:
					{
						valueOrDefault = dateTime.GetValueOrDefault();
						int num6;
						int num7;
						if (!vmStart.HasValue)
						{
							num6 = -2079948650;
							num7 = -2079948650;
						}
						else
						{
							num6 = -361547739;
							num7 = -361547739;
						}
						num = num6 ^ (int)(num3 * 1439533743);
						continue;
					}
					case 7u:
						current = enumerator.Current;
						num = -2074603701;
						continue;
					case 6u:
					{
						int num11;
						if (current.Contains(_003CModule_003E.smethod_6<string>(-674012252), StringComparison.Ordinal))
						{
							num = -1251697338;
							num11 = -1251697338;
						}
						else
						{
							num = -835225723;
							num11 = -835225723;
						}
						continue;
					}
					case 5u:
					{
						int num8;
						if (!current.Contains(_003CModule_003E.smethod_6<string>(-980471837), StringComparison.Ordinal))
						{
							num = -484880439;
							num8 = -484880439;
						}
						else
						{
							num = -917925891;
							num8 = -917925891;
						}
						continue;
					}
					case 4u:
					{
						dateTime = LineTime(current);
						int num9;
						int num10;
						if (dateTime.HasValue)
						{
							num9 = -1714345670;
							num10 = -1714345670;
						}
						else
						{
							num9 = -780598816;
							num10 = -780598816;
						}
						num = num9 ^ (int)(num3 * 1593077155);
						continue;
					}
					case 3u:
					{
						int num4;
						int num5;
						if (!(valueOrDefault >= vmStart.Value.AddSeconds(-5.0)))
						{
							num4 = -40589035;
							num5 = -40589035;
						}
						else
						{
							num4 = -97338028;
							num5 = -97338028;
						}
						num = num4 ^ ((int)num3 * -1974598760);
						continue;
					}
					case 2u:
						result = null;
						num = (int)((num3 * 568844839) ^ 0x17840A71);
						continue;
					default:
						goto end_IL_0171;
					case 1u:
						break;
					case 0u:
						goto end_IL_0171;
					}
					goto IL_01bf;
					continue;
					end_IL_0171:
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
					IL_0205:
					int num12 = -392436638;
					while (true)
					{
						uint num3;
						switch ((num3 = (uint)(num12 ^ -1700945647)) % 3)
						{
						case 1u:
							goto IL_01d3;
						default:
							goto end_IL_01e7;
						case 0u:
							break;
						case 2u:
							goto end_IL_01e7;
						}
						goto IL_0205;
						IL_01d3:
						enumerator.Dispose();
						num12 = (int)((num3 * 110166918) ^ 0x4A60775C);
						continue;
						end_IL_01e7:
						break;
					}
					break;
				}
			}
		}
		return result;
	}

	internal static DateTime? LineTime(string line)
	{
		if (line.Length >= 18)
		{
			goto IL_00b0;
		}
		goto IL_00f0;
		IL_00b0:
		int num = 1047074118;
		goto IL_00c2;
		IL_00c2:
		DateTime dateTime = default;
		DateTime now = default;
		DateTime result2 = default;
		DateTime? result = default;
		while (true)
		{
			uint num2;
			DateTime value;
			switch ((num2 = (uint)(num ^ 0x2B59B92B)) % 7)
			{
			case 6u:
				dateTime = new DateTime(now.Year, result2.Month, result2.Day, result2.Hour, result2.Minute, result2.Second, result2.Millisecond);
				if (!(dateTime > now.AddDays(1.0)))
				{
					num = (int)(num2 * 1576653207) ^ -1507943983;
					continue;
				}
				value = dateTime.AddYears(-1);
				goto IL_010c;
			case 4u:
				break;
			case 2u:
				goto end_IL_00c2;
			case 1u:
				now = DateTime.Now;
				num = 2020953725;
				continue;
			case 5u:
				goto IL_00f0;
			case 0u:
				return result;
			default:
				{
					value = dateTime;
					goto IL_010c;
				}
				IL_010c:
				return value;
			}
			int num3;
			if (DateTime.TryParseExact(line.Substring(0, 18), _003CModule_003E.smethod_4<string>(-1897569088), CultureInfo.InvariantCulture, DateTimeStyles.None, out result2))
			{
				num = 1204512527;
				num3 = 1204512527;
			}
			else
			{
				num = 81430643;
				num3 = 81430643;
			}
			continue;
			end_IL_00c2:
			break;
		}
		goto IL_00b0;
		IL_00f0:
		result = null;
		num = 118923367;
		goto IL_00c2;
	}

	public static int CloseAppWindows()
	{
		int num = 0;
		using (List<nint>.Enumerator enumerator = AppWindows().GetEnumerator())
		{
			while (true)
			{
				IL_009c:
				int num2;
				int num3;
				if (!enumerator.MoveNext())
				{
					num2 = 1569937537;
					num3 = 1569937537;
				}
				else
				{
					num2 = 2065803773;
					num3 = 2065803773;
				}
				while (true)
				{
					uint num4;
					switch ((num4 = (uint)(num2 ^ 0x2C0587D7)) % 5)
					{
					case 4u:
						num++;
						num2 = ((int)num4 * -1880019846) ^ 0x7D49F32C;
						continue;
					case 1u:
					{
						int num5;
						if (PostMessage(enumerator.Current, 16u, IntPtr.Zero, IntPtr.Zero))
						{
							num2 = 2014184955;
							num5 = 2014184955;
						}
						else
						{
							num2 = 1510894548;
							num5 = 1510894548;
						}
						continue;
					}
					case 0u:
						num2 = 2065803773;
						continue;
					default:
						goto end_IL_006b;
					case 3u:
						break;
					case 2u:
						goto end_IL_006b;
					}
					goto IL_009c;
					continue;
					end_IL_006b:
					break;
				}
				break;
			}
		}
		return num;
	}

	public static int AppWindowCount()
	{
		return AppWindows().Count;
	}

	private static List<nint> AppWindows()
	{
		Process[] processesByName = default;
		int num3 = default;
		List<nint> found = default;
		while (true)
		{
			int num = -1466907044;
			while (true)
			{
				int num4;
				uint num2;
				switch ((num2 = (uint)(num ^ -1885900716)) % 5)
				{
				case 3u:
					processesByName = Process.GetProcessesByName(_003CModule_003E.smethod_5<string>(-1366735066));
					num3 = 0;
					num = -1084755382;
					continue;
				case 1u:
					found = new List<nint>();
					num = ((int)num2 * -342535521) ^ -1794819568;
					continue;
				case 2u:
					break;
				case 0u:
					if (num3 >= processesByName.Length)
					{
						num4 = -1388604617;
						goto IL_00ec;
					}
					goto default;
				default:
					{
						Process process = processesByName[num3];
						Process process2 = process;
						try
						{
							uint pid = (uint)process.Id;
							EnumWindows((nint h, nint _) =>
							{
								GetWindowThreadProcessId(h, out var pid2);
								StringBuilder stringBuilder = default;
								Rect rect = default;
								while (true)
								{
									int num6 = -631695437;
									while (true)
									{
										uint num7;
										switch ((num7 = (uint)(num6 ^ -526064314)) % 14)
										{
										case 13u:
										{
											int num12;
											int num13;
											if (pid2 != pid)
											{
												num12 = 620360790;
												num13 = 620360790;
											}
											else
											{
												num12 = 1878598972;
												num13 = 1878598972;
											}
											num6 = num12 ^ ((int)num7 * -1281694842);
											continue;
										}
										case 12u:
										{
											int num10;
											int num11;
											if (!IsWindowVisible(h))
											{
												num10 = -150307188;
												num11 = -150307188;
											}
											else
											{
												num10 = -673668607;
												num11 = -673668607;
											}
											num6 = num10 ^ ((int)num7 * -1387967191);
											continue;
										}
										case 11u:
											found.Add(h);
											num6 = -1942216271;
											continue;
										case 9u:
											stringBuilder = new StringBuilder(256);
											num6 = -321021870;
											continue;
										case 8u:
										{
											int num14;
											int num15;
											if (rect.Right - rect.Left >= 300)
											{
												num14 = -560928588;
												num15 = -560928588;
											}
											else
											{
												num14 = -1042119903;
												num15 = -1042119903;
											}
											num6 = num14 ^ (int)(num7 * 1467144595);
											continue;
										}
										case 7u:
										{
											int num18;
											int num19;
											if (GetWindow(h, 4u) == IntPtr.Zero)
											{
												num18 = 301717491;
												num19 = 301717491;
											}
											else
											{
												num18 = 323525018;
												num19 = 323525018;
											}
											num6 = num18 ^ ((int)num7 * -442304922);
											continue;
										}
										case 6u:
										{
											int num20;
											int num21;
											if (stringBuilder.Length != 0)
											{
												num20 = -1691482309;
												num21 = -1691482309;
											}
											else
											{
												num20 = -1378769459;
												num21 = -1378769459;
											}
											num6 = num20 ^ ((int)num7 * -1547044597);
											continue;
										}
										case 4u:
											GetWindowText(h, stringBuilder, stringBuilder.Capacity);
											num6 = ((int)num7 * -1272866867) ^ 0xA6C1656;
											continue;
										case 3u:
										{
											int num16;
											int num17;
											if (!GetWindowRect(h, out rect))
											{
												num16 = -1292975338;
												num17 = -1292975338;
											}
											else
											{
												num16 = -1784956847;
												num17 = -1784956847;
											}
											num6 = num16 ^ ((int)num7 * -1958888537);
											continue;
										}
										case 2u:
										{
											int num8;
											int num9;
											if (rect.Bottom - rect.Top >= 250)
											{
												num8 = -776451821;
												num9 = -776451821;
											}
											else
											{
												num8 = -1181171171;
												num9 = -1181171171;
											}
											num6 = num8 ^ ((int)num7 * -1666894010);
											continue;
										}
										case 0u:
											break;
										default:
											return true;
										case 5u:
											return true;
										case 10u:
											return true;
										}
										break;
									}
								}
							}, IntPtr.Zero);
						}
						finally
						{
							if (process2 != null)
							{
								while (true)
								{
									IL_00d3:
									int num5 = -1973877098;
									while (true)
									{
										switch ((num2 = (uint)(num5 ^ -1885900716)) % 3)
										{
										case 1u:
											goto IL_00a0;
										default:
											goto end_IL_00b5;
										case 2u:
											break;
										case 0u:
											goto end_IL_00b5;
										}
										goto IL_00d3;
										IL_00a0:
										((IDisposable)process2).Dispose();
										num5 = ((int)num2 * -1555941369) ^ -390111070;
										continue;
										end_IL_00b5:
										break;
									}
									break;
								}
							}
						}
						num3++;
						goto IL_010a;
					}
					IL_010a:
					num4 = -419456580;
					goto IL_00ec;
					IL_00ec:
					switch ((num2 = (uint)(num4 ^ -1885900716)) % 3)
					{
					case 2u:
						break;
					case 0u:
						goto IL_010a;
					default:
						return found;
					}
					goto case 0u;
				}
				break;
			}
		}
	}

	[DllImport("user32.dll")]
	private static extern bool EnumWindows(EnumProc proc, nint lParam);

	[DllImport("user32.dll")]
	private static extern uint GetWindowThreadProcessId(nint hwnd, out uint pid);

	[DllImport("user32.dll")]
	private static extern bool IsWindowVisible(nint hwnd);

	[DllImport("user32.dll")]
	private static extern nint GetWindow(nint hwnd, uint cmd);

	[DllImport("user32.dll")]
	private static extern bool GetWindowRect(nint hwnd, out Rect rect);

	[DllImport("user32.dll", CharSet = CharSet.Unicode)]
	private static extern int GetWindowText(nint hwnd, StringBuilder text, int max);

	[DllImport("user32.dll")]
	private static extern bool PostMessage(nint hwnd, uint msg, nint wParam, nint lParam);

	static TacNetCheck()
	{
		while (true)
		{
			int num = 1229487283;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x5FF84416)) % 3)
				{
				case 2u:
					goto IL_0015;
				default:
					return;
				case 0u:
					break;
				case 1u:
					return;
				}
				break;
				IL_0015:
				Grace = TimeSpan.FromSeconds(25.0);
				ConnectPatience = TimeSpan.FromSeconds(15.0);
				num = ((int)num2 * -744947218) ^ -888058307;
			}
		}
	}
}
