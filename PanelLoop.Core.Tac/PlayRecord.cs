using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace PanelLoop.Core.Tac;

public sealed record PlayRecord(DateTime Started, double Minutes, string Renderer, bool HyperV, string Gpu, string GpuVendor, bool GpuIntegrated, double Gpu3D, bool NoGpu, bool CleanEnd, int PubgCrashes)
{
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_003CModule_003E.smethod_2<string>(1531256307));
		while (true)
		{
			int num = -1999822891;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -1122988930)) % 6)
				{
				case 5u:
					stringBuilder.Append(' ');
					num = (int)((num2 * 385859680) ^ 0x51CD97F0);
					continue;
				case 4u:
				{
					int num3;
					int num4;
					if (!PrintMembers(stringBuilder))
					{
						num3 = 524298622;
						num4 = 524298622;
					}
					else
					{
						num3 = 213719187;
						num4 = 213719187;
					}
					num = num3 ^ (int)(num2 * 431613285);
					continue;
				}
				case 1u:
					stringBuilder.Append(_003CModule_003E.smethod_5<string>(-242549343));
					num = -614616728;
					continue;
				case 0u:
					stringBuilder.Append('}');
					num = -1951603378;
					continue;
				case 3u:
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
		while (true)
		{
			int num = -58978293;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -1576608863)) % 12)
				{
				case 10u:
					builder.Append(_003CModule_003E.smethod_4<string>(-707536859));
					num = -972222490;
					continue;
				case 9u:
					builder.Append(_003CModule_003E.smethod_2<string>(1348808668));
					builder.Append((object?)GpuVendor);
					builder.Append(_003CModule_003E.smethod_4<string>(-1621699567));
					num = -390765721;
					continue;
				case 8u:
					builder.Append(NoGpu.ToString());
					builder.Append(_003CModule_003E.smethod_6<string>(1705293140));
					num = -1038181730;
					continue;
				case 7u:
					builder.Append(Started.ToString());
					builder.Append(_003CModule_003E.smethod_4<string>(1686610977));
					builder.Append(Minutes.ToString());
					num = -1419503396;
					continue;
				case 6u:
					builder.Append((object?)Gpu);
					num = (int)(num2 * 267561138) ^ -66003984;
					continue;
				case 4u:
					builder.Append(_003CModule_003E.smethod_6<string>(-982203910));
					builder.Append(HyperV.ToString());
					builder.Append(_003CModule_003E.smethod_6<string>(92794910));
					num = -1969827553;
					continue;
				case 3u:
					builder.Append(_003CModule_003E.smethod_2<string>(-570083447));
					num = -1336450175;
					continue;
				case 2u:
					builder.Append(GpuIntegrated.ToString());
					num = ((int)num2 * -893540889) ^ 0x4CB50BC0;
					continue;
				case 1u:
					builder.Append(_003CModule_003E.smethod_2<string>(930899946));
					builder.Append((object?)Renderer);
					num = -713462499;
					continue;
				case 0u:
					builder.Append(Gpu3D.ToString());
					builder.Append(_003CModule_003E.smethod_2<string>(1133470496));
					num = -2114415635;
					continue;
				case 5u:
					break;
				default:
					builder.Append(CleanEnd.ToString());
					builder.Append(_003CModule_003E.smethod_6<string>(-173440803));
					builder.Append(PubgCrashes.ToString());
					return true;
				}
				break;
			}
		}
	}

	[CompilerGenerated]
	public bool Equals(PlayRecord? other)
	{
		if ((object)this != other)
		{
			while (true)
			{
				int num = 354247236;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ 0x24D58DD5)) % 16)
					{
					case 14u:
					{
						int num5;
						int num6;
						if (!(EqualityContract == other.EqualityContract))
						{
							num5 = -1016055384;
							num6 = -1016055384;
						}
						else
						{
							num5 = -982972894;
							num6 = -982972894;
						}
						num = num5 ^ (int)(num2 * 205368590);
						continue;
					}
					case 13u:
					{
						int num15;
						int num16;
						if (EqualityComparer<string>.Default.Equals(Renderer__BackingField, other.Renderer__BackingField))
						{
							num15 = 1432916010;
							num16 = 1432916010;
						}
						else
						{
							num15 = 1458019222;
							num16 = 1458019222;
						}
						num = num15 ^ (int)(num2 * 344330338);
						continue;
					}
					case 12u:
					{
						int num7;
						int num8;
						if (!EqualityComparer<bool>.Default.Equals(NoGpu__BackingField, other.NoGpu__BackingField))
						{
							num7 = -282122996;
							num8 = -282122996;
						}
						else
						{
							num7 = -896103598;
							num8 = -896103598;
						}
						num = num7 ^ ((int)num2 * -25165024);
						continue;
					}
					case 10u:
					{
						int num25;
						int num26;
						if (!EqualityComparer<double>.Default.Equals(Minutes__BackingField, other.Minutes__BackingField))
						{
							num25 = 641503830;
							num26 = 641503830;
						}
						else
						{
							num25 = 1672215570;
							num26 = 1672215570;
						}
						num = num25 ^ (int)(num2 * 653196761);
						continue;
					}
					case 8u:
					{
						int num17;
						int num18;
						if (EqualityComparer<double>.Default.Equals(Gpu3D__BackingField, other.Gpu3D__BackingField))
						{
							num17 = -1603364127;
							num18 = -1603364127;
						}
						else
						{
							num17 = -1680048636;
							num18 = -1680048636;
						}
						num = num17 ^ (int)(num2 * 1605024701);
						continue;
					}
					case 7u:
					{
						int num21;
						int num22;
						if (EqualityComparer<bool>.Default.Equals(CleanEnd__BackingField, other.CleanEnd__BackingField))
						{
							num21 = 1164584822;
							num22 = 1164584822;
						}
						else
						{
							num21 = 436975213;
							num22 = 436975213;
						}
						num = num21 ^ ((int)num2 * -171648809);
						continue;
					}
					case 6u:
					{
						int num23;
						int num24;
						if (EqualityComparer<string>.Default.Equals(Gpu__BackingField, other.Gpu__BackingField))
						{
							num23 = 1030882347;
							num24 = 1030882347;
						}
						else
						{
							num23 = 859507238;
							num24 = 859507238;
						}
						num = num23 ^ (int)(num2 * 1021105911);
						continue;
					}
					case 5u:
					{
						int num13;
						int num14;
						if (EqualityComparer<bool>.Default.Equals(HyperV__BackingField, other.HyperV__BackingField))
						{
							num13 = 882384165;
							num14 = 882384165;
						}
						else
						{
							num13 = 801331802;
							num14 = 801331802;
						}
						num = num13 ^ (int)(num2 * 2032042526);
						continue;
					}
					case 4u:
					{
						int num9;
						int num10;
						if (!EqualityComparer<string>.Default.Equals(GpuVendor__BackingField, other.GpuVendor__BackingField))
						{
							num9 = -711693604;
							num10 = -711693604;
						}
						else
						{
							num9 = -1298967579;
							num10 = -1298967579;
						}
						num = num9 ^ (int)(num2 * 845061316);
						continue;
					}
					case 3u:
					{
						int num19;
						int num20;
						if (EqualityComparer<DateTime>.Default.Equals(Started__BackingField, other.Started__BackingField))
						{
							num19 = -212980659;
							num20 = -212980659;
						}
						else
						{
							num19 = -2048375170;
							num20 = -2048375170;
						}
						num = num19 ^ (int)(num2 * 874394630);
						continue;
					}
					case 1u:
					{
						int num11;
						int num12;
						if ((object)other != null)
						{
							num11 = -75275898;
							num12 = -75275898;
						}
						else
						{
							num11 = -1865410431;
							num12 = -1865410431;
						}
						num = num11 ^ (int)(num2 * 1167243453);
						continue;
					}
					case 0u:
					{
						int num3;
						int num4;
						if (EqualityComparer<bool>.Default.Equals(GpuIntegrated__BackingField, other.GpuIntegrated__BackingField))
						{
							num3 = -1380651139;
							num4 = -1380651139;
						}
						else
						{
							num3 = -209396980;
							num4 = -209396980;
						}
						num = num3 ^ ((int)num2 * -1894637788);
						continue;
					}
					case 11u:
						break;
					case 2u:
						return EqualityComparer<int>.Default.Equals(PubgCrashes__BackingField, other.PubgCrashes__BackingField);
					case 9u:
						return false;
					default:
						goto end_IL_0309;
					}
					break;
				}
				continue;
				end_IL_0309:
				break;
			}
		}
		return true;
	}

	[CompilerGenerated]
	private PlayRecord(PlayRecord original)
	{
		while (true)
		{
			int num = -945298758;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -889570324)) % 9)
				{
				case 8u:
					Gpu3D__BackingField = original.Gpu3D__BackingField;
					num = ((int)num2 * -640559892) ^ -1900427036;
					continue;
				case 7u:
					Started__BackingField = original.Started__BackingField;
					Minutes__BackingField = original.Minutes__BackingField;
					num = (int)((num2 * 480282388) ^ 0x18996AAD);
					continue;
				case 6u:
					GpuIntegrated__BackingField = original.GpuIntegrated__BackingField;
					num = (int)((num2 * 246680428) ^ 0x36290ABB);
					continue;
				case 5u:
					PubgCrashes__BackingField = original.PubgCrashes__BackingField;
					num = ((int)num2 * -1570827808) ^ 0x4270DD0F;
					continue;
				case 4u:
					Renderer__BackingField = original.Renderer__BackingField;
					HyperV__BackingField = original.HyperV__BackingField;
					Gpu__BackingField = original.Gpu__BackingField;
					GpuVendor__BackingField = original.GpuVendor__BackingField;
					num = ((int)num2 * -188251090) ^ -394607129;
					continue;
				case 2u:
					CleanEnd__BackingField = original.CleanEnd__BackingField;
					num = ((int)num2 * -1730305467) ^ 0x632B3F06;
					continue;
				case 1u:
					NoGpu__BackingField = original.NoGpu__BackingField;
					num = ((int)num2 * -713408438) ^ -1305785081;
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

	[CompilerGenerated]
	public void Deconstruct(out DateTime Started, out double Minutes, out string Renderer, out bool HyperV, out string Gpu, out string GpuVendor, out bool GpuIntegrated, out double Gpu3D, out bool NoGpu, out bool CleanEnd, out int PubgCrashes)
	{
		Started = this.Started;
		while (true)
		{
			int num = -991271784;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -1221810663)) % 5)
				{
				case 4u:
					PubgCrashes = this.PubgCrashes;
					num = ((int)num2 * -1090983099) ^ -2035418176;
					continue;
				case 2u:
					HyperV = this.HyperV;
					Gpu = this.Gpu;
					GpuVendor = this.GpuVendor;
					GpuIntegrated = this.GpuIntegrated;
					Gpu3D = this.Gpu3D;
					NoGpu = this.NoGpu;
					CleanEnd = this.CleanEnd;
					num = (int)(num2 * 1625050121) ^ -90210383;
					continue;
				case 1u:
					Minutes = this.Minutes;
					Renderer = this.Renderer;
					num = (int)(num2 * 704848661) ^ -762248879;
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
