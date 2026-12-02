using System;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading;

namespace PanelLoop.Core.Tac;

public static class TacLaunchPicture
{
	private sealed class Stored
	{
		[JsonPropertyName("picture")]
		public string Picture { get; set; } = "";

		[JsonPropertyName("detail")]
		public int Detail { get; set; } = 2;
	}

	public static readonly TacLaunchChoice Default = new TacLaunchChoice(TacScalePreset.P2K, TacRenderDetail.HD);

	public static readonly TacScalePreset[] Pictures = new TacScalePreset[4]
	{
		TacScalePreset.Off,
		TacScalePreset.P1080,
		TacScalePreset.P2K,
		TacScalePreset.P4K
	};

	[CompilerGenerated]
	private static Action? m_Changed;

	private static readonly JsonSerializerOptions ReadOptions;

	public static string FilePath => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), _003CModule_003E.smethod_5<string>(928004062), _003CModule_003E.smethod_3<string>(307790319));

	public static bool Saved => File.Exists(FilePath);

	public static event Action? Changed
	{
		[CompilerGenerated]
		add
		{
			Action action = TacLaunchPicture.m_Changed;
			Action value2 = default;
			Action action2 = default;
			while (true)
			{
				int num = 1345336750;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ 0xA58B9B0)) % 6)
					{
					case 5u:
						value2 = (Action)Delegate.Combine(action2, value);
						num = (int)((num2 * 589343371) ^ 0x3AA9D2B7);
						continue;
					case 4u:
						action2 = action;
						num = 1623360077;
						continue;
					case 1u:
					{
						int num3;
						int num4;
						if ((object)action == action2)
						{
							num3 = 181019452;
							num4 = 181019452;
						}
						else
						{
							num3 = 1450100847;
							num4 = 1450100847;
						}
						num = num3 ^ (int)(num2 * 2089802171);
						continue;
					}
					case 0u:
						action = Interlocked.CompareExchange(ref TacLaunchPicture.m_Changed, value2, action2);
						num = (int)((num2 * 2131897898) ^ 0x3C344D73);
						continue;
					default:
						return;
					case 2u:
						break;
					case 3u:
						return;
					}
					break;
				}
			}
		}
		[CompilerGenerated]
		remove
		{
			Action action = TacLaunchPicture.m_Changed;
			while (true)
			{
				int num = -538506494;
				while (true)
				{
					switch ((uint)(num ^ -2003958028) % 3u)
					{
					case 1u:
					{
						Action action2 = action;
						Action value2 = (Action)Delegate.Remove(action2, value);
						action = Interlocked.CompareExchange(ref TacLaunchPicture.m_Changed, value2, action2);
						int num2;
						if ((object)action == action2)
						{
							num = -1629052569;
							num2 = -1629052569;
						}
						else
						{
							num = -538506494;
							num2 = -538506494;
						}
						continue;
					}
					default:
						return;
					case 0u:
						break;
					case 2u:
						return;
					}
					break;
				}
			}
		}
	}

	public static string Name(TacScalePreset p)
	{
		string result = default;
		int num;
		switch (p)
		{
		case TacScalePreset.P2K:
			result = _003CModule_003E.smethod_2<string>(-197647899);
			num = -256386537;
			goto IL_008f;
		case TacScalePreset.P1080:
			goto IL_0057;
		case TacScalePreset.Off:
			goto IL_0078;
		default:
			goto IL_008a;
		case TacScalePreset.P4K:
			goto IL_00c9;
			IL_008f:
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -1888222495)) % 10)
				{
				case 9u:
					num = ((int)num2 * -2115876811) ^ -1732449682;
					continue;
				case 8u:
					num = (int)((num2 * 1941620628) ^ 0x6E42EE0C);
					continue;
				case 7u:
					num = ((int)num2 * -38673936) ^ -1510279161;
					continue;
				case 5u:
					break;
				case 3u:
					goto IL_0057;
				case 2u:
					num = ((int)num2 * -968255487) ^ 0x64820B1B;
					continue;
				case 1u:
					goto IL_0078;
				case 0u:
					goto IL_008a;
				case 6u:
					goto IL_00c9;
				default:
					return result;
				}
				break;
			}
			goto case TacScalePreset.P2K;
			IL_00c9:
			result = _003CModule_003E.smethod_5<string>(2131763509);
			num = -799177378;
			goto IL_008f;
			IL_008a:
			num = -1737762909;
			goto IL_008f;
			IL_0078:
			result = _003CModule_003E.smethod_2<string>(-49432233);
			num = -102845459;
			goto IL_008f;
			IL_0057:
			result = _003CModule_003E.smethod_3<string>(1506750317);
			num = -1018956460;
			goto IL_008f;
		}
	}

	private static TacScalePreset? Parse(string name)
	{
		if (!(name == _003CModule_003E.smethod_5<string>(1635600761)))
		{
			goto IL_0133;
		}
		goto IL_0186;
		IL_0133:
		int num = -925938271;
		goto IL_0138;
		IL_0138:
		TacScalePreset? tacScalePreset = default;
		TacScalePreset? result = default;
		while (true)
		{
			uint num2;
			switch ((num2 = (uint)(num ^ -1246767045)) % 15)
			{
			case 14u:
				break;
			case 13u:
				tacScalePreset = null;
				num = -463515349;
				continue;
			case 11u:
				num = (int)((num2 * 1005360907) ^ 0x6E7064E3);
				continue;
			case 10u:
				result = TacScalePreset.P2K;
				num = -79640870;
				continue;
			case 9u:
				result = tacScalePreset;
				num = (int)(num2 * 2049368101) ^ -321444355;
				continue;
			case 8u:
				num = (int)((num2 * 1951012530) ^ 0x419D413B);
				continue;
			case 6u:
				goto IL_00a3;
			case 5u:
				num = ((int)num2 * -1665790540) ^ 0x7CF3E8FC;
				continue;
			case 4u:
				result = TacScalePreset.P1080;
				num = -1530467667;
				continue;
			case 3u:
				result = TacScalePreset.P4K;
				num = -537837064;
				continue;
			case 2u:
				num = ((int)num2 * -1958590206) ^ 0x4A688C6F;
				continue;
			case 1u:
				goto IL_0108;
			case 0u:
				goto end_IL_0138;
			case 12u:
				goto IL_0186;
			default:
				return result;
			}
			int num3;
			if (!(name == _003CModule_003E.smethod_5<string>(-1883546100)))
			{
				num = -664077544;
				num3 = -664077544;
			}
			else
			{
				num = -1055758861;
				num3 = -1055758861;
			}
			continue;
			IL_0108:
			int num4;
			if (!(name == _003CModule_003E.smethod_5<string>(1765769355)))
			{
				num = -470305175;
				num4 = -470305175;
			}
			else
			{
				num = -433630606;
				num4 = -433630606;
			}
			continue;
			IL_00a3:
			int num5;
			if (name == _003CModule_003E.smethod_3<string>(-41253332))
			{
				num = -1159763402;
				num5 = -1159763402;
			}
			else
			{
				num = -990309989;
				num5 = -990309989;
			}
			continue;
			end_IL_0138:
			break;
		}
		goto IL_0133;
		IL_0186:
		result = TacScalePreset.Off;
		num = -878920815;
		goto IL_0138;
	}

	public static TacLaunchChoice Load()
	{
		TacLaunchChoice result = default;
		try
		{
			if (!File.Exists(FilePath))
			{
				goto IL_0099;
			}
			goto IL_00f9;
			IL_0099:
			int num = 714773503;
			goto IL_00c2;
			IL_00c2:
			TacScalePreset? tacScalePreset = default;
			Stored stored = default;
			while (true)
			{
				uint num2;
				TacScalePreset picture;
				TacRenderDetail detail;
				switch ((num2 = (uint)(num ^ 0x21F51EB3)) % 9)
				{
				case 8u:
					if (!tacScalePreset.HasValue)
					{
						num = ((int)num2 * -101222511) ^ 0x6B3C0243;
						continue;
					}
					picture = tacScalePreset.GetValueOrDefault();
					goto IL_0037;
				case 7u:
				{
					int num3;
					int num4;
					if (stored == null)
					{
						num3 = 444346826;
						num4 = 444346826;
					}
					else
					{
						num3 = 1440428207;
						num4 = 1440428207;
					}
					num = num3 ^ (int)(num2 * 906251680);
					continue;
				}
				case 2u:
					break;
				case 1u:
					tacScalePreset = Parse(stored.Picture);
					num = 1589022;
					continue;
				case 0u:
					picture = Default.Picture;
					goto IL_0037;
				default:
					goto end_IL_0000;
				case 4u:
					goto IL_00f9;
				case 3u:
					result = Default;
					goto end_IL_0000;
				case 5u:
					goto end_IL_0000;
				case 6u:
					{
						result = Default;
						goto end_IL_0000;
					}
					IL_0037:
					detail = (Enum.IsDefined(typeof(TacRenderDetail), stored.Detail) ? ((TacRenderDetail)stored.Detail) : Default.Detail);
					result = new TacLaunchChoice(picture, detail);
					num = 5277669;
					continue;
				}
				break;
			}
			goto IL_0099;
			IL_00f9:
			stored = JsonSerializer.Deserialize<Stored>(File.ReadAllText(FilePath), ReadOptions);
			num = 2105278116;
			goto IL_00c2;
			end_IL_0000:;
		}
		catch
		{
			while (true)
			{
				IL_015c:
				int num5 = 81152426;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num5 ^ 0x21F51EB3)) % 3)
					{
					case 1u:
						goto IL_012a;
					default:
						goto end_IL_013e;
					case 2u:
						break;
					case 0u:
						goto end_IL_013e;
					}
					goto IL_015c;
					IL_012a:
					result = Default;
					num5 = (int)((num2 * 1559502888) ^ 0x4D1FED90);
					continue;
					end_IL_013e:
					break;
				}
				break;
			}
		}
		return result;
	}

	public static TacLaunchChoice Save(TacLaunchChoice choice)
	{
		if (!Enumerable.Contains(Pictures, choice.Picture))
		{
			goto IL_006c;
		}
		goto IL_00c1;
		IL_006c:
		int num = 610699012;
		goto IL_0098;
		IL_0098:
		while (true)
		{
			uint num2;
			switch ((num2 = (uint)(num ^ 0x1F41812B)) % 6)
			{
			case 5u:
				File.WriteAllText(FilePath, JsonSerializer.Serialize(new Stored
				{
					Picture = Name(choice.Picture),
					Detail = (int)choice.Detail
				}));
				num = (int)((num2 * 1033529164) ^ 0x1626ADD7);
				continue;
			case 4u:
			{
				Action? changed = TacLaunchPicture.m_Changed;
				if (changed != null)
				{
					changed();
					num = 846372401;
					continue;
				}
				goto default;
			}
			case 3u:
				break;
			case 1u:
				choice = choice with
				{
					Picture = Default.Picture
				};
				num = (int)(num2 * 474364702) ^ -1168313279;
				continue;
			case 2u:
				goto IL_00c1;
			default:
				return choice;
			}
			break;
		}
		goto IL_006c;
		IL_00c1:
		Directory.CreateDirectory(Path.GetDirectoryName(FilePath));
		num = 540961390;
		goto IL_0098;
	}

	public static TacLaunchChoice Current(TacEnvironment env)
	{
		if (Saved)
		{
			uint num = 1115329774u;
			return Load();
		}
		TacLaunchChoice tacLaunchChoice = Default;
		try
		{
			TacScaleState tacScaleState = TacRenderScale.Read(env);
			bool flag = default;
			bool flag2 = default;
			while (true)
			{
				IL_01ea:
				int num2 = -1747905978;
				while (true)
				{
					uint num;
					switch ((num = (uint)(num2 ^ -888767343)) % 14)
					{
					case 13u:
						flag = flag2;
						num2 = -234999525;
						continue;
					case 12u:
					{
						int num9;
						int num10;
						if (TacRenderScale.StandardChosen)
						{
							num9 = -408386497;
							num10 = -408386497;
						}
						else
						{
							num9 = -1944274227;
							num10 = -1944274227;
						}
						num2 = num9 ^ ((int)num * -673869748);
						continue;
					}
					case 11u:
						flag2 = true;
						num2 = (int)(num * 1924536093) ^ -570498535;
						continue;
					case 10u:
						tacLaunchChoice = tacLaunchChoice with
						{
							Picture = TacScalePreset.Off
						};
						num2 = (int)(num * 988284752) ^ -1243489731;
						continue;
					case 9u:
					{
						int num11;
						int num12;
						if (tacScaleState.Preset == TacScalePreset.Off)
						{
							num11 = -1471373062;
							num12 = -1471373062;
						}
						else
						{
							num11 = -39963974;
							num12 = -39963974;
						}
						num2 = num11 ^ ((int)num * -102882189);
						continue;
					}
					case 8u:
						tacLaunchChoice = tacLaunchChoice with
						{
							Picture = tacScaleState.Preset
						};
						num2 = ((int)num * -1311353864) ^ 0x4587FC9D;
						continue;
					case 7u:
						num2 = ((int)num * -1065536612) ^ -1439970030;
						continue;
					case 6u:
					{
						int num4;
						if (!flag)
						{
							num2 = -300164729;
							num4 = -300164729;
						}
						else
						{
							num2 = -30422759;
							num4 = -30422759;
						}
						continue;
					}
					case 4u:
						flag2 = false;
						num2 = -755892154;
						continue;
					case 3u:
					{
						TacScalePreset preset = tacScaleState.Preset;
						int num7;
						int num8;
						if ((uint)(preset - 1) <= 2u)
						{
							num7 = -200876112;
							num8 = -200876112;
						}
						else
						{
							num7 = -1022065809;
							num8 = -1022065809;
						}
						num2 = num7 ^ ((int)num * -2069142866);
						continue;
					}
					case 1u:
					{
						int num5;
						int num6;
						if (!(flag = tacScaleState.Supported))
						{
							num5 = 159948701;
							num6 = 159948701;
						}
						else
						{
							num5 = 396541922;
							num6 = 396541922;
						}
						num2 = num5 ^ (int)(num * 427414250);
						continue;
					}
					case 0u:
					{
						int num3;
						if (!tacScaleState.Supported)
						{
							num2 = -2005594275;
							num3 = -2005594275;
						}
						else
						{
							num2 = -540382420;
							num3 = -540382420;
						}
						continue;
					}
					default:
						goto end_IL_019f;
					case 5u:
						break;
					case 2u:
						goto end_IL_019f;
					}
					goto IL_01ea;
					continue;
					end_IL_019f:
					break;
				}
				break;
			}
		}
		catch
		{
		}
		try
		{
			return Save(tacLaunchChoice);
		}
		catch (Exception ex) when ((ex is IOException || ex is UnauthorizedAccessException) ? true : false)
		{
			return tacLaunchChoice;
		}
	}

	public static string DetailName(TacRenderDetail d)
	{
		if (d != TacRenderDetail.Smooth)
		{
			goto IL_004b;
		}
		goto IL_00a5;
		IL_004b:
		int num = -660191995;
		goto IL_0074;
		IL_0074:
		string result = default;
		while (true)
		{
			uint num2;
			switch ((num2 = (uint)(num ^ -1199930328)) % 8)
			{
			case 7u:
				num = (int)((num2 * 1978612175) ^ 0x27FF39F8);
				continue;
			case 6u:
				num = (int)(num2 * 2133980511) ^ -1444930015;
				continue;
			case 5u:
			{
				int num3;
				int num4;
				if (d != TacRenderDetail.Balanced)
				{
					num3 = -180209864;
					num4 = -180209864;
				}
				else
				{
					num3 = -65081730;
					num4 = -65081730;
				}
				num = num3 ^ ((int)num2 * -1947600970);
				continue;
			}
			case 4u:
				break;
			case 3u:
				result = _003CModule_003E.smethod_6<string>(1036571268);
				num = -2116097719;
				continue;
			case 0u:
				result = _003CModule_003E.smethod_2<string>(-1512112760);
				num = -1845237417;
				continue;
			case 2u:
				goto IL_00a5;
			default:
				return result;
			}
			break;
		}
		goto IL_004b;
		IL_00a5:
		result = _003CModule_003E.smethod_3<string>(390403816);
		num = -2116097719;
		goto IL_0074;
	}

	static TacLaunchPicture()
	{
		while (true)
		{
			int num = -463597081;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -1777111418)) % 3)
				{
				case 1u:
					goto IL_0024;
				default:
					return;
				case 0u:
					break;
				case 2u:
					return;
				}
				break;
				IL_0024:
				ReadOptions = new JsonSerializerOptions
				{
					PropertyNameCaseInsensitive = true
				};
				num = ((int)num2 * -1498305981) ^ -411075075;
			}
		}
	}
}
