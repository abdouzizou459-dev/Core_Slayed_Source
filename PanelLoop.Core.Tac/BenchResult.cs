using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;

namespace PanelLoop.Core.Tac;

public sealed record BenchResult(int Id, string When, double Seconds, int Frames, double Avg, double Low1, double Low01, double Min, double Max, double FrameTime, int Cpu, int Gpu, string Engine, string Scaler)
{
	public string Summary()
	{
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(60, 6);
		while (true)
		{
			int num = -1429253559;
			while (true)
			{
				switch ((uint)(num ^ -482339514) % 9u)
				{
				case 7u:
				{
					defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_6<string>(-1639385180));
					string value2;
					if (Cpu < 0)
					{
						value2 = _003CModule_003E.smethod_4<string>(306152754);
					}
					else
					{
						DefaultInterpolatedStringHandler defaultInterpolatedStringHandler3 = new DefaultInterpolatedStringHandler(1, 1);
						defaultInterpolatedStringHandler3.AppendFormatted(Cpu);
						defaultInterpolatedStringHandler3.AppendLiteral(_003CModule_003E.smethod_6<string>(1860913205));
						value2 = defaultInterpolatedStringHandler3.ToStringAndClear();
					}
					defaultInterpolatedStringHandler.AppendFormatted(value2);
					num = -1007133922;
					continue;
				}
				case 6u:
					defaultInterpolatedStringHandler.AppendFormatted(Avg, _003CModule_003E.smethod_5<string>(279936685));
					num = -1615171516;
					continue;
				case 5u:
					defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_4<string>(-451963321));
					num = -1851032591;
					continue;
				case 4u:
					defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_6<string>(510612460));
					defaultInterpolatedStringHandler.AppendFormatted(Low01, _003CModule_003E.smethod_4<string>(-1476711479));
					defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_2<string>(-1712370392));
					defaultInterpolatedStringHandler.AppendFormatted(FrameTime, _003CModule_003E.smethod_6<string>(1388777587));
					num = -546774437;
					continue;
				case 3u:
					defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_4<string>(-1402373051));
					defaultInterpolatedStringHandler.AppendFormatted(Low1, _003CModule_003E.smethod_3<string>(-316615452));
					num = -1658586330;
					continue;
				case 2u:
				{
					string value;
					if (Gpu < 0)
					{
						value = _003CModule_003E.smethod_6<string>(776848173);
					}
					else
					{
						DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(1, 1);
						defaultInterpolatedStringHandler2.AppendFormatted(Gpu);
						defaultInterpolatedStringHandler2.AppendLiteral(_003CModule_003E.smethod_4<string>(-1813993222));
						value = defaultInterpolatedStringHandler2.ToStringAndClear();
					}
					defaultInterpolatedStringHandler.AppendFormatted(value);
					num = -590385608;
					continue;
				}
				case 1u:
					defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_6<string>(-1900592909));
					num = -1431610491;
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

	public string Setup()
	{
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(8, 4);
		defaultInterpolatedStringHandler.AppendFormatted(Pretty(Engine));
		while (true)
		{
			int num = 1143834435;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x10C2A96C)) % 6)
				{
				case 5u:
					defaultInterpolatedStringHandler.AppendFormatted((Scaler.Length > 0) ? (_003CModule_003E.smethod_6<string>(423157220) + Pretty(Scaler)) : "");
					num = 1259215731;
					continue;
				case 4u:
					defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_3<string>(91854597));
					num = 1517110672;
					continue;
				case 3u:
					defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_3<string>(425011590));
					defaultInterpolatedStringHandler.AppendFormatted(Seconds, _003CModule_003E.smethod_2<string>(-235950765));
					num = 373682410;
					continue;
				case 2u:
					defaultInterpolatedStringHandler.AppendFormatted(When);
					num = (int)((num2 * 1848304361) ^ 0x3A162795);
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

	private static string Pretty(string s)
	{
		if (s.Length != 0)
		{
			return string.Join(' ', s.Split(' ', StringSplitOptions.RemoveEmptyEntries).Select((string w) =>
			{
				if (w.Length <= 3)
				{
					goto IL_0036;
				}
				goto IL_005e;
				IL_0036:
				int num = -595252051;
				goto IL_003b;
				IL_003b:
				char reference = default;
				while (true)
				{
					switch ((uint)(num ^ -359346600) % 5u)
					{
					case 2u:
						break;
					case 0u:
						goto end_IL_003b;
					case 1u:
						goto IL_005e;
					default:
						return w;
					case 4u:
						return string.Concat(new ReadOnlySpan<char>(in reference), w.Substring(1).ToLowerInvariant());
					}
					int num2;
					if (!(w != _003CModule_003E.smethod_2<string>(-2044375137)))
					{
						num = -1859736071;
						num2 = -1859736071;
					}
					else
					{
						num = -1354164803;
						num2 = -1354164803;
					}
					continue;
					end_IL_003b:
					break;
				}
				goto IL_0036;
				IL_005e:
				reference = char.ToUpperInvariant(w[0]);
				num = -273168575;
				goto IL_003b;
			})).Replace(_003CModule_003E.smethod_6<string>(1053139854), _003CModule_003E.smethod_5<string>(912426886)).Replace(_003CModule_003E.smethod_2<string>(-1894818031), _003CModule_003E.smethod_6<string>(916394530))
				.Replace(_003CModule_003E.smethod_3<string>(-1542239895), _003CModule_003E.smethod_2<string>(-1373010358));
		}
		return s;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_003CModule_003E.smethod_5<string>(-106101871));
		while (true)
		{
			int num = 1571319890;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x7E7FE2E5)) % 5)
				{
				case 4u:
					stringBuilder.Append(_003CModule_003E.smethod_6<string>(2131187146));
					num = 786374285;
					continue;
				case 2u:
					stringBuilder.Append(' ');
					num = (int)((num2 * 688910694) ^ 0x8CA3630);
					continue;
				case 1u:
				{
					int num3;
					int num4;
					if (!PrintMembers(stringBuilder))
					{
						num3 = -634572786;
						num4 = -634572786;
					}
					else
					{
						num3 = -461225240;
						num4 = -461225240;
					}
					num = num3 ^ ((int)num2 * -1914248010);
					continue;
				}
				case 0u:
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
			int num = -1670472286;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -2123442483)) % 19)
				{
				case 18u:
					builder.Append(Id.ToString());
					num = ((int)num2 * -512892235) ^ 0x9580B8E;
					continue;
				case 17u:
					builder.Append(_003CModule_003E.smethod_2<string>(-1191534197));
					builder.Append((object?)Scaler);
					num = -1106906262;
					continue;
				case 16u:
					builder.Append(_003CModule_003E.smethod_2<string>(725229981));
					builder.Append(Low1.ToString());
					num = -639782975;
					continue;
				case 15u:
					builder.Append(_003CModule_003E.smethod_4<string>(-114681578));
					num = -1236935756;
					continue;
				case 14u:
					builder.Append(Gpu.ToString());
					num = ((int)num2 * -762795607) ^ 0xFF8BD76;
					continue;
				case 12u:
					builder.Append((object?)Engine);
					num = (int)((num2 * 1210683428) ^ 0x62D690B1);
					continue;
				case 10u:
					builder.Append(_003CModule_003E.smethod_6<string>(740167651));
					num = -716039424;
					continue;
				case 9u:
					builder.Append(_003CModule_003E.smethod_4<string>(1593844227));
					num = -1719007446;
					continue;
				case 8u:
					builder.Append(_003CModule_003E.smethod_4<string>(-2115027943));
					num = -838138059;
					continue;
				case 7u:
					builder.Append(Cpu.ToString());
					num = (int)((num2 * 1441267454) ^ 0x79323DD6);
					continue;
				case 6u:
					builder.Append(Avg.ToString());
					num = (int)(num2 * 1553553274) ^ -6770684;
					continue;
				case 5u:
					builder.Append(_003CModule_003E.smethod_3<string>(137240158));
					builder.Append(Min.ToString());
					builder.Append(_003CModule_003E.smethod_5<string>(1112630868));
					builder.Append(Max.ToString());
					num = -1035598683;
					continue;
				case 4u:
					builder.Append(_003CModule_003E.smethod_4<string>(-1522172662));
					num = -197630644;
					continue;
				case 3u:
					builder.Append(_003CModule_003E.smethod_6<string>(1027999934));
					builder.Append(FrameTime.ToString());
					builder.Append(_003CModule_003E.smethod_6<string>(1294235647));
					num = -186567217;
					continue;
				case 2u:
					builder.Append((object?)When);
					builder.Append(_003CModule_003E.smethod_2<string>(-1650845200));
					builder.Append(Seconds.ToString());
					builder.Append(_003CModule_003E.smethod_5<string>(1478625022));
					builder.Append(Frames.ToString());
					num = -270110193;
					continue;
				case 1u:
					builder.Append(_003CModule_003E.smethod_3<string>(1837072852));
					num = -168680139;
					continue;
				case 0u:
					builder.Append(Low01.ToString());
					num = (int)((num2 * 2039989091) ^ 0x2A6F8A6F);
					continue;
				case 11u:
					break;
				default:
					return true;
				}
				break;
			}
		}
	}

	[CompilerGenerated]
	public bool Equals(BenchResult? other)
	{
		if ((object)this != other)
		{
			while (true)
			{
				int num = -1696655162;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -1224564807)) % 19)
					{
					case 18u:
					{
						int num29;
						int num30;
						if (!EqualityComparer<int>.Default.Equals(Id__BackingField, other.Id__BackingField))
						{
							num29 = -841631629;
							num30 = -841631629;
						}
						else
						{
							num29 = -514040223;
							num30 = -514040223;
						}
						num = num29 ^ (int)(num2 * 706506970);
						continue;
					}
					case 17u:
					{
						int num17;
						int num18;
						if (!EqualityComparer<double>.Default.Equals(Seconds__BackingField, other.Seconds__BackingField))
						{
							num17 = -1056201863;
							num18 = -1056201863;
						}
						else
						{
							num17 = -564726994;
							num18 = -564726994;
						}
						num = num17 ^ ((int)num2 * -1168704016);
						continue;
					}
					case 16u:
					{
						int num31;
						int num32;
						if (!EqualityComparer<int>.Default.Equals(Gpu__BackingField, other.Gpu__BackingField))
						{
							num31 = -1455765913;
							num32 = -1455765913;
						}
						else
						{
							num31 = -1070948912;
							num32 = -1070948912;
						}
						num = num31 ^ (int)(num2 * 656077394);
						continue;
					}
					case 15u:
					{
						int num23;
						int num24;
						if (!EqualityComparer<double>.Default.Equals(Low1__BackingField, other.Low1__BackingField))
						{
							num23 = 1654903347;
							num24 = 1654903347;
						}
						else
						{
							num23 = 1285117098;
							num24 = 1285117098;
						}
						num = num23 ^ ((int)num2 * -578854870);
						continue;
					}
					case 14u:
					{
						int num13;
						int num14;
						if (!EqualityComparer<double>.Default.Equals(Low01__BackingField, other.Low01__BackingField))
						{
							num13 = -607838799;
							num14 = -607838799;
						}
						else
						{
							num13 = -622535698;
							num14 = -622535698;
						}
						num = num13 ^ ((int)num2 * -2061224664);
						continue;
					}
					case 13u:
					{
						int num25;
						int num26;
						if (EqualityComparer<string>.Default.Equals(When__BackingField, other.When__BackingField))
						{
							num25 = -2142231043;
							num26 = -2142231043;
						}
						else
						{
							num25 = -1926250573;
							num26 = -1926250573;
						}
						num = num25 ^ (int)(num2 * 700483549);
						continue;
					}
					case 12u:
					{
						int num21;
						int num22;
						if (!EqualityComparer<string>.Default.Equals(Engine__BackingField, other.Engine__BackingField))
						{
							num21 = 2084690583;
							num22 = 2084690583;
						}
						else
						{
							num21 = 1432061119;
							num22 = 1432061119;
						}
						num = num21 ^ ((int)num2 * -1983997726);
						continue;
					}
					case 11u:
					{
						int num7;
						int num8;
						if (!(EqualityContract == other.EqualityContract))
						{
							num7 = -1898782018;
							num8 = -1898782018;
						}
						else
						{
							num7 = -155058921;
							num8 = -155058921;
						}
						num = num7 ^ (int)(num2 * 1945339193);
						continue;
					}
					case 9u:
					{
						int num9;
						int num10;
						if (!EqualityComparer<int>.Default.Equals(Frames__BackingField, other.Frames__BackingField))
						{
							num9 = 1654154267;
							num10 = 1654154267;
						}
						else
						{
							num9 = 1481105170;
							num10 = 1481105170;
						}
						num = num9 ^ (int)(num2 * 810898382);
						continue;
					}
					case 8u:
					{
						int num15;
						int num16;
						if (EqualityComparer<double>.Default.Equals(Min__BackingField, other.Min__BackingField))
						{
							num15 = -1761224998;
							num16 = -1761224998;
						}
						else
						{
							num15 = -950065149;
							num16 = -950065149;
						}
						num = num15 ^ (int)(num2 * 874138662);
						continue;
					}
					case 7u:
					{
						int num5;
						int num6;
						if ((object)other == null)
						{
							num5 = -118514074;
							num6 = -118514074;
						}
						else
						{
							num5 = -2052066151;
							num6 = -2052066151;
						}
						num = num5 ^ (int)(num2 * 28857153);
						continue;
					}
					case 5u:
					{
						int num27;
						int num28;
						if (!EqualityComparer<int>.Default.Equals(Cpu__BackingField, other.Cpu__BackingField))
						{
							num27 = -77032135;
							num28 = -77032135;
						}
						else
						{
							num27 = -654956834;
							num28 = -654956834;
						}
						num = num27 ^ ((int)num2 * -138345204);
						continue;
					}
					case 4u:
					{
						int num19;
						int num20;
						if (EqualityComparer<double>.Default.Equals(FrameTime__BackingField, other.FrameTime__BackingField))
						{
							num19 = 1490268481;
							num20 = 1490268481;
						}
						else
						{
							num19 = 934153193;
							num20 = 934153193;
						}
						num = num19 ^ (int)(num2 * 1756770000);
						continue;
					}
					case 3u:
					{
						int num11;
						int num12;
						if (!EqualityComparer<double>.Default.Equals(Max__BackingField, other.Max__BackingField))
						{
							num11 = -538347625;
							num12 = -538347625;
						}
						else
						{
							num11 = -1602632624;
							num12 = -1602632624;
						}
						num = num11 ^ ((int)num2 * -96750018);
						continue;
					}
					case 1u:
					{
						int num3;
						int num4;
						if (!EqualityComparer<double>.Default.Equals(Avg__BackingField, other.Avg__BackingField))
						{
							num3 = -1211611182;
							num4 = -1211611182;
						}
						else
						{
							num3 = -2061508205;
							num4 = -2061508205;
						}
						num = num3 ^ (int)(num2 * 2037274707);
						continue;
					}
					case 6u:
						break;
					case 0u:
						return EqualityComparer<string>.Default.Equals(Scaler__BackingField, other.Scaler__BackingField);
					case 2u:
						return false;
					default:
						goto end_IL_03c9;
					}
					break;
				}
				continue;
				end_IL_03c9:
				break;
			}
		}
		return true;
	}

	[CompilerGenerated]
	private BenchResult(BenchResult original)
	{
		while (true)
		{
			int num = 2062114401;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x4AE6B861)) % 10)
				{
				case 9u:
					Cpu__BackingField = original.Cpu__BackingField;
					num = ((int)num2 * -1717955852) ^ 0x9D84B6;
					continue;
				case 8u:
					Id__BackingField = original.Id__BackingField;
					num = (int)((num2 * 12318033) ^ 0x75025F50);
					continue;
				case 7u:
					FrameTime__BackingField = original.FrameTime__BackingField;
					num = ((int)num2 * -1184061729) ^ -888160575;
					continue;
				case 6u:
					Avg__BackingField = original.Avg__BackingField;
					Low1__BackingField = original.Low1__BackingField;
					Low01__BackingField = original.Low01__BackingField;
					Min__BackingField = original.Min__BackingField;
					num = ((int)num2 * -299600633) ^ 0x65FA005;
					continue;
				case 5u:
					Gpu__BackingField = original.Gpu__BackingField;
					num = (int)(num2 * 1104166425) ^ -2119241202;
					continue;
				case 4u:
					Max__BackingField = original.Max__BackingField;
					num = ((int)num2 * -1611709382) ^ 0x21FF77F2;
					continue;
				case 2u:
					Engine__BackingField = original.Engine__BackingField;
					Scaler__BackingField = original.Scaler__BackingField;
					num = ((int)num2 * -290838505) ^ -13972723;
					continue;
				case 1u:
					When__BackingField = original.When__BackingField;
					Seconds__BackingField = original.Seconds__BackingField;
					Frames__BackingField = original.Frames__BackingField;
					num = (int)((num2 * 508797273) ^ 0x310EE58E);
					continue;
				default:
					return;
				case 3u:
					break;
				case 0u:
					return;
				}
				break;
			}
		}
	}

	[CompilerGenerated]
	public void Deconstruct(out int Id, out string When, out double Seconds, out int Frames, out double Avg, out double Low1, out double Low01, out double Min, out double Max, out double FrameTime, out int Cpu, out int Gpu, out string Engine, out string Scaler)
	{
		Id = this.Id;
		while (true)
		{
			int num = -1604765754;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -750855065)) % 6)
				{
				case 5u:
					When = this.When;
					Seconds = this.Seconds;
					Frames = this.Frames;
					Avg = this.Avg;
					num = (int)(num2 * 1587527890) ^ -1041047397;
					continue;
				case 2u:
					Low01 = this.Low01;
					Min = this.Min;
					Max = this.Max;
					FrameTime = this.FrameTime;
					Cpu = this.Cpu;
					Gpu = this.Gpu;
					num = (int)((num2 * 176018812) ^ 0x100AF34);
					continue;
				case 1u:
					Engine = this.Engine;
					Scaler = this.Scaler;
					num = ((int)num2 * -1437517654) ^ 0x44853FD7;
					continue;
				case 0u:
					Low1 = this.Low1;
					num = ((int)num2 * -513240319) ^ -1610107479;
					continue;
				default:
					return;
				case 3u:
					break;
				case 4u:
					return;
				}
				break;
			}
		}
	}
}
