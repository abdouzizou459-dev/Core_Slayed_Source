using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using Microsoft.Win32;

namespace PanelLoop.Core.Tac;

public static class TacStore
{
	private delegate bool EnumProc(nint hwnd, nint lParam);

	public static readonly Version KeepsAndroidFrom = new Version(7, 0, 150, 0);

	private const string CloseOptionKey = "Software\\Tencent\\GameLoop\\Settings\\GameLoopSettings";

	private const string CloseOptionValue = "AppStoreCloseOption";

	private const uint WmClose = 16u;

	private static string MarketFile => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), _003CModule_003E.smethod_3<string>(739661763), _003CModule_003E.smethod_3<string>(-1595437332));

	public static bool MarketOn
	{
		get
		{
			bool result = default;
			try
			{
				int num;
				if (!File.Exists(MarketFile))
				{
					num = 1;
					goto IL_002d;
				}
				goto IL_004e;
				IL_004e:
				int num2 = 128791655;
				goto IL_0033;
				IL_002d:
				result = (byte)num != 0;
				num2 = 997943805;
				goto IL_0033;
				IL_0033:
				switch ((uint)(num2 ^ 0x1CC6D0CA) % 3u)
				{
				case 1u:
					break;
				default:
					goto end_IL_0000;
				case 2u:
					goto IL_004e;
				case 0u:
					goto end_IL_0000;
				}
				num = ((File.ReadAllText(MarketFile).Trim() != _003CModule_003E.smethod_2<string>(2001022014)) ? 1 : 0);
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
					goto IL_001e;
				}
				goto IL_0048;
				IL_001e:
				int num = 1686627227;
				goto IL_0023;
				IL_0023:
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ 0x16340747)) % 5)
					{
					case 1u:
						File.Delete(MarketFile);
						num = (int)((num2 * 261022624) ^ 0x6D5E7216);
						continue;
					case 0u:
						break;
					case 4u:
						goto IL_0048;
					default:
						File.WriteAllText(MarketFile, _003CModule_003E.smethod_5<string>(298653300));
						return;
					case 3u:
						return;
					}
					break;
				}
				goto IL_001e;
				IL_0048:
				Directory.CreateDirectory(Path.GetDirectoryName(MarketFile));
				num = 976149108;
				goto IL_0023;
			}
			catch
			{
			}
		}
	}

	public static bool KeepsAndroid(TacEnvironment env)
	{
		return KeepsAndroid(env.Version);
	}

	internal static bool KeepsAndroid(string version)
	{
		if (Version.TryParse(version, out Version result))
		{
			return result >= KeepsAndroidFrom;
		}
		return false;
	}

	public static bool IsOpen()
	{
		return TacEnvironment.AnyProcess(_003CModule_003E.smethod_2<string>(-105545092));
	}

	public static bool Close(Action<string>? log, int waitMs = 10000)
	{
		if (!IsOpen())
		{
			goto IL_0098;
		}
		goto IL_00fd;
		IL_0098:
		int num = -1802054583;
		goto IL_00af;
		IL_00af:
		long? num4 = default;
		long num5 = default;
		long? num3 = default;
		while (true)
		{
			uint num2;
			switch ((num2 = (uint)(num ^ -2118261820)) % 11)
			{
			case 10u:
				log(_003CModule_003E.smethod_3<string>(215519125));
				num = -970249152;
				continue;
			case 9u:
				num4 = ReadCloseOption();
				num = -1976165640;
				continue;
			case 8u:
			{
				int num6;
				int num7;
				if (log == null)
				{
					num6 = 2034663736;
					num7 = 2034663736;
				}
				else
				{
					num6 = 366699906;
					num7 = 366699906;
				}
				num = num6 ^ (int)(num2 * 1386209800);
				continue;
			}
			case 7u:
				num5 = 1L;
				num = ((int)num2 * -395326018) ^ -1760511185;
				continue;
			case 5u:
				TacLog.Write(_003CModule_003E.smethod_3<string>(-133524526));
				num = -893459324;
				continue;
			case 2u:
				break;
			case 1u:
				num3 = num4;
				num = ((int)num2 * -298701945) ^ -1245811537;
				continue;
			case 4u:
				goto IL_00fd;
			default:
				goto IL_0109;
			case 3u:
				return false;
			case 6u:
				return true;
			}
			break;
		}
		goto IL_0098;
		IL_00fd:
		int num8;
		if (!CanAsk())
		{
			num = -907667925;
			num8 = -907667925;
		}
		else
		{
			num = -1119579554;
			num8 = -1119579554;
		}
		goto IL_00af;
		IL_0109:
		bool flag = num3 != num5;
		bool result = default;
		try
		{
			if (flag)
			{
				goto IL_0198;
			}
			goto IL_01da;
			IL_0198:
			int num9 = -868336920;
			goto IL_019d;
			IL_019d:
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num9 ^ -2118261820)) % 7)
				{
				case 6u:
					log(_003CModule_003E.smethod_3<string>(-1802012496));
					num9 = -2082643941;
					continue;
				case 5u:
					WriteCloseOption(1L);
					Thread.Sleep(1500);
					num9 = ((int)num2 * -1648316136) ^ -1199601869;
					continue;
				case 4u:
				{
					int num10;
					int num11;
					if (log == null)
					{
						num10 = -1357895993;
						num11 = -1357895993;
					}
					else
					{
						num10 = -1333191797;
						num11 = -1333191797;
					}
					num9 = num10 ^ ((int)num2 * -1967527595);
					continue;
				}
				case 2u:
					break;
				default:
					goto end_IL_011f;
				case 0u:
					goto IL_01da;
				case 1u:
					goto end_IL_011f;
				case 3u:
					result = true;
					return result;
				}
				break;
			}
			goto IL_0198;
			IL_01da:
			int num12;
			if (!Ask(waitMs))
			{
				num9 = -1837324772;
				num12 = -1837324772;
			}
			else
			{
				num9 = -343238488;
				num12 = -343238488;
			}
			goto IL_019d;
			end_IL_011f:;
		}
		finally
		{
			if (flag)
			{
				while (true)
				{
					IL_022e:
					int num13 = -86929594;
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)(num13 ^ -2118261820)) % 3)
						{
						case 1u:
							goto IL_01f6;
						default:
							goto end_IL_0210;
						case 2u:
							break;
						case 0u:
							goto end_IL_0210;
						}
						goto IL_022e;
						IL_01f6:
						WriteCloseOption(num4.GetValueOrDefault());
						num13 = ((int)num2 * -40017185) ^ -1244256594;
						continue;
						end_IL_0210:
						break;
					}
					break;
				}
			}
		}
		if (log != null)
		{
			while (true)
			{
				int num14 = -172921973;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num14 ^ -2118261820)) % 4)
					{
					case 3u:
						log(_003CModule_003E.smethod_6<string>(1954881063));
						num14 = -461942991;
						continue;
					case 0u:
						break;
					default:
						return result;
					case 1u:
						goto end_IL_0272;
					}
					break;
				}
				continue;
				end_IL_0272:
				break;
			}
		}
		TacLog.Write(_003CModule_003E.smethod_6<string>(478138401) + (HasWindow() ? "" : _003CModule_003E.smethod_5<string>(-980452683)));
		return !IsOpen();
	}

	public static bool CanAsk()
	{
		Process[] processesByName = Process.GetProcessesByName(_003CModule_003E.smethod_6<string>(-1726098103));
		int num3 = default;
		bool result = default;
		while (true)
		{
			int num = 1094476762;
			while (true)
			{
				int num4;
				uint num2;
				switch ((num2 = (uint)(num ^ 0x73F673BB)) % 4)
				{
				case 1u:
					goto IL_0012;
				case 3u:
					break;
				case 0u:
					if (num3 >= processesByName.Length)
					{
						num4 = 515982261;
						goto IL_00f1;
					}
					goto default;
				default:
					{
						Process process = processesByName[num3];
						Process process2 = process;
						try
						{
							if (!TacRights.MayMessage(process.Id))
							{
								while (true)
								{
									IL_0090:
									int num5 = 1825182446;
									while (true)
									{
										switch ((num2 = (uint)(num5 ^ 0x73F673BB)) % 4)
										{
										case 1u:
											goto IL_005d;
										default:
											goto end_IL_006e;
										case 3u:
											break;
										case 2u:
											goto end_IL_006e;
										case 0u:
											goto IL_0127;
										}
										goto IL_0090;
										IL_005d:
										result = false;
										num5 = ((int)num2 * -846879061) ^ -828454648;
										continue;
										end_IL_006e:
										break;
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
							if (process2 != null)
							{
								while (true)
								{
									IL_00d8:
									int num6 = 250844907;
									while (true)
									{
										switch ((num2 = (uint)(num6 ^ 0x73F673BB)) % 3)
										{
										case 1u:
											goto IL_00a6;
										default:
											goto end_IL_00ba;
										case 0u:
											break;
										case 2u:
											goto end_IL_00ba;
										}
										goto IL_00d8;
										IL_00a6:
										((IDisposable)process2).Dispose();
										num6 = (int)((num2 * 892195495) ^ 0x37EFC48F);
										continue;
										end_IL_00ba:
										break;
									}
									break;
								}
							}
						}
						num3++;
						goto IL_0113;
					}
					IL_00f1:
					switch ((num2 = (uint)(num4 ^ 0x73F673BB)) % 4)
					{
					case 3u:
						break;
					case 0u:
						goto IL_0113;
					case 2u:
						return true;
					default:
						goto IL_0127;
					}
					goto case 0u;
					IL_0127:
					return result;
					IL_0113:
					num4 = 503214796;
					goto IL_00f1;
				}
				break;
				IL_0012:
				num3 = 0;
				num = (int)(num2 * 1317677498) ^ -2025309051;
			}
		}
	}

	public static bool HasWindow()
	{
		Process[] processesByName = Process.GetProcessesByName(_003CModule_003E.smethod_6<string>(-1726098103));
		Process process2 = default;
		int num3 = default;
		bool result = default;
		while (true)
		{
			int num = 1755476820;
			while (true)
			{
				int num5;
				uint num2;
				switch ((num2 = (uint)(num ^ 0x334338C5)) % 5)
				{
				case 4u:
					process2 = processesByName[num3];
					num = 1717218932;
					continue;
				default:
				{
					Process process = process2;
					try
					{
						if (MainWindows((uint)process2.Id).Count > 0)
						{
							num2 = 1351405754u;
							result = true;
							return result;
						}
					}
					finally
					{
						if (process != null)
						{
							while (true)
							{
								IL_0080:
								int num4 = 658153396;
								while (true)
								{
									switch ((num2 = (uint)(num4 ^ 0x334338C5)) % 3)
									{
									case 1u:
										goto IL_004e;
									default:
										goto end_IL_0062;
									case 2u:
										break;
									case 0u:
										goto end_IL_0062;
									}
									goto IL_0080;
									IL_004e:
									((IDisposable)process).Dispose();
									num4 = (int)((num2 * 1759580019) ^ 0x19F07A53);
									continue;
									end_IL_0062:
									break;
								}
								break;
							}
						}
					}
					num3++;
					goto IL_00bb;
				}
				case 0u:
					if (num3 < processesByName.Length)
					{
						goto case 4u;
					}
					num5 = 1848020157;
					goto IL_0099;
				case 1u:
					num3 = 0;
					num = (int)(num2 * 1571784344) ^ -188105524;
					continue;
				case 3u:
					break;
					IL_00bb:
					num5 = 674136448;
					goto IL_0099;
					IL_0099:
					switch ((num2 = (uint)(num5 ^ 0x334338C5)) % 4)
					{
					case 1u:
						break;
					case 2u:
						goto IL_00bb;
					case 0u:
						return false;
					default:
						return result;
					}
					goto case 0u;
				}
				break;
			}
		}
	}

	private static bool Ask(int waitMs)
	{
		int num = 0;
		Process[] processesByName = default;
		int num8 = default;
		Process process2 = default;
		Stopwatch stopwatch = default;
		while (true)
		{
			int num2 = -456984674;
			while (true)
			{
				uint num3;
				int num9;
				switch ((num3 = (uint)(num2 ^ -1953381507)) % 4)
				{
				case 3u:
					processesByName = Process.GetProcessesByName(_003CModule_003E.smethod_2<string>(-105545092));
					num8 = 0;
					goto IL_00f1;
				case 0u:
					goto IL_00fa;
				default:
				{
					Process process = process2;
					try
					{
						using List<nint>.Enumerator enumerator = MainWindows((uint)process2.Id).GetEnumerator();
						while (true)
						{
							IL_01b4:
							int num4;
							int num5;
							if (enumerator.MoveNext())
							{
								num4 = -161973447;
								num5 = -161973447;
							}
							else
							{
								num4 = -1070417614;
								num5 = -1070417614;
							}
							while (true)
							{
								switch ((num3 = (uint)(num4 ^ -1953381507)) % 5)
								{
								case 3u:
								{
									int num6;
									if (PostMessage(enumerator.Current, 16u, IntPtr.Zero, IntPtr.Zero))
									{
										num4 = -1650713067;
										num6 = -1650713067;
									}
									else
									{
										num4 = -1909882645;
										num6 = -1909882645;
									}
									continue;
								}
								case 2u:
									num4 = -161973447;
									continue;
								case 0u:
									num++;
									num4 = (int)((num3 * 1764869827) ^ 0x9F96D3);
									continue;
								default:
									goto end_IL_017f;
								case 1u:
									break;
								case 4u:
									goto end_IL_017f;
								}
								goto IL_01b4;
								continue;
								end_IL_017f:
								break;
							}
							break;
						}
					}
					finally
					{
						if (process != null)
						{
							while (true)
							{
								IL_020b:
								int num7 = -1652034809;
								while (true)
								{
									switch ((num3 = (uint)(num7 ^ -1953381507)) % 3)
									{
									case 1u:
										goto IL_01d8;
									default:
										goto end_IL_01ed;
									case 0u:
										break;
									case 2u:
										goto end_IL_01ed;
									}
									goto IL_020b;
									IL_01d8:
									((IDisposable)process).Dispose();
									num7 = ((int)num3 * -89779185) ^ 0x55534AC0;
									continue;
									end_IL_01ed:
									break;
								}
								break;
							}
						}
					}
					num8++;
					goto IL_00ae;
				}
				case 2u:
					break;
					IL_00b3:
					while (true)
					{
						switch ((num3 = (uint)(num9 ^ -1953381507)) % 10)
						{
						case 9u:
							stopwatch = Stopwatch.StartNew();
							num9 = -122974420;
							continue;
						case 5u:
							break;
						case 4u:
							goto IL_0058;
						case 3u:
						{
							int num10;
							int num11;
							if (num == 0)
							{
								num10 = 1214800123;
								num11 = 1214800123;
							}
							else
							{
								num10 = 1223666793;
								num11 = 1223666793;
							}
							num9 = num10 ^ ((int)num3 * -331780561);
							continue;
						}
						case 2u:
							Thread.Sleep(300);
							num9 = -122974420;
							continue;
						case 0u:
							goto end_IL_00b3;
						case 7u:
							goto IL_00f1;
						case 1u:
							return !IsOpen();
						case 6u:
							return true;
						default:
							return !IsOpen();
						}
						int num12;
						if (stopwatch.ElapsedMilliseconds < waitMs)
						{
							num9 = -360493101;
							num12 = -360493101;
						}
						else
						{
							num9 = -2087036511;
							num12 = -2087036511;
						}
						continue;
						IL_0058:
						int num13;
						if (IsOpen())
						{
							num9 = -335164801;
							num13 = -335164801;
						}
						else
						{
							num9 = -1976070753;
							num13 = -1976070753;
						}
						continue;
						end_IL_00b3:
						break;
					}
					goto IL_00ae;
					IL_00f1:
					if (num8 < processesByName.Length)
					{
						goto IL_00fa;
					}
					num9 = -1479596810;
					goto IL_00b3;
					IL_00ae:
					num9 = -1395084128;
					goto IL_00b3;
				}
				break;
				IL_00fa:
				process2 = processesByName[num8];
				num2 = -1974573516;
			}
		}
	}

	private static List<nint> MainWindows(uint pid)
	{
		List<nint> found = new List<nint>();
		EnumWindows((nint h, nint _) =>
		{
			GetWindowThreadProcessId(h, out var pid2);
			StringBuilder stringBuilder2 = default;
			StringBuilder stringBuilder = default;
			while (true)
			{
				int num = -1251868154;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -1162997623)) % 8)
					{
					case 7u:
					{
						int num5;
						int num6;
						if (pid2 != pid)
						{
							num5 = -2135954359;
							num6 = -2135954359;
						}
						else
						{
							num5 = -2045048005;
							num6 = -2045048005;
						}
						num = num5 ^ ((int)num2 * -218186657);
						continue;
					}
					case 6u:
						found.Add(h);
						num = (int)(num2 * 612291335) ^ -101222319;
						continue;
					case 5u:
						stringBuilder2 = new StringBuilder(256);
						GetClassName(h, stringBuilder, stringBuilder.Capacity);
						num = (int)((num2 * 736207506) ^ 0x64DD031F);
						continue;
					case 4u:
					{
						GetWindowText(h, stringBuilder2, stringBuilder2.Capacity);
						int num3;
						int num4;
						if (IsStoreWindow(stringBuilder.ToString(), stringBuilder2.ToString()))
						{
							num3 = -1785590441;
							num4 = -1785590441;
						}
						else
						{
							num3 = -1179585245;
							num4 = -1179585245;
						}
						num = num3 ^ (int)(num2 * 93132474);
						continue;
					}
					case 3u:
						stringBuilder = new StringBuilder(256);
						num = -970158804;
						continue;
					case 0u:
						break;
					case 1u:
						return true;
					default:
						return true;
					}
					break;
				}
			}
		}, IntPtr.Zero);
		return found;
	}

	internal static bool IsStoreWindow(string cls, string title)
	{
		if (title == _003CModule_003E.smethod_5<string>(2116670198))
		{
			while (true)
			{
				int num = 1105643297;
				while (true)
				{
					switch ((uint)(num ^ 0x2E8FD8FE) % 4u)
					{
					case 3u:
						break;
					case 0u:
						goto end_IL_003e;
					case 2u:
						return cls.EndsWith(_003CModule_003E.smethod_2<string>(644599929), StringComparison.Ordinal);
					default:
						goto end_IL_005d;
					}
					int num2;
					if (cls.StartsWith(_003CModule_003E.smethod_6<string>(-1395567558), StringComparison.Ordinal))
					{
						num = 1379099952;
						num2 = 1379099952;
					}
					else
					{
						num = 742355679;
						num2 = 742355679;
					}
					continue;
					end_IL_003e:
					break;
				}
				continue;
				end_IL_005d:
				break;
			}
		}
		return false;
	}

	private static long? ReadCloseOption()
	{
		long? num4 = default;
		try
		{
			RegistryKey registryKey = Registry.CurrentUser.OpenSubKey(_003CModule_003E.smethod_4<string>(1778127447));
			try
			{
				object? obj;
				if (registryKey != null)
				{
					obj = registryKey.GetValue(_003CModule_003E.smethod_4<string>(-579773367));
					goto IL_007e;
				}
				goto IL_00b2;
				IL_00b2:
				int num = 1167369261;
				goto IL_0084;
				IL_007e:
				object obj2 = obj;
				num = 1691891744;
				goto IL_0084;
				IL_0084:
				long value = default;
				while (true)
				{
					uint num2;
					long? num3;
					switch ((num2 = (uint)(num ^ 0x6C60343)) % 7)
					{
					case 5u:
						value = (long)obj2;
						num = (int)((num2 * 1591864563) ^ 0x73C4068C);
						continue;
					case 4u:
						num4 = null;
						num = 154799215;
						continue;
					case 3u:
					{
						int num5;
						int num6;
						if (!(obj2 is long))
						{
							num5 = 1666887031;
							num6 = 1666887031;
						}
						else
						{
							num5 = 445910795;
							num6 = 445910795;
						}
						num = num5 ^ (int)(num2 * 2072960800);
						continue;
					}
					case 1u:
						break;
					case 2u:
						goto IL_00b2;
					default:
						num3 = num4;
						goto IL_00c2;
					case 6u:
						{
							num3 = value;
							goto IL_00c2;
						}
						IL_00c2:
						num4 = num3;
						goto end_IL_0015;
					}
					break;
				}
				obj = null;
				goto IL_007e;
				end_IL_0015:;
			}
			finally
			{
				if (registryKey != null)
				{
					while (true)
					{
						IL_00ff:
						int num7 = 344010747;
						while (true)
						{
							uint num2;
							switch ((num2 = (uint)(num7 ^ 0x6C60343)) % 3)
							{
							case 2u:
								goto IL_00cd;
							default:
								goto end_IL_00e1;
							case 0u:
								break;
							case 1u:
								goto end_IL_00e1;
							}
							goto IL_00ff;
							IL_00cd:
							((IDisposable)registryKey).Dispose();
							num7 = ((int)num2 * -297353244) ^ -348781019;
							continue;
							end_IL_00e1:
							break;
						}
						break;
					}
				}
			}
		}
		catch
		{
			while (true)
			{
				IL_0141:
				int num8 = 1203413929;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num8 ^ 0x6C60343)) % 3)
					{
					case 1u:
						goto IL_010a;
					default:
						goto end_IL_0123;
					case 0u:
						break;
					case 2u:
						goto end_IL_0123;
					}
					goto IL_0141;
					IL_010a:
					num4 = null;
					num8 = (int)((num2 * 2013776926) ^ 0x74B4EFAD);
					continue;
					end_IL_0123:
					break;
				}
				break;
			}
		}
		return num4;
	}

	private static void WriteCloseOption(long value)
	{
		try
		{
			RegistryKey registryKey = Registry.CurrentUser.CreateSubKey(_003CModule_003E.smethod_4<string>(1778127447));
			try
			{
				registryKey.SetValue(_003CModule_003E.smethod_2<string>(1101782995), value, RegistryValueKind.QWord);
			}
			finally
			{
				if (registryKey != null)
				{
					while (true)
					{
						IL_0064:
						int num = 380447018;
						while (true)
						{
							uint num2;
							switch ((num2 = (uint)(num ^ 0x2941DBF4)) % 3)
							{
							case 1u:
								goto IL_0034;
							default:
								goto end_IL_0047;
							case 2u:
								break;
							case 0u:
								goto end_IL_0047;
							}
							goto IL_0064;
							IL_0034:
							((IDisposable)registryKey).Dispose();
							num = (int)((num2 * 1388643743) ^ 0x36569A7C);
							continue;
							end_IL_0047:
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
	}

	[DllImport("user32.dll")]
	private static extern bool EnumWindows(EnumProc proc, nint lParam);

	[DllImport("user32.dll")]
	private static extern uint GetWindowThreadProcessId(nint hwnd, out uint pid);

	[DllImport("user32.dll", CharSet = CharSet.Unicode)]
	private static extern int GetClassName(nint hwnd, StringBuilder name, int max);

	[DllImport("user32.dll", CharSet = CharSet.Unicode)]
	private static extern int GetWindowText(nint hwnd, StringBuilder text, int max);

	[DllImport("user32.dll")]
	private static extern bool PostMessage(nint hwnd, uint msg, nint wParam, nint lParam);
}
