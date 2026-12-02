using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace PanelLoop.Core.Tac;

public sealed record PlanChange(string Setting, string From, string To, PlanNeeds Needs)
{
	public override string ToString()
	{
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(5, 3);
		while (true)
		{
			int num = 1632750460;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x2C9444F9)) % 6)
				{
				case 5u:
					defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_2<string>(-358029671));
					num = 2118411252;
					continue;
				case 4u:
					defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_3<string>(-720619518));
					defaultInterpolatedStringHandler.AppendFormatted(From);
					num = 2069987580;
					continue;
				case 3u:
					defaultInterpolatedStringHandler.AppendFormatted(To);
					num = ((int)num2 * -476112152) ^ -1179300581;
					continue;
				case 1u:
					defaultInterpolatedStringHandler.AppendFormatted(Setting);
					num = ((int)num2 * -1531710968) ^ -1891061731;
					continue;
				case 0u:
					break;
				default:
					return defaultInterpolatedStringHandler.ToStringAndClear();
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
			int num = -392893170;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -844456773)) % 7)
				{
				case 6u:
					builder.Append(_003CModule_003E.smethod_3<string>(-985418147));
					num = -1733948669;
					continue;
				case 5u:
					builder.Append((object?)Setting);
					num = ((int)num2 * -667132091) ^ 0x5D760DF8;
					continue;
				case 3u:
					builder.Append(_003CModule_003E.smethod_6<string>(-1369606117));
					num = -35857790;
					continue;
				case 1u:
					builder.Append((object?)From);
					num = (int)(num2 * 1096479013) ^ -1731150419;
					continue;
				case 0u:
					builder.Append(_003CModule_003E.smethod_3<string>(1412501849));
					builder.Append((object?)To);
					builder.Append(_003CModule_003E.smethod_2<string>(951994335));
					num = -1655223164;
					continue;
				case 2u:
					break;
				default:
					builder.Append(Needs.ToString());
					return true;
				}
				break;
			}
		}
	}

	[CompilerGenerated]
	public bool Equals(PlanChange? other)
	{
		if ((object)this != other)
		{
			while (true)
			{
				int num = 781413108;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ 0x90A2FD1)) % 9)
					{
					case 8u:
					{
						int num5;
						int num6;
						if (!EqualityComparer<string>.Default.Equals(From__BackingField, other.From__BackingField))
						{
							num5 = -1571243622;
							num6 = -1571243622;
						}
						else
						{
							num5 = -629144710;
							num6 = -629144710;
						}
						num = num5 ^ (int)(num2 * 850226725);
						continue;
					}
					case 6u:
					{
						int num9;
						int num10;
						if (EqualityComparer<string>.Default.Equals(To__BackingField, other.To__BackingField))
						{
							num9 = 133546848;
							num10 = 133546848;
						}
						else
						{
							num9 = 1621959505;
							num10 = 1621959505;
						}
						num = num9 ^ (int)(num2 * 730634961);
						continue;
					}
					case 4u:
					{
						int num7;
						int num8;
						if (!EqualityComparer<string>.Default.Equals(Setting__BackingField, other.Setting__BackingField))
						{
							num7 = -1363705627;
							num8 = -1363705627;
						}
						else
						{
							num7 = -1691359742;
							num8 = -1691359742;
						}
						num = num7 ^ ((int)num2 * -2128519987);
						continue;
					}
					case 2u:
					{
						int num11;
						int num12;
						if (!(EqualityContract == other.EqualityContract))
						{
							num11 = 1593601399;
							num12 = 1593601399;
						}
						else
						{
							num11 = 311193163;
							num12 = 311193163;
						}
						num = num11 ^ (int)(num2 * 1654673154);
						continue;
					}
					case 1u:
					{
						int num3;
						int num4;
						if ((object)other == null)
						{
							num3 = -78068858;
							num4 = -78068858;
						}
						else
						{
							num3 = -1231203334;
							num4 = -1231203334;
						}
						num = num3 ^ ((int)num2 * -1676938471);
						continue;
					}
					case 5u:
						break;
					case 0u:
						return EqualityComparer<PlanNeeds>.Default.Equals(Needs__BackingField, other.Needs__BackingField);
					case 3u:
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
	private PlanChange(PlanChange original)
	{
		while (true)
		{
			int num = -1520339642;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -1572709014)) % 5)
				{
				case 3u:
					Needs__BackingField = original.Needs__BackingField;
					num = ((int)num2 * -1469416670) ^ 0x770BB9C4;
					continue;
				case 2u:
					From__BackingField = original.From__BackingField;
					To__BackingField = original.To__BackingField;
					num = ((int)num2 * -1509314704) ^ 0x60F43E41;
					continue;
				case 1u:
					Setting__BackingField = original.Setting__BackingField;
					num = (int)((num2 * 794937278) ^ 0x26A6D0EF);
					continue;
				default:
					return;
				case 4u:
					break;
				case 0u:
					return;
				}
				break;
			}
		}
	}
}
