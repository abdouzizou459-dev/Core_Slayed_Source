using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using PanelLoop.Core.Cloud;

namespace PanelLoop.Core.Tac;

public static class TacRenderScale
{
	private const int BaseWidth = 856;

	private const int BaseHeight = 720;

	private static string StandardFlag => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), _003CModule_003E.smethod_3<string>(739661763), _003CModule_003E.smethod_2<string>(-1771351112));

	public static bool StandardChosen
	{
		get
		{
			return File.Exists(StandardFlag);
		}
		private set
		{
			try
			{
				if (value)
				{
					goto IL_0042;
				}
				goto IL_006c;
				IL_0042:
				int num = -2131317514;
				goto IL_0047;
				IL_0047:
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -1501651074)) % 5)
					{
					case 4u:
						num = (int)((num2 * 1347680901) ^ 0x4EE34EB5);
						continue;
					case 1u:
						Directory.CreateDirectory(Path.GetDirectoryName(StandardFlag));
						File.WriteAllText(StandardFlag, "");
						num = (int)(num2 * 1488761556) ^ -446555678;
						continue;
					case 0u:
						break;
					default:
						return;
					case 2u:
						goto IL_006c;
					case 3u:
						return;
					}
					break;
				}
				goto IL_0042;
				IL_006c:
				File.Delete(StandardFlag);
				num = -1027532903;
				goto IL_0047;
			}
			catch
			{
			}
		}
	}

	public static float ScaleOf(TacScalePreset p)
	{
		float result = default;
		int num;
		switch (p)
		{
		case TacScalePreset.P1080:
			result = 1.5f;
			num = -2078537772;
			goto IL_006f;
		case TacScalePreset.P2K:
			goto IL_005d;
		default:
			goto IL_006a;
		case TacScalePreset.P4K:
			goto IL_00a5;
			IL_006f:
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -1597598811)) % 9)
				{
				case 8u:
					num = ((int)num2 * -1366384293) ^ 0x744B18F4;
					continue;
				case 7u:
					num = ((int)num2 * -105060865) ^ 0x635CEF64;
					continue;
				case 6u:
					num = (int)((num2 * 983847556) ^ 0x30CEA593);
					continue;
				case 4u:
					break;
				case 3u:
					result = 1f;
					num = -1041183265;
					continue;
				case 2u:
					goto IL_005d;
				case 0u:
					goto IL_006a;
				case 5u:
					goto IL_00a5;
				default:
					return result;
				}
				break;
			}
			goto case TacScalePreset.P1080;
			IL_00a5:
			result = 2.75f;
			num = -1041183265;
			goto IL_006f;
			IL_006a:
			num = -1108187043;
			goto IL_006f;
			IL_005d:
			result = 2f;
			num = -260625002;
			goto IL_006f;
		}
	}

	public static (int W, int H) BufferFor(float scale)
	{
		return (W: smethod_0(856f * scale), H: smethod_0(720f * scale));
	}

	private static string VhdPath(TacEnvironment env)
	{
		return Path.Combine(env.Root, _003CModule_003E.smethod_5<string>(1856453029), _003CModule_003E.smethod_2<string>(-693318812));
	}

	private static (string Path, Ext4Inode Inode, LibSpot Spot)? FindLib(Ext4Filesystem fs)
	{
		List<(string, Ext4Inode, string)> list = default;
		Ext4Inode ext4Inode = default;
		bool flag = default;
		string item = default;
		Ext4Inode ext4Inode2 = default;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = default;
		string text = default;
		Ext4Inode ext4Inode3 = default;
		Ext4Inode ext4Inode4 = default;
		(string, uint, byte) current3 = default;
		string text2 = default;
		(string, Ext4Inode, string) tuple = default;
		LibSpot spot = default;
		while (true)
		{
			int num = -1316084375;
			while (true)
			{
				int num15;
				uint num2;
				List<LibFile> libs;
				int num18;
				switch ((num2 = (uint)(num ^ -1409985246)) % 5)
				{
				case 3u:
					list = new List<(string, Ext4Inode, string)>();
					num = -841657038;
					continue;
				case 1u:
				{
					ext4Inode = fs.TryResolve(_003CModule_003E.smethod_4<string>(-753005801));
					int num14;
					if (ext4Inode != null)
					{
						num = -1278983533;
						num14 = -1278983533;
					}
					else
					{
						num = -1846274662;
						num14 = -1846274662;
					}
					continue;
				}
				case 4u:
					break;
				default:
				{
					using (List<(string, uint, byte)>.Enumerator enumerator = fs.ListDirectory(ext4Inode).GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							while (true)
							{
								(string, uint, byte) current = enumerator.Current;
								int num3 = -2007164980;
								while (true)
								{
									switch ((num2 = (uint)(num3 ^ -1409985246)) % 12)
									{
									case 11u:
										flag = true;
										num3 = -1698090889;
										continue;
									case 10u:
										break;
									case 8u:
										num3 = -1202915840;
										continue;
									case 7u:
										goto IL_00a9;
									case 6u:
										item = current.Item1;
										num3 = (int)(num2 * 1216473577) ^ -959079189;
										continue;
									case 5u:
										flag = false;
										num3 = -671059096;
										continue;
									case 4u:
										goto IL_00fb;
									case 3u:
										goto IL_0117;
									case 1u:
										num3 = ((int)num2 * -507139211) ^ 0x5FB365B1;
										continue;
									case 0u:
										ext4Inode2 = fs.Inode(current.Item2);
										num3 = ((int)num2 * -942139268) ^ 0x420B7BBE;
										continue;
									case 2u:
										goto end_IL_0170;
									default:
										goto IL_01c3;
									}
									if (flag)
									{
										goto end_IL_01b3;
									}
									num3 = -1966771154;
									continue;
									IL_01c3:
									using (List<(string, uint, byte)>.Enumerator enumerator2 = fs.ListDirectory(ext4Inode2).GetEnumerator())
									{
										while (enumerator2.MoveNext())
										{
											while (true)
											{
												(string, uint, byte) current2 = enumerator2.Current;
												if (!current2.Item1.Contains(_003CModule_003E.smethod_4<string>(-1660408354), StringComparison.Ordinal))
												{
													break;
												}
												int num4 = -726830513;
												while (true)
												{
													switch ((num2 = (uint)(num4 ^ -1409985246)) % 8)
													{
													case 7u:
														defaultInterpolatedStringHandler.AppendFormatted(current.Item1);
														defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_3<string>(-867768284));
														num4 = -1374727584;
														continue;
													case 6u:
														num4 = -1804420005;
														continue;
													case 5u:
														defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(10, 2);
														num4 = ((int)num2 * -1930991532) ^ 0x5EA2D846;
														continue;
													case 3u:
														break;
													case 2u:
														defaultInterpolatedStringHandler.AppendFormatted(current2.Item1);
														defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_2<string>(1135043490));
														num4 = -877636839;
														continue;
													case 0u:
														defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_2<string>(-1678693362));
														num4 = -244288259;
														continue;
													case 1u:
														goto end_IL_0295;
													default:
														goto IL_02f1;
													}
													text = defaultInterpolatedStringHandler.ToStringAndClear();
													ext4Inode3 = fs.TryResolve(text);
													if (ext4Inode3 == null)
													{
														goto end_IL_02c7;
													}
													num4 = (int)((num2 * 2031747213) ^ 0x1A50F0F9);
													continue;
													IL_02f1:
													using (List<(string, uint, byte)>.Enumerator enumerator3 = fs.ListDirectory(ext4Inode3).GetEnumerator())
													{
														while (true)
														{
															IL_04b6:
															int num5;
															int num6;
															if (enumerator3.MoveNext())
															{
																num5 = -64860114;
																num6 = -64860114;
															}
															else
															{
																num5 = -2016841899;
																num6 = -2016841899;
															}
															while (true)
															{
																switch ((num2 = (uint)(num5 ^ -1409985246)) % 13)
																{
																case 12u:
																{
																	int num11;
																	if (!(item == _003CModule_003E.smethod_3<string>(-235419184)))
																	{
																		num5 = -1645283085;
																		num11 = -1645283085;
																	}
																	else
																	{
																		num5 = -1825726818;
																		num11 = -1825726818;
																	}
																	continue;
																}
																case 11u:
																{
																	int num9;
																	int num10;
																	if (ext4Inode4 == null)
																	{
																		num9 = 1546243099;
																		num10 = 1546243099;
																	}
																	else
																	{
																		num9 = 1544188022;
																		num10 = 1544188022;
																	}
																	num5 = num9 ^ ((int)num2 * -480548164);
																	continue;
																}
																case 10u:
																	flag = false;
																	num5 = -1529764858;
																	continue;
																case 9u:
																	current3 = enumerator3.Current;
																	item = current3.Item1;
																	num5 = -749177797;
																	continue;
																case 8u:
																	list.Add((text2, ext4Inode4, current3.Item1));
																	num5 = (int)((num2 * 1718059087) ^ 0x79109F77);
																	continue;
																case 6u:
																	ext4Inode4 = fs.TryResolve(text2);
																	num5 = ((int)num2 * -1007304816) ^ -1282581246;
																	continue;
																case 4u:
																	text2 = text + _003CModule_003E.smethod_3<string>(-867768284) + current3.Item1 + _003CModule_003E.smethod_6<string>(-1499591);
																	num5 = -1352859837;
																	continue;
																case 3u:
																{
																	int num8;
																	if (item == _003CModule_003E.smethod_3<string>(-1434379182))
																	{
																		num5 = -1825726818;
																		num8 = -1825726818;
																	}
																	else
																	{
																		num5 = -441750234;
																		num8 = -441750234;
																	}
																	continue;
																}
																case 2u:
																	flag = true;
																	num5 = -1529764858;
																	continue;
																case 1u:
																{
																	int num7;
																	if (flag)
																	{
																		num5 = -1053433509;
																		num7 = -1053433509;
																	}
																	else
																	{
																		num5 = -2056805613;
																		num7 = -2056805613;
																	}
																	continue;
																}
																case 0u:
																	num5 = -64860114;
																	continue;
																default:
																	goto end_IL_0460;
																case 5u:
																	break;
																case 7u:
																	goto end_IL_0460;
																}
																goto IL_04b6;
																continue;
																end_IL_0460:
																break;
															}
															break;
														}
													}
													goto end_IL_02c7;
													continue;
													end_IL_0295:
													break;
												}
												continue;
												end_IL_02c7:
												break;
											}
										}
									}
									goto end_IL_01b3;
									IL_0117:
									int num12;
									if (item == _003CModule_003E.smethod_4<string>(-1703415531))
									{
										num3 = -312614171;
										num12 = -312614171;
									}
									else
									{
										num3 = -484503975;
										num12 = -484503975;
									}
									continue;
									IL_00a9:
									int num13;
									if (!(item == _003CModule_003E.smethod_3<string>(-1434379182)))
									{
										num3 = -854589277;
										num13 = -854589277;
									}
									else
									{
										num3 = -312614171;
										num13 = -312614171;
									}
									continue;
									IL_00fb:
									if (!ext4Inode2.IsDirectory)
									{
										goto end_IL_01b3;
									}
									num3 = ((int)num2 * -1737153177) ^ -1869626217;
									continue;
									end_IL_0170:
									break;
								}
								continue;
								end_IL_01b3:
								break;
							}
						}
					}
					if (list.Count != 0)
					{
						goto IL_0544;
					}
					goto IL_05e7;
				}
				case 2u:
					{
						return null;
					}
					IL_05e7:
					num15 = -604821895;
					goto IL_05b5;
					IL_05b5:
					while (true)
					{
						switch ((num2 = (uint)(num15 ^ -1409985246)) % 8)
						{
						case 7u:
						{
							int num16;
							int num17;
							if (tuple.Item1 != null)
							{
								num16 = -1486538088;
								num17 = -1486538088;
							}
							else
							{
								num16 = -296316681;
								num17 = -296316681;
							}
							num15 = num16 ^ ((int)num2 * -237470132);
							continue;
						}
						case 5u:
							break;
						case 4u:
							tuple = list.FirstOrDefault(((string Path, Ext4Inode Inode, string Abi) f) => f.Inode.Size == spot.Size);
							num15 = -1172800259;
							continue;
						case 0u:
							goto IL_05e7;
						default:
							return null;
						case 2u:
							return null;
						case 3u:
							return null;
						case 6u:
							return (tuple.Item1, tuple.Item2, spot);
						}
						break;
					}
					goto IL_0544;
					IL_0544:
					libs = list.Select(((string Path, Ext4Inode Inode, string Abi) f) => new LibFile
					{
						Size = f.Inode.Size,
						Abi = f.Abi
					}).ToList();
					spot = CloudRecipes.Picture(libs);
					if (spot == null)
					{
						num15 = -1073306032;
						num18 = -1073306032;
					}
					else
					{
						num15 = -1850104338;
						num18 = -1850104338;
					}
					goto IL_05b5;
				}
				break;
			}
		}
	}

	public static TacScaleState Read(TacEnvironment env)
	{
		string path = VhdPath(env);
		string item = default;
		Ext4Inode item2 = default;
		LibSpot item3 = default;
		long offset = default;
		TacScalePreset preset = default;
		float num5 = default;
		int num4 = default;
		int item4 = default;
		int item5 = default;
		while (true)
		{
			int num = 1808093256;
			while (true)
			{
				int num16;
				uint num2;
				switch ((num2 = (uint)(num ^ 0x74DA865D)) % 4)
				{
				case 1u:
				{
					int num17;
					if (!File.Exists(path))
					{
						num16 = 1076000845;
						num17 = 1076000845;
					}
					else
					{
						num16 = 860300388;
						num17 = 860300388;
					}
					goto IL_0027;
				}
				case 0u:
					break;
				case 2u:
					return new TacScaleState
					{
						Note = _003CModule_003E.smethod_4<string>(1601815867),
						Preset = TacScalePreset.Unknown
					};
				default:
				{
					DynamicVhd dynamicVhd = new DynamicVhd(path);
					try
					{
						Ext4Filesystem ext4Filesystem = new Ext4Filesystem(dynamicVhd);
						(string, Ext4Inode, LibSpot)? tuple;
						try
						{
							tuple = FindLib(ext4Filesystem);
						}
						catch (CloudUnavailableException ex)
						{
							return new TacScaleState
							{
								Preset = TacScalePreset.Unknown,
								Note = ex.Message
							};
						}
						if (!tuple.HasValue)
						{
							goto IL_02a4;
						}
						goto IL_02fc;
						IL_02fc:
						(string, Ext4Inode, LibSpot) value = tuple.Value;
						item = value.Item1;
						item2 = value.Item2;
						item3 = value.Item3;
						offset = ext4Filesystem.FileOffsetToGuestOffset(item2, item3.Offset);
						int num3 = 1347343023;
						goto IL_02a9;
						IL_02a4:
						num3 = 185256594;
						goto IL_02a9;
						IL_02a9:
						while (true)
						{
							float scale;
							(int W, int H) tuple2;
							switch ((num2 = (uint)(num3 ^ 0x74DA865D)) % 16)
							{
							case 14u:
								preset = TacScalePreset.P2K;
								num3 = ((int)num2 * -1357140923) ^ 0x45B606BE;
								continue;
							case 13u:
								preset = TacScalePreset.P4K;
								num3 = (int)(num2 * 1016848901) ^ -2047743703;
								continue;
							case 12u:
								break;
							case 11u:
								scale = num5;
								goto IL_011a;
							case 10u:
							{
								int num8;
								int num9;
								if (Math.Abs(num5 - 1.5f) >= 0.0001f)
								{
									num8 = 786438526;
									num9 = 786438526;
								}
								else
								{
									num8 = 1181899919;
									num9 = 1181899919;
								}
								num3 = num8 ^ ((int)num2 * -1158457638);
								continue;
							}
							case 9u:
								preset = TacScalePreset.Off;
								num3 = (int)(num2 * 1549691968) ^ -591916040;
								continue;
							case 8u:
							{
								int num10;
								int num11;
								if (num4 == -1)
								{
									num10 = 2111569545;
									num11 = 2111569545;
								}
								else
								{
									num10 = 1981052657;
									num11 = 1981052657;
								}
								num3 = num10 ^ (int)(num2 * 682313694);
								continue;
							}
							case 7u:
								goto IL_01b4;
							case 6u:
								preset = TacScalePreset.P1080;
								num3 = (int)((num2 * 661823722) ^ 0x3D32ECA4);
								continue;
							case 4u:
							{
								int num6;
								int num7;
								if (Math.Abs(num5 - 1f) >= 0.0001f)
								{
									num6 = -1083609691;
									num7 = -1083609691;
								}
								else
								{
									num6 = -1145144016;
									num7 = -1145144016;
								}
								num3 = num6 ^ ((int)num2 * -1152733791);
								continue;
							}
							case 2u:
							{
								byte[] array = dynamicVhd.ReadGuest(offset, 8);
								num4 = BinaryPrimitives.ReadInt32LittleEndian(array);
								num5 = BinaryPrimitives.ReadSingleLittleEndian(array.AsSpan(4));
								if (num4 != -1)
								{
									num3 = ((int)num2 * -134666766) ^ 0x7865A062;
									continue;
								}
								scale = 1f;
								goto IL_011a;
							}
							case 1u:
								goto IL_0277;
							case 0u:
								goto end_IL_02a9;
							case 3u:
								goto IL_02fc;
							default:
								return new TacScaleState
								{
									LibPath = item,
									Abi = item3.Abi,
									Inode = item2.Number,
									LibSize = item2.Size,
									Preset = preset,
									QualityLevel = num4,
									ContentScale = num5,
									BufferWidth = item4,
									BufferHeight = item5,
									Supported = true
								};
							case 15u:
								{
									return new TacScaleState
									{
										Preset = TacScalePreset.Unknown,
										Note = _003CModule_003E.smethod_6<string>(1073499229)
									};
								}
								IL_011a:
								tuple2 = BufferFor(scale);
								item4 = tuple2.W;
								item5 = tuple2.H;
								preset = TacScalePreset.Custom;
								num3 = 2112390965;
								continue;
							}
							int num12;
							if (num4 == 2)
							{
								num3 = 21008951;
								num12 = 21008951;
							}
							else
							{
								num3 = 276159928;
								num12 = 276159928;
							}
							continue;
							IL_0277:
							int num13;
							if (Math.Abs(num5 - 3f) < 0.0001f)
							{
								num3 = 1000657984;
								num13 = 1000657984;
							}
							else
							{
								num3 = 276159928;
								num13 = 276159928;
							}
							continue;
							IL_01b4:
							int num14;
							if (Math.Abs(num5 - 2f) < 0.0001f)
							{
								num3 = 1440890899;
								num14 = 1440890899;
							}
							else
							{
								num3 = 741653516;
								num14 = 741653516;
							}
							continue;
							end_IL_02a9:
							break;
						}
						goto IL_02a4;
					}
					finally
					{
						if (dynamicVhd != null)
						{
							while (true)
							{
								IL_03f3:
								int num15 = 1574801564;
								while (true)
								{
									switch ((num2 = (uint)(num15 ^ 0x74DA865D)) % 3)
									{
									case 2u:
										goto IL_03c1;
									default:
										goto end_IL_03d5;
									case 0u:
										break;
									case 1u:
										goto end_IL_03d5;
									}
									goto IL_03f3;
									IL_03c1:
									((IDisposable)dynamicVhd).Dispose();
									num15 = (int)(num2 * 2079217105) ^ -572659941;
									continue;
									end_IL_03d5:
									break;
								}
								break;
							}
						}
					}
				}
				}
				break;
				IL_0027:
				num = num16 ^ ((int)num2 * -2086652270);
			}
		}
	}

	public static bool IsOldEdit(int level, float scale)
	{
		if (level == 2)
		{
			while (true)
			{
				int num = 2004309192;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ 0xCA48D97)) % 5)
					{
					case 1u:
					{
						int num3;
						int num4;
						if (scale < 0.5f)
						{
							num3 = 1258281387;
							num4 = 1258281387;
						}
						else
						{
							num3 = 1465767866;
							num4 = 1465767866;
						}
						num = num3 ^ ((int)num2 * -1403312523);
						continue;
					}
					case 4u:
						break;
					case 0u:
						return scale <= 4f;
					case 3u:
						return false;
					default:
						goto end_IL_0052;
					}
					break;
				}
				continue;
				end_IL_0052:
				break;
			}
		}
		return false;
	}

	public static string? RestoreOriginal(TacEnvironment env)
	{
		if (env.IsVmRunning())
		{
			goto IL_000b;
		}
		goto IL_0128;
		IL_000b:
		int num = -55204859;
		goto IL_00ee;
		IL_00ee:
		TacScaleState tacScaleState = default;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = default;
		while (true)
		{
			uint num2;
			switch ((num2 = (uint)(num ^ -1120414912)) % 10)
			{
			case 9u:
				break;
			case 8u:
				Apply(env, TacScalePreset.Off, (string _) =>
				{
				}, 0f, remember: false);
				num = -664941022;
				continue;
			case 5u:
			{
				int num5;
				int num6;
				if (!IsOldEdit(tacScaleState.QualityLevel, tacScaleState.ContentScale))
				{
					num5 = -1123717711;
					num6 = -1123717711;
				}
				else
				{
					num5 = -1312119241;
					num6 = -1312119241;
				}
				num = num5 ^ ((int)num2 * -190143551);
				continue;
			}
			case 4u:
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(90, 2);
				defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_5<string>(-1110141201));
				defaultInterpolatedStringHandler.AppendFormatted(tacScaleState.QualityLevel);
				num = -362914558;
				continue;
			case 1u:
			{
				int num3;
				int num4;
				if (tacScaleState.Supported)
				{
					num3 = -532895501;
					num4 = -532895501;
				}
				else
				{
					num3 = -297662526;
					num4 = -297662526;
				}
				num = num3 ^ ((int)num2 * -550183560);
				continue;
			}
			case 0u:
				defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_2<string>(1061907135));
				num = -878120013;
				continue;
			case 6u:
				goto IL_0128;
			case 2u:
				return null;
			case 3u:
				return null;
			default:
				defaultInterpolatedStringHandler.AppendFormatted(tacScaleState.ContentScale);
				defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_3<string>(-1107319697));
				TacLog.Write(defaultInterpolatedStringHandler.ToStringAndClear());
				return _003CModule_003E.smethod_3<string>(-1045273137);
			}
			break;
		}
		goto IL_000b;
		IL_0128:
		tacScaleState = Read(env);
		num = -1155989387;
		goto IL_00ee;
	}

	public static string Apply(TacEnvironment env, TacScalePreset preset, Action<string> log, float customScale = 0f, bool remember = true)
	{
		if (env.IsVmRunning())
		{
			goto IL_0082;
		}
		goto IL_021d;
		IL_0082:
		int num = -34912252;
		goto IL_01ab;
		IL_01ab:
		bool flag = default;
		byte[] array = default;
		float num4 = default;
		string path = default;
		while (true)
		{
			uint num2;
			float num3;
			switch ((num2 = (uint)(num ^ -1032569566)) % 20)
			{
			case 19u:
			{
				int num5;
				int num6;
				if (preset != TacScalePreset.Off)
				{
					num5 = 654784205;
					num6 = 654784205;
				}
				else
				{
					num5 = 2031864162;
					num6 = 2031864162;
				}
				num = num5 ^ (int)(num2 * 490821911);
				continue;
			}
			case 18u:
				flag = false;
				num = -1379855972;
				continue;
			case 17u:
				BinaryPrimitives.WriteInt32LittleEndian(array, -1);
				BinaryPrimitives.WriteSingleLittleEndian(array.AsSpan(4), 1f);
				num = (int)((num2 * 455186365) ^ 0x5FBC7B1E);
				continue;
			case 16u:
				break;
			case 15u:
			{
				int num7;
				int num8;
				if (num4 <= 4f)
				{
					num7 = -317901426;
					num8 = -317901426;
				}
				else
				{
					num7 = -857063935;
					num8 = -857063935;
				}
				num = num7 ^ (int)(num2 * 990792754);
				continue;
			}
			case 14u:
				goto IL_00b9;
			case 11u:
				num = ((int)num2 * -2107887467) ^ 0x75460CFB;
				continue;
			case 10u:
				goto IL_00ec;
			case 9u:
				flag = true;
				num = -725871063;
				continue;
			case 8u:
				BinaryPrimitives.WriteInt32LittleEndian(array, 2);
				num = -555437529;
				continue;
			case 7u:
				path = VhdPath(env);
				array = new byte[8];
				if (preset != TacScalePreset.Custom)
				{
					num = -1210159650;
					continue;
				}
				num3 = customScale;
				goto IL_014a;
			case 6u:
				goto IL_0152;
			case 5u:
				BinaryPrimitives.WriteSingleLittleEndian(array.AsSpan(4), num4);
				num = (int)((num2 * 796620786) ^ 0x27C488CD);
				continue;
			case 4u:
				num3 = ScaleOf(preset);
				goto IL_014a;
			case 0u:
				StandardChosen = preset == TacScalePreset.Off;
				num = (int)((num2 * 815356516) ^ 0x33F66EC1);
				continue;
			case 3u:
				goto IL_021d;
			case 1u:
				throw new TacException(_003CModule_003E.smethod_3<string>(-2112756731));
			case 2u:
				throw new TacException(_003CModule_003E.smethod_5<string>(-630279532));
			case 12u:
				throw new TacException(_003CModule_003E.smethod_2<string>(-1863638900));
			default:
				goto IL_0256;
				IL_014a:
				num4 = num3;
				num = -333494903;
				continue;
			}
			break;
			IL_0152:
			int num9;
			if (!flag)
			{
				num = -950598130;
				num9 = -950598130;
			}
			else
			{
				num = -1765430918;
				num9 = -1765430918;
			}
			continue;
			IL_00ec:
			int num10;
			if (!(num4 < 0.5f))
			{
				num = -1529249023;
				num10 = -1529249023;
			}
			else
			{
				num = -710821673;
				num10 = -710821673;
			}
			continue;
			IL_00b9:
			int num11;
			if (!remember)
			{
				num = -641125439;
				num11 = -641125439;
			}
			else
			{
				num = -1874631582;
				num11 = -1874631582;
			}
		}
		goto IL_0082;
		IL_043f:
		int num12;
		float num16;
		string text = default;
		byte[] array2;
		long offset;
		int item = default;
		int item2 = default;
		while (true)
		{
			float scale;
			int num15;
			uint num2;
			(int W, int H) tuple;
			switch ((num2 = (uint)(num12 ^ -1032569566)) % 11)
			{
			case 4u:
				break;
			case 10u:
				if (!(Math.Abs(num16 - 1f) < 0.0001f))
				{
					num12 = (int)((num2 * 410416570) ^ 0x528EFD1A);
					continue;
				}
				break;
			case 9u:
			{
				string backupRoot = TacEnvironment.BackupRoot;
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(21, 1);
				defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_2<string>(-1556012940));
				defaultInterpolatedStringHandler.AppendFormatted(DateTime.Now, _003CModule_003E.smethod_5<string>(-2055615150));
				defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_6<string>(953322491));
				text = Path.Combine(backupRoot, defaultInterpolatedStringHandler.ToStringAndClear());
				File.WriteAllBytes(text, array2);
				log(_003CModule_003E.smethod_3<string>(-1652589317));
				num12 = -916471221;
				continue;
			}
			case 6u:
				goto IL_03fb;
			case 2u:
				goto end_IL_043f;
			case 1u:
				Directory.CreateDirectory(TacEnvironment.BackupRoot);
				num12 = -1593877451;
				continue;
			case 5u:
				goto IL_047e;
			case 7u:
				goto IL_04a7;
			case 0u:
				log(_003CModule_003E.smethod_3<string>(-1566498474));
				return "";
			default:
			{
				DynamicVhd dynamicVhd = new DynamicVhd(path, writable: true);
				try
				{
					if (!dynamicVhd.ReadGuest(offset, 8).AsSpan().SequenceEqual(array2))
					{
						num2 = 839835001u;
						throw new TacException(_003CModule_003E.smethod_2<string>(-459199169));
					}
					dynamicVhd.WriteGuest(offset, array);
				}
				finally
				{
					if (dynamicVhd != null)
					{
						while (true)
						{
							IL_0547:
							int num13 = -1556214619;
							while (true)
							{
								switch ((num2 = (uint)(num13 ^ -1032569566)) % 3)
								{
								case 1u:
									goto IL_0514;
								default:
									goto end_IL_0529;
								case 0u:
									break;
								case 2u:
									goto end_IL_0529;
								}
								goto IL_0547;
								IL_0514:
								((IDisposable)dynamicVhd).Dispose();
								num13 = (int)(num2 * 1171347674) ^ -1426624082;
								continue;
								end_IL_0529:
								break;
							}
							break;
						}
					}
				}
				DynamicVhd dynamicVhd2 = new DynamicVhd(path);
				try
				{
					if (!dynamicVhd2.ReadGuest(offset, 8).AsSpan().SequenceEqual(array))
					{
						num2 = 1207639588u;
						throw new TacException(_003CModule_003E.smethod_5<string>(322561044));
					}
				}
				finally
				{
					if (dynamicVhd2 != null)
					{
						while (true)
						{
							IL_05c5:
							int num14 = -2034076499;
							while (true)
							{
								switch ((num2 = (uint)(num14 ^ -1032569566)) % 3)
								{
								case 1u:
									goto IL_0592;
								default:
									goto end_IL_05a7;
								case 0u:
									break;
								case 2u:
									goto end_IL_05a7;
								}
								goto IL_05c5;
								IL_0592:
								((IDisposable)dynamicVhd2).Dispose();
								num14 = ((int)num2 * -1291718959) ^ 0x64DFF030;
								continue;
								end_IL_05a7:
								break;
							}
							break;
						}
					}
				}
				if (preset == TacScalePreset.Off)
				{
					scale = 1f;
					goto IL_05d8;
				}
				goto IL_060f;
			}
			case 8u:
				{
					throw new TacException(_003CModule_003E.smethod_2<string>(-736062533));
				}
				IL_060f:
				num15 = -1823708621;
				goto IL_05f1;
				IL_05f1:
				switch ((num2 = (uint)(num15 ^ -1032569566)) % 3)
				{
				case 1u:
					break;
				case 0u:
					goto IL_060f;
				default:
				{
					string obj;
					if (preset != TacScalePreset.Off)
					{
						DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(42, 2);
						defaultInterpolatedStringHandler2.AppendLiteral(_003CModule_003E.smethod_4<string>(-1730456151));
						defaultInterpolatedStringHandler2.AppendFormatted(item);
						defaultInterpolatedStringHandler2.AppendLiteral(_003CModule_003E.smethod_5<string>(-87989140));
						defaultInterpolatedStringHandler2.AppendFormatted(item2);
						defaultInterpolatedStringHandler2.AppendLiteral(_003CModule_003E.smethod_2<string>(666619223));
						obj = defaultInterpolatedStringHandler2.ToStringAndClear();
					}
					else
					{
						obj = _003CModule_003E.smethod_6<string>(-1749258511);
					}
					log(obj);
					return text;
				}
				}
				scale = num4;
				goto IL_05d8;
				IL_05d8:
				tuple = BufferFor(scale);
				item = tuple.W;
				item2 = tuple.H;
				num15 = -881641419;
				goto IL_05f1;
			}
			goto IL_0335;
			IL_047e:
			if (num16 <= 4f)
			{
				goto IL_0335;
			}
			goto IL_0492;
			IL_03fb:
			if (num16 >= 0.5f)
			{
				num12 = ((int)num2 * -1819552572) ^ 0x486E10AE;
				continue;
			}
			goto IL_0492;
			IL_0335:
			int num17;
			if (array2.AsSpan().SequenceEqual(array))
			{
				num12 = -236755892;
				num17 = -236755892;
			}
			else
			{
				num12 = -348643721;
				num17 = -348643721;
			}
			continue;
			end_IL_043f:
			break;
		}
		goto IL_0417;
		IL_04a7:
		int num18;
		if (num18 != 2)
		{
			goto IL_0492;
		}
		num12 = -598604957;
		goto IL_043f;
		IL_0492:
		num12 = -1106138934;
		goto IL_043f;
		IL_0256:
		DynamicVhd dynamicVhd3 = new DynamicVhd(path);
		try
		{
			Ext4Filesystem ext4Filesystem = new Ext4Filesystem(dynamicVhd3);
			(string, Ext4Inode, LibSpot) tuple2 = FindLib(ext4Filesystem) ?? throw new TacException(_003CModule_003E.smethod_2<string>(-340404659));
			offset = ext4Filesystem.FileOffsetToGuestOffset(tuple2.Item2, tuple2.Item3.Offset);
			array2 = dynamicVhd3.ReadGuest(offset, 8);
		}
		finally
		{
			if (dynamicVhd3 != null)
			{
				while (true)
				{
					IL_02f8:
					int num19 = -1313588514;
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)(num19 ^ -1032569566)) % 3)
						{
						case 2u:
							goto IL_02c5;
						default:
							goto end_IL_02da;
						case 0u:
							break;
						case 1u:
							goto end_IL_02da;
						}
						goto IL_02f8;
						IL_02c5:
						((IDisposable)dynamicVhd3).Dispose();
						num19 = ((int)num2 * -975506429) ^ -346062926;
						continue;
						end_IL_02da:
						break;
					}
					break;
				}
			}
		}
		num18 = BinaryPrimitives.ReadInt32LittleEndian(array2);
		num16 = BinaryPrimitives.ReadSingleLittleEndian(array2.AsSpan(4));
		if (num18 == -1)
		{
			goto IL_0417;
		}
		goto IL_04a7;
		IL_021d:
		int num20;
		if (preset != TacScalePreset.Unknown)
		{
			num = -692978296;
			num20 = -692978296;
		}
		else
		{
			num = -1223378749;
			num20 = -1223378749;
		}
		goto IL_01ab;
		IL_0417:
		num12 = -1955515774;
		goto IL_043f;
	}

	[CompilerGenerated]
	internal static int smethod_0(double v)
	{
		return (int)(Math.Round(v / 8.0) * 8.0);
	}
}
