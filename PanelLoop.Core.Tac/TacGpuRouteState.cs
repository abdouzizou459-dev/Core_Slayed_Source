using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace PanelLoop.Core.Tac;

public sealed record TacGpuRouteState(int Routed, int Targets)
{
	public bool Ready
	{
		get
		{
			if (Targets > 0)
			{
				return Routed == Targets;
			}
			return false;
		}
	}

	public string Summary
	{
		get
		{
			if (Targets != 0)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = default;
				while (true)
				{
					int num = -1327872947;
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)(num ^ -38939694)) % 5)
						{
						case 4u:
							defaultInterpolatedStringHandler.AppendFormatted(Routed);
							defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_5<string>(-718667689));
							defaultInterpolatedStringHandler.AppendFormatted(Targets);
							num = -1479929281;
							continue;
						case 1u:
							defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(42, 2);
							num = ((int)num2 * -1726008209) ^ -1509994862;
							continue;
						case 2u:
							break;
						case 3u:
							defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_4<string>(67780535));
							return defaultInterpolatedStringHandler.ToStringAndClear();
						default:
							goto end_IL_007b;
						}
						break;
					}
					continue;
					end_IL_007b:
					break;
				}
			}
			return _003CModule_003E.smethod_3<string>(-1636059771);
		}
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_003CModule_003E.smethod_3<string>(-153794324));
		while (true)
		{
			int num = -382162964;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -1540722291)) % 5)
				{
				case 4u:
					stringBuilder.Append(' ');
					num = ((int)num2 * -634711462) ^ -894967676;
					continue;
				case 1u:
				{
					stringBuilder.Append(_003CModule_003E.smethod_2<string>(1779300031));
					int num3;
					if (PrintMembers(stringBuilder))
					{
						num = -342477670;
						num3 = -342477670;
					}
					else
					{
						num = -1085339502;
						num3 = -1085339502;
					}
					continue;
				}
				case 0u:
					stringBuilder.Append('}');
					num = -453799011;
					continue;
				case 2u:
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
		RuntimeHelpers.EnsureSufficientExecutionStack();
		builder.Append(_003CModule_003E.smethod_4<string>(-2025332580));
		builder.Append(Routed.ToString());
		builder.Append(_003CModule_003E.smethod_2<string>(1506877522));
		while (true)
		{
			int num = 1270746408;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x7B547868)) % 5)
				{
				case 3u:
					builder.Append(Targets.ToString());
					num = (int)((num2 * 842981381) ^ 0x6E4BC989);
					continue;
				case 2u:
					builder.Append(_003CModule_003E.smethod_2<string>(654036582));
					builder.Append(Ready.ToString());
					num = 81248170;
					continue;
				case 1u:
					builder.Append(_003CModule_003E.smethod_6<string>(1479281299));
					builder.Append((object?)Summary);
					num = 1397160670;
					continue;
				case 4u:
					break;
				default:
					return true;
				}
				break;
			}
		}
	}

	[CompilerGenerated]
	public bool Equals(TacGpuRouteState? other)
	{
		if ((object)this != other)
		{
			while (true)
			{
				int num = -661812227;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -475491225)) % 7)
					{
					case 6u:
					{
						int num7;
						int num8;
						if (!EqualityComparer<int>.Default.Equals(Routed__BackingField, other.Routed__BackingField))
						{
							num7 = 175477821;
							num8 = 175477821;
						}
						else
						{
							num7 = 836697248;
							num8 = 836697248;
						}
						num = num7 ^ (int)(num2 * 407596547);
						continue;
					}
					case 5u:
					{
						int num5;
						int num6;
						if ((object)other == null)
						{
							num5 = -1331734252;
							num6 = -1331734252;
						}
						else
						{
							num5 = -1107760073;
							num6 = -1107760073;
						}
						num = num5 ^ ((int)num2 * -858885717);
						continue;
					}
					case 2u:
					{
						int num3;
						int num4;
						if (!(EqualityContract == other.EqualityContract))
						{
							num3 = -850215592;
							num4 = -850215592;
						}
						else
						{
							num3 = -1561787128;
							num4 = -1561787128;
						}
						num = num3 ^ (int)(num2 * 2143454191);
						continue;
					}
					case 0u:
						break;
					case 1u:
						return EqualityComparer<int>.Default.Equals(Targets__BackingField, other.Targets__BackingField);
					case 3u:
						return false;
					default:
						goto end_IL_00c8;
					}
					break;
				}
				continue;
				end_IL_00c8:
				break;
			}
		}
		return true;
	}
}
