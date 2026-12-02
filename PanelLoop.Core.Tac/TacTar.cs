using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace PanelLoop.Core.Tac;

public static class TacTar
{
	private const int Block = 512;

	private const int DirPerm = 511;

	private const int FilePerm = 438;

	private const long MaxSize = 8589934591L;

	public static void WriteFolder(string folder, System.IO.Stream output)
	{
		folder = Path.GetFullPath(folder).TrimEnd(Path.DirectorySeparatorChar);
		string directoryName = Path.GetDirectoryName(folder);
		WriteDir(output, folder, directoryName);
		byte[] array = new byte[1048576];
		IEnumerator<string> enumerator = Directory.EnumerateDirectories(folder, _003CModule_003E.smethod_2<string>(743039974), SearchOption.AllDirectories).Order(StringComparer.Ordinal).GetEnumerator();
		try
		{
			string current = default;
			while (true)
			{
				IL_00ba:
				int num;
				int num2;
				if (enumerator.MoveNext())
				{
					num = -1946252092;
					num2 = -1946252092;
				}
				else
				{
					num = -1977839413;
					num2 = -1977839413;
				}
				while (true)
				{
					uint num3;
					switch ((num3 = (uint)(num ^ -410110874)) % 5)
					{
					case 4u:
						num = -1946252092;
						continue;
					case 3u:
						WriteDir(output, current, directoryName);
						num = ((int)num3 * -708915915) ^ -50906256;
						continue;
					case 1u:
						current = enumerator.Current;
						num = -752588735;
						continue;
					default:
						goto end_IL_0088;
					case 0u:
						break;
					case 2u:
						goto end_IL_0088;
					}
					goto IL_00ba;
					continue;
					end_IL_0088:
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
					IL_00fd:
					int num4 = -1925215113;
					while (true)
					{
						uint num3;
						switch ((num3 = (uint)(num4 ^ -410110874)) % 3)
						{
						case 1u:
							goto IL_00cb;
						default:
							goto end_IL_00df;
						case 2u:
							break;
						case 0u:
							goto end_IL_00df;
						}
						goto IL_00fd;
						IL_00cb:
						enumerator.Dispose();
						num4 = (int)((num3 * 293456824) ^ 0x2119341E);
						continue;
						end_IL_00df:
						break;
					}
					break;
				}
			}
		}
		enumerator = Directory.EnumerateFiles(folder, _003CModule_003E.smethod_2<string>(743039974), SearchOption.AllDirectories).Order(StringComparer.Ordinal).GetEnumerator();
		try
		{
			FileInfo fileInfo = default;
			int num9 = default;
			while (true)
			{
				uint num3;
				if (enumerator.MoveNext())
				{
					string current2;
					while (true)
					{
						current2 = enumerator.Current;
						int num5 = -1016064687;
						while (true)
						{
							switch ((num3 = (uint)(num5 ^ -410110874)) % 5)
							{
							case 3u:
								fileInfo = new FileInfo(current2);
								num5 = (int)((num3 * 724460795) ^ 0x39E316A8);
								continue;
							case 2u:
								num5 = -630386619;
								continue;
							case 0u:
								WriteHeader(output, Name(directoryName, current2), '0', fileInfo.Length, fileInfo.LastWriteTimeUtc);
								num5 = (int)((num3 * 1805097786) ^ 0x6C4644EC);
								continue;
							case 4u:
								break;
							default:
								goto end_IL_019e;
							}
							break;
						}
						continue;
						end_IL_019e:
						break;
					}
					FileStream fileStream = new FileStream(current2, FileMode.Open, FileAccess.Read, FileShare.Read, 1048576);
					try
					{
						long num6 = fileInfo.Length;
						while (true)
						{
							IL_02ba:
							int num7 = -244181791;
							while (true)
							{
								switch ((num3 = (uint)(num7 ^ -410110874)) % 9)
								{
								case 7u:
								{
									int num10;
									int num11;
									if ((num9 = fileStream.Read(array, 0, (int)Math.Min(array.Length, num6))) > 0)
									{
										num10 = -237516504;
										num11 = -237516504;
									}
									else
									{
										num10 = -1062812241;
										num11 = -1062812241;
									}
									num7 = num10 ^ ((int)num3 * -1384307130);
									continue;
								}
								case 6u:
									num7 = ((int)num3 * -811510201) ^ 0x1D17671A;
									continue;
								case 5u:
									num6 -= num9;
									num7 = (int)(num3 * 807393079) ^ -2100188179;
									continue;
								case 4u:
								{
									int num12;
									if (num6 <= 0L)
									{
										num7 = -1850258471;
										num12 = -1850258471;
									}
									else
									{
										num7 = -50782865;
										num12 = -50782865;
									}
									continue;
								}
								case 2u:
									output.Write(array, 0, num9);
									num7 = -322229300;
									continue;
								case 1u:
								{
									int num8;
									if (num6 != 0L)
									{
										num7 = -596115773;
										num8 = -596115773;
									}
									else
									{
										num7 = -1408923761;
										num8 = -1408923761;
									}
									continue;
								}
								default:
									goto end_IL_0283;
								case 0u:
									break;
								case 3u:
									throw new IOException(current2 + _003CModule_003E.smethod_6<string>(-1928038984));
								case 8u:
									goto end_IL_0283;
								}
								goto IL_02ba;
								continue;
								end_IL_0283:
								break;
							}
							break;
						}
					}
					finally
					{
						if (fileStream != null)
						{
							while (true)
							{
								IL_0313:
								int num13 = -626615527;
								while (true)
								{
									switch ((num3 = (uint)(num13 ^ -410110874)) % 3)
									{
									case 1u:
										goto IL_02e0;
									default:
										goto end_IL_02f5;
									case 2u:
										break;
									case 0u:
										goto end_IL_02f5;
									}
									goto IL_0313;
									IL_02e0:
									((IDisposable)fileStream).Dispose();
									num13 = ((int)num3 * -75963425) ^ -1799502811;
									continue;
									end_IL_02f5:
									break;
								}
								break;
							}
						}
					}
					Pad(output, fileInfo.Length);
					goto IL_0328;
				}
				int num14 = -600226282;
				goto IL_032d;
				IL_0328:
				num14 = -1521117024;
				goto IL_032d;
				IL_032d:
				switch ((num3 = (uint)(num14 ^ -410110874)) % 3)
				{
				case 2u:
					break;
				default:
					goto end_IL_0352;
				case 1u:
					continue;
				case 0u:
					goto end_IL_0352;
				}
				goto IL_0328;
				continue;
				end_IL_0352:
				break;
			}
		}
		finally
		{
			if (enumerator != null)
			{
				while (true)
				{
					IL_0398:
					int num15 = -373684348;
					while (true)
					{
						uint num3;
						switch ((num3 = (uint)(num15 ^ -410110874)) % 3)
						{
						case 1u:
							goto IL_0366;
						default:
							goto end_IL_037a;
						case 0u:
							break;
						case 2u:
							goto end_IL_037a;
						}
						goto IL_0398;
						IL_0366:
						enumerator.Dispose();
						num15 = (int)(num3 * 514027103) ^ -1696171615;
						continue;
						end_IL_037a:
						break;
					}
					break;
				}
			}
		}
		output.Write(new byte[1024]);
		while (true)
		{
			int num16 = -183412673;
			while (true)
			{
				uint num3;
				switch ((num3 = (uint)(num16 ^ -410110874)) % 3)
				{
				case 2u:
					goto IL_03b7;
				default:
					return;
				case 0u:
					break;
				case 1u:
					return;
				}
				break;
				IL_03b7:
				output.Flush();
				num16 = (int)(num3 * 1380788820) ^ -1755784833;
			}
		}
	}

	private static void WriteDir(System.IO.Stream output, string dir, string root)
	{
		WriteHeader(output, Name(root, dir) + _003CModule_003E.smethod_6<string>(-787102290), '5', 0L, Directory.GetLastWriteTimeUtc(dir));
	}

	private static string Name(string root, string path)
	{
		return Path.GetRelativePath(root, path).Replace('\\', '/');
	}

	private static void WriteHeader(System.IO.Stream output, string name, char type, long size, DateTime mtimeUtc)
	{
		if (size > 8589934591L)
		{
			goto IL_0122;
		}
		goto IL_02d3;
		IL_0122:
		int num = 179783536;
		goto IL_0268;
		IL_0268:
		byte[] name2 = default;
		byte[] bytes = default;
		int num6 = default;
		byte[] prefix = default;
		byte[] array = default;
		int num3 = default;
		while (true)
		{
			uint num2;
			switch ((num2 = (uint)(num ^ 0x10EF8C07)) % 22)
			{
			case 21u:
				name2 = bytes[(num6 + 1)..];
				num = ((int)num2 * -1729022630) ^ -990717422;
				continue;
			case 20u:
				break;
			case 19u:
			{
				prefix = Array.Empty<byte>();
				int num9;
				int num10;
				if (bytes.Length > 100)
				{
					num9 = 550680691;
					num10 = 550680691;
				}
				else
				{
					num9 = 1476376904;
					num10 = 1476376904;
				}
				num = num9 ^ ((int)num2 * -1526581895);
				continue;
			}
			case 17u:
				name2 = bytes[..100];
				num = (int)((num2 * 1567896665) ^ 0xADA4B80);
				continue;
			case 16u:
				WriteRaw(output, name2, prefix, type, size, mtimeUtc);
				num = 70744870;
				continue;
			case 15u:
				goto IL_00cd;
			case 14u:
				WriteRaw(output, Encoding.ASCII.GetBytes(_003CModule_003E.smethod_6<string>(-883208068)), Array.Empty<byte>(), 'L', array.Length, DateTime.UnixEpoch);
				num = 1087571980;
				continue;
			case 12u:
				goto end_IL_0268;
			case 10u:
				num6 = num3;
				num = (int)(num2 * 487070532) ^ -1252790582;
				continue;
			case 9u:
				num6 = -1;
				num3 = bytes.Length - 2;
				num = (int)(num2 * 834165274) ^ -1653923423;
				continue;
			case 8u:
				goto IL_015e;
			case 7u:
				num = (int)((num2 * 447926514) ^ 0x1736D978);
				continue;
			case 6u:
			{
				int num7;
				int num8;
				if (bytes.Length - num3 - 1 > 100)
				{
					num7 = 1281377016;
					num8 = 1281377016;
				}
				else
				{
					num7 = 1451784461;
					num8 = 1451784461;
				}
				num = num7 ^ ((int)num2 * -16662794);
				continue;
			}
			case 5u:
				output.Write(array);
				Pad(output, array.Length);
				num = (int)((num2 * 1816158172) ^ 0x5CDCA8DE);
				continue;
			case 4u:
				prefix = bytes[..num6];
				num = ((int)num2 * -2138823677) ^ 0x5B94F358;
				continue;
			case 3u:
				num = ((int)num2 * -1848999204) ^ -1820507295;
				continue;
			case 2u:
			{
				int num4;
				int num5;
				if (num3 <= 155)
				{
					num4 = 1783048305;
					num5 = 1783048305;
				}
				else
				{
					num4 = 929812540;
					num5 = 929812540;
				}
				num = num4 ^ ((int)num2 * -1317587668);
				continue;
			}
			case 1u:
				num3--;
				num = 676057131;
				continue;
			case 0u:
				array = ((IEnumerable<byte>)bytes).Append((byte)0).ToArray();
				num = 1807839145;
				continue;
			default:
				return;
			case 18u:
				goto IL_02d3;
			case 11u:
				throw new IOException(name + _003CModule_003E.smethod_2<string>(-1428105166));
			case 13u:
				return;
			}
			int num11;
			if (bytes[num3] == 47)
			{
				num = 1285783855;
				num11 = 1285783855;
			}
			else
			{
				num = 1443388124;
				num11 = 1443388124;
			}
			continue;
			IL_015e:
			int num12;
			if (num3 > 0)
			{
				num = 1767623191;
				num12 = 1767623191;
			}
			else
			{
				num = 1533361890;
				num12 = 1533361890;
			}
			continue;
			IL_00cd:
			int num13;
			if (num6 > 0)
			{
				num = 252691609;
				num13 = 252691609;
			}
			else
			{
				num = 641696719;
				num13 = 641696719;
			}
			continue;
			end_IL_0268:
			break;
		}
		goto IL_0122;
		IL_02d3:
		bytes = Encoding.UTF8.GetBytes(name);
		name2 = bytes;
		num = 1934055954;
		goto IL_0268;
	}

	private static void WriteRaw(System.IO.Stream output, byte[] name, byte[] prefix, char type, long size, DateTime mtimeUtc)
	{
		byte[] array = new byte[512];
		int num3 = default;
		byte b = default;
		int num5 = default;
		int num4 = default;
		byte[] array2 = default;
		while (true)
		{
			int num = 1613381387;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x221206D0)) % 23)
				{
				case 22u:
					num3 += b;
					num = ((int)num2 * -655324256) ^ -494974862;
					continue;
				case 21u:
					num = (int)((num2 * 985602868) ^ 0x616403B6);
					continue;
				case 20u:
					array[154] = 0;
					array[155] = 32;
					output.Write(array);
					num = (int)(num2 * 1853245407) ^ -951498462;
					continue;
				case 19u:
					prefix.CopyTo(array, 345);
					num5 = 148;
					num = (int)(num2 * 222819758) ^ -1180660379;
					continue;
				case 18u:
					Encoding.ASCII.GetBytes(_003CModule_003E.smethod_2<string>(-118081160)).CopyTo(array, 257);
					array[263] = 48;
					num = 276685720;
					continue;
				case 17u:
					num3 = 0;
					num = ((int)num2 * -788792147) ^ -2122436679;
					continue;
				case 16u:
					num4++;
					num = ((int)num2 * -1523246468) ^ -1023345308;
					continue;
				case 15u:
					num = ((int)num2 * -720140610) ^ 0x74302FAC;
					continue;
				case 14u:
					Octal(array, 136, 12, Math.Max(0L, (long)(mtimeUtc - DateTime.UnixEpoch).TotalSeconds));
					num = ((int)num2 * -1985457077) ^ -782024324;
					continue;
				case 13u:
					array2 = array;
					num = ((int)num2 * -1790589495) ^ 0xB80C29B;
					continue;
				case 12u:
				{
					int num7;
					if (num5 < 156)
					{
						num = 187902368;
						num7 = 187902368;
					}
					else
					{
						num = 671309929;
						num7 = 671309929;
					}
					continue;
				}
				case 11u:
					Encoding.ASCII.GetBytes(Convert.ToString(num3, 8).PadLeft(6, '0')).CopyTo(array, 148);
					num = (int)(num2 * 269143535) ^ -1954729847;
					continue;
				case 10u:
				{
					int num6;
					if (num4 < array2.Length)
					{
						num = 1998035240;
						num6 = 1998035240;
					}
					else
					{
						num = 498249329;
						num6 = 498249329;
					}
					continue;
				}
				case 8u:
					name.CopyTo(array, 0);
					num = (int)(num2 * 211583339) ^ -163923280;
					continue;
				case 7u:
					array[156] = (byte)type;
					num = (int)((num2 * 1569729827) ^ 0x3DF1AA93);
					continue;
				case 6u:
					b = array2[num4];
					num = 468327987;
					continue;
				case 4u:
					Octal(array, 108, 8, 0L);
					Octal(array, 116, 8, 0L);
					Octal(array, 124, 12, size);
					num = ((int)num2 * -1649514398) ^ 0x877F5C4;
					continue;
				case 3u:
					array[264] = 48;
					num = (int)(num2 * 131566480) ^ -1646042028;
					continue;
				case 2u:
					num4 = 0;
					num = ((int)num2 * -1865021838) ^ -1048001882;
					continue;
				case 1u:
					array[num5] = 32;
					num5++;
					num = 754152978;
					continue;
				case 0u:
					Octal(array, 100, 8, (type == '5') ? 511 : 438);
					num = 403666778;
					continue;
				default:
					return;
				case 9u:
					break;
				case 5u:
					return;
				}
				break;
			}
		}
	}

	private static void Octal(byte[] h, int offset, int length, long value)
	{
		Encoding.ASCII.GetBytes(Convert.ToString(value, 8).PadLeft(length - 1, '0')).CopyTo(h, offset);
	}

	private static void Pad(System.IO.Stream output, long written)
	{
		int num = (int)(written % 512L);
		while (true)
		{
			int num2 = 1650994592;
			while (true)
			{
				uint num3;
				switch ((num3 = (uint)(num2 ^ 0x38B4B553)) % 4)
				{
				case 3u:
				{
					int num4;
					int num5;
					if (num != 0)
					{
						num4 = -1131879127;
						num5 = -1131879127;
					}
					else
					{
						num4 = -1824038626;
						num5 = -1824038626;
					}
					num2 = num4 ^ ((int)num3 * -1746018995);
					continue;
				}
				case 1u:
					output.Write(new byte[512 - num]);
					num2 = ((int)num3 * -652863783) ^ 0x4D733B6C;
					continue;
				default:
					return;
				case 0u:
					break;
				case 2u:
					return;
				}
				break;
			}
		}
	}
}
