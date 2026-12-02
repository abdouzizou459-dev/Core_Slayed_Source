using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace PanelLoop.Core.Tac;

public sealed record TacDisplaySnapshot
{
	public int Width
	{
		[CompilerGenerated]
		get
		{
			return Width__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Width__BackingField = value;
		}
	} = -1;

	public int Height
	{
		[CompilerGenerated]
		get
		{
			return Height__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Height__BackingField = value;
		}
	} = -1;

	public int Dpi
	{
		[CompilerGenerated]
		get
		{
			return Dpi__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Dpi__BackingField = value;
		}
	} = -1;

	public TacScalePreset Picture
	{
		[CompilerGenerated]
		get
		{
			return Picture__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Picture__BackingField = value;
		}
	} = TacScalePreset.Unknown;

	public TacEngine Engine
	{
		[CompilerGenerated]
		get
		{
			return Engine__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Engine__BackingField = value;
		}
	}

	public int BattleFps
	{
		[CompilerGenerated]
		get
		{
			return BattleFps__BackingField;
		}
		[CompilerGenerated]
		init
		{
			BattleFps__BackingField = value;
		}
	} = -1;

	public int BattleQuality
	{
		[CompilerGenerated]
		get
		{
			return BattleQuality__BackingField;
		}
		[CompilerGenerated]
		init
		{
			BattleQuality__BackingField = value;
		}
	} = -1;

	public int LobbyFps
	{
		[CompilerGenerated]
		get
		{
			return LobbyFps__BackingField;
		}
		[CompilerGenerated]
		init
		{
			LobbyFps__BackingField = value;
		}
	} = -1;

	public int LobbyQuality
	{
		[CompilerGenerated]
		get
		{
			return LobbyQuality__BackingField;
		}
		[CompilerGenerated]
		init
		{
			LobbyQuality__BackingField = value;
		}
	} = -1;

	public bool GraphicsKnown
	{
		get
		{
			if (BattleFps < 0)
			{
				while (true)
				{
					int num = -37580210;
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)(num ^ -239457813)) % 5)
						{
						case 4u:
						{
							int num5;
							int num6;
							if (BattleQuality < 0)
							{
								num5 = 1474642425;
								num6 = 1474642425;
							}
							else
							{
								num5 = 1729892455;
								num6 = 1729892455;
							}
							num = num5 ^ (int)(num2 * 443595309);
							continue;
						}
						case 2u:
						{
							int num3;
							int num4;
							if (LobbyFps >= 0)
							{
								num3 = 2059303412;
								num4 = 2059303412;
							}
							else
							{
								num3 = 1536798000;
								num4 = 1536798000;
							}
							num = num3 ^ (int)(num2 * 1972282470);
							continue;
						}
						case 0u:
							break;
						case 3u:
							return LobbyQuality >= 0;
						default:
							goto end_IL_0085;
						}
						break;
					}
					continue;
					end_IL_0085:
					break;
				}
			}
			return true;
		}
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_003CModule_003E.smethod_2<string>(650752186));
		stringBuilder.Append(_003CModule_003E.smethod_3<string>(-60188744));
		while (true)
		{
			int num = -662647154;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -1393186193)) % 5)
				{
				case 3u:
				{
					int num3;
					int num4;
					if (!PrintMembers(stringBuilder))
					{
						num3 = -1744958165;
						num4 = -1744958165;
					}
					else
					{
						num3 = -1792756606;
						num4 = -1792756606;
					}
					num = num3 ^ (int)(num2 * 1533220293);
					continue;
				}
				case 1u:
					stringBuilder.Append('}');
					num = -1768866007;
					continue;
				case 0u:
					stringBuilder.Append(' ');
					num = ((int)num2 * -1205184649) ^ 0x10917F6;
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
		RuntimeHelpers.EnsureSufficientExecutionStack();
		builder.Append(_003CModule_003E.smethod_4<string>(-17616438));
		builder.Append(Width.ToString());
		builder.Append(_003CModule_003E.smethod_3<string>(288854907));
		builder.Append(Height.ToString());
		while (true)
		{
			int num = -1264318575;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -177948912)) % 14)
				{
				case 13u:
					builder.Append(_003CModule_003E.smethod_6<string>(-299635281));
					num = -1963676571;
					continue;
				case 12u:
					builder.Append(_003CModule_003E.smethod_2<string>(1562990381));
					num = -1608888370;
					continue;
				case 11u:
					builder.Append(_003CModule_003E.smethod_5<string>(1474157796));
					num = -895803114;
					continue;
				case 10u:
					builder.Append(LobbyQuality.ToString());
					num = ((int)num2 * -656268502) ^ 0x2A7D7635;
					continue;
				case 9u:
					builder.Append(_003CModule_003E.smethod_5<string>(-1888617210));
					num = -1815144007;
					continue;
				case 8u:
					builder.Append(_003CModule_003E.smethod_2<string>(-2092346210));
					builder.Append(BattleFps.ToString());
					num = -1872865562;
					continue;
				case 5u:
					builder.Append(Engine.ToString());
					num = (int)((num2 * 1373047639) ^ 0x20122655);
					continue;
				case 4u:
					builder.Append(BattleQuality.ToString());
					builder.Append(_003CModule_003E.smethod_4<string>(-1160319823));
					num = -1620043974;
					continue;
				case 3u:
					builder.Append(Picture.ToString());
					builder.Append(_003CModule_003E.smethod_3<string>(-1592734327));
					num = -1441896815;
					continue;
				case 2u:
					builder.Append(LobbyFps.ToString());
					num = ((int)num2 * -504645931) ^ 0x3FC302EB;
					continue;
				case 1u:
					builder.Append(_003CModule_003E.smethod_5<string>(1187617347));
					num = -2088774958;
					continue;
				case 0u:
					builder.Append(Dpi.ToString());
					num = ((int)num2 * -364319130) ^ -48223151;
					continue;
				case 6u:
					break;
				default:
					builder.Append(GraphicsKnown.ToString());
					return true;
				}
				break;
			}
		}
	}

	[CompilerGenerated]
	public bool Equals(TacDisplaySnapshot? other)
	{
		if ((object)this != other)
		{
			while (true)
			{
				int num = -596152808;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -1818327664)) % 14)
					{
					case 13u:
					{
						int num13;
						int num14;
						if (EqualityContract == other.EqualityContract)
						{
							num13 = -1680864341;
							num14 = -1680864341;
						}
						else
						{
							num13 = -1359521433;
							num14 = -1359521433;
						}
						num = num13 ^ (int)(num2 * 1252515551);
						continue;
					}
					case 12u:
					{
						int num21;
						int num22;
						if (EqualityComparer<TacEngine>.Default.Equals(Engine__BackingField, other.Engine__BackingField))
						{
							num21 = 1696892637;
							num22 = 1696892637;
						}
						else
						{
							num21 = 1003725544;
							num22 = 1003725544;
						}
						num = num21 ^ (int)(num2 * 309068534);
						continue;
					}
					case 11u:
					{
						int num15;
						int num16;
						if (!EqualityComparer<TacScalePreset>.Default.Equals(Picture__BackingField, other.Picture__BackingField))
						{
							num15 = -1886028851;
							num16 = -1886028851;
						}
						else
						{
							num15 = -64348181;
							num16 = -64348181;
						}
						num = num15 ^ ((int)num2 * -1091175419);
						continue;
					}
					case 9u:
					{
						int num9;
						int num10;
						if (EqualityComparer<int>.Default.Equals(BattleQuality__BackingField, other.BattleQuality__BackingField))
						{
							num9 = -2052402345;
							num10 = -2052402345;
						}
						else
						{
							num9 = -1715503348;
							num10 = -1715503348;
						}
						num = num9 ^ (int)(num2 * 1086324024);
						continue;
					}
					case 7u:
					{
						int num17;
						int num18;
						if (EqualityComparer<int>.Default.Equals(LobbyFps__BackingField, other.LobbyFps__BackingField))
						{
							num17 = -698919495;
							num18 = -698919495;
						}
						else
						{
							num17 = -271188980;
							num18 = -271188980;
						}
						num = num17 ^ (int)(num2 * 826420952);
						continue;
					}
					case 6u:
					{
						int num5;
						int num6;
						if (!EqualityComparer<int>.Default.Equals(Height__BackingField, other.Height__BackingField))
						{
							num5 = -795534982;
							num6 = -795534982;
						}
						else
						{
							num5 = -1935091250;
							num6 = -1935091250;
						}
						num = num5 ^ ((int)num2 * -1197388957);
						continue;
					}
					case 5u:
					{
						int num7;
						int num8;
						if (EqualityComparer<int>.Default.Equals(BattleFps__BackingField, other.BattleFps__BackingField))
						{
							num7 = -30467974;
							num8 = -30467974;
						}
						else
						{
							num7 = -2076051411;
							num8 = -2076051411;
						}
						num = num7 ^ ((int)num2 * -2111452791);
						continue;
					}
					case 4u:
					{
						int num19;
						int num20;
						if ((object)other == null)
						{
							num19 = -1593776540;
							num20 = -1593776540;
						}
						else
						{
							num19 = -1103874867;
							num20 = -1103874867;
						}
						num = num19 ^ (int)(num2 * 980296760);
						continue;
					}
					case 2u:
					{
						int num11;
						int num12;
						if (EqualityComparer<int>.Default.Equals(Dpi__BackingField, other.Dpi__BackingField))
						{
							num11 = 308339717;
							num12 = 308339717;
						}
						else
						{
							num11 = 1715027492;
							num12 = 1715027492;
						}
						num = num11 ^ ((int)num2 * -1191034073);
						continue;
					}
					case 0u:
					{
						int num3;
						int num4;
						if (!EqualityComparer<int>.Default.Equals(Width__BackingField, other.Width__BackingField))
						{
							num3 = 1096564948;
							num4 = 1096564948;
						}
						else
						{
							num3 = 1005209066;
							num4 = 1005209066;
						}
						num = num3 ^ ((int)num2 * -1915681070);
						continue;
					}
					case 10u:
						break;
					case 1u:
						return EqualityComparer<int>.Default.Equals(LobbyQuality__BackingField, other.LobbyQuality__BackingField);
					case 8u:
						return false;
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
	private TacDisplaySnapshot(TacDisplaySnapshot original)
	{
		while (true)
		{
			int num = -1441444610;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -1834591464)) % 5)
				{
				case 3u:
					Width__BackingField = original.Width__BackingField;
					Height__BackingField = original.Height__BackingField;
					num = ((int)num2 * -267183764) ^ 0x7CA07B68;
					continue;
				case 2u:
					Picture__BackingField = original.Picture__BackingField;
					Engine__BackingField = original.Engine__BackingField;
					BattleFps__BackingField = original.BattleFps__BackingField;
					BattleQuality__BackingField = original.BattleQuality__BackingField;
					LobbyFps__BackingField = original.LobbyFps__BackingField;
					LobbyQuality__BackingField = original.LobbyQuality__BackingField;
					num = (int)(num2 * 267446622) ^ -1506746061;
					continue;
				case 1u:
					Dpi__BackingField = original.Dpi__BackingField;
					num = ((int)num2 * -1864572645) ^ -1912821764;
					continue;
				default:
					return;
				case 0u:
					break;
				case 4u:
					return;
				}
				break;
			}
		}
	}
}
