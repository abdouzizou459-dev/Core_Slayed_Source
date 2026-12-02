using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Microsoft.Win32.SafeHandles;
using PanelLoop.Core.Cloud;

namespace PanelLoop.Core.Tac;

public static class TacCorePin
{
	private struct Throttling
	{
		public uint Version;

		public uint ControlMask;

		public uint StateMask;
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass14_0
	{
		public CoreTarget t;

		internal (Process p, CoreTarget t) _003CVmProcesses_003Eb__0(Process p)
		{
			return (p: p, t: t);
		}
	}

	private static readonly HashSet<int> Pinned = new HashSet<int>();

	private static readonly object Gate = new object();

	internal static CoresRecipe? RecipeForTests;

	private static DateTime _nextAsk;

	private static bool _saidWaiting;

	private static readonly object DebugGate = new object();

	private static int _debugUsers;

	private const int ProcessPowerThrottling = 4;

	private static bool SwitchedOff
	{
		get
		{
			bool result = default;
			try
			{
				string path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), _003CModule_003E.smethod_6<string>(-214654431), _003CModule_003E.smethod_4<string>(-878330805));
				while (true)
				{
					IL_0055:
					int num = 1275542248;
					while (true)
					{
						uint num2;
						int num3;
						switch ((num2 = (uint)(num ^ 0xE6E4E36)) % 3)
						{
						case 2u:
							if (File.Exists(path))
							{
								goto IL_002b;
							}
							num3 = 0;
							goto IL_0079;
						case 0u:
							break;
						default:
							{
								num3 = ((File.ReadAllText(path).Trim() == _003CModule_003E.smethod_2<string>(2001022014)) ? 1 : 0);
								goto IL_0079;
							}
							IL_0079:
							result = (byte)num3 != 0;
							goto end_IL_0038;
						}
						goto IL_0055;
						IL_002b:
						num = ((int)num2 * -851149138) ^ -73342889;
						continue;
						end_IL_0038:
						break;
					}
					break;
				}
			}
			catch
			{
				while (true)
				{
					IL_00ab:
					int num4 = 1041276452;
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)(num4 ^ 0xE6E4E36)) % 3)
						{
						case 1u:
							goto IL_007f;
						default:
							goto end_IL_008e;
						case 0u:
							break;
						case 2u:
							goto end_IL_008e;
						}
						goto IL_00ab;
						IL_007f:
						result = false;
						num4 = (int)((num2 * 1349873738) ^ 0x7CA48654);
						continue;
						end_IL_008e:
						break;
					}
					break;
				}
			}
			return result;
		}
	}

	public static CoresRecipe? Recipe()
	{
		CoresRecipe recipeForTests = RecipeForTests;
		object gate = default;
		while (true)
		{
			int num = -1600093974;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -68655470)) % 5)
				{
				case 4u:
					gate = Gate;
					num = -372574167;
					continue;
				case 3u:
				{
					int num8;
					int num9;
					if (recipeForTests == null)
					{
						num8 = -456932013;
						num9 = -456932013;
					}
					else
					{
						num8 = -1139653329;
						num9 = -1139653329;
					}
					num = num8 ^ ((int)num2 * -2006574880);
					continue;
				}
				case 0u:
					break;
				case 1u:
					return recipeForTests;
				default:
				{
					bool lockTaken = false;
					try
					{
						Monitor.Enter(gate, ref lockTaken);
						if (DateTime.UtcNow < _nextAsk)
						{
							num2 = 583805879u;
							return CloudRecipes.CoresIfHere;
						}
					}
					finally
					{
						if (lockTaken)
						{
							while (true)
							{
								IL_00cd:
								int num3 = -1035750130;
								while (true)
								{
									switch ((num2 = (uint)(num3 ^ -68655470)) % 3)
									{
									case 1u:
										goto IL_009b;
									default:
										goto end_IL_00af;
									case 0u:
										break;
									case 2u:
										goto end_IL_00af;
									}
									goto IL_00cd;
									IL_009b:
									Monitor.Exit(gate);
									num3 = (int)((num2 * 2016184605) ^ 0x477DB840);
									continue;
									end_IL_00af:
									break;
								}
								break;
							}
						}
					}
					try
					{
						CoresRecipe result = CloudRecipes.Cores();
						_saidWaiting = false;
						return result;
					}
					catch (Exception ex) when ((ex is CloudUnavailableException || ex is TacException || ex is InvalidOperationException) ? true : false)
					{
						while (true)
						{
							int num4 = -501979002;
							while (true)
							{
								switch ((num2 = (uint)(num4 ^ -68655470)) % 3)
								{
								case 2u:
									goto IL_011f;
								case 0u:
									break;
								default:
								{
									bool lockTaken2 = false;
									try
									{
										Monitor.Enter(gate, ref lockTaken2);
										DateTime utcNow = DateTime.UtcNow;
										while (true)
										{
											IL_01ad:
											int num5 = -1652345426;
											while (true)
											{
												switch ((num2 = (uint)(num5 ^ -68655470)) % 3)
												{
												case 1u:
													goto IL_016c;
												default:
													goto end_IL_018f;
												case 0u:
													break;
												case 2u:
													goto end_IL_018f;
												}
												goto IL_01ad;
												IL_016c:
												_nextAsk = utcNow.AddMinutes(1.0);
												num5 = ((int)num2 * -1074910181) ^ -1266788728;
												continue;
												end_IL_018f:
												break;
											}
											break;
										}
									}
									finally
									{
										if (lockTaken2)
										{
											while (true)
											{
												IL_01ee:
												int num6 = -634714556;
												while (true)
												{
													switch ((num2 = (uint)(num6 ^ -68655470)) % 3)
													{
													case 1u:
														goto IL_01bc;
													default:
														goto end_IL_01d0;
													case 0u:
														break;
													case 2u:
														goto end_IL_01d0;
													}
													goto IL_01ee;
													IL_01bc:
													Monitor.Exit(gate);
													num6 = (int)((num2 * 241795812) ^ 0x25D704E2);
													continue;
													end_IL_01d0:
													break;
												}
												break;
											}
										}
									}
									if (!_saidWaiting)
									{
										while (true)
										{
											int num7 = -215440320;
											while (true)
											{
												switch ((num2 = (uint)(num7 ^ -68655470)) % 3)
												{
												case 1u:
													_saidWaiting = true;
													TacLog.Write(_003CModule_003E.smethod_5<string>(-679906672));
													num7 = -1052779970;
													continue;
												case 2u:
													break;
												default:
													goto end_IL_0237;
												}
												break;
											}
											continue;
											end_IL_0237:
											break;
										}
									}
									return CloudRecipes.CoresIfHere;
								}
								}
								break;
								IL_011f:
								gate = Gate;
								num4 = (int)(num2 * 1175980334) ^ -570045064;
							}
						}
					}
				}
				}
				break;
			}
		}
	}

	public static void PinEarly()
	{
		CoresRecipe r = default;
		List<(Process P, CoreTarget T)> vms;
		object gate = default;
		while (true)
		{
			int num = 400712366;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x5E612257)) % 11)
				{
				case 10u:
				{
					int num13;
					int num14;
					if (r == null)
					{
						num13 = 2030028934;
						num14 = 2030028934;
					}
					else
					{
						num13 = 1734115864;
						num14 = 1734115864;
					}
					num = num13 ^ ((int)num2 * -1584207416);
					continue;
				}
				case 9u:
				{
					int num11;
					int num12;
					if (!r.On)
					{
						num11 = -2072763996;
						num12 = -2072763996;
					}
					else
					{
						num11 = -1306691423;
						num12 = -1306691423;
					}
					num = num11 ^ ((int)num2 * -1041075762);
					continue;
				}
				case 7u:
				{
					int num7;
					int num8;
					if (SwitchedOff)
					{
						num7 = -226197997;
						num8 = -226197997;
					}
					else
					{
						num7 = -685062496;
						num8 = -685062496;
					}
					num = num7 ^ ((int)num2 * -1538600430);
					continue;
				}
				case 6u:
					r = Recipe();
					num = 500567005;
					continue;
				case 5u:
				{
					int num9;
					int num10;
					if (Environment.IsPrivilegedProcess)
					{
						num9 = -455987311;
						num10 = -455987311;
					}
					else
					{
						num9 = -128342856;
						num10 = -128342856;
					}
					num = num9 ^ ((int)num2 * -279302187);
					continue;
				}
				case 3u:
					vms = VmProcesses(r).ToList();
					if (vms.Count == 0)
					{
						num = 747198019;
						continue;
					}
					while (true)
					{
						int num5;
						int num6;
						if (!r.DebugRight)
						{
							num5 = 1509151953;
							num6 = 1509151953;
						}
						else
						{
							num5 = 891649545;
							num6 = 891649545;
						}
						while (true)
						{
							switch ((num2 = (uint)(num5 ^ 0x5E612257)) % 5)
							{
							case 4u:
								num5 = 1980164353;
								continue;
							case 1u:
								WithDebugRight(() =>
								{
									PinAll(vms, r);
								});
								num5 = ((int)num2 * -1060860517) ^ -1101270953;
								continue;
							case 2u:
								break;
							case 0u:
								return;
							default:
								PinAll(vms, r);
								return;
							}
							break;
						}
					}
				case 1u:
					gate = Gate;
					num = (int)((num2 * 1590253289) ^ 0x7E161931);
					continue;
				case 8u:
					break;
				case 0u:
					return;
				case 2u:
					return;
				default:
				{
					bool lockTaken = false;
					try
					{
						Monitor.Enter(gate, ref lockTaken);
						while (true)
						{
							int num3 = 854581860;
							while (true)
							{
								switch ((num2 = (uint)(num3 ^ 0x5E612257)) % 3)
								{
								case 1u:
									goto IL_01e5;
								default:
									return;
								case 2u:
									break;
								case 0u:
									return;
								}
								break;
								IL_01e5:
								Pinned.Clear();
								num3 = ((int)num2 * -1766639197) ^ 0x45543EE1;
							}
						}
					}
					finally
					{
						if (lockTaken)
						{
							while (true)
							{
								IL_0257:
								int num4 = 589523897;
								while (true)
								{
									switch ((num2 = (uint)(num4 ^ 0x5E612257)) % 3)
									{
									case 1u:
										goto IL_0227;
									default:
										goto end_IL_023a;
									case 2u:
										break;
									case 0u:
										goto end_IL_023a;
									}
									goto IL_0257;
									IL_0227:
									Monitor.Exit(gate);
									num4 = ((int)num2 * -1971955929) ^ -1688499736;
									continue;
									end_IL_023a:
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

	private static void PinAll(List<(Process P, CoreTarget T)> vms, CoresRecipe r)
	{
		object gate;
		bool lockTaken;
		using (List<(Process, CoreTarget)>.Enumerator enumerator = vms.GetEnumerator())
		{
			ulong num5 = default;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = default;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = default;
			while (enumerator.MoveNext())
			{
				Process item;
				CoreTarget item2;
				while (true)
				{
					(Process, CoreTarget) current = enumerator.Current;
					item = current.Item1;
					item2 = current.Item2;
					int num = 1334546724;
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)(num ^ 0x29B8A4C9)) % 3)
						{
						case 0u:
							num = 624149219;
							continue;
						case 1u:
							break;
						default:
							goto end_IL_0030;
						}
						break;
					}
					continue;
					end_IL_0030:
					break;
				}
				Process process = item;
				try
				{
					gate = Gate;
					lockTaken = false;
					try
					{
						Monitor.Enter(gate, ref lockTaken);
						if (!Pinned.Add(item.Id))
						{
							uint num2 = 844245767u;
							continue;
						}
					}
					finally
					{
						if (lockTaken)
						{
							while (true)
							{
								IL_00b9:
								int num3 = 569899991;
								while (true)
								{
									uint num2;
									switch ((num2 = (uint)(num3 ^ 0x29B8A4C9)) % 3)
									{
									case 2u:
										goto IL_0086;
									default:
										goto end_IL_009b;
									case 0u:
										break;
									case 1u:
										goto end_IL_009b;
									}
									goto IL_00b9;
									IL_0086:
									Monitor.Exit(gate);
									num3 = ((int)num2 * -1916554489) ^ -673810682;
									continue;
									end_IL_009b:
									break;
								}
								break;
							}
						}
					}
					try
					{
						Throttle(item, r.ThrottleControl);
						if (r.Cores == _003CModule_003E.smethod_6<string>(-1711014151))
						{
							goto IL_0124;
						}
						goto IL_022d;
						IL_0124:
						int num4 = 2140520916;
						goto IL_01ee;
						IL_01ee:
						while (true)
						{
							uint num2;
							switch ((num2 = (uint)(num4 ^ 0x29B8A4C9)) % 11)
							{
							case 10u:
								Cores(item, num5);
								num4 = ((int)num2 * -1544479592) ^ 0x2E50D7A5;
								continue;
							case 9u:
								TacLog.Write(defaultInterpolatedStringHandler.ToStringAndClear());
								num4 = ((int)num2 * -244682289) ^ 0x27325D59;
								continue;
							case 7u:
								break;
							case 6u:
							{
								int num6;
								int num7;
								if (num5 == 0L)
								{
									num6 = 1990204160;
									num7 = 1990204160;
								}
								else
								{
									num6 = 1918214561;
									num7 = 1918214561;
								}
								num4 = num6 ^ ((int)num2 * -643014361);
								continue;
							}
							case 5u:
								defaultInterpolatedStringHandler.AppendFormatted(num5, _003CModule_003E.smethod_6<string>(-701874001));
								num4 = 1245894561;
								continue;
							case 4u:
								defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_3<string>(-1010451067));
								num4 = 1574708538;
								continue;
							case 3u:
								num4 = (int)(num2 * 61977183) ^ -1354881605;
								continue;
							case 2u:
								defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(51, 2);
								defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_4<string>(-2057281212));
								defaultInterpolatedStringHandler.AppendFormatted(item2.Label);
								defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_4<string>(336866624));
								num4 = 862685076;
								continue;
							case 1u:
								num5 = TacVmSize.PerformanceMask();
								num4 = (int)((num2 * 1568431518) ^ 0x594B1857);
								continue;
							default:
								goto end_IL_00c2;
							case 8u:
								goto IL_022d;
							case 0u:
								goto end_IL_00c2;
							}
							break;
						}
						goto IL_0124;
						IL_022d:
						TacLog.Write(_003CModule_003E.smethod_2<string>(2118845046) + item2.Label + _003CModule_003E.smethod_4<string>(1552064053));
						num4 = 279066440;
						goto IL_01ee;
						end_IL_00c2:;
					}
					catch (Exception ex)
					{
						while (true)
						{
							IL_038a:
							int num8 = 1108265801;
							while (true)
							{
								uint num2;
								switch ((num2 = (uint)(num8 ^ 0x29B8A4C9)) % 10)
								{
								case 9u:
									defaultInterpolatedStringHandler2.AppendLiteral(_003CModule_003E.smethod_3<string>(-1010451067));
									num8 = 781783160;
									continue;
								case 8u:
									defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(55, 3);
									num8 = (int)(num2 * 566401047) ^ -92985201;
									continue;
								case 7u:
									TacLog.Write(defaultInterpolatedStringHandler2.ToStringAndClear());
									num8 = ((int)num2 * -1887781686) ^ 0x4C2B465A;
									continue;
								case 5u:
									defaultInterpolatedStringHandler2.AppendFormatted(ex.GetType().Name);
									num8 = (int)(num2 * 287662955) ^ -1768368318;
									continue;
								case 4u:
									defaultInterpolatedStringHandler2.AppendLiteral(_003CModule_003E.smethod_2<string>(-1903514760));
									num8 = 681343676;
									continue;
								case 2u:
									defaultInterpolatedStringHandler2.AppendLiteral(_003CModule_003E.smethod_6<string>(1945646616));
									num8 = 1777646591;
									continue;
								case 1u:
									defaultInterpolatedStringHandler2.AppendFormatted(item2.Label);
									defaultInterpolatedStringHandler2.AppendLiteral(_003CModule_003E.smethod_5<string>(-802468601));
									num8 = 1391025998;
									continue;
								case 0u:
									defaultInterpolatedStringHandler2.AppendFormatted(ex.Message);
									num8 = ((int)num2 * -1086100421) ^ 0x346AED74;
									continue;
								default:
									goto end_IL_034f;
								case 6u:
									break;
								case 3u:
									goto end_IL_034f;
								}
								goto IL_038a;
								continue;
								end_IL_034f:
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
							IL_03ca:
							int num9 = 627967871;
							while (true)
							{
								uint num2;
								switch ((num2 = (uint)(num9 ^ 0x29B8A4C9)) % 3)
								{
								case 1u:
									goto IL_0398;
								default:
									goto end_IL_03ac;
								case 0u:
									break;
								case 2u:
									goto end_IL_03ac;
								}
								goto IL_03ca;
								IL_0398:
								((IDisposable)process).Dispose();
								num9 = (int)((num2 * 242216965) ^ 0x2E1EBFF6);
								continue;
								end_IL_03ac:
								break;
							}
							break;
						}
					}
				}
			}
		}
		gate = Gate;
		lockTaken = false;
		try
		{
			Monitor.Enter(gate, ref lockTaken);
			if (Pinned.Count <= 64)
			{
				return;
			}
			while (true)
			{
				int num10 = 1670981506;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num10 ^ 0x29B8A4C9)) % 3)
					{
					case 1u:
						goto IL_0411;
					default:
						return;
					case 2u:
						break;
					case 0u:
						return;
					}
					break;
					IL_0411:
					Pinned.Clear();
					num10 = ((int)num2 * -22382143) ^ 0x2586510C;
				}
			}
		}
		finally
		{
			if (lockTaken)
			{
				while (true)
				{
					IL_0489:
					int num11 = 1544557617;
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)(num11 ^ 0x29B8A4C9)) % 3)
						{
						case 1u:
							goto IL_0456;
						default:
							goto end_IL_046b;
						case 2u:
							break;
						case 0u:
							goto end_IL_046b;
						}
						goto IL_0489;
						IL_0456:
						Monitor.Exit(gate);
						num11 = (int)(num2 * 91558357) ^ -311057757;
						continue;
						end_IL_046b:
						break;
					}
					break;
				}
			}
		}
	}

	public static void Reset()
	{
		object gate = Gate;
		bool lockTaken = false;
		try
		{
			Monitor.Enter(gate, ref lockTaken);
			Pinned.Clear();
		}
		finally
		{
			if (lockTaken)
			{
				while (true)
				{
					IL_0051:
					int num = -700994001;
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)(num ^ -1988858964)) % 3)
						{
						case 1u:
							goto IL_0021;
						default:
							goto end_IL_0034;
						case 0u:
							break;
						case 2u:
							goto end_IL_0034;
						}
						goto IL_0051;
						IL_0021:
						Monitor.Exit(gate);
						num = ((int)num2 * -1265204904) ^ 0xC880502;
						continue;
						end_IL_0034:
						break;
					}
					break;
				}
			}
		}
	}

	public static void WithDebugRight(Action work)
	{
		object debugGate = DebugGate;
		bool lockTaken = false;
		try
		{
			Monitor.Enter(debugGate, ref lockTaken);
			if (_debugUsers++ == 0)
			{
				try
				{
					Process.EnterDebugMode();
				}
				catch
				{
				}
			}
		}
		finally
		{
			if (lockTaken)
			{
				while (true)
				{
					IL_0060:
					int num = 1886517258;
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)(num ^ 0x53DB874E)) % 3)
						{
						case 1u:
							goto IL_0030;
						default:
							goto end_IL_0043;
						case 0u:
							break;
						case 2u:
							goto end_IL_0043;
						}
						goto IL_0060;
						IL_0030:
						Monitor.Exit(debugGate);
						num = ((int)num2 * -1599797345) ^ 0x314F7C8B;
						continue;
						end_IL_0043:
						break;
					}
					break;
				}
			}
		}
		try
		{
			work();
		}
		finally
		{
			debugGate = DebugGate;
			lockTaken = false;
			try
			{
				Monitor.Enter(debugGate, ref lockTaken);
				if (--_debugUsers == 0)
				{
					try
					{
						Process.LeaveDebugMode();
					}
					catch
					{
					}
				}
			}
			finally
			{
				if (lockTaken)
				{
					while (true)
					{
						IL_00d1:
						int num3 = 179670269;
						while (true)
						{
							uint num2;
							switch ((num2 = (uint)(num3 ^ 0x53DB874E)) % 3)
							{
							case 2u:
								goto IL_00a1;
							default:
								goto end_IL_00b4;
							case 0u:
								break;
							case 1u:
								goto end_IL_00b4;
							}
							goto IL_00d1;
							IL_00a1:
							Monitor.Exit(debugGate);
							num3 = ((int)num2 * -322496269) ^ 0x7B8A444E;
							continue;
							end_IL_00b4:
							break;
						}
						break;
					}
				}
			}
		}
	}

	public static IEnumerable<(Process P, CoreTarget T)> VmProcesses(CoresRecipe r)
	{
		List<(Process, CoreTarget)> list = new List<(Process, CoreTarget)>();
		using (List<CoreTarget>.Enumerator enumerator = r.Targets.GetEnumerator())
		{
			_003C_003Ec__DisplayClass14_0 obj = default;
			Process[] processesByName2 = default;
			string startedWith = default;
			Process[] processesByName = default;
			int num8 = default;
			Process[] array = default;
			DateTime dateTime = default;
			Process process = default;
			bool flag = default;
			while (true)
			{
				if (enumerator.MoveNext())
				{
					while (true)
					{
						IL_014e:
						obj = new _003C_003Ec__DisplayClass14_0();
						int num = -1549045860;
						while (true)
						{
							uint num2;
							switch ((num2 = (uint)(num ^ -1956548400)) % 10)
							{
							case 3u:
								break;
							case 7u:
								processesByName2 = Process.GetProcessesByName(startedWith);
								num = -2014647437;
								continue;
							case 6u:
							{
								int num5;
								int num6;
								if (startedWith == null)
								{
									num5 = -1605556031;
									num6 = -1605556031;
								}
								else
								{
									num5 = -99353656;
									num6 = -99353656;
								}
								num = num5 ^ ((int)num2 * -2110380132);
								continue;
							}
							case 5u:
								processesByName = Process.GetProcessesByName(obj.t.Process);
								startedWith = obj.t.StartedWith;
								num = (int)((num2 * 1410978181) ^ 0x223BC19B);
								continue;
							case 4u:
								obj.t = enumerator.Current;
								if (obj.t.Process.Length != 0)
								{
									num = ((int)num2 * -157728954) ^ 0x76F631DD;
									continue;
								}
								break;
							case 2u:
							{
								int num3;
								int num4;
								if (startedWith.Length <= 0)
								{
									num3 = -358646439;
									num4 = -358646439;
								}
								else
								{
									num3 = -1466137325;
									num4 = -1466137325;
								}
								num = num3 ^ (int)(num2 * 731481461);
								continue;
							}
							case 1u:
								list.AddRange(processesByName.Select(obj._003CVmProcesses_003Eb__0));
								num = -82253931;
								continue;
							case 0u:
								num = -174264726;
								continue;
							case 8u:
								goto IL_014e;
							default:
								goto IL_015b;
							}
							break;
						}
						break;
					}
					continue;
				}
				int num7 = -1021020845;
				goto IL_02ac;
				IL_029a:
				num7 = -1811661299;
				goto IL_02ac;
				IL_0268:
				if (num8 >= array.Length)
				{
					num7 = -1391192999;
					goto IL_02ac;
				}
				goto IL_02ef;
				IL_015b:
				dateTime = default;
				try
				{
					if (processesByName2.Length != 0)
					{
						while (true)
						{
							IL_01b5:
							int num9 = -754191039;
							while (true)
							{
								uint num2;
								Process[] source;
								Func<Process, DateTime> selector;
								switch ((num2 = (uint)(num9 ^ -1956548400)) % 3)
								{
								case 1u:
									source = processesByName2;
									selector = (Process a) => a.StartTime;
									goto IL_018b;
								default:
									goto end_IL_0197;
								case 2u:
									break;
								case 0u:
									goto end_IL_0197;
								}
								goto IL_01b5;
								IL_018b:
								dateTime = source.Min(selector);
								num9 = -1212837329;
								continue;
								end_IL_0197:
								break;
							}
							break;
						}
					}
				}
				catch
				{
					dateTime = default;
				}
				array = processesByName2;
				goto IL_01cf;
				IL_02ef:
				process = array[num8];
				int num10 = -917959777;
				goto IL_01d4;
				IL_01cf:
				num10 = -1250363001;
				goto IL_01d4;
				IL_01d4:
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num10 ^ -1956548400)) % 10)
					{
					case 0u:
						break;
					default:
						goto IL_020d;
					case 8u:
						goto IL_02ef;
					case 7u:
						goto IL_0300;
					case 6u:
						goto IL_0324;
					case 5u:
						goto IL_033e;
					case 4u:
						num8++;
						num10 = (int)(num2 * 253963677) ^ -562211053;
						continue;
					case 3u:
						flag = dateTime != default(DateTime);
						num10 = ((int)num2 * -1731508536) ^ -749838018;
						continue;
					case 2u:
						array[num8].Dispose();
						num10 = -2017825914;
						continue;
					case 1u:
						num8 = 0;
						num10 = ((int)num2 * -743927351) ^ -58873118;
						continue;
					}
					break;
					IL_0324:
					if (flag)
					{
						num10 = (int)(num2 * 1231167739) ^ -1961393887;
						continue;
					}
					goto IL_03b2;
					IL_020d:
					if (obj.t.WithinSeconds > 0)
					{
						try
						{
							flag = Math.Abs((process.StartTime - dateTime).TotalSeconds) < (double)obj.t.WithinSeconds;
						}
						catch
						{
							flag = true;
						}
					}
					goto IL_03b2;
					IL_0300:
					int num11;
					if (num8 >= array.Length)
					{
						num10 = -232895369;
						num11 = -232895369;
					}
					else
					{
						num10 = -269922314;
						num11 = -269922314;
					}
				}
				goto IL_01cf;
				IL_033e:
				array = processesByName;
				num8 = 0;
				goto IL_0268;
				IL_03b2:
				if (flag)
				{
					goto IL_029a;
				}
				goto IL_02e1;
				IL_02e1:
				process.Dispose();
				num7 = -255136232;
				goto IL_02ac;
				IL_02ac:
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num7 ^ -1956548400)) % 8)
					{
					case 1u:
						break;
					case 7u:
						num7 = ((int)num2 * -1239276897) ^ 0x237FC7B1;
						continue;
					case 6u:
						goto IL_0268;
					case 5u:
						list.Add((process, obj.t));
						num7 = ((int)num2 * -1349021735) ^ 0x7C1A6A32;
						continue;
					case 4u:
						goto IL_029a;
					case 0u:
						num8++;
						num7 = -655411530;
						continue;
					default:
						goto end_IL_0013;
					case 2u:
						goto IL_02e1;
					case 3u:
						goto end_IL_0013;
					}
					break;
				}
				continue;
				end_IL_0013:
				break;
			}
		}
		return list;
	}

	public static void Throttle(Process p, uint control)
	{
		Throttling throttling = new Throttling
		{
			Version = 1u
		};
		Throttling info2 = default;
		int lastWin32Error = default;
		while (true)
		{
			int num = 2066081362;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x39BAFBAC)) % 3)
				{
				case 1u:
					goto IL_0012;
				case 0u:
					break;
				default:
				{
					throttling.StateMask = 0u;
					Throttling info = throttling;
					SafeProcessHandle safeProcessHandle = OpenForSettings(p);
					try
					{
						if (SetProcessInformation(safeProcessHandle, 4, ref info, Marshal.SizeOf<Throttling>()))
						{
							goto IL_0162;
						}
						goto IL_01aa;
						IL_0162:
						int num3 = 1200908891;
						goto IL_0167;
						IL_0167:
						while (true)
						{
							switch ((num2 = (uint)(num3 ^ 0x39BAFBAC)) % 12)
							{
							case 11u:
								throttling.StateMask = 0u;
								info2 = throttling;
								num3 = ((int)num2 * -222543552) ^ -1151698606;
								continue;
							case 10u:
							{
								int num6;
								int num7;
								if (SetProcessInformation(safeProcessHandle, 4, ref info2, Marshal.SizeOf<Throttling>()))
								{
									num6 = 551949730;
									num7 = 551949730;
								}
								else
								{
									num6 = 2063448749;
									num7 = 2063448749;
								}
								num3 = num6 ^ (int)(num2 * 2125875388);
								continue;
							}
							case 9u:
								throttling.ControlMask = control & 1;
								num3 = ((int)num2 * -479455790) ^ 0x3E1D4519;
								continue;
							case 8u:
							{
								int num8;
								int num9;
								if ((control & 0xFFFFFFFEu) != 0)
								{
									num8 = 986294277;
									num9 = 986294277;
								}
								else
								{
									num8 = 109564327;
									num9 = 109564327;
								}
								num3 = num8 ^ ((int)num2 * -1808839147);
								continue;
							}
							case 5u:
								throttling = new Throttling
								{
									Version = 1u
								};
								num3 = ((int)num2 * -2046953927) ^ 0x1449C17C;
								continue;
							case 4u:
							{
								int num4;
								int num5;
								if (lastWin32Error == 87)
								{
									num4 = -2021841060;
									num5 = -2021841060;
								}
								else
								{
									num4 = -360958473;
									num5 = -360958473;
								}
								num3 = num4 ^ ((int)num2 * -1149654569);
								continue;
							}
							case 1u:
								lastWin32Error = Marshal.GetLastWin32Error();
								num3 = 2119873487;
								continue;
							case 0u:
								break;
							case 6u:
								goto IL_01aa;
							case 2u:
								return;
							default:
								throw new Win32Exception(lastWin32Error);
							case 3u:
								return;
							}
							break;
						}
						goto IL_0162;
						IL_01aa:
						lastWin32Error = Marshal.GetLastWin32Error();
						num3 = 1534488356;
						goto IL_0167;
					}
					finally
					{
						if (safeProcessHandle != null)
						{
							while (true)
							{
								IL_01f9:
								int num10 = 770798265;
								while (true)
								{
									switch ((num2 = (uint)(num10 ^ 0x39BAFBAC)) % 3)
									{
									case 1u:
										goto IL_01c7;
									default:
										goto end_IL_01db;
									case 0u:
										break;
									case 2u:
										goto end_IL_01db;
									}
									goto IL_01f9;
									IL_01c7:
									((IDisposable)safeProcessHandle).Dispose();
									num10 = ((int)num2 * -729439357) ^ 0x210B8F37;
									continue;
									end_IL_01db:
									break;
								}
								break;
							}
						}
					}
				}
				}
				break;
				IL_0012:
				throttling.ControlMask = control;
				num = ((int)num2 * -1291229622) ^ 0x19BEAD5F;
			}
		}
	}

	public static void Cores(Process p, ulong mask)
	{
		SafeProcessHandle safeProcessHandle = OpenForSettings(p);
		try
		{
			if (!SetProcessAffinityMask(safeProcessHandle, (nuint)mask))
			{
				uint num = 94687370u;
				throw new Win32Exception(Marshal.GetLastWin32Error());
			}
		}
		finally
		{
			if (safeProcessHandle != null)
			{
				while (true)
				{
					IL_0059:
					int num2 = 354753664;
					while (true)
					{
						uint num;
						switch ((num = (uint)(num2 ^ 0x1C61A386)) % 3)
						{
						case 1u:
							goto IL_0029;
						default:
							goto end_IL_003c;
						case 0u:
							break;
						case 2u:
							goto end_IL_003c;
						}
						goto IL_0059;
						IL_0029:
						((IDisposable)safeProcessHandle).Dispose();
						num2 = ((int)num * -1899466471) ^ -260556491;
						continue;
						end_IL_003c:
						break;
					}
					break;
				}
			}
		}
	}

	public static void Priority(Process p, ProcessPriorityClass priority)
	{
		SafeProcessHandle safeProcessHandle = OpenForSettings(p);
		try
		{
			if (!SetPriorityClass(safeProcessHandle, (uint)priority))
			{
				uint num = 993574021u;
				throw new Win32Exception(Marshal.GetLastWin32Error());
			}
		}
		finally
		{
			if (safeProcessHandle != null)
			{
				while (true)
				{
					IL_0058:
					int num2 = -204665067;
					while (true)
					{
						uint num;
						switch ((num = (uint)(num2 ^ -2044040245)) % 3)
						{
						case 1u:
							goto IL_0028;
						default:
							goto end_IL_003b;
						case 0u:
							break;
						case 2u:
							goto end_IL_003b;
						}
						goto IL_0058;
						IL_0028:
						((IDisposable)safeProcessHandle).Dispose();
						num2 = (int)((num * 1055627848) ^ 0x4A7B4EC5);
						continue;
						end_IL_003b:
						break;
					}
					break;
				}
			}
		}
	}

	private static SafeProcessHandle OpenForSettings(Process p)
	{
		SafeProcessHandle safeProcessHandle = OpenProcess(4608u, inherit: false, p.Id);
		while (true)
		{
			int num = 583810720;
			while (true)
			{
				uint num2;
				int num3;
				switch ((num2 = (uint)(num ^ 0x701F7F03)) % 4)
				{
				case 3u:
				{
					int num4;
					if (safeProcessHandle.IsInvalid)
					{
						num3 = 1558297072;
						num4 = 1558297072;
					}
					else
					{
						num3 = 1694099751;
						num4 = 1694099751;
					}
					goto IL_0032;
				}
				case 0u:
					break;
				case 1u:
				{
					int lastWin32Error = Marshal.GetLastWin32Error();
					safeProcessHandle.Dispose();
					throw new Win32Exception(lastWin32Error);
				}
				default:
					return safeProcessHandle;
				}
				break;
				IL_0032:
				num = num3 ^ ((int)num2 * -1474667110);
			}
		}
	}

	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern SafeProcessHandle OpenProcess(uint access, bool inherit, int pid);

	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern bool SetProcessInformation(SafeProcessHandle process, int infoClass, ref Throttling info, int size);

	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern bool SetProcessAffinityMask(SafeProcessHandle process, nuint mask);

	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern bool SetPriorityClass(SafeProcessHandle process, uint priorityClass);
}
