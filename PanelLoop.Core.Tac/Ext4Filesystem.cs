using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;

namespace PanelLoop.Core.Tac;

public sealed class Ext4Filesystem
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass27_0
	{
		public string part;

		internal bool _003CTryResolve_003Eb__0((string Name, uint Inode, byte Type) e)
		{
			return e.Name == part;
		}
	}

	private const uint ExtentsFlag = 524288u;

	private const ushort ExtentMagic = 62218;

	private readonly DynamicVhd _vhd;

	private readonly long _start;

	private readonly uint _inodesPerGroup;

	private readonly ushort _inodeSize;

	private readonly int _descSize;

	private readonly uint _gdtBlock;

	public uint BlockSize { get; }

	public bool NeedsRecovery { get; }

	public Ext4Filesystem(DynamicVhd vhd, long start = 0L)
	{
		_vhd = vhd;
		_start = start;
		byte[] array = vhd.ReadGuest(start + 1024L, 1024);
		if (BinaryPrimitives.ReadUInt16LittleEndian(array.AsSpan(56)) != 61267)
		{
			throw new TacException(_003CModule_003E.smethod_2<string>(-845743779));
		}
		BlockSize = (uint)(1024 << (int)BinaryPrimitives.ReadUInt32LittleEndian(array.AsSpan(24)));
		_inodesPerGroup = BinaryPrimitives.ReadUInt32LittleEndian(array.AsSpan(40));
		_inodeSize = BinaryPrimitives.ReadUInt16LittleEndian(array.AsSpan(88));
		ushort val = BinaryPrimitives.ReadUInt16LittleEndian(array.AsSpan(254));
		_descSize = Math.Max(32, (int)val);
		_gdtBlock = ((BlockSize != 1024) ? 1u : 2u);
		NeedsRecovery = (BinaryPrimitives.ReadUInt32LittleEndian(array.AsSpan(96)) & 4) != 0;
	}

	private byte[] ReadFs(long offset, int size)
	{
		return _vhd.ReadGuest(_start + offset, size);
	}

	public byte[] ReadBlock(long block)
	{
		return ReadFs(block * BlockSize, (int)BlockSize);
	}

	public long FsOffsetToGuest(long fsOffset)
	{
		return _start + fsOffset;
	}

	public Ext4Inode Inode(uint number)
	{
		uint num = (number - 1) / _inodesPerGroup;
		uint num2 = (number - 1) % _inodesPerGroup;
		byte[] array = ReadFs(_gdtBlock * BlockSize + num * _descSize, _descSize);
		long num3 = BinaryPrimitives.ReadUInt32LittleEndian(array.AsSpan(8));
		if (_descSize >= 64)
		{
			goto IL_0059;
		}
		goto IL_00d2;
		IL_0059:
		int num4 = 886472827;
		goto IL_00ac;
		IL_00ac:
		byte[] array2 = default;
		long size = default;
		while (true)
		{
			uint num5;
			switch ((num5 = (uint)(num4 ^ 0xEA9B991)) % 5)
			{
			case 3u:
				break;
			case 1u:
				num3 |= (long)((ulong)BinaryPrimitives.ReadUInt32LittleEndian(array.AsSpan(40)) << 32);
				num4 = (int)((num5 * 1497563944) ^ 0x318F58FF);
				continue;
			case 0u:
				size = BinaryPrimitives.ReadUInt32LittleEndian(array2.AsSpan(4));
				num4 = (int)((num5 * 1383950335) ^ 0x6DDDD0C8);
				continue;
			case 4u:
				goto IL_00d2;
			default:
				size |= (long)((ulong)BinaryPrimitives.ReadUInt32LittleEndian(array2.AsSpan(108)) << 32);
				return new Ext4Inode
				{
					Number = number,
					Mode = BinaryPrimitives.ReadUInt16LittleEndian(array2),
					Size = size,
					Flags = BinaryPrimitives.ReadUInt32LittleEndian(array2.AsSpan(32)),
					MTime = BinaryPrimitives.ReadUInt32LittleEndian(array2.AsSpan(16)),
					BlockTree = array2[40..100]
				};
			}
			break;
		}
		goto IL_0059;
		IL_00d2:
		array2 = ReadFs(num3 * BlockSize + (long)num2 * (long)_inodeSize, _inodeSize);
		num4 = 1014532508;
		goto IL_00ac;
	}

	private void ParseExtentNode(byte[] node, HashSet<long> visited, List<Ext4Extent> into)
	{
		if (node.Length < 12)
		{
			goto IL_012d;
		}
		goto IL_0391;
		IL_012d:
		int num = -1486686842;
		goto IL_0312;
		IL_0312:
		int num7 = default;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = default;
		ushort num14 = default;
		int num8 = default;
		long num6 = default;
		ushort num11 = default;
		uint logicalBlock = default;
		ushort num13 = default;
		ushort num12 = default;
		bool flag = default;
		ushort num3 = default;
		ushort num5 = default;
		uint num4 = default;
		while (true)
		{
			uint num2;
			switch ((num2 = (uint)(num ^ -207273430)) % 27)
			{
			case 26u:
				num7++;
				num = -1375383281;
				continue;
			case 25u:
				defaultInterpolatedStringHandler.AppendFormatted(num14, _003CModule_003E.smethod_5<string>(-2071552383));
				num = -1437773216;
				continue;
			case 21u:
				num8 = 12 + num7 * 12;
				num = -1121709755;
				continue;
			case 20u:
				ParseExtentNode(ReadBlock(num6), visited, into);
				num = -1181384454;
				continue;
			case 19u:
			{
				int num17;
				int num18;
				if (12 + num11 * 12 > node.Length)
				{
					num17 = -1962320244;
					num18 = -1962320244;
				}
				else
				{
					num17 = -1655833344;
					num18 = -1655833344;
				}
				num = num17 ^ ((int)num2 * -1987646280);
				continue;
			}
			case 18u:
			{
				uint num19 = BinaryPrimitives.ReadUInt32LittleEndian(node.AsSpan(num8 + 4));
				ushort num20 = BinaryPrimitives.ReadUInt16LittleEndian(node.AsSpan(num8 + 8));
				num6 = (long)(num19 | ((ulong)num20 << 32));
				num = -109568924;
				continue;
			}
			case 16u:
				logicalBlock = BinaryPrimitives.ReadUInt32LittleEndian(node.AsSpan(num8));
				num = ((int)num2 * -650078291) ^ 0x76FD3A79;
				continue;
			case 15u:
				defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_2<string>(666619223));
				num = -122707253;
				continue;
			case 14u:
				num = ((int)num2 * -418756938) ^ 0x32A72A35;
				continue;
			case 13u:
				break;
			case 12u:
				goto IL_0137;
			case 11u:
			{
				int num21;
				int num22;
				if (num13 == 0)
				{
					num21 = 1319416241;
					num22 = 1319416241;
				}
				else
				{
					num21 = 1818199781;
					num22 = 1818199781;
				}
				num = num21 ^ (int)(num2 * 543573590);
				continue;
			}
			case 10u:
				defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_3<string>(666325981));
				num = -493417848;
				continue;
			case 9u:
				num7 = 0;
				num = -214561203;
				continue;
			case 8u:
			{
				num11 = BinaryPrimitives.ReadUInt16LittleEndian(node.AsSpan(2));
				num12 = BinaryPrimitives.ReadUInt16LittleEndian(node.AsSpan(4));
				num13 = BinaryPrimitives.ReadUInt16LittleEndian(node.AsSpan(6));
				int num15;
				int num16;
				if (num14 == 62218)
				{
					num15 = 1848744998;
					num16 = 1848744998;
				}
				else
				{
					num15 = 1292871247;
					num16 = 1292871247;
				}
				num = num15 ^ (int)(num2 * 737260609);
				continue;
			}
			case 7u:
				flag = num3 <= 32768;
				num = (int)(num2 * 1672664944) ^ -515099395;
				continue;
			case 4u:
			{
				int num9;
				int num10;
				if (visited.Add(num6))
				{
					num9 = 1773072017;
					num10 = 1773072017;
				}
				else
				{
					num9 = 1537868988;
					num10 = 1537868988;
				}
				num = num9 ^ ((int)num2 * -1376064487);
				continue;
			}
			case 3u:
				num3 = BinaryPrimitives.ReadUInt16LittleEndian(node.AsSpan(num8 + 4));
				num5 = BinaryPrimitives.ReadUInt16LittleEndian(node.AsSpan(num8 + 6));
				num4 = BinaryPrimitives.ReadUInt32LittleEndian(node.AsSpan(num8 + 8));
				num = ((int)num2 * -1439106368) ^ 0x2247F063;
				continue;
			case 2u:
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(24, 1);
				num = ((int)num2 * -1362431013) ^ -1129211836;
				continue;
			case 1u:
				into.Add(new Ext4Extent(logicalBlock, (uint)(flag ? num3 : (num3 - 32768)), (long)(num4 | ((ulong)num5 << 32)), flag));
				num = -1181384454;
				continue;
			case 0u:
				goto IL_02f7;
			default:
				return;
			case 22u:
				goto IL_0391;
			case 5u:
				throw new TacException(_003CModule_003E.smethod_3<string>(-1448288566));
			case 17u:
				throw new TacException(_003CModule_003E.smethod_3<string>(-1863070419));
			case 23u:
				throw new TacException(defaultInterpolatedStringHandler.ToStringAndClear());
			case 24u:
				throw new TacException(_003CModule_003E.smethod_5<string>(2036976455));
			case 6u:
				return;
			}
			break;
			IL_02f7:
			int num23;
			if (num11 <= num12)
			{
				num = -2068050636;
				num23 = -2068050636;
			}
			else
			{
				num = -304227556;
				num23 = -304227556;
			}
			continue;
			IL_0137:
			int num24;
			if (num7 < num11)
			{
				num = -1542159705;
				num24 = -1542159705;
			}
			else
			{
				num = -1474850974;
				num24 = -1474850974;
			}
		}
		goto IL_012d;
		IL_0391:
		num14 = BinaryPrimitives.ReadUInt16LittleEndian(node);
		num = -1184250955;
		goto IL_0312;
	}

	public List<Ext4Extent> Extents(Ext4Inode inode)
	{
		if ((inode.Flags & 0x80000) == 0)
		{
			goto IL_002b;
		}
		goto IL_00ae;
		IL_002b:
		int num = 126277165;
		goto IL_007d;
		IL_007d:
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = default;
		List<Ext4Extent> list = default;
		while (true)
		{
			uint num2;
			switch ((num2 = (uint)(num ^ 0x7BD82B4F)) % 8)
			{
			case 7u:
				defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_5<string>(2137078446));
				num = 2062735148;
				continue;
			case 6u:
				break;
			case 3u:
				defaultInterpolatedStringHandler.AppendFormatted(inode.Number);
				num = (int)(num2 * 853010785) ^ -1074501156;
				continue;
			case 2u:
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(28, 1);
				num = (int)(num2 * 1982003834) ^ -1982285628;
				continue;
			case 0u:
				defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_4<string>(-267680101));
				num = 367871523;
				continue;
			case 5u:
				goto IL_00ae;
			default:
				ParseExtentNode(inode.BlockTree, new HashSet<long>(), list);
				list.Sort((Ext4Extent a, Ext4Extent b) => a.LogicalBlock.CompareTo(b.LogicalBlock));
				return list;
			case 4u:
				throw new TacException(defaultInterpolatedStringHandler.ToStringAndClear());
			}
			break;
		}
		goto IL_002b;
		IL_00ae:
		list = new List<Ext4Extent>();
		num = 2073457470;
		goto IL_007d;
	}

	public long FileOffsetToGuestOffset(Ext4Inode inode, long fileOffset)
	{
		if (fileOffset >= 0L)
		{
			long num5 = default;
			long num11 = default;
			long num8 = default;
			Ext4Extent current = default;
			long result = default;
			while (true)
			{
				int num = -1857774113;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -464022575)) % 6)
					{
					case 5u:
						num5 = fileOffset / BlockSize;
						num = -1752450007;
						continue;
					case 2u:
					{
						int num14;
						int num15;
						if (fileOffset >= inode.Size)
						{
							num14 = -1756435276;
							num15 = -1756435276;
						}
						else
						{
							num14 = -1051596220;
							num15 = -1051596220;
						}
						num = num14 ^ (int)(num2 * 406464267);
						continue;
					}
					case 0u:
						num11 = fileOffset % BlockSize;
						num = (int)((num2 * 2064691958) ^ 0x7086A5B0);
						continue;
					case 4u:
						break;
					default:
					{
						using (List<Ext4Extent>.Enumerator enumerator = Extents(inode).GetEnumerator())
						{
							while (true)
							{
								IL_01f1:
								int num3;
								int num4;
								if (!enumerator.MoveNext())
								{
									num3 = -1409094610;
									num4 = -1409094610;
								}
								else
								{
									num3 = -775776141;
									num4 = -775776141;
								}
								while (true)
								{
									switch ((num2 = (uint)(num3 ^ -464022575)) % 11)
									{
									case 10u:
										num8 = current.PhysicalBlock + num5 - current.LogicalBlock;
										num3 = -1325116507;
										continue;
									case 8u:
										current = enumerator.Current;
										num3 = -1323915174;
										continue;
									case 7u:
									{
										int num9;
										int num10;
										if (current.Initialized)
										{
											num9 = 1304134183;
											num10 = 1304134183;
										}
										else
										{
											num9 = 284224408;
											num10 = 284224408;
										}
										num3 = num9 ^ (int)(num2 * 656923185);
										continue;
									}
									case 6u:
									{
										int num12;
										int num13;
										if (num5 < current.LogicalBlock)
										{
											num12 = -1164117537;
											num13 = -1164117537;
										}
										else
										{
											num12 = -976147021;
											num13 = -976147021;
										}
										num3 = num12 ^ ((int)num2 * -420258800);
										continue;
									}
									case 5u:
										result = _start + num8 * BlockSize + num11;
										num3 = (int)(num2 * 1337406391) ^ -457858166;
										continue;
									case 4u:
										num3 = -775776141;
										continue;
									case 0u:
									{
										int num6;
										int num7;
										if (num5 >= current.LogicalBlock + current.Length)
										{
											num6 = -7479111;
											num7 = -7479111;
										}
										else
										{
											num6 = -118208997;
											num7 = -118208997;
										}
										num3 = num6 ^ ((int)num2 * -348667085);
										continue;
									}
									default:
										goto end_IL_01a3;
									case 9u:
										break;
									case 1u:
										goto end_IL_01a3;
									case 3u:
										throw new TacException(_003CModule_003E.smethod_5<string>(-759600415));
									case 2u:
										return result;
									}
									goto IL_01f1;
									continue;
									end_IL_01a3:
									break;
								}
								break;
							}
						}
						throw new TacException(_003CModule_003E.smethod_3<string>(1647718732));
					}
					case 1u:
						goto end_IL_008f;
					}
					break;
				}
				continue;
				end_IL_008f:
				break;
			}
		}
		throw new TacException(_003CModule_003E.smethod_6<string>(-114668833));
	}

	public byte[] ReadFile(Ext4Inode inode)
	{
		byte[] array = new byte[inode.Size];
		using (List<Ext4Extent>.Enumerator enumerator = Extents(inode).GetEnumerator())
		{
			Ext4Extent current = default;
			uint num5 = default;
			long num4 = default;
			while (true)
			{
				IL_01a1:
				int num;
				int num2;
				if (!enumerator.MoveNext())
				{
					num = 1827528954;
					num2 = 1827528954;
				}
				else
				{
					num = 1069403055;
					num2 = 1069403055;
				}
				while (true)
				{
					uint num3;
					switch ((num3 = (uint)(num ^ 0x636027D5)) % 11)
					{
					case 10u:
						Array.Copy(ReadBlock(current.PhysicalBlock + num5), 0L, array, num4, (int)Math.Min(BlockSize, inode.Size - num4));
						num = ((int)num3 * -397191623) ^ 0x46BF9091;
						continue;
					case 9u:
						num5 = 0u;
						num = (int)((num3 * 349317043) ^ 0x78F14971);
						continue;
					case 7u:
					{
						int num7;
						if (num5 >= current.Length)
						{
							num = 1141585803;
							num7 = 1141585803;
						}
						else
						{
							num = 1427567507;
							num7 = 1427567507;
						}
						continue;
					}
					case 6u:
						num = ((int)num3 * -209792929) ^ 0x560B81B6;
						continue;
					case 5u:
					{
						int num8;
						int num9;
						if (current.Initialized)
						{
							num8 = 1241653295;
							num9 = 1241653295;
						}
						else
						{
							num8 = 830200185;
							num9 = 830200185;
						}
						num = num8 ^ (int)(num3 * 866632643);
						continue;
					}
					case 4u:
						num5++;
						num = (int)(num3 * 465626928) ^ -1799787006;
						continue;
					case 3u:
					{
						num4 = (long)(current.LogicalBlock + num5) * (long)BlockSize;
						int num6;
						if (num4 >= inode.Size)
						{
							num = 1141585803;
							num6 = 1141585803;
						}
						else
						{
							num = 1791884764;
							num6 = 1791884764;
						}
						continue;
					}
					case 1u:
						current = enumerator.Current;
						num = 1601210355;
						continue;
					case 0u:
						num = 1069403055;
						continue;
					default:
						goto end_IL_0153;
					case 2u:
						break;
					case 8u:
						goto end_IL_0153;
					}
					goto IL_01a1;
					continue;
					end_IL_0153:
					break;
				}
				break;
			}
		}
		return array;
	}

	public void CopyFile(Ext4Inode inode, System.IO.Stream to)
	{
		long num = 0L;
		using (List<Ext4Extent>.Enumerator enumerator = Extents(inode).GetEnumerator())
		{
			long num7 = default;
			long num9 = default;
			int num5 = default;
			long num6 = default;
			Ext4Extent current = default;
			byte[] buffer = default;
			while (true)
			{
				IL_0249:
				int num2;
				int num3;
				if (!enumerator.MoveNext())
				{
					num2 = -1852092337;
					num3 = -1852092337;
				}
				else
				{
					num2 = -1242043718;
					num3 = -1242043718;
				}
				while (true)
				{
					uint num4;
					byte[] array;
					switch ((num4 = (uint)(num2 ^ -1411916822)) % 17)
					{
					case 16u:
						num = num7 + num9;
						num2 = ((int)num4 * -985061230) ^ 0x178E42E4;
						continue;
					case 15u:
						num2 = (int)((num4 * 271551917) ^ 0x18FC20AA);
						continue;
					case 12u:
					{
						int num10;
						int num11;
						if (num7 < inode.Size)
						{
							num10 = 2145156300;
							num11 = 2145156300;
						}
						else
						{
							num10 = 395353470;
							num11 = 395353470;
						}
						num2 = num10 ^ ((int)num4 * -433196445);
						continue;
					}
					case 11u:
						num5 = (int)Math.Min(4194304L, num9 - num6);
						num2 = -1421606244;
						continue;
					case 9u:
						num2 = -1242043718;
						continue;
					case 8u:
					{
						int num12;
						if (num6 >= num9)
						{
							num2 = -1785590227;
							num12 = -1785590227;
						}
						else
						{
							num2 = -698865196;
							num12 = -698865196;
						}
						continue;
					}
					case 7u:
						num9 = Math.Min((long)current.Length * (long)BlockSize, inode.Size - num7);
						num2 = -1349147468;
						continue;
					case 6u:
						if (!current.Initialized)
						{
							num2 = ((int)num4 * -1305590750) ^ -1133580898;
							continue;
						}
						array = ReadFs(current.PhysicalBlock * BlockSize + num6, num5);
						goto IL_0131;
					case 5u:
					{
						int num8;
						if (num7 > num)
						{
							num2 = -1733141386;
							num8 = -1733141386;
						}
						else
						{
							num2 = -1785505047;
							num8 = -1785505047;
						}
						continue;
					}
					case 4u:
						current = enumerator.Current;
						num7 = (long)current.LogicalBlock * (long)BlockSize;
						num2 = -2098500151;
						continue;
					case 3u:
						array = new byte[num5];
						goto IL_0131;
					case 2u:
						num6 = 0L;
						num2 = ((int)num4 * -1834925396) ^ 0x194F6E0F;
						continue;
					case 1u:
						WriteZeros(to, num7 - num);
						num = num7;
						num2 = (int)((num4 * 838842009) ^ 0x43E9AED5);
						continue;
					case 0u:
						to.Write(buffer, 0, num5);
						num6 += 4194304L;
						num2 = ((int)num4 * -780877907) ^ -736462650;
						continue;
					default:
						goto end_IL_01e3;
					case 10u:
						break;
					case 13u:
						goto end_IL_01e3;
					case 14u:
						goto end_IL_01e3;
						IL_0131:
						buffer = array;
						num2 = -1264187917;
						continue;
					}
					goto IL_0249;
					continue;
					end_IL_01e3:
					break;
				}
				break;
			}
		}
		if (num >= inode.Size)
		{
			return;
		}
		while (true)
		{
			int num13 = -1292261853;
			while (true)
			{
				uint num4;
				switch ((num4 = (uint)(num13 ^ -1411916822)) % 3)
				{
				case 1u:
					goto IL_0274;
				default:
					return;
				case 0u:
					break;
				case 2u:
					return;
				}
				break;
				IL_0274:
				WriteZeros(to, inode.Size - num);
				num13 = (int)((num4 * 416769857) ^ 0x57BA243C);
			}
		}
	}

	private static void WriteZeros(System.IO.Stream to, long count)
	{
		byte[] array = new byte[(int)Math.Min(count, 1048576L)];
		long num = count;
		while (true)
		{
			int num2 = 1131289919;
			while (true)
			{
				uint num3;
				switch ((num3 = (uint)(num2 ^ 0x20C602BE)) % 6)
				{
				case 5u:
					num -= array.Length;
					num2 = (int)((num3 * 845937472) ^ 0x233D9AEA);
					continue;
				case 4u:
				{
					int num4;
					if (num <= 0L)
					{
						num2 = 1751431599;
						num4 = 1751431599;
					}
					else
					{
						num2 = 11360946;
						num4 = 11360946;
					}
					continue;
				}
				case 2u:
					to.Write(array, 0, (int)Math.Min(array.Length, num));
					num2 = 793048473;
					continue;
				case 1u:
					num2 = (int)(num3 * 2059122378) ^ -1322644000;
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

	private byte[] InodeBlock(Ext4Inode inode, long logicalBlock)
	{
		using (List<Ext4Extent>.Enumerator enumerator = Extents(inode).GetEnumerator())
		{
			Ext4Extent current = default;
			byte[] result = default;
			while (true)
			{
				IL_010f:
				int num;
				int num2;
				if (!enumerator.MoveNext())
				{
					num = -359411099;
					num2 = -359411099;
				}
				else
				{
					num = -1510055114;
					num2 = -1510055114;
				}
				while (true)
				{
					uint num3;
					byte[] array;
					switch ((num3 = (uint)(num ^ -942241307)) % 8)
					{
					case 7u:
					{
						int num5;
						int num6;
						if (logicalBlock >= current.LogicalBlock + current.Length)
						{
							num5 = -1380215534;
							num6 = -1380215534;
						}
						else
						{
							num5 = -1480505863;
							num6 = -1480505863;
						}
						num = num5 ^ (int)(num3 * 1300234942);
						continue;
					}
					case 6u:
						if (!current.Initialized)
						{
							num = ((int)num3 * -1704083586) ^ 0x6F936AA8;
							continue;
						}
						array = ReadBlock(current.PhysicalBlock + logicalBlock - current.LogicalBlock);
						goto IL_0087;
					case 3u:
					{
						current = enumerator.Current;
						int num4;
						if (logicalBlock >= current.LogicalBlock)
						{
							num = -1854985614;
							num4 = -1854985614;
						}
						else
						{
							num = -1439363840;
							num4 = -1439363840;
						}
						continue;
					}
					case 2u:
						num = -1510055114;
						continue;
					case 1u:
						array = new byte[BlockSize];
						goto IL_0087;
					default:
						goto end_IL_00cf;
					case 5u:
						break;
					case 0u:
						goto end_IL_00cf;
					case 4u:
						{
							return result;
						}
						IL_0087:
						result = array;
						num = -575325575;
						continue;
					}
					goto IL_010f;
					continue;
					end_IL_00cf:
					break;
				}
				break;
			}
		}
		return new byte[BlockSize];
	}

	public List<(string Name, uint Inode, byte Type)> ListDirectory(Ext4Inode inode)
	{
		if (!inode.IsDirectory)
		{
			goto IL_0287;
		}
		goto IL_0336;
		IL_0287:
		int num = -1936653925;
		goto IL_02cb;
		IL_02cb:
		byte b = default;
		ushort num7 = default;
		long num11 = default;
		string text = default;
		byte[] array = default;
		int num4 = default;
		HashSet<string> hashSet = default;
		byte item = default;
		long num10 = default;
		List<(string, uint, byte)> list = default;
		uint num3 = default;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = default;
		while (true)
		{
			uint num2;
			switch ((num2 = (uint)(num ^ -608536082)) % 22)
			{
			case 20u:
			{
				int num16;
				int num17;
				if (b <= num7 - 8)
				{
					num16 = -781314181;
					num17 = -781314181;
				}
				else
				{
					num16 = -541816301;
					num17 = -541816301;
				}
				num = num16 ^ (int)(num2 * 1942239717);
				continue;
			}
			case 19u:
				num11++;
				num = -1245298240;
				continue;
			case 18u:
				num = ((int)num2 * -1765343363) ^ 0xB0AAE24;
				continue;
			case 17u:
			{
				text = Encoding.UTF8.GetString(array, num4 + 8, b);
				int num8;
				int num9;
				if (hashSet.Add(text))
				{
					num8 = 1257013288;
					num9 = 1257013288;
				}
				else
				{
					num8 = 1386595922;
					num9 = 1386595922;
				}
				num = num8 ^ (int)(num2 * 802920405);
				continue;
			}
			case 16u:
				break;
			case 15u:
			{
				b = array[num4 + 6];
				item = array[num4 + 7];
				int num14;
				int num15;
				if (num7 >= 8)
				{
					num14 = -325296095;
					num15 = -325296095;
				}
				else
				{
					num14 = -1201671147;
					num15 = -1201671147;
				}
				num = num14 ^ (int)(num2 * 776111192);
				continue;
			}
			case 14u:
				array = InodeBlock(inode, num11);
				num4 = 0;
				num = -1777558622;
				continue;
			case 13u:
				num4 += num7;
				num = -1777558622;
				continue;
			case 12u:
			{
				int num18;
				int num19;
				if (num4 + num7 <= array.Length)
				{
					num18 = 1819228259;
					num19 = 1819228259;
				}
				else
				{
					num18 = 910704039;
					num19 = 910704039;
				}
				num = num18 ^ (int)(num2 * 1256314873);
				continue;
			}
			case 10u:
				goto IL_0166;
			case 9u:
			{
				int num12;
				int num13;
				if (num7 % 4 != 0)
				{
					num12 = 675404442;
					num13 = 675404442;
				}
				else
				{
					num12 = 1161306883;
					num13 = 1161306883;
				}
				num = num12 ^ (int)(num2 * 1119063361);
				continue;
			}
			case 8u:
				hashSet = new HashSet<string>();
				num10 = (inode.Size + BlockSize - 1L) / BlockSize;
				num11 = 0L;
				num = ((int)num2 * -437312901) ^ 0x406D84B6;
				continue;
			case 7u:
				list.Add((text, num3, item));
				num = (int)(num2 * 900510399) ^ -1528488918;
				continue;
			case 6u:
				num7 = BinaryPrimitives.ReadUInt16LittleEndian(array.AsSpan(num4 + 4));
				num = (int)((num2 * 1079061882) ^ 0xEC94273);
				continue;
			case 5u:
			{
				int num5;
				int num6;
				if (num3 == 0)
				{
					num5 = 1934413555;
					num6 = 1934413555;
				}
				else
				{
					num5 = 602474526;
					num6 = 602474526;
				}
				num = num5 ^ (int)(num2 * 91961548);
				continue;
			}
			case 4u:
				num3 = BinaryPrimitives.ReadUInt32LittleEndian(array.AsSpan(num4));
				num = -455213174;
				continue;
			case 3u:
				goto end_IL_02cb;
			case 2u:
				defaultInterpolatedStringHandler.AppendFormatted(inode.Number);
				num = (int)((num2 * 341466927) ^ 0x10836331);
				continue;
			case 1u:
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(26, 1);
				defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_2<string>(97257012));
				num = -1928711946;
				continue;
			case 21u:
				goto IL_0336;
			case 11u:
				defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_2<string>(-219852174));
				throw new TacException(defaultInterpolatedStringHandler.ToStringAndClear());
			default:
				return list;
			}
			int num20;
			if (num4 + 8 <= array.Length)
			{
				num = -1263822782;
				num20 = -1263822782;
			}
			else
			{
				num = -1599983059;
				num20 = -1599983059;
			}
			continue;
			IL_0166:
			int num21;
			if (num11 >= num10)
			{
				num = -393661368;
				num21 = -393661368;
			}
			else
			{
				num = -1774996576;
				num21 = -1774996576;
			}
			continue;
			end_IL_02cb:
			break;
		}
		goto IL_0287;
		IL_0336:
		list = new List<(string, uint, byte)>();
		num = -1575857686;
		goto IL_02cb;
	}

	public Ext4Inode? TryResolve(string path)
	{
		Ext4Inode ext4Inode = Inode(2u);
		string[] array = path.Split('/', StringSplitOptions.RemoveEmptyEntries);
		int num = 0;
		_003C_003Ec__DisplayClass27_0 obj = default;
		(string, uint, byte) tuple = default;
		while (true)
		{
			int num2 = 41157973;
			while (true)
			{
				uint num3;
				switch ((num3 = (uint)(num2 ^ 0x3E1BE020)) % 10)
				{
				case 8u:
				{
					obj = new _003C_003Ec__DisplayClass27_0();
					obj.part = array[num];
					int num5;
					if (!ext4Inode.IsDirectory)
					{
						num2 = 1792994307;
						num5 = 1792994307;
					}
					else
					{
						num2 = 218054822;
						num5 = 218054822;
					}
					continue;
				}
				case 7u:
					num2 = (int)(num3 * 1409624472) ^ -576395969;
					continue;
				case 5u:
				{
					int num6;
					if (num < array.Length)
					{
						num2 = 1002521484;
						num6 = 1002521484;
					}
					else
					{
						num2 = 982161185;
						num6 = 982161185;
					}
					continue;
				}
				case 4u:
					num++;
					num2 = (int)((num3 * 1072114156) ^ 0x364A5217);
					continue;
				case 2u:
				{
					tuple = ListDirectory(ext4Inode).FirstOrDefault(obj._003CTryResolve_003Eb__0);
					int num4;
					if (tuple.Item2 != 0)
					{
						num2 = 244481427;
						num4 = 244481427;
					}
					else
					{
						num2 = 2008025760;
						num4 = 2008025760;
					}
					continue;
				}
				case 1u:
					ext4Inode = Inode(tuple.Item2);
					num2 = 1692840860;
					continue;
				case 0u:
					break;
				case 3u:
					return null;
				case 6u:
					return null;
				default:
					return ext4Inode;
				}
				break;
			}
		}
	}

	public Ext4Inode Resolve(string path)
	{
		return TryResolve(path) ?? throw new TacException(_003CModule_003E.smethod_4<string>(-1587320206) + path);
	}
}
