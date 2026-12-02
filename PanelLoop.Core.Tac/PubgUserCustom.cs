using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;

namespace PanelLoop.Core.Tac;

public static class PubgUserCustom
{
	public const string FileName = "UserCustom.ini";

	public const string UserSection = "[UserCustom DeviceProfile]";

	private const byte Key = 121;

	public static readonly string[] FrameRateCaps = BuildCaps();

	private static string[] BuildCaps()
	{
		List<string> list = new List<string>();
		string[] array = new string[7]
		{
			_003CModule_003E.smethod_4<string>(-2064049126),
			_003CModule_003E.smethod_3<string>(1457887410),
			_003CModule_003E.smethod_6<string>(918621481),
			_003CModule_003E.smethod_3<string>(476494659),
			_003CModule_003E.smethod_6<string>(499071858),
			_003CModule_003E.smethod_6<string>(-1763847585),
			_003CModule_003E.smethod_6<string>(-683820781)
		};
		int num = 0;
		string text = default;
		while (true)
		{
			int num2 = -289884791;
			while (true)
			{
				uint num3;
				switch ((num3 = (uint)(num2 ^ -715096280)) % 9)
				{
				case 8u:
					list.Add(_003CModule_003E.smethod_5<string>(-670972220) + text + _003CModule_003E.smethod_4<string>(-355523321));
					num2 = -211074584;
					continue;
				case 7u:
					list.Add(_003CModule_003E.smethod_2<string>(109423118) + text);
					num2 = -437642449;
					continue;
				case 6u:
					num++;
					num2 = (int)((num3 * 295222477) ^ 0x1CA72422);
					continue;
				case 5u:
					list.Add(_003CModule_003E.smethod_4<string>(366345732));
					num2 = -158208477;
					continue;
				case 3u:
					text = array[num];
					num2 = -627865420;
					continue;
				case 2u:
					num2 = (int)(num3 * 1541036400) ^ -220887918;
					continue;
				case 1u:
				{
					int num4;
					if (num < array.Length)
					{
						num2 = -1526661161;
						num4 = -1526661161;
					}
					else
					{
						num2 = -1423773899;
						num4 = -1423773899;
					}
					continue;
				}
				case 4u:
					break;
				default:
					return list.ToArray();
				}
				break;
			}
		}
	}

	private static string QualityOf(string cap)
	{
		string text = cap.Substring(_003CModule_003E.smethod_4<string>(-126982644).Length).Replace(_003CModule_003E.smethod_5<string>(354439299), "");
		char c = default;
		string result = default;
		int length = default;
		while (true)
		{
			int num = 615281677;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x5C7AC236)) % 52)
				{
				case 51u:
				{
					int num8;
					if (!(text == _003CModule_003E.smethod_5<string>(-490328775)))
					{
						num = 95307645;
						num8 = 95307645;
					}
					else
					{
						num = 1141985596;
						num8 = 1141985596;
					}
					continue;
				}
				case 50u:
					num = (int)(num2 * 258376192) ^ -172124165;
					continue;
				case 49u:
					num = (int)(num2 * 1648640588) ^ -1206984271;
					continue;
				case 48u:
				{
					int num27;
					int num28;
					if (c != 'U')
					{
						num27 = 1582842142;
						num28 = 1582842142;
					}
					else
					{
						num27 = 228751208;
						num28 = 228751208;
					}
					num = num27 ^ ((int)num2 * -1162607652);
					continue;
				}
				case 47u:
					num = (int)(num2 * 1030576838) ^ -1206728257;
					continue;
				case 46u:
					num = (int)((num2 * 1910061195) ^ 0x4CA0074F);
					continue;
				case 45u:
					result = _003CModule_003E.smethod_6<string>(-1645897798);
					num = 86166558;
					continue;
				case 44u:
				{
					int num30;
					int num31;
					if (length != 12)
					{
						num30 = -174575691;
						num31 = -174575691;
					}
					else
					{
						num30 = -1432712970;
						num31 = -1432712970;
					}
					num = num30 ^ (int)(num2 * 289033775);
					continue;
				}
				case 43u:
				{
					int num20;
					if (!(text == _003CModule_003E.smethod_3<string>(1457887410)))
					{
						num = 1055727975;
						num20 = 1055727975;
					}
					else
					{
						num = 165710475;
						num20 = 165710475;
					}
					continue;
				}
				case 42u:
				{
					c = text[0];
					int num11;
					if ((uint)c > 72u)
					{
						num = 389774717;
						num11 = 389774717;
					}
					else
					{
						num = 1636049983;
						num11 = 1636049983;
					}
					continue;
				}
				case 41u:
					num = ((int)num2 * -579927731) ^ 0x184CDEAC;
					continue;
				case 40u:
					result = _003CModule_003E.smethod_3<string>(1589363814);
					num = 516383739;
					continue;
				case 39u:
				{
					int num32;
					int num33;
					if (length == 3)
					{
						num32 = 1752565476;
						num33 = 1752565476;
					}
					else
					{
						num32 = 841007063;
						num33 = 841007063;
					}
					num = num32 ^ ((int)num2 * -612407172);
					continue;
				}
				case 38u:
				{
					int num26;
					if (!(text == _003CModule_003E.smethod_3<string>(892265149)))
					{
						num = 850335001;
						num26 = 850335001;
					}
					else
					{
						num = 1566046023;
						num26 = 1566046023;
					}
					continue;
				}
				case 37u:
					result = _003CModule_003E.smethod_5<string>(268102832);
					num = 1115536917;
					continue;
				case 36u:
					c = text[0];
					num = 1497290066;
					continue;
				case 35u:
					num = ((int)num2 * -1527336961) ^ -600618352;
					continue;
				case 34u:
					num = (int)((num2 * 1556136502) ^ 0x30B32899);
					continue;
				case 33u:
					num = (int)((num2 * 1307007653) ^ 0x7620DA8C);
					continue;
				case 32u:
					num = (int)(num2 * 1133229248) ^ -278284805;
					continue;
				case 31u:
				{
					int num19;
					if (!(text == _003CModule_003E.smethod_2<string>(-101659180)))
					{
						num = 1564060656;
						num19 = 1564060656;
					}
					else
					{
						num = 1852161048;
						num19 = 1852161048;
					}
					continue;
				}
				case 30u:
				{
					int num16;
					if (length != 10)
					{
						num = 1786690438;
						num16 = 1786690438;
					}
					else
					{
						num = 1491058118;
						num16 = 1491058118;
					}
					continue;
				}
				case 29u:
				{
					int num12;
					int num13;
					if (c != 'D')
					{
						num12 = 377940187;
						num13 = 377940187;
					}
					else
					{
						num12 = 1399870802;
						num13 = 1399870802;
					}
					num = num12 ^ ((int)num2 * -366535497);
					continue;
				}
				case 28u:
				{
					int num4;
					int num5;
					if (c != 'V')
					{
						num4 = 1903316080;
						num5 = 1903316080;
					}
					else
					{
						num4 = 1350628912;
						num5 = 1350628912;
					}
					num = num4 ^ (int)(num2 * 463155279);
					continue;
				}
				case 27u:
					num = (int)(num2 * 1075336824) ^ -539617355;
					continue;
				case 26u:
					num = (int)((num2 * 471803367) ^ 0x15FC857F);
					continue;
				case 23u:
				{
					int num29;
					if (c == 'L')
					{
						num = 576412873;
						num29 = 576412873;
					}
					else
					{
						num = 349395041;
						num29 = 349395041;
					}
					continue;
				}
				case 22u:
				{
					int num25;
					if (text == _003CModule_003E.smethod_3<string>(-306694849))
					{
						num = 1424161027;
						num25 = 1424161027;
					}
					else
					{
						num = 229228259;
						num25 = 229228259;
					}
					continue;
				}
				case 21u:
					result = _003CModule_003E.smethod_5<string>(-850527916);
					num = 1833857740;
					continue;
				case 20u:
					num = ((int)num2 * -1776271871) ^ 0x77AB0A6B;
					continue;
				case 19u:
					num = ((int)num2 * -784712195) ^ 0x362F666C;
					continue;
				case 18u:
				{
					int num23;
					int num24;
					if (c != 'H')
					{
						num23 = -1861332712;
						num24 = -1861332712;
					}
					else
					{
						num23 = -38640047;
						num24 = -38640047;
					}
					num = num23 ^ ((int)num2 * -1434278108);
					continue;
				}
				case 17u:
				{
					int num22;
					if (!(text == _003CModule_003E.smethod_5<string>(-1230287594)))
					{
						num = 873205728;
						num22 = 873205728;
					}
					else
					{
						num = 1613713086;
						num22 = 1613713086;
					}
					continue;
				}
				case 16u:
				{
					int num21;
					if (text == _003CModule_003E.smethod_5<string>(-298095304))
					{
						num = 682949963;
						num21 = 682949963;
					}
					else
					{
						num = 656615;
						num21 = 656615;
					}
					continue;
				}
				case 15u:
				{
					int num17;
					int num18;
					if (text != null)
					{
						num17 = 1493775513;
						num18 = 1493775513;
					}
					else
					{
						num17 = 169039174;
						num18 = 169039174;
					}
					num = num17 ^ ((int)num2 * -997289407);
					continue;
				}
				case 14u:
					result = _003CModule_003E.smethod_4<string>(-1232813867);
					num = 516383739;
					continue;
				case 13u:
				{
					int num14;
					int num15;
					if (length != 4)
					{
						num14 = -929281976;
						num15 = -929281976;
					}
					else
					{
						num14 = -1276212422;
						num15 = -1276212422;
					}
					num = num14 ^ ((int)num2 * -1550781113);
					continue;
				}
				case 12u:
					num = ((int)num2 * -1197590832) ^ -1175415941;
					continue;
				case 11u:
				{
					int num9;
					int num10;
					if (c == 'M')
					{
						num9 = -1247744748;
						num10 = -1247744748;
					}
					else
					{
						num9 = -143120988;
						num10 = -143120988;
					}
					num = num9 ^ ((int)num2 * -1913570295);
					continue;
				}
				case 10u:
					result = _003CModule_003E.smethod_4<string>(-1548603660);
					num = 1885424550;
					continue;
				case 9u:
					result = _003CModule_003E.smethod_2<string>(99153395);
					num = 197980798;
					continue;
				case 8u:
					result = _003CModule_003E.smethod_2<string>(-1512112760);
					num = 516383739;
					continue;
				case 7u:
					result = text;
					num = 516383739;
					continue;
				case 6u:
					num = ((int)num2 * -1470421121) ^ 0x7C81C87;
					continue;
				case 5u:
					num = ((int)num2 * -1165286626) ^ -680547301;
					continue;
				case 4u:
				{
					int num6;
					int num7;
					if (length <= 4)
					{
						num6 = 1788343217;
						num7 = 1788343217;
					}
					else
					{
						num6 = 331627700;
						num7 = 331627700;
					}
					num = num6 ^ ((int)num2 * -1479738494);
					continue;
				}
				case 3u:
				{
					int num3;
					if (!(text == _003CModule_003E.smethod_2<string>(-1542875356)))
					{
						num = 1512240416;
						num3 = 1512240416;
					}
					else
					{
						num = 1694231694;
						num3 = 1694231694;
					}
					continue;
				}
				case 2u:
					num = (int)((num2 * 625129084) ^ 0x6D8336D5);
					continue;
				case 1u:
					num = (int)(num2 * 1237630130) ^ -2141780241;
					continue;
				case 0u:
					length = text.Length;
					num = (int)((num2 * 556195470) ^ 0x4ECD3592);
					continue;
				case 24u:
					break;
				default:
					return result;
				}
				break;
			}
		}
	}

	public static string Encode(string text)
	{
		StringBuilder stringBuilder = new StringBuilder(text.Length * 2);
		string text2 = default;
		int num3 = default;
		while (true)
		{
			int num = 804575722;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x4D3B526B)) % 8)
				{
				case 7u:
				{
					char c = text2[num3];
					stringBuilder.Append(((byte)(c ^ 0x79)).ToString(_003CModule_003E.smethod_6<string>(2126406601)));
					num = 1820558137;
					continue;
				}
				case 6u:
					num3 = 0;
					num = (int)((num2 * 1340873023) ^ 0x3C84A7A2);
					continue;
				case 5u:
				{
					int num4;
					if (num3 >= text2.Length)
					{
						num = 879729067;
						num4 = 879729067;
					}
					else
					{
						num = 1073282044;
						num4 = 1073282044;
					}
					continue;
				}
				case 3u:
					num = ((int)num2 * -367514537) ^ -955691045;
					continue;
				case 2u:
					num3++;
					num = (int)((num2 * 629201585) ^ 0x214F3EA4);
					continue;
				case 1u:
					text2 = text;
					num = (int)((num2 * 65330389) ^ 0x76C508F0);
					continue;
				case 4u:
					break;
				default:
					return stringBuilder.ToString();
				}
				break;
			}
		}
	}

	public static string? Decode(string hex)
	{
		if (hex.Length != 0)
		{
			int num10 = default;
			string text = default;
			StringBuilder stringBuilder = default;
			int num3 = default;
			char c = default;
			byte result = default;
			while (true)
			{
				int num = -1883251040;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -1765883159)) % 20)
					{
					case 18u:
						num10 += 2;
						num = (int)(num2 * 797874614) ^ -485385629;
						continue;
					case 17u:
					{
						int num11;
						int num12;
						if (hex.Length % 2 == 0)
						{
							num11 = -80380489;
							num12 = -80380489;
						}
						else
						{
							num11 = -967200860;
							num12 = -967200860;
						}
						num = num11 ^ (int)(num2 * 991514145);
						continue;
					}
					case 16u:
						num10 = 0;
						num = (int)(num2 * 1242718062) ^ -1910336881;
						continue;
					case 15u:
						text = stringBuilder.ToString();
						num3 = text.IndexOf('=');
						num = (int)((num2 * 2083967177) ^ 0x4875DAC3);
						continue;
					case 14u:
						break;
					case 13u:
						stringBuilder.Append(c);
						num = -94356085;
						continue;
					case 10u:
						c = (char)(result ^ 0x79);
						num = -609032622;
						continue;
					case 9u:
					{
						int num6;
						int num7;
						if (num3 > 0)
						{
							num6 = -1660032907;
							num7 = -1660032907;
						}
						else
						{
							num6 = -874513120;
							num7 = -874513120;
						}
						num = num6 ^ (int)(num2 * 588011757);
						continue;
					}
					case 8u:
					{
						int num13;
						int num14;
						if (c > '~')
						{
							num13 = -357309718;
							num14 = -357309718;
						}
						else
						{
							num13 = -501653264;
							num14 = -501653264;
						}
						num = num13 ^ (int)(num2 * 1007170686);
						continue;
					}
					case 7u:
					{
						int num8;
						int num9;
						if (c >= ' ')
						{
							num8 = 33373572;
							num9 = 33373572;
						}
						else
						{
							num8 = 850779363;
							num9 = 850779363;
						}
						num = num8 ^ (int)(num2 * 1621028115);
						continue;
					}
					case 6u:
						num = (int)(num2 * 825376939) ^ -148192539;
						continue;
					case 5u:
					{
						int num4;
						int num5;
						if (num3 < text.Length - 1)
						{
							num4 = 1850494417;
							num5 = 1850494417;
						}
						else
						{
							num4 = 909768941;
							num5 = 909768941;
						}
						num = num4 ^ ((int)num2 * -137745276);
						continue;
					}
					case 3u:
						stringBuilder = new StringBuilder(hex.Length / 2);
						num = -76003779;
						continue;
					case 2u:
						goto IL_01b4;
					case 11u:
						goto end_IL_01d4;
					default:
						return text;
					case 1u:
						return null;
					case 12u:
						return null;
					case 19u:
						return null;
					case 4u:
						goto end_IL_0237;
					}
					int num15;
					if (byte.TryParse(hex.AsSpan(num10, 2), NumberStyles.HexNumber, null, out result))
					{
						num = -2026911537;
						num15 = -2026911537;
					}
					else
					{
						num = -1757595424;
						num15 = -1757595424;
					}
					continue;
					IL_01b4:
					int num16;
					if (num10 >= hex.Length)
					{
						num = -237373802;
						num16 = -237373802;
					}
					else
					{
						num = -536842809;
						num16 = -536842809;
					}
					continue;
					end_IL_01d4:
					break;
				}
				continue;
				end_IL_0237:
				break;
			}
		}
		return null;
	}

	public static void Validate(byte[] bytes)
	{
		int num = bytes.Length;
		if (num <= 262144)
		{
			goto IL_002d;
		}
		goto IL_00d2;
		IL_002d:
		int num2 = -715779513;
		goto IL_00a0;
		IL_00a0:
		bool flag = default;
		while (true)
		{
			uint num3;
			switch ((num3 = (uint)(num2 ^ -543156483)) % 8)
			{
			case 7u:
				break;
			case 6u:
				goto end_IL_00a0;
			case 4u:
				goto IL_0034;
			case 2u:
			{
				int num4;
				int num5;
				if (num != 0)
				{
					num4 = -781731348;
					num5 = -781731348;
				}
				else
				{
					num4 = -1211361008;
					num5 = -1211361008;
				}
				num2 = num4 ^ (int)(num3 * 76935756);
				continue;
			}
			case 1u:
				flag = false;
				num2 = -601398470;
				continue;
			case 5u:
				goto IL_00d2;
			case 0u:
				throw new TacException(_003CModule_003E.smethod_5<string>(-384431771));
			default:
				goto IL_00eb;
			}
			int num6;
			if (flag)
			{
				num2 = -1426272875;
				num6 = -1426272875;
			}
			else
			{
				num2 = -431625047;
				num6 = -431625047;
			}
			continue;
			IL_0034:
			int num7;
			if (!bytes.Any((byte b) =>
			{
				if (b <= 126)
				{
					goto IL_0056;
				}
				goto IL_00b9;
				IL_0056:
				int num14 = -531878337;
				goto IL_008c;
				IL_008c:
				bool result = default;
				while (true)
				{
					uint num15;
					switch ((num15 = (uint)(num14 ^ -1825702585)) % 7)
					{
					case 6u:
					{
						int num20;
						int num21;
						if (b >= 32)
						{
							num20 = -884561904;
							num21 = -884561904;
						}
						else
						{
							num20 = -17387905;
							num21 = -17387905;
						}
						num14 = num20 ^ (int)(num15 * 2019299598);
						continue;
					}
					case 3u:
					{
						int num18;
						int num19;
						if (b == 13)
						{
							num18 = 2080832201;
							num19 = 2080832201;
						}
						else
						{
							num18 = 929667707;
							num19 = 929667707;
						}
						num14 = num18 ^ (int)(num15 * 2098275537);
						continue;
					}
					case 2u:
						break;
					case 1u:
						result = false;
						num14 = -2050206103;
						continue;
					case 0u:
					{
						int num16;
						int num17;
						if ((uint)(b - 9) <= 1u)
						{
							num16 = 1090600544;
							num17 = 1090600544;
						}
						else
						{
							num16 = 2092496990;
							num17 = 2092496990;
						}
						num14 = num16 ^ (int)(num15 * 569099500);
						continue;
					}
					case 4u:
						goto IL_00b9;
					default:
						return result;
					}
					break;
				}
				goto IL_0056;
				IL_00b9:
				result = true;
				num14 = -2050206103;
				goto IL_008c;
			}))
			{
				num2 = -476871922;
				num7 = -476871922;
			}
			else
			{
				num2 = -1426272875;
				num7 = -1426272875;
			}
			continue;
			end_IL_00a0:
			break;
		}
		goto IL_002d;
		IL_00eb:
		string text = Encoding.ASCII.GetString(bytes);
		if (!text.Contains(_003CModule_003E.smethod_3<string>(1504261608), StringComparison.Ordinal))
		{
			throw new TacException(_003CModule_003E.smethod_6<string>(1436008955));
		}
		IEnumerator<string> enumerator = Lines(text).GetEnumerator();
		try
		{
			string current = default;
			while (true)
			{
				int num8;
				int num9;
				if (enumerator.MoveNext())
				{
					num8 = -1803843935;
					num9 = -1803843935;
				}
				else
				{
					num8 = -512409737;
					num9 = -512409737;
				}
				while (true)
				{
					uint num3;
					switch ((num3 = (uint)(num8 ^ -543156483)) % 6)
					{
					case 3u:
					{
						int num11;
						int num12;
						if (Decode(current.Substring(7).TrimEnd()) == null)
						{
							num11 = -334622432;
							num12 = -334622432;
						}
						else
						{
							num11 = -43184424;
							num12 = -43184424;
						}
						num8 = num11 ^ ((int)num3 * -234152656);
						continue;
					}
					case 2u:
					{
						current = enumerator.Current;
						int num10;
						if (current.StartsWith(_003CModule_003E.smethod_4<string>(-260912187), StringComparison.Ordinal))
						{
							num8 = -372513772;
							num10 = -372513772;
						}
						else
						{
							num8 = -576061848;
							num10 = -576061848;
						}
						continue;
					}
					case 0u:
						num8 = -1803843935;
						continue;
					default:
						return;
					case 5u:
						break;
					case 1u:
						throw new TacException(_003CModule_003E.smethod_6<string>(1978536349));
					case 4u:
						return;
					}
					break;
				}
			}
		}
		finally
		{
			if (enumerator != null)
			{
				while (true)
				{
					IL_0233:
					int num13 = -391744050;
					while (true)
					{
						uint num3;
						switch ((num3 = (uint)(num13 ^ -543156483)) % 3)
						{
						case 1u:
							goto IL_0201;
						default:
							goto end_IL_0215;
						case 0u:
							break;
						case 2u:
							goto end_IL_0215;
						}
						goto IL_0233;
						IL_0201:
						enumerator.Dispose();
						num13 = (int)(num3 * 1384151745) ^ -1135896758;
						continue;
						end_IL_0215:
						break;
					}
					break;
				}
			}
		}
		IL_00d2:
		flag = true;
		num2 = -601398470;
		goto IL_00a0;
	}

	public static Dictionary<string, string> Caps(string text)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>(StringComparer.Ordinal);
		bool flag = false;
		IEnumerator<string> enumerator = Lines(text).GetEnumerator();
		try
		{
			int num6 = default;
			string text2 = default;
			string current = default;
			while (true)
			{
				IL_01f3:
				int num;
				int num2;
				if (enumerator.MoveNext())
				{
					num = -1397602811;
					num2 = -1397602811;
				}
				else
				{
					num = -1962981740;
					num2 = -1962981740;
				}
				while (true)
				{
					uint num3;
					switch ((num3 = (uint)(num ^ -1479700337)) % 12)
					{
					case 11u:
						num6 = text2.IndexOf('=');
						num = ((int)num3 * -490589715) ^ -1652122730;
						continue;
					case 10u:
						current = enumerator.Current;
						num = -1962535981;
						continue;
					case 9u:
					{
						int num7;
						if (!current.StartsWith(_003CModule_003E.smethod_5<string>(-1503062519), StringComparison.Ordinal))
						{
							num = -894180476;
							num7 = -894180476;
						}
						else
						{
							num = -2025312355;
							num7 = -2025312355;
						}
						continue;
					}
					case 8u:
					{
						int num11;
						int num12;
						if (!current.StartsWith('['))
						{
							num11 = -456993590;
							num12 = -456993590;
						}
						else
						{
							num11 = -601466054;
							num12 = -601466054;
						}
						num = num11 ^ (int)(num3 * 2049682488);
						continue;
					}
					case 6u:
					{
						int num8;
						int num9;
						if (FrameRateCaps.Contains(text2.Substring(0, num6), StringComparer.Ordinal))
						{
							num8 = -388232147;
							num9 = -388232147;
						}
						else
						{
							num8 = -1677902274;
							num9 = -1677902274;
						}
						num = num8 ^ ((int)num3 * -255521827);
						continue;
					}
					case 5u:
					{
						int num10;
						if (flag)
						{
							num = -1322250670;
							num10 = -1322250670;
						}
						else
						{
							num = -894180476;
							num10 = -894180476;
						}
						continue;
					}
					case 4u:
						dictionary[text2.Substring(0, num6)] = text2.Substring(num6 + 1);
						num = ((int)num3 * -140319317) ^ 0x12B9108C;
						continue;
					case 2u:
					{
						text2 = Decode(current.Substring(7).TrimEnd());
						int num4;
						int num5;
						if (text2 != null)
						{
							num4 = 596076674;
							num5 = 596076674;
						}
						else
						{
							num4 = 865933742;
							num5 = 865933742;
						}
						num = num4 ^ (int)(num3 * 108405293);
						continue;
					}
					case 1u:
						flag = current.TrimEnd() == _003CModule_003E.smethod_6<string>(-1537835744);
						num = -894180476;
						continue;
					case 0u:
						num = -1397602811;
						continue;
					default:
						goto end_IL_01a1;
					case 7u:
						break;
					case 3u:
						goto end_IL_01a1;
					}
					goto IL_01f3;
					continue;
					end_IL_01a1:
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
					IL_0239:
					int num13 = -515110158;
					while (true)
					{
						uint num3;
						switch ((num3 = (uint)(num13 ^ -1479700337)) % 3)
						{
						case 1u:
							goto IL_0207;
						default:
							goto end_IL_021b;
						case 2u:
							break;
						case 0u:
							goto end_IL_021b;
						}
						goto IL_0239;
						IL_0207:
						enumerator.Dispose();
						num13 = (int)((num3 * 78725140) ^ 0x1DC8354F);
						continue;
						end_IL_021b:
						break;
					}
					break;
				}
			}
		}
		return dictionary;
	}

	public static string Describe(string text)
	{
		Dictionary<string, string> dictionary = Caps(text);
		while (true)
		{
			int num = -1405769218;
			while (true)
			{
				uint num2;
				int num3;
				switch ((num2 = (uint)(num ^ -292526049)) % 4)
				{
				case 1u:
				{
					int num4;
					if (dictionary.Count != 0)
					{
						num3 = -786045980;
						num4 = -786045980;
					}
					else
					{
						num3 = -343586285;
						num4 = -343586285;
					}
					goto IL_0027;
				}
				case 2u:
					break;
				case 0u:
					return _003CModule_003E.smethod_3<string>(1569999810);
				default:
				{
					IEnumerable<string> values = from c in dictionary
						where !c.Key.EndsWith(_003CModule_003E.smethod_3<string>(-1353825802), StringComparison.Ordinal)
						select QualityOf(c.Key) + _003CModule_003E.smethod_3<string>(-654881316) + c.Value;
					string text2 = _003CModule_003E.smethod_4<string>(1026779286);
					string text3 = string.Join(_003CModule_003E.smethod_5<string>(827298187), values);
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(9, 1);
					defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_5<string>(-802468601));
					defaultInterpolatedStringHandler.AppendFormatted(dictionary.Count);
					defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_5<string>(654745272));
					return text2 + text3 + defaultInterpolatedStringHandler.ToStringAndClear();
				}
				}
				break;
				IL_0027:
				num = num3 ^ ((int)num2 * -1532875972);
			}
		}
	}

	public static (string Text, int Changed) SetFrameRateCaps(string text, int fps)
	{
		if (fps >= 30)
		{
			goto IL_031d;
		}
		goto IL_06d9;
		IL_031d:
		int num = 115868197;
		goto IL_0612;
		IL_0612:
		string text4 = default;
		int num14 = default;
		List<string> list = default;
		List<string> list3 = default;
		string value = default;
		int num7 = default;
		HashSet<string> seen = default;
		string text2 = default;
		int num8 = default;
		int num3 = default;
		int num4 = default;
		int num9 = default;
		string text3 = default;
		bool flag = default;
		string separator = default;
		while (true)
		{
			uint num2;
			string text5;
			switch ((num2 = (uint)(num ^ 0x209ACED)) % 45)
			{
			case 44u:
				num = (int)((num2 * 1012371478) ^ 0x6E9B0D13);
				continue;
			case 42u:
			{
				int num17;
				int num18;
				if (!FrameRateCaps.Contains(text4, StringComparer.Ordinal))
				{
					num17 = 1389797391;
					num18 = 1389797391;
				}
				else
				{
					num17 = 1238063120;
					num18 = 1238063120;
				}
				num = num17 ^ ((int)num2 * -801147715);
				continue;
			}
			case 41u:
				text5 = _003CModule_003E.smethod_2<string>(-1013342432);
				goto IL_0068;
			case 40u:
			{
				int num23;
				int num24;
				if (num14 < 0)
				{
					num23 = -1863507205;
					num24 = -1863507205;
				}
				else
				{
					num23 = -806575796;
					num24 = -806575796;
				}
				num = num23 ^ ((int)num2 * -512421535);
				continue;
			}
			case 39u:
				break;
			case 38u:
				num14 = list.FindIndex((string l) => l.TrimEnd() == _003CModule_003E.smethod_4<string>(268663211));
				num = 911796735;
				continue;
			case 37u:
				list3.Add(_003CModule_003E.smethod_5<string>(-1123302841));
				list3.AddRange(FrameRateCaps.Select((string c) => _003CModule_003E.smethod_2<string>(1056679783) + Encode(c + _003CModule_003E.smethod_4<string>(-1246326418) + value)));
				list = list.Take(num7).Concat(list3).Concat(new string[2] { "", "" })
					.ToList();
				num = 1522156640;
				continue;
			case 36u:
				seen.Add(text4);
				text2 = _003CModule_003E.smethod_4<string>(-260912187) + Encode(text4 + _003CModule_003E.smethod_2<string>(-736479068) + value);
				num = 1512161408;
				continue;
			case 35u:
			{
				int num19;
				int num20;
				if (list[num8 - 1].Trim().Length == 0)
				{
					num19 = 726020109;
					num20 = 726020109;
				}
				else
				{
					num19 = 606091549;
					num20 = 606091549;
				}
				num = num19 ^ (int)(num2 * 1308184940);
				continue;
			}
			case 34u:
				goto IL_01da;
			case 33u:
				num3++;
				num = ((int)num2 * -1768290526) ^ 0x13299C5F;
				continue;
			case 32u:
				num8--;
				num = 524743199;
				continue;
			case 31u:
				num4++;
				num = 989721544;
				continue;
			case 30u:
			{
				int num10;
				int num11;
				if (list[num7 - 1].Length == 0)
				{
					num10 = 1815460564;
					num11 = 1815460564;
				}
				else
				{
					num10 = 1386647647;
					num11 = 1386647647;
				}
				num = num10 ^ (int)(num2 * 1533513524);
				continue;
			}
			case 28u:
				list[num4] = text2;
				num = ((int)num2 * -632867118) ^ -1294808525;
				continue;
			case 27u:
				num7--;
				num = 1728950997;
				continue;
			case 26u:
				goto IL_0294;
			case 24u:
				num8 = num9;
				num = 524743199;
				continue;
			case 23u:
				goto IL_02c3;
			case 22u:
				num = ((int)num2 * -1888737904) ^ -1107875866;
				continue;
			case 21u:
				list3.Add("");
				num = ((int)num2 * -1410541206) ^ 0x3F0D66E8;
				continue;
			case 20u:
				goto end_IL_0612;
			case 19u:
				num3 = 0;
				num = ((int)num2 * -659180303) ^ 0x55C74ABF;
				continue;
			case 18u:
			{
				int num21;
				int num22;
				if (fps > 240)
				{
					num21 = 2093086033;
					num22 = 2093086033;
				}
				else
				{
					num21 = 1513605380;
					num22 = 1513605380;
				}
				num = num21 ^ (int)(num2 * 104623916);
				continue;
			}
			case 17u:
				num9 = num14 + 1;
				num = 461213323;
				continue;
			case 16u:
				num9++;
				num = 715337862;
				continue;
			case 15u:
			{
				int num15;
				int num16;
				if (text3 != null)
				{
					num15 = -1804005712;
					num16 = -1804005712;
				}
				else
				{
					num15 = -1332549021;
					num16 = -1332549021;
				}
				num = num15 ^ (int)(num2 * 635694320);
				continue;
			}
			case 14u:
				seen = new HashSet<string>(StringComparer.Ordinal);
				num4 = num14 + 1;
				num = 1184377960;
				continue;
			case 13u:
				if (!text.Contains(_003CModule_003E.smethod_2<string>(1938155382), StringComparison.Ordinal))
				{
					num = 1096156270;
					continue;
				}
				text5 = _003CModule_003E.smethod_4<string>(714686020);
				goto IL_0068;
			case 12u:
				goto IL_03fe;
			case 11u:
				goto IL_0420;
			case 10u:
			{
				int num12;
				int num13;
				if (list[num9].StartsWith('['))
				{
					num12 = -1967383686;
					num13 = -1967383686;
				}
				else
				{
					num12 = -902802810;
					num13 = -902802810;
				}
				num = num12 ^ (int)(num2 * 300727517);
				continue;
			}
			case 9u:
				num = (int)((num2 * 729837101) ^ 0x16B14EA9);
				continue;
			case 8u:
				goto IL_049f;
			case 7u:
				list = (from l in text.Split('\n')
					select l.TrimEnd('\r')).ToList();
				value = fps.ToString(CultureInfo.InvariantCulture);
				num = 1388335351;
				continue;
			case 6u:
				text4 = text3.Substring(0, text3.IndexOf('='));
				num = ((int)num2 * -213985836) ^ -778267867;
				continue;
			case 5u:
				flag = false;
				num = 1471808686;
				continue;
			case 4u:
				text3 = Decode(list[num4].Substring(7).TrimEnd());
				num = ((int)num2 * -393583685) ^ 0x7743017D;
				continue;
			case 3u:
				num7 = list.Count;
				num = ((int)num2 * -2076672835) ^ 0x37BADDD0;
				continue;
			case 1u:
			{
				List<string> list2 = (from c in FrameRateCaps
					where !seen.Contains(c)
					select _003CModule_003E.smethod_2<string>(1056679783) + Encode(c + _003CModule_003E.smethod_5<string>(1837736414) + value)).ToList();
				list.InsertRange(num8, list2);
				num3 += list2.Count;
				num = ((int)num2 * -1892320441) ^ -1111966129;
				continue;
			}
			case 0u:
			{
				int num5;
				int num6;
				if (!(list[num4] != text2))
				{
					num5 = 1380971013;
					num6 = 1380971013;
				}
				else
				{
					num5 = 2142494375;
					num6 = 2142494375;
				}
				num = num5 ^ (int)(num2 * 796442862);
				continue;
			}
			case 29u:
				goto IL_06d9;
			default:
				return (Text: string.Join(separator, list), Changed: num3);
			case 43u:
				throw new TacException(_003CModule_003E.smethod_6<string>(1154689290));
			case 25u:
				{
					return (Text: string.Join(separator, list), Changed: FrameRateCaps.Length);
				}
				IL_0068:
				separator = text5;
				num = 1854011712;
				continue;
			}
			int num25;
			if (num8 > num14 + 1)
			{
				num = 640270461;
				num25 = 640270461;
			}
			else
			{
				num = 1278698973;
				num25 = 1278698973;
			}
			continue;
			IL_049f:
			int num26;
			if (num9 < list.Count)
			{
				num = 401532435;
				num26 = 401532435;
			}
			else
			{
				num = 1230659132;
				num26 = 1230659132;
			}
			continue;
			IL_02c3:
			list3 = new List<string>();
			int num27;
			if (num7 > 0)
			{
				num = 1943361345;
				num27 = 1943361345;
			}
			else
			{
				num = 1651009488;
				num27 = 1651009488;
			}
			continue;
			IL_01da:
			int num28;
			if (!flag)
			{
				num = 919643947;
				num28 = 919643947;
			}
			else
			{
				num = 1050615565;
				num28 = 1050615565;
			}
			continue;
			IL_0420:
			int num29;
			if (list[num4].StartsWith(_003CModule_003E.smethod_6<string>(-975196414), StringComparison.Ordinal))
			{
				num = 2037483354;
				num29 = 2037483354;
			}
			else
			{
				num = 1320255315;
				num29 = 1320255315;
			}
			continue;
			IL_03fe:
			int num30;
			if (num4 >= num8)
			{
				num = 551524958;
				num30 = 551524958;
			}
			else
			{
				num = 1658573882;
				num30 = 1658573882;
			}
			continue;
			IL_0294:
			int num31;
			if (num7 > 0)
			{
				num = 1167251201;
				num31 = 1167251201;
			}
			else
			{
				num = 2003267503;
				num31 = 2003267503;
			}
			continue;
			end_IL_0612:
			break;
		}
		goto IL_031d;
		IL_06d9:
		flag = true;
		num = 1471808686;
		goto IL_0612;
	}

	public static (string Text, int Removed) RemoveFrameRateCaps(string text)
	{
		string text2;
		if (text.Contains(_003CModule_003E.smethod_5<string>(1745844972), StringComparison.Ordinal))
		{
			text2 = _003CModule_003E.smethod_4<string>(714686020);
			goto IL_0029;
		}
		goto IL_007f;
		IL_007f:
		int num = 464434526;
		goto IL_0059;
		IL_0029:
		string separator = text2;
		num = 139512118;
		goto IL_0059;
		IL_0059:
		int num3 = default;
		bool flag = default;
		List<string> list = default;
		while (true)
		{
			uint num2;
			switch ((num2 = (uint)(num ^ 0x676CE58C)) % 5)
			{
			case 3u:
				break;
			case 2u:
				num3 = 0;
				flag = false;
				num = (int)((num2 * 1473912896) ^ 0x7589035C);
				continue;
			case 1u:
				list = new List<string>();
				num = ((int)num2 * -1471991033) ^ -335841572;
				continue;
			case 4u:
				goto IL_007f;
			default:
				goto IL_0086;
			}
			break;
		}
		text2 = _003CModule_003E.smethod_3<string>(1234436951);
		goto IL_0029;
		IL_0086:
		IEnumerator<string> enumerator = Lines(text).GetEnumerator();
		try
		{
			string current = default;
			string text3 = default;
			while (true)
			{
				IL_0285:
				int num4;
				int num5;
				if (!enumerator.MoveNext())
				{
					num4 = 879862100;
					num5 = 879862100;
				}
				else
				{
					num4 = 1026399137;
					num5 = 1026399137;
				}
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num4 ^ 0x676CE58C)) % 14)
					{
					case 13u:
						current = enumerator.Current;
						num4 = 492522761;
						continue;
					case 12u:
					{
						int num11;
						if (flag)
						{
							num4 = 754591992;
							num11 = 754591992;
						}
						else
						{
							num4 = 1628644784;
							num11 = 1628644784;
						}
						continue;
					}
					case 11u:
					{
						int num12;
						int num13;
						if (FrameRateCaps.Contains(text3.Substring(0, text3.IndexOf('=')), StringComparer.Ordinal))
						{
							num12 = -2132125913;
							num13 = -2132125913;
						}
						else
						{
							num12 = -527700862;
							num13 = -527700862;
						}
						num4 = num12 ^ ((int)num2 * -733502246);
						continue;
					}
					case 10u:
						list.Add(current);
						num4 = 1503884829;
						continue;
					case 9u:
						num3++;
						num4 = (int)(num2 * 1122389569) ^ -2046047485;
						continue;
					case 8u:
						num4 = ((int)num2 * -1440812598) ^ 0x70A12FB4;
						continue;
					case 7u:
						num4 = 1026399137;
						continue;
					case 4u:
						num4 = ((int)num2 * -1650778962) ^ 0x33EEC669;
						continue;
					case 3u:
					{
						text3 = Decode(current.Substring(7).TrimEnd());
						int num9;
						int num10;
						if (text3 != null)
						{
							num9 = 1519498719;
							num10 = 1519498719;
						}
						else
						{
							num9 = 956476094;
							num10 = 956476094;
						}
						num4 = num9 ^ ((int)num2 * -1703563506);
						continue;
					}
					case 2u:
					{
						int num8;
						if (current.StartsWith(_003CModule_003E.smethod_3<string>(2005134304), StringComparison.Ordinal))
						{
							num4 = 691172749;
							num8 = 691172749;
						}
						else
						{
							num4 = 1628644784;
							num8 = 1628644784;
						}
						continue;
					}
					case 1u:
					{
						int num6;
						int num7;
						if (current.StartsWith('['))
						{
							num6 = -1013947327;
							num7 = -1013947327;
						}
						else
						{
							num6 = -1579916635;
							num7 = -1579916635;
						}
						num4 = num6 ^ (int)(num2 * 811265483);
						continue;
					}
					case 0u:
						flag = current.TrimEnd() == _003CModule_003E.smethod_2<string>(1329287273);
						num4 = 620253014;
						continue;
					default:
						goto end_IL_022b;
					case 5u:
						break;
					case 6u:
						goto end_IL_022b;
					}
					goto IL_0285;
					continue;
					end_IL_022b:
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
					IL_02ce:
					int num14 = 228569187;
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)(num14 ^ 0x676CE58C)) % 3)
						{
						case 1u:
							goto IL_029b;
						default:
							goto end_IL_02b0;
						case 2u:
							break;
						case 0u:
							goto end_IL_02b0;
						}
						goto IL_02ce;
						IL_029b:
						enumerator.Dispose();
						num14 = ((int)num2 * -279877431) ^ 0x243F5615;
						continue;
						end_IL_02b0:
						break;
					}
					break;
				}
			}
		}
		if (num3 != 0)
		{
			uint num2 = 822718246u;
			return (Text: string.Join(separator, list), Removed: num3);
		}
		return (Text: text, Removed: 0);
	}

	private static IEnumerable<string> Lines(string text)
	{
		return from l in text.Split('\n')
			select l.TrimEnd('\r');
	}
}
