using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading;
using PanelLoop.Core.Licensing;
using PanelLoop.Core.Tac;

namespace PanelLoop.Core.Cloud;

public static class KeymapSession
{
	private sealed class Delivered
	{
		public string Xml { get; set; } = "";

		public int Width { get; set; }

		public int Height { get; set; }

		public double Hud { get; set; } = 1.0;

		public TacScalePreset Picture { get; set; } = TacScalePreset.Unknown;

		public string Issue { get; set; } = "";

		public DateTime Started { get; set; }
	}

	private sealed class Lock : IDisposable
	{
		private readonly Mutex _m;

		private readonly bool _mine;

		public Lock(Mutex m)
		{
			_m = m;
			try
			{
				_mine = m.WaitOne(TimeSpan.FromSeconds(60.0));
			}
			catch (AbandonedMutexException)
			{
				_mine = true;
			}
			if (!_mine)
			{
				throw new TacException(_003CModule_003E.smethod_6<string>(-606668948));
			}
		}

		public void Dispose()
		{
			if (_mine)
			{
				while (true)
				{
					int num = -1563666184;
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)(num ^ -116413083)) % 3)
						{
						case 1u:
							_m.ReleaseMutex();
							num = (int)(num2 * 2040008444) ^ -1366685064;
							continue;
						case 0u:
							break;
						default:
							goto end_IL_003f;
						}
						break;
					}
					continue;
					end_IL_003f:
					break;
				}
			}
			_m.Dispose();
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass22_0
	{
		public int oldKey;

		public List<JournalEntry> gone;

		internal bool _003CProKeyChanged_003Eb__2(JournalEntry e)
		{
			if (e.Kind == _003CModule_003E.smethod_3<string>(-277410242))
			{
				return smethod_1(e, oldKey);
			}
			return false;
		}

		internal bool method_0(JournalEntry e)
		{
			(double, double)? tuple = default;
			JournalEntry e2 = default;
			(double X, double Y) p = default;
			while (true)
			{
				int num = 54876963;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ 0x5756F081)) % 7)
					{
					case 3u:
					{
						int num3;
						int num4;
						if (tuple.HasValue)
						{
							num3 = 426945368;
							num4 = 426945368;
						}
						else
						{
							num3 = 97190603;
							num4 = 97190603;
						}
						num = num3 ^ ((int)num2 * -1676462333);
						continue;
					}
					case 2u:
						e2 = e;
						num = ((int)num2 * -1982675352) ^ -473010682;
						continue;
					case 1u:
						tuple = KeymapXml.Spot(e2.Xml);
						num = (int)(num2 * 735027058) ^ -783334923;
						continue;
					case 0u:
						p = tuple.GetValueOrDefault();
						num = ((int)num2 * -676627071) ^ -1613854217;
						continue;
					case 4u:
						break;
					default:
						return false;
					case 6u:
						return gone.Any((JournalEntry g) =>
						{
							if (g.Width == e2.Width)
							{
								(double, double) valueOrDefault = default;
								(double, double)? tuple2 = default;
								while (true)
								{
									int num5 = 987949826;
									while (true)
									{
										uint num6;
										switch ((num6 = (uint)(num5 ^ 0x172F9392)) % 7)
										{
										case 6u:
											valueOrDefault = tuple2.GetValueOrDefault();
											num5 = (int)(num6 * 462170988) ^ -1925588576;
											continue;
										case 4u:
										{
											tuple2 = KeymapXml.Spot(g.Xml);
											int num9;
											int num10;
											if (!tuple2.HasValue)
											{
												num9 = -1288299043;
												num10 = -1288299043;
											}
											else
											{
												num9 = -1775328084;
												num10 = -1775328084;
											}
											num5 = num9 ^ (int)(num6 * 1621817208);
											continue;
										}
										case 2u:
										{
											int num11;
											int num12;
											if (Math.Abs(p.X - valueOrDefault.Item1) > 0.03)
											{
												num11 = 1843935457;
												num12 = 1843935457;
											}
											else
											{
												num11 = 755375096;
												num12 = 755375096;
											}
											num5 = num11 ^ (int)(num6 * 898644666);
											continue;
										}
										case 1u:
										{
											int num7;
											int num8;
											if (g.Height == e2.Height)
											{
												num7 = -1609742673;
												num8 = -1609742673;
											}
											else
											{
												num7 = -29049547;
												num8 = -29049547;
											}
											num5 = num7 ^ ((int)num6 * -69634809);
											continue;
										}
										case 0u:
											break;
										case 5u:
											return Math.Abs(p.Y - valueOrDefault.Item2) <= 0.03;
										default:
											goto end_IL_010d;
										}
										break;
									}
									continue;
									end_IL_010d:
									break;
								}
							}
							return false;
						});
					}
					break;
				}
			}
		}

		internal bool _003CProKeyChanged_003Eb__4(JournalEntry e)
		{
			if (e.Kind == _003CModule_003E.smethod_2<string>(-1868264736))
			{
				return smethod_1(e, oldKey);
			}
			return false;
		}
	}

	[CompilerGenerated]
	private static string? DirForTests__BackingField;

	private const double MovedBy = 0.0006;

	private const double SameButton = 0.03;

	internal static string? DirForTests
	{
		[CompilerGenerated]
		set
		{
			DirForTests__BackingField = value;
		}
	}

	private static string Dir => DirForTests__BackingField ?? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), _003CModule_003E.smethod_4<string>(-1835500690), _003CModule_003E.smethod_4<string>(1177308285));

	private static string SessionFile => Path.Combine(Dir, _003CModule_003E.smethod_6<string>(1769340533));

	private static string JournalFile => Path.Combine(Dir, _003CModule_003E.smethod_6<string>(-1455655927));

	private static string ResetFile => Path.Combine(Dir, _003CModule_003E.smethod_5<string>(1183633986));

	public static bool Active => File.Exists(SessionFile);

	public static int JournalCount => LoadJournal().Count;

	public static bool ForgetPending => File.Exists(ResetFile);

	public static IReadOnlyList<string> Prepare(TacEnvironment env, TacScalePreset picture, Action<string> log)
	{
		Lock obj = Gate();
		try
		{
			if (!TacRunning(env))
			{
				goto IL_0608;
			}
			goto IL_0797;
			IL_0608:
			FinishLocked(env);
			TacDisplayState d = new TacConfigStore(env).Read();
			ProKeymapSettings proKeymapSettings = TacProKeymap.Load();
			bool proUnlocked = TacLicense.ProUnlocked;
			KeymapAsk keymapAsk = new KeymapAsk
			{
				Picture = picture,
				Width = d.Width,
				Height = d.Height,
				Dpi = d.Dpi,
				Pro = false,
				Settings = null,
				TravelInches = TacCameraTuning.TravelInches,
				AutoCapture = TacCameraTuning.AutoCapture,
				ShiftToRun = TacCameraTuning.ShiftToRun,
				FourKFull = TacStore.KeepsAndroid(env),
				Journal = LoadJournal()
			};
			OwnLayouts.Own own = OwnLayouts.Load(picture);
			if ((object)own != null)
			{
				keymapAsk.Own = own.Xml;
				keymapAsk.OwnWidth = own.Width;
				keymapAsk.OwnHeight = own.Height;
				keymapAsk.OwnHud = own.Hud;
			}
			CloudAsk cloudAsk = CloudClient.NewAsk(!proUnlocked);
			int num = 1161155715;
			goto IL_0700;
			IL_0797:
			num = 185423762;
			goto IL_0700;
			IL_0700:
			List<JournalEntry> journal = default;
			List<string> list = default;
			double hud = default;
			string fit = default;
			bool flag = default;
			TacScalePreset? lastPicture = default;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = default;
			string xml = default;
			KeymapAnswer keymapAnswer = default;
			HashSet<string> hashSet = default;
			string text2 = default;
			string text = default;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x4FB3E228)) % 33)
				{
				case 32u:
					keymapAsk.Journal = Merge(journal, list.Select((string el) => new JournalEntry
					{
						Kind = _003CModule_003E.smethod_4<string>(-1437416347),
						Xml = el,
						Width = d.Width,
						Height = d.Height,
						Hud = hud,
						Fit = fit
					}).ToList());
					num = (int)((num2 * 967177003) ^ 0x6C2B6319);
					continue;
				case 31u:
					cloudAsk = CloudClient.NewAsk(cloudAsk.Lease == null);
					num = ((int)num2 * -423279527) ^ 0x277A336F;
					continue;
				case 30u:
				{
					int num12;
					int num13;
					if (!flag)
					{
						num12 = -1993928281;
						num13 = -1993928281;
					}
					else
					{
						num12 = -351577940;
						num13 = -351577940;
					}
					num = num12 ^ (int)(num2 * 394866055);
					continue;
				}
				case 29u:
					proKeymapSettings.LastPicture = picture;
					TacProKeymap.Save(proKeymapSettings);
					num = (int)(num2 * 1663711465) ^ -1543220985;
					continue;
				case 28u:
					SaveJournal(keymapAsk.Journal);
					num = ((int)num2 * -1276240219) ^ 0x4ED9A73A;
					continue;
				case 27u:
					cloudAsk.Keymap = keymapAsk;
					num = ((int)num2 * -109394823) ^ 0x7EB3932;
					continue;
				case 26u:
					lastPicture = proKeymapSettings.LastPicture;
					hud = TacPicture.HudScale(lastPicture ?? picture, d.Width, d.Height, keymapAsk.FourKFull);
					fit = JournalEntry.FitFor(picture, d.Width, d.Height);
					num = (int)((num2 * 301972195) ^ 0x5FE0D315);
					continue;
				case 25u:
					break;
				case 24u:
					goto IL_018e;
				case 23u:
				{
					int num8;
					int num9;
					if (!flag)
					{
						num8 = -1489640828;
						num9 = -1489640828;
					}
					else
					{
						num8 = -683436857;
						num9 = -683436857;
					}
					num = num8 ^ (int)(num2 * 2063347876);
					continue;
				}
				case 22u:
					defaultInterpolatedStringHandler2.AppendLiteral(_003CModule_003E.smethod_2<string>(1323273424));
					defaultInterpolatedStringHandler2.AppendFormatted(list.Count);
					num = 658634253;
					continue;
				case 21u:
					xml = keymapAnswer.Xml;
					TacKeymapProfiles.ApplyXml(env, xml, _003CModule_003E.smethod_5<string>(-580648603), log);
					num = 713604749;
					continue;
				case 20u:
				{
					int num16;
					int num17;
					if (list.Count > 0)
					{
						num16 = 1172029619;
						num17 = 1172029619;
					}
					else
					{
						num16 = 711241974;
						num17 = 711241974;
					}
					num = num16 ^ (int)(num2 * 1549996391);
					continue;
				}
				case 19u:
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler3 = new DefaultInterpolatedStringHandler(41, 3);
					defaultInterpolatedStringHandler3.AppendFormatted(list.Count);
					defaultInterpolatedStringHandler3.AppendLiteral(_003CModule_003E.smethod_3<string>(536481102));
					defaultInterpolatedStringHandler3.AppendFormatted((list.Count == 1) ? "" : _003CModule_003E.smethod_6<string>(1940618632));
					defaultInterpolatedStringHandler3.AppendLiteral(_003CModule_003E.smethod_4<string>(-1699132659));
					defaultInterpolatedStringHandler3.AppendFormatted((list.Count == 1) ? _003CModule_003E.smethod_5<string>(-1867848905) : _003CModule_003E.smethod_4<string>(-723511175));
					defaultInterpolatedStringHandler3.AppendLiteral(_003CModule_003E.smethod_3<string>(-1011522547));
					log(defaultInterpolatedStringHandler3.ToStringAndClear());
					num = 1763707871;
					continue;
				}
				case 18u:
					goto IL_0308;
				case 17u:
					defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(64, 2);
					num = ((int)num2 * -1755558396) ^ 0x588877C6;
					continue;
				case 16u:
					TacLog.Write(_003CModule_003E.smethod_2<string>(-1934045802));
					num = 1552087404;
					continue;
				case 15u:
					SaveJournal(keymapAsk.Journal);
					num = (int)(num2 * 1219786171) ^ -1297391084;
					continue;
				case 14u:
					hashSet.UnionWith(journal.Select((JournalEntry e) => KeymapXml.Identity(KeymapXml.OpenTag(e.Xml))));
					num = 1909418957;
					continue;
				case 13u:
					cloudAsk.Keymap = keymapAsk;
					keymapAnswer = CloudClient.Require(CloudClient.Ask(cloudAsk)).Keymap ?? keymapAnswer;
					num = 334985437;
					continue;
				case 12u:
				{
					text2 = TacKeymapProfiles.TryCurrentXml(env);
					int num14;
					int num15;
					if (text2 != null)
					{
						num14 = 1861086515;
						num15 = 1861086515;
					}
					else
					{
						num14 = 594790181;
						num15 = 594790181;
					}
					num = num14 ^ (int)(num2 * 1531440551);
					continue;
				}
				case 11u:
				{
					int num10;
					int num11;
					if (lastPicture != picture)
					{
						num10 = -1182437130;
						num11 = -1182437130;
					}
					else
					{
						num10 = -922299879;
						num11 = -922299879;
					}
					num = num10 ^ ((int)num2 * -2031806603);
					continue;
				}
				case 9u:
				{
					list = KeymapXml.PlayerKeys(text2, hashSet);
					int num6;
					int num7;
					if (list != null)
					{
						num6 = -1833496087;
						num7 = -1833496087;
					}
					else
					{
						num6 = -304307369;
						num7 = -304307369;
					}
					num = num6 ^ (int)(num2 * 1250959485);
					continue;
				}
				case 6u:
				{
					text = TacKeymapProfiles.TryOfficialXml(env);
					int num4;
					int num5;
					if (text == null)
					{
						num4 = 236554134;
						num5 = 236554134;
					}
					else
					{
						num4 = 1855732617;
						num5 = 1855732617;
					}
					num = num4 ^ ((int)num2 * -318366198);
					continue;
				}
				case 5u:
					flag = File.Exists(ResetFile);
					num = (int)((num2 * 1585321623) ^ 0x77E91591);
					continue;
				case 4u:
					hashSet = KeymapXml.Identities(keymapAnswer.Xml);
					num = ((int)num2 * -275314823) ^ 0x6F56716A;
					continue;
				case 3u:
					Seal(SessionFile, JsonSerializer.SerializeToUtf8Bytes(new Delivered
					{
						Xml = xml,
						Width = d.Width,
						Height = d.Height,
						Hud = TacPicture.HudScale(picture, d.Width, d.Height, keymapAsk.FourKFull),
						Picture = picture,
						Issue = keymapAnswer.Issue,
						Started = DateTime.Now
					}));
					lastPicture = proKeymapSettings.LastPicture;
					num = ((int)num2 * -722965582) ^ -421952356;
					continue;
				case 2u:
					hashSet.UnionWith(KeymapXml.Identities(text));
					num = (int)(num2 * 2110482310) ^ -2125302260;
					continue;
				case 1u:
					defaultInterpolatedStringHandler2.AppendLiteral(_003CModule_003E.smethod_2<string>(-380048965));
					defaultInterpolatedStringHandler2.AppendFormatted(keymapAsk.Journal.Count);
					defaultInterpolatedStringHandler2.AppendLiteral(_003CModule_003E.smethod_3<string>(-1107319697));
					TacLog.Write(defaultInterpolatedStringHandler2.ToStringAndClear());
					num = 990336902;
					continue;
				case 0u:
					goto end_IL_0700;
				case 10u:
					goto IL_0797;
				case 7u:
					throw new TacException(_003CModule_003E.smethod_3<string>(-303991844));
				default:
				{
					if (flag)
					{
						try
						{
							File.Delete(ResetFile);
						}
						catch
						{
						}
					}
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(41, 5);
					while (true)
					{
						int num3 = 1842612020;
						while (true)
						{
							switch ((num2 = (uint)(num3 ^ 0x4FB3E228)) % 7)
							{
							case 5u:
								defaultInterpolatedStringHandler.AppendFormatted(picture);
								num3 = (int)((num2 * 2112406794) ^ 0x6401D160);
								continue;
							case 3u:
								defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_6<string>(-1269293876));
								num3 = 1559219650;
								continue;
							case 2u:
								defaultInterpolatedStringHandler.AppendFormatted(_003CModule_003E.smethod_4<string>(346674889));
								defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_4<string>(1192047839));
								defaultInterpolatedStringHandler.AppendFormatted(keymapAsk.Journal.Count);
								defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_6<string>(1482992884));
								num3 = 272066547;
								continue;
							case 1u:
								defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_2<string>(-1870392673));
								defaultInterpolatedStringHandler.AppendFormatted(d.Width);
								num3 = 905520123;
								continue;
							case 0u:
								defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_2<string>(418390518));
								defaultInterpolatedStringHandler.AppendFormatted(d.Height);
								defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_4<string>(1192047839));
								num3 = 927557114;
								continue;
							case 6u:
								break;
							default:
								TacLog.Write(defaultInterpolatedStringHandler.ToStringAndClear());
								return keymapAnswer.Notes;
							}
							break;
						}
					}
				}
				}
				int num18;
				if (!Active)
				{
					num = 637628462;
					num18 = 637628462;
				}
				else
				{
					num = 990336902;
					num18 = 990336902;
				}
				continue;
				IL_0308:
				keymapAnswer = CloudClient.Require(CloudClient.Ask(cloudAsk)).Keymap ?? throw new CloudUnavailableException(_003CModule_003E.smethod_6<string>(699369697));
				journal = keymapAsk.Journal;
				num = 787666957;
				continue;
				IL_018e:
				int num19;
				if (File.Exists(JournalFile))
				{
					num = 646639430;
					num19 = 646639430;
				}
				else
				{
					num = 677010430;
					num19 = 677010430;
				}
				continue;
				end_IL_0700:
				break;
			}
			goto IL_0608;
		}
		finally
		{
			if (obj != null)
			{
				while (true)
				{
					IL_094d:
					int num20 = 925548952;
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)(num20 ^ 0x4FB3E228)) % 3)
						{
						case 1u:
							goto IL_091b;
						default:
							goto end_IL_092f;
						case 0u:
							break;
						case 2u:
							goto end_IL_092f;
						}
						goto IL_094d;
						IL_091b:
						((IDisposable)obj).Dispose();
						num20 = (int)((num2 * 1522989598) ^ 0x6434C687);
						continue;
						end_IL_092f:
						break;
					}
					break;
				}
			}
		}
	}

	public static bool Finish(TacEnvironment env)
	{
		Lock obj = Gate();
		try
		{
			return FinishLocked(env);
		}
		finally
		{
			if (obj != null)
			{
				while (true)
				{
					IL_0044:
					int num = 1414159044;
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)(num ^ 0x20FF886)) % 3)
						{
						case 2u:
							goto IL_0014;
						default:
							goto end_IL_0027;
						case 0u:
							break;
						case 1u:
							goto end_IL_0027;
						}
						goto IL_0044;
						IL_0014:
						((IDisposable)obj).Dispose();
						num = ((int)num2 * -1473567362) ^ 0x7EB8224B;
						continue;
						end_IL_0027:
						break;
					}
					break;
				}
			}
		}
	}

	private static bool FinishLocked(TacEnvironment env)
	{
		if (File.Exists(SessionFile))
		{
			List<JournalEntry> list2 = default;
			List<JournalEntry> list = default;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler3 = default;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = default;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = default;
			string text2 = default;
			bool result = default;
			while (true)
			{
				int num = 1753701161;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ 0x3E618608)) % 4)
					{
					case 1u:
					{
						int num23;
						int num24;
						if (!TacRunning(env))
						{
							num23 = -456656620;
							num24 = -456656620;
						}
						else
						{
							num23 = -925248089;
							num24 = -925248089;
						}
						num = num23 ^ ((int)num2 * -1325394108);
						continue;
					}
					case 2u:
						break;
					default:
					{
						Delivered delivered = null;
						try
						{
							delivered = JsonSerializer.Deserialize<Delivered>(Unseal(SessionFile));
						}
						catch
						{
						}
						string text = TacKeymapProfiles.TryCurrentXml(env);
						while (true)
						{
							int num3 = 1502165938;
							while (true)
							{
								switch ((num2 = (uint)(num3 ^ 0x3E618608)) % 40)
								{
								case 39u:
									TacLog.Write(_003CModule_003E.smethod_5<string>(-946642757));
									num3 = 2091548445;
									continue;
								case 38u:
								{
									int num17;
									int num18;
									if (list2.Count <= 0)
									{
										num17 = -1128535084;
										num18 = -1128535084;
									}
									else
									{
										num17 = -588069548;
										num18 = -588069548;
									}
									num3 = num17 ^ ((int)num2 * -46866192);
									continue;
								}
								case 37u:
									num3 = (int)((num2 * 601963017) ^ 0x7BDBFC80);
									continue;
								case 36u:
									SaveJournal(Merge(list, list2));
									num3 = ((int)num2 * -1083583378) ^ 0x54612F87;
									continue;
								case 35u:
								{
									int num13;
									int num14;
									if (delivered != null)
									{
										num13 = -1773185429;
										num14 = -1773185429;
									}
									else
									{
										num13 = -502238861;
										num14 = -502238861;
									}
									num3 = num13 ^ ((int)num2 * -633627159);
									continue;
								}
								case 34u:
									TacLog.Write(defaultInterpolatedStringHandler3.ToStringAndClear());
									num3 = (int)(num2 * 40057398) ^ -579043695;
									continue;
								case 33u:
									defaultInterpolatedStringHandler2.AppendFormatted(Enumerable.Count(list2, (JournalEntry c) => c.Kind == _003CModule_003E.smethod_6<string>(1066165090)));
									num3 = 438689602;
									continue;
								case 32u:
									defaultInterpolatedStringHandler2.AppendFormatted(list.Count);
									defaultInterpolatedStringHandler2.AppendLiteral(_003CModule_003E.smethod_4<string>(-294712962));
									TacLog.Write(defaultInterpolatedStringHandler2.ToStringAndClear());
									num3 = 1094767430;
									continue;
								case 31u:
									defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(44, 1);
									defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_6<string>(-791882835));
									num3 = 1659679019;
									continue;
								case 30u:
									list2 = Changes(text2, delivered.Xml, delivered.Width, delivered.Height, delivered.Hud, JournalEntry.FitFor(delivered.Picture, delivered.Width, delivered.Height), PlayersOwn(list));
									defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(81, 6);
									num3 = (int)((num2 * 671019494) ^ 0x49EC1891);
									continue;
								case 29u:
									num3 = (int)((num2 * 1674437859) ^ 0x682436B);
									continue;
								case 27u:
									TacLog.Write(_003CModule_003E.smethod_4<string>(-654111795));
									num3 = 1482727870;
									continue;
								case 26u:
								{
									int num16;
									if (text == delivered.Xml)
									{
										num3 = 795343112;
										num16 = 795343112;
									}
									else
									{
										num3 = 1326035069;
										num16 = 1326035069;
									}
									continue;
								}
								case 25u:
									list = LoadJournal();
									num3 = (int)(num2 * 1765649833) ^ -1691854681;
									continue;
								case 24u:
								{
									int num11;
									if (delivered == null)
									{
										num3 = 2131219188;
										num11 = 2131219188;
									}
									else
									{
										num3 = 598444083;
										num11 = 598444083;
									}
									continue;
								}
								case 23u:
									text2 = text;
									num3 = (int)(num2 * 2126910155) ^ -1626947691;
									continue;
								case 22u:
									defaultInterpolatedStringHandler2.AppendLiteral(_003CModule_003E.smethod_5<string>(365309211));
									num3 = 1348933265;
									continue;
								case 21u:
								{
									int num7;
									int num8;
									if (text != delivered.Xml)
									{
										num7 = -434617410;
										num8 = -434617410;
									}
									else
									{
										num7 = -1227919159;
										num8 = -1227919159;
									}
									num3 = num7 ^ ((int)num2 * -1931753643);
									continue;
								}
								case 20u:
									defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_4<string>(427156091));
									num3 = 414388615;
									continue;
								case 19u:
								{
									int num21;
									int num22;
									if (text == null)
									{
										num21 = -712740263;
										num22 = -712740263;
									}
									else
									{
										num21 = -2095896542;
										num22 = -2095896542;
									}
									num3 = num21 ^ (int)(num2 * 1326224951);
									continue;
								}
								case 18u:
									defaultInterpolatedStringHandler3.AppendLiteral(_003CModule_003E.smethod_6<string>(-420880979));
									num3 = 491888074;
									continue;
								case 17u:
									defaultInterpolatedStringHandler2.AppendLiteral(_003CModule_003E.smethod_3<string>(1193863122));
									num3 = 944890332;
									continue;
								case 16u:
								{
									int num19;
									int num20;
									if (text == null)
									{
										num19 = 1042273720;
										num20 = 1042273720;
									}
									else
									{
										num19 = 271447973;
										num20 = 271447973;
									}
									num3 = num19 ^ (int)(num2 * 129578396);
									continue;
								}
								case 14u:
									num3 = (int)(num2 * 274200370) ^ -1485968399;
									continue;
								case 13u:
								{
									int num15;
									if (File.Exists(ResetFile))
									{
										num3 = 483344891;
										num15 = 483344891;
									}
									else
									{
										num3 = 648376920;
										num15 = 648376920;
									}
									continue;
								}
								case 12u:
									defaultInterpolatedStringHandler3.AppendFormatted(KeymapXml.Elements(text).Count);
									num3 = ((int)num2 * -881488426) ^ 0x44386B1A;
									continue;
								case 11u:
								{
									int num12;
									if (text == null)
									{
										num3 = 1933448075;
										num12 = 1933448075;
									}
									else
									{
										num3 = 1957451386;
										num12 = 1957451386;
									}
									continue;
								}
								case 10u:
								{
									int num9;
									int num10;
									if (delivered == null)
									{
										num9 = -1539858213;
										num10 = -1539858213;
									}
									else
									{
										num9 = -752706735;
										num10 = -752706735;
									}
									num3 = num9 ^ (int)(num2 * 826717117);
									continue;
								}
								case 9u:
									defaultInterpolatedStringHandler2.AppendFormatted(Enumerable.Count(list2, (JournalEntry c) => c.Kind == _003CModule_003E.smethod_5<string>(1981310475)));
									defaultInterpolatedStringHandler2.AppendLiteral(_003CModule_003E.smethod_5<string>(924624585));
									defaultInterpolatedStringHandler2.AppendLiteral(_003CModule_003E.smethod_4<string>(1885024129));
									num3 = 546405192;
									continue;
								case 8u:
								{
									int num5;
									int num6;
									if (text2 != delivered.Xml)
									{
										num5 = -530873511;
										num6 = -530873511;
									}
									else
									{
										num5 = -799928524;
										num6 = -799928524;
									}
									num3 = num5 ^ (int)(num2 * 1414535292);
									continue;
								}
								case 7u:
									TacLog.Write(defaultInterpolatedStringHandler.ToStringAndClear());
									num3 = (int)(num2 * 779826714) ^ -1642636174;
									continue;
								case 6u:
									defaultInterpolatedStringHandler2.AppendLiteral(_003CModule_003E.smethod_5<string>(1204282272));
									num3 = 1625146017;
									continue;
								case 5u:
									defaultInterpolatedStringHandler2.AppendLiteral(_003CModule_003E.smethod_5<string>(-1685513827));
									defaultInterpolatedStringHandler2.AppendFormatted(KeymapXml.Elements(text2).Count);
									num3 = 1819566401;
									continue;
								case 4u:
									defaultInterpolatedStringHandler2.AppendFormatted(KeymapXml.Elements(delivered.Xml).Count);
									num3 = ((int)num2 * -1266779828) ^ -1568716146;
									continue;
								case 3u:
									defaultInterpolatedStringHandler.AppendFormatted(list2.Count);
									num3 = (int)((num2 * 1736681083) ^ 0x3B86501D);
									continue;
								case 2u:
									defaultInterpolatedStringHandler2.AppendLiteral(_003CModule_003E.smethod_3<string>(-70835078));
									defaultInterpolatedStringHandler2.AppendFormatted(Enumerable.Count(list2, (JournalEntry c) => c.Kind == _003CModule_003E.smethod_2<string>(-1868264736)));
									num3 = 860755022;
									continue;
								case 1u:
									TacLog.Write(_003CModule_003E.smethod_2<string>(-347158432));
									num3 = 247090781;
									continue;
								case 0u:
									defaultInterpolatedStringHandler3 = new DefaultInterpolatedStringHandler(34, 1);
									defaultInterpolatedStringHandler3.AppendLiteral(_003CModule_003E.smethod_2<string>(1235473064));
									num3 = 232191636;
									continue;
								case 15u:
									break;
								default:
									try
									{
										TacKeymapProfiles.RestoreOfficial(env);
									}
									catch (Exception ex) when ((ex is TacException || ex is InvalidOperationException || ex is IOException) ? true : false)
									{
										while (true)
										{
											int num4 = 310675846;
											while (true)
											{
												switch ((num2 = (uint)(num4 ^ 0x3E618608)) % 3)
												{
												case 1u:
													goto IL_072f;
												case 2u:
													break;
												default:
													return result;
												}
												break;
												IL_072f:
												TacLog.Write(_003CModule_003E.smethod_5<string>(-2040881896) + ex.Message);
												result = false;
												num4 = 148235017;
											}
										}
									}
									try
									{
										File.Delete(SessionFile);
									}
									catch
									{
									}
									return true;
								}
								break;
							}
						}
					}
					case 3u:
						goto end_IL_005b;
					}
					break;
				}
				continue;
				end_IL_005b:
				break;
			}
		}
		return false;
	}

	internal static List<JournalEntry> Changes(string live, string delivered, int width, int height, double hud, string? fit = null, IReadOnlySet<string>? playersOwn = null)
	{
		List<JournalEntry> list = new List<JournalEntry>();
		Dictionary<string, string> dictionary = (from e in KeymapXml.Elements(delivered)
			group e by KeymapXml.Identity(KeymapXml.OpenTag(e))).ToDictionary((IGrouping<string, string> g) => g.Key, (IGrouping<string, string> g) => g.First());
		using (List<string>.Enumerator enumerator = KeymapXml.PlayerKeys(live, dictionary.Keys).GetEnumerator())
		{
			while (true)
			{
				IL_0121:
				int num;
				int num2;
				if (!enumerator.MoveNext())
				{
					num = 1541067573;
					num2 = 1541067573;
				}
				else
				{
					num = 1992921727;
					num2 = 1992921727;
				}
				while (true)
				{
					uint num3;
					switch ((num3 = (uint)(num ^ 0x21545490)) % 4)
					{
					case 3u:
					{
						string current = enumerator.Current;
						list.Add(new JournalEntry
						{
							Kind = _003CModule_003E.smethod_6<string>(1066165090),
							Xml = current,
							Width = width,
							Height = height,
							Hud = hud,
							Fit = fit
						});
						num = 1751144660;
						continue;
					}
					case 2u:
						num = 1992921727;
						continue;
					default:
						goto end_IL_00f0;
					case 0u:
						break;
					case 1u:
						goto end_IL_00f0;
					}
					goto IL_0121;
					continue;
					end_IL_00f0:
					break;
				}
				break;
			}
		}
		Dictionary<string, List<string>> dictionary2 = (from e in KeymapXml.Elements(delivered)
			group e by KeymapXml.Identity(KeymapXml.OpenTag(e))).ToDictionary((IGrouping<string, string> g) => g.Key, (IGrouping<string, string> g) => g.ToList());
		IEnumerator<IGrouping<string, string>> enumerator2 = (from e in KeymapXml.Elements(live)
			group e by KeymapXml.Identity(KeymapXml.OpenTag(e))).GetEnumerator();
		try
		{
			List<string> value = default;
			while (enumerator2.MoveNext())
			{
				while (true)
				{
					IGrouping<string, string> current2 = enumerator2.Current;
					int num4 = 333781316;
					List<(double X, double Y)> oursAt;
					while (true)
					{
						uint num3;
						switch ((num3 = (uint)(num4 ^ 0x21545490)) % 5)
						{
						case 4u:
							break;
						case 3u:
							num4 = 699140802;
							continue;
						case 1u:
							goto IL_020e;
						case 2u:
							goto end_IL_0230;
						default:
							goto IL_026d;
						}
						if (current2.Count() <= value.Count)
						{
							goto end_IL_0256;
						}
						num4 = ((int)num3 * -710037972) ^ -2074095274;
						continue;
						IL_026d:
						oursAt = (from p in value.Select(KeymapXml.Spot)
							where p.HasValue
							select p.Value).ToList();
						IEnumerator<string> enumerator3 = current2.Where((string e) =>
						{
							if (!KeymapXml.Managed(KeymapXml.OpenTag(e)))
							{
								(double, double)? tuple2 = default;
								(double X, double Y) p;
								while (true)
								{
									int num29 = 652389188;
									while (true)
									{
										uint num30;
										switch ((num30 = (uint)(num29 ^ 0x25A51B1)) % 4)
										{
										case 1u:
										{
											tuple2 = KeymapXml.Spot(e);
											int num31;
											int num32;
											if (!tuple2.HasValue)
											{
												num31 = 503630700;
												num32 = 503630700;
											}
											else
											{
												num31 = 233578179;
												num32 = 233578179;
											}
											num29 = num31 ^ ((int)num30 * -1405045483);
											continue;
										}
										case 2u:
											break;
										case 3u:
											p = tuple2.GetValueOrDefault();
											return !oursAt.Any(((double X, double Y) q) => Math.Abs(p.X - q.X) <= 0.0006 && Math.Abs(p.Y - q.Y) <= 0.0006);
										default:
											goto end_IL_0068;
										}
										break;
									}
									continue;
									end_IL_0068:
									break;
								}
							}
							return false;
						}).Take(current2.Count() - value.Count).GetEnumerator();
						try
						{
							while (true)
							{
								IL_03c3:
								int num5;
								int num6;
								if (!enumerator3.MoveNext())
								{
									num5 = 197548935;
									num6 = 197548935;
								}
								else
								{
									num5 = 90022370;
									num6 = 90022370;
								}
								while (true)
								{
									switch ((num3 = (uint)(num5 ^ 0x21545490)) % 4)
									{
									case 2u:
									{
										string current3 = enumerator3.Current;
										list.Add(new JournalEntry
										{
											Kind = _003CModule_003E.smethod_3<string>(1290946048),
											Xml = current3,
											Width = width,
											Height = height,
											Hud = hud,
											Fit = fit
										});
										num5 = 748753609;
										continue;
									}
									case 0u:
										num5 = 90022370;
										continue;
									default:
										goto end_IL_0392;
									case 1u:
										break;
									case 3u:
										goto end_IL_0392;
									}
									goto IL_03c3;
									continue;
									end_IL_0392:
									break;
								}
								break;
							}
						}
						finally
						{
							if (enumerator3 != null)
							{
								while (true)
								{
									IL_040c:
									int num7 = 1463921536;
									while (true)
									{
										switch ((num3 = (uint)(num7 ^ 0x21545490)) % 3)
										{
										case 2u:
											goto IL_03d9;
										default:
											goto end_IL_03ee;
										case 0u:
											break;
										case 1u:
											goto end_IL_03ee;
										}
										goto IL_040c;
										IL_03d9:
										enumerator3.Dispose();
										num7 = (int)((num3 * 1782056264) ^ 0x712A1919);
										continue;
										end_IL_03ee:
										break;
									}
									break;
								}
							}
						}
						goto end_IL_0256;
						IL_020e:
						if (!dictionary2.TryGetValue(current2.Key, out value))
						{
							goto end_IL_0256;
						}
						num4 = ((int)num3 * -1560636169) ^ -1079249640;
						continue;
						end_IL_0230:
						break;
					}
					continue;
					end_IL_0256:
					break;
				}
			}
		}
		finally
		{
			if (enumerator2 != null)
			{
				while (true)
				{
					IL_045b:
					int num8 = 1692110082;
					while (true)
					{
						uint num3;
						switch ((num3 = (uint)(num8 ^ 0x21545490)) % 3)
						{
						case 2u:
							goto IL_0428;
						default:
							goto end_IL_043d;
						case 0u:
							break;
						case 1u:
							goto end_IL_043d;
						}
						goto IL_045b;
						IL_0428:
						enumerator2.Dispose();
						num8 = (int)((num3 * 2084201229) ^ 0x299ADC7E);
						continue;
						end_IL_043d:
						break;
					}
					break;
				}
			}
		}
		Dictionary<string, int> dictionary3 = (from e in KeymapXml.Elements(live)
			group e by KeymapXml.Identity(KeymapXml.OpenTag(e))).ToDictionary((IGrouping<string, string> g) => g.Key, (IGrouping<string, string> g) => g.Count());
		using (List<string>.Enumerator enumerator = KeymapXml.Elements(live).GetEnumerator())
		{
			string text2 = default;
			string text = default;
			string current4 = default;
			(double, double)? tuple = default;
			string value2 = default;
			(double, double) valueOrDefault = default;
			(double, double) valueOrDefault2 = default;
			while (true)
			{
				IL_07bf:
				int num9;
				int num10;
				if (!enumerator.MoveNext())
				{
					num9 = 1932501290;
					num10 = 1932501290;
				}
				else
				{
					num9 = 1152088640;
					num10 = 1152088640;
				}
				while (true)
				{
					uint num3;
					switch ((num3 = (uint)(num9 ^ 0x21545490)) % 13)
					{
					case 12u:
						list.Add((playersOwn == null || !playersOwn.Contains(text2)) ? new JournalEntry
						{
							Kind = _003CModule_003E.smethod_3<string>(1007640599),
							Xml = KeymapXml.SelfClosing(text),
							Width = width,
							Height = height,
							Hud = hud,
							Fit = fit
						} : new JournalEntry
						{
							Kind = _003CModule_003E.smethod_2<string>(-802213561),
							Xml = current4,
							Width = width,
							Height = height,
							Hud = hud,
							Fit = fit
						});
						num9 = 1465216465;
						continue;
					case 11u:
					{
						tuple = KeymapXml.Spot(current4);
						int num17;
						int num18;
						if (tuple.HasValue)
						{
							num17 = 109692861;
							num18 = 109692861;
						}
						else
						{
							num17 = 1954089377;
							num18 = 1954089377;
						}
						num9 = num17 ^ (int)(num3 * 896745406);
						continue;
					}
					case 9u:
					{
						int num13;
						int num14;
						if (dictionary.TryGetValue(text2, out value2))
						{
							num13 = 1561141064;
							num14 = 1561141064;
						}
						else
						{
							num13 = 233050817;
							num14 = 233050817;
						}
						num9 = num13 ^ ((int)num3 * -349630923);
						continue;
					}
					case 7u:
					{
						text = KeymapXml.OpenTag(current4);
						text2 = KeymapXml.Identity(text);
						if (dictionary3[text2] <= (dictionary2.TryGetValue(text2, out var value3) ? value3.Count : 0))
						{
							num9 = 1670967360;
							continue;
						}
						break;
					}
					case 6u:
						current4 = enumerator.Current;
						num9 = 1532266145;
						continue;
					case 5u:
					{
						int num19;
						int num20;
						if (Math.Abs(valueOrDefault.Item2 - valueOrDefault2.Item2) <= 0.0006)
						{
							num19 = 684569887;
							num20 = 684569887;
						}
						else
						{
							num19 = 1092589311;
							num20 = 1092589311;
						}
						num9 = num19 ^ (int)(num3 * 1976511733);
						continue;
					}
					case 4u:
					{
						int num21;
						int num22;
						if (tuple.HasValue)
						{
							num21 = 1467030438;
							num22 = 1467030438;
						}
						else
						{
							num21 = 384912262;
							num22 = 384912262;
						}
						num9 = num21 ^ (int)(num3 * 1111127813);
						continue;
					}
					case 3u:
					{
						int num15;
						int num16;
						if (Slide(text) == Slide(KeymapXml.OpenTag(value2)))
						{
							num15 = 1777581057;
							num16 = 1777581057;
						}
						else
						{
							num15 = 2102438384;
							num16 = 2102438384;
						}
						num9 = num15 ^ ((int)num3 * -730529143);
						continue;
					}
					case 2u:
					{
						valueOrDefault2 = tuple.GetValueOrDefault();
						int num11;
						int num12;
						if (Math.Abs(valueOrDefault.Item1 - valueOrDefault2.Item1) <= 0.0006)
						{
							num11 = 1320641819;
							num12 = 1320641819;
						}
						else
						{
							num11 = 2128380328;
							num12 = 2128380328;
						}
						num9 = num11 ^ (int)(num3 * 391495304);
						continue;
					}
					case 1u:
						valueOrDefault = tuple.GetValueOrDefault();
						tuple = KeymapXml.Spot(value2);
						num9 = (int)((num3 * 1225513463) ^ 0x6246C580);
						continue;
					case 0u:
						num9 = 1152088640;
						continue;
					default:
						goto end_IL_0769;
					case 10u:
						break;
					case 8u:
						goto end_IL_0769;
					}
					goto IL_07bf;
					continue;
					end_IL_0769:
					break;
				}
				break;
			}
		}
		HashSet<string> hashSet = KeymapXml.Identities(live);
		using (Dictionary<string, string>.Enumerator enumerator4 = dictionary.GetEnumerator())
		{
			KeyValuePair<string, string> current5 = default;
			string key = default;
			string value4 = default;
			string openTag = default;
			string item = default;
			while (true)
			{
				IL_095b:
				int num23;
				int num24;
				if (enumerator4.MoveNext())
				{
					num23 = 1670252789;
					num24 = 1670252789;
				}
				else
				{
					num23 = 1663905526;
					num24 = 1663905526;
				}
				while (true)
				{
					uint num3;
					switch ((num3 = (uint)(num23 ^ 0x21545490)) % 10)
					{
					case 9u:
						current5.Deconstruct(out key, out value4);
						num23 = ((int)num3 * -1240090756) ^ -568284023;
						continue;
					case 8u:
						num23 = 1670252789;
						continue;
					case 7u:
						current5 = enumerator4.Current;
						num23 = 1679307807;
						continue;
					case 5u:
					{
						int num27;
						int num28;
						if (!KeymapXml.Managed(openTag))
						{
							num27 = -289170263;
							num28 = -289170263;
						}
						else
						{
							num27 = -1810946467;
							num28 = -1810946467;
						}
						num23 = num27 ^ (int)(num3 * 362640471);
						continue;
					}
					case 4u:
						list.Add(new JournalEntry
						{
							Kind = _003CModule_003E.smethod_6<string>(-536277172),
							Xml = KeymapXml.SelfClosing(openTag),
							Width = width,
							Height = height,
							Hud = hud,
							Fit = fit
						});
						num23 = 715815400;
						continue;
					case 3u:
					{
						int num25;
						int num26;
						if (!hashSet.Contains(item))
						{
							num25 = -1408720707;
							num26 = -1408720707;
						}
						else
						{
							num25 = -1999541994;
							num26 = -1999541994;
						}
						num23 = num25 ^ ((int)num3 * -593231550);
						continue;
					}
					case 2u:
						openTag = KeymapXml.OpenTag(value4);
						num23 = (int)((num3 * 1975123525) ^ 0x209077AB);
						continue;
					case 1u:
						item = key;
						num23 = ((int)num3 * -658495932) ^ -1202320400;
						continue;
					default:
						goto end_IL_0911;
					case 0u:
						break;
					case 6u:
						goto end_IL_0911;
					}
					goto IL_095b;
					continue;
					end_IL_0911:
					break;
				}
				break;
			}
		}
		return list;
	}

	private static string Slide(string tag)
	{
		return Regex.Match(tag, _003CModule_003E.smethod_5<string>(1701652788)).Groups[1].Value;
	}

	public static void ProKeyChanged(int oldKey, int newKey)
	{
		_003C_003Ec__DisplayClass22_0 CS_0024_003C_003E8__locals8 = new _003C_003Ec__DisplayClass22_0();
		int value = default;
		List<JournalEntry> list3 = default;
		JournalEntry current = default;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = default;
		while (true)
		{
			int num = 1853918083;
			while (true)
			{
				int num19;
				uint num2;
				switch ((num2 = (uint)(num ^ 0x602FB1E6)) % 4)
				{
				case 1u:
				{
					CS_0024_003C_003E8__locals8.oldKey = oldKey;
					int num20;
					if (CS_0024_003C_003E8__locals8.oldKey != newKey)
					{
						num19 = -1912758456;
						num20 = -1912758456;
					}
					else
					{
						num19 = -1688910006;
						num20 = -1688910006;
					}
					goto IL_002e;
				}
				case 3u:
					break;
				case 0u:
					return;
				default:
				{
					Lock obj = Gate();
					try
					{
						List<JournalEntry> list = LoadJournal();
						while (true)
						{
							int num3 = 1813310658;
							while (true)
							{
								int num13;
								switch ((num2 = (uint)(num3 ^ 0x602FB1E6)) % 6)
								{
								case 3u:
									value = KeymapXml.TacCode(newKey);
									list3 = new List<JournalEntry>();
									num3 = (int)(num2 * 1629723101) ^ -420156454;
									continue;
								case 2u:
								{
									int num16;
									int num17;
									if (list.Count != 0)
									{
										num16 = -983184910;
										num17 = -983184910;
									}
									else
									{
										num16 = -1421343019;
										num17 = -1421343019;
									}
									num3 = num16 ^ ((int)num2 * -1595204683);
									continue;
								}
								case 0u:
									CS_0024_003C_003E8__locals8.gone = list.Where((JournalEntry e) => e.Kind == _003CModule_003E.smethod_3<string>(-277410242) && smethod_1(e, CS_0024_003C_003E8__locals8.oldKey)).ToList();
									num3 = 1556065041;
									continue;
								case 4u:
									break;
								default:
								{
									using (List<JournalEntry>.Enumerator enumerator = list.GetEnumerator())
									{
										while (true)
										{
											IL_0332:
											int num4;
											int num5;
											if (enumerator.MoveNext())
											{
												num4 = 1741966548;
												num5 = 1741966548;
											}
											else
											{
												num4 = 165020890;
												num5 = 165020890;
											}
											while (true)
											{
												switch ((num2 = (uint)(num4 ^ 0x602FB1E6)) % 10)
												{
												case 9u:
													num4 = 1741966548;
													continue;
												case 8u:
												{
													List<JournalEntry> list2 = list3;
													JournalEntry journalEntry = new JournalEntry
													{
														Kind = current.Kind,
														Width = current.Width,
														Height = current.Height,
														Hud = current.Hud,
														Fit = current.Fit
													};
													string xml = current.Xml;
													string pattern = _003CModule_003E.smethod_4<string>(1943388241);
													DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(12, 1);
													defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_6<string>(-802512885));
													defaultInterpolatedStringHandler.AppendFormatted(value);
													defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_6<string>(-481137583));
													journalEntry.Xml = Regex.Replace(xml, pattern, defaultInterpolatedStringHandler.ToStringAndClear());
													list2.Add(journalEntry);
													num4 = 232321083;
													continue;
												}
												case 6u:
												{
													current = enumerator.Current;
													int num8;
													if (CS_0024_003C_003E8__locals8.gone.Contains(current))
													{
														num4 = 232321083;
														num8 = 232321083;
													}
													else
													{
														num4 = 1058952198;
														num8 = 1058952198;
													}
													continue;
												}
												case 5u:
												{
													int num12;
													if (current.Kind == _003CModule_003E.smethod_6<string>(-275069443))
													{
														num4 = 1648571544;
														num12 = 1648571544;
													}
													else
													{
														num4 = 1940145569;
														num12 = 1940145569;
													}
													continue;
												}
												case 4u:
												{
													int num9;
													int num10;
													if (!smethod_1(current, CS_0024_003C_003E8__locals8.oldKey))
													{
														num9 = 1162154715;
														num10 = 1162154715;
													}
													else
													{
														num9 = 2092627898;
														num10 = 2092627898;
													}
													num4 = num9 ^ (int)(num2 * 1504214147);
													continue;
												}
												case 3u:
													list3.Add(current);
													num4 = 232321083;
													continue;
												case 2u:
												{
													int num11;
													if (current.Kind == _003CModule_003E.smethod_6<string>(1066165090))
													{
														num4 = 1832582157;
														num11 = 1832582157;
													}
													else
													{
														num4 = 1728892677;
														num11 = 1728892677;
													}
													continue;
												}
												case 1u:
												{
													int num6;
													int num7;
													if (CS_0024_003C_003E8__locals8.method_0(current))
													{
														num6 = 451918659;
														num7 = 451918659;
													}
													else
													{
														num6 = 1882948733;
														num7 = 1882948733;
													}
													num4 = num6 ^ ((int)num2 * -1166939032);
													continue;
												}
												default:
													goto end_IL_02e8;
												case 7u:
													break;
												case 0u:
													goto end_IL_02e8;
												}
												goto IL_0332;
												continue;
												end_IL_02e8:
												break;
											}
											break;
										}
									}
									if (list3.Count == list.Count)
									{
										goto IL_03b5;
									}
									goto IL_044a;
								}
								case 5u:
									return;
									IL_044a:
									SaveJournal(list3);
									defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(75, 1);
									num13 = 709122992;
									goto IL_0413;
									IL_0413:
									while (true)
									{
										switch ((num2 = (uint)(num13 ^ 0x602FB1E6)) % 9)
										{
										case 8u:
											defaultInterpolatedStringHandler2.AppendLiteral(_003CModule_003E.smethod_6<string>(774789457));
											num13 = 62874654;
											continue;
										case 6u:
										{
											int num14;
											int num15;
											if (list.Any((JournalEntry e) => e.Kind == _003CModule_003E.smethod_2<string>(-1868264736) && smethod_1(e, CS_0024_003C_003E8__locals8.oldKey)))
											{
												num14 = 930691194;
												num15 = 930691194;
											}
											else
											{
												num14 = 151649216;
												num15 = 151649216;
											}
											num13 = num14 ^ (int)(num2 * 2147259311);
											continue;
										}
										case 5u:
											break;
										case 3u:
											defaultInterpolatedStringHandler2.AppendFormatted(list.Count - list3.Count);
											num13 = ((int)num2 * -957992146) ^ 0x5DB3367D;
											continue;
										case 2u:
											TacLog.Write(defaultInterpolatedStringHandler2.ToStringAndClear());
											num13 = (int)(num2 * 1184547512) ^ -1090016527;
											continue;
										case 0u:
											defaultInterpolatedStringHandler2.AppendLiteral(_003CModule_003E.smethod_4<string>(-2086791356));
											num13 = 943502599;
											continue;
										default:
											return;
										case 7u:
											goto IL_044a;
										case 1u:
											return;
										case 4u:
											return;
										}
										break;
									}
									goto IL_03b5;
									IL_03b5:
									num13 = 1848781964;
									goto IL_0413;
								}
								break;
							}
						}
					}
					finally
					{
						if (obj != null)
						{
							while (true)
							{
								IL_049f:
								int num18 = 657683;
								while (true)
								{
									switch ((num2 = (uint)(num18 ^ 0x602FB1E6)) % 3)
									{
									case 1u:
										goto IL_046d;
									default:
										goto end_IL_0481;
									case 0u:
										break;
									case 2u:
										goto end_IL_0481;
									}
									goto IL_049f;
									IL_046d:
									((IDisposable)obj).Dispose();
									num18 = (int)((num2 * 1317922793) ^ 0x236DB2E);
									continue;
									end_IL_0481:
									break;
								}
								break;
							}
						}
					}
				}
				}
				break;
				IL_002e:
				num = num19 ^ (int)(num2 * 1019899548);
			}
		}
	}

	internal static List<JournalEntry> Merge(List<JournalEntry> journal, List<JournalEntry> changes)
	{
		HashSet<(string, string Fit)> replaced = default;
		while (true)
		{
			int num = 2049808680;
			while (true)
			{
				Func<JournalEntry, (string, string)> selector;
				switch ((uint)(num ^ 0x27A1E9B9) % 3u)
				{
				case 1u:
					selector = (JournalEntry c) => (smethod_2(c), Fit: c.Fit);
					goto IL_0029;
				case 2u:
					break;
				default:
					return journal.Where((JournalEntry e) => !replaced.Contains((smethod_2(e), e.Fit))).Concat(changes).TakeLast(200)
						.ToList();
				}
				break;
				IL_0029:
				replaced = changes.Select(selector).ToHashSet();
				num = 1447625995;
			}
		}
	}

	private static HashSet<string> PlayersOwn(List<JournalEntry> journal)
	{
		return (from e in journal
			where e.Kind == _003CModule_003E.smethod_2<string>(-802213561)
			select KeymapXml.Identity(KeymapXml.OpenTag(e.Xml))).ToHashSet();
	}

	public static List<JournalEntry> LoadJournal()
	{
		List<JournalEntry> result = default;
		try
		{
			if (!File.Exists(JournalFile))
			{
				goto IL_002c;
			}
			object obj = JsonSerializer.Deserialize<List<JournalEntry>>(Unseal(JournalFile)) ?? new List<JournalEntry>();
			goto IL_0051;
			IL_004c:
			obj = new List<JournalEntry>();
			goto IL_0051;
			IL_002c:
			int num = 836441980;
			goto IL_0031;
			IL_0051:
			result = (List<JournalEntry>)obj;
			num = 561329805;
			goto IL_0031;
			IL_0031:
			switch ((uint)(num ^ 0x7BD855B7) % 3u)
			{
			case 2u:
				break;
			default:
				goto end_IL_0000;
			case 1u:
				goto IL_004c;
			case 0u:
				goto end_IL_0000;
			}
			goto IL_002c;
			end_IL_0000:;
		}
		catch
		{
			result = new List<JournalEntry>();
		}
		return result;
	}

	public static void ClearJournal()
	{
		try
		{
			File.Delete(JournalFile);
		}
		catch
		{
		}
	}

	public static string ForgetAll(TacEnvironment? env)
	{
		Lock obj = Gate();
		try
		{
			ClearJournal();
			int value = 0;
			try
			{
				value = OwnLayouts.SetAside();
			}
			catch (Exception ex)
			{
				TacLog.Write(_003CModule_003E.smethod_3<string>(-1127326589) + ex.Message);
			}
			Directory.CreateDirectory(Dir);
			File.WriteAllText(ResetFile, DateTime.Now.ToString(_003CModule_003E.smethod_2<string>(-1367598025)));
			int num;
			if (env == null)
			{
				num = 0;
				goto IL_0081;
			}
			goto IL_00c3;
			IL_009d:
			int num3;
			bool flag = default;
			while (true)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
				uint num2;
				switch ((num2 = (uint)(num3 ^ 0x60D5486)) % 5)
				{
				case 3u:
					if (!flag)
					{
						num3 = ((int)num2 * -480276495) ^ 0x45FEDFB4;
						continue;
					}
					goto IL_0130;
				case 1u:
					break;
				case 0u:
					if (env != null)
					{
						num3 = ((int)num2 * -501510710) ^ 0x64010666;
						continue;
					}
					goto IL_0130;
				case 2u:
					goto IL_00c3;
				default:
					{
						if (!Active)
						{
							try
							{
								TacKeymapProfiles.RestoreOfficial(env);
							}
							catch (Exception ex2) when ((ex2 is TacException || ex2 is InvalidOperationException || ex2 is IOException) ? true : false)
							{
								TacLog.Write(_003CModule_003E.smethod_4<string>(836931878) + ex2.Message);
							}
						}
						goto IL_0130;
					}
					IL_0130:
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(53, 2);
					while (true)
					{
						int num4 = 2042244239;
						while (true)
						{
							string result;
							switch ((num2 = (uint)(num4 ^ 0x60D5486)) % 7)
							{
							case 6u:
								defaultInterpolatedStringHandler.AppendFormatted(value);
								defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_5<string>(1522097092));
								num4 = 418929182;
								continue;
							case 5u:
								TacLog.Write(defaultInterpolatedStringHandler.ToStringAndClear());
								if (!flag)
								{
									num4 = (int)(num2 * 134782001) ^ -6629413;
									continue;
								}
								result = _003CModule_003E.smethod_6<string>(217178111);
								goto IL_0221;
							case 3u:
								defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_2<string>(-1053958216));
								num4 = 196498784;
								continue;
							case 2u:
								defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_5<string>(-249068259));
								num4 = 968778740;
								continue;
							case 0u:
								defaultInterpolatedStringHandler.AppendFormatted(flag ? _003CModule_003E.smethod_2<string>(-1716579693) : _003CModule_003E.smethod_2<string>(-582851069));
								num4 = 1630813654;
								continue;
							case 4u:
								break;
							default:
								{
									result = _003CModule_003E.smethod_6<string>(1593608532);
									goto IL_0221;
								}
								IL_0221:
								return result;
							}
							break;
						}
					}
				}
				break;
			}
			num = (TacRunning(env) ? 1 : 0);
			goto IL_0081;
			IL_00c3:
			num3 = 1169987205;
			goto IL_009d;
			IL_0081:
			flag = (byte)num != 0;
			num3 = 451118851;
			goto IL_009d;
		}
		finally
		{
			if (obj != null)
			{
				while (true)
				{
					IL_025c:
					int num5 = 465555054;
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)(num5 ^ 0x60D5486)) % 3)
						{
						case 2u:
							goto IL_022a;
						default:
							goto end_IL_023e;
						case 0u:
							break;
						case 1u:
							goto end_IL_023e;
						}
						goto IL_025c;
						IL_022a:
						((IDisposable)obj).Dispose();
						num5 = ((int)num2 * -1137903474) ^ 0xD09F983;
						continue;
						end_IL_023e:
						break;
					}
					break;
				}
			}
		}
	}

	internal static void SaveJournal(List<JournalEntry> journal)
	{
		Seal(JournalFile, JsonSerializer.SerializeToUtf8Bytes(journal));
	}

	private static bool TacRunning(TacEnvironment env)
	{
		if (!env.IsVmRunning())
		{
			return TacEnvironment.AnyProcess(_003CModule_003E.smethod_3<string>(589678539));
		}
		return true;
	}

	private static Lock Gate()
	{
		return new Lock(new Mutex(initiallyOwned: false, _003CModule_003E.smethod_2<string>(-1866136799)));
	}

	private static void Seal(string file, byte[] data)
	{
		Directory.CreateDirectory(Dir);
		MemoryStream memoryStream = new MemoryStream();
		try
		{
			GZipStream gZipStream = new GZipStream(memoryStream, CompressionLevel.Optimal, leaveOpen: true);
			try
			{
				gZipStream.Write(data);
			}
			finally
			{
				if (gZipStream != null)
				{
					while (true)
					{
						IL_005d:
						int num = 1109517109;
						while (true)
						{
							uint num2;
							switch ((num2 = (uint)(num ^ 0x44D4DA07)) % 3)
							{
							case 1u:
								goto IL_002d;
							default:
								goto end_IL_0040;
							case 2u:
								break;
							case 0u:
								goto end_IL_0040;
							}
							goto IL_005d;
							IL_002d:
							((IDisposable)gZipStream).Dispose();
							num = (int)((num2 * 725887062) ^ 0x6B52EBC3);
							continue;
							end_IL_0040:
							break;
						}
						break;
					}
				}
			}
			string text = file + _003CModule_003E.smethod_3<string>(1796499023);
			File.WriteAllBytes(text, Dpapi.Protect(memoryStream.ToArray()));
			File.Move(text, file, overwrite: true);
		}
		finally
		{
			if (memoryStream != null)
			{
				while (true)
				{
					IL_00c4:
					int num3 = 920230877;
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)(num3 ^ 0x44D4DA07)) % 3)
						{
						case 2u:
							goto IL_0094;
						default:
							goto end_IL_00a7;
						case 0u:
							break;
						case 1u:
							goto end_IL_00a7;
						}
						goto IL_00c4;
						IL_0094:
						((IDisposable)memoryStream).Dispose();
						num3 = (int)((num2 * 513717964) ^ 0x5EE0FF2);
						continue;
						end_IL_00a7:
						break;
					}
					break;
				}
			}
		}
	}

	private static byte[] Unseal(string file)
	{
		GZipStream gZipStream = new GZipStream(new MemoryStream(Dpapi.Unprotect(File.ReadAllBytes(file))), CompressionMode.Decompress);
		try
		{
			MemoryStream memoryStream = new MemoryStream();
			try
			{
				gZipStream.CopyTo(memoryStream);
				return memoryStream.ToArray();
			}
			finally
			{
				if (memoryStream != null)
				{
					while (true)
					{
						IL_0062:
						int num = 913669279;
						while (true)
						{
							uint num2;
							switch ((num2 = (uint)(num ^ 0x61AE2855)) % 3)
							{
							case 1u:
								goto IL_0032;
							default:
								goto end_IL_0045;
							case 0u:
								break;
							case 2u:
								goto end_IL_0045;
							}
							goto IL_0062;
							IL_0032:
							((IDisposable)memoryStream).Dispose();
							num = (int)((num2 * 2019373087) ^ 0x751D22F8);
							continue;
							end_IL_0045:
							break;
						}
						break;
					}
				}
			}
		}
		finally
		{
			if (gZipStream != null)
			{
				while (true)
				{
					IL_009f:
					int num3 = 1757907455;
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)(num3 ^ 0x61AE2855)) % 3)
						{
						case 1u:
							goto IL_006f;
						default:
							goto end_IL_0082;
						case 2u:
							break;
						case 0u:
							goto end_IL_0082;
						}
						goto IL_009f;
						IL_006f:
						((IDisposable)gZipStream).Dispose();
						num3 = (int)(num2 * 1657807234) ^ -337671863;
						continue;
						end_IL_0082:
						break;
					}
					break;
				}
			}
		}
	}

	[CompilerGenerated]
	internal static int? smethod_0(JournalEntry e)
	{
		if (!int.TryParse(Regex.Match(KeymapXml.OpenTag(e.Xml), _003CModule_003E.smethod_2<string>(-342902558)).Groups[1].Value, out var result))
		{
			return null;
		}
		return result;
	}

	[CompilerGenerated]
	internal static bool smethod_1(JournalEntry e, int key)
	{
		int? num = smethod_0(e);
		if (num.HasValue)
		{
			int valueOrDefault = default;
			while (true)
			{
				int num2 = -1365348205;
				while (true)
				{
					uint num3;
					switch ((num3 = (uint)(num2 ^ -970050609)) % 7)
					{
					case 4u:
						valueOrDefault = num.GetValueOrDefault();
						num2 = ((int)num3 * -251280473) ^ -948142141;
						continue;
					case 2u:
					{
						int num6;
						int num7;
						if (valueOrDefault == KeymapXml.TacCode(key))
						{
							num6 = -1711310093;
							num7 = -1711310093;
						}
						else
						{
							num6 = -1049602073;
							num7 = -1049602073;
						}
						num2 = num6 ^ ((int)num3 * -1737948945);
						continue;
					}
					case 0u:
					{
						int num4;
						int num5;
						if (valueOrDefault == key)
						{
							num4 = -1575560734;
							num5 = -1575560734;
						}
						else
						{
							num4 = -1076288976;
							num5 = -1076288976;
						}
						num2 = num4 ^ ((int)num3 * -168809444);
						continue;
					}
					case 5u:
						break;
					case 3u:
						return true;
					case 6u:
						return valueOrDefault == -key;
					default:
						goto end_IL_00a9;
					}
					break;
				}
				continue;
				end_IL_00a9:
				break;
			}
		}
		return false;
	}

	[CompilerGenerated]
	internal static string smethod_2(JournalEntry e)
	{
		return KeymapXml.Identity(KeymapXml.OpenTag(e.Xml));
	}
}
