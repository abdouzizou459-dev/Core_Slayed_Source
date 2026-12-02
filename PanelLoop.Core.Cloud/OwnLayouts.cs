using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using PanelLoop.Core.Tac;

namespace PanelLoop.Core.Cloud;

public static class OwnLayouts
{
	public sealed record Own(string Xml, int Width, int Height, double Hud)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			while (true)
			{
				int num = 1911727463;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ 0x5584CAE9)) % 5)
					{
					case 3u:
						stringBuilder.Append(' ');
						num = (int)(num2 * 68764868) ^ -1624469055;
						continue;
					case 2u:
						stringBuilder.Append(_003CModule_003E.smethod_6<string>(-1937847513));
						stringBuilder.Append(_003CModule_003E.smethod_4<string>(416730445));
						num = 97695663;
						continue;
					case 1u:
					{
						int num3;
						int num4;
						if (PrintMembers(stringBuilder))
						{
							num3 = -133904191;
							num4 = -133904191;
						}
						else
						{
							num3 = -1088176961;
							num4 = -1088176961;
						}
						num = num3 ^ ((int)num2 * -407073791);
						continue;
					}
					case 4u:
						break;
					default:
						stringBuilder.Append('}');
						return stringBuilder.ToString();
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
				int num = 2001296820;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ 0x240D885F)) % 8)
					{
					case 7u:
						builder.Append(Height.ToString());
						num = (int)((num2 * 389166367) ^ 0x4CFF351A);
						continue;
					case 5u:
						builder.Append(_003CModule_003E.smethod_6<string>(784924629));
						builder.Append(Width.ToString());
						builder.Append(_003CModule_003E.smethod_6<string>(1854895465));
						num = 1199355864;
						continue;
					case 4u:
						builder.Append(_003CModule_003E.smethod_2<string>(-252742707));
						num = 883517871;
						continue;
					case 3u:
						builder.Append(_003CModule_003E.smethod_2<string>(-39532472));
						num = 85992493;
						continue;
					case 2u:
						builder.Append((object?)Xml);
						num = (int)(num2 * 1084545534) ^ -947044538;
						continue;
					case 0u:
						builder.Append(Hud.ToString());
						num = ((int)num2 * -99023195) ^ 0x767E1E56;
						continue;
					case 6u:
						break;
					default:
						return true;
					}
					break;
				}
			}
		}

		[CompilerGenerated]
		public bool Equals(Own? other)
		{
			if ((object)this != other)
			{
				while (true)
				{
					int num = 371823429;
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)(num ^ 0x5C64EDAD)) % 9)
						{
						case 8u:
						{
							int num5;
							int num6;
							if ((object)other != null)
							{
								num5 = -380987573;
								num6 = -380987573;
							}
							else
							{
								num5 = -166583200;
								num6 = -166583200;
							}
							num = num5 ^ ((int)num2 * -1489797853);
							continue;
						}
						case 6u:
						{
							int num9;
							int num10;
							if (EqualityContract == other.EqualityContract)
							{
								num9 = -1472092636;
								num10 = -1472092636;
							}
							else
							{
								num9 = -1419193318;
								num10 = -1419193318;
							}
							num = num9 ^ ((int)num2 * -1218541969);
							continue;
						}
						case 3u:
						{
							int num7;
							int num8;
							if (!EqualityComparer<int>.Default.Equals(Height__BackingField, other.Height__BackingField))
							{
								num7 = 1391516724;
								num8 = 1391516724;
							}
							else
							{
								num7 = 1893973396;
								num8 = 1893973396;
							}
							num = num7 ^ ((int)num2 * -699217547);
							continue;
						}
						case 1u:
						{
							int num11;
							int num12;
							if (!EqualityComparer<string>.Default.Equals(Xml__BackingField, other.Xml__BackingField))
							{
								num11 = 528466675;
								num12 = 528466675;
							}
							else
							{
								num11 = 1482421765;
								num12 = 1482421765;
							}
							num = num11 ^ ((int)num2 * -517047647);
							continue;
						}
						case 0u:
						{
							int num3;
							int num4;
							if (EqualityComparer<int>.Default.Equals(Width__BackingField, other.Width__BackingField))
							{
								num3 = -49644145;
								num4 = -49644145;
							}
							else
							{
								num3 = -1192895162;
								num4 = -1192895162;
							}
							num = num3 ^ ((int)num2 * -1861452150);
							continue;
						}
						case 4u:
							break;
						case 2u:
							return EqualityComparer<double>.Default.Equals(Hud__BackingField, other.Hud__BackingField);
						case 7u:
							return false;
						default:
							goto end_IL_0149;
						}
						break;
					}
					continue;
					end_IL_0149:
					break;
				}
			}
			return true;
		}

		[CompilerGenerated]
		public void Deconstruct(out string Xml, out int Width, out int Height, out double Hud)
		{
			Xml = this.Xml;
			Width = this.Width;
			while (true)
			{
				int num = -1157516835;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -565006824)) % 4)
					{
					case 2u:
						Hud = this.Hud;
						num = ((int)num2 * -1471961870) ^ 0x5C0C62CF;
						continue;
					case 1u:
						Height = this.Height;
						num = ((int)num2 * -945773346) ^ -1625199280;
						continue;
					default:
						return;
					case 0u:
						break;
					case 3u:
						return;
					}
					break;
				}
			}
		}
	}

	[CompilerGenerated]
	private static string? DirForTests__BackingField;

	private static string Dir => DirForTests__BackingField ?? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), _003CModule_003E.smethod_4<string>(-1835500690), _003CModule_003E.smethod_5<string>(1349424158));

	internal static string? DirForTests
	{
		[CompilerGenerated]
		set
		{
			DirForTests__BackingField = value;
		}
	}

	public static Own? Load(TacScalePreset picture)
	{
		string text = TacPicture.Label(picture);
		Own result = default;
		while (true)
		{
			int num = 1378528051;
			while (true)
			{
				int num9;
				uint num2;
				switch ((num2 = (uint)(num ^ 0x7ACF60A2)) % 4)
				{
				case 1u:
				{
					int num10;
					if (text == null)
					{
						num9 = 1444279455;
						num10 = 1444279455;
					}
					else
					{
						num9 = 281626972;
						num10 = 281626972;
					}
					goto IL_0022;
				}
				case 2u:
					break;
				case 0u:
					return null;
				default:
					try
					{
						string path = Path.Combine(Dir, text + _003CModule_003E.smethod_3<string>(1644669978));
						while (true)
						{
							IL_00bf:
							int num3 = 445415656;
							while (true)
							{
								int num6;
								switch ((num2 = (uint)(num3 ^ 0x7ACF60A2)) % 4)
								{
								case 2u:
								{
									int num7;
									if (!File.Exists(path))
									{
										num6 = -600797165;
										num7 = -600797165;
									}
									else
									{
										num6 = -2039046515;
										num7 = -2039046515;
									}
									goto IL_0093;
								}
								case 0u:
									break;
								default:
								{
									GZipStream gZipStream = new GZipStream(new MemoryStream(Dpapi.Unprotect(File.ReadAllBytes(path))), CompressionMode.Decompress);
									try
									{
										StreamReader streamReader = new StreamReader(gZipStream, Encoding.UTF8);
										try
										{
											string xml = streamReader.ReadToEnd();
											(int, int) tuple = (2560, 1440);
											string path2 = Path.Combine(Dir, text + _003CModule_003E.smethod_5<string>(883328013));
											if (File.Exists(path2))
											{
												Match match = Regex.Match(File.ReadAllText(path2), _003CModule_003E.smethod_2<string>(-1775976948));
												if (match != null && match.Success)
												{
													tuple = (int.Parse(match.Groups[1].Value), int.Parse(match.Groups[2].Value));
												}
											}
											double hud = 1.0;
											string path3 = Path.Combine(Dir, text + _003CModule_003E.smethod_4<string>(-367207006));
											if (File.Exists(path3) && double.TryParse(File.ReadAllText(path3).Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out var result2) && result2 > 0.5 && result2 < 1.5)
											{
												hud = result2;
											}
											result = new Own(xml, tuple.Item1, tuple.Item2, hud);
										}
										finally
										{
											if (streamReader != null)
											{
												while (true)
												{
													IL_023f:
													int num4 = 1427856363;
													while (true)
													{
														switch ((num2 = (uint)(num4 ^ 0x7ACF60A2)) % 3)
														{
														case 1u:
															goto IL_020d;
														default:
															goto end_IL_0221;
														case 0u:
															break;
														case 2u:
															goto end_IL_0221;
														}
														goto IL_023f;
														IL_020d:
														((IDisposable)streamReader).Dispose();
														num4 = ((int)num2 * -1719249885) ^ -45497419;
														continue;
														end_IL_0221:
														break;
													}
													break;
												}
											}
										}
									}
									finally
									{
										if (gZipStream != null)
										{
											while (true)
											{
												IL_027e:
												int num5 = 579845355;
												while (true)
												{
													switch ((num2 = (uint)(num5 ^ 0x7ACF60A2)) % 3)
													{
													case 1u:
														goto IL_024c;
													default:
														goto end_IL_0260;
													case 0u:
														break;
													case 2u:
														goto end_IL_0260;
													}
													goto IL_027e;
													IL_024c:
													((IDisposable)gZipStream).Dispose();
													num5 = (int)((num2 * 1088222825) ^ 0xDBE52D6);
													continue;
													end_IL_0260:
													break;
												}
												break;
											}
										}
									}
									goto end_IL_009d;
								}
								case 3u:
									result = null;
									goto end_IL_009d;
								}
								goto IL_00bf;
								IL_0093:
								num3 = num6 ^ (int)(num2 * 448312767);
								continue;
								end_IL_009d:
								break;
							}
							break;
						}
					}
					catch
					{
						while (true)
						{
							IL_02bd:
							int num8 = 1560129539;
							while (true)
							{
								switch ((num2 = (uint)(num8 ^ 0x7ACF60A2)) % 3)
								{
								case 1u:
									goto IL_028e;
								default:
									goto end_IL_029f;
								case 2u:
									break;
								case 0u:
									goto end_IL_029f;
								}
								goto IL_02bd;
								IL_028e:
								result = null;
								num8 = ((int)num2 * -503652066) ^ 0x45E6E005;
								continue;
								end_IL_029f:
								break;
							}
							break;
						}
					}
					return result;
				}
				break;
				IL_0022:
				num = num9 ^ ((int)num2 * -1201383151);
			}
		}
	}

	public static int SetAside()
	{
		string dir = Dir;
		if (!Directory.Exists(dir))
		{
			goto IL_00b8;
		}
		goto IL_0173;
		IL_00b8:
		int num = -1213301473;
		goto IL_0128;
		IL_0128:
		string[] array = default;
		string[] files = default;
		int num3 = default;
		string text2 = default;
		string text = default;
		while (true)
		{
			uint num2;
			switch ((num2 = (uint)(num ^ -1990553000)) % 14)
			{
			case 13u:
				array = files;
				num3 = 0;
				num = (int)((num2 * 371122619) ^ 0x1345A66F);
				continue;
			case 12u:
			{
				int num4;
				int num5;
				if (files.Length == 0)
				{
					num4 = -1587437401;
					num5 = -1587437401;
				}
				else
				{
					num4 = -999171303;
					num5 = -999171303;
				}
				num = num4 ^ (int)(num2 * 2070003597);
				continue;
			}
			case 11u:
				text2 = Path.Combine(dir, _003CModule_003E.smethod_4<string>(-1317616736) + DateTime.Now.ToString(_003CModule_003E.smethod_6<string>(-1048310019)));
				num = -1588091387;
				continue;
			case 10u:
				num3++;
				num = (int)((num2 * 1696833191) ^ 0x67B95E86);
				continue;
			case 8u:
				num = ((int)num2 * -165218197) ^ 0x41B40A24;
				continue;
			case 6u:
				break;
			case 4u:
				File.Move(text, Path.Combine(text2, Path.GetFileName(text)), overwrite: true);
				num = ((int)num2 * -591744629) ^ -1564373722;
				continue;
			case 3u:
				Directory.CreateDirectory(text2);
				num = ((int)num2 * -895730237) ^ 0x3CE975E2;
				continue;
			case 1u:
				text = array[num3];
				num = -976387424;
				continue;
			case 0u:
				goto IL_0109;
			case 7u:
				goto IL_0173;
			default:
				return files.Count((string f) => f.EndsWith(_003CModule_003E.smethod_2<string>(-283505303), StringComparison.OrdinalIgnoreCase));
			case 5u:
				return 0;
			case 9u:
				return 0;
			}
			break;
			IL_0109:
			int num6;
			if (num3 < array.Length)
			{
				num = -917400877;
				num6 = -917400877;
			}
			else
			{
				num = -1349310834;
				num6 = -1349310834;
			}
		}
		goto IL_00b8;
		IL_0173:
		files = Directory.GetFiles(dir);
		num = -28778238;
		goto IL_0128;
	}
}
