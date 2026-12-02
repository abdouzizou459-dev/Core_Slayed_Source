using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;

namespace PanelLoop.Core.Tac;

public static class TacCrashRecords
{
	public sealed record Crash(DateTime At, string Process, string Abi, string Signal, string Where, string Abort, string Uptime)
	{
		public override string ToString()
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(5, 7);
			while (true)
			{
				int num = 1057913245;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ 0x3E17325C)) % 8)
					{
					case 7u:
						defaultInterpolatedStringHandler.AppendFormatted(Abi);
						defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_4<string>(503971802));
						num = 597008175;
						continue;
					case 6u:
						defaultInterpolatedStringHandler.AppendFormatted((Abort.Length > 0) ? (_003CModule_003E.smethod_4<string>(-2104586779) + Abort) : "");
						num = 312248340;
						continue;
					case 5u:
						defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_2<string>(-951030743));
						num = 1759224851;
						continue;
					case 3u:
						defaultInterpolatedStringHandler.AppendFormatted(Signal);
						defaultInterpolatedStringHandler.AppendFormatted((Uptime.Length > 0) ? (_003CModule_003E.smethod_2<string>(566976146) + Uptime) : "");
						defaultInterpolatedStringHandler.AppendFormatted((Where.Length > 0) ? (_003CModule_003E.smethod_2<string>(353765911) + Where) : "");
						num = 1861962370;
						continue;
					case 2u:
						defaultInterpolatedStringHandler.AppendFormatted(Process);
						num = (int)(num2 * 613426307) ^ -93597497;
						continue;
					case 1u:
						defaultInterpolatedStringHandler.AppendFormatted(At, _003CModule_003E.smethod_4<string>(732512479));
						defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_6<string>(1403119222));
						num = 2125204406;
						continue;
					case 4u:
						break;
					default:
						return defaultInterpolatedStringHandler.ToStringAndClear();
					}
					break;
				}
			}
		}

		[CompilerGenerated]
		private bool PrintMembers(StringBuilder builder)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			while (true)
			{
				int num = -753858884;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -1016225702)) % 11)
					{
					case 10u:
						builder.Append(_003CModule_003E.smethod_3<string>(-1409560558));
						builder.Append(At.ToString());
						num = -2064227987;
						continue;
					case 8u:
						builder.Append(_003CModule_003E.smethod_4<string>(46890448));
						builder.Append((object?)Process);
						builder.Append(_003CModule_003E.smethod_3<string>(1095017218));
						builder.Append((object?)Abi);
						builder.Append(_003CModule_003E.smethod_5<string>(645810820));
						num = -376418213;
						continue;
					case 7u:
						builder.Append((object?)Signal);
						num = (int)(num2 * 235381314) ^ -1156842866;
						continue;
					case 6u:
						builder.Append(_003CModule_003E.smethod_5<string>(839132040));
						num = -1508986266;
						continue;
					case 5u:
						builder.Append((object?)Where);
						num = ((int)num2 * -768359806) ^ -181886348;
						continue;
					case 4u:
						builder.Append(_003CModule_003E.smethod_6<string>(-1213738613));
						num = -1077138543;
						continue;
					case 3u:
						builder.Append((object?)Uptime);
						num = ((int)num2 * -2073049772) ^ -1873269455;
						continue;
					case 1u:
						builder.Append((object?)Abort);
						num = (int)(num2 * 988305020) ^ -1866499619;
						continue;
					case 0u:
						builder.Append(_003CModule_003E.smethod_6<string>(-138739793));
						num = -2088408171;
						continue;
					case 2u:
						break;
					default:
						return true;
					}
					break;
				}
			}
		}

		[CompilerGenerated]
		public bool Equals(Crash? other)
		{
			if ((object)this != other)
			{
				while (true)
				{
					int num = 913448489;
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)(num ^ 0x5B461568)) % 12)
						{
						case 11u:
						{
							int num15;
							int num16;
							if (!EqualityComparer<DateTime>.Default.Equals(At__BackingField, other.At__BackingField))
							{
								num15 = 1321259217;
								num16 = 1321259217;
							}
							else
							{
								num15 = 599806176;
								num16 = 599806176;
							}
							num = num15 ^ ((int)num2 * -208611978);
							continue;
						}
						case 10u:
						{
							int num5;
							int num6;
							if (EqualityComparer<string>.Default.Equals(Process__BackingField, other.Process__BackingField))
							{
								num5 = -1194613122;
								num6 = -1194613122;
							}
							else
							{
								num5 = -601373769;
								num6 = -601373769;
							}
							num = num5 ^ (int)(num2 * 1389638958);
							continue;
						}
						case 9u:
						{
							int num17;
							int num18;
							if ((object)other != null)
							{
								num17 = 426957407;
								num18 = 426957407;
							}
							else
							{
								num17 = 1004131520;
								num18 = 1004131520;
							}
							num = num17 ^ (int)(num2 * 1823987723);
							continue;
						}
						case 8u:
						{
							int num7;
							int num8;
							if (EqualityContract == other.EqualityContract)
							{
								num7 = -1892653445;
								num8 = -1892653445;
							}
							else
							{
								num7 = -1703065233;
								num8 = -1703065233;
							}
							num = num7 ^ ((int)num2 * -1395816665);
							continue;
						}
						case 6u:
						{
							int num13;
							int num14;
							if (!EqualityComparer<string>.Default.Equals(Abi__BackingField, other.Abi__BackingField))
							{
								num13 = 310980337;
								num14 = 310980337;
							}
							else
							{
								num13 = 808169318;
								num14 = 808169318;
							}
							num = num13 ^ ((int)num2 * -721923959);
							continue;
						}
						case 5u:
						{
							int num9;
							int num10;
							if (EqualityComparer<string>.Default.Equals(Where__BackingField, other.Where__BackingField))
							{
								num9 = 2103645109;
								num10 = 2103645109;
							}
							else
							{
								num9 = 1873877528;
								num10 = 1873877528;
							}
							num = num9 ^ ((int)num2 * -1842460153);
							continue;
						}
						case 4u:
						{
							int num11;
							int num12;
							if (EqualityComparer<string>.Default.Equals(Signal__BackingField, other.Signal__BackingField))
							{
								num11 = -1367257847;
								num12 = -1367257847;
							}
							else
							{
								num11 = -970432769;
								num12 = -970432769;
							}
							num = num11 ^ (int)(num2 * 745893761);
							continue;
						}
						case 2u:
						{
							int num3;
							int num4;
							if (!EqualityComparer<string>.Default.Equals(Abort__BackingField, other.Abort__BackingField))
							{
								num3 = 544953231;
								num4 = 544953231;
							}
							else
							{
								num3 = 565007349;
								num4 = 565007349;
							}
							num = num3 ^ ((int)num2 * -1987418258);
							continue;
						}
						case 3u:
							break;
						case 1u:
							return EqualityComparer<string>.Default.Equals(Uptime__BackingField, other.Uptime__BackingField);
						case 7u:
							return false;
						default:
							goto end_IL_0209;
						}
						break;
					}
					continue;
					end_IL_0209:
					break;
				}
			}
			return true;
		}

		[CompilerGenerated]
		private Crash(Crash original)
		{
			while (true)
			{
				int num = -1990749753;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -8728189)) % 6)
					{
					case 5u:
						Process__BackingField = original.Process__BackingField;
						Abi__BackingField = original.Abi__BackingField;
						Signal__BackingField = original.Signal__BackingField;
						num = ((int)num2 * -968442688) ^ 0x799983E;
						continue;
					case 4u:
						At__BackingField = original.At__BackingField;
						num = (int)(num2 * 1301009691) ^ -309455940;
						continue;
					case 3u:
						Where__BackingField = original.Where__BackingField;
						num = ((int)num2 * -1584481074) ^ -2112906602;
						continue;
					case 1u:
						Abort__BackingField = original.Abort__BackingField;
						Uptime__BackingField = original.Uptime__BackingField;
						num = ((int)num2 * -766484929) ^ -1756692692;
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

		[CompilerGenerated]
		public void Deconstruct(out DateTime At, out string Process, out string Abi, out string Signal, out string Where, out string Abort, out string Uptime)
		{
			At = this.At;
			while (true)
			{
				int num = 1315202440;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ 0x579C11C)) % 6)
					{
					case 4u:
						Signal = this.Signal;
						num = (int)(num2 * 1531686927) ^ -1371746988;
						continue;
					case 2u:
						Process = this.Process;
						num = (int)((num2 * 1581973036) ^ 0x389C34AF);
						continue;
					case 1u:
						Abi = this.Abi;
						num = (int)((num2 * 1091909609) ^ 0x7AE7AF33);
						continue;
					case 0u:
						Where = this.Where;
						Abort = this.Abort;
						num = (int)((num2 * 1562073558) ^ 0x144DECD1);
						continue;
					case 5u:
						break;
					default:
						Uptime = this.Uptime;
						return;
					}
					break;
				}
			}
		}
	}

	public static List<Crash> Since(TacEnvironment env, DateTime since, int max = 8)
	{
		List<Crash> list = new List<Crash>();
		List<Crash> result = default;
		Ext4Inode ext4Inode = default;
		long num12 = default;
		(string, uint, byte) current = default;
		bool flag = default;
		bool flag2 = default;
		long size = default;
		Ext4Inode ext4Inode2 = default;
		while (true)
		{
			int num = -1920484453;
			while (true)
			{
				int num20;
				uint num2;
				switch ((num2 = (uint)(num ^ -2048697046)) % 4)
				{
				case 1u:
				{
					int num21;
					if (env.IsVmRunning())
					{
						num20 = 2130613703;
						num21 = 2130613703;
					}
					else
					{
						num20 = 635944378;
						num21 = 635944378;
					}
					goto IL_0026;
				}
				case 0u:
					break;
				default:
					try
					{
						string path = Path.Combine(env.Root, _003CModule_003E.smethod_2<string>(372732363), _003CModule_003E.smethod_4<string>(602881326));
						while (true)
						{
							IL_00c6:
							int num3 = -884530311;
							while (true)
							{
								int num18;
								switch ((num2 = (uint)(num3 ^ -2048697046)) % 4)
								{
								case 3u:
								{
									int num19;
									if (File.Exists(path))
									{
										num18 = -399240069;
										num19 = -399240069;
									}
									else
									{
										num18 = -1002167026;
										num19 = -1002167026;
									}
									goto IL_009a;
								}
								case 2u:
									break;
								case 0u:
									result = list;
									goto end_IL_005a;
								default:
								{
									DynamicVhd dynamicVhd = new DynamicVhd(path);
									try
									{
										Ext4Filesystem ext4Filesystem = new Ext4Filesystem(dynamicVhd);
										while (true)
										{
											IL_0174:
											int num4 = -642339779;
											while (true)
											{
												switch ((num2 = (uint)(num4 ^ -2048697046)) % 6)
												{
												case 3u:
												{
													ext4Inode = ext4Filesystem.TryResolve(_003CModule_003E.smethod_2<string>(-593490754));
													int num16;
													if (ext4Inode != null)
													{
														num4 = -1891544454;
														num16 = -1891544454;
													}
													else
													{
														num4 = -825293240;
														num16 = -825293240;
													}
													continue;
												}
												case 2u:
													result = list;
													num4 = (int)((num2 * 1746917483) ^ 0x31096793);
													continue;
												case 0u:
													num12 = new DateTimeOffset(since).ToUnixTimeSeconds();
													num4 = -1625580884;
													continue;
												case 5u:
													break;
												case 1u:
													goto end_IL_014a;
												default:
												{
													IEnumerator<(string, uint, byte)> enumerator = (from e in ext4Filesystem.ListDirectory(ext4Inode)
														where e.Name.StartsWith(_003CModule_003E.smethod_6<string>(1976061959), StringComparison.Ordinal) && !e.Name.EndsWith(_003CModule_003E.smethod_4<string>(1526875576))
														select e).GetEnumerator();
													try
													{
														while (true)
														{
															IL_03bc:
															int num5;
															int num6;
															if (enumerator.MoveNext())
															{
																num5 = -1858009714;
																num6 = -1858009714;
															}
															else
															{
																num5 = -409644803;
																num6 = -409644803;
															}
															while (true)
															{
																switch ((num2 = (uint)(num5 ^ -2048697046)) % 15)
																{
																case 14u:
																	current = enumerator.Current;
																	num5 = -1789534081;
																	continue;
																case 13u:
																{
																	int num9;
																	if (!flag)
																	{
																		num5 = -843652353;
																		num9 = -843652353;
																	}
																	else
																	{
																		num5 = -2020537512;
																		num9 = -2020537512;
																	}
																	continue;
																}
																case 12u:
																	flag2 = true;
																	num5 = -1290138260;
																	continue;
																case 11u:
																{
																	int num10;
																	int num11;
																	if (size <= 4000000L)
																	{
																		num10 = -1775011906;
																		num11 = -1775011906;
																	}
																	else
																	{
																		num10 = -1781915623;
																		num11 = -1781915623;
																	}
																	num5 = num10 ^ ((int)num2 * -878115600);
																	continue;
																}
																case 10u:
																{
																	int num13;
																	int num14;
																	if (!flag)
																	{
																		num13 = -1948881450;
																		num14 = -1948881450;
																	}
																	else
																	{
																		num13 = -890463487;
																		num14 = -890463487;
																	}
																	num5 = num13 ^ (int)(num2 * 990167349);
																	continue;
																}
																case 8u:
																	num5 = -1858009714;
																	continue;
																case 7u:
																	ext4Inode2 = ext4Filesystem.Inode(current.Item2);
																	flag = ext4Inode2.MTime < num12;
																	num5 = (int)((num2 * 1721817771) ^ 0x5BA8CD96);
																	continue;
																case 6u:
																{
																	string text = Encoding.UTF8.GetString(ext4Filesystem.ReadFile(ext4Inode2), 0, (int)Math.Min(ext4Inode2.Size, 24000L));
																	list.Add(Parse(text, DateTimeOffset.FromUnixTimeSeconds(ext4Inode2.MTime).LocalDateTime));
																	num5 = ((int)num2 * -1053616247) ^ -1323319131;
																	continue;
																}
																case 5u:
																	flag2 = false;
																	num5 = -279115471;
																	continue;
																case 4u:
																{
																	int num7;
																	int num8;
																	if (size == 0L)
																	{
																		num7 = 469486485;
																		num8 = 469486485;
																	}
																	else
																	{
																		num7 = 242837006;
																		num8 = 242837006;
																	}
																	num5 = num7 ^ (int)(num2 * 1984963607);
																	continue;
																}
																case 3u:
																	num5 = ((int)num2 * -1746228192) ^ -465036815;
																	continue;
																case 2u:
																	flag = flag2;
																	num5 = -656840074;
																	continue;
																case 0u:
																	size = ext4Inode2.Size;
																	num5 = (int)((num2 * 1664654043) ^ 0x31C7E489);
																	continue;
																default:
																	goto end_IL_035e;
																case 1u:
																	break;
																case 9u:
																	goto end_IL_035e;
																}
																goto IL_03bc;
																continue;
																end_IL_035e:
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
																IL_0405:
																int num15 = -1234551181;
																while (true)
																{
																	switch ((num2 = (uint)(num15 ^ -2048697046)) % 3)
																	{
																	case 1u:
																		goto IL_03d2;
																	default:
																		goto end_IL_03e7;
																	case 2u:
																		break;
																	case 0u:
																		goto end_IL_03e7;
																	}
																	goto IL_0405;
																	IL_03d2:
																	enumerator.Dispose();
																	num15 = (int)((num2 * 395357197) ^ 0x12719A38);
																	continue;
																	end_IL_03e7:
																	break;
																}
																break;
															}
														}
													}
													goto end_IL_00a4;
												}
												}
												goto IL_0174;
												continue;
												end_IL_014a:
												break;
											}
											break;
										}
									}
									finally
									{
										if (dynamicVhd != null)
										{
											while (true)
											{
												IL_0446:
												int num17 = -1222202208;
												while (true)
												{
													switch ((num2 = (uint)(num17 ^ -2048697046)) % 3)
													{
													case 2u:
														goto IL_0414;
													default:
														goto end_IL_0428;
													case 0u:
														break;
													case 1u:
														goto end_IL_0428;
													}
													goto IL_0446;
													IL_0414:
													((IDisposable)dynamicVhd).Dispose();
													num17 = ((int)num2 * -1434321839) ^ -285070738;
													continue;
													end_IL_0428:
													break;
												}
												break;
											}
										}
									}
									goto end_IL_005a;
								}
								}
								goto IL_00c6;
								IL_009a:
								num3 = num18 ^ ((int)num2 * -983996932);
								continue;
								end_IL_00a4:
								break;
							}
							break;
						}
						goto IL_0453;
						end_IL_005a:;
					}
					catch
					{
						goto IL_0453;
					}
					return result;
				case 3u:
					{
						return list;
					}
					IL_0453:
					return list.OrderByDescending((Crash c) => c.At).Take(max).ToList();
				}
				break;
				IL_0026:
				num = num20 ^ ((int)num2 * -965508946);
			}
		}
	}

	internal static Crash Parse(string text, DateTime at)
	{
		string text2 = smethod_0(_003CModule_003E.smethod_6<string>(-1198654661));
		string text6 = default;
		string text5 = default;
		while (true)
		{
			int num = 1091236133;
			while (true)
			{
				string text3;
				string text4;
				string abort;
				switch ((uint)(num ^ 0x6FE527D2) % 5u)
				{
				case 4u:
					text6 = smethod_0(_003CModule_003E.smethod_6<string>(1222606676));
					num = 123368055;
					continue;
				case 1u:
					text5 = smethod_0(_003CModule_003E.smethod_2<string>(1569374192));
					num = 7121665;
					continue;
				case 0u:
					text4 = smethod_0(_003CModule_003E.smethod_2<string>(505450954));
					if (text4.Length <= 0)
					{
						num = 1326906255;
						continue;
					}
					text3 = Path.GetFileName(text4);
					goto IL_00a8;
				case 2u:
					break;
				default:
					{
						text3 = "";
						goto IL_00a8;
					}
					IL_00a8:
					text4 = text3;
					abort = smethod_0(_003CModule_003E.smethod_2<string>(-1200230926));
					return new Crash(at, (text2.Length > 0) ? text2 : _003CModule_003E.smethod_6<string>(926203059), smethod_0(_003CModule_003E.smethod_6<string>(-1490030294)), text6 + ((text5.Length <= 0 || !(text5 != text2)) ? "" : (_003CModule_003E.smethod_6<string>(-1223794581) + text5)), text4, abort, smethod_0(_003CModule_003E.smethod_6<string>(-1761293991)));
				}
				break;
			}
		}
		string smethod_0(string pattern)
		{
			Match match = Regex.Match(text, pattern, RegexOptions.Multiline);
			if (match != null)
			{
				while (true)
				{
					int num2 = -1367878816;
					while (true)
					{
						uint num3;
						switch ((num3 = (uint)(num2 ^ -1592198655)) % 4)
						{
						case 1u:
						{
							int num4;
							int num5;
							if (match.Success)
							{
								num4 = 175434736;
								num5 = 175434736;
							}
							else
							{
								num4 = 181671915;
								num5 = 181671915;
							}
							num2 = num4 ^ (int)(num3 * 1633870417);
							continue;
						}
						case 2u:
							break;
						default:
							return match.Groups[1].Value.Trim();
						case 3u:
							goto end_IL_005b;
						}
						break;
					}
					continue;
					end_IL_005b:
					break;
				}
			}
			return "";
		}
	}
}
