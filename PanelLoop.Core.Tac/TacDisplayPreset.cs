using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace PanelLoop.Core.Tac;

public sealed record TacDisplayPreset(string Key, string Name, string Pitch, TacScalePreset Picture, int BattleFps, int BattleQuality, int LobbyFps, int LobbyQuality)
{
	public string Changes
	{
		get
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(30, 5);
			while (true)
			{
				int num = -652842924;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -846989098)) % 9)
					{
					case 8u:
						defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_6<string>(-1269293876));
						num = -59902744;
						continue;
					case 7u:
						defaultInterpolatedStringHandler.AppendFormatted(TacGraphicsLevels.QualityName(LobbyQuality));
						num = (int)((num2 * 1822593043) ^ 0x7E4E20D9);
						continue;
					case 6u:
						defaultInterpolatedStringHandler.AppendFormatted(TacDisplayPlan.PictureName(Picture));
						defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_6<string>(-1666009734));
						defaultInterpolatedStringHandler.AppendFormatted(TacGraphicsLevels.FpsName(BattleFps));
						num = -1168454676;
						continue;
					case 5u:
						defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_3<string>(-828908823));
						num = -530980427;
						continue;
					case 4u:
						defaultInterpolatedStringHandler.AppendFormatted(TacGraphicsLevels.QualityName(BattleQuality));
						defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_4<string>(319665305));
						num = -1236661902;
						continue;
					case 3u:
						defaultInterpolatedStringHandler.AppendFormatted(TacGraphicsLevels.FpsName(LobbyFps));
						num = ((int)num2 * -753427225) ^ 0x2E7E4FCF;
						continue;
					case 1u:
						defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_4<string>(1192047839));
						num = -420162540;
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
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		while (true)
		{
			int num = -276378123;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -1012637064)) % 6)
				{
				case 3u:
					stringBuilder.Append('}');
					num = -443925344;
					continue;
				case 2u:
					stringBuilder.Append(' ');
					num = ((int)num2 * -27915330) ^ -1148960357;
					continue;
				case 1u:
					stringBuilder.Append(_003CModule_003E.smethod_2<string>(-1391190313));
					num = -906359384;
					continue;
				case 0u:
				{
					stringBuilder.Append(_003CModule_003E.smethod_4<string>(416730445));
					int num3;
					if (PrintMembers(stringBuilder))
					{
						num = -719792774;
						num3 = -719792774;
					}
					else
					{
						num = -920868633;
						num3 = -920868633;
					}
					continue;
				}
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
		while (true)
		{
			int num = -1616736104;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -1777484888)) % 15)
				{
				case 14u:
					builder.Append((object?)Name);
					num = ((int)num2 * -1403338384) ^ 0x4B949911;
					continue;
				case 13u:
					builder.Append(Picture.ToString());
					num = (int)(num2 * 2145863643) ^ -470496178;
					continue;
				case 11u:
					builder.Append((object?)Changes);
					num = ((int)num2 * -483312826) ^ -542896099;
					continue;
				case 10u:
					builder.Append(_003CModule_003E.smethod_3<string>(936662073));
					num = -1097836677;
					continue;
				case 9u:
					builder.Append(_003CModule_003E.smethod_5<string>(-17349868));
					builder.Append(BattleFps.ToString());
					num = -156400257;
					continue;
				case 8u:
					builder.Append(_003CModule_003E.smethod_3<string>(-1941777978));
					num = -461423451;
					continue;
				case 7u:
					builder.Append(_003CModule_003E.smethod_5<string>(-390226784));
					num = -343782226;
					continue;
				case 5u:
					builder.Append(_003CModule_003E.smethod_4<string>(-1389477881));
					builder.Append((object?)Key);
					num = -1772395249;
					continue;
				case 4u:
					builder.Append(_003CModule_003E.smethod_2<string>(558464398));
					num = -13851320;
					continue;
				case 3u:
					builder.Append(_003CModule_003E.smethod_6<string>(1543902774));
					builder.Append(LobbyFps.ToString());
					num = -1668282769;
					continue;
				case 2u:
					builder.Append((object?)Pitch);
					builder.Append(_003CModule_003E.smethod_6<string>(-299635281));
					num = -494350200;
					continue;
				case 1u:
					builder.Append(BattleQuality.ToString());
					num = (int)((num2 * 969222195) ^ 0x3ECF595A);
					continue;
				case 0u:
					builder.Append(_003CModule_003E.smethod_5<string>(1474157796));
					builder.Append(LobbyQuality.ToString());
					num = -540679886;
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
	public bool Equals(TacDisplayPreset? other)
	{
		if ((object)this != other)
		{
			while (true)
			{
				int num = -1737636196;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -161472206)) % 13)
					{
					case 11u:
					{
						int num5;
						int num6;
						if (EqualityComparer<string>.Default.Equals(Key__BackingField, other.Key__BackingField))
						{
							num5 = -1105057751;
							num6 = -1105057751;
						}
						else
						{
							num5 = -1508632267;
							num6 = -1508632267;
						}
						num = num5 ^ (int)(num2 * 2060764209);
						continue;
					}
					case 10u:
					{
						int num13;
						int num14;
						if ((object)other == null)
						{
							num13 = 1975329004;
							num14 = 1975329004;
						}
						else
						{
							num13 = 95451709;
							num14 = 95451709;
						}
						num = num13 ^ ((int)num2 * -642358435);
						continue;
					}
					case 9u:
					{
						int num7;
						int num8;
						if (EqualityComparer<int>.Default.Equals(BattleQuality__BackingField, other.BattleQuality__BackingField))
						{
							num7 = -18802520;
							num8 = -18802520;
						}
						else
						{
							num7 = -1354371983;
							num8 = -1354371983;
						}
						num = num7 ^ (int)(num2 * 1581253449);
						continue;
					}
					case 8u:
					{
						int num15;
						int num16;
						if (!EqualityComparer<int>.Default.Equals(LobbyFps__BackingField, other.LobbyFps__BackingField))
						{
							num15 = -826675584;
							num16 = -826675584;
						}
						else
						{
							num15 = -503237483;
							num16 = -503237483;
						}
						num = num15 ^ ((int)num2 * -556762758);
						continue;
					}
					case 7u:
					{
						int num9;
						int num10;
						if (!EqualityComparer<TacScalePreset>.Default.Equals(Picture__BackingField, other.Picture__BackingField))
						{
							num9 = -812446822;
							num10 = -812446822;
						}
						else
						{
							num9 = -910684294;
							num10 = -910684294;
						}
						num = num9 ^ (int)(num2 * 673337120);
						continue;
					}
					case 6u:
					{
						int num17;
						int num18;
						if (!EqualityComparer<string>.Default.Equals(Name__BackingField, other.Name__BackingField))
						{
							num17 = 1466659666;
							num18 = 1466659666;
						}
						else
						{
							num17 = 1306951192;
							num18 = 1306951192;
						}
						num = num17 ^ (int)(num2 * 1272802186);
						continue;
					}
					case 4u:
					{
						int num19;
						int num20;
						if (EqualityComparer<string>.Default.Equals(Pitch__BackingField, other.Pitch__BackingField))
						{
							num19 = 1856125760;
							num20 = 1856125760;
						}
						else
						{
							num19 = 513854178;
							num20 = 513854178;
						}
						num = num19 ^ ((int)num2 * -2078932388);
						continue;
					}
					case 1u:
					{
						int num11;
						int num12;
						if (!(EqualityContract == other.EqualityContract))
						{
							num11 = -1758923786;
							num12 = -1758923786;
						}
						else
						{
							num11 = -673003007;
							num12 = -673003007;
						}
						num = num11 ^ (int)(num2 * 594113676);
						continue;
					}
					case 0u:
					{
						int num3;
						int num4;
						if (!EqualityComparer<int>.Default.Equals(BattleFps__BackingField, other.BattleFps__BackingField))
						{
							num3 = 198467018;
							num4 = 198467018;
						}
						else
						{
							num3 = 694370417;
							num4 = 694370417;
						}
						num = num3 ^ (int)(num2 * 1715521762);
						continue;
					}
					case 5u:
						break;
					case 3u:
						return false;
					case 12u:
						return EqualityComparer<int>.Default.Equals(LobbyQuality__BackingField, other.LobbyQuality__BackingField);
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
	private TacDisplayPreset(TacDisplayPreset original)
	{
		while (true)
		{
			int num = 1404686665;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x4E037C0C)) % 8)
				{
				case 5u:
					Key__BackingField = original.Key__BackingField;
					num = ((int)num2 * -1354080587) ^ -525433612;
					continue;
				case 4u:
					Pitch__BackingField = original.Pitch__BackingField;
					Picture__BackingField = original.Picture__BackingField;
					num = (int)((num2 * 871347620) ^ 0x42A937C6);
					continue;
				case 3u:
					BattleQuality__BackingField = original.BattleQuality__BackingField;
					num = (int)((num2 * 537125748) ^ 0x572DBF40);
					continue;
				case 2u:
					BattleFps__BackingField = original.BattleFps__BackingField;
					num = ((int)num2 * -493315764) ^ -812796241;
					continue;
				case 1u:
					Name__BackingField = original.Name__BackingField;
					num = ((int)num2 * -1563968951) ^ 0x6634819;
					continue;
				case 0u:
					LobbyFps__BackingField = original.LobbyFps__BackingField;
					num = (int)(num2 * 22595964) ^ -941963638;
					continue;
				case 7u:
					break;
				default:
					LobbyQuality__BackingField = original.LobbyQuality__BackingField;
					return;
				}
				break;
			}
		}
	}

	[CompilerGenerated]
	public void Deconstruct(out string Key, out string Name, out string Pitch, out TacScalePreset Picture, out int BattleFps, out int BattleQuality, out int LobbyFps, out int LobbyQuality)
	{
		Key = this.Key;
		while (true)
		{
			int num = 73263873;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x235723EE)) % 7)
				{
				case 6u:
					Name = this.Name;
					Pitch = this.Pitch;
					num = ((int)num2 * -720487209) ^ 0x7617E8D2;
					continue;
				case 4u:
					Picture = this.Picture;
					num = (int)(num2 * 1212688218) ^ -1500006603;
					continue;
				case 3u:
					BattleQuality = this.BattleQuality;
					num = (int)((num2 * 1249431463) ^ 0x1FECA588);
					continue;
				case 2u:
					LobbyFps = this.LobbyFps;
					num = (int)((num2 * 40045726) ^ 0x346B26E7);
					continue;
				case 1u:
					BattleFps = this.BattleFps;
					num = (int)(num2 * 1402602878) ^ -458447261;
					continue;
				case 0u:
					break;
				default:
					LobbyQuality = this.LobbyQuality;
					return;
				}
				break;
			}
		}
	}
}
