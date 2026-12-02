using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace PanelLoop.Core.Tac;

public static class TacFastNetworkHealth
{
	private static readonly TimeSpan EvidenceWindow = TimeSpan.FromDays(14.0);

	public static string LogDirectory(TacEnvironment env)
	{
		DirectoryInfo? parent = Directory.GetParent(env.Root);
		object obj;
		if (parent == null)
		{
			obj = null;
		}
		else
		{
			obj = parent.FullName;
			if (obj != null)
			{
				goto IL_0021;
			}
		}
		obj = env.Root;
		goto IL_0021;
		IL_0021:
		return Path.Combine((string)obj, _003CModule_003E.smethod_6<string>(-1273826982), _003CModule_003E.smethod_5<string>(1125068605), _003CModule_003E.smethod_5<string>(-495279866));
	}

	public static IReadOnlyList<FileInfo> RecentSerialLogs(TacEnvironment env, int take = 40)
	{
		IReadOnlyList<FileInfo> result = default;
		try
		{
			DirectoryInfo directoryInfo = default;
			DateTime cutoff = default;
			while (true)
			{
				IL_0113:
				int num = -361974519;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -1114810931)) % 8)
					{
					case 7u:
						result = Array.Empty<FileInfo>();
						num = (int)((num2 * 595863875) ^ 0x5DEAEDE5);
						continue;
					case 4u:
						directoryInfo = new DirectoryInfo(LogDirectory(env));
						num = ((int)num2 * -353940541) ^ -96977549;
						continue;
					case 2u:
					{
						int num3;
						int num4;
						if (!directoryInfo.Exists)
						{
							num3 = -204853796;
							num4 = -204853796;
						}
						else
						{
							num3 = -961104038;
							num4 = -961104038;
						}
						num = num3 ^ (int)(num2 * 1511887463);
						continue;
					}
					case 1u:
						cutoff = DateTime.Now - EvidenceWindow;
						num = -274669067;
						continue;
					case 0u:
						result = (from f in directoryInfo.GetFiles(_003CModule_003E.smethod_3<string>(1864940230))
							where f.LastWriteTime >= cutoff
							orderby f.LastWriteTime descending
							select f).Take(Math.Max(1, take)).ToArray();
						num = -540311917;
						continue;
					default:
						goto end_IL_00e2;
					case 3u:
						break;
					case 5u:
						goto end_IL_00e2;
					case 6u:
						goto end_IL_00e2;
					}
					goto IL_0113;
					continue;
					end_IL_00e2:
					break;
				}
				break;
			}
		}
		catch
		{
			while (true)
			{
				IL_0151:
				int num5 = -971324120;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num5 ^ -1114810931)) % 3)
					{
					case 2u:
						goto IL_0121;
					default:
						goto end_IL_0134;
					case 0u:
						break;
					case 1u:
						goto end_IL_0134;
					}
					goto IL_0151;
					IL_0121:
					result = Array.Empty<FileInfo>();
					num5 = ((int)num2 * -1316475487) ^ 0x676BAE79;
					continue;
					end_IL_0134:
					break;
				}
				break;
			}
		}
		return result;
	}

	public static FastNetworkHealth Inspect(TacEnvironment env)
	{
		int num = 0;
		DateTime? dateTime = default;
		int num14 = default;
		FileInfo current = default;
		int num5 = default;
		while (true)
		{
			int num2 = -637330469;
			while (true)
			{
				uint num3;
				switch ((num3 = (uint)(num2 ^ -1330864691)) % 4)
				{
				case 3u:
					dateTime = null;
					num2 = (int)(num3 * 223504945) ^ -757075609;
					continue;
				case 2u:
					num14 = 0;
					num2 = ((int)num3 * -964493257) ^ 0x6B942D5C;
					continue;
				case 0u:
					break;
				default:
				{
					IEnumerator<FileInfo> enumerator = RecentSerialLogs(env).GetEnumerator();
					try
					{
						while (true)
						{
							IL_02ec:
							if (enumerator.MoveNext())
							{
								while (true)
								{
									current = enumerator.Current;
									int num4 = -377780944;
									while (true)
									{
										switch ((num3 = (uint)(num4 ^ -1330864691)) % 3)
										{
										case 0u:
											num4 = -1045172660;
											continue;
										case 1u:
											break;
										default:
											goto end_IL_008c;
										}
										break;
									}
									continue;
									end_IL_008c:
									break;
								}
								num5 = 0;
								try
								{
									FileStream fileStream = new FileStream(current.FullName, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
									try
									{
										StreamReader streamReader = new StreamReader(fileStream);
										try
										{
											string text = streamReader.ReadLine();
											while (true)
											{
												IL_0159:
												int num6;
												int num7;
												if (text == null)
												{
													num6 = -569767978;
													num7 = -569767978;
												}
												else
												{
													num6 = -496184459;
													num7 = -496184459;
												}
												while (true)
												{
													switch ((num3 = (uint)(num6 ^ -1330864691)) % 6)
													{
													case 5u:
														num5++;
														num6 = ((int)num3 * -1501564173) ^ -241428227;
														continue;
													case 3u:
														text = streamReader.ReadLine();
														num6 = -1030903683;
														continue;
													case 2u:
													{
														int num8;
														if (IsWatchdogLine(text))
														{
															num6 = -701846620;
															num8 = -701846620;
														}
														else
														{
															num6 = -1250427050;
															num8 = -1250427050;
														}
														continue;
													}
													case 0u:
														num6 = -496184459;
														continue;
													default:
														goto end_IL_0120;
													case 4u:
														break;
													case 1u:
														goto end_IL_0120;
													}
													goto IL_0159;
													continue;
													end_IL_0120:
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
													IL_019d:
													int num9 = -1922455951;
													while (true)
													{
														switch ((num3 = (uint)(num9 ^ -1330864691)) % 3)
														{
														case 1u:
															goto IL_016a;
														default:
															goto end_IL_017f;
														case 0u:
															break;
														case 2u:
															goto end_IL_017f;
														}
														goto IL_019d;
														IL_016a:
														((IDisposable)streamReader).Dispose();
														num9 = (int)((num3 * 1134718315) ^ 0x115DEBA7);
														continue;
														end_IL_017f:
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
												IL_01e0:
												int num10 = -631011521;
												while (true)
												{
													switch ((num3 = (uint)(num10 ^ -1330864691)) % 3)
													{
													case 2u:
														goto IL_01ad;
													default:
														goto end_IL_01c2;
													case 0u:
														break;
													case 1u:
														goto end_IL_01c2;
													}
													goto IL_01e0;
													IL_01ad:
													((IDisposable)fileStream).Dispose();
													num10 = (int)((num3 * 269009731) ^ 0x1A3D15C4);
													continue;
													end_IL_01c2:
													break;
												}
												break;
											}
										}
									}
								}
								catch
								{
									continue;
								}
								if (num5 == 0)
								{
									continue;
								}
								goto IL_02de;
							}
							int num11 = -326648072;
							goto IL_02a7;
							IL_02de:
							num11 = -69144362;
							goto IL_02a7;
							IL_02a7:
							while (true)
							{
								switch ((num3 = (uint)(num11 ^ -1330864691)) % 9)
								{
								case 8u:
									num += num5;
									num11 = (int)((num3 * 755301644) ^ 0x2B9B4E21);
									continue;
								case 7u:
									num14++;
									num11 = ((int)num3 * -47643575) ^ -133970699;
									continue;
								case 5u:
									break;
								case 3u:
									dateTime = current.LastWriteTime;
									num11 = -301506710;
									continue;
								case 0u:
								{
									int num12;
									int num13;
									if (!dateTime.HasValue)
									{
										num12 = 319635347;
										num13 = 319635347;
									}
									else
									{
										num12 = 700722829;
										num13 = 700722829;
									}
									num11 = num12 ^ (int)(num3 * 1732195868);
									continue;
								}
								default:
									goto end_IL_02a7;
								case 6u:
									goto IL_02de;
								case 2u:
								case 4u:
									goto IL_02ec;
								case 1u:
									goto end_IL_02a7;
								}
								DateTime lastWriteTime = current.LastWriteTime;
								DateTime? dateTime2 = dateTime;
								if (!dateTime2.HasValue)
								{
									num11 = (int)((num3 * 1949723528) ^ 0x47F0CFBF);
									continue;
								}
								if (!(lastWriteTime > dateTime2.GetValueOrDefault()))
								{
									goto IL_02ec;
								}
								num11 = -440343213;
								continue;
								end_IL_02a7:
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
								IL_0332:
								int num15 = -1422433116;
								while (true)
								{
									switch ((num3 = (uint)(num15 ^ -1330864691)) % 3)
									{
									case 2u:
										goto IL_0300;
									default:
										goto end_IL_0314;
									case 0u:
										break;
									case 1u:
										goto end_IL_0314;
									}
									goto IL_0332;
									IL_0300:
									enumerator.Dispose();
									num15 = ((int)num3 * -1006549889) ^ -1117942187;
									continue;
									end_IL_0314:
									break;
								}
								break;
							}
						}
					}
					return new FastNetworkHealth(num, num14, dateTime);
				}
				}
				break;
			}
		}
	}

	internal static bool IsWatchdogLine(string line)
	{
		if (line.Contains(_003CModule_003E.smethod_5<string>(2057260895), StringComparison.OrdinalIgnoreCase))
		{
			while (true)
			{
				int num = 1332868263;
				while (true)
				{
					switch ((uint)(num ^ 0x9C2855E) % 6u)
					{
					case 5u:
						break;
					case 4u:
						goto IL_0044;
					case 2u:
						goto end_IL_006e;
					case 0u:
						return true;
					case 3u:
						return line.Contains(_003CModule_003E.smethod_4<string>(1285431970), StringComparison.OrdinalIgnoreCase);
					default:
						goto end_IL_0095;
					}
					int num2;
					if (!line.Contains(_003CModule_003E.smethod_2<string>(1186483940), StringComparison.OrdinalIgnoreCase))
					{
						num = 1156220685;
						num2 = 1156220685;
					}
					else
					{
						num = 1734427252;
						num2 = 1734427252;
					}
					continue;
					IL_0044:
					int num3;
					if (line.Contains(_003CModule_003E.smethod_6<string>(-1540062695), StringComparison.OrdinalIgnoreCase))
					{
						num = 840700114;
						num3 = 840700114;
					}
					else
					{
						num = 1789178203;
						num3 = 1789178203;
					}
					continue;
					end_IL_006e:
					break;
				}
				continue;
				end_IL_0095:
				break;
			}
		}
		return false;
	}
}
