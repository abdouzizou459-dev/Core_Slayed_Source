using System;
using System.Buffers.Binary;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;

namespace PanelLoop.Core.Tac;

public sealed class DynamicVhd : IDisposable
{
	private const int SectorSize = 512;

	private readonly FileStream _stream;

	private readonly uint[] _bat;

	private readonly uint _bitmapSize;

	public long CurrentSize { get; }

	public uint BlockSize { get; }

	public DynamicVhd(string path, bool writable = false)
	{
		int num5 = default;
		byte[] array3 = default;
		byte[] array = default;
		int num3 = default;
		long offset2 = default;
		byte[] array2 = default;
		long offset = default;
		while (true)
		{
			int num = 622194658;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x3A7280C8)) % 15)
				{
				case 14u:
					_bat[num5] = BinaryPrimitives.ReadUInt32BigEndian(array3.AsSpan(num5 * 4));
					num5++;
					num = 1759375441;
					continue;
				case 13u:
				{
					int num7;
					if (!(Encoding.ASCII.GetString(array, 0, 8) != _003CModule_003E.smethod_2<string>(765522376)))
					{
						num = 1851134376;
						num7 = 1851134376;
					}
					else
					{
						num = 156967087;
						num7 = 156967087;
					}
					continue;
				}
				case 12u:
				{
					int num6;
					if (num5 < num3)
					{
						num = 1715440544;
						num6 = 1715440544;
					}
					else
					{
						num = 2055340976;
						num6 = 2055340976;
					}
					continue;
				}
				case 9u:
					array = Read(offset2, 1024);
					num = (int)((num2 * 1121486266) ^ 0x7791C1E8);
					continue;
				case 7u:
					CurrentSize = BinaryPrimitives.ReadInt64BigEndian(array2.AsSpan(48));
					num = 1790095282;
					continue;
				case 6u:
					offset2 = BinaryPrimitives.ReadInt64BigEndian(array2.AsSpan(16));
					num = (int)(num2 * 1581324970) ^ -410634791;
					continue;
				case 5u:
					array3 = Read(offset, num3 * 4);
					_bat = new uint[num3];
					num5 = 0;
					num = ((int)num2 * -1222670260) ^ 0x388A4351;
					continue;
				case 4u:
					num = ((int)num2 * -2101925934) ^ -1915658493;
					continue;
				case 3u:
				{
					uint num8 = (BlockSize / 512 + 7) / 8;
					_bitmapSize = (num8 + 512 - 1) / 512 * 512;
					num = ((int)num2 * -235514643) ^ 0x79DE972B;
					continue;
				}
				case 2u:
				{
					_stream = new FileStream(path, FileMode.Open, (!writable) ? FileAccess.Read : FileAccess.ReadWrite, writable ? FileShare.Read : (FileShare.ReadWrite | FileShare.Delete));
					array2 = Read(0L, 512);
					int num4;
					if (Encoding.ASCII.GetString(array2, 0, 8) != _003CModule_003E.smethod_5<string>(-2092200669))
					{
						num = 1631365088;
						num4 = 1631365088;
					}
					else
					{
						num = 275832177;
						num4 = 275832177;
					}
					continue;
				}
				case 1u:
					offset = BinaryPrimitives.ReadInt64BigEndian(array.AsSpan(16));
					num3 = BinaryPrimitives.ReadInt32BigEndian(array.AsSpan(28));
					BlockSize = BinaryPrimitives.ReadUInt32BigEndian(array.AsSpan(32));
					num = 526968349;
					continue;
				default:
					return;
				case 11u:
					break;
				case 8u:
					throw new TacException(_003CModule_003E.smethod_5<string>(1923108940));
				case 10u:
					throw new TacException(_003CModule_003E.smethod_3<string>(-1341845082));
				case 0u:
					return;
				}
				break;
			}
		}
	}

	private byte[] Read(long offset, int size)
	{
		byte[] array = new byte[size];
		int num4 = default;
		int num3 = default;
		while (true)
		{
			int num = -844217237;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -613324457)) % 8)
				{
				case 7u:
					num4 += num3;
					num = -782302206;
					continue;
				case 6u:
				{
					int num6;
					int num7;
					if (num3 > 0)
					{
						num6 = 1205178104;
						num7 = 1205178104;
					}
					else
					{
						num6 = 563632702;
						num7 = 563632702;
					}
					num = num6 ^ ((int)num2 * -1669497752);
					continue;
				}
				case 5u:
				{
					int num5;
					if (num4 >= size)
					{
						num = -1108783796;
						num5 = -1108783796;
					}
					else
					{
						num = -1520607577;
						num5 = -1520607577;
					}
					continue;
				}
				case 4u:
					_stream.Position = offset;
					num4 = 0;
					num = ((int)num2 * -160808603) ^ -1036119890;
					continue;
				case 0u:
					num3 = _stream.Read(array, num4, size - num4);
					num = -263055815;
					continue;
				case 2u:
					break;
				case 1u:
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(20, 1);
					defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_5<string>(-1805660220));
					defaultInterpolatedStringHandler.AppendFormatted(offset, _003CModule_003E.smethod_4<string>(2143692331));
					throw new TacException(defaultInterpolatedStringHandler.ToStringAndClear());
				}
				default:
					return array;
				}
				break;
			}
		}
	}

	public long? GuestToRaw(long guestOffset)
	{
		long num = guestOffset / BlockSize;
		long num5 = default;
		uint num4 = default;
		long? result = default;
		while (true)
		{
			int num2 = 544484081;
			while (true)
			{
				uint num3;
				switch ((num3 = (uint)(num2 ^ 0x5E828203)) % 9)
				{
				case 8u:
				{
					num5 = guestOffset % BlockSize;
					int num8;
					int num9;
					if (num < _bat.Length)
					{
						num8 = 1169609455;
						num9 = 1169609455;
					}
					else
					{
						num8 = 10081902;
						num9 = 10081902;
					}
					num2 = num8 ^ (int)(num3 * 1992520836);
					continue;
				}
				case 7u:
				{
					int num6;
					int num7;
					if (num4 != uint.MaxValue)
					{
						num6 = -181561641;
						num7 = -181561641;
					}
					else
					{
						num6 = -870178391;
						num7 = -870178391;
					}
					num2 = num6 ^ ((int)num3 * -919369812);
					continue;
				}
				case 5u:
					result = null;
					num2 = ((int)num3 * -875470638) ^ -549416692;
					continue;
				case 4u:
					result = null;
					num2 = ((int)num3 * -578612125) ^ -1845220980;
					continue;
				case 3u:
					num4 = _bat[num];
					num2 = 900552804;
					continue;
				case 6u:
					break;
				case 0u:
					return result;
				default:
					return (long)num4 * 512L + _bitmapSize + num5;
				case 2u:
					return result;
				}
				break;
			}
		}
	}

	public byte[] ReadGuest(long offset, int size)
	{
		if (offset >= 0L)
		{
			long num10 = default;
			int num9 = default;
			long num11 = default;
			long? num3 = default;
			int num8 = default;
			byte[] array = default;
			while (true)
			{
				int num = 1795224021;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ 0x438B3A96)) % 15)
					{
					case 14u:
					{
						int num6;
						int num7;
						if (size < 0)
						{
							num6 = 448159833;
							num7 = 448159833;
						}
						else
						{
							num6 = 291179105;
							num7 = 291179105;
						}
						num = num6 ^ (int)(num2 * 1611693388);
						continue;
					}
					case 13u:
						num10 = offset + num9;
						num11 = num10 % BlockSize;
						num = 1984427308;
						continue;
					case 11u:
						Array.Copy(Read(num3.Value, num8), 0, array, num9, num8);
						num = ((int)num2 * -515410844) ^ -1322745464;
						continue;
					case 10u:
					{
						int num12;
						int num13;
						if (offset + size > CurrentSize)
						{
							num12 = 933640213;
							num13 = 933640213;
						}
						else
						{
							num12 = 1071081284;
							num13 = 1071081284;
						}
						num = num12 ^ (int)(num2 * 1783661496);
						continue;
					}
					case 9u:
						array = new byte[size];
						num = 1748963738;
						continue;
					case 8u:
						num9 = 0;
						num = ((int)num2 * -136899851) ^ 0x1506A4F6;
						continue;
					case 7u:
						num = (int)(num2 * 1286113089) ^ -1572619704;
						continue;
					case 6u:
						num3 = GuestToRaw(num10);
						num = ((int)num2 * -541508882) ^ -462583174;
						continue;
					case 5u:
						num8 = (int)Math.Min(size - num9, BlockSize - num11);
						num = ((int)num2 * -1442985194) ^ 0x3C32D071;
						continue;
					case 4u:
						num9 += num8;
						num = 27714900;
						continue;
					case 3u:
						break;
					case 1u:
					{
						int num4;
						int num5;
						if (!num3.HasValue)
						{
							num4 = -39862622;
							num5 = -39862622;
						}
						else
						{
							num4 = -1180820006;
							num5 = -1180820006;
						}
						num = num4 ^ (int)(num2 * 1380096011);
						continue;
					}
					case 0u:
						goto end_IL_017c;
					case 12u:
						goto end_IL_01cb;
					default:
						return array;
					}
					int num14;
					if (num9 < size)
					{
						num = 116749999;
						num14 = 116749999;
					}
					else
					{
						num = 153700527;
						num14 = 153700527;
					}
					continue;
					end_IL_017c:
					break;
				}
				continue;
				end_IL_01cb:
				break;
			}
		}
		throw new TacException(_003CModule_003E.smethod_3<string>(1339380363));
	}

	public void WriteGuest(long offset, byte[] data)
	{
		if (_stream.CanWrite)
		{
			goto IL_000d;
		}
		goto IL_008c;
		IL_000d:
		long? num = GuestToRaw(offset) ?? throw new TacException(_003CModule_003E.smethod_3<string>(969984071));
		int num2;
		int num3;
		if (offset / BlockSize != (offset + data.Length - 1L) / BlockSize)
		{
			num2 = 1732656978;
			num3 = 1732656978;
		}
		else
		{
			num2 = 1669972471;
			num3 = 1669972471;
		}
		goto IL_0069;
		IL_0069:
		switch ((uint)(num2 ^ 0x6C8A9CD2) % 5u)
		{
		case 2u:
			break;
		case 0u:
			goto IL_008c;
		case 1u:
			throw new TacException(_003CModule_003E.smethod_4<string>(-1856406295));
		case 4u:
			throw new TacException(_003CModule_003E.smethod_4<string>(-1892653317));
		default:
			_stream.Position = num.Value;
			_stream.Write(data, 0, data.Length);
			_stream.Flush(flushToDisk: true);
			return;
		}
		goto IL_000d;
		IL_008c:
		num2 = 2079696521;
		goto IL_0069;
	}

	public void Dispose()
	{
		_stream.Dispose();
	}
}
