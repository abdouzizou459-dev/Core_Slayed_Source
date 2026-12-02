using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;

namespace PanelLoop.Core.Tac;

public static class PhysicalKeys
{
	private const uint VkToScan = 0u;

	private const uint ScanToVk = 1u;

	private const uint VkToChar = 2u;

	private static readonly Dictionary<uint, int> UsKeyAt = new Dictionary<uint, int>
	{
		[2u] = 49,
		[3u] = 50,
		[4u] = 51,
		[5u] = 52,
		[6u] = 53,
		[7u] = 54,
		[8u] = 55,
		[9u] = 56,
		[10u] = 57,
		[11u] = 48,
		[12u] = 189,
		[13u] = 187,
		[16u] = 81,
		[17u] = 87,
		[18u] = 69,
		[19u] = 82,
		[20u] = 84,
		[21u] = 89,
		[22u] = 85,
		[23u] = 73,
		[24u] = 79,
		[25u] = 80,
		[26u] = 219,
		[27u] = 221,
		[30u] = 65,
		[31u] = 83,
		[32u] = 68,
		[33u] = 70,
		[34u] = 71,
		[35u] = 72,
		[36u] = 74,
		[37u] = 75,
		[38u] = 76,
		[39u] = 186,
		[40u] = 222,
		[41u] = 192,
		[43u] = 220,
		[44u] = 90,
		[45u] = 88,
		[46u] = 67,
		[47u] = 86,
		[48u] = 66,
		[49u] = 78,
		[50u] = 77,
		[51u] = 188,
		[52u] = 190,
		[53u] = 191,
		[86u] = 226
	};

	private static readonly Dictionary<int, uint> ScanOfUsKey = UsKeyAt.ToDictionary((KeyValuePair<uint, int> p) => p.Value, (KeyValuePair<uint, int> p) => p.Key);

	[DllImport("user32.dll")]
	private static extern uint MapVirtualKey(uint code, uint mapType);

	public static bool Positional(int vk)
	{
		if (vk >= 186)
		{
			goto IL_009c;
		}
		goto IL_01f2;
		IL_009c:
		int num = 1748340204;
		goto IL_0191;
		IL_0191:
		bool result = default;
		while (true)
		{
			uint num2;
			switch ((num2 = (uint)(num ^ 0x6BFF33E2)) % 16)
			{
			case 15u:
				break;
			case 14u:
			{
				int num11;
				int num12;
				if (vk < 219)
				{
					num11 = -1736431881;
					num12 = -1736431881;
				}
				else
				{
					num11 = -1355074859;
					num12 = -1355074859;
				}
				num = num11 ^ ((int)num2 * -648315005);
				continue;
			}
			case 13u:
			{
				int num9;
				int num10;
				if (vk > 223)
				{
					num9 = 1322278024;
					num10 = 1322278024;
				}
				else
				{
					num9 = 1522125901;
					num10 = 1522125901;
				}
				num = num9 ^ ((int)num2 * -387065125);
				continue;
			}
			case 11u:
				goto end_IL_0191;
			case 10u:
			{
				int num5;
				int num6;
				if (vk > 90)
				{
					num5 = -113044194;
					num6 = -113044194;
				}
				else
				{
					num5 = -1955769764;
					num6 = -1955769764;
				}
				num = num5 ^ (int)(num2 * 44489803);
				continue;
			}
			case 9u:
				result = false;
				num = 1663265710;
				continue;
			case 8u:
				num = ((int)num2 * -363998561) ^ -772823885;
				continue;
			case 6u:
				goto IL_00ed;
			case 5u:
			{
				int num7;
				int num8;
				if (vk != 226)
				{
					num7 = -886030509;
					num8 = -886030509;
				}
				else
				{
					num7 = -1982730240;
					num8 = -1982730240;
				}
				num = num7 ^ ((int)num2 * -119409958);
				continue;
			}
			case 4u:
			{
				int num3;
				int num4;
				if (vk <= 57)
				{
					num3 = -598730438;
					num4 = -598730438;
				}
				else
				{
					num3 = -1315236573;
					num4 = -1315236573;
				}
				num = num3 ^ (int)(num2 * 621935102);
				continue;
			}
			case 3u:
				num = (int)((num2 * 1560318748) ^ 0xDBA9E0F);
				continue;
			case 2u:
				num = ((int)num2 * -409694192) ^ 0x27BDF2BB;
				continue;
			case 1u:
				num = (int)((num2 * 1220104592) ^ 0x64AD0C3E);
				continue;
			case 0u:
				result = true;
				num = 901421955;
				continue;
			case 7u:
				goto IL_01f2;
			default:
				return result;
			}
			int num13;
			if (vk > 192)
			{
				num = 786444602;
				num13 = 786444602;
			}
			else
			{
				num = 363551874;
				num13 = 363551874;
			}
			continue;
			IL_00ed:
			int num14;
			if (vk < 48)
			{
				num = 2019578011;
				num14 = 2019578011;
			}
			else
			{
				num = 1032700614;
				num14 = 1032700614;
			}
			continue;
			end_IL_0191:
			break;
		}
		goto IL_009c;
		IL_01f2:
		int num15;
		if (vk >= 65)
		{
			num = 1266431544;
			num15 = 1266431544;
		}
		else
		{
			num = 698743572;
			num15 = 698743572;
		}
		goto IL_0191;
	}

	public static int FromPressed(int vk)
	{
		if (!Positional(vk))
		{
			uint num = 557227333u;
			return vk;
		}
		int result = default;
		try
		{
			uint num2 = MapVirtualKey((uint)vk, 0u);
			if (num2 != 0)
			{
				goto IL_001c;
			}
			goto IL_0069;
			IL_001c:
			int num3 = -1206946241;
			goto IL_003f;
			IL_003f:
			int value;
			while (true)
			{
				uint num;
				switch ((num = (uint)(num3 ^ -1312692483)) % 4)
				{
				case 3u:
					break;
				case 2u:
					goto IL_0023;
				default:
					goto end_IL_0011;
				case 1u:
					goto IL_0069;
				case 0u:
					goto end_IL_0011;
				}
				break;
				IL_0023:
				if (!UsKeyAt.TryGetValue(num2, out value))
				{
					num3 = ((int)num * -1658765917) ^ -1625376762;
					continue;
				}
				goto IL_0060;
			}
			goto IL_001c;
			IL_0069:
			int num4 = vk;
			goto IL_0061;
			IL_0061:
			result = num4;
			num3 = -826336971;
			goto IL_003f;
			IL_0060:
			num4 = value;
			goto IL_0061;
			end_IL_0011:;
		}
		catch
		{
			result = vk;
		}
		return result;
	}

	public static int ToLocal(int tacKey)
	{
		if (Positional(tacKey))
		{
			uint value = default;
			int result = default;
			while (true)
			{
				int num = -2020907638;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -1726898007)) % 4)
					{
					case 3u:
					{
						int num6;
						int num7;
						if (ScanOfUsKey.TryGetValue(tacKey, out value))
						{
							num6 = -49547704;
							num7 = -49547704;
						}
						else
						{
							num6 = -1013435031;
							num7 = -1013435031;
						}
						num = num6 ^ ((int)num2 * -1591523340);
						continue;
					}
					case 2u:
						break;
					default:
						try
						{
							uint num3 = MapVirtualKey(value, 1u);
							int num4;
							if (num3 != 0)
							{
								num4 = (int)num3;
								goto IL_0073;
							}
							goto IL_0096;
							IL_0096:
							int num5 = -1930760120;
							goto IL_0079;
							IL_0073:
							result = num4;
							num5 = -1475091391;
							goto IL_0079;
							IL_0079:
							switch ((num2 = (uint)(num5 ^ -1726898007)) % 3)
							{
							case 1u:
								break;
							default:
								goto end_IL_0064;
							case 2u:
								goto IL_0096;
							case 0u:
								goto end_IL_0064;
							}
							num4 = tacKey;
							goto IL_0073;
							end_IL_0064:;
						}
						catch
						{
							result = tacKey;
						}
						return result;
					case 0u:
						goto end_IL_005c;
					}
					break;
				}
				continue;
				end_IL_005c:
				break;
			}
		}
		return tacKey;
	}

	public static string Label(int tacKey)
	{
		if (Positional(tacKey))
		{
			try
			{
				uint num = MapVirtualKey((uint)ToLocal(tacKey), 2u) & 0x7FFFFFFF;
				if (num > 32)
				{
					char c = default;
					string result = default;
					while (true)
					{
						IL_00a6:
						int num2 = 677893370;
						while (true)
						{
							uint num3;
							switch ((num3 = (uint)(num2 ^ 0x5793922F)) % 6)
							{
							case 4u:
								c = char.ToUpper((char)num);
								num2 = (int)(num3 * 540969553) ^ -222291568;
								continue;
							case 3u:
							{
								int num4;
								int num5;
								if (num >= 65535)
								{
									num4 = -908398622;
									num5 = -908398622;
								}
								else
								{
									num4 = -1450014873;
									num5 = -1450014873;
								}
								num2 = num4 ^ ((int)num3 * -521716704);
								continue;
							}
							case 1u:
								result = c.ToString();
								num2 = (int)((num3 * 545593545) ^ 0x5C5C2400);
								continue;
							default:
								goto end_IL_007d;
							case 0u:
								break;
							case 5u:
								goto end_IL_007d;
							case 2u:
								return result;
							}
							goto IL_00a6;
							continue;
							end_IL_007d:
							break;
						}
						break;
					}
				}
			}
			catch
			{
			}
		}
		return ProKeys.KeyName(tacKey);
	}

	public static bool MigrateSaved(ProKeymapSettings s)
	{
		bool result = false;
		using (List<string>.Enumerator enumerator = s.Keys.Keys.ToList().GetEnumerator())
		{
			string current = default;
			int num4 = default;
			while (true)
			{
				IL_0108:
				int num;
				int num2;
				if (!enumerator.MoveNext())
				{
					num = -1696561959;
					num2 = -1696561959;
				}
				else
				{
					num = -356606033;
					num2 = -356606033;
				}
				while (true)
				{
					uint num3;
					switch ((num3 = (uint)(num ^ -1186435800)) % 8)
					{
					case 7u:
						current = enumerator.Current;
						num = -468172344;
						continue;
					case 5u:
					{
						int num5;
						int num6;
						if (num4 == s.Keys[current])
						{
							num5 = 2109537377;
							num6 = 2109537377;
						}
						else
						{
							num5 = 1357799509;
							num6 = 1357799509;
						}
						num = num5 ^ (int)(num3 * 950768395);
						continue;
					}
					case 4u:
						num = -356606033;
						continue;
					case 3u:
						result = true;
						num = (int)((num3 * 102274844) ^ 0x4CB08552);
						continue;
					case 2u:
						s.Keys[current] = num4;
						num = ((int)num3 * -1867303488) ^ -1704171933;
						continue;
					case 0u:
						num4 = FromPressed(s.Keys[current]);
						num = (int)((num3 * 174360748) ^ 0x1210A1DD);
						continue;
					default:
						goto end_IL_00c7;
					case 6u:
						break;
					case 1u:
						goto end_IL_00c7;
					}
					goto IL_0108;
					continue;
					end_IL_00c7:
					break;
				}
				break;
			}
		}
		int num7 = 0;
		int num10 = default;
		while (true)
		{
			int num8;
			int num9;
			if (num7 >= s.Extra.Count)
			{
				num8 = -67288989;
				num9 = -67288989;
			}
			else
			{
				num8 = -128335750;
				num9 = -128335750;
			}
			while (true)
			{
				uint num3;
				switch ((num3 = (uint)(num8 ^ -1186435800)) % 7)
				{
				case 5u:
					num10 = FromPressed(s.Extra[num7].Key);
					num8 = -1430906127;
					continue;
				case 3u:
					num7++;
					num8 = -1173633725;
					continue;
				case 2u:
				{
					int num11;
					int num12;
					if (num10 == s.Extra[num7].Key)
					{
						num11 = 592708898;
						num12 = 592708898;
					}
					else
					{
						num11 = 2028533049;
						num12 = 2028533049;
					}
					num8 = num11 ^ ((int)num3 * -1183808163);
					continue;
				}
				case 1u:
					s.Extra[num7] = s.Extra[num7] with
					{
						Key = num10
					};
					result = true;
					num8 = (int)((num3 * 2122210591) ^ 0x1DEA6E4B);
					continue;
				case 0u:
					num8 = -128335750;
					continue;
				case 6u:
					break;
				default:
					return result;
				}
				break;
			}
		}
	}
}
