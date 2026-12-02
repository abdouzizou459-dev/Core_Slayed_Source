using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;

namespace PanelLoop.Core.Tac;

public sealed record GpuUse(GpuAdapter? Adapter, double ThreeD, int Samples, IReadOnlyList<GpuAdapter> All)
{
	public bool Measured => Samples > 0;

	public bool NoGpu
	{
		get
		{
			if (Measured)
			{
				while (true)
				{
					int num = 1906902799;
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)(num ^ 0x3E46F31C)) % 6)
						{
						case 5u:
						{
							int num5;
							int num6;
							if ((object)Adapter == null)
							{
								num5 = 504653777;
								num6 = 504653777;
							}
							else
							{
								num5 = 1019833870;
								num6 = 1019833870;
							}
							num = num5 ^ (int)(num2 * 779655844);
							continue;
						}
						case 2u:
						{
							int num3;
							int num4;
							if (!Adapter.Software)
							{
								num3 = 1944252319;
								num4 = 1944252319;
							}
							else
							{
								num3 = 987878139;
								num4 = 987878139;
							}
							num = num3 ^ ((int)num2 * -1294130787);
							continue;
						}
						case 0u:
							break;
						case 1u:
							return ThreeD < 0.5;
						case 3u:
							return true;
						default:
							goto end_IL_008b;
						}
						break;
					}
					continue;
					end_IL_008b:
					break;
				}
			}
			return false;
		}
	}

	public bool OnIntegratedWithCardAvailable
	{
		get
		{
			if (Measured)
			{
				GpuAdapter adapter = default;
				while (true)
				{
					int num = -1377500079;
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)(num ^ -871994073)) % 6)
						{
						case 5u:
						{
							int num3;
							int num4;
							if (adapter.Integrated)
							{
								num3 = -1127223430;
								num4 = -1127223430;
							}
							else
							{
								num3 = -1799810055;
								num4 = -1799810055;
							}
							num = num3 ^ (int)(num2 * 706993498);
							continue;
						}
						case 4u:
							adapter = Adapter;
							num = ((int)num2 * -1437874511) ^ 0x13639CF9;
							continue;
						case 2u:
						{
							int num5;
							int num6;
							if ((object)adapter != null)
							{
								num5 = -1798350862;
								num6 = -1798350862;
							}
							else
							{
								num5 = -1831686037;
								num6 = -1831686037;
							}
							num = num5 ^ (int)(num2 * 1102783354);
							continue;
						}
						case 3u:
							break;
						case 1u:
							return All.Any((GpuAdapter a) => !a.Integrated && !a.Software);
						default:
							goto end_IL_009a;
						}
						break;
					}
					continue;
					end_IL_009a:
					break;
				}
			}
			return false;
		}
	}

	public string Summary
	{
		get
		{
			if (Measured)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = default;
				while (true)
				{
					int num = -1311867919;
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)(num ^ -677053470)) % 9)
						{
						case 7u:
						{
							int num3;
							int num4;
							if (!NoGpu)
							{
								num3 = -1756707941;
								num4 = -1756707941;
							}
							else
							{
								num3 = -1921109833;
								num4 = -1921109833;
							}
							num = num3 ^ ((int)num2 * -456642792);
							continue;
						}
						case 6u:
							defaultInterpolatedStringHandler.AppendFormatted(ThreeD, _003CModule_003E.smethod_4<string>(-1476711479));
							num = -961939333;
							continue;
						case 5u:
							defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(7, 2);
							defaultInterpolatedStringHandler.AppendFormatted(Adapter.Name);
							num = (int)(num2 * 1264277192) ^ -1617973438;
							continue;
						case 4u:
							defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_3<string>(1231388197));
							num = -1182868467;
							continue;
						case 3u:
							defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_6<string>(1860913205));
							num = -229209881;
							continue;
						case 2u:
							break;
						case 0u:
							return defaultInterpolatedStringHandler.ToStringAndClear();
						case 8u:
							return _003CModule_003E.smethod_2<string>(-662371235);
						default:
							goto end_IL_00e5;
						}
						break;
					}
					continue;
					end_IL_00e5:
					break;
				}
			}
			return _003CModule_003E.smethod_3<string>(1428602803);
		}
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		while (true)
		{
			int num = 1807673589;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x606160FC)) % 7)
				{
				case 6u:
					stringBuilder.Append(' ');
					num = (int)(num2 * 1167543791) ^ -1206820874;
					continue;
				case 3u:
				{
					int num3;
					int num4;
					if (PrintMembers(stringBuilder))
					{
						num3 = -705980565;
						num4 = -705980565;
					}
					else
					{
						num3 = -53722161;
						num4 = -53722161;
					}
					num = num3 ^ ((int)num2 * -1240953263);
					continue;
				}
				case 2u:
					stringBuilder.Append(_003CModule_003E.smethod_4<string>(-490054727));
					num = 1732342074;
					continue;
				case 1u:
					stringBuilder.Append(_003CModule_003E.smethod_2<string>(1779300031));
					num = 1638161006;
					continue;
				case 0u:
					stringBuilder.Append('}');
					num = 445907142;
					continue;
				case 5u:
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
		builder.Append(_003CModule_003E.smethod_3<string>(163904603));
		while (true)
		{
			int num = -1153067328;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -109996855)) % 10)
				{
				case 9u:
					builder.Append(Adapter);
					num = (int)(num2 * 819773884) ^ -1007316443;
					continue;
				case 8u:
					builder.Append(Measured.ToString());
					num = (int)((num2 * 1042755768) ^ 0x4D8A8D5A);
					continue;
				case 5u:
					builder.Append(ThreeD.ToString());
					builder.Append(_003CModule_003E.smethod_2<string>(-602973980));
					builder.Append(Samples.ToString());
					num = -1885998393;
					continue;
				case 4u:
					builder.Append(_003CModule_003E.smethod_2<string>(-198804358));
					builder.Append((object?)Summary);
					num = -1994425428;
					continue;
				case 3u:
					builder.Append(All);
					builder.Append(_003CModule_003E.smethod_2<string>(-1669025155));
					num = -2070832203;
					continue;
				case 2u:
					builder.Append(_003CModule_003E.smethod_4<string>(-1175676758));
					num = -851702112;
					continue;
				case 1u:
					builder.Append(_003CModule_003E.smethod_2<string>(1133470496));
					builder.Append(NoGpu.ToString());
					builder.Append(_003CModule_003E.smethod_3<string>(-2102538989));
					builder.Append(OnIntegratedWithCardAvailable.ToString());
					num = -841204811;
					continue;
				case 0u:
					builder.Append(_003CModule_003E.smethod_5<string>(939354050));
					num = -222198482;
					continue;
				case 6u:
					break;
				default:
					return true;
				}
				break;
			}
		}
	}

	[CompilerGenerated]
	public bool Equals(GpuUse? other)
	{
		if ((object)this != other)
		{
			while (true)
			{
				int num = -508117479;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -1124017764)) % 9)
					{
					case 7u:
					{
						int num5;
						int num6;
						if (EqualityComparer<GpuAdapter>.Default.Equals(Adapter__BackingField, other.Adapter__BackingField))
						{
							num5 = -287025408;
							num6 = -287025408;
						}
						else
						{
							num5 = -1484197574;
							num6 = -1484197574;
						}
						num = num5 ^ ((int)num2 * -1862652701);
						continue;
					}
					case 6u:
					{
						int num9;
						int num10;
						if (EqualityContract == other.EqualityContract)
						{
							num9 = -308685576;
							num10 = -308685576;
						}
						else
						{
							num9 = -413902322;
							num10 = -413902322;
						}
						num = num9 ^ ((int)num2 * -2086743642);
						continue;
					}
					case 3u:
					{
						int num7;
						int num8;
						if ((object)other == null)
						{
							num7 = 348670459;
							num8 = 348670459;
						}
						else
						{
							num7 = 453003743;
							num8 = 453003743;
						}
						num = num7 ^ (int)(num2 * 63875509);
						continue;
					}
					case 1u:
					{
						int num11;
						int num12;
						if (EqualityComparer<int>.Default.Equals(Samples__BackingField, other.Samples__BackingField))
						{
							num11 = 154658463;
							num12 = 154658463;
						}
						else
						{
							num11 = 1970485173;
							num12 = 1970485173;
						}
						num = num11 ^ ((int)num2 * -1183886277);
						continue;
					}
					case 0u:
					{
						int num3;
						int num4;
						if (!EqualityComparer<double>.Default.Equals(ThreeD__BackingField, other.ThreeD__BackingField))
						{
							num3 = 726852410;
							num4 = 726852410;
						}
						else
						{
							num3 = 1218507313;
							num4 = 1218507313;
						}
						num = num3 ^ ((int)num2 * -1933551894);
						continue;
					}
					case 8u:
						break;
					case 2u:
						return false;
					case 5u:
						return EqualityComparer<IReadOnlyList<GpuAdapter>>.Default.Equals(All__BackingField, other.All__BackingField);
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
	public void Deconstruct(out GpuAdapter? Adapter, out double ThreeD, out int Samples, out IReadOnlyList<GpuAdapter> All)
	{
		Adapter = this.Adapter;
		ThreeD = this.ThreeD;
		while (true)
		{
			int num = -608002207;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -113721461)) % 4)
				{
				case 2u:
					Samples = this.Samples;
					num = ((int)num2 * -970448821) ^ 0x2C4DC47C;
					continue;
				case 1u:
					All = this.All;
					num = ((int)num2 * -1757799989) ^ -1045592893;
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
