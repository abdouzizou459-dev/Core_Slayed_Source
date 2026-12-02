using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace PanelLoop.Core.Tac;

public sealed record GpuAdapter(string Name, ulong Luid, int VendorId, long DedicatedMb)
{
	public bool Software => VendorId == 5140;

	public bool Integrated
	{
		get
		{
			if (!Software)
			{
				return DedicatedMb < 1024L;
			}
			return false;
		}
	}

	public string Vendor
	{
		get
		{
			int vendorId = VendorId;
			string result = default;
			while (true)
			{
				int num = -941423323;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -1435845007)) % 18)
					{
					case 17u:
						num = (int)(num2 * 761765423) ^ -1739169345;
						continue;
					case 16u:
					{
						int num11;
						int num12;
						if (vendorId != 4130)
						{
							num11 = 1487275849;
							num12 = 1487275849;
						}
						else
						{
							num11 = 1010297338;
							num12 = 1010297338;
						}
						num = num11 ^ ((int)num2 * -88377040);
						continue;
					}
					case 15u:
						num = (int)(num2 * 662779320) ^ -2089546417;
						continue;
					case 14u:
						num = (int)((num2 * 947156792) ^ 0x147F2D1A);
						continue;
					case 13u:
						num = ((int)num2 * -1155897515) ^ 0x6685E53A;
						continue;
					case 11u:
						result = _003CModule_003E.smethod_4<string>(1530564344);
						num = -634788697;
						continue;
					case 10u:
					{
						int num9;
						int num10;
						if (vendorId > 4130)
						{
							num9 = -400307345;
							num10 = -400307345;
						}
						else
						{
							num9 = -1947519652;
							num10 = -1947519652;
						}
						num = num9 ^ ((int)num2 * -1450567070);
						continue;
					}
					case 9u:
					{
						int num5;
						int num6;
						if (vendorId == 5140)
						{
							num5 = -673323761;
							num6 = -673323761;
						}
						else
						{
							num5 = -482138748;
							num6 = -482138748;
						}
						num = num5 ^ (int)(num2 * 1807517690);
						continue;
					}
					case 7u:
						num = (int)((num2 * 1787352951) ^ 0x10F0365C);
						continue;
					case 6u:
					{
						int num13;
						if (vendorId == 4318)
						{
							num = -4057917;
							num13 = -4057917;
						}
						else
						{
							num = -830210540;
							num13 = -830210540;
						}
						continue;
					}
					case 5u:
						result = _003CModule_003E.smethod_4<string>(-598795793);
						num = -634788697;
						continue;
					case 4u:
						result = _003CModule_003E.smethod_6<string>(428927521);
						num = -590667944;
						continue;
					case 3u:
					{
						int num7;
						int num8;
						if (vendorId == 32902)
						{
							num7 = -911874222;
							num8 = -911874222;
						}
						else
						{
							num7 = -115816971;
							num8 = -115816971;
						}
						num = num7 ^ (int)(num2 * 495916393);
						continue;
					}
					case 2u:
						result = _003CModule_003E.smethod_4<string>(1302023667);
						num = -1552730132;
						continue;
					case 1u:
					{
						int num3;
						int num4;
						if (vendorId == 4098)
						{
							num3 = -615352909;
							num4 = -615352909;
						}
						else
						{
							num3 = -1384028724;
							num4 = -1384028724;
						}
						num = num3 ^ ((int)num2 * -1477090891);
						continue;
					}
					case 0u:
						result = _003CModule_003E.smethod_2<string>(342154748);
						num = -1469146662;
						continue;
					case 8u:
						break;
					default:
						return result;
					}
					break;
				}
			}
		}
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_003CModule_003E.smethod_4<string>(123073260));
		while (true)
		{
			int num = -1396978304;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -1230669559)) % 5)
				{
				case 3u:
					stringBuilder.Append(_003CModule_003E.smethod_6<string>(2131187146));
					num = -830735020;
					continue;
				case 2u:
				{
					int num3;
					int num4;
					if (PrintMembers(stringBuilder))
					{
						num3 = 1737845009;
						num4 = 1737845009;
					}
					else
					{
						num3 = 508510183;
						num4 = 508510183;
					}
					num = num3 ^ (int)(num2 * 1407938731);
					continue;
				}
				case 1u:
					stringBuilder.Append(' ');
					num = (int)((num2 * 1038638352) ^ 0x54380E88);
					continue;
				case 4u:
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
		while (true)
		{
			int num = 524908869;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x39661B72)) % 9)
				{
				case 8u:
					builder.Append(Software.ToString());
					num = (int)(num2 * 529592596) ^ -993213655;
					continue;
				case 7u:
					builder.Append(_003CModule_003E.smethod_4<string>(-69220395));
					builder.Append(Integrated.ToString());
					builder.Append(_003CModule_003E.smethod_3<string>(599039097));
					builder.Append((object?)Vendor);
					num = 904398814;
					continue;
				case 6u:
					builder.Append(_003CModule_003E.smethod_5<string>(366273152));
					builder.Append(Luid.ToString());
					num = 1873778444;
					continue;
				case 5u:
					builder.Append(_003CModule_003E.smethod_6<string>(1870969173));
					num = 1182982187;
					continue;
				case 4u:
					builder.Append(_003CModule_003E.smethod_3<string>(-1853627018));
					builder.Append((object?)Name);
					num = 1964677816;
					continue;
				case 2u:
					builder.Append(VendorId.ToString());
					builder.Append(_003CModule_003E.smethod_6<string>(-545264180));
					builder.Append(DedicatedMb.ToString());
					num = 248700720;
					continue;
				case 1u:
					builder.Append(_003CModule_003E.smethod_3<string>(-797135507));
					num = 2146408638;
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
	public bool Equals(GpuAdapter? other)
	{
		if ((object)this != other)
		{
			while (true)
			{
				int num = 653204240;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ 0x390EEF71)) % 9)
					{
					case 6u:
					{
						int num5;
						int num6;
						if ((object)other == null)
						{
							num5 = 248338188;
							num6 = 248338188;
						}
						else
						{
							num5 = 435204378;
							num6 = 435204378;
						}
						num = num5 ^ ((int)num2 * -1436197895);
						continue;
					}
					case 3u:
					{
						int num9;
						int num10;
						if (EqualityComparer<int>.Default.Equals(VendorId__BackingField, other.VendorId__BackingField))
						{
							num9 = -2063621409;
							num10 = -2063621409;
						}
						else
						{
							num9 = -2106922520;
							num10 = -2106922520;
						}
						num = num9 ^ (int)(num2 * 1657815687);
						continue;
					}
					case 2u:
					{
						int num7;
						int num8;
						if (EqualityComparer<string>.Default.Equals(Name__BackingField, other.Name__BackingField))
						{
							num7 = 1261530592;
							num8 = 1261530592;
						}
						else
						{
							num7 = 1808972861;
							num8 = 1808972861;
						}
						num = num7 ^ (int)(num2 * 48365754);
						continue;
					}
					case 1u:
					{
						int num11;
						int num12;
						if (EqualityContract == other.EqualityContract)
						{
							num11 = 898152409;
							num12 = 898152409;
						}
						else
						{
							num11 = 1924558393;
							num12 = 1924558393;
						}
						num = num11 ^ (int)(num2 * 961108390);
						continue;
					}
					case 0u:
					{
						int num3;
						int num4;
						if (EqualityComparer<ulong>.Default.Equals(Luid__BackingField, other.Luid__BackingField))
						{
							num3 = -8103186;
							num4 = -8103186;
						}
						else
						{
							num3 = -1384473775;
							num4 = -1384473775;
						}
						num = num3 ^ ((int)num2 * -967893468);
						continue;
					}
					case 4u:
						break;
					case 5u:
						return false;
					case 7u:
						return EqualityComparer<long>.Default.Equals(DedicatedMb__BackingField, other.DedicatedMb__BackingField);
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
	private GpuAdapter(GpuAdapter original)
	{
		while (true)
		{
			int num = 793092892;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x54353DA9)) % 3)
				{
				case 1u:
					goto IL_0008;
				default:
					return;
				case 0u:
					break;
				case 2u:
					return;
				}
				break;
				IL_0008:
				Name__BackingField = original.Name__BackingField;
				Luid__BackingField = original.Luid__BackingField;
				VendorId__BackingField = original.VendorId__BackingField;
				DedicatedMb__BackingField = original.DedicatedMb__BackingField;
				num = ((int)num2 * -284601100) ^ 0x566F2395;
			}
		}
	}

	[CompilerGenerated]
	public void Deconstruct(out string Name, out ulong Luid, out int VendorId, out long DedicatedMb)
	{
		Name = this.Name;
		Luid = this.Luid;
		while (true)
		{
			int num = -1403934885;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -1631308937)) % 3)
				{
				case 1u:
					goto IL_0012;
				case 0u:
					break;
				default:
					DedicatedMb = this.DedicatedMb;
					return;
				}
				break;
				IL_0012:
				VendorId = this.VendorId;
				num = ((int)num2 * -1982769358) ^ -1822717220;
			}
		}
	}
}
