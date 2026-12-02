using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace PanelLoop.Core.Tac;

public sealed record TacGpuHostState(TacGpuRouteState Route, IReadOnlyList<TacGpuAdapter> Adapters, string PrimaryAdapter, string SecondaryAdapter, string Renderer, bool SoftwareFallback, double? LiveUtilization, string LiveEngines)
{
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		while (true)
		{
			int num = -1203952037;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -444877620)) % 7)
				{
				case 5u:
					stringBuilder.Append('}');
					num = -306173162;
					continue;
				case 3u:
					stringBuilder.Append(' ');
					num = ((int)num2 * -1730965391) ^ 0x138F7DC5;
					continue;
				case 2u:
					stringBuilder.Append(_003CModule_003E.smethod_2<string>(-2115568536));
					num = -2009484074;
					continue;
				case 1u:
					stringBuilder.Append(_003CModule_003E.smethod_5<string>(-242549343));
					num = -1613515346;
					continue;
				case 0u:
				{
					int num3;
					int num4;
					if (!PrintMembers(stringBuilder))
					{
						num3 = -316051010;
						num4 = -316051010;
					}
					else
					{
						num3 = -1778855449;
						num4 = -1778855449;
					}
					num = num3 ^ (int)(num2 * 1900298431);
					continue;
				}
				case 6u:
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
		builder.Append(_003CModule_003E.smethod_2<string>(1539768055));
		builder.Append(Route);
		while (true)
		{
			int num = 538872249;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x274D34E2)) % 13)
				{
				case 12u:
					builder.Append(_003CModule_003E.smethod_4<string>(920507744));
					builder.Append((object?)Renderer);
					num = 790441921;
					continue;
				case 11u:
					builder.Append((object?)SecondaryAdapter);
					num = ((int)num2 * -1109095327) ^ 0x1F07721E;
					continue;
				case 9u:
					builder.Append(Adapters);
					num = (int)((num2 * 272776753) ^ 0x492449BE);
					continue;
				case 8u:
					builder.Append(_003CModule_003E.smethod_5<string>(-1628883906));
					num = 1403130669;
					continue;
				case 7u:
					builder.Append(_003CModule_003E.smethod_2<string>(473716880));
					num = 146565078;
					continue;
				case 6u:
					builder.Append(_003CModule_003E.smethod_2<string>(291269241));
					num = 1424696343;
					continue;
				case 4u:
					builder.Append(_003CModule_003E.smethod_4<string>(655720045));
					num = 1992760122;
					continue;
				case 3u:
					builder.Append((object?)PrimaryAdapter);
					num = ((int)num2 * -1750932058) ^ 0x6BA0ABFC;
					continue;
				case 2u:
					builder.Append(_003CModule_003E.smethod_3<string>(-426107690));
					num = 344789940;
					continue;
				case 1u:
					builder.Append(SoftwareFallback.ToString());
					builder.Append(_003CModule_003E.smethod_6<string>(540038047));
					builder.Append(LiveUtilization.ToString());
					num = 574969225;
					continue;
				case 0u:
					builder.Append((object?)LiveEngines);
					num = ((int)num2 * -588808777) ^ 0x3E156587;
					continue;
				case 10u:
					break;
				default:
					return true;
				}
				break;
			}
		}
	}

	[CompilerGenerated]
	public bool Equals(TacGpuHostState? other)
	{
		if ((object)this != other)
		{
			while (true)
			{
				int num = -951586870;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -1766607799)) % 13)
					{
					case 12u:
					{
						int num5;
						int num6;
						if (EqualityComparer<TacGpuRouteState>.Default.Equals(Route__BackingField, other.Route__BackingField))
						{
							num5 = -2016713239;
							num6 = -2016713239;
						}
						else
						{
							num5 = -16463830;
							num6 = -16463830;
						}
						num = num5 ^ (int)(num2 * 476796354);
						continue;
					}
					case 11u:
					{
						int num13;
						int num14;
						if (EqualityComparer<IReadOnlyList<TacGpuAdapter>>.Default.Equals(Adapters__BackingField, other.Adapters__BackingField))
						{
							num13 = 517459909;
							num14 = 517459909;
						}
						else
						{
							num13 = 1875991084;
							num14 = 1875991084;
						}
						num = num13 ^ (int)(num2 * 731464088);
						continue;
					}
					case 9u:
					{
						int num7;
						int num8;
						if (EqualityContract == other.EqualityContract)
						{
							num7 = 1806255866;
							num8 = 1806255866;
						}
						else
						{
							num7 = 1506073316;
							num8 = 1506073316;
						}
						num = num7 ^ (int)(num2 * 251747958);
						continue;
					}
					case 8u:
					{
						int num15;
						int num16;
						if ((object)other == null)
						{
							num15 = -1383961483;
							num16 = -1383961483;
						}
						else
						{
							num15 = -1880440444;
							num16 = -1880440444;
						}
						num = num15 ^ ((int)num2 * -402001085);
						continue;
					}
					case 7u:
					{
						int num9;
						int num10;
						if (EqualityComparer<double?>.Default.Equals(LiveUtilization__BackingField, other.LiveUtilization__BackingField))
						{
							num9 = 1949932739;
							num10 = 1949932739;
						}
						else
						{
							num9 = 1423161620;
							num10 = 1423161620;
						}
						num = num9 ^ (int)(num2 * 1734870773);
						continue;
					}
					case 6u:
					{
						int num17;
						int num18;
						if (EqualityComparer<string>.Default.Equals(SecondaryAdapter__BackingField, other.SecondaryAdapter__BackingField))
						{
							num17 = 212052774;
							num18 = 212052774;
						}
						else
						{
							num17 = 1479996308;
							num18 = 1479996308;
						}
						num = num17 ^ (int)(num2 * 518362405);
						continue;
					}
					case 4u:
					{
						int num19;
						int num20;
						if (EqualityComparer<bool>.Default.Equals(SoftwareFallback__BackingField, other.SoftwareFallback__BackingField))
						{
							num19 = 637184942;
							num20 = 637184942;
						}
						else
						{
							num19 = 1954337875;
							num20 = 1954337875;
						}
						num = num19 ^ ((int)num2 * -82600145);
						continue;
					}
					case 2u:
					{
						int num11;
						int num12;
						if (EqualityComparer<string>.Default.Equals(Renderer__BackingField, other.Renderer__BackingField))
						{
							num11 = -1799941670;
							num12 = -1799941670;
						}
						else
						{
							num11 = -1650447506;
							num12 = -1650447506;
						}
						num = num11 ^ ((int)num2 * -1199205346);
						continue;
					}
					case 1u:
					{
						int num3;
						int num4;
						if (EqualityComparer<string>.Default.Equals(PrimaryAdapter__BackingField, other.PrimaryAdapter__BackingField))
						{
							num3 = -1351425743;
							num4 = -1351425743;
						}
						else
						{
							num3 = -831730228;
							num4 = -831730228;
						}
						num = num3 ^ ((int)num2 * -1765487836);
						continue;
					}
					case 0u:
						break;
					case 3u:
						return EqualityComparer<string>.Default.Equals(LiveEngines__BackingField, other.LiveEngines__BackingField);
					case 5u:
						return false;
					default:
						goto end_IL_0249;
					}
					break;
				}
				continue;
				end_IL_0249:
				break;
			}
		}
		return true;
	}

	[CompilerGenerated]
	public void Deconstruct(out TacGpuRouteState Route, out IReadOnlyList<TacGpuAdapter> Adapters, out string PrimaryAdapter, out string SecondaryAdapter, out string Renderer, out bool SoftwareFallback, out double? LiveUtilization, out string LiveEngines)
	{
		Route = this.Route;
		while (true)
		{
			int num = 1764853286;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x307E396E)) % 3)
				{
				case 2u:
					goto IL_000a;
				default:
					return;
				case 0u:
					break;
				case 1u:
					return;
				}
				break;
				IL_000a:
				Adapters = this.Adapters;
				PrimaryAdapter = this.PrimaryAdapter;
				SecondaryAdapter = this.SecondaryAdapter;
				Renderer = this.Renderer;
				SoftwareFallback = this.SoftwareFallback;
				LiveUtilization = this.LiveUtilization;
				LiveEngines = this.LiveEngines;
				num = (int)(num2 * 224163226) ^ -1026972472;
			}
		}
	}
}
