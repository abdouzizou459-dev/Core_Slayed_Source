using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;

namespace PanelLoop.Core.Tac;

public sealed class TacGameBuild
{
	public bool Installed { get; init; }

	public string Abi { get; init; } = "";

	public string Version { get; init; } = "";

	public string Installer { get; init; } = "";

	public bool Is32Bit => Abi == _003CModule_003E.smethod_6<string>(459342864);

	public bool Is64Bit => Abi == _003CModule_003E.smethod_4<string>(1223996471);

	public string Bits
	{
		get
		{
			if (!Is32Bit)
			{
				while (true)
				{
					int num = -522420061;
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)(num ^ -1474465336)) % 5)
						{
						case 3u:
						{
							int num3;
							int num4;
							if (Is64Bit)
							{
								num3 = -1287497031;
								num4 = -1287497031;
							}
							else
							{
								num3 = -1389252816;
								num4 = -1389252816;
							}
							num = num3 ^ ((int)num2 * -579588229);
							continue;
						}
						case 2u:
							break;
						case 0u:
							return Abi;
						case 4u:
							return _003CModule_003E.smethod_4<string>(-676822989);
						default:
							goto end_IL_0056;
						}
						break;
					}
					continue;
					end_IL_0056:
					break;
				}
			}
			return _003CModule_003E.smethod_4<string>(45046064);
		}
	}

	public static TacGameBuild Read(TacEnvironment env)
	{
		string path = Path.Combine(env.Root, _003CModule_003E.smethod_3<string>(121353500), _003CModule_003E.smethod_2<string>(-693318812));
		Dictionary<string, object> dictionary = default;
		object value3 = default;
		TacGameBuild result = default;
		object value2 = default;
		object value = default;
		while (true)
		{
			int num = 1381486822;
			while (true)
			{
				int num9;
				uint num2;
				switch ((num2 = (uint)(num ^ 0x66B16D99)) % 4)
				{
				case 3u:
				{
					int num10;
					if (File.Exists(path))
					{
						num9 = 1613965737;
						num10 = 1613965737;
					}
					else
					{
						num9 = 640603754;
						num10 = 640603754;
					}
					goto IL_0040;
				}
				case 0u:
					break;
				default:
					try
					{
						DynamicVhd dynamicVhd = new DynamicVhd(path);
						try
						{
							Ext4Filesystem ext4Filesystem = new Ext4Filesystem(dynamicVhd);
							Ext4Inode ext4Inode = ext4Filesystem.TryResolve(_003CModule_003E.smethod_3<string>(1998048159));
							while (true)
							{
								IL_022a:
								int num3 = 831548047;
								while (true)
								{
									TacGameBuild tacGameBuild;
									object obj2;
									object obj;
									object obj3;
									switch ((num2 = (uint)(num3 ^ 0x66B16D99)) % 12)
									{
									case 10u:
									{
										int num6;
										int num7;
										if (dictionary == null)
										{
											num6 = 1700511972;
											num7 = 1700511972;
										}
										else
										{
											num6 = 191888375;
											num7 = 191888375;
										}
										num3 = num6 ^ (int)(num2 * 2055297979);
										continue;
									}
									case 9u:
										tacGameBuild = new TacGameBuild
										{
											Installed = true
										};
										if (value3 == null)
										{
											obj2 = null;
										}
										else
										{
											obj2 = value3.ToString();
											if (obj2 != null)
											{
												goto IL_00ef;
											}
										}
										obj2 = "";
										goto IL_00ef;
									case 6u:
										dictionary = ParsePackage(ext4Filesystem.ReadFile(ext4Inode), _003CModule_003E.smethod_3<string>(2129524563));
										num3 = 1215773679;
										continue;
									case 4u:
										dictionary.TryGetValue(_003CModule_003E.smethod_3<string>(1855579672), out value3);
										num3 = 1077503557;
										continue;
									case 3u:
										result = new TacGameBuild();
										num3 = (int)((num2 * 201048032) ^ 0x31918151);
										continue;
									case 2u:
									{
										int num4;
										int num5;
										if (ext4Inode != null)
										{
											num4 = -1040060551;
											num5 = -1040060551;
										}
										else
										{
											num4 = -717710048;
											num5 = -717710048;
										}
										num3 = num4 ^ ((int)num2 * -703302359);
										continue;
									}
									case 1u:
										dictionary.TryGetValue(_003CModule_003E.smethod_6<string>(996842274), out value2);
										num3 = 2142632472;
										continue;
									case 0u:
										dictionary.TryGetValue(_003CModule_003E.smethod_5<string>(1156342976), out value);
										num3 = 1970901012;
										continue;
									default:
										goto end_IL_01e7;
									case 11u:
										break;
									case 5u:
										goto end_IL_01e7;
									case 7u:
										result = new TacGameBuild();
										goto end_IL_01e7;
									case 8u:
										goto end_IL_01e7;
										IL_0129:
										tacGameBuild.Installer = (string)obj;
										result = tacGameBuild;
										num3 = 503641756;
										continue;
										IL_00ef:
										tacGameBuild.Abi = (string)obj2;
										if (value == null)
										{
											obj3 = null;
										}
										else
										{
											obj3 = value.ToString();
											if (obj3 != null)
											{
												goto IL_010c;
											}
										}
										obj3 = "";
										goto IL_010c;
										IL_010c:
										tacGameBuild.Version = (string)obj3;
										if (value2 == null)
										{
											obj = null;
										}
										else
										{
											obj = value2.ToString();
											if (obj != null)
											{
												goto IL_0129;
											}
										}
										obj = "";
										goto IL_0129;
									}
									goto IL_022a;
									continue;
									end_IL_01e7:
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
									IL_0275:
									int num8 = 603823048;
									while (true)
									{
										switch ((num2 = (uint)(num8 ^ 0x66B16D99)) % 3)
										{
										case 1u:
											goto IL_0243;
										default:
											goto end_IL_0257;
										case 0u:
											break;
										case 2u:
											goto end_IL_0257;
										}
										goto IL_0275;
										IL_0243:
										((IDisposable)dynamicVhd).Dispose();
										num8 = ((int)num2 * -1276672096) ^ -782445472;
										continue;
										end_IL_0257:
										break;
									}
									break;
								}
							}
						}
					}
					catch (Exception ex)
					{
						TacLog.Write(_003CModule_003E.smethod_5<string>(503808373) + ex.Message);
						result = new TacGameBuild();
					}
					return result;
				case 2u:
					return new TacGameBuild();
				}
				break;
				IL_0040:
				num = num9 ^ ((int)num2 * -2108723401);
			}
		}
	}

	public static TacGameBuild? ReadLive(TacEnvironment env)
	{
		TacGameBuild result = default;
		try
		{
			if (env.IsVmRunning())
			{
				goto IL_000b;
			}
			goto IL_016b;
			IL_000b:
			TacAdb tacAdb = new TacAdb(env);
			tacAdb.ConnectVerified((string _) =>
			{
			});
			string output = tacAdb.Shell(_003CModule_003E.smethod_2<string>(851194799), _003CModule_003E.smethod_4<string>(410587671), _003CModule_003E.smethod_3<string>(2129524563)).Output;
			int num;
			int num2;
			if (!output.Contains(_003CModule_003E.smethod_6<string>(-1946834521), StringComparison.Ordinal))
			{
				num = 223842541;
				num2 = 223842541;
			}
			else
			{
				num = 454467700;
				num2 = 454467700;
			}
			goto IL_013d;
			IL_013d:
			while (true)
			{
				uint num3;
				switch ((num3 = (uint)(num ^ 0x2550EB9E)) % 7)
				{
				case 6u:
					break;
				case 3u:
					result = new TacGameBuild();
					num = ((int)num3 * -157369683) ^ 0x4F9133D5;
					continue;
				case 1u:
					result = new TacGameBuild
					{
						Installed = true,
						Abi = Regex.Match(output, _003CModule_003E.smethod_4<string>(665543828)).Groups[1].Value,
						Version = Regex.Match(output, _003CModule_003E.smethod_3<string>(-410863920)).Groups[1].Value,
						Installer = Regex.Match(output, _003CModule_003E.smethod_3<string>(788096078)).Groups[1].Value
					};
					num = 952169773;
					continue;
				default:
					goto end_IL_0000;
				case 2u:
					goto IL_016b;
				case 0u:
					goto end_IL_0000;
				case 4u:
					goto end_IL_0000;
				case 5u:
					result = null;
					goto end_IL_0000;
				}
				break;
			}
			goto IL_000b;
			IL_016b:
			num = 486113699;
			goto IL_013d;
			end_IL_0000:;
		}
		catch (Exception ex) when ((ex is TacException || ex is IOException || ex is InvalidOperationException) ? true : false)
		{
			result = null;
		}
		return result;
	}

	private static Dictionary<string, object?>? ParsePackage(byte[] data, string packageName)
	{
		int pos = default;
		List<string> interned;
		bool flag = default;
		string key = default;
		object value = default;
		int num7 = default;
		object value2 = default;
		int kind = default;
		(string, Dictionary<string, object>) tuple = default;
		while (true)
		{
			int num = -1503983419;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -1546902387)) % 6)
				{
				case 2u:
				{
					int num19;
					int num20;
					if (data.Length >= 4)
					{
						num19 = 1892940784;
						num20 = 1892940784;
					}
					else
					{
						num19 = 860021242;
						num20 = 860021242;
					}
					num = num19 ^ ((int)num2 * -57121768);
					continue;
				}
				case 1u:
				{
					int num21;
					if (Encoding.ASCII.GetString(data, 0, 3) != _003CModule_003E.smethod_2<string>(-906529047))
					{
						num = -1921341638;
						num21 = -1921341638;
					}
					else
					{
						num = -1189445649;
						num21 = -1189445649;
					}
					continue;
				}
				case 0u:
					pos = 4;
					num = -1107581047;
					continue;
				case 3u:
					break;
				default:
				{
					interned = new List<string>();
					List<(string, Dictionary<string, object>)> list = new List<(string, Dictionary<string, object>)>();
					try
					{
						while (true)
						{
							IL_0481:
							int num3;
							int num4;
							if (pos < data.Length)
							{
								num3 = -1714863001;
								num4 = -1714863001;
							}
							else
							{
								num3 = -115076846;
								num4 = -115076846;
							}
							while (true)
							{
								object obj;
								int num10;
								switch ((num2 = (uint)(num3 ^ -1546902387)) % 27)
								{
								case 26u:
								{
									int num17;
									int num18;
									if (list.Count == 0)
									{
										num17 = 2130169754;
										num18 = 2130169754;
									}
									else
									{
										num17 = 1006578232;
										num18 = 1006578232;
									}
									num3 = num17 ^ ((int)num2 * -1881820380);
									continue;
								}
								case 25u:
									flag = false;
									num3 = -701371419;
									continue;
								case 23u:
									flag = true;
									num3 = (int)((num2 * 1694245497) ^ 0x446E0EF7);
									continue;
								case 22u:
									list[list.Count - 1].Item2[key] = value;
									num3 = ((int)num2 * -151814182) ^ 0x66D470BF;
									continue;
								case 21u:
								{
									int num12;
									if (num7 != 15)
									{
										num3 = -1046445038;
										num12 = -1046445038;
									}
									else
									{
										num3 = -574875819;
										num12 = -574875819;
									}
									continue;
								}
								case 20u:
									if (value2 == null)
									{
										num3 = ((int)num2 * -629859604) ^ 0x3595DD89;
										continue;
									}
									obj = value2.ToString();
									goto IL_019a;
								case 19u:
									smethod_2();
									num3 = (int)(num2 * 1452814585) ^ -1981308409;
									continue;
								case 18u:
								{
									byte b = smethod_0(1)[0];
									num7 = b & 0xF;
									kind = b & 0xF0;
									num3 = -30565850;
									continue;
								}
								case 17u:
									value = smethod_4(kind);
									num3 = ((int)num2 * -748452298) ^ 0x35E35D37;
									continue;
								case 16u:
								{
									int num8;
									int num9;
									if (num7 != 2)
									{
										num8 = -1639432808;
										num9 = -1639432808;
									}
									else
									{
										num8 = -458045100;
										num9 = -458045100;
									}
									num3 = num8 ^ ((int)num2 * -551400464);
									continue;
								}
								case 15u:
									num3 = -1714863001;
									continue;
								case 14u:
								{
									int num16;
									if (!tuple.Item2.TryGetValue(_003CModule_003E.smethod_3<string>(-1861784643), out value2))
									{
										num3 = -55964554;
										num16 = -55964554;
									}
									else
									{
										num3 = -1637667832;
										num16 = -1637667832;
									}
									continue;
								}
								case 13u:
									list.Add((smethod_3(), new Dictionary<string, object>()));
									num3 = ((int)num2 * -152172259) ^ 0x7681A9D3;
									continue;
								case 12u:
								{
									int num15;
									if (flag)
									{
										num3 = -219833420;
										num15 = -219833420;
									}
									else
									{
										num3 = -55964554;
										num15 = -55964554;
									}
									continue;
								}
								case 11u:
								{
									int num14;
									if (!(tuple.Item1 == _003CModule_003E.smethod_6<string>(413101252)))
									{
										num3 = -55964554;
										num14 = -55964554;
									}
									else
									{
										num3 = -1706725262;
										num14 = -1706725262;
									}
									continue;
								}
								case 10u:
								{
									int num13;
									if (num7 == 3)
									{
										num3 = -1475221248;
										num13 = -1475221248;
									}
									else
									{
										num3 = -1778569553;
										num13 = -1778569553;
									}
									continue;
								}
								case 9u:
									num3 = ((int)num2 * -1728036080) ^ -960206922;
									continue;
								case 8u:
									smethod_3();
									num3 = (int)(num2 * 914774118) ^ -1218232576;
									continue;
								case 7u:
									key = smethod_3();
									num3 = ((int)num2 * -716557146) ^ -1938614284;
									continue;
								case 6u:
								{
									int num11;
									if ((uint)(num7 - 4) > 6u)
									{
										num3 = -2129853765;
										num11 = -2129853765;
									}
									else
									{
										num3 = -1281507921;
										num11 = -1281507921;
									}
									continue;
								}
								case 4u:
									tuple = list[list.Count - 1];
									list.RemoveAt(list.Count - 1);
									num3 = (int)((num2 * 1883605567) ^ 0xCE9EA1D);
									continue;
								case 3u:
									obj = null;
									goto IL_019a;
								case 2u:
								{
									int num5;
									int num6;
									if (list.Count > 0)
									{
										num5 = -1688894218;
										num6 = -1688894218;
									}
									else
									{
										num5 = -1587378834;
										num6 = -1587378834;
									}
									num3 = num5 ^ ((int)num2 * -997888822);
									continue;
								}
								case 0u:
									num3 = (int)((num2 * 2040604787) ^ 0x1D856917);
									continue;
								default:
									goto end_IL_03f3;
								case 5u:
									break;
								case 1u:
									return tuple.Item2;
								case 24u:
									goto end_IL_03f3;
									IL_019a:
									if ((string?)obj == packageName)
									{
										num3 = -1559826680;
										num10 = -1559826680;
									}
									else
									{
										num3 = -55964554;
										num10 = -55964554;
									}
									continue;
								}
								goto IL_0481;
								continue;
								end_IL_03f3:
								break;
							}
							break;
						}
					}
					catch (EndOfStreamException)
					{
					}
					catch (InvalidDataException)
					{
					}
					return null;
				}
				case 5u:
					return null;
				}
				break;
			}
		}
		byte[] smethod_0(int n)
		{
			if (pos + n > data.Length)
			{
				throw new EndOfStreamException();
			}
			byte[] subArray = data[pos..(pos + n)];
			pos += n;
			return subArray;
		}
		ushort smethod_1()
		{
			return BinaryPrimitives.ReadUInt16BigEndian(smethod_0(2));
		}
		string smethod_2()
		{
			return Encoding.UTF8.GetString(smethod_0(smethod_1()));
		}
		string smethod_3()
		{
			ushort num22 = smethod_1();
			string text = default;
			while (true)
			{
				int num23 = -879764178;
				while (true)
				{
					uint num24;
					switch ((num24 = (uint)(num23 ^ -1319287559)) % 7)
					{
					case 5u:
						text = smethod_2();
						interned.Add(text);
						num23 = -450198073;
						continue;
					case 4u:
					{
						int num27;
						int num28;
						if (num22 == ushort.MaxValue)
						{
							num27 = 966228994;
							num28 = 966228994;
						}
						else
						{
							num27 = 64250783;
							num28 = 64250783;
						}
						num23 = num27 ^ ((int)num24 * -1771707239);
						continue;
					}
					case 3u:
					{
						int num25;
						int num26;
						if (num22 >= interned.Count)
						{
							num25 = -877379709;
							num26 = -877379709;
						}
						else
						{
							num25 = -1289147325;
							num26 = -1289147325;
						}
						num23 = num25 ^ ((int)num24 * -1731417215);
						continue;
					}
					case 0u:
						break;
					default:
						return text;
					case 2u:
						return interned[num22];
					case 6u:
						return "";
					}
					break;
				}
			}
		}
		object? smethod_4(int num22)
		{
			if (num22 <= 96)
			{
				goto IL_0026;
			}
			goto IL_0565;
			IL_0026:
			int num23 = 1484852855;
			goto IL_0494;
			IL_0494:
			object result = default;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = default;
			while (true)
			{
				uint num24;
				switch ((num24 = (uint)(num23 ^ 0x14D409ED)) % 44)
				{
				case 43u:
					result = null;
					num23 = 516215880;
					continue;
				case 42u:
					break;
				case 40u:
				{
					int num41;
					int num42;
					if (num22 != 16)
					{
						num41 = -756265448;
						num42 = -756265448;
					}
					else
					{
						num41 = -200741334;
						num42 = -200741334;
					}
					num23 = num41 ^ (int)(num24 * 330453957);
					continue;
				}
				case 39u:
					num23 = (int)(num24 * 6221100) ^ -1761807588;
					continue;
				case 38u:
					defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_2<string>(366533533));
					num23 = 1789674680;
					continue;
				case 37u:
					result = true;
					num23 = 836888102;
					continue;
				case 36u:
				{
					int num47;
					int num48;
					if (num22 == 128)
					{
						num47 = 217428078;
						num48 = 217428078;
					}
					else
					{
						num47 = 465112268;
						num48 = 465112268;
					}
					num23 = num47 ^ (int)(num24 * 256165295);
					continue;
				}
				case 34u:
				{
					int num27;
					int num28;
					if (num22 == 112)
					{
						num27 = 45565810;
						num28 = 45565810;
					}
					else
					{
						num27 = 1551978623;
						num28 = 1551978623;
					}
					num23 = num27 ^ ((int)num24 * -818533759);
					continue;
				}
				case 33u:
					num23 = ((int)num24 * -210403113) ^ 0x50B10E32;
					continue;
				case 32u:
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(25, 1);
					num23 = 1302375575;
					continue;
				case 31u:
					num23 = ((int)num24 * -673324971) ^ 0x7D33F61F;
					continue;
				case 30u:
					num23 = (int)(num24 * 1230336265) ^ -937703978;
					continue;
				case 29u:
				{
					int num43;
					int num44;
					if (num22 == 144)
					{
						num43 = 196992528;
						num44 = 196992528;
					}
					else
					{
						num43 = 382169422;
						num44 = 382169422;
					}
					num23 = num43 ^ ((int)num24 * -1619852734);
					continue;
				}
				case 28u:
					num23 = ((int)num24 * -360935113) ^ -963642475;
					continue;
				case 27u:
					num23 = (int)(num24 * 1388335695) ^ -1516040788;
					continue;
				case 26u:
				{
					int num35;
					int num36;
					if (num22 == 208)
					{
						num35 = 307429635;
						num36 = 307429635;
					}
					else
					{
						num35 = 1965941115;
						num36 = 1965941115;
					}
					num23 = num35 ^ (int)(num24 * 1317640727);
					continue;
				}
				case 24u:
					num23 = (int)((num24 * 1790090834) ^ 0x2CCECB90);
					continue;
				case 23u:
					result = Convert.ToHexString(smethod_0(smethod_1()));
					num23 = 297347155;
					continue;
				case 22u:
				{
					int num29;
					int num30;
					if (num22 <= 48)
					{
						num29 = -158881601;
						num30 = -158881601;
					}
					else
					{
						num29 = -233044110;
						num30 = -233044110;
					}
					num23 = num29 ^ ((int)num24 * -449948263);
					continue;
				}
				case 21u:
					num23 = (int)(num24 * 2118811084) ^ -6883324;
					continue;
				case 20u:
					goto IL_021b;
				case 19u:
				{
					int num45;
					int num46;
					if (num22 != 160)
					{
						num45 = 2039994792;
						num46 = 2039994792;
					}
					else
					{
						num45 = 535312814;
						num46 = 535312814;
					}
					num23 = num45 ^ (int)(num24 * 1198856949);
					continue;
				}
				case 18u:
				{
					int num39;
					int num40;
					if (num22 == 48)
					{
						num39 = -148714828;
						num40 = -148714828;
					}
					else
					{
						num39 = -1056125049;
						num40 = -1056125049;
					}
					num23 = num39 ^ ((int)num24 * -926604948);
					continue;
				}
				case 17u:
					result = smethod_3();
					num23 = 1209289222;
					continue;
				case 16u:
					result = BitConverter.Int32BitsToSingle(BinaryPrimitives.ReadInt32BigEndian(smethod_0(4)));
					num23 = 1993001080;
					continue;
				case 15u:
					result = BitConverter.Int64BitsToDouble(BinaryPrimitives.ReadInt64BigEndian(smethod_0(8)));
					num23 = 1993001080;
					continue;
				case 14u:
				{
					int num37;
					int num38;
					if (num22 == 80)
					{
						num37 = -745455770;
						num38 = -745455770;
					}
					else
					{
						num37 = -198291359;
						num38 = -198291359;
					}
					num23 = num37 ^ (int)(num24 * 1819979116);
					continue;
				}
				case 13u:
					defaultInterpolatedStringHandler.AppendFormatted(num22, _003CModule_003E.smethod_6<string>(2126406601));
					num23 = 1871892722;
					continue;
				case 12u:
				{
					int num33;
					int num34;
					if (num22 == 96)
					{
						num33 = 713443512;
						num34 = 713443512;
					}
					else
					{
						num33 = 2088436417;
						num34 = 2088436417;
					}
					num23 = num33 ^ (int)(num24 * 1717174349);
					continue;
				}
				case 11u:
					num23 = ((int)num24 * -766502851) ^ 0x4AB84647;
					continue;
				case 10u:
					num23 = ((int)num24 * -1745902931) ^ 0x4FBE4077;
					continue;
				case 9u:
					goto IL_0383;
				case 8u:
					goto IL_03a4;
				case 7u:
					num23 = ((int)num24 * -1512061170) ^ 0x503123DA;
					continue;
				case 6u:
					result = smethod_2();
					num23 = 632300998;
					continue;
				case 5u:
				{
					int num31;
					int num32;
					if (num22 != 32)
					{
						num31 = 1571583280;
						num32 = 1571583280;
					}
					else
					{
						num31 = 233057860;
						num32 = 233057860;
					}
					num23 = num31 ^ ((int)num24 * -1822569573);
					continue;
				}
				case 4u:
					num23 = (int)(num24 * 2133378005) ^ -1527976543;
					continue;
				case 3u:
					result = BinaryPrimitives.ReadInt64BigEndian(smethod_0(8));
					num23 = 1993001080;
					continue;
				case 2u:
				{
					int num25;
					int num26;
					if (num22 == 176)
					{
						num25 = -729906634;
						num26 = -729906634;
					}
					else
					{
						num25 = -312641442;
						num26 = -312641442;
					}
					num23 = num25 ^ (int)(num24 * 2071867970);
					continue;
				}
				case 1u:
					result = BinaryPrimitives.ReadInt32BigEndian(smethod_0(4));
					num23 = 1037494282;
					continue;
				case 0u:
					result = false;
					num23 = 1158634809;
					continue;
				case 41u:
					goto IL_0565;
				case 35u:
					throw new InvalidDataException(defaultInterpolatedStringHandler.ToStringAndClear());
				default:
					return result;
				}
				break;
				IL_03a4:
				int num49;
				if (num22 != 192)
				{
					num23 = 1205827771;
					num49 = 1205827771;
				}
				else
				{
					num23 = 1344634276;
					num49 = 1344634276;
				}
				continue;
				IL_0383:
				int num50;
				if (num22 != 64)
				{
					num23 = 1144665995;
					num50 = 1144665995;
				}
				else
				{
					num23 = 987266670;
					num50 = 987266670;
				}
				continue;
				IL_021b:
				int num51;
				if (num22 <= 176)
				{
					num23 = 1010945354;
					num51 = 1010945354;
				}
				else
				{
					num23 = 1507402473;
					num51 = 1507402473;
				}
			}
			goto IL_0026;
			IL_0565:
			int num52;
			if (num22 <= 144)
			{
				num23 = 1855843475;
				num52 = 1855843475;
			}
			else
			{
				num23 = 807632545;
				num52 = 807632545;
			}
			goto IL_0494;
		}
	}
}
