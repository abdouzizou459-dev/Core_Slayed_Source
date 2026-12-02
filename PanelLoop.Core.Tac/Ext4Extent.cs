using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace PanelLoop.Core.Tac;

public readonly record struct Ext4Extent(uint LogicalBlock, uint Length, long PhysicalBlock, bool Initialized)
{
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		while (true)
		{
			int num = 1945934316;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x199115BB)) % 7)
				{
				case 6u:
					stringBuilder.Append('}');
					num = 2132594637;
					continue;
				case 5u:
					stringBuilder.Append(_003CModule_003E.smethod_5<string>(-393606261));
					num = 743424068;
					continue;
				case 3u:
				{
					int num3;
					int num4;
					if (!PrintMembers(stringBuilder))
					{
						num3 = 1093423013;
						num4 = 1093423013;
					}
					else
					{
						num3 = 1774077291;
						num4 = 1774077291;
					}
					num = num3 ^ ((int)num2 * -429621463);
					continue;
				}
				case 1u:
					stringBuilder.Append(_003CModule_003E.smethod_2<string>(1779300031));
					num = 551164027;
					continue;
				case 0u:
					stringBuilder.Append(' ');
					num = (int)((num2 * 1561989057) ^ 0x1D3B6375);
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

	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append(_003CModule_003E.smethod_5<string>(-766483177));
		builder.Append(LogicalBlock.ToString());
		while (true)
		{
			int num = 536858660;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x499963C6)) % 5)
				{
				case 4u:
					builder.Append(_003CModule_003E.smethod_5<string>(-113948574));
					builder.Append(PhysicalBlock.ToString());
					builder.Append(_003CModule_003E.smethod_5<string>(818243716));
					num = 1169531134;
					continue;
				case 3u:
					builder.Append(_003CModule_003E.smethod_5<string>(258928342));
					builder.Append(Length.ToString());
					num = 2030574085;
					continue;
				case 2u:
					builder.Append(Initialized.ToString());
					num = ((int)num2 * -1413696422) ^ -1412296262;
					continue;
				case 0u:
					break;
				default:
					return true;
				}
				break;
			}
		}
	}

	[CompilerGenerated]
	public bool Equals(Ext4Extent other)
	{
		if (EqualityComparer<uint>.Default.Equals(LogicalBlock__BackingField, other.LogicalBlock__BackingField))
		{
			while (true)
			{
				int num = 1947287131;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ 0x1D10994C)) % 5)
					{
					case 4u:
					{
						int num5;
						int num6;
						if (!EqualityComparer<long>.Default.Equals(PhysicalBlock__BackingField, other.PhysicalBlock__BackingField))
						{
							num5 = -81363553;
							num6 = -81363553;
						}
						else
						{
							num5 = -738359440;
							num6 = -738359440;
						}
						num = num5 ^ ((int)num2 * -491803858);
						continue;
					}
					case 1u:
					{
						int num3;
						int num4;
						if (EqualityComparer<uint>.Default.Equals(Length__BackingField, other.Length__BackingField))
						{
							num3 = -899543235;
							num4 = -899543235;
						}
						else
						{
							num3 = -1640702019;
							num4 = -1640702019;
						}
						num = num3 ^ (int)(num2 * 464526268);
						continue;
					}
					case 3u:
						break;
					case 2u:
						return EqualityComparer<bool>.Default.Equals(Initialized__BackingField, other.Initialized__BackingField);
					default:
						goto end_IL_00b5;
					}
					break;
				}
				continue;
				end_IL_00b5:
				break;
			}
		}
		return false;
	}

	[CompilerGenerated]
	public void Deconstruct(out uint LogicalBlock, out uint Length, out long PhysicalBlock, out bool Initialized)
	{
		LogicalBlock = this.LogicalBlock;
		while (true)
		{
			int num = 773036040;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x2B1CBEF6)) % 4)
				{
				case 2u:
					Length = this.Length;
					num = (int)((num2 * 1120942585) ^ 0x25AB8F55);
					continue;
				case 1u:
					PhysicalBlock = this.PhysicalBlock;
					Initialized = this.Initialized;
					num = (int)((num2 * 1362068428) ^ 0x748DF0B1);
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
