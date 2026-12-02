using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Threading;

namespace PanelLoop.Core.Tac;

public sealed class TacGlRepair
{
	public static readonly string[] Titles = new string[7]
	{
		_003CModule_003E.smethod_5<string>(1215872298),
		_003CModule_003E.smethod_3<string>(-1661092691),
		_003CModule_003E.smethod_2<string>(12277940),
		_003CModule_003E.smethod_2<string>(-840563000),
		_003CModule_003E.smethod_3<string>(84125564),
		_003CModule_003E.smethod_4<string>(1811935981),
		_003CModule_003E.smethod_5<string>(-1394266114)
	};

	private const string SavedRoot = "/sdcard/Android/data/com.tencent.ig/files/UE4Game/ShadowTrackerExtra/ShadowTrackerExtra/Saved";

	public static readonly string[] Caches;

	[CompilerGenerated]
	private static string ManifestFile__BackingField;

	private readonly TacEnvironment _env;

	private readonly TacController _ctl;

	public static string ManifestFile
	{
		[CompilerGenerated]
		get
		{
			return ManifestFile__BackingField;
		}
		[CompilerGenerated]
		set
		{
			ManifestFile__BackingField = value;
		}
	}

	public TacGlRepair(TacEnvironment env, TacController ctl)
	{
		_env = env;
		_ctl = ctl;
	}

	public static GlQuarantine? Pending()
	{
		GlQuarantine result = default;
		try
		{
			object obj;
			if (File.Exists(ManifestFile__BackingField))
			{
				obj = JsonSerializer.Deserialize<GlQuarantine>(File.ReadAllText(ManifestFile__BackingField));
				goto IL_001f;
			}
			goto IL_0042;
			IL_0042:
			int num = -1614646212;
			goto IL_0025;
			IL_001f:
			result = (GlQuarantine)obj;
			num = -1306868863;
			goto IL_0025;
			IL_0025:
			uint num2;
			switch ((num2 = (uint)(num ^ -2054052372)) % 3)
			{
			case 1u:
				break;
			default:
				goto end_IL_0000;
			case 2u:
				goto IL_0042;
			case 0u:
				goto end_IL_0000;
			}
			obj = null;
			goto IL_001f;
			end_IL_0000:;
		}
		catch
		{
			while (true)
			{
				IL_007a:
				int num3 = -876019590;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num3 ^ -2054052372)) % 3)
					{
					case 1u:
						goto IL_004e;
					default:
						goto end_IL_005d;
					case 0u:
						break;
					case 2u:
						goto end_IL_005d;
					}
					goto IL_007a;
					IL_004e:
					result = null;
					num3 = (int)((num2 * 1841861910) ^ 0x8ACB215);
					continue;
					end_IL_005d:
					break;
				}
				break;
			}
		}
		return result;
	}

	private static void Save(GlQuarantine? q)
	{
		Directory.CreateDirectory(Path.GetDirectoryName(ManifestFile__BackingField));
		if (q == null)
		{
			while (true)
			{
				int num = 1567639926;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ 0x2D4FF318)) % 5)
					{
					case 1u:
					{
						int num3;
						int num4;
						if (!File.Exists(ManifestFile__BackingField))
						{
							num3 = 63504684;
							num4 = 63504684;
						}
						else
						{
							num3 = 679379910;
							num4 = 679379910;
						}
						num = num3 ^ ((int)num2 * -2031288751);
						continue;
					}
					case 0u:
						File.Delete(ManifestFile__BackingField);
						num = ((int)num2 * -24553663) ^ -1655577102;
						continue;
					case 2u:
						break;
					case 3u:
						return;
					default:
						goto end_IL_007e;
					}
					break;
				}
				continue;
				end_IL_007e:
				break;
			}
		}
		File.WriteAllText(ManifestFile__BackingField, JsonSerializer.Serialize(q, new JsonSerializerOptions
		{
			WriteIndented = true
		}));
	}

	public static string QuarantineName(string path, string stamp)
	{
		return path + _003CModule_003E.smethod_2<string>(-228595476) + stamp;
	}

	public bool Run(bool crossEngine, Action<string> log, Action<GlRepairStep, StageStatus, string> step, CancellationToken cancel)
	{
		GlQuarantine glQuarantine = Pending();
		if (glQuarantine != null)
		{
			goto IL_00a9;
		}
		goto IL_0680;
		IL_00a9:
		int num = 1106461160;
		goto IL_05b5;
		IL_05b5:
		TacAdb tacAdb = default;
		GlQuarantine glQuarantine2 = default;
		TacEngine tacEngine = default;
		string text = default;
		string[] caches = default;
		int num3 = default;
		bool flag = default;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = default;
		string text2 = default;
		while (true)
		{
			uint num2;
			object q;
			switch ((num2 = (uint)(num ^ 0x15210607)) % 46)
			{
			case 45u:
				tacAdb.Sync();
				num = (int)((num2 * 1548036812) ^ 0x2DB5730B);
				continue;
			case 44u:
				Save(glQuarantine2);
				num = (int)((num2 * 662875933) ^ 0x3A411A55);
				continue;
			case 42u:
				tacAdb.ForceStop(_003CModule_003E.smethod_5<string>(1217683950));
				num = 204548985;
				continue;
			case 41u:
				log(_003CModule_003E.smethod_4<string>(-1259846728));
				num = 116595642;
				continue;
			case 40u:
			{
				int num12;
				int num13;
				if (glQuarantine2.Moved.Count == 0)
				{
					num12 = -1636328075;
					num13 = -1636328075;
				}
				else
				{
					num12 = -346396029;
					num13 = -346396029;
				}
				num = num12 ^ (int)(num2 * 1301354887);
				continue;
			}
			case 39u:
				break;
			case 38u:
				Save(null);
				num = (int)(num2 * 1830438770) ^ -859446575;
				continue;
			case 37u:
			{
				tacEngine = TacEngines.Current(_env);
				int num8;
				int num9;
				if (tacEngine == TacEngine.OpenGl)
				{
					num8 = -246204614;
					num9 = -246204614;
				}
				else
				{
					num8 = -298782191;
					num9 = -298782191;
				}
				num = num8 ^ ((int)num2 * -1062002443);
				continue;
			}
			case 36u:
				text = caches[num3];
				num = 683056824;
				continue;
			case 35u:
				step(GlRepairStep.Sync, StageStatus.Running, "");
				num = 1840821647;
				continue;
			case 34u:
				glQuarantine2.LaunchConfirmed = flag;
				num = (int)((num2 * 840683507) ^ 0x6719F353);
				continue;
			case 33u:
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(57, 1);
				num = (int)((num2 * 111073895) ^ 0x48188662);
				continue;
			case 32u:
				step(GlRepairStep.Engine, StageStatus.Done, TacDisplayPlan.EngineName(tacEngine));
				num = 1671839478;
				continue;
			case 31u:
				num = ((int)num2 * -2137845168) ^ 0x7DD5CF08;
				continue;
			case 30u:
				num = (int)(num2 * 209881881) ^ -2013694130;
				continue;
			case 29u:
			{
				int num10;
				int num11;
				if (tacAdb.Exists(text2))
				{
					num10 = 617554724;
					num11 = 617554724;
				}
				else
				{
					num10 = 113653174;
					num11 = 113653174;
				}
				num = num10 ^ ((int)num2 * -525679306);
				continue;
			}
			case 28u:
				if (glQuarantine2.Moved.Count != 0)
				{
					num = ((int)num2 * -1934917247) ^ 0x4F0BAC64;
					continue;
				}
				q = null;
				goto IL_06e4;
			case 24u:
				step(GlRepairStep.Sync, StageStatus.Done, "");
				step(GlRepairStep.Launch, StageStatus.Running, _003CModule_003E.smethod_6<string>(534515185));
				flag = _ctl.LaunchPubgAndConfirm(tacAdb, log);
				num = 480193746;
				continue;
			case 23u:
				tacAdb = _ctl.OpenAnchor(log);
				num = (int)(num2 * 947440760) ^ -1059920394;
				continue;
			case 22u:
				goto IL_0253;
			case 21u:
				goto IL_0281;
			case 20u:
				step(GlRepairStep.ClosePubg, StageStatus.Skipped, _003CModule_003E.smethod_4<string>(111397334));
				num = 1087107260;
				continue;
			case 19u:
			{
				int num6;
				int num7;
				if (!tacAdb.Exists(text))
				{
					num6 = -151715734;
					num7 = -151715734;
				}
				else
				{
					num6 = -397311257;
					num7 = -397311257;
				}
				num = num6 ^ (int)(num2 * 780961840);
				continue;
			}
			case 18u:
				step(GlRepairStep.Quarantine, StageStatus.Skipped, _003CModule_003E.smethod_4<string>(1627629484));
				num = 1518899598;
				continue;
			case 17u:
				goto IL_030c;
			case 16u:
				step(GlRepairStep.Quarantine, StageStatus.Done, _003CModule_003E.smethod_4<string>(-1223599706));
				num = 1518899598;
				continue;
			case 15u:
				goto IL_0387;
			case 14u:
				defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_5<string>(1145716891));
				defaultInterpolatedStringHandler.AppendFormatted(glQuarantine.Created, _003CModule_003E.smethod_3<string>(1672405903));
				num = 1432129490;
				continue;
			case 13u:
				step(GlRepairStep.Quarantine, StageStatus.Running, "");
				glQuarantine2 = new GlQuarantine
				{
					Stamp = DateTime.Now.ToString(_003CModule_003E.smethod_3<string>(-1044630249)),
					Created = DateTime.Now
				};
				caches = Caches;
				num = 1629938977;
				continue;
			case 12u:
				goto IL_0478;
			case 11u:
				num3++;
				num = 2142527800;
				continue;
			case 9u:
			{
				int num4;
				int num5;
				if (crossEngine)
				{
					num4 = 277930188;
					num5 = 277930188;
				}
				else
				{
					num4 = 195245229;
					num5 = 195245229;
				}
				num = num4 ^ ((int)num2 * -1765328799);
				continue;
			}
			case 7u:
				step(GlRepairStep.Anchor, StageStatus.Done, _003CModule_003E.smethod_4<string>(75150312));
				num = 236567525;
				continue;
			case 6u:
				text2 = QuarantineName(text, glQuarantine2.Stamp);
				num = (int)((num2 * 1477365240) ^ 0x666924A2);
				continue;
			case 5u:
				glQuarantine2.Moved.Remove(text);
				num = 2123609065;
				continue;
			case 4u:
				num3 = 0;
				num = (int)((num2 * 167707159) ^ 0x286EC30A);
				continue;
			case 3u:
				cancel.ThrowIfCancellationRequested();
				step(GlRepairStep.Anchor, StageStatus.Running, _003CModule_003E.smethod_2<string>(-187193195));
				num = 1819034338;
				continue;
			case 2u:
				cancel.ThrowIfCancellationRequested();
				num = (int)((num2 * 212545340) ^ 0x64C48153);
				continue;
			case 1u:
				step(GlRepairStep.ClosePubg, StageStatus.Done, _003CModule_003E.smethod_6<string>(-249108002));
				num = 1068626373;
				continue;
			case 0u:
				tacAdb.Sync();
				num = (int)(num2 * 974738476) ^ -1164759607;
				continue;
			case 10u:
				goto IL_0680;
			case 25u:
				throw new TacException(TacDisplayPlan.EngineName(tacEngine) + _003CModule_003E.smethod_3<string>(670660511));
			case 26u:
				throw new TacException(_003CModule_003E.smethod_5<string>(-1277983063));
			case 27u:
				defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_3<string>(-224641397));
				throw new TacException(defaultInterpolatedStringHandler.ToStringAndClear());
			case 43u:
				q = glQuarantine2;
				goto IL_06e4;
			default:
				{
					return flag;
				}
				IL_06e4:
				Save((GlQuarantine?)q);
				throw new TacException(_003CModule_003E.smethod_2<string>(1580013877));
			}
			break;
			IL_0478:
			step(GlRepairStep.ClosePubg, StageStatus.Running, "");
			int num14;
			if (tacAdb.IsRunning(_003CModule_003E.smethod_3<string>(2129524563)))
			{
				num = 1535710104;
				num14 = 1535710104;
			}
			else
			{
				num = 643602887;
				num14 = 643602887;
			}
			continue;
			IL_030c:
			glQuarantine2.Moved[text] = text2;
			Save(glQuarantine2);
			tacAdb.Shell(_003CModule_003E.smethod_5<string>(-1830415675), text, text2);
			int num15;
			if (tacAdb.Exists(text))
			{
				num = 1549012612;
				num15 = 1549012612;
			}
			else
			{
				num = 837746652;
				num15 = 837746652;
			}
			continue;
			IL_0281:
			int num16;
			if (num3 >= caches.Length)
			{
				num = 1805838919;
				num16 = 1805838919;
			}
			else
			{
				num = 845383319;
				num16 = 845383319;
			}
			continue;
			IL_0387:
			step(GlRepairStep.Launch, flag ? StageStatus.Done : StageStatus.Failed, flag ? "" : _003CModule_003E.smethod_3<string>(781784274));
			step(GlRepairStep.Confirm, flag ? StageStatus.Done : StageStatus.Failed, flag ? "" : _003CModule_003E.smethod_4<string>(1928664205));
			int num17;
			if (glQuarantine2.Moved.Count <= 0)
			{
				num = 1229798223;
				num17 = 1229798223;
			}
			else
			{
				num = 437946229;
				num17 = 437946229;
			}
			continue;
			IL_0253:
			int num18;
			if (!tacAdb.IsRunning(_003CModule_003E.smethod_3<string>(2129524563)))
			{
				num = 1140231494;
				num18 = 1140231494;
			}
			else
			{
				num = 867790269;
				num18 = 867790269;
			}
		}
		goto IL_00a9;
		IL_0680:
		step(GlRepairStep.Engine, StageStatus.Running, "");
		num = 992815644;
		goto IL_05b5;
	}

	public void Restore(Action<string> log)
	{
		GlQuarantine? glQuarantine = Pending() ?? throw new TacException(_003CModule_003E.smethod_3<string>(-1464306677));
		TacAdb tacAdb = _ctl.OpenAnchor(log);
		if (tacAdb.IsRunning(_003CModule_003E.smethod_3<string>(2129524563)))
		{
			tacAdb.Sync();
			tacAdb.ForceStop(_003CModule_003E.smethod_4<string>(-1660408354));
		}
		using (Dictionary<string, string>.Enumerator enumerator = glQuarantine.Moved.GetEnumerator())
		{
			string text = default;
			string value = default;
			string text2 = default;
			KeyValuePair<string, string> current = default;
			while (true)
			{
				IL_025c:
				int num;
				int num2;
				if (enumerator.MoveNext())
				{
					num = 1960790874;
					num2 = 1960790874;
				}
				else
				{
					num = 583879546;
					num2 = 583879546;
				}
				while (true)
				{
					uint num3;
					switch ((num3 = (uint)(num ^ 0x75A39404)) % 15)
					{
					case 14u:
						num = 1960790874;
						continue;
					case 13u:
						text = value;
						num = ((int)num3 * -575512915) ^ -1725415990;
						continue;
					case 12u:
						tacAdb.Shell(_003CModule_003E.smethod_2<string>(1636126736), _003CModule_003E.smethod_4<string>(441309300), text2);
						num = 392404844;
						continue;
					case 11u:
						log(_003CModule_003E.smethod_5<string>(-475839348));
						num = 1085750899;
						continue;
					case 10u:
					{
						int num6;
						int num7;
						if (tacAdb.Exists(text))
						{
							num6 = -334441112;
							num7 = -334441112;
						}
						else
						{
							num6 = -607336363;
							num7 = -607336363;
						}
						num = num6 ^ (int)(num3 * 600749730);
						continue;
					}
					case 9u:
					{
						current.Deconstruct(out var key, out value);
						text2 = key;
						num = (int)(num3 * 260176074) ^ -1330194741;
						continue;
					}
					case 8u:
					{
						int num8;
						int num9;
						if (tacAdb.Exists(text))
						{
							num8 = 1906136448;
							num9 = 1906136448;
						}
						else
						{
							num8 = 1702587749;
							num9 = 1702587749;
						}
						num = num8 ^ ((int)num3 * -544522598);
						continue;
					}
					case 7u:
						current = enumerator.Current;
						num = 1808401029;
						continue;
					case 4u:
						num = (int)((num3 * 431003885) ^ 0x389EA4D1);
						continue;
					case 3u:
						log(_003CModule_003E.smethod_2<string>(1779485012));
						num = 1035423470;
						continue;
					case 1u:
					{
						int num5;
						if (tacAdb.Exists(text2))
						{
							num = 1641861806;
							num5 = 1641861806;
						}
						else
						{
							num = 392404844;
							num5 = 392404844;
						}
						continue;
					}
					case 0u:
					{
						tacAdb.Shell(_003CModule_003E.smethod_4<string>(-117143343), text, text2);
						int num4;
						if (!tacAdb.Exists(text2))
						{
							num = 345843854;
							num4 = 345843854;
						}
						else
						{
							num = 744442119;
							num4 = 744442119;
						}
						continue;
					}
					default:
						goto end_IL_01fe;
					case 2u:
						break;
					case 5u:
						throw new TacException(_003CModule_003E.smethod_6<string>(-87965075));
					case 6u:
						goto end_IL_01fe;
					}
					goto IL_025c;
					continue;
					end_IL_01fe:
					break;
				}
				break;
			}
		}
		tacAdb.Sync();
		while (true)
		{
			int num10 = 2084643684;
			while (true)
			{
				uint num3;
				switch ((num3 = (uint)(num10 ^ 0x75A39404)) % 3)
				{
				case 1u:
					goto IL_0292;
				default:
					return;
				case 2u:
					break;
				case 0u:
					return;
				}
				break;
				IL_0292:
				Save(null);
				log(_003CModule_003E.smethod_4<string>(-1423263138));
				num10 = 1749640446;
			}
		}
	}

	public void RemoveKept(Action<string> log)
	{
		GlQuarantine? glQuarantine = Pending() ?? throw new TacException(_003CModule_003E.smethod_2<string>(988169264));
		TacAdb tacAdb = new TacAdb(_env);
		tacAdb.ConnectVerified(log);
		using (Dictionary<string, string>.ValueCollection.Enumerator enumerator = glQuarantine.Moved.Values.GetEnumerator())
		{
			string current = default;
			while (true)
			{
				IL_0179:
				int num;
				int num2;
				if (!enumerator.MoveNext())
				{
					num = 2135566784;
					num2 = 2135566784;
				}
				else
				{
					num = 74188281;
					num2 = 74188281;
				}
				while (true)
				{
					switch ((uint)(num ^ 0x7E4F0C3A) % 10u)
					{
					case 7u:
						log(_003CModule_003E.smethod_5<string>(376899237));
						num = 134497813;
						continue;
					case 6u:
						tacAdb.Shell(_003CModule_003E.smethod_4<string>(876883186), _003CModule_003E.smethod_6<string>(449534335), current);
						num = 1439266369;
						continue;
					case 4u:
						num = 74188281;
						continue;
					case 3u:
					{
						int num4;
						if (!tacAdb.Exists(current))
						{
							num = 1439266369;
							num4 = 1439266369;
						}
						else
						{
							num = 1418024562;
							num4 = 1418024562;
						}
						continue;
					}
					case 2u:
					{
						int num5;
						if (!current.StartsWith(_003CModule_003E.smethod_5<string>(-96079670), StringComparison.Ordinal))
						{
							num = 600243349;
							num5 = 600243349;
						}
						else
						{
							num = 627406315;
							num5 = 627406315;
						}
						continue;
					}
					case 1u:
						current = enumerator.Current;
						num = 1278360278;
						continue;
					case 0u:
					{
						int num3;
						if (current.Contains(_003CModule_003E.smethod_2<string>(-228595476), StringComparison.Ordinal))
						{
							num = 611864844;
							num3 = 611864844;
						}
						else
						{
							num = 600243349;
							num3 = 600243349;
						}
						continue;
					}
					default:
						goto end_IL_0132;
					case 9u:
						break;
					case 5u:
						throw new TacException(_003CModule_003E.smethod_3<string>(1500652809));
					case 8u:
						goto end_IL_0132;
					}
					goto IL_0179;
					continue;
					end_IL_0132:
					break;
				}
				break;
			}
		}
		tacAdb.Sync();
		Save(null);
	}

	private static string Leaf(string path)
	{
		return path.Substring(path.LastIndexOf('/') + 1);
	}

	static TacGlRepair()
	{
		while (true)
		{
			int num = 1778354585;
			while (true)
			{
				switch ((uint)(num ^ 0x30BD4ABF) % 4u)
				{
				case 3u:
					ManifestFile__BackingField = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), _003CModule_003E.smethod_4<string>(-1835500690), _003CModule_003E.smethod_2<string>(1658562565));
					num = 242564986;
					continue;
				case 2u:
					Caches = new string[3]
					{
						_003CModule_003E.smethod_3<string>(301692811),
						_003CModule_003E.smethod_2<string>(289141304),
						_003CModule_003E.smethod_2<string>(-1385777980)
					};
					num = 1450063564;
					continue;
				default:
					return;
				case 0u:
					break;
				case 1u:
					return;
				}
				break;
			}
		}
	}
}
