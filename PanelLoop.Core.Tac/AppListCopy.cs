using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace PanelLoop.Core.Tac;

public sealed record AppListCopy(DateTime Saved, int Packages, bool HasPubg, string Sha256, string File)
{
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		while (true)
		{
			int num = 83966760;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x12500145)) % 5)
				{
				case 3u:
				{
					int num3;
					int num4;
					if (PrintMembers(stringBuilder))
					{
						num3 = -1863653201;
						num4 = -1863653201;
					}
					else
					{
						num3 = -908036880;
						num4 = -908036880;
					}
					num = num3 ^ ((int)num2 * -749137687);
					continue;
				}
				case 1u:
					stringBuilder.Append(_003CModule_003E.smethod_3<string>(-642472004));
					stringBuilder.Append(_003CModule_003E.smethod_2<string>(1779300031));
					num = 1917818919;
					continue;
				case 0u:
					stringBuilder.Append(' ');
					num = (int)((num2 * 1967417968) ^ 0xDB6D042);
					continue;
				case 2u:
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
		builder.Append(_003CModule_003E.smethod_4<string>(301846605));
		builder.Append(Saved.ToString());
		while (true)
		{
			int num = 2093323378;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x32449360)) % 8)
				{
				case 7u:
					builder.Append(_003CModule_003E.smethod_2<string>(-1179136537));
					num = 482669827;
					continue;
				case 6u:
					builder.Append(_003CModule_003E.smethod_5<string>(2036008725));
					num = 2019943117;
					continue;
				case 5u:
					builder.Append((object?)Sha256);
					num = ((int)num2 * -671689256) ^ -510711056;
					continue;
				case 3u:
					builder.Append(HasPubg.ToString());
					num = (int)((num2 * 392920617) ^ 0x23652B95);
					continue;
				case 2u:
					builder.Append(_003CModule_003E.smethod_5<string>(1383474122));
					num = 546282041;
					continue;
				case 1u:
					builder.Append(Packages.ToString());
					num = (int)((num2 * 680326290) ^ 0x210A4D65);
					continue;
				case 4u:
					break;
				default:
					builder.Append(_003CModule_003E.smethod_4<string>(1288503357));
					builder.Append((object?)File);
					return true;
				}
				break;
			}
		}
	}

	[CompilerGenerated]
	public bool Equals(AppListCopy? other)
	{
		if ((object)this != other)
		{
			while (true)
			{
				int num = 979894780;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ 0x7A58D551)) % 10)
					{
					case 8u:
					{
						int num13;
						int num14;
						if (EqualityComparer<DateTime>.Default.Equals(Saved__BackingField, other.Saved__BackingField))
						{
							num13 = -1909812655;
							num14 = -1909812655;
						}
						else
						{
							num13 = -262304453;
							num14 = -262304453;
						}
						num = num13 ^ ((int)num2 * -1141269222);
						continue;
					}
					case 7u:
					{
						int num5;
						int num6;
						if ((object)other == null)
						{
							num5 = -1188059806;
							num6 = -1188059806;
						}
						else
						{
							num5 = -1673888937;
							num6 = -1673888937;
						}
						num = num5 ^ (int)(num2 * 380617777);
						continue;
					}
					case 6u:
					{
						int num9;
						int num10;
						if (EqualityComparer<int>.Default.Equals(Packages__BackingField, other.Packages__BackingField))
						{
							num9 = -1174398744;
							num10 = -1174398744;
						}
						else
						{
							num9 = -1897080417;
							num10 = -1897080417;
						}
						num = num9 ^ ((int)num2 * -974765576);
						continue;
					}
					case 5u:
					{
						int num7;
						int num8;
						if (!(EqualityContract == other.EqualityContract))
						{
							num7 = 1276859276;
							num8 = 1276859276;
						}
						else
						{
							num7 = 1976367368;
							num8 = 1976367368;
						}
						num = num7 ^ (int)(num2 * 1595695113);
						continue;
					}
					case 3u:
					{
						int num11;
						int num12;
						if (!EqualityComparer<bool>.Default.Equals(HasPubg__BackingField, other.HasPubg__BackingField))
						{
							num11 = -1678463470;
							num12 = -1678463470;
						}
						else
						{
							num11 = -100037506;
							num12 = -100037506;
						}
						num = num11 ^ (int)(num2 * 771119157);
						continue;
					}
					case 2u:
					{
						int num3;
						int num4;
						if (EqualityComparer<string>.Default.Equals(Sha256__BackingField, other.Sha256__BackingField))
						{
							num3 = 1394574508;
							num4 = 1394574508;
						}
						else
						{
							num3 = 1519490101;
							num4 = 1519490101;
						}
						num = num3 ^ ((int)num2 * -1604986875);
						continue;
					}
					case 9u:
						break;
					case 1u:
						return EqualityComparer<string>.Default.Equals(File__BackingField, other.File__BackingField);
					case 4u:
						return false;
					default:
						goto end_IL_0189;
					}
					break;
				}
				continue;
				end_IL_0189:
				break;
			}
		}
		return true;
	}

	[CompilerGenerated]
	public void Deconstruct(out DateTime Saved, out int Packages, out bool HasPubg, out string Sha256, out string File)
	{
		Saved = this.Saved;
		while (true)
		{
			int num = -129054071;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -1202630684)) % 4)
				{
				case 1u:
					Packages = this.Packages;
					num = (int)((num2 * 694960093) ^ 0x4C82734D);
					continue;
				case 0u:
					HasPubg = this.HasPubg;
					Sha256 = this.Sha256;
					num = (int)((num2 * 1247787127) ^ 0x2F9AC982);
					continue;
				case 3u:
					break;
				default:
					File = this.File;
					return;
				}
				break;
			}
		}
	}
}
