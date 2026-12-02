using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;

namespace PanelLoop.Core.Tac;

public static class TacPackageRepair
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass7_0
	{
		public int pos;

		public byte[] data;

		public List<string> interned;

		public HashSet<string> packages;

		internal ReadOnlySpan<byte> method_0(int n)
		{
			if (pos + n > data.Length)
			{
				throw new EndOfStreamException();
			}
			Span<byte> span = data.AsSpan(pos, n);
			pos += n;
			return span;
		}

		internal ushort method_1()
		{
			return BinaryPrimitives.ReadUInt16BigEndian(method_0(2));
		}

		internal string method_2()
		{
			return Encoding.UTF8.GetString(method_0(method_1()));
		}

		internal string method_3()
		{
			ushort num = method_1();
			if (num != ushort.MaxValue)
			{
				goto IL_005b;
			}
			goto IL_008d;
			IL_005b:
			int num2 = 478237101;
			goto IL_0060;
			IL_0060:
			string text = default;
			while (true)
			{
				uint num3;
				switch ((num3 = (uint)(num2 ^ 0x55C9E263)) % 7)
				{
				case 5u:
				{
					int num4;
					int num5;
					if (num < interned.Count)
					{
						num4 = -1216158167;
						num5 = -1216158167;
					}
					else
					{
						num4 = -300291946;
						num5 = -300291946;
					}
					num2 = num4 ^ (int)(num3 * 283794961);
					continue;
				}
				case 4u:
					interned.Add(text);
					num2 = (int)(num3 * 426983438) ^ -485923079;
					continue;
				case 2u:
					break;
				case 1u:
					goto IL_008d;
				case 0u:
					return interned[num];
				case 3u:
					return "";
				default:
					return text;
				}
				break;
			}
			goto IL_005b;
			IL_008d:
			text = method_2();
			num2 = 857618739;
			goto IL_0060;
		}

		internal string? method_4(int kind)
		{
			if (kind <= 96)
			{
				goto IL_00e8;
			}
			goto IL_039d;
			IL_00e8:
			int num = -258810807;
			goto IL_0300;
			IL_0300:
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -1772737551)) % 31)
				{
				case 30u:
				{
					int num15;
					int num16;
					if (kind <= 48)
					{
						num15 = 1573357450;
						num16 = 1573357450;
					}
					else
					{
						num15 = 756501687;
						num16 = 756501687;
					}
					num = num15 ^ (int)(num2 * 1341426512);
					continue;
				}
				case 29u:
					method_0(8);
					num = -136580075;
					continue;
				case 28u:
				{
					int num21;
					int num22;
					if (kind == 48)
					{
						num21 = -2067017137;
						num22 = -2067017137;
					}
					else
					{
						num21 = -1497965895;
						num22 = -1497965895;
					}
					num = num21 ^ ((int)num2 * -62737297);
					continue;
				}
				case 27u:
				{
					int num7;
					int num8;
					if (kind == 112)
					{
						num7 = -761007183;
						num8 = -761007183;
					}
					else
					{
						num7 = -42506523;
						num8 = -42506523;
					}
					num = num7 ^ ((int)num2 * -1380353560);
					continue;
				}
				case 26u:
					num = (int)((num2 * 834780962) ^ 0x74497CFB);
					continue;
				case 25u:
				{
					int num19;
					int num20;
					if (kind == 128)
					{
						num19 = -968327221;
						num20 = -968327221;
					}
					else
					{
						num19 = -522470596;
						num20 = -522470596;
					}
					num = num19 ^ (int)(num2 * 575458503);
					continue;
				}
				case 24u:
					break;
				case 23u:
				{
					int num25;
					int num26;
					if (kind != 16)
					{
						num25 = 1233872128;
						num26 = 1233872128;
					}
					else
					{
						num25 = 1281558769;
						num26 = 1281558769;
					}
					num = num25 ^ (int)(num2 * 105130089);
					continue;
				}
				case 22u:
					num = ((int)num2 * -1226961239) ^ -57158792;
					continue;
				case 20u:
					num = (int)(num2 * 1056104975) ^ -1635442734;
					continue;
				case 18u:
					method_0(4);
					num = -1902547035;
					continue;
				case 17u:
				{
					int num13;
					int num14;
					if (kind == 144)
					{
						num13 = -1657933925;
						num14 = -1657933925;
					}
					else
					{
						num13 = -87996368;
						num14 = -87996368;
					}
					num = num13 ^ ((int)num2 * -1762383748);
					continue;
				}
				case 16u:
					goto IL_017d;
				case 15u:
				{
					int num9;
					int num10;
					if (kind == 208)
					{
						num9 = -285491030;
						num10 = -285491030;
					}
					else
					{
						num9 = -1652540523;
						num10 = -1652540523;
					}
					num = num9 ^ (int)(num2 * 1400258097);
					continue;
				}
				case 14u:
					goto IL_01ca;
				case 13u:
					num = ((int)num2 * -899992267) ^ 0x4F1C348F;
					continue;
				case 11u:
					goto IL_0200;
				case 10u:
					method_0(method_1());
					num = -1618288599;
					continue;
				case 9u:
				{
					int num23;
					int num24;
					if (kind == 176)
					{
						num23 = -1101142278;
						num24 = -1101142278;
					}
					else
					{
						num23 = -1478125345;
						num24 = -1478125345;
					}
					num = num23 ^ ((int)num2 * -2059970185);
					continue;
				}
				case 8u:
				{
					int num17;
					int num18;
					if (kind == 80)
					{
						num17 = 1925741207;
						num18 = 1925741207;
					}
					else
					{
						num17 = 1728299033;
						num18 = 1728299033;
					}
					num = num17 ^ (int)(num2 * 1564507767);
					continue;
				}
				case 7u:
				{
					int num11;
					int num12;
					if (kind == 160)
					{
						num11 = 368834761;
						num12 = 368834761;
					}
					else
					{
						num11 = 125658850;
						num12 = 125658850;
					}
					num = num11 ^ (int)(num2 * 1450853796);
					continue;
				}
				case 3u:
				{
					int num5;
					int num6;
					if (kind == 96)
					{
						num5 = -285084779;
						num6 = -285084779;
					}
					else
					{
						num5 = -1520356577;
						num6 = -1520356577;
					}
					num = num5 ^ (int)(num2 * 707169795);
					continue;
				}
				case 1u:
				{
					int num3;
					int num4;
					if (kind == 32)
					{
						num3 = 2139414565;
						num4 = 2139414565;
					}
					else
					{
						num3 = 462450016;
						num4 = 462450016;
					}
					num = num3 ^ ((int)num2 * -1323938533);
					continue;
				}
				case 21u:
					goto IL_039d;
				case 0u:
					return null;
				case 2u:
					return null;
				case 4u:
					return method_3();
				case 5u:
					return method_2();
				case 6u:
					return null;
				default:
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(25, 1);
					defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_4<string>(-111000569));
					defaultInterpolatedStringHandler.AppendFormatted(kind, _003CModule_003E.smethod_6<string>(2126406601));
					throw new InvalidDataException(defaultInterpolatedStringHandler.ToStringAndClear());
				}
				case 19u:
					return null;
				}
				break;
				IL_0200:
				int num27;
				if (kind > 176)
				{
					num = -1011720972;
					num27 = -1011720972;
				}
				else
				{
					num = -1309751929;
					num27 = -1309751929;
				}
				continue;
				IL_01ca:
				int num28;
				if (kind != 192)
				{
					num = -1677647911;
					num28 = -1677647911;
				}
				else
				{
					num = -180786430;
					num28 = -180786430;
				}
				continue;
				IL_017d:
				int num29;
				if (kind != 64)
				{
					num = -19193363;
					num29 = -19193363;
				}
				else
				{
					num = -985595501;
					num29 = -985595501;
				}
			}
			goto IL_00e8;
			IL_039d:
			int num30;
			if (kind <= 144)
			{
				num = -73499267;
				num30 = -73499267;
			}
			else
			{
				num = -313790110;
				num30 = -313790110;
			}
			goto IL_0300;
		}

		internal bool _003CLeftovers_003Eb__5(LeftoverPermission p)
		{
			return !packages.Contains(p.Owner);
		}
	}

	private const string PackagesXml = "/system/packages.xml";

	public static string RepairDir => Path.Combine(TacEnvironment.BackupRoot, _003CModule_003E.smethod_4<string>(109552950));

	private static string Vhd(TacEnvironment env)
	{
		return Path.Combine(env.Root, _003CModule_003E.smethod_2<string>(372732363), _003CModule_003E.smethod_2<string>(-693318812));
	}

	public static List<LeftoverPermission> FindLeftovers(TacEnvironment env)
	{
		DynamicVhd dynamicVhd = new DynamicVhd(Vhd(env));
		try
		{
			Ext4Filesystem ext4Filesystem = new Ext4Filesystem(dynamicVhd);
			return Leftovers(ext4Filesystem.ReadFile(ext4Filesystem.Resolve(_003CModule_003E.smethod_2<string>(-416455448))));
		}
		finally
		{
			if (dynamicVhd != null)
			{
				while (true)
				{
					IL_006e:
					int num = 297304148;
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)(num ^ 0x56436A14)) % 3)
						{
						case 2u:
							goto IL_003e;
						default:
							goto end_IL_0051;
						case 0u:
							break;
						case 1u:
							goto end_IL_0051;
						}
						goto IL_006e;
						IL_003e:
						((IDisposable)dynamicVhd).Dispose();
						num = ((int)num2 * -369445913) ^ 0x551AEE22;
						continue;
						end_IL_0051:
						break;
					}
					break;
				}
			}
		}
	}

	public static int Repair(TacEnvironment env, Action<string> log, string? owner = null)
	{
		List<(LeftoverPermission, int)> list2 = default;
		Ext4Inode inode = default;
		byte[] before = default;
		List<LeftoverPermission> list = default;
		LeftoverPermission current = default;
		int? num6 = default;
		int valueOrDefault = default;
		string text = default;
		int item = default;
		int num21 = default;
		int num20 = default;
		while (true)
		{
			int num = 1723096066;
			while (true)
			{
				int num27;
				uint num2;
				switch ((num2 = (uint)(num ^ 0x3D3442AB)) % 4)
				{
				case 1u:
				{
					int num28;
					if (env.IsVmRunning())
					{
						num27 = 1396446491;
						num28 = 1396446491;
					}
					else
					{
						num27 = 1046410574;
						num28 = 1046410574;
					}
					goto IL_002d;
				}
				case 0u:
					break;
				case 2u:
					throw new TacException(_003CModule_003E.smethod_3<string>(-676651186));
				default:
				{
					DynamicVhd dynamicVhd = new DynamicVhd(Vhd(env), writable: true);
					try
					{
						Ext4Filesystem ext4Filesystem = new Ext4Filesystem(dynamicVhd);
						while (true)
						{
							int num3 = 1685969844;
							while (true)
							{
								int num11;
								byte[] array;
								switch ((num2 = (uint)(num3 ^ 0x3D3442AB)) % 6)
								{
								case 2u:
									list2 = new List<(LeftoverPermission, int)>();
									num3 = 894044058;
									continue;
								case 1u:
									inode = ext4Filesystem.Resolve(_003CModule_003E.smethod_2<string>(-416455448));
									num3 = 1895000729;
									continue;
								case 0u:
								{
									before = ext4Filesystem.ReadFile(inode);
									list = (from p in Leftovers(before)
										where owner == null || p.Owner == owner
										select p).ToList();
									int num9;
									int num10;
									if (list.Count == 0)
									{
										num9 = -917205689;
										num10 = -917205689;
									}
									else
									{
										num9 = -1759436369;
										num10 = -1759436369;
									}
									num3 = num9 ^ ((int)num2 * -2094202363);
									continue;
								}
								case 5u:
									break;
								default:
								{
									using (List<LeftoverPermission>.Enumerator enumerator = list.GetEnumerator())
									{
										while (true)
										{
											IL_028b:
											int num4;
											int num5;
											if (!enumerator.MoveNext())
											{
												num4 = 201573262;
												num5 = 201573262;
											}
											else
											{
												num4 = 2000750336;
												num5 = 2000750336;
											}
											while (true)
											{
												switch ((num2 = (uint)(num4 ^ 0x3D3442AB)) % 9)
												{
												case 8u:
													current = enumerator.Current;
													num4 = 1762450118;
													continue;
												case 7u:
													log(_003CModule_003E.smethod_6<string>(837183981) + current.Owner + _003CModule_003E.smethod_2<string>(44012014));
													num4 = 70996439;
													continue;
												case 5u:
													num6 = UniqueString(before, current.Name);
													num4 = ((int)num2 * -1623509112) ^ -529140881;
													continue;
												case 4u:
													valueOrDefault = num6.GetValueOrDefault();
													num4 = (int)((num2 * 910883106) ^ 0x44353C53);
													continue;
												case 3u:
												{
													int num7;
													int num8;
													if (!num6.HasValue)
													{
														num7 = -940861729;
														num8 = -940861729;
													}
													else
													{
														num7 = -1786748746;
														num8 = -1786748746;
													}
													num4 = num7 ^ ((int)num2 * -178833628);
													continue;
												}
												case 1u:
													list2.Add((current, valueOrDefault + Encoding.UTF8.GetByteCount(current.Name) - 1));
													num4 = ((int)num2 * -1768232657) ^ 0x6C732789;
													continue;
												case 0u:
													num4 = 2000750336;
													continue;
												default:
													goto end_IL_0245;
												case 2u:
													break;
												case 6u:
													goto end_IL_0245;
												}
												goto IL_028b;
												continue;
												end_IL_0245:
												break;
											}
											break;
										}
									}
									if (list2.Count == 0)
									{
										goto IL_02b2;
									}
									goto IL_031c;
								}
								case 4u:
									{
										log(_003CModule_003E.smethod_3<string>(-1961702027));
										return 0;
									}
									IL_031c:
									text = Path.Combine(RepairDir, DateTime.Now.ToString(_003CModule_003E.smethod_5<string>(-2055615150)));
									num11 = 546126125;
									goto IL_02f2;
									IL_02f2:
									while (true)
									{
										switch ((num2 = (uint)(num11 ^ 0x3D3442AB)) % 6)
										{
										case 3u:
											break;
										case 1u:
											File.WriteAllBytes(Path.Combine(text, _003CModule_003E.smethod_4<string>(-891843356)), before);
											num11 = 1389125244;
											continue;
										case 0u:
											Directory.CreateDirectory(text);
											num11 = (int)((num2 * 412351084) ^ 0x3533D51A);
											continue;
										case 2u:
											goto IL_031c;
										case 4u:
											return 0;
										default:
											goto IL_034f;
										}
										break;
									}
									goto IL_02b2;
									IL_034f:
									File.WriteAllText(Path.Combine(text, _003CModule_003E.smethod_3<string>(-1830225623)), JsonSerializer.Serialize(list2.Select(((LeftoverPermission Perm, int Offset) e) => new
									{
										Name = e.Perm.Name,
										Owner = e.Perm.Owner,
										Offset = e.Offset,
										Was = (char)before[e.Offset]
									}), new JsonSerializerOptions
									{
										WriteIndented = true
									}));
									using (List<(LeftoverPermission, int)>.Enumerator enumerator2 = list2.GetEnumerator())
									{
										while (true)
										{
											IL_0428:
											int num12;
											int num13;
											if (!enumerator2.MoveNext())
											{
												num12 = 225862613;
												num13 = 225862613;
											}
											else
											{
												num12 = 224612205;
												num13 = 224612205;
											}
											while (true)
											{
												switch ((num2 = (uint)(num12 ^ 0x3D3442AB)) % 5)
												{
												case 4u:
													num12 = 224612205;
													continue;
												case 1u:
													item = enumerator2.Current.Item2;
													num12 = 2029228218;
													continue;
												case 0u:
													dynamicVhd.WriteGuest(ext4Filesystem.FileOffsetToGuestOffset(inode, item), new byte[1] { (byte)((before[item] == 88) ? 89u : 88u) });
													num12 = 933882350;
													continue;
												default:
													goto end_IL_03f3;
												case 2u:
													break;
												case 3u:
													goto end_IL_03f3;
												}
												goto IL_0428;
												continue;
												end_IL_03f3:
												break;
											}
											break;
										}
									}
									array = ext4Filesystem.ReadFile(ext4Filesystem.Resolve(_003CModule_003E.smethod_4<string>(-1239574022)));
									while (true)
									{
										int num14 = 1589275900;
										while (true)
										{
											switch ((num2 = (uint)(num14 ^ 0x3D3442AB)) % 11)
											{
											case 9u:
												num21++;
												num14 = (int)((num2 * 1695895865) ^ 0x246DC665);
												continue;
											case 8u:
											{
												int num22;
												int num23;
												if (num21 == list2.Count)
												{
													num22 = 738166045;
													num23 = 738166045;
												}
												else
												{
													num22 = 1843220827;
													num23 = 1843220827;
												}
												num14 = num22 ^ (int)(num2 * 182110166);
												continue;
											}
											case 7u:
												num21 = 0;
												num20 = 0;
												num14 = (int)(num2 * 2016857512) ^ -139063512;
												continue;
											case 6u:
												num20++;
												num14 = 1665286537;
												continue;
											case 4u:
												num14 = (int)((num2 * 979463847) ^ 0x45624F94);
												continue;
											case 3u:
											{
												int num18;
												int num19;
												if (array.Length != before.Length)
												{
													num18 = 2038155946;
													num19 = 2038155946;
												}
												else
												{
													num18 = 702970095;
													num19 = 702970095;
												}
												num14 = num18 ^ ((int)num2 * -501917851);
												continue;
											}
											case 2u:
											{
												int num25;
												if (num20 >= Math.Min(array.Length, before.Length))
												{
													num14 = 2017276244;
													num25 = 2017276244;
												}
												else
												{
													num14 = 90289556;
													num25 = 90289556;
												}
												continue;
											}
											case 1u:
											{
												int num24;
												if (array[num20] == before[num20])
												{
													num14 = 546212047;
													num24 = 546212047;
												}
												else
												{
													num14 = 1015981905;
													num24 = 1015981905;
												}
												continue;
											}
											case 5u:
												break;
											default:
											{
												IEnumerator<string> enumerator3 = list2.Select(((LeftoverPermission Perm, int Offset) e) => e.Perm.Owner).Distinct().GetEnumerator();
												try
												{
													while (true)
													{
														IL_0659:
														int num15;
														int num16;
														if (!enumerator3.MoveNext())
														{
															num15 = 312975684;
															num16 = 312975684;
														}
														else
														{
															num15 = 376544669;
															num16 = 376544669;
														}
														while (true)
														{
															switch ((num2 = (uint)(num15 ^ 0x3D3442AB)) % 4)
															{
															case 2u:
															{
																string current2 = enumerator3.Current;
																log(_003CModule_003E.smethod_2<string>(-303674787) + current2 + _003CModule_003E.smethod_4<string>(-97480259));
																num15 = 253933646;
																continue;
															}
															case 0u:
																num15 = 376544669;
																continue;
															default:
																goto end_IL_062b;
															case 1u:
																break;
															case 3u:
																goto end_IL_062b;
															}
															goto IL_0659;
															continue;
															end_IL_062b:
															break;
														}
														break;
													}
												}
												finally
												{
													if (enumerator3 != null)
													{
														while (true)
														{
															IL_069f:
															int num17 = 1179680651;
															while (true)
															{
																switch ((num2 = (uint)(num17 ^ 0x3D3442AB)) % 3)
																{
																case 1u:
																	goto IL_066c;
																default:
																	goto end_IL_0681;
																case 2u:
																	break;
																case 0u:
																	goto end_IL_0681;
																}
																goto IL_069f;
																IL_066c:
																enumerator3.Dispose();
																num17 = (int)((num2 * 1990989727) ^ 0x7E98EF76);
																continue;
																end_IL_0681:
																break;
															}
															break;
														}
													}
												}
												return list2.Count;
											}
											case 10u:
												throw new TacException(_003CModule_003E.smethod_4<string>(-398514980) + text);
											}
											break;
										}
									}
									IL_02b2:
									num11 = 173583885;
									goto IL_02f2;
								}
								break;
							}
						}
					}
					finally
					{
						if (dynamicVhd != null)
						{
							while (true)
							{
								IL_0715:
								int num26 = 488826011;
								while (true)
								{
									switch ((num2 = (uint)(num26 ^ 0x3D3442AB)) % 3)
									{
									case 1u:
										goto IL_06e3;
									default:
										goto end_IL_06f7;
									case 0u:
										break;
									case 2u:
										goto end_IL_06f7;
									}
									goto IL_0715;
									IL_06e3:
									((IDisposable)dynamicVhd).Dispose();
									num26 = (int)((num2 * 1569650296) ^ 0x78542315);
									continue;
									end_IL_06f7:
									break;
								}
								break;
							}
						}
					}
				}
				}
				break;
				IL_002d:
				num = num27 ^ (int)(num2 * 1255766470);
			}
		}
	}

	private static int? UniqueString(byte[] data, string s)
	{
		byte[] bytes = Encoding.UTF8.GetBytes(s);
		int? num = null;
		int num2 = 0;
		int valueOrDefault = default;
		while (true)
		{
			int num3 = -1089550341;
			while (true)
			{
				uint num4;
				switch ((num4 = (uint)(num3 ^ -932540125)) % 15)
				{
				case 14u:
					num2++;
					num3 = -816870856;
					continue;
				case 13u:
					num = num2;
					num3 = -179450850;
					continue;
				case 11u:
					num3 = (int)((num4 * 648147780) ^ 0x6DA19358);
					continue;
				case 10u:
				{
					int num10;
					if (data[num2] == bytes[0])
					{
						num3 = -843470934;
						num10 = -843470934;
					}
					else
					{
						num3 = -179450850;
						num10 = -179450850;
					}
					continue;
				}
				case 9u:
				{
					int num13;
					int num14;
					if (!num.HasValue)
					{
						num13 = 650492641;
						num14 = 650492641;
					}
					else
					{
						num13 = 1190751547;
						num14 = 1190751547;
					}
					num3 = num13 ^ (int)(num4 * 1054385351);
					continue;
				}
				case 8u:
				{
					int num7;
					if (num2 + bytes.Length <= data.Length)
					{
						num3 = -910218557;
						num7 = -910218557;
					}
					else
					{
						num3 = -1938496773;
						num7 = -1938496773;
					}
					continue;
				}
				case 7u:
				{
					int num8;
					int num9;
					if (((data[valueOrDefault - 2] << 8) | data[valueOrDefault - 1]) != bytes.Length)
					{
						num8 = 804347311;
						num9 = 804347311;
					}
					else
					{
						num8 = 1308063098;
						num9 = 1308063098;
					}
					num3 = num8 ^ (int)(num4 * 1676002371);
					continue;
				}
				case 5u:
				{
					int num15;
					int num16;
					if (valueOrDefault >= 2)
					{
						num15 = -545795495;
						num16 = -545795495;
					}
					else
					{
						num15 = -1350706415;
						num16 = -1350706415;
					}
					num3 = num15 ^ (int)(num4 * 2314120);
					continue;
				}
				case 4u:
				{
					int num11;
					int num12;
					if (!num.HasValue)
					{
						num11 = -428206708;
						num12 = -428206708;
					}
					else
					{
						num11 = -701422539;
						num12 = -701422539;
					}
					num3 = num11 ^ (int)(num4 * 291770428);
					continue;
				}
				case 2u:
				{
					int num5;
					int num6;
					if (!data.AsSpan(num2, bytes.Length).SequenceEqual(bytes))
					{
						num5 = -9537085;
						num6 = -9537085;
					}
					else
					{
						num5 = -1874829828;
						num6 = -1874829828;
					}
					num3 = num5 ^ (int)(num4 * 733163445);
					continue;
				}
				case 1u:
					valueOrDefault = num.GetValueOrDefault();
					num3 = (int)(num4 * 1683527451) ^ -1622951776;
					continue;
				case 6u:
					break;
				case 0u:
					return null;
				default:
					return valueOrDefault;
				case 12u:
					return null;
				}
				break;
			}
		}
	}

	public static List<LeftoverPermission> Leftovers(byte[] data)
	{
		_003C_003Ec__DisplayClass7_0 CS_0024_003C_003E8__locals16 = new _003C_003Ec__DisplayClass7_0();
		List<LeftoverPermission> list = default;
		bool flag = default;
		bool flag2 = default;
		string text2 = default;
		int num9 = default;
		string value2 = default;
		List<(string, Dictionary<string, string>)> list2 = default;
		Dictionary<string, string> dictionary = default;
		string key = default;
		string value3 = default;
		string value = default;
		string text = default;
		ReadOnlySpan<byte> readOnlySpan = default;
		int kind = default;
		while (true)
		{
			int num = -928405424;
			while (true)
			{
				uint num2;
				string text3;
				int num4;
				switch ((num2 = (uint)(num ^ -1406606386)) % 49)
				{
				case 48u:
				{
					list = new List<LeftoverPermission>();
					int num29;
					int num30;
					if (CS_0024_003C_003E8__locals16.data.Length >= 4)
					{
						num29 = 1684276618;
						num30 = 1684276618;
					}
					else
					{
						num29 = 390716422;
						num30 = 390716422;
					}
					num = num29 ^ ((int)num2 * -925497328);
					continue;
				}
				case 47u:
					flag = true;
					num = -350517324;
					continue;
				case 46u:
					CS_0024_003C_003E8__locals16.data = data;
					num = ((int)num2 * -1857782752) ^ 0x7EBDCD8;
					continue;
				case 45u:
					flag = flag2;
					num = -2041128906;
					continue;
				case 44u:
				{
					int num7;
					if (text2 == _003CModule_003E.smethod_4<string>(-1697264998))
					{
						num = -1329861689;
						num7 = -1329861689;
					}
					else
					{
						num = -1630687119;
						num7 = -1630687119;
					}
					continue;
				}
				case 43u:
				{
					int num26;
					if ((uint)(num9 - 4) <= 6u)
					{
						num = -1077122963;
						num26 = -1077122963;
					}
					else
					{
						num = -132323;
						num26 = -132323;
					}
					continue;
				}
				case 41u:
				{
					int num12;
					if (Encoding.ASCII.GetString(CS_0024_003C_003E8__locals16.data, 0, 3) != _003CModule_003E.smethod_2<string>(-906529047))
					{
						num = -2016239434;
						num12 = -2016239434;
					}
					else
					{
						num = -508590232;
						num12 = -508590232;
					}
					continue;
				}
				case 39u:
				{
					int num32;
					int num33;
					if (value2.Length > 0)
					{
						num32 = -1203438360;
						num33 = -1203438360;
					}
					else
					{
						num32 = -1694060832;
						num33 = -1694060832;
					}
					num = num32 ^ (int)(num2 * 1755869687);
					continue;
				}
				case 38u:
					CS_0024_003C_003E8__locals16.pos = 4;
					CS_0024_003C_003E8__locals16.interned = new List<string>();
					list2 = new List<(string, Dictionary<string, string>)>();
					num = -1190751793;
					continue;
				case 37u:
				{
					int num22;
					if (!dictionary.TryGetValue(_003CModule_003E.smethod_5<string>(-567246925), out value2))
					{
						num = -337227463;
						num22 = -337227463;
					}
					else
					{
						num = -839687091;
						num22 = -839687091;
					}
					continue;
				}
				case 36u:
				{
					List<(string, Dictionary<string, string>)> list5 = list2;
					list5[list5.Count - 1].Item2[key] = value3;
					num = (int)(num2 * 1973693788) ^ -805834750;
					continue;
				}
				case 35u:
				{
					int num17;
					if (num9 == 15)
					{
						num = -1143253191;
						num17 = -1143253191;
					}
					else
					{
						num = -478238650;
						num17 = -478238650;
					}
					continue;
				}
				case 34u:
					text3 = "";
					goto IL_01dd;
				case 33u:
					CS_0024_003C_003E8__locals16.packages.Add(value);
					num = (int)(num2 * 2009739358) ^ -1381423515;
					continue;
				case 32u:
					flag = true;
					num = (int)(num2 * 552601405) ^ -195288526;
					continue;
				case 31u:
					num = (int)(num2 * 1812703936) ^ -411862023;
					continue;
				case 30u:
				{
					int num27;
					int num28;
					if (value2 == null)
					{
						num27 = -148747031;
						num28 = -148747031;
					}
					else
					{
						num27 = -793028943;
						num28 = -793028943;
					}
					num = num27 ^ (int)(num2 * 1507275248);
					continue;
				}
				case 29u:
				{
					int num23;
					if (!(text == _003CModule_003E.smethod_2<string>(1918587414)))
					{
						num = -68570613;
						num23 = -68570613;
					}
					else
					{
						num = -2124449731;
						num23 = -2124449731;
					}
					continue;
				}
				case 28u:
				{
					int num20;
					if (num9 != 3)
					{
						num = -909763114;
						num20 = -909763114;
					}
					else
					{
						num = -2009904486;
						num20 = -2009904486;
					}
					continue;
				}
				case 27u:
					flag2 = true;
					num = -91448961;
					continue;
				case 26u:
					list.Add(new LeftoverPermission(value, value2));
					num = (int)((num2 * 2058178234) ^ 0x66DA7A7F);
					continue;
				case 25u:
					num = (int)(num2 * 322355670) ^ -714007151;
					continue;
				case 24u:
				{
					int num13;
					int num14;
					if (value.Length > 0)
					{
						num13 = -1011360835;
						num14 = -1011360835;
					}
					else
					{
						num13 = -607249628;
						num14 = -607249628;
					}
					num = num13 ^ (int)(num2 * 964579731);
					continue;
				}
				case 23u:
				{
					int num8;
					if (!flag)
					{
						num = -1816211425;
						num8 = -1816211425;
					}
					else
					{
						num = -1460345220;
						num8 = -1460345220;
					}
					continue;
				}
				case 22u:
				{
					List<(string, Dictionary<string, string>)> list4 = list2;
					(text, dictionary) = list4[list4.Count - 1];
					list2.RemoveAt(list2.Count - 1);
					num = (int)((num2 * 2071966127) ^ 0x1B79116B);
					continue;
				}
				case 21u:
					CS_0024_003C_003E8__locals16.packages = new HashSet<string>(StringComparer.Ordinal) { _003CModule_003E.smethod_5<string>(1551195965) };
					num = -1743941243;
					continue;
				case 20u:
					flag = text == _003CModule_003E.smethod_3<string>(-302574615);
					num = -1497031510;
					continue;
				case 19u:
				{
					int num36;
					if (!flag)
					{
						num = -337227463;
						num36 = -337227463;
					}
					else
					{
						num = -376731674;
						num36 = -376731674;
					}
					continue;
				}
				case 18u:
				{
					int num35;
					if (!(text2 == _003CModule_003E.smethod_6<string>(1902126833)))
					{
						num = -702850984;
						num35 = -702850984;
					}
					else
					{
						num = -1329861689;
						num35 = -1329861689;
					}
					continue;
				}
				case 17u:
					readOnlySpan = CS_0024_003C_003E8__locals16.method_0(1);
					num = -2079468431;
					continue;
				case 16u:
					list2.Add((CS_0024_003C_003E8__locals16.method_3(), new Dictionary<string, string>()));
					num = (int)(num2 * 525168158) ^ -1814544537;
					continue;
				case 15u:
				{
					int num34;
					if (flag)
					{
						num = -468971919;
						num34 = -468971919;
					}
					else
					{
						num = -337227463;
						num34 = -337227463;
					}
					continue;
				}
				case 14u:
				{
					int num31;
					if (CS_0024_003C_003E8__locals16.pos < CS_0024_003C_003E8__locals16.data.Length)
					{
						num = -1781175293;
						num31 = -1781175293;
					}
					else
					{
						num = -1496041268;
						num31 = -1496041268;
					}
					continue;
				}
				case 13u:
				{
					key = CS_0024_003C_003E8__locals16.method_3();
					value3 = CS_0024_003C_003E8__locals16.method_4(kind);
					int num24;
					int num25;
					if (list2.Count > 0)
					{
						num24 = -553774284;
						num25 = -553774284;
					}
					else
					{
						num24 = -835300201;
						num25 = -835300201;
					}
					num = num24 ^ (int)(num2 * 625873474);
					continue;
				}
				case 12u:
				{
					int num21;
					if (text == _003CModule_003E.smethod_4<string>(410587671))
					{
						num = -2124449731;
						num21 = -2124449731;
					}
					else
					{
						num = -2094370899;
						num21 = -2094370899;
					}
					continue;
				}
				case 11u:
					flag = false;
					num = -1303734043;
					continue;
				case 10u:
				{
					CS_0024_003C_003E8__locals16.method_3();
					int num18;
					int num19;
					if (list2.Count != 0)
					{
						num18 = -1348262709;
						num19 = -1348262709;
					}
					else
					{
						num18 = -508886699;
						num19 = -508886699;
					}
					num = num18 ^ (int)(num2 * 1507890351);
					continue;
				}
				case 9u:
					flag2 = false;
					num = -444366829;
					continue;
				case 8u:
				{
					int num15;
					int num16;
					if (flag)
					{
						num15 = -442802389;
						num16 = -442802389;
					}
					else
					{
						num15 = -1318899150;
						num16 = -1318899150;
					}
					num = num15 ^ ((int)num2 * -1534963991);
					continue;
				}
				case 7u:
				{
					byte b = readOnlySpan[0];
					num9 = b & 0xF;
					kind = b & 0xF0;
					int num10;
					int num11;
					if (num9 == 2)
					{
						num10 = -738809968;
						num11 = -738809968;
					}
					else
					{
						num10 = -1033193568;
						num11 = -1033193568;
					}
					num = num10 ^ ((int)num2 * -761168383);
					continue;
				}
				case 5u:
				{
					int num5;
					int num6;
					if (value != null)
					{
						num5 = 802007305;
						num6 = 802007305;
					}
					else
					{
						num5 = 1213143153;
						num6 = 1213143153;
					}
					num = num5 ^ ((int)num2 * -1334152201);
					continue;
				}
				case 4u:
				{
					if (list2.Count <= 0)
					{
						num = ((int)num2 * -1276000687) ^ -1606937818;
						continue;
					}
					List<(string, Dictionary<string, string>)> list3 = list2;
					text3 = list3[list3.Count - 1].Item1;
					goto IL_01dd;
				}
				case 3u:
				{
					int num3;
					if (text == _003CModule_003E.smethod_6<string>(1093363726))
					{
						num = -2124449731;
						num3 = -2124449731;
					}
					else
					{
						num = -1705740169;
						num3 = -1705740169;
					}
					continue;
				}
				case 2u:
					CS_0024_003C_003E8__locals16.method_2();
					num = ((int)num2 * -29886518) ^ 0x26C1CEA9;
					continue;
				case 1u:
					num = ((int)num2 * -2072011358) ^ 0x30A0B111;
					continue;
				case 0u:
					flag = false;
					num = -350517324;
					continue;
				case 40u:
					break;
				case 42u:
					throw new TacException(_003CModule_003E.smethod_3<string>(-499789221));
				default:
					{
						return list.Where((LeftoverPermission p) => !CS_0024_003C_003E8__locals16.packages.Contains(p.Owner)).ToList();
					}
					IL_01dd:
					text2 = text3;
					if (!dictionary.TryGetValue(_003CModule_003E.smethod_5<string>(-846904612), out value))
					{
						num = -337227463;
						num4 = -337227463;
					}
					else
					{
						num = -1414070986;
						num4 = -1414070986;
					}
					continue;
				}
				break;
			}
		}
	}
}
