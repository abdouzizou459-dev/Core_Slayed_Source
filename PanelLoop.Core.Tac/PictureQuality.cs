using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace PanelLoop.Core.Tac;

public sealed record PictureQuality(int Aniso, int Sharpen, bool Fxaa, int VSync, int Upscale = 0, bool Overlay = false, int OverlayPos = 0, int OverlaySize = 100, int Bench = 0)
{
	public static readonly PictureQuality Tac = new PictureQuality(1, 0, Fxaa: false, -1);

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_003CModule_003E.smethod_5<string>(-1183436047));
		while (true)
		{
			int num = -1545919716;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -540022163)) % 6)
				{
				case 5u:
					stringBuilder.Append(_003CModule_003E.smethod_3<string>(-60188744));
					num = -1770983404;
					continue;
				case 4u:
					stringBuilder.Append('}');
					num = -560979837;
					continue;
				case 3u:
				{
					int num3;
					int num4;
					if (PrintMembers(stringBuilder))
					{
						num3 = -2110032012;
						num4 = -2110032012;
					}
					else
					{
						num3 = -1653274517;
						num4 = -1653274517;
					}
					num = num3 ^ (int)(num2 * 1828767308);
					continue;
				}
				case 1u:
					stringBuilder.Append(' ');
					num = ((int)num2 * -2097192610) ^ -280449167;
					continue;
				case 0u:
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
			int num = -445746446;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -900742546)) % 16)
				{
				case 15u:
					builder.Append(_003CModule_003E.smethod_6<string>(-1202445450));
					builder.Append(Fxaa.ToString());
					num = -112991861;
					continue;
				case 14u:
					builder.Append(Overlay.ToString());
					num = (int)(num2 * 939165937) ^ -2027333037;
					continue;
				case 13u:
					builder.Append(Upscale.ToString());
					num = (int)(num2 * 358233156) ^ -638176040;
					continue;
				case 12u:
					builder.Append(_003CModule_003E.smethod_5<string>(-158024528));
					num = -1248146066;
					continue;
				case 11u:
					builder.Append(_003CModule_003E.smethod_5<string>(-64805299));
					num = -722798957;
					continue;
				case 10u:
					builder.Append(OverlaySize.ToString());
					num = ((int)num2 * -1008830143) ^ -2133033451;
					continue;
				case 8u:
					builder.Append(_003CModule_003E.smethod_3<string>(-1861570347));
					num = -984190476;
					continue;
				case 6u:
					builder.Append(Sharpen.ToString());
					num = ((int)num2 * -259183493) ^ -1283171373;
					continue;
				case 5u:
					builder.Append(_003CModule_003E.smethod_2<string>(997837471));
					builder.Append(VSync.ToString());
					num = -254669579;
					continue;
				case 4u:
					builder.Append(_003CModule_003E.smethod_4<string>(-764056587));
					num = -920014040;
					continue;
				case 3u:
					builder.Append(_003CModule_003E.smethod_3<string>(622440492));
					builder.Append(OverlayPos.ToString());
					num = -1098497082;
					continue;
				case 2u:
					builder.Append(_003CModule_003E.smethod_5<string>(1053825449));
					num = -98927856;
					continue;
				case 1u:
					builder.Append(_003CModule_003E.smethod_4<string>(-2135300649));
					num = -1775175863;
					continue;
				case 0u:
					builder.Append(Aniso.ToString());
					num = (int)(num2 * 666872740) ^ -538370806;
					continue;
				case 9u:
					break;
				default:
					builder.Append(Bench.ToString());
					return true;
				}
				break;
			}
		}
	}

	[CompilerGenerated]
	public bool Equals(PictureQuality? other)
	{
		if ((object)this != other)
		{
			while (true)
			{
				int num = -1374654743;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -2100057974)) % 14)
					{
					case 13u:
					{
						int num13;
						int num14;
						if (!(EqualityContract == other.EqualityContract))
						{
							num13 = -304925450;
							num14 = -304925450;
						}
						else
						{
							num13 = -710817455;
							num14 = -710817455;
						}
						num = num13 ^ ((int)num2 * -433729104);
						continue;
					}
					case 12u:
					{
						int num21;
						int num22;
						if (!EqualityComparer<int>.Default.Equals(VSync__BackingField, other.VSync__BackingField))
						{
							num21 = -1812403168;
							num22 = -1812403168;
						}
						else
						{
							num21 = -941029663;
							num22 = -941029663;
						}
						num = num21 ^ (int)(num2 * 793827089);
						continue;
					}
					case 11u:
					{
						int num15;
						int num16;
						if (!EqualityComparer<int>.Default.Equals(Aniso__BackingField, other.Aniso__BackingField))
						{
							num15 = -990257418;
							num16 = -990257418;
						}
						else
						{
							num15 = -2092388403;
							num16 = -2092388403;
						}
						num = num15 ^ (int)(num2 * 50896272);
						continue;
					}
					case 9u:
					{
						int num9;
						int num10;
						if ((object)other == null)
						{
							num9 = 1814451578;
							num10 = 1814451578;
						}
						else
						{
							num9 = 636997087;
							num10 = 636997087;
						}
						num = num9 ^ (int)(num2 * 710279956);
						continue;
					}
					case 8u:
					{
						int num17;
						int num18;
						if (!EqualityComparer<bool>.Default.Equals(Overlay__BackingField, other.Overlay__BackingField))
						{
							num17 = 711653770;
							num18 = 711653770;
						}
						else
						{
							num17 = 187609697;
							num18 = 187609697;
						}
						num = num17 ^ (int)(num2 * 899665073);
						continue;
					}
					case 7u:
					{
						int num5;
						int num6;
						if (EqualityComparer<int>.Default.Equals(Sharpen__BackingField, other.Sharpen__BackingField))
						{
							num5 = 1706273067;
							num6 = 1706273067;
						}
						else
						{
							num5 = 1594093331;
							num6 = 1594093331;
						}
						num = num5 ^ ((int)num2 * -475393517);
						continue;
					}
					case 6u:
					{
						int num7;
						int num8;
						if (EqualityComparer<bool>.Default.Equals(Fxaa__BackingField, other.Fxaa__BackingField))
						{
							num7 = 1609603100;
							num8 = 1609603100;
						}
						else
						{
							num7 = 1543389910;
							num8 = 1543389910;
						}
						num = num7 ^ (int)(num2 * 1873141908);
						continue;
					}
					case 5u:
					{
						int num19;
						int num20;
						if (!EqualityComparer<int>.Default.Equals(Upscale__BackingField, other.Upscale__BackingField))
						{
							num19 = -2147042652;
							num20 = -2147042652;
						}
						else
						{
							num19 = -2112633884;
							num20 = -2112633884;
						}
						num = num19 ^ ((int)num2 * -625503382);
						continue;
					}
					case 3u:
					{
						int num11;
						int num12;
						if (!EqualityComparer<int>.Default.Equals(OverlaySize__BackingField, other.OverlaySize__BackingField))
						{
							num11 = -226822496;
							num12 = -226822496;
						}
						else
						{
							num11 = -1259126078;
							num12 = -1259126078;
						}
						num = num11 ^ ((int)num2 * -566291694);
						continue;
					}
					case 1u:
					{
						int num3;
						int num4;
						if (!EqualityComparer<int>.Default.Equals(OverlayPos__BackingField, other.OverlayPos__BackingField))
						{
							num3 = -1677748932;
							num4 = -1677748932;
						}
						else
						{
							num3 = -443395541;
							num4 = -443395541;
						}
						num = num3 ^ ((int)num2 * -944670602);
						continue;
					}
					case 2u:
						break;
					case 0u:
						return false;
					case 10u:
						return EqualityComparer<int>.Default.Equals(Bench__BackingField, other.Bench__BackingField);
					default:
						goto end_IL_0289;
					}
					break;
				}
				continue;
				end_IL_0289:
				break;
			}
		}
		return true;
	}

	[CompilerGenerated]
	private PictureQuality(PictureQuality original)
	{
		while (true)
		{
			int num = 1585885226;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x77DD79C0)) % 8)
				{
				case 5u:
					OverlayPos__BackingField = original.OverlayPos__BackingField;
					OverlaySize__BackingField = original.OverlaySize__BackingField;
					Bench__BackingField = original.Bench__BackingField;
					num = (int)(num2 * 1178972116) ^ -602847134;
					continue;
				case 4u:
					Upscale__BackingField = original.Upscale__BackingField;
					num = (int)(num2 * 1029831466) ^ -1123058024;
					continue;
				case 3u:
					VSync__BackingField = original.VSync__BackingField;
					num = (int)(num2 * 873446903) ^ -629565559;
					continue;
				case 2u:
					Aniso__BackingField = original.Aniso__BackingField;
					Sharpen__BackingField = original.Sharpen__BackingField;
					num = ((int)num2 * -2062340151) ^ -2136307157;
					continue;
				case 1u:
					Fxaa__BackingField = original.Fxaa__BackingField;
					num = (int)((num2 * 822567429) ^ 0xC3401FE);
					continue;
				case 0u:
					Overlay__BackingField = original.Overlay__BackingField;
					num = ((int)num2 * -1752862403) ^ -1086104595;
					continue;
				default:
					return;
				case 7u:
					break;
				case 6u:
					return;
				}
				break;
			}
		}
	}

	[CompilerGenerated]
	public void Deconstruct(out int Aniso, out int Sharpen, out bool Fxaa, out int VSync, out int Upscale, out bool Overlay, out int OverlayPos, out int OverlaySize, out int Bench)
	{
		Aniso = this.Aniso;
		Sharpen = this.Sharpen;
		while (true)
		{
			int num = -1908083268;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -868449525)) % 6)
				{
				case 5u:
					OverlayPos = this.OverlayPos;
					num = (int)((num2 * 1630462560) ^ 0xB82267D);
					continue;
				case 4u:
					Upscale = this.Upscale;
					Overlay = this.Overlay;
					num = (int)(num2 * 1476030259) ^ -2081035142;
					continue;
				case 1u:
					Fxaa = this.Fxaa;
					VSync = this.VSync;
					num = (int)(num2 * 805841717) ^ -1491902482;
					continue;
				case 0u:
					OverlaySize = this.OverlaySize;
					num = (int)(num2 * 1795044115) ^ -179002293;
					continue;
				case 3u:
					break;
				default:
					Bench = this.Bench;
					return;
				}
				break;
			}
		}
	}
}
