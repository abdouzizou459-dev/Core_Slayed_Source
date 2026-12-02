using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Threading;
using System.Threading.Tasks;
using PanelLoop.Core.Cloud;

namespace PanelLoop.Core.Tac;

public static class TacCameraFix
{
	private delegate void TimerProc(nint hwnd, uint msg, nuint id, uint time);

	private const int CheckMs = 2000;

	private const int RetryMs = 15000;

	private const int RefusedMs = 600000;

	private const int PubgCheckMs = 10000;

	private const int MaxFailures = 3;

	[CompilerGenerated]
	private static Func<bool> Allowed__BackingField = () => true;

	private static TimerProc? _onCheck;

	private static TacEnvironment? _env;

	private static volatile Process? _fixer;

	private static int _checking;

	private static int _failures;

	private static long _retryAt;

	private static long _pubgCheckedAt;

	private static bool _pubg;

	private static bool _announced;

	private static long _joined;

	private static long _session;

	private static volatile string _why;

	public static Func<bool> Allowed
	{
		[CompilerGenerated]
		get
		{
			return Allowed__BackingField;
		}
		[CompilerGenerated]
		set
		{
			Allowed__BackingField = value;
		}
	}

	internal static void Install()
	{
		try
		{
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
						int num3 = 761956543;
						while (true)
						{
							switch ((uint)(num3 ^ 0x4C5E3BDF) % 3u)
							{
							case 1u:
								goto IL_000a;
							default:
								return;
							case 2u:
								break;
							case 0u:
								return;
							}
							break;
							IL_000a:
							TacMouseKeeper.Diag(_003CModule_003E.smethod_5<string>(851085912) + ex2.Message);
							num3 = 154571383;
						}
					}
				}
			};
			while (true)
			{
				int num = 788813339;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ 0x520CA42C)) % 4)
					{
					case 3u:
						SetTimer(IntPtr.Zero, UIntPtr.Zero, 2000u, _onCheck);
						num = ((int)num2 * -1195065526) ^ -498444896;
						continue;
					case 2u:
						AppDomain.CurrentDomain.ProcessExit += (object? sender, EventArgs e) =>
						{
							try
							{
								Stop(_003CModule_003E.smethod_2<string>(1330628713));
							}
							catch
							{
							}
						};
						num = 1668763841;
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
		catch (Exception ex)
		{
			TacMouseKeeper.Diag(_003CModule_003E.smethod_5<string>(-1779700786) + ex.Message);
		}
	}

	private static void Check()
	{
		bool owner = TacMouseKeeper.Owner();
		while (true)
		{
			int num = 473531273;
			while (true)
			{
				uint num2;
				int num3;
				switch ((num2 = (uint)(num ^ 0x4F0733C8)) % 4)
				{
				case 1u:
				{
					int num4;
					if (Interlocked.Exchange(ref _checking, 1) == 1)
					{
						num3 = 650617910;
						num4 = 650617910;
					}
					else
					{
						num3 = 1660219095;
						num4 = 1660219095;
					}
					goto IL_0037;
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
							Work(owner);
						}
						catch (Exception ex)
						{
							TacMouseKeeper.Diag(_003CModule_003E.smethod_4<string>(-421866832) + ex.Message);
						}
						finally
						{
							Interlocked.Exchange(ref _checking, 0);
						}
					});
					return;
				}
				break;
				IL_0037:
				num = num3 ^ ((int)num2 * -1688927652);
			}
		}
	}

	private static void Work(bool owner)
	{
		if (_env == null)
		{
			goto IL_00c9;
		}
		goto IL_0144;
		IL_00c9:
		int num = 2006802007;
		goto IL_0101;
		IL_0101:
		bool flag = default;
		TacEnvironment env = default;
		Process fixer = default;
		bool flag2 = default;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = default;
		while (true)
		{
			int num3;
			int num6;
			int num7;
			uint num2;
			switch ((num2 = (uint)(num ^ 0x4D3F15A8)) % 12)
			{
			case 10u:
				if (Environment.TickCount64 - _pubgCheckedAt >= 10000L)
				{
					num = 12126302;
					continue;
				}
				goto IL_0190;
			case 9u:
				break;
			case 8u:
				TacLog.Write(PlNative.TakePlaySummary());
				num = ((int)num2 * -143558994) ^ -95429151;
				continue;
			case 7u:
				_env = TacEnvironment.TryLocate();
				num = (int)(num2 * 982985279) ^ -1076260824;
				continue;
			case 5u:
			{
				int num8;
				int num9;
				if (flag)
				{
					num8 = 239732478;
					num9 = 239732478;
				}
				else
				{
					num8 = 1395273925;
					num9 = 1395273925;
				}
				num = num8 ^ ((int)num2 * -1600258345);
				continue;
			}
			case 4u:
				if (env != null)
				{
					num = ((int)num2 * -1535940743) ^ 0x36B03904;
					continue;
				}
				num3 = 0;
				goto IL_00c1;
			case 3u:
				goto end_IL_0101;
			case 2u:
			{
				int num4;
				int num5;
				if (!PlNative.PlayHasChecks)
				{
					num4 = 42141791;
					num5 = 42141791;
				}
				else
				{
					num4 = 125777358;
					num5 = 125777358;
				}
				num = num4 ^ ((int)num2 * -478738713);
				continue;
			}
			case 0u:
				num3 = (env.IsVmRunning() ? 1 : 0);
				goto IL_00c1;
			case 1u:
				goto IL_0144;
			default:
				_pubgCheckedAt = Environment.TickCount64;
				try
				{
					_pubg = new TacAdb(_env).IsRunning(_003CModule_003E.smethod_6<string>(-410745807));
				}
				catch
				{
					_pubg = false;
				}
				goto IL_0190;
			case 11u:
				{
					_pubg = false;
					_failures = 0;
					goto IL_0190;
				}
				IL_01bb:
				num6 = 316720716;
				goto IL_0560;
				IL_0190:
				if (owner & flag)
				{
					goto IL_01bb;
				}
				goto IL_05f4;
				IL_05f4:
				num7 = 0;
				goto IL_05e9;
				IL_00c1:
				flag = (byte)num3 != 0;
				num = 130012993;
				continue;
				IL_0560:
				while (true)
				{
					switch ((num2 = (uint)(num6 ^ 0x4D3F15A8)) % 27)
					{
					case 26u:
						_session = 0L;
						num6 = ((int)num2 * -1839154842) ^ 0x2D087956;
						continue;
					case 24u:
						break;
					case 23u:
					{
						int num24;
						int num25;
						if (fixer == null)
						{
							num24 = 18625790;
							num25 = 18625790;
						}
						else
						{
							num24 = 101783731;
							num25 = 101783731;
						}
						num6 = num24 ^ (int)(num2 * 989096523);
						continue;
					}
					case 22u:
						_failures++;
						num6 = (int)(num2 * 2042923140) ^ -1964605337;
						continue;
					case 21u:
						goto IL_020c;
					case 20u:
					{
						int num14;
						int num15;
						if (!flag2)
						{
							num14 = -92276915;
							num15 = -92276915;
						}
						else
						{
							num14 = -272003283;
							num15 = -272003283;
						}
						num6 = num14 ^ (int)(num2 * 1612135537);
						continue;
					}
					case 19u:
						_announced = false;
						num6 = 1185220720;
						continue;
					case 18u:
						goto IL_02bf;
					case 17u:
						defaultInterpolatedStringHandler.AppendFormatted((_session == 1L) ? "" : _003CModule_003E.smethod_3<string>(1808776882));
						num6 = 1374331071;
						continue;
					case 16u:
						defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_2<string>(-1199259448));
						num6 = 1336894336;
						continue;
					case 15u:
					{
						int num20;
						int num21;
						if (!fixer.HasExited)
						{
							num20 = -818796624;
							num21 = -818796624;
						}
						else
						{
							num20 = -1337427768;
							num21 = -1337427768;
						}
						num6 = num20 ^ (int)(num2 * 1628542340);
						continue;
					}
					case 14u:
						defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_4<string>(-853759709));
						defaultInterpolatedStringHandler.AppendFormatted(_session);
						defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_5<string>(-560968047));
						num6 = 861709939;
						continue;
					case 13u:
						_retryAt = Environment.TickCount64 + 15000L;
						num6 = (int)(num2 * 990828157) ^ -1088445429;
						continue;
					case 12u:
					{
						int num12;
						int num13;
						if (_fixer == null)
						{
							num12 = -613416111;
							num13 = -613416111;
						}
						else
						{
							num12 = -2060977044;
							num13 = -2060977044;
						}
						num6 = num12 ^ ((int)num2 * -1603767594);
						continue;
					}
					case 11u:
					{
						int num22;
						int num23;
						if (!_announced)
						{
							num22 = 2087228103;
							num23 = 2087228103;
						}
						else
						{
							num22 = 1076877603;
							num23 = 1076877603;
						}
						num6 = num22 ^ ((int)num2 * -218924285);
						continue;
					}
					case 10u:
						TacLog.Write(defaultInterpolatedStringHandler.ToStringAndClear());
						num6 = ((int)num2 * -1910730815) ^ -609569394;
						continue;
					case 9u:
						goto IL_0430;
					case 8u:
					{
						int num18;
						int num19;
						if (Environment.TickCount64 >= _retryAt)
						{
							num18 = -1335670639;
							num19 = -1335670639;
						}
						else
						{
							num18 = -191077846;
							num19 = -191077846;
						}
						num6 = num18 ^ ((int)num2 * -1537172634);
						continue;
					}
					case 7u:
						defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(42, 2);
						num6 = ((int)num2 * -2078731558) ^ -1123007586;
						continue;
					case 6u:
						fixer = _fixer;
						num6 = ((int)num2 * -344562961) ^ 0x6AF68B54;
						continue;
					case 5u:
					{
						int num16;
						int num17;
						if (_session <= 0L)
						{
							num16 = -1805804122;
							num17 = -1805804122;
						}
						else
						{
							num16 = -408076974;
							num17 = -408076974;
						}
						num6 = num16 ^ (int)(num2 * 1879259648);
						continue;
					}
					case 4u:
						goto IL_04e8;
					case 3u:
						Start(_env);
						num6 = (int)(num2 * 1837631424) ^ -174752840;
						continue;
					case 2u:
					{
						int num10;
						int num11;
						if (_failures >= 3)
						{
							num10 = -1156143938;
							num11 = -1156143938;
						}
						else
						{
							num10 = -888500579;
							num11 = -888500579;
						}
						num6 = num10 ^ (int)(num2 * 1924191134);
						continue;
					}
					case 1u:
						goto IL_0548;
					default:
						return;
					case 0u:
						goto IL_05df;
					case 25u:
						return;
					}
					break;
					IL_0548:
					if (_pubg)
					{
						num6 = ((int)num2 * -1744634250) ^ 0x4BD4E4B2;
						continue;
					}
					goto IL_05f4;
					IL_0430:
					if (TacCameraTuning.SmoothCamera)
					{
						num6 = ((int)num2 * -212855837) ^ 0x53AAB12C;
						continue;
					}
					goto IL_05f4;
					IL_04e8:
					int num26;
					if (flag2)
					{
						num6 = 508386806;
						num26 = 508386806;
					}
					else
					{
						num6 = 1322624760;
						num26 = 1322624760;
					}
					continue;
					IL_020c:
					bool num27 = fixer.HasExited & flag2;
					string why;
					if (flag)
					{
						if (_pubg)
						{
							why = (flag2 ? (_003CModule_003E.smethod_5<string>(-1500043099) + SafeExit(fixer) + _003CModule_003E.smethod_3<string>(-1107319697)) : _003CModule_003E.smethod_5<string>(-1127166183));
						}
						else
						{
							why = _003CModule_003E.smethod_2<string>(-1443232279);
						}
					}
					else
					{
						why = _003CModule_003E.smethod_4<string>(1047059751);
					}
					Stop(why);
					int num28;
					if (!num27)
					{
						num6 = 219603888;
						num28 = 219603888;
					}
					else
					{
						num6 = 1750701118;
						num28 = 1750701118;
					}
					continue;
					IL_02bf:
					int num29;
					if (flag)
					{
						num6 = 1928365382;
						num29 = 1928365382;
					}
					else
					{
						num6 = 1133408131;
						num29 = 1133408131;
					}
				}
				goto IL_01bb;
				IL_05df:
				num7 = (Allowed__BackingField() ? 1 : 0);
				goto IL_05e9;
				IL_05e9:
				flag2 = (byte)num7 != 0;
				num6 = 418737186;
				goto IL_0560;
			}
			int num30;
			if (!flag)
			{
				num = 1036094979;
				num30 = 1036094979;
			}
			else
			{
				num = 1498571234;
				num30 = 1498571234;
			}
			continue;
			end_IL_0101:
			break;
		}
		goto IL_00c9;
		IL_0144:
		env = _env;
		num = 1620676572;
		goto IL_0101;
	}

	private static void Start(TacEnvironment env)
	{
		string text = _003CModule_003E.smethod_2<string>(1816446438) + Convert.ToHexString(RandomNumberGenerator.GetBytes(6)).ToLowerInvariant();
		string text3 = default;
		TacAdb tacAdb = default;
		bool flag2 = default;
		string[] array3 = default;
		Process process = default;
		bool flag = default;
		string text5 = default;
		bool flag3 = default;
		while (true)
		{
			int num = -1564994976;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -2011458047)) % 4)
				{
				case 1u:
					text3 = Path.Combine(Path.GetTempPath(), _003CModule_003E.smethod_5<string>(668390777) + Convert.ToHexString(RandomNumberGenerator.GetBytes(8)).ToLowerInvariant());
					tacAdb = null;
					num = -341323935;
					continue;
				case 0u:
					flag2 = false;
					num = (int)((num2 * 1827969592) ^ 0x3D046C62);
					continue;
				case 2u:
					break;
				default:
					_why = "";
					try
					{
						var (array, text2) = CloudRecipes.CameraFix();
						ManualResetEventSlim ready = default;
						while (true)
						{
							int num3 = -1687392732;
							while (true)
							{
								switch ((num2 = (uint)(num3 ^ -2011458047)) % 6)
								{
								case 4u:
									File.WriteAllBytes(text3, array);
									num3 = (int)(num2 * 1841841070) ^ -342003398;
									continue;
								case 3u:
									flag2 = true;
									num3 = ((int)num2 * -526304848) ^ 0x65EE9CA9;
									continue;
								case 1u:
									tacAdb.ConnectVerified((string _) =>
									{
									});
									num3 = -1772922751;
									continue;
								case 0u:
									tacAdb = new TacAdb(env);
									num3 = ((int)num2 * -1119174040) ^ 0x2BD81986;
									continue;
								case 2u:
									break;
								default:
								{
									TacAdb.Result result = tacAdb.Run(60000, _003CModule_003E.smethod_2<string>(-711313786), tacAdb.Serial, _003CModule_003E.smethod_6<string>(-1475441220), text3, text);
									try
									{
										File.Delete(text3);
									}
									catch
									{
									}
									TacAdb.Result result2 = tacAdb.Shell(_003CModule_003E.smethod_3<string>(1215501539), _003CModule_003E.smethod_4<string>(1050131138), _003CModule_003E.smethod_6<string>(1468235575), text);
									while (true)
									{
										int num4 = -1749168491;
										while (true)
										{
											int num8;
											string text4;
											int num9;
											switch ((num2 = (uint)(num4 ^ -2011458047)) % 14)
											{
											case 13u:
												array3 = text2.Split(' ');
												num4 = (int)(num2 * 217769024) ^ -1685548970;
												continue;
											case 12u:
												num8 = ((!process.HasExited) ? 1 : 0);
												goto IL_0206;
											case 11u:
												process.BeginOutputReadLine();
												if (ready.Wait(8000))
												{
													num4 = ((int)num2 * -1690840561) ^ 0x4AF76AB4;
													continue;
												}
												num8 = 0;
												goto IL_0206;
											case 10u:
												process.ErrorDataReceived += (object sender, DataReceivedEventArgs e) =>
												{
													Line(e.Data, ready);
												};
												num4 = (int)(num2 * 1341543244) ^ -1259185621;
												continue;
											case 7u:
												ready = new ManualResetEventSlim();
												num4 = (int)((num2 * 146345057) ^ 0x288B7AC0);
												continue;
											case 6u:
											{
												TacAdb tacAdb2 = tacAdb;
												string[] array2 = new string[2]
												{
													_003CModule_003E.smethod_6<string>(-1214233491),
													null
												};
												DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(4, 3);
												defaultInterpolatedStringHandler.AppendFormatted(text);
												defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_2<string>(-1805999620));
												defaultInterpolatedStringHandler.AppendFormatted(array3[0]);
												defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_6<string>(-716957953));
												defaultInterpolatedStringHandler.AppendFormatted(array3[1]);
												array2[1] = defaultInterpolatedStringHandler.ToStringAndClear();
												process = tacAdb2.StartLong(array2);
												num4 = -529852354;
												continue;
											}
											case 4u:
												tacAdb.Shell(_003CModule_003E.smethod_6<string>(-1219261475), _003CModule_003E.smethod_5<string>(937422379), text);
												num4 = -2067814178;
												continue;
											case 2u:
											{
												int num14;
												int num15;
												if (!(result2.Output.Trim() != array.Length.ToString(CultureInfo.InvariantCulture)))
												{
													num14 = -136590005;
													num15 = -136590005;
												}
												else
												{
													num14 = -1519504032;
													num15 = -1519504032;
												}
												num4 = num14 ^ (int)(num2 * 1293761800);
												continue;
											}
											case 1u:
											{
												int num12;
												int num13;
												if (array3.Length == 2)
												{
													num12 = 322035351;
													num13 = 322035351;
												}
												else
												{
													num12 = 1635701804;
													num13 = 1635701804;
												}
												num4 = num12 ^ ((int)num2 * -1913757128);
												continue;
											}
											case 0u:
												process.OutputDataReceived += (object sender, DataReceivedEventArgs e) =>
												{
													Line(e.Data, ready);
												};
												process.BeginErrorReadLine();
												num4 = (int)(num2 * 1338689815) ^ -1527359246;
												continue;
											case 9u:
												break;
											case 3u:
												throw new TacException(_003CModule_003E.smethod_6<string>(-2058192486));
											case 5u:
												throw new TacException(_003CModule_003E.smethod_4<string>(-1996463094) + Short(result.Output));
											default:
												{
													tacAdb.Shell(_003CModule_003E.smethod_3<string>(-418592953), _003CModule_003E.smethod_5<string>(-1772818024), text);
													if (!flag)
													{
														try
														{
															process.StandardInput.Close();
															while (true)
															{
																IL_04f9:
																int num5 = -1274641976;
																while (true)
																{
																	switch ((num2 = (uint)(num5 ^ -2011458047)) % 4)
																	{
																	case 2u:
																		process.Kill(entireProcessTree: true);
																		num5 = (int)((num2 * 1324319950) ^ 0x242FEA42);
																		continue;
																	case 1u:
																	{
																		int num6;
																		int num7;
																		if (!process.WaitForExit(2000))
																		{
																			num6 = -1531567133;
																			num7 = -1531567133;
																		}
																		else
																		{
																			num6 = -295992050;
																			num7 = -295992050;
																		}
																		num5 = num6 ^ (int)(num2 * 950104880);
																		continue;
																	}
																	default:
																		goto end_IL_04d7;
																	case 0u:
																		break;
																	case 3u:
																		goto end_IL_04d7;
																	}
																	goto IL_04f9;
																	continue;
																	end_IL_04d7:
																	break;
																}
																break;
															}
														}
														catch
														{
														}
														if (_why.Length <= 0)
														{
															goto IL_0549;
														}
														text4 = _why;
														goto IL_058f;
													}
													goto IL_05da;
												}
												IL_0206:
												flag = (byte)num8 != 0;
												num4 = -865897247;
												continue;
												IL_05da:
												_fixer = process;
												_joined = 0L;
												num9 = -1691990606;
												goto IL_05a3;
												IL_05a3:
												while (true)
												{
													switch ((num2 = (uint)(num9 ^ -2011458047)) % 9)
													{
													case 7u:
														TacLog.Write(_003CModule_003E.smethod_5<string>(-1306721879));
														num9 = -445321556;
														continue;
													case 4u:
														TacMouseKeeper.Diag(_003CModule_003E.smethod_5<string>(-1672716033));
														num9 = -722880926;
														continue;
													case 3u:
														break;
													case 2u:
													{
														int num10;
														int num11;
														if (!_announced)
														{
															num10 = -920366921;
															num11 = -920366921;
														}
														else
														{
															num10 = -1537718413;
															num11 = -1537718413;
														}
														num9 = num10 ^ ((int)num2 * -811979995);
														continue;
													}
													case 1u:
														goto IL_0579;
													case 0u:
														_announced = true;
														num9 = -217710914;
														continue;
													default:
														return;
													case 5u:
														goto IL_05da;
													case 8u:
														throw new TacException(_003CModule_003E.smethod_5<string>(2056053127) + text5 + _003CModule_003E.smethod_3<string>(-1107319697));
													case 6u:
														return;
													}
													break;
												}
												goto IL_0549;
												IL_0579:
												text4 = _003CModule_003E.smethod_6<string>(-174430559) + SafeExit(process);
												goto IL_058f;
												IL_058f:
												text5 = text4;
												num9 = -809705008;
												goto IL_05a3;
												IL_0549:
												num9 = -2011623874;
												goto IL_05a3;
											}
											break;
										}
									}
								}
								}
								break;
							}
						}
					}
					catch (Exception ex)
					{
						try
						{
							File.Delete(text3);
						}
						catch
						{
						}
						try
						{
							if (tacAdb != null)
							{
								while (true)
								{
									IL_067f:
									int num16 = -1744135704;
									while (true)
									{
										switch ((num2 = (uint)(num16 ^ -2011458047)) % 3)
										{
										case 2u:
											goto IL_0631;
										default:
											goto end_IL_0661;
										case 0u:
											break;
										case 1u:
											goto end_IL_0661;
										}
										goto IL_067f;
										IL_0631:
										tacAdb.Shell(_003CModule_003E.smethod_5<string>(1217080066), _003CModule_003E.smethod_5<string>(-1772818024), text);
										num16 = -1447383358;
										continue;
										end_IL_0661:
										break;
									}
									break;
								}
							}
						}
						catch
						{
						}
						int num17;
						if (flag2)
						{
							num17 = 0;
							goto IL_069e;
						}
						goto IL_074f;
						IL_069e:
						flag3 = (byte)num17 != 0;
						_retryAt = Environment.TickCount64 + ((!flag3) ? 15000 : 600000);
						int num18 = -2034066364;
						goto IL_0725;
						IL_0725:
						while (true)
						{
							switch ((num2 = (uint)(num18 ^ -2011458047)) % 6)
							{
							case 4u:
								break;
							case 3u:
								_failures++;
								num18 = ((int)num2 * -673587443) ^ -1968077494;
								continue;
							case 2u:
								TacMouseKeeper.Diag(_003CModule_003E.smethod_6<string>(-164374591) + ex.Message);
								num18 = -630472599;
								continue;
							case 1u:
							{
								int num19;
								int num20;
								if (!flag3)
								{
									num19 = 559327570;
									num20 = 559327570;
								}
								else
								{
									num19 = 1213786141;
									num20 = 1213786141;
								}
								num18 = num19 ^ ((int)num2 * -1413914920);
								continue;
							}
							default:
								return;
							case 5u:
								goto IL_074f;
							case 0u:
								return;
							}
							break;
						}
						num17 = ((ex is TacException) ? 1 : 0);
						goto IL_069e;
						IL_074f:
						num18 = -825326351;
						goto IL_0725;
					}
				}
				break;
			}
		}
	}

	private static string Short(string s)
	{
		if (s.Length <= 120)
		{
			return s;
		}
		return s.Substring(0, 120);
	}

	private static void Line(string? line, ManualResetEventSlim ready)
	{
		if (string.IsNullOrWhiteSpace(line))
		{
			goto IL_00df;
		}
		goto IL_01d7;
		IL_00df:
		int num = 1094792022;
		goto IL_0180;
		IL_0180:
		bool flag = default;
		string[] array = default;
		long result = default;
		string text = default;
		while (true)
		{
			uint num2;
			switch ((num2 = (uint)(num ^ 0x54C48695)) % 17)
			{
			case 15u:
				break;
			case 14u:
				goto IL_003e;
			case 13u:
				flag = false;
				num = 512711465;
				continue;
			case 12u:
			{
				int num5;
				int num6;
				if (array.Length != 4)
				{
					num5 = 1281459885;
					num6 = 1281459885;
				}
				else
				{
					num5 = 955481810;
					num6 = 955481810;
				}
				num = num5 ^ (int)(num2 * 1748989794);
				continue;
			}
			case 10u:
				ready.Set();
				num = ((int)num2 * -1160348920) ^ -1007535686;
				continue;
			case 9u:
				goto IL_00ad;
			case 8u:
				goto end_IL_0180;
			case 7u:
				goto IL_00e9;
			case 6u:
				_why = Short(line.Trim());
				num = 1161645739;
				continue;
			case 5u:
				Interlocked.Exchange(ref _joined, result);
				num = (int)((num2 * 252341583) ^ 0x68B28182);
				continue;
			case 2u:
				flag = true;
				num = 512711465;
				continue;
			case 0u:
			{
				int num3;
				int num4;
				if (long.TryParse(array[2], out result))
				{
					num3 = 716800162;
					num4 = 716800162;
				}
				else
				{
					num3 = 436629679;
					num4 = 436629679;
				}
				num = num3 ^ ((int)num2 * -10105542);
				continue;
			}
			default:
				return;
			case 11u:
				goto IL_01d7;
			case 1u:
				return;
			case 3u:
				return;
			case 4u:
				return;
			case 16u:
				return;
			}
			int num7;
			if (!(text == _003CModule_003E.smethod_5<string>(-87989140)))
			{
				num = 271971196;
				num7 = 271971196;
			}
			else
			{
				num = 672258457;
				num7 = 672258457;
			}
			continue;
			IL_00e9:
			int num8;
			if (array[0] == _003CModule_003E.smethod_4<string>(1442705606))
			{
				num = 1257163239;
				num8 = 1257163239;
			}
			else
			{
				num = 1052533298;
				num8 = 1052533298;
			}
			continue;
			IL_003e:
			int num9;
			if (flag)
			{
				num = 803617083;
				num9 = 803617083;
			}
			else
			{
				num = 1784202289;
				num9 = 1784202289;
			}
			continue;
			IL_00ad:
			text = array[0];
			int num10;
			if (!(text == _003CModule_003E.smethod_5<string>(-111776865)))
			{
				num = 736299684;
				num10 = 736299684;
			}
			else
			{
				num = 672258457;
				num10 = 672258457;
			}
			continue;
			end_IL_0180:
			break;
		}
		goto IL_00df;
		IL_01d7:
		array = line.Trim().Split(' ');
		num = 670213639;
		goto IL_0180;
	}

	private static void Stop(string why)
	{
		Process fixer = _fixer;
		while (true)
		{
			int num = -2117719276;
			while (true)
			{
				int num6;
				uint num2;
				switch ((num2 = (uint)(num ^ -2073899015)) % 4)
				{
				case 1u:
				{
					int num7;
					if (fixer == null)
					{
						num6 = 1791884202;
						num7 = 1791884202;
					}
					else
					{
						num6 = 1343710589;
						num7 = 1343710589;
					}
					goto IL_0023;
				}
				case 2u:
					break;
				default:
				{
					_fixer = null;
					try
					{
						fixer.StandardInput.Close();
					}
					catch
					{
					}
					try
					{
						if (!fixer.WaitForExit(3000))
						{
							while (true)
							{
								IL_00ad:
								int num3 = -1833208022;
								while (true)
								{
									switch ((num2 = (uint)(num3 ^ -2073899015)) % 3)
									{
									case 1u:
										goto IL_007c;
									default:
										goto end_IL_0090;
									case 2u:
										break;
									case 0u:
										goto end_IL_0090;
									}
									goto IL_00ad;
									IL_007c:
									fixer.Kill(entireProcessTree: true);
									num3 = ((int)num2 * -126922637) ^ 0x1BE03DB4;
									continue;
									end_IL_0090:
									break;
								}
								break;
							}
						}
					}
					catch
					{
					}
					long num4 = Interlocked.Exchange(ref _joined, 0L);
					_session += num4;
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(38, 2);
					while (true)
					{
						int num5 = -418824980;
						while (true)
						{
							switch ((num2 = (uint)(num5 ^ -2073899015)) % 4)
							{
							case 3u:
								defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_4<string>(985624252));
								defaultInterpolatedStringHandler.AppendFormatted(num4);
								defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_4<string>(35214522));
								num5 = -749658301;
								continue;
							case 1u:
								defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_5<string>(-274427598));
								defaultInterpolatedStringHandler.AppendFormatted(why);
								num5 = -1004906590;
								continue;
							case 0u:
								break;
							default:
								TacMouseKeeper.Diag(defaultInterpolatedStringHandler.ToStringAndClear());
								try
								{
									fixer.Dispose();
									return;
								}
								catch
								{
									return;
								}
							}
							break;
						}
					}
				}
				case 3u:
					return;
				}
				break;
				IL_0023:
				num = num6 ^ (int)(num2 * 702398440);
			}
		}
	}

	private static string SafeExit(Process p)
	{
		string result = default;
		try
		{
			result = (p.HasExited ? p.ExitCode.ToString(CultureInfo.InvariantCulture) : _003CModule_003E.smethod_5<string>(-174325607));
		}
		catch
		{
			while (true)
			{
				IL_0058:
				int num = -103476153;
				while (true)
				{
					switch ((uint)(num ^ -274887346) % 3u)
					{
					case 1u:
						goto IL_002d;
					default:
						goto end_IL_003d;
					case 2u:
						break;
					case 0u:
						goto end_IL_003d;
					}
					goto IL_0058;
					IL_002d:
					result = _003CModule_003E.smethod_3<string>(1109058055);
					num = -1157923285;
					continue;
					end_IL_003d:
					break;
				}
				break;
			}
		}
		return result;
	}

	[DllImport("user32.dll")]
	private static extern nuint SetTimer(nint hwnd, nuint id, uint ms, TimerProc proc);

	static TacCameraFix()
	{
		while (true)
		{
			int num = -592762804;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -2089436406)) % 4)
				{
				case 3u:
					_why = "";
					num = (int)(num2 * 1761744160) ^ -1749998661;
					continue;
				case 2u:
					_retryAt = -4611686018427387904L;
					_pubgCheckedAt = -4611686018427387904L;
					num = ((int)num2 * -1646948389) ^ 0x1EA8C4A7;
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
}
