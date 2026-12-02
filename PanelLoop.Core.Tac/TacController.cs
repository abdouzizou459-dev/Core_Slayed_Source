using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using PanelLoop.Core.Cloud;

namespace PanelLoop.Core.Tac;

public sealed class TacController
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass16_0
	{
		public Action<CloseStage, StageStatus, string> stage;

		public TacController _003C_003E4__this;

		public Action<string> log;

		internal void method_0(CloseStage s, StageStatus st, string text = "")
		{
			try
			{
				stage?.Invoke(s, st, text);
			}
			catch
			{
			}
		}

		internal void _003CCloseClean_003Eb__3()
		{
			try
			{
				TacAdb tacAdb = new TacAdb(_003C_003E4__this.Env);
				tacAdb.ConnectVerified((string _) =>
				{
				});
				tacAdb.TrySync(6000);
			}
			catch
			{
			}
		}

		internal bool method_1()
		{
			method_0(CloseStage.Adb, StageStatus.Skipped, _003CModule_003E.smethod_6<string>(1547861798));
			bool flag = default;
			int num3 = default;
			CloseStage s = default;
			CloseStage[] array = default;
			while (true)
			{
				int num = 1366727049;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ 0x35D591D8)) % 12)
					{
					case 11u:
					{
						int num4;
						int num5;
						if (flag)
						{
							num4 = 84501290;
							num5 = 84501290;
						}
						else
						{
							num4 = 1430905413;
							num5 = 1430905413;
						}
						num = num4 ^ ((int)num2 * -896628930);
						continue;
					}
					case 10u:
						flag = _003C_003E4__this.CloseWithoutAndroid(log);
						method_0(CloseStage.SelfShutdown, flag ? StageStatus.Done : StageStatus.Failed, flag ? "" : _003CModule_003E.smethod_2<string>(824503096));
						num = 559714077;
						continue;
					case 9u:
						method_0(CloseStage.WindowClose, StageStatus.Skipped, _003CModule_003E.smethod_4<string>(-601265317));
						num = 1494964903;
						continue;
					case 8u:
						num3++;
						num = (int)((num2 * 1160928684) ^ 0x105853EA);
						continue;
					case 7u:
						method_0(s, StageStatus.Skipped, _003CModule_003E.smethod_3<string>(850356934));
						num = 1961498396;
						continue;
					case 6u:
						s = array[num3];
						num = 2036886979;
						continue;
					case 4u:
						method_0(CloseStage.SelfShutdown, StageStatus.Running, _003CModule_003E.smethod_2<string>(-1251301414));
						num = 1241623082;
						continue;
					case 2u:
					{
						int num6;
						if (num3 >= array.Length)
						{
							num = 1499324960;
							num6 = 1499324960;
						}
						else
						{
							num = 1427918794;
							num6 = 1427918794;
						}
						continue;
					}
					case 1u:
						array = new CloseStage[4]
						{
							CloseStage.Sync,
							CloseStage.SideApps,
							CloseStage.StopPubg,
							CloseStage.SyncAgain
						};
						num3 = 0;
						num = ((int)num2 * -1097681493) ^ 0x594A3F41;
						continue;
					case 0u:
						_003C_003E4__this.WaitDiskQuiet(TimeSpan.FromSeconds(4.0), 30000);
						num = (int)((num2 * 397254711) ^ 0x6C6FDCD7);
						continue;
					case 5u:
						break;
					default:
						method_0(CloseStage.Verify, flag ? StageStatus.Done : StageStatus.Failed, flag ? _003CModule_003E.smethod_6<string>(-89776352) : _003CModule_003E.smethod_3<string>(549961894));
						return flag;
					}
					break;
				}
			}
		}

		internal bool method_2()
		{
			method_0(CloseStage.Verify, StageStatus.Running, _003CModule_003E.smethod_6<string>(980194484));
			bool flag = !TacEnvironment.AnyProcess(_003CModule_003E.smethod_4<string>(-926253753));
			bool flag2 = default;
			bool flag3 = default;
			while (true)
			{
				int num = 1864092441;
				while (true)
				{
					uint num2;
					int num7;
					switch ((num2 = (uint)(num ^ 0x7A47AFF8)) % 12)
					{
					case 11u:
						if (flag)
						{
							num = (int)(num2 * 72411162) ^ -316636406;
							continue;
						}
						num7 = 0;
						goto IL_0041;
					case 10u:
						flag2 = !_003C_003E4__this.Env.IsVmRunning();
						num = 837158567;
						continue;
					case 9u:
					{
						int num5;
						int num6;
						if (!flag)
						{
							num5 = -1840834958;
							num6 = -1840834958;
						}
						else
						{
							num5 = -1147582385;
							num6 = -1147582385;
						}
						num = num5 ^ ((int)num2 * -1714698656);
						continue;
					}
					case 8u:
						num7 = (_003C_003E4__this.WaitDiskQuiet(TimeSpan.FromSeconds(4.0), 30000) ? 1 : 0);
						goto IL_0041;
					case 6u:
					{
						int num8;
						int num9;
						if (flag3)
						{
							num8 = -1597225239;
							num9 = -1597225239;
						}
						else
						{
							num8 = -1814494853;
							num9 = -1814494853;
						}
						num = num8 ^ (int)(num2 * 1673977786);
						continue;
					}
					case 5u:
						log(_003CModule_003E.smethod_3<string>(-620916430));
						num = 147120191;
						continue;
					case 3u:
						_003C_003E4__this.WaitVmExit(20000, headlessOnly: false);
						num = ((int)num2 * -335383749) ^ 0x7ECA199F;
						continue;
					case 2u:
					{
						_003C_003Ec__DisplayClass16_0 obj = this;
						int st = (flag2 ? 2 : 4);
						string text;
						if (flag)
						{
							if (flag2)
							{
								text = (flag3 ? _003CModule_003E.smethod_5<string>(1284819937) : _003CModule_003E.smethod_6<string>(985222468));
							}
							else
							{
								text = _003CModule_003E.smethod_4<string>(45655686);
							}
						}
						else
						{
							text = _003CModule_003E.smethod_5<string>(1309211546);
						}
						obj.method_0(CloseStage.Verify, (StageStatus)st, text);
						num = 1071191538;
						continue;
					}
					case 1u:
					{
						int num3;
						int num4;
						if (flag2 & flag3)
						{
							num3 = -2001211313;
							num4 = -2001211313;
						}
						else
						{
							num3 = -874375763;
							num4 = -874375763;
						}
						num = num3 ^ ((int)num2 * -680406561);
						continue;
					}
					case 0u:
						TacSession.MarkClean(_003CModule_003E.smethod_2<string>(-580908113));
						num = 191661318;
						continue;
					case 4u:
						break;
					default:
						{
							return flag2;
						}
						IL_0041:
						flag3 = (byte)num7 != 0;
						num = 727399757;
						continue;
					}
					break;
				}
			}
		}
	}

	[CompilerGenerated]
	private sealed class _003CReadLogLines_003Ed__53 : IEnumerable<string>, IEnumerable, IEnumerator<string>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private string _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		public TacController _003C_003E4__this;

		private long fromOffset;

		public long _003C_003E3__fromOffset;

		private bool skipPartial;

		public bool _003C_003E3__skipPartial;

		private FileStream _003Cfs_003E5__2;

		private StreamReader _003Creader_003E5__3;

		string IEnumerator<string>.Current => _003C_003E2__current;

		object IEnumerator.Current => _003C_003E2__current;

		public _003CReadLogLines_003Ed__53(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
			_003C_003El__initialThreadId = Environment.CurrentManagedThreadId;
		}

		void IDisposable.Dispose()
		{
			int num = _003C_003E1__state;
			while (true)
			{
				int num2 = -1996812335;
				while (true)
				{
					uint num3;
					switch ((num3 = (uint)(num2 ^ -616082810)) % 4)
					{
					case 3u:
					{
						int num7;
						int num8;
						if ((uint)(num - -4) > 1u)
						{
							num7 = 1366705277;
							num8 = 1366705277;
						}
						else
						{
							num7 = 705996842;
							num8 = 705996842;
						}
						num2 = num7 ^ ((int)num3 * -703606938);
						continue;
					}
					case 1u:
						if (num == 1)
						{
							num2 = ((int)num3 * -885449986) ^ -2114818594;
							continue;
						}
						goto IL_00d3;
					case 0u:
						break;
					default:
						{
							try
							{
								if (num != -4)
								{
									while (true)
									{
										int num4 = -218719893;
										while (true)
										{
											switch ((num3 = (uint)(num4 ^ -616082810)) % 4)
											{
											case 1u:
											{
												int num5;
												int num6;
												if (num == 1)
												{
													num5 = -1991076842;
													num6 = -1991076842;
												}
												else
												{
													num5 = -310796185;
													num6 = -310796185;
												}
												num4 = num5 ^ ((int)num3 * -101739842);
												continue;
											}
											case 0u:
												break;
											default:
												goto end_IL_00b9;
											case 3u:
												goto end_IL_006e;
											}
											break;
										}
										continue;
										end_IL_00b9:
										break;
									}
								}
								try
								{
								}
								finally
								{
									_003C_003Em__Finally2();
								}
								end_IL_006e:;
							}
							finally
							{
								_003C_003Em__Finally1();
							}
							goto IL_00d3;
						}
						IL_00d3:
						_003Cfs_003E5__2 = null;
						_003Creader_003E5__3 = null;
						while (true)
						{
							int num9 = -1033814160;
							while (true)
							{
								switch ((num3 = (uint)(num9 ^ -616082810)) % 3)
								{
								case 1u:
									goto IL_00e3;
								default:
									return;
								case 0u:
									break;
								case 2u:
									return;
								}
								break;
								IL_00e3:
								_003C_003E1__state = -2;
								num9 = (int)(num3 * 1690254774) ^ -32859922;
							}
						}
					}
					break;
				}
			}
		}

		private bool MoveNext()
		{
			bool result = default;
			try
			{
				int num = _003C_003E1__state;
				string text = default;
				TacController tacController = default;
				while (true)
				{
					IL_0358:
					int num2 = 2068335982;
					while (true)
					{
						uint num3;
						switch ((num3 = (uint)(num2 ^ 0x5D334CB5)) % 28)
						{
						case 27u:
							_003Cfs_003E5__2.Seek(fromOffset, SeekOrigin.Begin);
							_003Creader_003E5__3 = new StreamReader(_003Cfs_003E5__2, Encoding.UTF8);
							num2 = 1171305173;
							continue;
						case 24u:
							skipPartial = false;
							num2 = ((int)num3 * -2041133536) ^ 0x2F8DDEA2;
							continue;
						case 23u:
						{
							int num8;
							int num9;
							if (text != null)
							{
								num8 = -2146690498;
								num9 = -2146690498;
							}
							else
							{
								num8 = -445468817;
								num9 = -445468817;
							}
							num2 = num8 ^ ((int)num3 * -1437220960);
							continue;
						}
						case 22u:
							_003C_003E1__state = -3;
							num2 = ((int)num3 * -1075415736) ^ -2083296076;
							continue;
						case 21u:
						{
							int num14;
							int num15;
							if (!File.Exists(tacController.Env.EmulatorLog))
							{
								num14 = -971912113;
								num15 = -971912113;
							}
							else
							{
								num14 = -1607578958;
								num15 = -1607578958;
							}
							num2 = num14 ^ (int)(num3 * 984447286);
							continue;
						}
						case 20u:
						{
							int num10;
							int num11;
							if (num != 1)
							{
								num10 = -1355619992;
								num11 = -1355619992;
							}
							else
							{
								num10 = -358490894;
								num11 = -358490894;
							}
							num2 = num10 ^ (int)(num3 * 587889044);
							continue;
						}
						case 19u:
							_003Creader_003E5__3.ReadLine();
							num2 = (int)((num3 * 1599838342) ^ 0x7114A075);
							continue;
						case 18u:
							result = false;
							num2 = 1941592377;
							continue;
						case 17u:
							_003C_003E1__state = -1;
							num2 = 2054912428;
							continue;
						case 16u:
							_003C_003Em__Finally1();
							num2 = ((int)num3 * -223451608) ^ -1944255697;
							continue;
						case 15u:
							result = true;
							num2 = (int)(num3 * 1974271745) ^ -1695330090;
							continue;
						case 13u:
						{
							int num12;
							int num13;
							if (num != 0)
							{
								num12 = -1041220740;
								num13 = -1041220740;
							}
							else
							{
								num12 = -1155278191;
								num13 = -1155278191;
							}
							num2 = num12 ^ ((int)num3 * -1191720747);
							continue;
						}
						case 12u:
							_003C_003Em__Finally2();
							num2 = ((int)num3 * -60988101) ^ 0x7B243E95;
							continue;
						case 11u:
							_003C_003E1__state = -4;
							num2 = 785662623;
							continue;
						case 10u:
							text = _003Creader_003E5__3.ReadLine();
							num2 = 606625258;
							continue;
						case 9u:
							_003Cfs_003E5__2 = new FileStream(tacController.Env.EmulatorLog, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
							num2 = 587985507;
							continue;
						case 8u:
						{
							_003C_003E1__state = -4;
							int num6;
							int num7;
							if (!skipPartial)
							{
								num6 = 766904959;
								num7 = 766904959;
							}
							else
							{
								num6 = 1695403954;
								num7 = 1695403954;
							}
							num2 = num6 ^ (int)(num3 * 2024697181);
							continue;
						}
						case 7u:
							_003C_003E2__current = text;
							_003C_003E1__state = 1;
							num2 = ((int)num3 * -1259462797) ^ 0x51B65B77;
							continue;
						case 5u:
						{
							int num4;
							int num5;
							if (fromOffset > _003Cfs_003E5__2.Length)
							{
								num4 = 588537395;
								num5 = 588537395;
							}
							else
							{
								num4 = 947619354;
								num5 = 947619354;
							}
							num2 = num4 ^ ((int)num3 * -796135368);
							continue;
						}
						case 4u:
							result = false;
							num2 = (int)((num3 * 1196554760) ^ 0x4EEEC7C7);
							continue;
						case 3u:
							tacController = _003C_003E4__this;
							num2 = ((int)num3 * -167164608) ^ 0x46464498;
							continue;
						case 2u:
							fromOffset = 0L;
							num2 = ((int)num3 * -154168523) ^ -865489165;
							continue;
						case 1u:
							result = false;
							num2 = (int)((num3 * 1620357166) ^ 0xE0AB88A);
							continue;
						default:
							goto end_IL_02d5;
						case 14u:
							break;
						case 0u:
							goto end_IL_02d5;
						case 6u:
							goto end_IL_02d5;
						case 25u:
							goto end_IL_02d5;
						case 26u:
							goto end_IL_02d5;
						}
						goto IL_0358;
						continue;
						end_IL_02d5:
						break;
					}
					break;
				}
			}
			catch
			{
				//try-fault
				((IDisposable)this).Dispose();
				throw;
			}
			return result;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		private void _003C_003Em__Finally1()
		{
			_003C_003E1__state = -1;
			if (_003Cfs_003E5__2 == null)
			{
				return;
			}
			while (true)
			{
				int num = 1747799696;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ 0x2C17D417)) % 3)
					{
					case 1u:
						goto IL_0011;
					default:
						return;
					case 2u:
						break;
					case 0u:
						return;
					}
					break;
					IL_0011:
					((IDisposable)_003Cfs_003E5__2).Dispose();
					num = ((int)num2 * -769674571) ^ 0x6A86A962;
				}
			}
		}

		private void _003C_003Em__Finally2()
		{
			_003C_003E1__state = -3;
			while (true)
			{
				int num = 36217667;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ 0x325125E)) % 4)
					{
					case 2u:
						((IDisposable)_003Creader_003E5__3).Dispose();
						num = (int)((num2 * 196990153) ^ 0x15C0892C);
						continue;
					case 1u:
					{
						int num3;
						int num4;
						if (_003Creader_003E5__3 != null)
						{
							num3 = -1877586455;
							num4 = -1877586455;
						}
						else
						{
							num3 = -1848490517;
							num4 = -1848490517;
						}
						num = num3 ^ ((int)num2 * -1438632819);
						continue;
					}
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

		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}

		IEnumerator<string> IEnumerable<string>.GetEnumerator()
		{
			if (_003C_003E1__state == -2)
			{
				goto IL_0095;
			}
			goto IL_00cb;
			IL_0095:
			int num = 793545615;
			goto IL_009a;
			IL_009a:
			_003CReadLogLines_003Ed__53 obj = default;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x6C0E06E)) % 8)
				{
				case 7u:
					obj.fromOffset = _003C_003E3__fromOffset;
					obj.skipPartial = _003C_003E3__skipPartial;
					num = 190954704;
					continue;
				case 5u:
					obj = this;
					num = ((int)num2 * -468790164) ^ 0x1BFD866E;
					continue;
				case 4u:
					num = ((int)num2 * -1561590165) ^ -1714417059;
					continue;
				case 2u:
					_003C_003E1__state = 0;
					num = ((int)num2 * -185446503) ^ 0x151CDA39;
					continue;
				case 1u:
				{
					int num3;
					int num4;
					if (_003C_003El__initialThreadId == Environment.CurrentManagedThreadId)
					{
						num3 = 95438292;
						num4 = 95438292;
					}
					else
					{
						num3 = 1364909221;
						num4 = 1364909221;
					}
					num = num3 ^ (int)(num2 * 806558824);
					continue;
				}
				case 0u:
					break;
				case 3u:
					goto IL_00cb;
				default:
					return obj;
				}
				break;
			}
			goto IL_0095;
			IL_00cb:
			obj = new _003CReadLogLines_003Ed__53(0)
			{
				_003C_003E4__this = _003C_003E4__this
			};
			num = 2027590313;
			goto IL_009a;
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<string>)this).GetEnumerator();
		}
	}

	public const string PubgPackage = "com.tencent.ig";

	private const string PlayStore = "com.android.vending";

	private static readonly string[] SideApps = new string[2]
	{
		_003CModule_003E.smethod_5<string>(-1617050053),
		_003CModule_003E.smethod_5<string>(2118601869)
	};

	private const string SavPath = "/sdcard/Android/data/com.tencent.ig/files/UE4Game/ShadowTrackerExtra/ShadowTrackerExtra/Saved/SaveGames/Active.sav";

	private const string UserCustomPath = "/sdcard/Android/data/com.tencent.ig/files/UE4Game/ShadowTrackerExtra/ShadowTrackerExtra/Saved/Config/Android/UserCustom.ini";

	private static DateTime _lastUnsavedClose;

	private const string TwinSaveName = "SettingConfig_Slot.sav";

	private const long LookbackBytes = 524288L;

	private const int AppEndNoticedMs = 8000;

	public TacEnvironment Env { get; }

	public TacConfigStore Config { get; }

	public TacController(TacEnvironment env)
	{
		Env = env;
		Config = new TacConfigStore(env);
	}

	public void LaunchPackage(string package, Action<string>? log = null)
	{
		if (!File.Exists(Env.Launcher))
		{
			goto IL_002d;
		}
		goto IL_00c3;
		IL_002d:
		int num = 459824472;
		goto IL_0095;
		IL_0095:
		string text2 = default;
		while (true)
		{
			Process process;
			uint num2;
			switch ((num2 = (uint)(num ^ 0x74145A0)) % 7)
			{
			case 5u:
				TacConfigStore.EnsureAdbEnabled();
				num = ((int)num2 * -501889838) ^ -918119254;
				continue;
			case 4u:
				break;
			case 1u:
				if (!Env.IsVmRunning())
				{
					num = (int)(num2 * 1318796859) ^ -938933565;
					continue;
				}
				goto IL_02a8;
			case 0u:
				TacConfigStore.RestartStaleLauncher(Env);
				text2 = _003CModule_003E.smethod_5<string>(-863569537) + package + _003CModule_003E.smethod_4<string>(-958819766);
				if (package == _003CModule_003E.smethod_4<string>(-1660408354))
				{
					num = 773503242;
					continue;
				}
				goto IL_02a8;
			case 2u:
				goto IL_00c3;
			default:
			{
				TacLaunchChoice tacLaunchChoice = TacLaunchPicture.Current(Env);
				string text = TacDisplayPlan.PictureName(tacLaunchChoice.Picture) + _003CModule_003E.smethod_2<string>(891440621) + TacLaunchPicture.DetailName(tacLaunchChoice.Detail);
				try
				{
					text2 = text2 + _003CModule_003E.smethod_6<string>(1403119222) + CloudRecipes.LaunchPicture(TacLaunchPicture.Name(tacLaunchChoice.Picture), (int)tacLaunchChoice.Detail, TacStore.KeepsAndroid(Env));
					TacLog.Write(_003CModule_003E.smethod_2<string>(1822645268) + text);
				}
				catch (Exception ex) when ((ex is CloudUnavailableException || ex is TacException || ex is FormatException || ex is JsonException) ? true : false)
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(54, 2);
					while (true)
					{
						IL_029f:
						int num3 = 1053009227;
						while (true)
						{
							switch ((num2 = (uint)(num3 ^ 0x74145A0)) % 8)
							{
							case 6u:
								defaultInterpolatedStringHandler.AppendFormatted(ex.Message);
								defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_5<string>(-1834158998));
								num3 = 108221882;
								continue;
							case 5u:
							{
								int num4;
								int num5;
								if (log == null)
								{
									num4 = 417843581;
									num5 = 417843581;
								}
								else
								{
									num4 = 143381100;
									num5 = 143381100;
								}
								num3 = num4 ^ (int)(num2 * 1056803057);
								continue;
							}
							case 4u:
								defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_3<string>(100786563));
								num3 = 1802910518;
								continue;
							case 3u:
								defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_5<string>(-483809859));
								defaultInterpolatedStringHandler.AppendFormatted(text);
								num3 = 1423854980;
								continue;
							case 2u:
								TacLog.Write(defaultInterpolatedStringHandler.ToStringAndClear());
								num3 = ((int)num2 * -486244929) ^ -1787006701;
								continue;
							case 1u:
								log(_003CModule_003E.smethod_4<string>(-1608194775) + text + _003CModule_003E.smethod_5<string>(668390777));
								num3 = 713074936;
								continue;
							default:
								goto end_IL_026d;
							case 7u:
								break;
							case 0u:
								goto end_IL_026d;
							}
							goto IL_029f;
							continue;
							end_IL_026d:
							break;
						}
						break;
					}
				}
				goto IL_02a8;
			}
			case 6u:
				{
					throw new TacException(_003CModule_003E.smethod_6<string>(-667994512) + Env.Launcher);
				}
				IL_02a8:
				process = Process.Start(new ProcessStartInfo(Env.Launcher)
				{
					Arguments = text2,
					WorkingDirectory = Path.GetDirectoryName(Env.Launcher),
					UseShellExecute = true
				});
				try
				{
					return;
				}
				finally
				{
					if (process != null)
					{
						while (true)
						{
							IL_031b:
							int num6 = 1944327032;
							while (true)
							{
								switch ((num2 = (uint)(num6 ^ 0x74145A0)) % 3)
								{
								case 1u:
									goto IL_02e9;
								default:
									goto end_IL_02fd;
								case 0u:
									break;
								case 2u:
									goto end_IL_02fd;
								}
								goto IL_031b;
								IL_02e9:
								((IDisposable)process).Dispose();
								num6 = (int)((num2 * 133826995) ^ 0x3C4283F9);
								continue;
								end_IL_02fd:
								break;
							}
							break;
						}
					}
				}
			}
			break;
		}
		goto IL_002d;
		IL_00c3:
		TacGpuRouting.EnsureHighPerformance(Env);
		num = 533538066;
		goto IL_0095;
	}

	public void LaunchPubgFullFps(Action<string> log)
	{
		if (!Env.IsVmRunning())
		{
			goto IL_011c;
		}
		goto IL_01af;
		IL_011c:
		int num = -217830352;
		goto IL_0161;
		IL_0161:
		long mark = default;
		TacAdb tacAdb = default;
		while (true)
		{
			uint num2;
			switch ((num2 = (uint)(num ^ -1029234167)) % 15)
			{
			case 14u:
				log(_003CModule_003E.smethod_2<string>(818119285));
				num = -1391462472;
				continue;
			case 13u:
				PrepareForPlay(log);
				LaunchPackage(_003CModule_003E.smethod_2<string>(-2091374732), log);
				num = -1544555564;
				continue;
			case 12u:
				break;
			case 11u:
				log(_003CModule_003E.smethod_5<string>(-376825106));
				num = -1608715015;
				continue;
			case 10u:
				goto IL_00b1;
			case 8u:
				goto IL_00e3;
			case 7u:
				mark = LogLength();
				num = ((int)num2 * -1344921870) ^ -1483869844;
				continue;
			case 6u:
				goto end_IL_0161;
			case 5u:
				log(_003CModule_003E.smethod_2<string>(-885434658));
				num = -1504721787;
				continue;
			case 2u:
				Thread.Sleep(2500);
				num = -1610808372;
				continue;
			case 0u:
				LaunchPackage(_003CModule_003E.smethod_4<string>(-1660408354));
				num = -1754722780;
				continue;
			default:
				return;
			case 1u:
				goto IL_01af;
			case 3u:
				throw new TacException(_003CModule_003E.smethod_6<string>(889195894));
			case 4u:
				return;
			case 9u:
				return;
			}
			int num3;
			if (WaitForLog(IsPubgStartLine, mark, 120000))
			{
				num = -671741578;
				num3 = -671741578;
			}
			else
			{
				num = -353835587;
				num3 = -353835587;
			}
			continue;
			IL_00e3:
			int num4;
			if (CloseSideApps(tacAdb, log) != 0)
			{
				num = -1608715015;
				num4 = -1608715015;
			}
			else
			{
				num = -940171770;
				num4 = -940171770;
			}
			continue;
			IL_00b1:
			tacAdb.ConnectVerified(log);
			int num5;
			if (!tacAdb.IsRunning(_003CModule_003E.smethod_2<string>(-2091374732)))
			{
				num = -1331800014;
				num5 = -1331800014;
			}
			else
			{
				num = -1610808372;
				num5 = -1610808372;
			}
			continue;
			end_IL_0161:
			break;
		}
		goto IL_011c;
		IL_01af:
		tacAdb = new TacAdb(Env);
		num = -1847871514;
		goto IL_0161;
	}

	public bool CloseClean(Action<string> log)
	{
		return CloseClean(log, null);
	}

	public bool CloseClean(Action<string> log, Action<CloseStage, StageStatus, string>? stage)
	{
		_003C_003Ec__DisplayClass16_0 CS_0024_003C_003E8__locals48 = new _003C_003Ec__DisplayClass16_0();
		CloseStage[] array = default;
		int num74 = default;
		CloseStage closeStage = default;
		bool flag5 = default;
		TacVmReport tacVmReport2 = default;
		long num68 = default;
		long mark2 = default;
		bool flag7 = default;
		int timeoutMs = default;
		bool flag4 = default;
		int num21 = default;
		Stopwatch stopwatch = default;
		bool quitting = default;
		bool flag2 = default;
		bool flag6 = default;
		string result = default;
		bool flag3 = default;
		Task<bool> task = default;
		bool result2 = default;
		bool flag = default;
		bool quitting2 = default;
		long mark = default;
		bool flag8 = default;
		bool flag9 = default;
		int num75 = default;
		Process[] processesByName = default;
		Process process2 = default;
		bool flag11 = default;
		TacVmReport tacVmReport = default;
		TacQuitState tacQuitState = default;
		bool flag10 = default;
		while (true)
		{
			int num = -1678601266;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -2099892725)) % 32)
				{
				case 31u:
				{
					int num101;
					int num102;
					if (NetworkFailedAndSilent())
					{
						num101 = 1694129829;
						num102 = 1694129829;
					}
					else
					{
						num101 = 1566324012;
						num102 = 1566324012;
					}
					num = num101 ^ ((int)num2 * -1651037748);
					continue;
				}
				case 30u:
					CS_0024_003C_003E8__locals48.method_0(CloseStage.Health, StageStatus.Done, _003CModule_003E.smethod_4<string>(-1477336619));
					num = -1169295316;
					continue;
				case 29u:
					array = new CloseStage[5]
					{
						CloseStage.Adb,
						CloseStage.Sync,
						CloseStage.SideApps,
						CloseStage.StopPubg,
						CloseStage.SyncAgain
					};
					num74 = 0;
					num = (int)((num2 * 737676137) ^ 0x2C2014D);
					continue;
				case 28u:
				{
					closeStage = CloseStage.Adb;
					int num99;
					int num100;
					if (flag5)
					{
						num99 = 927873963;
						num100 = 927873963;
					}
					else
					{
						num99 = 915589930;
						num100 = 915589930;
					}
					num = num99 ^ ((int)num2 * -1367334763);
					continue;
				}
				case 25u:
					CS_0024_003C_003E8__locals48.method_0(CloseStage.Health, StageStatus.Running);
					tacVmReport2 = TacVmHealth.Check(Env);
					num = (int)(num2 * 858144003) ^ -323233943;
					continue;
				case 24u:
				{
					int num107;
					if (num74 < array.Length)
					{
						num = -195985926;
						num107 = -195985926;
					}
					else
					{
						num = -1207246752;
						num107 = -1207246752;
					}
					continue;
				}
				case 23u:
					CS_0024_003C_003E8__locals48.log(tacVmReport2.Headline + _003CModule_003E.smethod_3<string>(-1688185728) + tacVmReport2.Detail);
					num = -1478766140;
					continue;
				case 22u:
				{
					int num105;
					if (tacVmReport2.State == TacVmState.Stuck)
					{
						num = -943077009;
						num105 = -943077009;
					}
					else
					{
						num = -991457787;
						num105 = -991457787;
					}
					continue;
				}
				case 21u:
				{
					int num108;
					int num109;
					if (WaitOwnQuit(num68, 45000))
					{
						num108 = -82172298;
						num109 = -82172298;
					}
					else
					{
						num108 = -1140945626;
						num109 = -1140945626;
					}
					num = num108 ^ ((int)num2 * -1608600512);
					continue;
				}
				case 18u:
				{
					bool flag12 = TacStore.Close(CS_0024_003C_003E8__locals48.log);
					CS_0024_003C_003E8__locals48.method_0(CloseStage.Store, flag12 ? StageStatus.Done : StageStatus.Failed, flag12 ? "" : _003CModule_003E.smethod_6<string>(-195858894));
					int num96;
					if (flag12)
					{
						num = -1918157410;
						num96 = -1918157410;
					}
					else
					{
						num = -2021579674;
						num96 = -2021579674;
					}
					continue;
				}
				case 17u:
				{
					CloseStage s = array[num74];
					CS_0024_003C_003E8__locals48.method_0(s, StageStatus.Skipped, _003CModule_003E.smethod_5<string>(-369942344));
					num74++;
					num = -1793854189;
					continue;
				}
				case 15u:
					CS_0024_003C_003E8__locals48.log(_003CModule_003E.smethod_5<string>(648586413));
					num = -1600390245;
					continue;
				case 14u:
					CS_0024_003C_003E8__locals48.method_0(CloseStage.Health, StageStatus.Done, tacVmReport2.Headline);
					num = -1568649077;
					continue;
				case 13u:
				{
					int num106;
					if (!AndroidOffline())
					{
						num = -1993677324;
						num106 = -1993677324;
					}
					else
					{
						num = -1535297391;
						num106 = -1535297391;
					}
					continue;
				}
				case 12u:
				{
					int num103;
					int num104;
					if (TacStore.IsOpen())
					{
						num103 = -1851076814;
						num104 = -1851076814;
					}
					else
					{
						num103 = -2050043586;
						num104 = -2050043586;
					}
					num = num103 ^ (int)(num2 * 1521955234);
					continue;
				}
				case 11u:
					CS_0024_003C_003E8__locals48.method_0(CloseStage.SelfShutdown, StageStatus.Done);
					CS_0024_003C_003E8__locals48.method_0(CloseStage.WindowClose, StageStatus.Skipped, _003CModule_003E.smethod_4<string>(-601265317));
					num = -1555955728;
					continue;
				case 10u:
					CS_0024_003C_003E8__locals48.log(_003CModule_003E.smethod_3<string>(1324779481));
					num = -110499027;
					continue;
				case 9u:
				{
					int num97;
					int num98;
					if (tacVmReport2.State != TacVmState.Stopped)
					{
						num97 = -1188383069;
						num98 = -1188383069;
					}
					else
					{
						num97 = -1923909269;
						num98 = -1923909269;
					}
					num = num97 ^ (int)(num2 * 1795851374);
					continue;
				}
				case 8u:
					CS_0024_003C_003E8__locals48._003C_003E4__this = this;
					CS_0024_003C_003E8__locals48.log = log;
					num = ((int)num2 * -1849495439) ^ -2127048902;
					continue;
				case 6u:
					Task.Run(() =>
					{
						try
						{
							TacAdb tacAdb = new TacAdb(CS_0024_003C_003E8__locals48._003C_003E4__this.Env);
							tacAdb.ConnectVerified((string _) =>
							{
							});
							tacAdb.TrySync(6000);
						}
						catch
						{
						}
					});
					num = ((int)num2 * -1593884472) ^ 0x4C37EDC9;
					continue;
				case 5u:
					CS_0024_003C_003E8__locals48.stage = stage;
					num = ((int)num2 * -1555686876) ^ 0x26628F97;
					continue;
				case 4u:
					CS_0024_003C_003E8__locals48.method_0(CloseStage.Health, StageStatus.Failed, tacVmReport2.Headline);
					num = (int)(num2 * 805812047) ^ -1246200224;
					continue;
				case 3u:
					num = ((int)num2 * -211958282) ^ 0x280A7671;
					continue;
				case 2u:
					CS_0024_003C_003E8__locals48.method_0(CloseStage.Store, StageStatus.Running, _003CModule_003E.smethod_2<string>(-764512211));
					num = -2135634335;
					continue;
				case 1u:
				{
					int num94;
					int num95;
					if (QuitState(mark2) == TacQuitState.Pending)
					{
						num94 = 1395243767;
						num95 = 1395243767;
					}
					else
					{
						num94 = 784742616;
						num95 = 784742616;
					}
					num = num94 ^ (int)(num2 * 919287166);
					continue;
				}
				case 0u:
					flag7 = false;
					flag5 = TacStore.KeepsAndroid(Env);
					num68 = LogLength();
					mark2 = Math.Max(0L, num68 - 524288L);
					num = (int)(num2 * 1988660968) ^ -1216894697;
					continue;
				case 20u:
					break;
				case 7u:
					CS_0024_003C_003E8__locals48.log(_003CModule_003E.smethod_2<string>(-184278761));
					CS_0024_003C_003E8__locals48.method_0(CloseStage.Verify, StageStatus.Done, _003CModule_003E.smethod_3<string>(-1902704221));
					return true;
				case 16u:
					return false;
				default:
					try
					{
						_003C_003Ec__DisplayClass16_0 obj = default;
						long quitMark = default;
						ConcurrentQueue<string> storeLines = default;
						TacAdb adb = default;
						while (true)
						{
							IL_1494:
							int num3 = -2144004859;
							while (true)
							{
								int num13;
								int num4;
								int num5;
								int num26;
								int num8;
								int num36;
								int num16;
								int num53;
								switch ((num2 = (uint)(num3 ^ -2099892725)) % 91)
								{
								case 90u:
									obj.method_0(CloseStage.Adb, StageStatus.Done, _003CModule_003E.smethod_2<string>(-711683748));
									closeStage = CloseStage.Sync;
									num3 = -1994745098;
									continue;
								case 89u:
									obj.log(_003CModule_003E.smethod_5<string>(407085859));
									num3 = -903140733;
									continue;
								case 88u:
									timeoutMs = NoticeWaitMs(flag4, flag5, num21, stopwatch.ElapsedMilliseconds);
									num3 = ((int)num2 * -1777570589) ^ 0x74801C65;
									continue;
								case 87u:
								{
									int num31;
									int num32;
									if (!quitting)
									{
										num31 = 168743402;
										num32 = 168743402;
									}
									else
									{
										num31 = 827792943;
										num32 = 827792943;
									}
									num3 = num31 ^ (int)(num2 * 46333486);
									continue;
								}
								case 86u:
									if (!flag2)
									{
										num3 = -2095340993;
										continue;
									}
									num13 = 0;
									goto IL_0595;
								case 85u:
									closeStage = CloseStage.SyncAgain;
									obj.method_0(CloseStage.SyncAgain, StageStatus.Running);
									num3 = -349093884;
									continue;
								case 84u:
									if (!flag6)
									{
										num3 = (int)((num2 * 92113551) ^ 0x21C87BA0);
										continue;
									}
									num4 = 0;
									goto IL_05ed;
								case 83u:
									obj.method_0(CloseStage.SelfShutdown, StageStatus.Running, _003CModule_003E.smethod_4<string>(470788408));
									flag2 = WaitOwnQuit(quitMark, 35000);
									num3 = -1340127425;
									continue;
								case 82u:
								{
									int num27;
									int num28;
									if (!flag5)
									{
										num27 = 1701884893;
										num28 = 1701884893;
									}
									else
									{
										num27 = 959268965;
										num28 = 959268965;
									}
									num3 = num27 ^ (int)(num2 * 1220543805);
									continue;
								}
								case 81u:
								{
									int num9;
									if (storeLines.TryDequeue(out result))
									{
										num3 = -1221697003;
										num9 = -1221697003;
									}
									else
									{
										num3 = -738294459;
										num9 = -738294459;
									}
									continue;
								}
								case 80u:
									flag2 = WaitVmExit(45000, headlessOnly: false);
									num3 = (int)((num2 * 1614182783) ^ 0x4F7BD56C);
									continue;
								case 79u:
									if (!quitting)
									{
										num3 = ((int)num2 * -1204472951) ^ -1944859490;
										continue;
									}
									goto IL_06bb;
								case 78u:
									num5 = (WaitVmExit(90000, headlessOnly: false) ? 1 : 0);
									goto IL_06e9;
								case 77u:
								{
									int num33;
									if (!flag2 & quitting)
									{
										num3 = -1157416075;
										num33 = -1157416075;
									}
									else
									{
										num3 = -1894317881;
										num33 = -1894317881;
									}
									continue;
								}
								case 76u:
									obj.method_0(CloseStage.Store, flag3 ? StageStatus.Done : StageStatus.Failed, flag3 ? "" : _003CModule_003E.smethod_2<string>(576274391));
									num3 = -2075223372;
									continue;
								case 75u:
								{
									int num55;
									int num56;
									if (QuitSigns(quitMark).Decided)
									{
										num55 = -456369531;
										num56 = -456369531;
									}
									else
									{
										num55 = -705126330;
										num56 = -705126330;
									}
									num3 = num55 ^ ((int)num2 * -1826144651);
									continue;
								}
								case 74u:
								{
									int num48;
									int num49;
									if (!TacStore.IsOpen())
									{
										num48 = -964204365;
										num49 = -964204365;
									}
									else
									{
										num48 = -1709988687;
										num49 = -1709988687;
									}
									num3 = num48 ^ ((int)num2 * -991086271);
									continue;
								}
								case 73u:
								{
									int num43;
									int num44;
									if (quitting)
									{
										num43 = -502315056;
										num44 = -502315056;
									}
									else
									{
										num43 = -112614163;
										num44 = -112614163;
									}
									num3 = num43 ^ (int)(num2 * 348797478);
									continue;
								}
								case 72u:
								{
									num21 = CloseSideApps(adb, obj.log);
									_003C_003Ec__DisplayClass16_0 obj2 = obj;
									int st = ((num21 == 0) ? 3 : 2);
									string text;
									if (num21 != 0)
									{
										DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(7, 1);
										defaultInterpolatedStringHandler.AppendFormatted(num21);
										defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_5<string>(679860784));
										text = defaultInterpolatedStringHandler.ToStringAndClear();
									}
									else
									{
										text = _003CModule_003E.smethod_2<string>(822375159);
									}
									obj2.method_0(CloseStage.SideApps, (StageStatus)st, text);
									closeStage = CloseStage.StopPubg;
									obj.method_0(CloseStage.StopPubg, StageStatus.Running);
									num3 = -1049267686;
									continue;
								}
								case 71u:
								{
									int num17;
									int num18;
									if (TacStore.IsOpen())
									{
										num17 = 1146248719;
										num18 = 1146248719;
									}
									else
									{
										num17 = 1839171170;
										num18 = 1839171170;
									}
									num3 = num17 ^ (int)(num2 * 1155257782);
									continue;
								}
								case 70u:
									num3 = (int)((num2 * 881210653) ^ 0x385348FB);
									continue;
								case 69u:
									if (!flag2)
									{
										num3 = ((int)num2 * -2137809275) ^ -872921679;
										continue;
									}
									goto IL_06bb;
								case 68u:
								{
									int num6;
									int num7;
									if (quitting)
									{
										num6 = 1912726269;
										num7 = 1912726269;
									}
									else
									{
										num6 = 1345974648;
										num7 = 1345974648;
									}
									num3 = num6 ^ ((int)num2 * -1703472402);
									continue;
								}
								case 66u:
								{
									int num57;
									if (!flag2)
									{
										num3 = -801885860;
										num57 = -801885860;
									}
									else
									{
										num3 = -312534214;
										num57 = -312534214;
									}
									continue;
								}
								case 65u:
								{
									obj.log(_003CModule_003E.smethod_5<string>(-1837058399));
									int num52;
									if (TacNetCheck.CloseAppWindows() > 0)
									{
										num3 = -2143880301;
										num52 = -2143880301;
									}
									else
									{
										num3 = -1884507457;
										num52 = -1884507457;
									}
									continue;
								}
								case 64u:
								{
									int num46;
									int num47;
									if (!Env.IsVmRunning())
									{
										num46 = -623137758;
										num47 = -623137758;
									}
									else
									{
										num46 = -739908099;
										num47 = -739908099;
									}
									num3 = num46 ^ ((int)num2 * -67470803);
									continue;
								}
								case 63u:
									obj.method_0(CloseStage.SelfShutdown, StageStatus.Failed, _003CModule_003E.smethod_5<string>(1819139818));
									adb.TrySync(15000);
									num3 = -1283362323;
									continue;
								case 62u:
								{
									int num40;
									int num41;
									if (TacNetCheck.AppWindowCount() == 0)
									{
										num40 = 2045544018;
										num41 = 2045544018;
									}
									else
									{
										num40 = 1614397998;
										num41 = 1614397998;
									}
									num3 = num40 ^ ((int)num2 * -363506957);
									continue;
								}
								case 61u:
									adb.ForceStop(_003CModule_003E.smethod_2<string>(1888611315));
									num3 = -1553042711;
									continue;
								case 60u:
									closeStage = CloseStage.Store;
									task = null;
									num3 = ((int)num2 * -20610616) ^ 0x42B42C46;
									continue;
								case 59u:
								{
									int num34;
									int num35;
									if (!Env.IsVmRunning())
									{
										num34 = 187764807;
										num35 = 187764807;
									}
									else
									{
										num34 = 602383677;
										num35 = 602383677;
									}
									num3 = num34 ^ ((int)num2 * -1242272410);
									continue;
								}
								case 58u:
									WaitUntil(() => obj._003C_003E4__this.QuitState(quitMark) != TacQuitState.None || !obj._003C_003E4__this.Env.IsVmRunning(), 5000);
									num3 = (int)(num2 * 567820314) ^ -1530281827;
									continue;
								case 57u:
									if (!flag4 & flag5)
									{
										num3 = (int)((num2 * 952722629) ^ 0x560EFD08);
										continue;
									}
									num26 = 0;
									goto IL_0a8d;
								case 55u:
									obj.log(_003CModule_003E.smethod_2<string>(2099508632));
									num3 = -76023671;
									continue;
								case 54u:
								{
									int num22;
									int num23;
									if (!TacStore.IsOpen())
									{
										num22 = 1996735040;
										num23 = 1996735040;
									}
									else
									{
										num22 = 271513665;
										num23 = 271513665;
									}
									num3 = num22 ^ ((int)num2 * -1744341770);
									continue;
								}
								case 53u:
								{
									obj.method_0(CloseStage.Adb, StageStatus.Running);
									adb = new TacAdb(Env);
									int num11;
									int num12;
									if (!ConnectWatchingNetwork(adb, obj.log))
									{
										num11 = -302148826;
										num12 = -302148826;
									}
									else
									{
										num11 = -600282849;
										num12 = -600282849;
									}
									num3 = num11 ^ (int)(num2 * 532319850);
									continue;
								}
								case 52u:
								{
									int num10;
									if (flag2)
									{
										num3 = -694960539;
										num10 = -694960539;
									}
									else
									{
										num3 = -1514029528;
										num10 = -1514029528;
									}
									continue;
								}
								case 51u:
									obj.method_0(CloseStage.SideApps, StageStatus.Running);
									num3 = (int)(num2 * 1228266415) ^ -158536484;
									continue;
								case 50u:
									storeLines = new ConcurrentQueue<string>();
									num3 = (int)((num2 * 2130856180) ^ 0x26D1B33D);
									continue;
								case 49u:
									flag2 = WaitVmExit(30000, headlessOnly: false);
									num3 = ((int)num2 * -774641430) ^ 0x20ED5EB;
									continue;
								case 48u:
									adb.ForceStop(_003CModule_003E.smethod_4<string>(-1660408354));
									num3 = -95428685;
									continue;
								case 47u:
									obj.method_0(CloseStage.SelfShutdown, StageStatus.Running, _003CModule_003E.smethod_4<string>(964116784));
									num3 = -1239753338;
									continue;
								case 46u:
									if (task.Wait(20000))
									{
										num3 = (int)(num2 * 1929332290) ^ -598550001;
										continue;
									}
									num8 = 0;
									goto IL_0c39;
								case 45u:
								{
									int num58;
									int num59;
									if (!PubgInstalled(adb))
									{
										num58 = -1885942259;
										num59 = -1885942259;
									}
									else
									{
										num58 = -749153049;
										num59 = -749153049;
									}
									num3 = num58 ^ ((int)num2 * -800538066);
									continue;
								}
								case 44u:
									closeStage = CloseStage.SelfShutdown;
									obj.method_0(CloseStage.SelfShutdown, StageStatus.Running, flag4 ? _003CModule_003E.smethod_5<string>(593524317) : "");
									num3 = -1823449263;
									continue;
								case 43u:
									num13 = ((!quitting) ? 1 : 0);
									goto IL_0595;
								case 42u:
									quitting = false;
									num3 = ((int)num2 * -596913866) ^ -828349591;
									continue;
								case 40u:
									obj.log(_003CModule_003E.smethod_3<string>(-1127886634));
									num3 = -1503816013;
									continue;
								case 39u:
								{
									int num54;
									if (flag2)
									{
										num3 = -1340127425;
										num54 = -1340127425;
									}
									else
									{
										num3 = -1826082196;
										num54 = -1826082196;
									}
									continue;
								}
								case 38u:
								{
									int num50;
									int num51;
									if (!QuitSigns(quitMark).Tried)
									{
										num50 = -825251701;
										num51 = -825251701;
									}
									else
									{
										num50 = -1468200377;
										num51 = -1468200377;
									}
									num3 = num50 ^ ((int)num2 * -1339133870);
									continue;
								}
								case 37u:
									result2 = obj.method_1();
									num3 = ((int)num2 * -909622911) ^ -1379124437;
									continue;
								case 36u:
								{
									quitMark = LogLength();
									int num45;
									if (!(flag4 = adb.IsRunning(_003CModule_003E.smethod_5<string>(1217683950))))
									{
										num3 = -95428685;
										num45 = -95428685;
									}
									else
									{
										num3 = -637563020;
										num45 = -637563020;
									}
									continue;
								}
								case 35u:
									flag = adb.TrySync(15000);
									num3 = (int)((num2 * 1522110522) ^ 0x81652EA);
									continue;
								case 34u:
									obj.method_0(CloseStage.SelfShutdown, StageStatus.Done);
									obj.method_0(CloseStage.WindowClose, StageStatus.Skipped, _003CModule_003E.smethod_5<string>(866179223));
									num3 = -1245505218;
									continue;
								case 33u:
								{
									int num42;
									if (flag2)
									{
										num3 = -1304428531;
										num42 = -1304428531;
									}
									else
									{
										num3 = -555529349;
										num42 = -555529349;
									}
									continue;
								}
								case 32u:
									obj.method_0(CloseStage.SelfShutdown, StageStatus.Running, _003CModule_003E.smethod_3<string>(1882029821));
									num3 = -1408437958;
									continue;
								case 31u:
									num8 = (task.Result ? 1 : 0);
									goto IL_0c39;
								case 30u:
									TacStore.Close(obj.log);
									num3 = ((int)num2 * -902533302) ^ -347634122;
									continue;
								case 29u:
									obj.log(result);
									num3 = ((int)num2 * -216744083) ^ 0x4DB0301C;
									continue;
								case 27u:
									LaunchPackage(_003CModule_003E.smethod_6<string>(-410745807));
									num3 = -835403774;
									continue;
								case 26u:
									flag2 = WaitTacQuit(10000, quitMark, out quitting);
									num3 = ((int)num2 * -259745635) ^ 0x6AB98C87;
									continue;
								case 25u:
								{
									int num38;
									int num39;
									if (!flag4)
									{
										num38 = -978566545;
										num39 = -978566545;
									}
									else
									{
										num38 = -1522386564;
										num39 = -1522386564;
									}
									num3 = num38 ^ ((int)num2 * -1476100021);
									continue;
								}
								case 24u:
								{
									int num37;
									if (!flag4)
									{
										num3 = -1503816013;
										num37 = -1503816013;
									}
									else
									{
										num3 = -1166738005;
										num37 = -1166738005;
									}
									continue;
								}
								case 23u:
									quitting = true;
									flag2 = WaitVmExit(90000, headlessOnly: false);
									num3 = (int)((num2 * 1081959363) ^ 0x7676E06C);
									continue;
								case 22u:
									if (quitting2)
									{
										num3 = (int)((num2 * 687088108) ^ 0x69B4A207);
										continue;
									}
									num5 = 0;
									goto IL_06e9;
								case 21u:
									adb.Sync();
									flag7 = true;
									obj.method_0(CloseStage.Sync, StageStatus.Done);
									obj.log(_003CModule_003E.smethod_2<string>(820247222));
									closeStage = CloseStage.SideApps;
									num3 = -646976697;
									continue;
								case 20u:
									stopwatch = Stopwatch.StartNew();
									num3 = -500853673;
									continue;
								case 19u:
									WaitUntil(() => adb.IsRunning(_003CModule_003E.smethod_4<string>(-1660408354)), 60000);
									Thread.Sleep(3000);
									num3 = ((int)num2 * -1939656656) ^ 0x8044ABA;
									continue;
								case 18u:
									obj.method_0(CloseStage.SelfShutdown, StageStatus.Running, _003CModule_003E.smethod_5<string>(507187850));
									obj.log(_003CModule_003E.smethod_3<string>(880284429));
									num3 = -1607577167;
									continue;
								case 17u:
									num36 = ((!flag6) ? 1 : 0);
									goto IL_06bc;
								case 16u:
									obj.method_0(CloseStage.Store, StageStatus.Skipped, flag5 ? _003CModule_003E.smethod_6<string>(748659781) : _003CModule_003E.smethod_4<string>(-601265317));
									num3 = -1439016581;
									continue;
								case 15u:
								{
									int num29;
									int num30;
									if (!Env.IsVmRunning())
									{
										num29 = 847180345;
										num30 = 847180345;
									}
									else
									{
										num29 = 94872401;
										num30 = 94872401;
									}
									num3 = num29 ^ ((int)num2 * -445275566);
									continue;
								}
								case 14u:
									num26 = ((QuitState(mark2) == TacQuitState.GaveUp) ? 1 : 0);
									goto IL_0a8d;
								case 13u:
									obj.method_0(CloseStage.Sync, StageStatus.Running);
									num3 = ((int)num2 * -906359829) ^ -209706642;
									continue;
								case 12u:
								{
									obj.method_0(CloseStage.Store, StageStatus.Running);
									int num24;
									int num25;
									if (!flag4)
									{
										num24 = -1040090957;
										num25 = -1040090957;
									}
									else
									{
										num24 = -313683670;
										num25 = -313683670;
									}
									num3 = num24 ^ ((int)num2 * -1995088750);
									continue;
								}
								case 11u:
								{
									int num19;
									int num20;
									if (task == null)
									{
										num19 = -1461562473;
										num20 = -1461562473;
									}
									else
									{
										num19 = -211491316;
										num20 = -211491316;
									}
									num3 = num19 ^ (int)(num2 * 1121258651);
									continue;
								}
								case 10u:
								{
									int num14;
									int num15;
									if (!Env.IsVmRunning())
									{
										num14 = -1419673151;
										num15 = -1419673151;
									}
									else
									{
										num14 = -958861245;
										num15 = -958861245;
									}
									num3 = num14 ^ ((int)num2 * -927881356);
									continue;
								}
								case 9u:
									task = Task.Run(() => TacStore.Close(storeLines.Enqueue));
									num3 = -155831925;
									continue;
								case 8u:
									result2 = obj.method_2();
									num3 = ((int)num2 * -1349132135) ^ -152447140;
									continue;
								case 7u:
									adb.TrySync(15000);
									adb.ForceStop(_003CModule_003E.smethod_4<string>(-1660408354));
									num3 = -1147231876;
									continue;
								case 6u:
									obj = CS_0024_003C_003E8__locals48;
									num3 = ((int)num2 * -1113712214) ^ 0x485B4054;
									continue;
								case 5u:
									mark = LogLength();
									num3 = ((int)num2 * -631031821) ^ 0x73DE26B5;
									continue;
								case 4u:
									obj.method_0(CloseStage.StopPubg, flag4 ? StageStatus.Done : StageStatus.Skipped, flag4 ? _003CModule_003E.smethod_6<string>(1009867510) : _003CModule_003E.smethod_3<string>(-462561285));
									num3 = -73247011;
									continue;
								case 3u:
									obj.method_0(CloseStage.SyncAgain, flag ? StageStatus.Done : StageStatus.Skipped, flag ? "" : _003CModule_003E.smethod_2<string>(-764512211));
									num3 = -1103125486;
									continue;
								case 2u:
									LaunchPackage(_003CModule_003E.smethod_2<string>(1888611315));
									WaitUntil(() => adb.IsRunning(_003CModule_003E.smethod_2<string>(1888611315)), 12000);
									Thread.Sleep(2000);
									adb.TrySync(15000);
									num3 = -108966016;
									continue;
								case 1u:
									if (!WaitTacQuit(45000, mark, out quitting2))
									{
										num3 = ((int)num2 * -872809277) ^ 0x70BABEA6;
										continue;
									}
									num5 = 1;
									goto IL_06e9;
								case 0u:
									num4 = (WaitTacQuit(timeoutMs, quitMark, out quitting) ? 1 : 0);
									goto IL_05ed;
								default:
									goto end_IL_1315;
								case 67u:
									break;
								case 56u:
									goto end_IL_1315;
								case 28u:
								case 41u:
									goto IL_1d17;
									IL_0c39:
									flag3 = (byte)num8 != 0;
									num3 = -362087718;
									continue;
									IL_0595:
									if (((uint)num13 & (flag5 ? 1u : 0u)) != 0)
									{
										num3 = -1260772397;
										num16 = -1260772397;
									}
									else
									{
										num3 = -1616679849;
										num16 = -1616679849;
									}
									continue;
									IL_0a8d:
									flag6 = (byte)num26 != 0;
									num3 = -283731178;
									continue;
									IL_06e9:
									flag2 = (byte)num5 != 0;
									num3 = -694960539;
									continue;
									IL_06bc:
									if (((uint)num36 & (flag4 ? 1u : 0u)) == 0)
									{
										num3 = -1340127425;
										num53 = -1340127425;
									}
									else
									{
										num3 = -465581632;
										num53 = -465581632;
									}
									continue;
									IL_06bb:
									num36 = 0;
									goto IL_06bc;
									IL_05ed:
									flag2 = (byte)num4 != 0;
									num3 = -404631067;
									continue;
								}
								goto IL_1494;
								continue;
								end_IL_1315:
								break;
							}
							break;
						}
					}
					catch (TacException ex)
					{
						while (true)
						{
							IL_17e1:
							int num60 = -871979249;
							while (true)
							{
								int num61;
								int num63;
								int num62;
								switch ((num2 = (uint)(num60 ^ -2099892725)) % 21)
								{
								case 20u:
									CS_0024_003C_003E8__locals48.method_0(closeStage, StageStatus.Skipped, _003CModule_003E.smethod_2<string>(-916197254));
									num60 = -1965132356;
									continue;
								case 19u:
									CS_0024_003C_003E8__locals48.log(_003CModule_003E.smethod_2<string>(-760256337));
									num60 = -269786209;
									continue;
								case 18u:
									CS_0024_003C_003E8__locals48.log(flag5 ? _003CModule_003E.smethod_5<string>(-881078384) : _003CModule_003E.smethod_5<string>(-1633714978));
									num60 = -867806180;
									continue;
								case 17u:
								{
									int num64;
									int num65;
									if (!WaitVmExit(90000, headlessOnly: false))
									{
										num64 = -1202925467;
										num65 = -1202925467;
									}
									else
									{
										num64 = -232725382;
										num65 = -232725382;
									}
									num60 = num64 ^ (int)(num2 * 465660674);
									continue;
								}
								case 14u:
								{
									int num66;
									int num67;
									if (!flag7)
									{
										num66 = -631392385;
										num67 = -631392385;
									}
									else
									{
										num66 = -1799052480;
										num67 = -1799052480;
									}
									num60 = num66 ^ ((int)num2 * -72510360);
									continue;
								}
								case 13u:
								{
									int num71;
									int num72;
									if (!(flag8 | flag9))
									{
										num71 = -1240888264;
										num72 = -1240888264;
									}
									else
									{
										num71 = -1216991998;
										num72 = -1216991998;
									}
									num60 = num71 ^ (int)(num2 * 797422701);
									continue;
								}
								case 12u:
									if (closeStage == CloseStage.Adb)
									{
										num60 = (int)(num2 * 449710724) ^ -690366677;
										continue;
									}
									num61 = 0;
									goto IL_15be;
								case 11u:
									CS_0024_003C_003E8__locals48.method_0(CloseStage.SelfShutdown, StageStatus.Done);
									num60 = (int)((num2 * 185961716) ^ 0xA7B51C1);
									continue;
								case 10u:
								{
									int num69;
									int num70;
									if (QuitState(num68) != TacQuitState.Decided)
									{
										num69 = -615909547;
										num70 = -615909547;
									}
									else
									{
										num69 = -1865769271;
										num70 = -1865769271;
									}
									num60 = num69 ^ (int)(num2 * 1703580763);
									continue;
								}
								case 9u:
									CS_0024_003C_003E8__locals48.log(_003CModule_003E.smethod_5<string>(-1450415959) + ex.Message + _003CModule_003E.smethod_6<string>(1900642199));
									CS_0024_003C_003E8__locals48.method_0(closeStage, StageStatus.Failed, ex.Message);
									num60 = -31503388;
									continue;
								case 8u:
									CS_0024_003C_003E8__locals48.log(_003CModule_003E.smethod_2<string>(1646581440));
									num60 = -683645197;
									continue;
								case 7u:
									_lastUnsavedClose = DateTime.UtcNow;
									num60 = -601417866;
									continue;
								case 6u:
									CS_0024_003C_003E8__locals48.log(flag8 ? _003CModule_003E.smethod_6<string>(1788462713) : _003CModule_003E.smethod_6<string>(1250963303));
									num60 = -1989935928;
									continue;
								case 5u:
									num61 = (Env.IsVmRunning() ? 1 : 0);
									if (num61 != 0 && !AndroidBootedAt().HasValue)
									{
										DateTime? dateTime = Env.VmStartTime();
										if (dateTime.HasValue)
										{
											DateTime valueOrDefault = dateTime.GetValueOrDefault();
											num63 = ((DateTime.Now - valueOrDefault < TimeSpan.FromMinutes(4.0)) ? 1 : 0);
											goto IL_15bf;
										}
									}
									goto IL_15be;
								case 3u:
									num62 = ((DateTime.UtcNow - _lastUnsavedClose < TimeSpan.FromMinutes(3.0)) ? 1 : 0);
									goto IL_15ce;
								case 1u:
									CS_0024_003C_003E8__locals48.method_0(CloseStage.WindowClose, StageStatus.Skipped, _003CModule_003E.smethod_3<string>(881273066));
									num60 = -1562749290;
									continue;
								case 2u:
									break;
								case 0u:
									CS_0024_003C_003E8__locals48.log(_003CModule_003E.smethod_4<string>(-610479478));
									result2 = CS_0024_003C_003E8__locals48.method_2();
									goto end_IL_177a;
								default:
									CS_0024_003C_003E8__locals48.log(_003CModule_003E.smethod_5<string>(-780976393));
									goto end_IL_14ad;
								case 15u:
									TacLog.Write(_003CModule_003E.smethod_2<string>(-577808698) + (flag8 ? _003CModule_003E.smethod_2<string>(1158635778) : _003CModule_003E.smethod_6<string>(1225823383)) + _003CModule_003E.smethod_2<string>(519005073));
									result2 = CS_0024_003C_003E8__locals48.method_1();
									goto end_IL_177a;
								case 16u:
									{
										result2 = false;
										goto end_IL_177a;
									}
									IL_15ce:
									flag9 = (byte)num62 != 0;
									num60 = -651594304;
									continue;
									IL_15be:
									num63 = 0;
									goto IL_15bf;
									IL_15bf:
									flag8 = (byte)num63 != 0;
									if (num61 != 0)
									{
										num60 = -879515787;
										continue;
									}
									num62 = 0;
									goto IL_15ce;
								}
								goto IL_17e1;
								continue;
								end_IL_177a:
								break;
							}
							break;
						}
						goto IL_1d17;
						end_IL_14ad:;
					}
					CS_0024_003C_003E8__locals48.method_0(CloseStage.WindowClose, StageStatus.Running);
					while (true)
					{
						int num73 = -1705566026;
						while (true)
						{
							switch ((num2 = (uint)(num73 ^ -2099892725)) % 6)
							{
							case 0u:
								break;
							case 5u:
								num75 = 0;
								num73 = (int)(num2 * 1057059495) ^ -941673901;
								continue;
							default:
								goto IL_18bd;
							case 2u:
								goto IL_1bc0;
							case 3u:
								goto IL_1c7f;
							case 1u:
								processesByName = Process.GetProcessesByName(_003CModule_003E.smethod_6<string>(-1228327687));
								num74 = 0;
								num73 = -1015695303;
								continue;
							}
							break;
							IL_18bd:
							Process process = process2;
							try
							{
								if (process2.CloseMainWindow())
								{
									while (true)
									{
										IL_18fe:
										int num76 = -1533157322;
										while (true)
										{
											switch ((num2 = (uint)(num76 ^ -2099892725)) % 3)
											{
											case 2u:
												goto IL_18cc;
											default:
												goto end_IL_18e0;
											case 0u:
												break;
											case 1u:
												goto end_IL_18e0;
											}
											goto IL_18fe;
											IL_18cc:
											num75++;
											num76 = ((int)num2 * -316359319) ^ -647738033;
											continue;
											end_IL_18e0:
											break;
										}
										break;
									}
								}
							}
							catch
							{
							}
							finally
							{
								if (process != null)
								{
									while (true)
									{
										IL_1949:
										int num77 = -2125478248;
										while (true)
										{
											switch ((num2 = (uint)(num77 ^ -2099892725)) % 3)
											{
											case 1u:
												goto IL_1916;
											default:
												goto end_IL_192b;
											case 0u:
												break;
											case 2u:
												goto end_IL_192b;
											}
											goto IL_1949;
											IL_1916:
											((IDisposable)process).Dispose();
											num77 = (int)((num2 * 747716419) ^ 0x542C24AC);
											continue;
											end_IL_192b:
											break;
										}
										break;
									}
								}
							}
							num74++;
							goto IL_1c75;
							IL_1c7f:
							process2 = processesByName[num74];
							num73 = -1664650697;
							continue;
							IL_1c75:
							int num78 = -778188040;
							goto IL_1bf7;
							IL_1bf7:
							while (true)
							{
								int num91;
								switch ((num2 = (uint)(num78 ^ -2099892725)) % 26)
								{
								case 25u:
									num91 = (WaitOwnQuit(num68, 45000) ? 1 : 0);
									goto IL_195e;
								case 24u:
									break;
								case 23u:
									CS_0024_003C_003E8__locals48.log(_003CModule_003E.smethod_5<string>(1269846645));
									num78 = -406012726;
									continue;
								case 22u:
									CS_0024_003C_003E8__locals48.method_0(CloseStage.WindowClose, StageStatus.Done);
									num78 = (int)(num2 * 1240899840) ^ -717800822;
									continue;
								case 21u:
									flag11 = !Env.IsVmRunning();
									num78 = -119264108;
									continue;
								case 20u:
								{
									int num85;
									int num86;
									if (tacVmReport != null)
									{
										num85 = -256408485;
										num86 = -256408485;
									}
									else
									{
										num85 = -736543783;
										num86 = -736543783;
									}
									num78 = num85 ^ ((int)num2 * -1524760835);
									continue;
								}
								case 18u:
									tacQuitState = QuitState(num68);
									num78 = ((int)num2 * -141534047) ^ 0xD220FB3;
									continue;
								case 17u:
								{
									int num81;
									int num82;
									if (num75 <= 0)
									{
										num81 = 397558378;
										num82 = 397558378;
									}
									else
									{
										num81 = 877856571;
										num82 = 877856571;
									}
									num78 = num81 ^ ((int)num2 * -1413827856);
									continue;
								}
								case 16u:
									if (flag10)
									{
										num78 = -113568894;
										continue;
									}
									num91 = 0;
									goto IL_195e;
								case 15u:
									flag10 = true;
									num78 = -409243719;
									continue;
								case 14u:
									goto IL_1a93;
								case 13u:
									flag10 = false;
									num78 = -409243719;
									continue;
								case 12u:
								{
									int num87;
									int num88;
									if (tacVmReport.State != TacVmState.Stuck)
									{
										num87 = 269280225;
										num88 = 269280225;
									}
									else
									{
										num87 = 365641388;
										num88 = 365641388;
									}
									num78 = num87 ^ ((int)num2 * -1523654892);
									continue;
								}
								case 11u:
									CS_0024_003C_003E8__locals48.method_0(CloseStage.Verify, StageStatus.Failed, _003CModule_003E.smethod_3<string>(549961894));
									tacVmReport = TacVmHealth.Check(Env);
									num78 = -704245901;
									continue;
								case 8u:
									CS_0024_003C_003E8__locals48.log(flag5 ? _003CModule_003E.smethod_5<string>(1749708314) : _003CModule_003E.smethod_3<string>(-1281347204));
									num78 = -1036602783;
									continue;
								case 7u:
								{
									int num89;
									int num90;
									if (!flag11)
									{
										num89 = 1447089406;
										num90 = 1447089406;
									}
									else
									{
										num89 = 2087135582;
										num90 = 2087135582;
									}
									num78 = num89 ^ ((int)num2 * -1118933849);
									continue;
								}
								case 6u:
									CS_0024_003C_003E8__locals48.method_0(CloseStage.WindowClose, StageStatus.Failed, (num75 == 0) ? _003CModule_003E.smethod_4<string>(-228963555) : _003CModule_003E.smethod_3<string>(445149935));
									num78 = -715733986;
									continue;
								case 4u:
								{
									int num83;
									int num84;
									if (tacQuitState != TacQuitState.Decided)
									{
										num83 = 603655950;
										num84 = 603655950;
									}
									else
									{
										num83 = 1016232676;
										num84 = 1016232676;
									}
									num78 = num83 ^ ((int)num2 * -815506365);
									continue;
								}
								case 3u:
									goto end_IL_1bf7;
								case 2u:
								{
									int num79;
									int num80;
									if (tacQuitState == TacQuitState.Pending)
									{
										num79 = -877932506;
										num80 = -877932506;
									}
									else
									{
										num79 = -1563914723;
										num80 = -1563914723;
									}
									num78 = num79 ^ ((int)num2 * -730404545);
									continue;
								}
								case 0u:
									goto IL_1c75;
								case 1u:
									CS_0024_003C_003E8__locals48.method_0(CloseStage.WindowClose, StageStatus.Skipped, _003CModule_003E.smethod_6<string>(80432787));
									CS_0024_003C_003E8__locals48.log(_003CModule_003E.smethod_4<string>(-610479478));
									return CS_0024_003C_003E8__locals48.method_2();
								case 5u:
									CS_0024_003C_003E8__locals48.log(tacVmReport.Headline + _003CModule_003E.smethod_5<string>(2078513065) + tacVmReport.Detail);
									return false;
								case 9u:
									return CS_0024_003C_003E8__locals48.method_2();
								case 10u:
									return false;
								default:
									goto end_IL_187b;
									IL_195e:
									flag11 = (byte)num91 != 0;
									num78 = -2092179225;
									continue;
								}
								CS_0024_003C_003E8__locals48.log(_003CModule_003E.smethod_2<string>(1693211073));
								int num92;
								if (WaitVmExit(20000, headlessOnly: false))
								{
									num78 = -1045435289;
									num92 = -1045435289;
								}
								else
								{
									num78 = -1136764742;
									num92 = -1136764742;
								}
								continue;
								IL_1a93:
								int num93;
								if (flag11)
								{
									num78 = -1711713760;
									num93 = -1711713760;
								}
								else
								{
									num78 = -1150483925;
									num93 = -1150483925;
								}
								continue;
								end_IL_1bf7:
								break;
							}
							goto IL_1bc0;
							IL_1bc0:
							if (num74 >= processesByName.Length)
							{
								num78 = -1920755736;
								goto IL_1bf7;
							}
							goto IL_1c7f;
						}
						continue;
						end_IL_187b:
						break;
					}
					goto IL_1d17;
				case 26u:
					return CS_0024_003C_003E8__locals48.method_1();
				case 27u:
					{
						CS_0024_003C_003E8__locals48.log(_003CModule_003E.smethod_4<string>(-610479478));
						return CS_0024_003C_003E8__locals48.method_2();
					}
					IL_1d17:
					return result2;
				}
				break;
			}
		}
	}

	public DateTime? AndroidBootedAt()
	{
		if (!Env.IsVmRunning())
		{
			return null;
		}
		try
		{
			return TacNetCheck.BootedAt(ReadLogLines(Math.Max(0L, LogLength() - 524288L), skipPartial: true), Env.VmStartTime());
		}
		catch
		{
			return null;
		}
	}

	public bool AndroidOffline()
	{
		return TacNetCheck.Offline(Env, AndroidBootedAt());
	}

	public bool NetworkFailedAndSilent()
	{
		if (!NetFailedNow())
		{
			goto IL_0008;
		}
		goto IL_0064;
		IL_0008:
		int num = 1314629300;
		goto IL_003b;
		IL_003b:
		Task<bool> task = default;
		while (true)
		{
			uint num2;
			switch ((num2 = (uint)(num ^ 0xC02BF7)) % 6)
			{
			case 5u:
				break;
			case 1u:
			{
				int num3;
				int num4;
				if (!task.Wait(TacNetCheck.ConnectPatience))
				{
					num3 = 1413741479;
					num4 = 1413741479;
				}
				else
				{
					num3 = 638214891;
					num4 = 638214891;
				}
				num = num3 ^ (int)(num2 * 1197636072);
				continue;
			}
			case 4u:
				goto IL_0064;
			case 0u:
				return !task.Result;
			default:
				return true;
			case 3u:
				return false;
			}
			break;
		}
		goto IL_0008;
		IL_0064:
		task = Task.Run(() =>
		{
			try
			{
				new TacAdb(Env).ConnectVerified((string _) =>
				{
				});
				return true;
			}
			catch
			{
				return false;
			}
		});
		num = 1003001078;
		goto IL_003b;
	}

	private bool NetFailedNow()
	{
		try
		{
			return TacNetCheck.NetFailed(ReadLogLines(Math.Max(0L, LogLength() - 524288L), skipPartial: true));
		}
		catch
		{
			return false;
		}
	}

	private bool ConnectWatchingNetwork(TacAdb adb, Action<string> log)
	{
		Task task = Task.Run(() =>
		{
			adb.ConnectVerified(log);
		});
		TimeSpan timeSpan = default;
		long tickCount = default;
		TaskAwaiter awaiter = default;
		while (true)
		{
			int num = -636107632;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -1738002087)) % 11)
				{
				case 10u:
				{
					int num6;
					if (!TacNetCheck.GiveUpConnecting(timeSpan, timeSpan >= TacNetCheck.ConnectPatience && NetFailedNow()))
					{
						num = -1466402859;
						num6 = -1466402859;
					}
					else
					{
						num = -340957973;
						num6 = -340957973;
					}
					continue;
				}
				case 9u:
					task.ContinueWith((Task t) => t.Exception, TaskContinuationOptions.OnlyOnFaulted);
					num = -1148515091;
					continue;
				case 8u:
					Thread.Sleep(1000);
					timeSpan = TimeSpan.FromMilliseconds(Environment.TickCount64 - tickCount);
					num = -917931242;
					continue;
				case 6u:
					awaiter.GetResult();
					num = (int)(num2 * 1952803262) ^ -566396762;
					continue;
				case 4u:
					tickCount = Environment.TickCount64;
					num = (int)((num2 * 663838495) ^ 0x9D72D82);
					continue;
				case 2u:
				{
					int num4;
					int num5;
					if (!task.IsCompleted)
					{
						num4 = -621501453;
						num5 = -621501453;
					}
					else
					{
						num4 = -142843929;
						num5 = -142843929;
					}
					num = num4 ^ ((int)num2 * -624111058);
					continue;
				}
				case 1u:
					awaiter = task.GetAwaiter();
					num = (int)((num2 * 207894747) ^ 0x25E199F9);
					continue;
				case 0u:
				{
					int num3;
					if (task.IsCompleted)
					{
						num = -1847096017;
						num3 = -1847096017;
					}
					else
					{
						num = -182359603;
						num3 = -182359603;
					}
					continue;
				}
				case 5u:
					break;
				default:
					return true;
				case 7u:
					return false;
				}
				break;
			}
		}
	}

	public bool CloseWithoutAndroid(Action<string> log)
	{
		bool flag = default;
		long mark3 = default;
		long mark2 = default;
		bool quitting = default;
		int num14 = default;
		long mark = default;
		while (true)
		{
			int num = 349794987;
			while (true)
			{
				uint num2;
				int num4;
				int num3;
				int num5;
				switch ((num2 = (uint)(num ^ 0x247ABB50)) % 27)
				{
				case 26u:
					TacStore.Close(log);
					num = ((int)num2 * -1254549332) ^ 0x4785D191;
					continue;
				case 25u:
					log(_003CModule_003E.smethod_6<string>(1009620071));
					num = 685305756;
					continue;
				case 24u:
				{
					int num13;
					if (!flag)
					{
						num = 49114411;
						num13 = 49114411;
					}
					else
					{
						num = 1655831711;
						num13 = 1655831711;
					}
					continue;
				}
				case 23u:
				{
					int num15;
					int num16;
					if (QuitState(mark3) == TacQuitState.Decided)
					{
						num15 = -1210899075;
						num16 = -1210899075;
					}
					else
					{
						num15 = -367410394;
						num16 = -367410394;
					}
					num = num15 ^ ((int)num2 * -1019958156);
					continue;
				}
				case 22u:
					log(flag ? _003CModule_003E.smethod_2<string>(-2144573157) : _003CModule_003E.smethod_6<string>(462064693));
					num = 1207762649;
					continue;
				case 21u:
					num4 = (WaitVmExit(30000, headlessOnly: false) ? 1 : 0);
					goto IL_00d3;
				case 20u:
				{
					LaunchPackage(_003CModule_003E.smethod_5<string>(2118601869));
					int num12;
					if (WaitForLog((string l) => l.Contains(_003CModule_003E.smethod_5<string>(1737150558), StringComparison.Ordinal) || l.Contains(_003CModule_003E.smethod_5<string>(245642894), StringComparison.Ordinal), mark2, 30000))
					{
						num = 1295930112;
						num12 = 1295930112;
					}
					else
					{
						num = 1002038057;
						num12 = 1002038057;
					}
					continue;
				}
				case 18u:
				{
					int num17;
					int num18;
					if (Env.IsVmRunning())
					{
						num17 = 678633823;
						num18 = 678633823;
					}
					else
					{
						num17 = 1578543103;
						num18 = 1578543103;
					}
					num = num17 ^ (int)(num2 * 458330550);
					continue;
				}
				case 17u:
					mark2 = LogLength();
					num = (int)(num2 * 1046974901) ^ -370367727;
					continue;
				case 16u:
					if (quitting)
					{
						num = (int)(num2 * 466311305) ^ -1904458195;
						continue;
					}
					num4 = 0;
					goto IL_00d3;
				case 15u:
					TacNetCheck.CloseAppWindows();
					num = (int)((num2 * 367290241) ^ 0x32C0C804);
					continue;
				case 14u:
					log(_003CModule_003E.smethod_6<string>(-628018079));
					num = 747584618;
					continue;
				case 13u:
				{
					int num8;
					int num9;
					if (quitting)
					{
						num8 = 984738953;
						num9 = 984738953;
					}
					else
					{
						num8 = 1316392257;
						num9 = 1316392257;
					}
					num = num8 ^ ((int)num2 * -999726040);
					continue;
				}
				case 12u:
					TacLog.Write(_003CModule_003E.smethod_3<string>(726823859));
					num = 1079089774;
					continue;
				case 11u:
					WaitVmExit(20000, headlessOnly: false);
					num = (int)((num2 * 1487783747) ^ 0x3805D906);
					continue;
				case 10u:
				{
					bool flag2 = TacStore.KeepsAndroid(Env);
					mark3 = LogLength();
					num14 = TacNetCheck.CloseAppWindows();
					if (num14 > 0)
					{
						WaitUntil(() => QuitState(mark3) != TacQuitState.None || !Env.IsVmRunning(), 5000);
					}
					if (flag2)
					{
						num = 1305491257;
						continue;
					}
					goto case 8u;
				}
				case 8u:
					if (!WaitTacQuit((num14 > 0) ? 40000 : 3000, mark3, out quitting))
					{
						num = 371176903;
						continue;
					}
					num3 = 1;
					goto IL_02a5;
				case 9u:
					num3 = (WaitVmExit(30000, headlessOnly: false) ? 1 : 0);
					goto IL_02a5;
				case 7u:
				{
					int num10;
					int num11;
					if (TacStore.IsOpen())
					{
						num10 = 1927852555;
						num11 = 1927852555;
					}
					else
					{
						num10 = 1038420594;
						num11 = 1038420594;
					}
					num = num10 ^ (int)(num2 * 164606795);
					continue;
				}
				case 5u:
					Thread.Sleep(1500);
					num = ((int)num2 * -1789209630) ^ -217041030;
					continue;
				case 4u:
					if (!WaitTacQuit(40000, mark, out quitting))
					{
						num = ((int)num2 * -102883084) ^ -1581373755;
						continue;
					}
					num4 = 1;
					goto IL_00d3;
				case 3u:
				{
					int num6;
					int num7;
					if (Env.IsVmRunning())
					{
						num6 = -1927518426;
						num7 = -1927518426;
					}
					else
					{
						num6 = -1154199445;
						num7 = -1154199445;
					}
					num = num6 ^ ((int)num2 * -1031519680);
					continue;
				}
				case 2u:
					mark = LogLength();
					num = (int)(num2 * 1948833435) ^ -223129017;
					continue;
				case 1u:
					if (quitting)
					{
						num = (int)((num2 * 1123830229) ^ 0x696874CA);
						continue;
					}
					num3 = 0;
					goto IL_02a5;
				case 0u:
					break;
				case 6u:
					return true;
				default:
					{
						return flag;
					}
					IL_00d3:
					flag = (byte)num4 != 0;
					num = 1002038057;
					continue;
					IL_02a5:
					flag = (byte)num3 != 0;
					if (num3 == 0)
					{
						num = 120339764;
						num5 = 120339764;
					}
					else
					{
						num = 1002038057;
						num5 = 1002038057;
					}
					continue;
				}
				break;
			}
		}
	}

	private bool WaitDiskQuiet(TimeSpan quiet, int timeoutMs)
	{
		string fileName = Path.Combine(Env.Root, _003CModule_003E.smethod_6<string>(940544694), _003CModule_003E.smethod_4<string>(602881326));
		Stopwatch stopwatch = default;
		bool result = default;
		while (true)
		{
			int num = 355444950;
			while (true)
			{
				int num3;
				uint num2;
				switch ((num2 = (uint)(num ^ 0x66F20358)) % 4)
				{
				case 2u:
					goto IL_0027;
				case 0u:
					break;
				case 3u:
					if (stopwatch.ElapsedMilliseconds >= timeoutMs)
					{
						num3 = 1294050612;
						goto IL_010e;
					}
					goto default;
				default:
					{
						try
						{
							FileInfo fileInfo = new FileInfo(fileName);
							if (fileInfo.Exists)
							{
								goto IL_0088;
							}
							goto IL_00ed;
							IL_0088:
							int num4 = 177106857;
							goto IL_00c7;
							IL_00c7:
							while (true)
							{
								switch ((num2 = (uint)(num4 ^ 0x66F20358)) % 5)
								{
								case 2u:
									break;
								case 1u:
								{
									int num5;
									int num6;
									if (!(DateTime.Now - fileInfo.LastWriteTime >= quiet))
									{
										num5 = 196297070;
										num6 = 196297070;
									}
									else
									{
										num5 = 736538800;
										num6 = 736538800;
									}
									num4 = num5 ^ (int)(num2 * 1593728389);
									continue;
								}
								default:
									goto end_IL_0079;
								case 0u:
									goto IL_00ed;
								case 3u:
									goto end_IL_0079;
								case 4u:
									goto IL_013f;
								}
								break;
							}
							goto IL_0088;
							IL_00ed:
							result = true;
							num4 = 87338485;
							goto IL_00c7;
							end_IL_0079:;
						}
						catch
						{
							result = false;
							goto IL_013f;
						}
						Thread.Sleep(1000);
						goto IL_0109;
					}
					IL_010e:
					switch ((num2 = (uint)(num3 ^ 0x66F20358)) % 4)
					{
					case 1u:
						break;
					case 3u:
						goto IL_0109;
					case 0u:
						return false;
					default:
						goto IL_013f;
					}
					goto case 3u;
					IL_013f:
					return result;
					IL_0109:
					num3 = 488959957;
					goto IL_010e;
				}
				break;
				IL_0027:
				stopwatch = Stopwatch.StartNew();
				num = (int)((num2 * 949736516) ^ 0x28091CAB);
			}
		}
	}

	public string ApplyDisplayWithRestart(int width, int height, int dpi, Action<string> log)
	{
		int dpi2 = default;
		TacController tacController = default;
		int width2 = default;
		int height2 = default;
		Action<string> log2 = default;
		while (true)
		{
			int num = -1765398210;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -814067086)) % 6)
				{
				case 4u:
					dpi2 = dpi;
					num = (int)(num2 * 1653241673) ^ -976158390;
					continue;
				case 2u:
					tacController = this;
					num = (int)((num2 * 1595399278) ^ 0x36FC41F9);
					continue;
				case 1u:
					width2 = width;
					height2 = height;
					num = (int)(num2 * 1499831603) ^ -210335861;
					continue;
				case 0u:
					log2 = log;
					num = (int)((num2 * 1501762435) ^ 0x7550072D);
					continue;
				case 5u:
					break;
				default:
					return WithTacStopped(() => tacController.Config.ApplyDisplay(width2, height2, dpi2, log2), log2);
				}
				break;
			}
		}
	}

	public string ApplyRendererWithRestart(bool openGl, Action<string> log)
	{
		return WithTacStopped(() => Config.ApplyRenderer(openGl, log), log);
	}

	private string WithTacStopped(Func<string> apply, Action<string> log)
	{
		bool flag;
		if (flag = Env.IsVmRunning())
		{
			while (true)
			{
				int num = -1805677223;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -1353071722)) % 6)
					{
					case 5u:
						log(_003CModule_003E.smethod_4<string>(10635667));
						num = -193562847;
						continue;
					case 4u:
						Thread.Sleep(2000);
						num = -1828584975;
						continue;
					case 3u:
					{
						int num3;
						int num4;
						if (!CloseClean(log))
						{
							num3 = 1950908386;
							num4 = 1950908386;
						}
						else
						{
							num3 = 841744024;
							num4 = 841744024;
						}
						num = num3 ^ (int)(num2 * 1025761756);
						continue;
					}
					case 2u:
						break;
					case 0u:
						throw new TacException(_003CModule_003E.smethod_2<string>(235757898));
					default:
						goto end_IL_008d;
					}
					break;
				}
				continue;
				end_IL_008d:
				break;
			}
		}
		string result = apply();
		if (flag)
		{
			PrepareForPlay(log);
			LaunchPackage(_003CModule_003E.smethod_6<string>(-410745807), log);
			log(_003CModule_003E.smethod_4<string>(1705031540));
		}
		return result;
	}

	public IReadOnlyList<string> PrepareForPlay(Action<string> log)
	{
		int num = 0;
		string text3 = default;
		while (true)
		{
			int num2 = 1797505603;
			while (true)
			{
				uint num3;
				switch ((num3 = (uint)(num2 ^ 0x529CF3AD)) % 6)
				{
				case 5u:
				{
					int num15;
					if (TacEnvironment.AnyProcess(_003CModule_003E.smethod_2<string>(1471859052)))
					{
						num2 = 357205040;
						num15 = 357205040;
					}
					else
					{
						num2 = 1412802692;
						num15 = 1412802692;
					}
					continue;
				}
				case 4u:
					num2 = (int)((num3 * 567508797) ^ 0x61446669);
					continue;
				case 3u:
					Thread.Sleep(1000);
					num++;
					num2 = 272208351;
					continue;
				case 2u:
				{
					int num14;
					if (num >= 20)
					{
						num2 = 1412802692;
						num14 = 1412802692;
					}
					else
					{
						num2 = 634179804;
						num14 = 634179804;
					}
					continue;
				}
				case 0u:
					break;
				default:
				{
					IDisposable disposable = TacPlayLock.TryHold(TimeSpan.FromMinutes(2.0));
					try
					{
						TacPlayLock.MarkPrepared();
						List<string> list = new List<string>();
						try
						{
							string text = TacEngines.PrepareForPlay(Env, log);
							while (true)
							{
								IL_0138:
								int num4 = 621325219;
								while (true)
								{
									switch ((num3 = (uint)(num4 ^ 0x529CF3AD)) % 4)
									{
									case 2u:
									{
										int num5;
										int num6;
										if (text == null)
										{
											num5 = 1626165803;
											num6 = 1626165803;
										}
										else
										{
											num5 = 533949670;
											num6 = 533949670;
										}
										num4 = num5 ^ ((int)num3 * -1536549165);
										continue;
									}
									case 1u:
										log(text);
										list.Add(text);
										num4 = ((int)num3 * -1244739570) ^ -718575825;
										continue;
									default:
										goto end_IL_0116;
									case 3u:
										break;
									case 0u:
										goto end_IL_0116;
									}
									goto IL_0138;
									continue;
									end_IL_0116:
									break;
								}
								break;
							}
						}
						catch (Exception ex) when ((ex is TacException || ex is IOException || ex is UnauthorizedAccessException) ? true : false)
						{
							log(_003CModule_003E.smethod_3<string>(1936775940) + ex.Message);
							list.Add(ex.Message);
						}
						string text2 = PinWindow(log);
						while (true)
						{
							int num7 = 1876738054;
							while (true)
							{
								switch ((num3 = (uint)(num7 ^ 0x529CF3AD)) % 5)
								{
								case 3u:
									list.Add(text2);
									num7 = ((int)num3 * -693171537) ^ -344823668;
									continue;
								case 2u:
								{
									int num11;
									int num12;
									if (text2 == null)
									{
										num11 = 1917227940;
										num12 = 1917227940;
									}
									else
									{
										num11 = 12599378;
										num12 = 12599378;
									}
									num7 = num11 ^ (int)(num3 * 934347332);
									continue;
								}
								case 1u:
									log(text2);
									num7 = (int)((num3 * 539389696) ^ 0x7905DE51);
									continue;
								case 4u:
									break;
								default:
									PrepareFrameGen(log);
									list.AddRange(PrepareKeys(log));
									try
									{
										TacLaunchPicture.Current(Env);
										while (true)
										{
											IL_02ce:
											int num8 = 710984955;
											while (true)
											{
												switch ((num3 = (uint)(num8 ^ 0x529CF3AD)) % 5)
												{
												case 3u:
													text3 = TacRenderScale.RestoreOriginal(Env);
													num8 = ((int)num3 * -1484304250) ^ 0x3D7BEC91;
													continue;
												case 2u:
													log(text3);
													num8 = (int)((num3 * 748472435) ^ 0x46C6A328);
													continue;
												case 1u:
												{
													int num9;
													int num10;
													if (text3 == null)
													{
														num9 = -2070729111;
														num10 = -2070729111;
													}
													else
													{
														num9 = -1509416586;
														num10 = -1509416586;
													}
													num8 = num9 ^ ((int)num3 * -1524969559);
													continue;
												}
												default:
													goto end_IL_02a8;
												case 0u:
													break;
												case 4u:
													goto end_IL_02a8;
												}
												goto IL_02ce;
												continue;
												end_IL_02a8:
												break;
											}
											break;
										}
									}
									catch (Exception ex2)
									{
										TacLog.Write(_003CModule_003E.smethod_2<string>(-1012740916) + ex2.Message);
									}
									return list;
								}
								break;
							}
						}
					}
					finally
					{
						if (disposable != null)
						{
							while (true)
							{
								IL_0332:
								int num13 = 1922753472;
								while (true)
								{
									switch ((num3 = (uint)(num13 ^ 0x529CF3AD)) % 3)
									{
									case 1u:
										goto IL_0300;
									default:
										goto end_IL_0314;
									case 2u:
										break;
									case 0u:
										goto end_IL_0314;
									}
									goto IL_0332;
									IL_0300:
									disposable.Dispose();
									num13 = (int)(num3 * 1353958805) ^ -2017985918;
									continue;
									end_IL_0314:
									break;
								}
								break;
							}
						}
					}
				}
				}
				break;
			}
		}
	}

	private void PrepareFrameGen(Action<string> log)
	{
		try
		{
			if (!TacFrameGen.Available(Env))
			{
				return;
			}
			while (true)
			{
				int num = 1952792471;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ 0x539D21D0)) % 4)
					{
					case 3u:
					{
						int num3;
						int num4;
						if (!Config.HasPubgSettings())
						{
							num3 = 1352534465;
							num4 = 1352534465;
						}
						else
						{
							num3 = 1280491118;
							num4 = 1280491118;
						}
						num = num3 ^ (int)(num2 * 1831282589);
						continue;
					}
					case 1u:
						Config.ApplyFrameGen(log);
						num = ((int)num2 * -1484974126) ^ 0x22C81330;
						continue;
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
		catch (Exception ex) when ((ex is TacException || ex is IOException || ex is InvalidOperationException) ? true : false)
		{
			while (true)
			{
				int num5 = 1295044553;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num5 ^ 0x539D21D0)) % 3)
					{
					case 1u:
						goto IL_00b5;
					default:
						return;
					case 2u:
						break;
					case 0u:
						return;
					}
					break;
					IL_00b5:
					log(_003CModule_003E.smethod_3<string>(935030548) + ex.Message);
					num5 = 98329799;
				}
			}
		}
	}

	public string? PinWindow(Action<string> log)
	{
		string result = default;
		try
		{
			if (!Config.HasPubgSettings())
			{
				goto IL_02b0;
			}
			goto IL_032f;
			IL_02b0:
			int num = -262756379;
			goto IL_02b5;
			IL_02b5:
			int num8 = default;
			int num9 = default;
			int dpi = default;
			TacDisplayState tacDisplayState = default;
			int num12 = default;
			(int, int) tuple = default;
			while (true)
			{
				uint num2;
				int num5;
				switch ((num2 = (uint)(num ^ -1953295650)) % 22)
				{
				case 21u:
					break;
				case 20u:
					Config.ApplyDisplay(num8, num9, dpi, log);
					num = ((int)num2 * -112865776) ^ 0x1ED99C3;
					continue;
				case 19u:
				{
					int width = tacDisplayState.Width;
					num12 = tacDisplayState.Height;
					num9 = num12;
					num8 = width;
					num = -677064733;
					continue;
				}
				case 18u:
					num5 = 480;
					goto IL_008f;
				case 17u:
					num8 = tuple.Item1;
					num9 = tuple.Item2;
					num = ((int)num2 * -1324183231) ^ 0x7FA6C6B;
					continue;
				case 16u:
				{
					int num10;
					int num11;
					if (tacDisplayState.Height < 480)
					{
						num10 = -1555143476;
						num11 = -1555143476;
					}
					else
					{
						num10 = -126762935;
						num11 = -126762935;
					}
					num = num10 ^ (int)(num2 * 475285582);
					continue;
				}
				case 15u:
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(46, 2);
					defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_4<string>(2078560305));
					defaultInterpolatedStringHandler.AppendFormatted(num8);
					defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_5<string>(1621835237));
					defaultInterpolatedStringHandler.AppendFormatted(num9);
					defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_5<string>(-1288369110));
					log(defaultInterpolatedStringHandler.ToStringAndClear());
					num = -265591106;
					continue;
				}
				case 14u:
					tuple = TacDisplayPlan.DefaultWindow();
					num = -1608289375;
					continue;
				case 13u:
					result = null;
					num = (int)((num2 * 1340235513) ^ 0x669FD03A);
					continue;
				case 12u:
				{
					int num13;
					int num14;
					if (tacDisplayState.FrameRate >= 0)
					{
						num13 = -1153703;
						num14 = -1153703;
					}
					else
					{
						num13 = -1319516554;
						num14 = -1319516554;
					}
					num = num13 ^ (int)(num2 * 1480365229);
					continue;
				}
				case 10u:
					Config.ApplyFrameRate(240, log);
					num = ((int)num2 * -1223536903) ^ -434833816;
					continue;
				case 8u:
					num = (int)(num2 * 283366800) ^ -1381093309;
					continue;
				case 7u:
					goto IL_01e0;
				case 6u:
					goto IL_020a;
				case 4u:
					if (num12 > 640)
					{
						num = ((int)num2 * -1152903592) ^ 0x24937280;
						continue;
					}
					num5 = tacDisplayState.Dpi;
					goto IL_008f;
				case 2u:
				{
					int num6;
					int num7;
					if (tacDisplayState.Width < 640)
					{
						num6 = 1658351176;
						num7 = 1658351176;
					}
					else
					{
						num6 = 1270167796;
						num7 = 1270167796;
					}
					num = num6 ^ (int)(num2 * 84716149);
					continue;
				}
				case 1u:
				{
					int num3;
					int num4;
					if (tacDisplayState.FrameRate < 240)
					{
						num3 = -903703574;
						num4 = -903703574;
					}
					else
					{
						num3 = -1310073940;
						num4 = -1310073940;
					}
					num = num3 ^ ((int)num2 * -864437090);
					continue;
				}
				case 0u:
					goto end_IL_02b5;
				case 5u:
					goto IL_032f;
				case 3u:
					goto end_IL_0000;
				case 9u:
					result = _003CModule_003E.smethod_3<string>(-678711303);
					goto end_IL_0000;
				default:
					{
						result = null;
						goto end_IL_0000;
					}
					IL_008f:
					dpi = num5;
					num = -1373676091;
					continue;
				}
				int num15;
				if (tacDisplayState.AutoSize)
				{
					num = -131163088;
					num15 = -131163088;
				}
				else
				{
					num = -1486734522;
					num15 = -1486734522;
				}
				continue;
				IL_020a:
				int num16;
				if (tacDisplayState.Pinned)
				{
					num = -1032100053;
					num16 = -1032100053;
				}
				else
				{
					num = -460723195;
					num16 = -460723195;
				}
				continue;
				IL_01e0:
				num12 = tacDisplayState.Dpi;
				int num17;
				if (num12 < 120)
				{
					num = -1036361584;
					num17 = -1036361584;
				}
				else
				{
					num = -952854952;
					num17 = -952854952;
				}
				continue;
				end_IL_02b5:
				break;
			}
			goto IL_02b0;
			IL_032f:
			tacDisplayState = Config.Read();
			int num18;
			if (tacDisplayState.Pinned)
			{
				num = -1282672442;
				num18 = -1282672442;
			}
			else
			{
				num = -594160562;
				num18 = -594160562;
			}
			goto IL_02b5;
			end_IL_0000:;
		}
		catch (Exception ex) when ((ex is TacException || ex is IOException || ex is InvalidOperationException) ? true : false)
		{
			log(_003CModule_003E.smethod_6<string>(1371387480) + ex.Message);
			result = null;
		}
		return result;
	}

	public IReadOnlyList<string> PrepareKeys(Action<string> log)
	{
		int num = 0;
		while (true)
		{
			int num2;
			int num3;
			if (num < 20)
			{
				num2 = 457840202;
				num3 = 457840202;
			}
			else
			{
				num2 = 15225434;
				num3 = 15225434;
			}
			while (true)
			{
				uint num4;
				switch ((num4 = (uint)(num2 ^ 0x3FCBA12B)) % 7)
				{
				case 6u:
					num2 = 1484195434;
					continue;
				case 3u:
				{
					int num10;
					if (TacEnvironment.AnyProcess(_003CModule_003E.smethod_6<string>(-1228327687)))
					{
						num2 = 1484195434;
						num10 = 1484195434;
					}
					else
					{
						num2 = 15225434;
						num10 = 15225434;
					}
					continue;
				}
				case 1u:
					Thread.Sleep(1000);
					num++;
					num2 = 97563491;
					continue;
				case 0u:
				{
					int num9;
					if (Config.HasPubgSettings())
					{
						num2 = 1631233066;
						num9 = 1631233066;
					}
					else
					{
						num2 = 225102095;
						num9 = 225102095;
					}
					continue;
				}
				case 4u:
					break;
				default:
					try
					{
						TacScalePreset picture = TacLaunchPicture.Current(Env).Picture;
						IReadOnlyList<string> readOnlyList = KeymapSession.Prepare(Env, picture, log);
						IEnumerator<string> enumerator = readOnlyList.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0146:
								int num5;
								int num6;
								if (enumerator.MoveNext())
								{
									num5 = 490883442;
									num6 = 490883442;
								}
								else
								{
									num5 = 723295593;
									num6 = 723295593;
								}
								while (true)
								{
									switch ((num4 = (uint)(num5 ^ 0x3FCBA12B)) % 4)
									{
									case 1u:
									{
										string current = enumerator.Current;
										log(current);
										num5 = 127334644;
										continue;
									}
									case 0u:
										num5 = 490883442;
										continue;
									default:
										goto end_IL_0118;
									case 3u:
										break;
									case 2u:
										goto end_IL_0118;
									}
									goto IL_0146;
									continue;
									end_IL_0118:
									break;
								}
								break;
							}
						}
						finally
						{
							if (enumerator != null)
							{
								while (true)
								{
									IL_0189:
									int num7 = 1037758060;
									while (true)
									{
										switch ((num4 = (uint)(num7 ^ 0x3FCBA12B)) % 3)
										{
										case 1u:
											goto IL_0157;
										default:
											goto end_IL_016b;
										case 0u:
											break;
										case 2u:
											goto end_IL_016b;
										}
										goto IL_0189;
										IL_0157:
										enumerator.Dispose();
										num7 = (int)(num4 * 336973149) ^ -1367040497;
										continue;
										end_IL_016b:
										break;
									}
									break;
								}
							}
						}
						return readOnlyList;
					}
					catch (CloudUnavailableException ex)
					{
						while (true)
						{
							int num8 = 659657864;
							while (true)
							{
								switch ((num4 = (uint)(num8 ^ 0x3FCBA12B)) % 3)
								{
								case 1u:
									goto IL_019d;
								case 0u:
									break;
								default:
									return new string[1] { _003CModule_003E.smethod_3<string>(848939705) };
								}
								break;
								IL_019d:
								log(ex.Message + _003CModule_003E.smethod_4<string>(213987867));
								num8 = 1191029631;
							}
						}
					}
					catch (TacException ex2)
					{
						log(ex2.Message + _003CModule_003E.smethod_6<string>(-768554192));
						return new string[1] { ex2.Message };
					}
				case 5u:
					return Array.Empty<string>();
				}
				break;
			}
		}
	}

	public TacGraphicsValues ReadGraphics(Action<string> log)
	{
		TacAdb tacAdb = new TacAdb(Env);
		tacAdb.ConnectVerified(log);
		string remote = FindSav(tacAdb) ?? throw new TacException(_003CModule_003E.smethod_2<string>(-1924979111));
		string text = NewWorkDir();
		try
		{
			string text2 = Path.Combine(text, _003CModule_003E.smethod_5<string>(-363783485));
			byte[] bytes = default;
			string text4 = default;
			byte[] bytes2 = default;
			while (true)
			{
				int num = 1159428488;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ 0x7C80F665)) % 3)
					{
					case 1u:
						goto IL_0047;
					case 2u:
						break;
					default:
						TacSaveFile.Validate(bytes);
						TacLog.Write(_003CModule_003E.smethod_5<string>(-2027240180) + TacSaveFile.Describe(bytes));
						try
						{
							if (TacSaveFile.OwnPages(bytes))
							{
								while (true)
								{
									IL_01c0:
									int num3 = 1855246732;
									while (true)
									{
										switch ((num2 = (uint)(num3 ^ 0x7C80F665)) % 7)
										{
										case 6u:
											text4 = FindUserCustom(tacAdb);
											num3 = (int)(num2 * 1986473978) ^ -1444590152;
											continue;
										case 5u:
											TacLog.Write(_003CModule_003E.smethod_6<string>(-2134928645) + PubgUserCustom.Describe(Encoding.ASCII.GetString(bytes2)));
											num3 = 2132962557;
											continue;
										case 2u:
										{
											int num4;
											int num5;
											if (text4 != null)
											{
												num4 = -1623457421;
												num5 = -1623457421;
											}
											else
											{
												num4 = -1546665549;
												num5 = -1546665549;
											}
											num3 = num4 ^ (int)(num2 * 65632866);
											continue;
										}
										case 1u:
										{
											string text3 = Path.Combine(text, _003CModule_003E.smethod_6<string>(-522430415));
											PullSav(tacAdb, text4, text3, (string _) =>
											{
											});
											bytes2 = File.ReadAllBytes(text3);
											num3 = 1534405017;
											continue;
										}
										case 0u:
											PubgUserCustom.Validate(bytes2);
											num3 = (int)(num2 * 472650691) ^ -1120678516;
											continue;
										default:
											goto end_IL_0192;
										case 4u:
											break;
										case 3u:
											goto end_IL_0192;
										}
										goto IL_01c0;
										continue;
										end_IL_0192:
										break;
									}
									break;
								}
							}
						}
						catch (Exception ex) when ((ex is TacException || ex is IOException) ? true : false)
						{
						}
						return TacSaveFile.Read(bytes);
					}
					break;
					IL_0047:
					PullSav(tacAdb, remote, text2, log);
					bytes = File.ReadAllBytes(text2);
					num = (int)((num2 * 1322496936) ^ 0x534B645B);
				}
			}
		}
		finally
		{
			TryDelete(text);
		}
	}

	public string ApplyGraphics(TacGraphicsChoice choice, Action<string> log)
	{
		TacController tacController = default;
		bool ownPages = default;
		Action<string> log2 = default;
		TacGraphicsChoice choice2 = default;
		while (true)
		{
			int num = 628940936;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x54CF45FC)) % 7)
				{
				case 6u:
					tacController = this;
					num = ((int)num2 * -525823776) ^ 0x7A51F41F;
					continue;
				case 3u:
					ownPages = false;
					num = ((int)num2 * -1355746012) ^ -2124225274;
					continue;
				case 2u:
					log2 = log;
					num = (int)((num2 * 717001761) ^ 0x343A96D3);
					continue;
				case 1u:
					choice2 = choice;
					num = (int)((num2 * 2102803695) ^ 0x1BDE3314);
					continue;
				case 0u:
					choice2 = choice2.Clamped();
					num = (int)(num2 * 888086) ^ -468719775;
					continue;
				case 4u:
					break;
				default:
					return EditSave((byte[] bytes) =>
					{
						TacLog.Write(_003CModule_003E.smethod_3<string>(1427959915) + TacSaveFile.Describe(bytes));
						DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = default;
						int num5 = default;
						DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = default;
						while (true)
						{
							int num3 = 1900581792;
							while (true)
							{
								uint num4;
								switch ((num4 = (uint)(num3 ^ 0x733AB77B)) % 10)
								{
								case 9u:
									defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(114, 1);
									defaultInterpolatedStringHandler2.AppendLiteral(_003CModule_003E.smethod_6<string>(-1556463046));
									defaultInterpolatedStringHandler2.AppendFormatted(num5);
									num3 = 817056574;
									continue;
								case 5u:
									defaultInterpolatedStringHandler2.AppendLiteral(_003CModule_003E.smethod_4<string>(2004839258));
									num3 = 741392287;
									continue;
								case 4u:
									FpsLevelProbe(bytes, choice2, _003CModule_003E.smethod_6<string>(-1586630950));
									TacLog.Write(_003CModule_003E.smethod_6<string>(-511632130) + TacSaveFile.Describe(bytes));
									defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(52, 1);
									num3 = 696550419;
									continue;
								case 3u:
									defaultInterpolatedStringHandler.AppendFormatted(num5);
									defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_6<string>(-667747073));
									num3 = 114583130;
									continue;
								case 2u:
								{
									int num6;
									int num7;
									if (num5 < 6)
									{
										num6 = -1676864474;
										num7 = -1676864474;
									}
									else
									{
										num6 = -1006799697;
										num7 = -1006799697;
									}
									num3 = num6 ^ (int)(num4 * 634153185);
									continue;
								}
								case 1u:
									ownPages = TacSaveFile.OwnPages(bytes);
									num5 = TacSaveFile.Patch(bytes, choice2);
									num3 = (int)((num4 * 945540754) ^ 0x3CAB9565);
									continue;
								case 0u:
									defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_6<string>(1633337526));
									num3 = 1796465848;
									continue;
								case 8u:
									break;
								case 6u:
									throw new TacException(defaultInterpolatedStringHandler2.ToStringAndClear());
								default:
									return defaultInterpolatedStringHandler.ToStringAndClear();
								}
								break;
							}
						}
					}, _003CModule_003E.smethod_5<string>(-1088165128), log2, (TacAdb adb) =>
					{
						tacController.WriteTwinSave(adb, choice2, log2);
						while (true)
						{
							int num3 = 986910156;
							while (true)
							{
								uint num4;
								switch ((num4 = (uint)(num3 ^ 0x2A84B6E7)) % 4)
								{
								case 3u:
								{
									int num5;
									int num6;
									if (ownPages)
									{
										num5 = 1642802267;
										num6 = 1642802267;
									}
									else
									{
										num5 = 838939096;
										num6 = 838939096;
									}
									num3 = num5 ^ (int)(num4 * 935063770);
									continue;
								}
								case 2u:
									tacController.RemoveOurCaps(adb, log2);
									num3 = ((int)num4 * -1401998126) ^ -1563406174;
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
					});
				}
				break;
			}
		}
	}

	private static void FpsLevelProbe(byte[] bytes, TacGraphicsChoice choice, string which)
	{
	}

	private void WriteTwinSave(TacAdb adb, TacGraphicsChoice choice, Action<string> log)
	{
		string text = null;
		try
		{
			if (adb.IsRunning(_003CModule_003E.smethod_2<string>(-2091374732)))
			{
				goto IL_05b6;
			}
			goto IL_06ed;
			IL_05b6:
			int num = 442043703;
			goto IL_0622;
			IL_0622:
			string text6 = default;
			string text2 = default;
			byte[] bytes = default;
			string text5 = default;
			string text4 = default;
			string value = default;
			string text3 = default;
			string text7 = default;
			int num9 = default;
			(uint, long, long)? tuple2 = default;
			bool hasValue = default;
			(uint, long, long)? tuple = default;
			(uint, long, long) tuple3 = default;
			TacAdb.Result result = default;
			(uint, long, long) valueOrDefault = default;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x2A3E5FE4)) % 46)
				{
				case 45u:
				{
					string sourceFileName = text6;
					string path = text2;
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler3 = new DefaultInterpolatedStringHandler(23, 1);
					defaultInterpolatedStringHandler3.AppendLiteral(_003CModule_003E.smethod_4<string>(1240580409));
					defaultInterpolatedStringHandler3.AppendFormatted(DateTime.Now, _003CModule_003E.smethod_3<string>(-739126338));
					defaultInterpolatedStringHandler3.AppendLiteral(_003CModule_003E.smethod_6<string>(-1460357268));
					File.Copy(sourceFileName, Path.Combine(path, defaultInterpolatedStringHandler3.ToStringAndClear()), overwrite: false);
					TacEnvironment.Prune(text2, _003CModule_003E.smethod_6<string>(1768598216), 10);
					num = 1419249643;
					continue;
				}
				case 44u:
					text6 = Path.Combine(text, _003CModule_003E.smethod_4<string>(-1483479393));
					num = 1532051197;
					continue;
				case 43u:
					log(_003CModule_003E.smethod_6<string>(-1080041761));
					num = 2106311423;
					continue;
				case 42u:
					FpsLevelProbe(bytes, choice, _003CModule_003E.smethod_5<string>(1105868125));
					num = 481244182;
					continue;
				case 41u:
				{
					int num7;
					int num8;
					if (text5 != null)
					{
						num7 = -1141762715;
						num8 = -1141762715;
					}
					else
					{
						num7 = -575675801;
						num8 = -575675801;
					}
					num = num7 ^ (int)(num2 * 594241227);
					continue;
				}
				case 40u:
					text = NewWorkDir();
					num = 1066529118;
					continue;
				case 39u:
					text4 = Sha(text6);
					num = (int)((num2 * 2122314970) ^ 0x268928F3);
					continue;
				case 38u:
					text2 = Path.Combine(TacEnvironment.BackupRoot, _003CModule_003E.smethod_6<string>(-1988869670));
					num = 1941864484;
					continue;
				case 36u:
					value = text3.Substring(0, text3.LastIndexOf('/'));
					num = 524014939;
					continue;
				case 34u:
				{
					adb.PushVerified(text7, text3, Sha(text7), text6, text4);
					TacLog.Write(_003CModule_003E.smethod_5<string>(366997055) + TacSaveFile.Describe(bytes));
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler4 = new DefaultInterpolatedStringHandler(80, 1);
					defaultInterpolatedStringHandler4.AppendLiteral(_003CModule_003E.smethod_3<string>(-1002936330));
					defaultInterpolatedStringHandler4.AppendFormatted(num9);
					defaultInterpolatedStringHandler4.AppendLiteral(_003CModule_003E.smethod_3<string>(2006980125));
					log(defaultInterpolatedStringHandler4.ToStringAndClear());
					num = 324560205;
					continue;
				}
				case 33u:
					log(_003CModule_003E.smethod_5<string>(1851621957));
					num = 402624913;
					continue;
				case 32u:
					TacLog.Write(_003CModule_003E.smethod_6<string>(447475619) + TacSaveFile.Describe(bytes));
					num9 = TacSaveFile.Patch(bytes, choice);
					num = 112421558;
					continue;
				case 31u:
					log(_003CModule_003E.smethod_3<string>(1506321725));
					num = 2001540610;
					continue;
				case 30u:
				{
					int num10;
					int num11;
					if (num9 < 6)
					{
						num10 = -1805742914;
						num11 = -1805742914;
					}
					else
					{
						num10 = -1181501468;
						num11 = -1181501468;
					}
					num = num10 ^ ((int)num2 * -309222370);
					continue;
				}
				case 29u:
				{
					int num5;
					int num6;
					if (!tuple2.HasValue)
					{
						num5 = -186745707;
						num6 = -186745707;
					}
					else
					{
						num5 = -512279130;
						num6 = -512279130;
					}
					num = num5 ^ (int)(num2 * 1467879979);
					continue;
				}
				case 28u:
					break;
				case 26u:
					goto IL_02e8;
				case 23u:
				{
					int num14;
					int num15;
					if (!tuple2.HasValue)
					{
						num14 = -2025569342;
						num15 = -2025569342;
					}
					else
					{
						num14 = -1502218759;
						num15 = -1502218759;
					}
					num = num14 ^ ((int)num2 * -1315218316);
					continue;
				}
				case 22u:
				{
					int num12;
					int num13;
					if (new FileInfo(text7).Length != new FileInfo(text6).Length)
					{
						num12 = 98579631;
						num13 = 98579631;
					}
					else
					{
						num12 = 913664140;
						num13 = 913664140;
					}
					num = num12 ^ (int)(num2 * 2059745579);
					continue;
				}
				case 21u:
					hasValue = tuple.HasValue;
					num = ((int)num2 * -400006761) ^ -2046630959;
					continue;
				case 19u:
					text7 = Path.Combine(text, _003CModule_003E.smethod_5<string>(-608303459));
					num = 1862896891;
					continue;
				case 18u:
					if (!hasValue)
					{
						num = (int)(num2 * 544893882) ^ -1641188132;
						continue;
					}
					if (hasValue)
					{
						(uint, long, long) valueOrDefault2 = tuple.GetValueOrDefault();
						if (valueOrDefault2.Item1 != tuple3.Item1 || valueOrDefault2.Item2 != tuple3.Item2 || valueOrDefault2.Item3 != tuple3.Item3)
						{
							goto case 4u;
						}
					}
					goto case 36u;
				case 4u:
					num = 1447359645;
					continue;
				case 15u:
					TacLog.Write(_003CModule_003E.smethod_3<string>(1941456219));
					num = 1513134252;
					continue;
				case 14u:
					File.WriteAllBytes(text7, bytes);
					num = (int)((num2 * 1395915308) ^ 0x1C673CC0);
					continue;
				case 13u:
					bytes = File.ReadAllBytes(text6);
					TacSaveFile.Validate(bytes);
					num = 392569706;
					continue;
				case 11u:
				{
					string[] array = new string[1];
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(68, 2);
					defaultInterpolatedStringHandler2.AppendLiteral(_003CModule_003E.smethod_5<string>(-1959136463));
					defaultInterpolatedStringHandler2.AppendFormatted(value);
					defaultInterpolatedStringHandler2.AppendLiteral(_003CModule_003E.smethod_3<string>(-1558769441));
					defaultInterpolatedStringHandler2.AppendFormatted(value);
					defaultInterpolatedStringHandler2.AppendLiteral(_003CModule_003E.smethod_3<string>(1471499655));
					array[0] = defaultInterpolatedStringHandler2.ToStringAndClear();
					result = adb.Shell(array);
					num = 2020896060;
					continue;
				}
				case 10u:
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(90, 1);
					defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_6<string>(1788710152));
					defaultInterpolatedStringHandler.AppendFormatted(num9);
					defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_6<string>(181239906));
					log(defaultInterpolatedStringHandler.ToStringAndClear());
					num = 963598511;
					continue;
				}
				case 9u:
					tuple2 = PullSav(adb, text3, text6, (string _) =>
					{
					});
					num = 238897845;
					continue;
				case 8u:
				{
					int num3;
					int num4;
					if (adb.Sha256(text3).Equals(text4, StringComparison.OrdinalIgnoreCase))
					{
						num3 = -1464550847;
						num4 = -1464550847;
					}
					else
					{
						num3 = -1275867439;
						num4 = -1275867439;
					}
					num = num3 ^ (int)(num2 * 1922369260);
					continue;
				}
				case 7u:
					tuple3 = valueOrDefault;
					num = ((int)num2 * -823269572) ^ -137479481;
					continue;
				case 5u:
					goto end_IL_0622;
				case 3u:
					valueOrDefault = tuple2.GetValueOrDefault();
					num = (int)((num2 * 1541359950) ^ 0x6D9E9BC7);
					continue;
				case 2u:
					log(_003CModule_003E.smethod_2<string>(-1299087506));
					num = 1570546390;
					continue;
				case 1u:
					tuple = adb.Stat(text3);
					num = ((int)num2 * -2055474127) ^ 0x416A5E8E;
					continue;
				case 0u:
					Directory.CreateDirectory(text2);
					num = ((int)num2 * -826101090) ^ -730955387;
					continue;
				default:
					return;
				case 20u:
					goto IL_06ed;
				case 6u:
					return;
				case 12u:
					return;
				case 16u:
					return;
				case 17u:
					return;
				case 24u:
					return;
				case 25u:
					return;
				case 27u:
					return;
				case 35u:
					log(_003CModule_003E.smethod_6<string>(1898830922));
					return;
				case 37u:
					return;
				}
				text3 = text5.Substring(0, text5.LastIndexOf('/')) + _003CModule_003E.smethod_5<string>(-1547378511);
				int num16;
				if (adb.Exists(text3))
				{
					num = 509691600;
					num16 = 509691600;
				}
				else
				{
					num = 1170117319;
					num16 = 1170117319;
				}
				continue;
				IL_02e8:
				int num17;
				if (result.Output.Contains(_003CModule_003E.smethod_2<string>(888942722), StringComparison.Ordinal))
				{
					num = 1549666574;
					num17 = 1549666574;
				}
				else
				{
					num = 908349852;
					num17 = 908349852;
				}
				continue;
				end_IL_0622:
				break;
			}
			goto IL_05b6;
			IL_06ed:
			text5 = FindSav(adb);
			num = 2096102405;
			goto IL_0622;
		}
		catch (Exception ex) when ((ex is TacException || ex is IOException) ? true : false)
		{
			while (true)
			{
				int num18 = 152753567;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num18 ^ 0x2A3E5FE4)) % 3)
					{
					case 2u:
						goto IL_076d;
					default:
						return;
					case 0u:
						break;
					case 1u:
						return;
					}
					break;
					IL_076d:
					log(_003CModule_003E.smethod_6<string>(412279731) + ex.Message);
					num18 = 623578584;
				}
			}
		}
		finally
		{
			if (text != null)
			{
				while (true)
				{
					IL_07ec:
					int num19 = 405145649;
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)(num19 ^ 0x2A3E5FE4)) % 3)
						{
						case 2u:
							goto IL_07ba;
						default:
							goto end_IL_07ce;
						case 0u:
							break;
						case 1u:
							goto end_IL_07ce;
						}
						goto IL_07ec;
						IL_07ba:
						TryDelete(text);
						num19 = ((int)num2 * -1150247725) ^ 0x3F4A3A1A;
						continue;
						end_IL_07ce:
						break;
					}
					break;
				}
			}
		}
	}

	private void RemoveOurCaps(TacAdb adb, Action<string> log)
	{
		string text = null;
		try
		{
			if (adb.IsRunning(_003CModule_003E.smethod_6<string>(-410745807)))
			{
				goto IL_05f1;
			}
			goto IL_07f9;
			IL_05f1:
			int num = 703362659;
			goto IL_071a;
			IL_071a:
			byte[] bytes2 = default;
			string text3 = default;
			byte[] bytes = default;
			string item2 = default;
			string text10 = default;
			string text9 = default;
			string text6 = default;
			string text8 = default;
			string text11 = default;
			(uint, long, long)? tuple3 = default;
			(uint, long, long)? tuple = default;
			(uint, long, long) tuple2 = default;
			string text4 = default;
			string text5 = default;
			string text2 = default;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = default;
			TacAdb.Result result = default;
			int item = default;
			bool hasValue = default;
			string text7 = default;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x6FA245B9)) % 51)
				{
				case 50u:
					PubgUserCustom.Validate(bytes2);
					num = ((int)num2 * -375355492) ^ 0x626DC8FB;
					continue;
				case 49u:
					adb.Shell(_003CModule_003E.smethod_3<string>(-418592953), _003CModule_003E.smethod_3<string>(148017945), text3);
					num = 1005086256;
					continue;
				case 48u:
					bytes = Encoding.ASCII.GetBytes(item2);
					num = 1566407540;
					continue;
				case 47u:
					File.WriteAllBytes(text10, bytes);
					num = ((int)num2 * -1198341139) ^ -1251861113;
					continue;
				case 46u:
					File.WriteAllText(text9, text6, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
					num = ((int)num2 * -1642006819) ^ 0x716D7ECE;
					continue;
				case 45u:
				{
					int num3;
					int num4;
					if (text6 != null)
					{
						num3 = -1468493889;
						num4 = -1468493889;
					}
					else
					{
						num3 = -643957844;
						num4 = -643957844;
					}
					num = num3 ^ ((int)num2 * -750393112);
					continue;
				}
				case 44u:
					text8 = text11.Substring(0, text11.LastIndexOf('/'));
					text = NewWorkDir();
					num = 1550912583;
					continue;
				case 43u:
				{
					(uint, long, long) valueOrDefault2 = tuple3.GetValueOrDefault();
					tuple = adb.Stat(text11);
					tuple2 = valueOrDefault2;
					num = ((int)num2 * -922311826) ^ 0x4DCFD144;
					continue;
				}
				case 42u:
					num = (int)((num2 * 183968987) ^ 0x42C37C94);
					continue;
				case 41u:
					text9 = Path.Combine(text, _003CModule_003E.smethod_2<string>(1048353016));
					num = 489026980;
					continue;
				case 40u:
					adb.PushVerified(text9, text3, Sha(text9), text4, Sha(text4));
					TacLog.Write(_003CModule_003E.smethod_2<string>(-230908394));
					num = 1617876094;
					continue;
				case 39u:
					text4 = Path.Combine(text, _003CModule_003E.smethod_5<string>(-1583723992));
					num = 1114509176;
					continue;
				case 37u:
				{
					string sourceFileName2 = text4;
					string path2 = text5;
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler4 = new DefaultInterpolatedStringHandler(11, 1);
					defaultInterpolatedStringHandler4.AppendLiteral(_003CModule_003E.smethod_5<string>(-2143039366));
					defaultInterpolatedStringHandler4.AppendFormatted(DateTime.Now, _003CModule_003E.smethod_5<string>(769820555));
					defaultInterpolatedStringHandler4.AppendLiteral(_003CModule_003E.smethod_3<string>(-1240856218));
					File.Copy(sourceFileName2, Path.Combine(path2, defaultInterpolatedStringHandler4.ToStringAndClear()), overwrite: false);
					TacEnvironment.Prune(text5, _003CModule_003E.smethod_4<string>(-1936871979), 10);
					num = 1215718322;
					continue;
				}
				case 36u:
					adb.PushVerified(text10, text11, Sha(text10), text2, Sha(text2));
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(95, 1);
					num = 958767386;
					continue;
				case 35u:
					break;
				case 33u:
					bytes2 = File.ReadAllBytes(text2);
					num = ((int)num2 * -1689419675) ^ -1066933913;
					continue;
				case 31u:
				{
					string[] array = new string[1];
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler3 = new DefaultInterpolatedStringHandler(68, 2);
					defaultInterpolatedStringHandler3.AppendLiteral(_003CModule_003E.smethod_4<string>(-349380547));
					defaultInterpolatedStringHandler3.AppendFormatted(text8);
					defaultInterpolatedStringHandler3.AppendLiteral(_003CModule_003E.smethod_4<string>(372488506));
					defaultInterpolatedStringHandler3.AppendFormatted(text8);
					defaultInterpolatedStringHandler3.AppendLiteral(_003CModule_003E.smethod_5<string>(-1493040318));
					array[0] = defaultInterpolatedStringHandler3.ToStringAndClear();
					result = adb.Shell(array);
					num = 416775896;
					continue;
				}
				case 30u:
					goto IL_0312;
				case 29u:
				{
					int num5;
					int num6;
					if (item != 0)
					{
						num5 = 963164781;
						num6 = 963164781;
					}
					else
					{
						num5 = 264654527;
						num6 = 264654527;
					}
					num = num5 ^ ((int)num2 * -387500315);
					continue;
				}
				case 28u:
					text5 = Path.Combine(TacEnvironment.BackupRoot, _003CModule_003E.smethod_4<string>(-1153567427));
					num = 85931171;
					continue;
				case 27u:
				{
					string sourceFileName = text2;
					string path = text5;
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(15, 1);
					defaultInterpolatedStringHandler2.AppendLiteral(_003CModule_003E.smethod_6<string>(-1350810580));
					defaultInterpolatedStringHandler2.AppendFormatted(DateTime.Now, _003CModule_003E.smethod_2<string>(2128513253));
					defaultInterpolatedStringHandler2.AppendLiteral(_003CModule_003E.smethod_3<string>(-1240856218));
					File.Copy(sourceFileName, Path.Combine(path, defaultInterpolatedStringHandler2.ToStringAndClear()), overwrite: false);
					num = 904686905;
					continue;
				}
				case 26u:
					Directory.CreateDirectory(text5);
					num = (int)(num2 * 1103603820) ^ -1923808468;
					continue;
				case 24u:
				{
					int num13;
					int num14;
					if (!adb.Exists(text3))
					{
						num13 = 13813288;
						num14 = 13813288;
					}
					else
					{
						num13 = 697137595;
						num14 = 697137595;
					}
					num = num13 ^ ((int)num2 * -821838314);
					continue;
				}
				case 23u:
				{
					(string Text, int Removed) tuple4 = PubgUserCustom.RemoveFrameRateCaps(Encoding.ASCII.GetString(bytes2));
					item2 = tuple4.Text;
					item = tuple4.Removed;
					num = ((int)num2 * -1825587320) ^ -193752881;
					continue;
				}
				case 22u:
				{
					int num11;
					int num12;
					if (text11 != null)
					{
						num11 = -1060132973;
						num12 = -1060132973;
					}
					else
					{
						num11 = -509420941;
						num12 = -509420941;
					}
					num = num11 ^ ((int)num2 * -630803678);
					continue;
				}
				case 20u:
					hasValue = tuple.HasValue;
					num = (int)(num2 * 1754322934) ^ -1775832915;
					continue;
				case 19u:
					text10 = Path.Combine(text, _003CModule_003E.smethod_4<string>(1324132998));
					num = 248041313;
					continue;
				case 18u:
				{
					text6 = PubgEngineIni.RemoveCaps(text7);
					int num9;
					int num10;
					if (!(text6 != text7))
					{
						num9 = 1821439509;
						num10 = 1821439509;
					}
					else
					{
						num9 = 2027185206;
						num10 = 2027185206;
					}
					num = num9 ^ ((int)num2 * -1662188985);
					continue;
				}
				case 17u:
				{
					int num7;
					int num8;
					if (adb.Exists(text3))
					{
						num7 = -869744816;
						num8 = -869744816;
					}
					else
					{
						num7 = -717463622;
						num8 = -717463622;
					}
					num = num7 ^ (int)(num2 * 1888880204);
					continue;
				}
				case 16u:
					tuple3 = PullSav(adb, text11, text2, (string _) =>
					{
					});
					num = 217658372;
					continue;
				case 15u:
					log(_003CModule_003E.smethod_6<string>(-265755792));
					num = 1627537816;
					continue;
				case 14u:
					if (!hasValue)
					{
						num = ((int)num2 * -47375369) ^ -630861068;
						continue;
					}
					if (hasValue)
					{
						(uint, long, long) valueOrDefault = tuple.GetValueOrDefault();
						if (valueOrDefault.Item1 != tuple2.Item1 || valueOrDefault.Item2 != tuple2.Item2 || valueOrDefault.Item3 != tuple2.Item3)
						{
							goto case 10u;
						}
					}
					goto case 31u;
				case 10u:
					num = 775601965;
					continue;
				case 13u:
					goto end_IL_071a;
				case 12u:
					text3 = text8 + _003CModule_003E.smethod_3<string>(-522416275);
					num = 1083403858;
					continue;
				case 11u:
					PubgUserCustom.Validate(bytes);
					num = (int)((num2 * 1083298284) ^ 0x2C61819D);
					continue;
				case 8u:
					text7 = File.ReadAllText(text4);
					num = ((int)num2 * -1778338034) ^ -728806642;
					continue;
				case 6u:
					PullSav(adb, text3, text4, (string _) =>
					{
					});
					num = 157249450;
					continue;
				case 5u:
					TacLog.Write(_003CModule_003E.smethod_4<string>(-1900624957));
					num = 714230887;
					continue;
				case 4u:
					defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_5<string>(2003646605));
					TacLog.Write(defaultInterpolatedStringHandler.ToStringAndClear() + PubgUserCustom.Describe(item2));
					num = 823079275;
					continue;
				case 3u:
					log(_003CModule_003E.smethod_3<string>(-1664998629));
					num = 1483929654;
					continue;
				case 2u:
					text2 = Path.Combine(text, _003CModule_003E.smethod_6<string>(-2014009590));
					num = 823184307;
					continue;
				case 0u:
					defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_5<string>(885015857));
					defaultInterpolatedStringHandler.AppendFormatted(item);
					num = 1624406211;
					continue;
				default:
					return;
				case 25u:
					goto IL_07f9;
				case 1u:
					return;
				case 7u:
					return;
				case 9u:
					return;
				case 21u:
					return;
				case 32u:
					return;
				case 38u:
					throw new TacException(_003CModule_003E.smethod_3<string>(1222801980));
				case 34u:
					return;
				}
				int num15;
				if (!result.Output.Contains(_003CModule_003E.smethod_5<string>(557782720), StringComparison.Ordinal))
				{
					num = 1690945520;
					num15 = 1690945520;
				}
				else
				{
					num = 1837517807;
					num15 = 1837517807;
				}
				continue;
				IL_0312:
				TacEnvironment.Prune(text5, _003CModule_003E.smethod_4<string>(-362275717), 10);
				int num16;
				if (tuple3.HasValue)
				{
					num = 809593753;
					num16 = 809593753;
				}
				else
				{
					num = 1837517807;
					num16 = 1837517807;
				}
				continue;
				end_IL_071a:
				break;
			}
			goto IL_05f1;
			IL_07f9:
			text11 = FindUserCustom(adb);
			num = 766993852;
			goto IL_071a;
		}
		catch (Exception ex) when ((ex is TacException || ex is IOException) ? true : false)
		{
			log(_003CModule_003E.smethod_5<string>(-1452347630) + ex.Message);
		}
		finally
		{
			if (text != null)
			{
				while (true)
				{
					IL_08bd:
					int num17 = 932233331;
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)(num17 ^ 0x6FA245B9)) % 3)
						{
						case 2u:
							goto IL_088b;
						default:
							goto end_IL_089f;
						case 0u:
							break;
						case 1u:
							goto end_IL_089f;
						}
						goto IL_08bd;
						IL_088b:
						TryDelete(text);
						num17 = ((int)num2 * -15969835) ^ -7624337;
						continue;
						end_IL_089f:
						break;
					}
					break;
				}
			}
		}
	}

	private static string? FindUserCustom(TacAdb adb)
	{
		string[] array = new string[2]
		{
			_003CModule_003E.smethod_5<string>(-1725122555),
			_003CModule_003E.smethod_5<string>(-1725122555).Replace(_003CModule_003E.smethod_2<string>(-835520629), _003CModule_003E.smethod_4<string>(599192558))
		};
		string text = default;
		int num3 = default;
		string text2 = default;
		while (true)
		{
			int num = 2020071147;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x798136B6)) % 14)
				{
				case 13u:
				{
					text = array[num3];
					int num5;
					if (adb.Exists(text))
					{
						num = 1935909965;
						num5 = 1935909965;
					}
					else
					{
						num = 817176880;
						num5 = 817176880;
					}
					continue;
				}
				case 12u:
					num3++;
					num = 712920518;
					continue;
				case 11u:
					text2 = array[num3].Trim();
					num = 326045658;
					continue;
				case 10u:
				{
					int num7;
					if (num3 < array.Length)
					{
						num = 1726180477;
						num7 = 1726180477;
					}
					else
					{
						num = 872417444;
						num7 = 872417444;
					}
					continue;
				}
				case 8u:
				{
					int num8;
					if (!text2.EndsWith(_003CModule_003E.smethod_6<string>(226491762), StringComparison.OrdinalIgnoreCase))
					{
						num = 816028258;
						num8 = 816028258;
					}
					else
					{
						num = 579928376;
						num8 = 579928376;
					}
					continue;
				}
				case 6u:
					array = adb.Shell(_003CModule_003E.smethod_3<string>(-157700262), _003CModule_003E.smethod_2<string>(1753764787), _003CModule_003E.smethod_6<string>(-1918477894), _003CModule_003E.smethod_3<string>(-243791105)).Output.Split('\n');
					num3 = 0;
					num = 712920518;
					continue;
				case 4u:
					num3++;
					num = 1868785210;
					continue;
				case 2u:
				{
					int num6;
					if (text2.Contains(_003CModule_003E.smethod_3<string>(-941878407), StringComparison.OrdinalIgnoreCase))
					{
						num = 1913151253;
						num6 = 1913151253;
					}
					else
					{
						num = 816028258;
						num6 = 816028258;
					}
					continue;
				}
				case 1u:
					num3 = 0;
					num = (int)((num2 * 1759506912) ^ 0x535DB85A);
					continue;
				case 0u:
				{
					int num4;
					if (num3 >= array.Length)
					{
						num = 1814575491;
						num4 = 1814575491;
					}
					else
					{
						num = 1508638321;
						num4 = 1508638321;
					}
					continue;
				}
				case 5u:
					break;
				default:
					return null;
				case 7u:
					return text2;
				case 9u:
					return text;
				}
				break;
			}
		}
	}

	public string ApplySensitivity(Func<string, float, float> map, Action<string> log)
	{
		return EditSave((byte[] bytes) =>
		{
			int value = TacSaveFile.PatchSensitivity(bytes, map);
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = default;
			while (true)
			{
				int num = -1302583084;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -2041441250)) % 5)
					{
					case 3u:
						defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(61, 1);
						num = (int)(num2 * 902759710) ^ -537799615;
						continue;
					case 2u:
						defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_6<string>(-501576162));
						num = -1356065528;
						continue;
					case 1u:
						defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_2<string>(-396332537));
						defaultInterpolatedStringHandler.AppendFormatted(value);
						num = -1026371638;
						continue;
					case 4u:
						break;
					default:
						return defaultInterpolatedStringHandler.ToStringAndClear();
					}
					break;
				}
			}
		}, _003CModule_003E.smethod_6<string>(-300951680), log);
	}

	public Dictionary<string, float> ReadSensitivity(Action<string> log)
	{
		TacAdb tacAdb = new TacAdb(Env);
		string remote = default;
		string text = default;
		string text2 = default;
		while (true)
		{
			int num = 1923427902;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x15DC15C4)) % 5)
				{
				case 4u:
					PullSav(tacAdb, remote, text, log);
					num = ((int)num2 * -467637102) ^ 0x3FB3F610;
					continue;
				case 3u:
				{
					tacAdb.ConnectVerified(log);
					string? text3 = FindSav(tacAdb);
					if (text3 != null)
					{
						remote = text3;
						num = 1410369420;
						continue;
					}
					throw new TacException(_003CModule_003E.smethod_3<string>(-1290922058));
				}
				case 2u:
					text2 = NewWorkDir();
					text = Path.Combine(text2, _003CModule_003E.smethod_6<string>(-336147568));
					num = 1034582658;
					continue;
				case 0u:
					break;
				default:
				{
					byte[] bytes = File.ReadAllBytes(text);
					TacSaveFile.Validate(bytes);
					TryDelete(text2);
					return TacSaveFile.ReadSensitivity(bytes);
				}
				}
				break;
			}
		}
	}

	private string EditSave(Func<byte[], string> patch, string what, Action<string> log, Action<TacAdb>? alsoWhileClosed = null)
	{
		string text3 = default;
		string text4 = default;
		(uint, long, long)? tuple = default;
		TacAdb adb = default;
		string text5 = default;
		string text2 = default;
		string expectedSha = default;
		string text = default;
		string obj = default;
		bool hasValue = default;
		(uint, long, long)? tuple2 = default;
		string result = default;
		bool flag = default;
		long mark = default;
		byte[] array2 = default;
		TacAdb.Result result2 = default;
		(uint, long, long) tuple3 = default;
		bool flag2 = default;
		while (true)
		{
			int num = 1159304118;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x286B7EC1)) % 55)
				{
				case 54u:
					text3 = Path.Combine(text4, _003CModule_003E.smethod_4<string>(-1806013823));
					tuple = PullSav(adb, text5, text2, log);
					num = 2104412501;
					continue;
				case 52u:
					adb.Sync();
					num = 308760430;
					continue;
				case 51u:
				{
					string? text6 = FindSav(adb);
					if (text6 != null)
					{
						text5 = text6;
						num = 1993608877;
						continue;
					}
					throw new TacException(_003CModule_003E.smethod_4<string>(-1156638814));
				}
				case 50u:
				{
					int num5;
					if (tuple.HasValue)
					{
						num = 2100904756;
						num5 = 2100904756;
					}
					else
					{
						num = 1631659789;
						num5 = 1631659789;
					}
					continue;
				}
				case 49u:
				{
					adb.ForceStop(_003CModule_003E.smethod_3<string>(2129524563));
					int num22;
					if (WaitUntil(() => !adb.IsRunning(_003CModule_003E.smethod_6<string>(-410745807)), 15000))
					{
						num = 1436350844;
						num22 = 1436350844;
					}
					else
					{
						num = 1230025066;
						num22 = 1230025066;
					}
					continue;
				}
				case 48u:
				{
					adb.PushVerified(text3, text5, expectedSha, text2, text);
					log(obj);
					int num15;
					if (!tuple.HasValue)
					{
						num = 1265553034;
						num15 = 1265553034;
					}
					else
					{
						num = 1724409787;
						num15 = 1724409787;
					}
					continue;
				}
				case 47u:
					hasValue = tuple2.HasValue;
					num = (int)(num2 * 1222381416) ^ -1398789626;
					continue;
				case 46u:
				{
					int num11;
					int num12;
					if (SideApps.Any(adb.IsRunning))
					{
						num11 = 1960247253;
						num12 = 1960247253;
					}
					else
					{
						num11 = 1854571293;
						num12 = 1854571293;
					}
					num = num11 ^ ((int)num2 * -1577246332);
					continue;
				}
				case 45u:
				{
					int num6;
					int num7;
					if (!tuple.HasValue)
					{
						num6 = 856222984;
						num7 = 856222984;
					}
					else
					{
						num6 = 1896482232;
						num7 = 1896482232;
					}
					num = num6 ^ ((int)num2 * -1969718950);
					continue;
				}
				case 43u:
					expectedSha = Sha(text3);
					result = BackupSave(text2);
					num = 1132590350;
					continue;
				case 42u:
					log(_003CModule_003E.smethod_2<string>(-1518681552) + what + _003CModule_003E.smethod_4<string>(-1703415531));
					flag = adb.IsRunning(_003CModule_003E.smethod_6<string>(-410745807));
					num = 917487163;
					continue;
				case 41u:
					mark = LogLength();
					LaunchPackage(_003CModule_003E.smethod_5<string>(1217683950), log);
					num = 1884646562;
					continue;
				case 40u:
					Thread.Sleep(2500);
					num = 1279945345;
					continue;
				case 38u:
				{
					int num23;
					int num24;
					if (!Env.IsVmRunning())
					{
						num23 = 1785952592;
						num24 = 1785952592;
					}
					else
					{
						num23 = 1707128804;
						num24 = 1707128804;
					}
					num = num23 ^ ((int)num2 * -1654854782);
					continue;
				}
				case 37u:
					Thread.Sleep(2500);
					num = ((int)num2 * -402313347) ^ -106011586;
					continue;
				case 36u:
					log(_003CModule_003E.smethod_2<string>(1070603864));
					LaunchPackage(_003CModule_003E.smethod_3<string>(-1615921426));
					num = 1036080326;
					continue;
				case 35u:
					log(_003CModule_003E.smethod_2<string>(-1729763850));
					num = 1476423512;
					continue;
				case 34u:
					array2 = File.ReadAllBytes(text2);
					TacSaveFile.Validate(array2);
					obj = patch(array2);
					num = 830594308;
					continue;
				case 33u:
				{
					string value = text5.Substring(0, text5.LastIndexOf('/'));
					TacAdb tacAdb = adb;
					string[] array = new string[1];
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(68, 2);
					defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_6<string>(294904026));
					defaultInterpolatedStringHandler.AppendFormatted(value);
					defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_6<string>(-1046330507));
					defaultInterpolatedStringHandler.AppendFormatted(value);
					defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_3<string>(1471499655));
					array[0] = defaultInterpolatedStringHandler.ToStringAndClear();
					result2 = tacAdb.Shell(array);
					num = 673577564;
					continue;
				}
				case 32u:
					CloseSideApps(adb, log);
					num = ((int)num2 * -616971801) ^ -719131021;
					continue;
				case 31u:
					num = 1310131127;
					continue;
				case 30u:
				{
					int num9;
					int num10;
					if (WaitUntil(() => adb.IsRunning(_003CModule_003E.smethod_4<string>(-839629777)), 45000))
					{
						num9 = -1221738913;
						num10 = -1221738913;
					}
					else
					{
						num9 = -1699389699;
						num10 = -1699389699;
					}
					num = num9 ^ (int)(num2 * 1016615963);
					continue;
				}
				case 28u:
					adb.ConnectVerified(log);
					num = (int)(num2 * 1437940031) ^ -97631914;
					continue;
				case 26u:
					if (!hasValue)
					{
						num = (int)((num2 * 1585906708) ^ 0x65DE09E1);
						continue;
					}
					if (hasValue)
					{
						(uint, long, long) valueOrDefault2 = tuple2.GetValueOrDefault();
						if (valueOrDefault2.Item1 != tuple3.Item1 || valueOrDefault2.Item2 != tuple3.Item2 || valueOrDefault2.Item3 != tuple3.Item3)
						{
							goto case 31u;
						}
					}
					goto case 33u;
				case 25u:
					alsoWhileClosed(adb);
					num = ((int)num2 * -9449535) ^ -1318389581;
					continue;
				case 24u:
				{
					File.WriteAllBytes(text3, array2);
					int num25;
					int num26;
					if (new FileInfo(text3).Length != new FileInfo(text2).Length)
					{
						num25 = 1095734153;
						num26 = 1095734153;
					}
					else
					{
						num25 = 771692427;
						num26 = 771692427;
					}
					num = num25 ^ (int)(num2 * 659309630);
					continue;
				}
				case 23u:
				{
					int num20;
					int num21;
					if (flag)
					{
						num20 = 583969774;
						num21 = 583969774;
					}
					else
					{
						num20 = 1107403144;
						num21 = 1107403144;
					}
					num = num20 ^ ((int)num2 * -525043855);
					continue;
				}
				case 21u:
					log(_003CModule_003E.smethod_3<string>(-1600891952));
					num = 1109681870;
					continue;
				case 20u:
					LaunchPackage(_003CModule_003E.smethod_4<string>(-839629777));
					num = 1528817518;
					continue;
				case 19u:
				{
					int num18;
					int num19;
					if (!adb.Sha256(text5).Equals(text, StringComparison.OrdinalIgnoreCase))
					{
						num18 = 1098700241;
						num19 = 1098700241;
					}
					else
					{
						num18 = 1292798254;
						num19 = 1292798254;
					}
					num = num18 ^ (int)(num2 * 1792575300);
					continue;
				}
				case 18u:
				{
					(uint, long, long) valueOrDefault = tuple.GetValueOrDefault();
					tuple2 = adb.Stat(text5);
					tuple3 = valueOrDefault;
					num = ((int)num2 * -1083861608) ^ -449938010;
					continue;
				}
				case 17u:
					text2 = Path.Combine(text4, _003CModule_003E.smethod_2<string>(-439862755));
					num = 1712304235;
					continue;
				case 16u:
				{
					int num16;
					int num17;
					if (!adb.Sha256(text5).Equals(text, StringComparison.OrdinalIgnoreCase))
					{
						num16 = -1997678580;
						num17 = -1997678580;
					}
					else
					{
						num16 = -600461830;
						num17 = -600461830;
					}
					num = num16 ^ (int)(num2 * 1161457578);
					continue;
				}
				case 15u:
					text4 = NewWorkDir();
					num = ((int)num2 * -623581763) ^ 0x3B796A46;
					continue;
				case 14u:
					flag2 = false;
					num = (int)((num2 * 300166310) ^ 0x1D00562E);
					continue;
				case 13u:
				{
					int num13;
					int num14;
					if (alsoWhileClosed == null)
					{
						num13 = 1155236061;
						num14 = 1155236061;
					}
					else
					{
						num13 = 811367983;
						num14 = 811367983;
					}
					num = num13 ^ ((int)num2 * -324107654);
					continue;
				}
				case 12u:
				{
					int num8;
					if (result2.Output.Contains(_003CModule_003E.smethod_2<string>(888942722), StringComparison.Ordinal))
					{
						num = 1631659789;
						num8 = 1631659789;
					}
					else
					{
						num = 880297188;
						num8 = 880297188;
					}
					continue;
				}
				case 11u:
					adb = new TacAdb(Env);
					num = 384412904;
					continue;
				case 10u:
					TryDelete(text4);
					num = 483477529;
					continue;
				case 9u:
					flag2 = true;
					adb = WaitForAdb(log, 180000);
					num = (int)((num2 * 823272671) ^ 0x19F73BE4);
					continue;
				case 8u:
					log(_003CModule_003E.smethod_2<string>(-481265036));
					num = 1265553034;
					continue;
				case 7u:
				{
					log(_003CModule_003E.smethod_2<string>(-450502440));
					int num4;
					if (!WaitForLog(IsPubgStartLine, mark, 120000))
					{
						num = 1149397266;
						num4 = 1149397266;
					}
					else
					{
						num = 1092433099;
						num4 = 1092433099;
					}
					continue;
				}
				case 6u:
					num = (int)((num2 * 26020157) ^ 0x2F345645);
					continue;
				case 5u:
					log(_003CModule_003E.smethod_6<string>(2075057801));
					num = 1439968686;
					continue;
				case 3u:
				{
					int num3;
					if (flag | flag2)
					{
						num = 475681210;
						num3 = 475681210;
					}
					else
					{
						num = 1476423512;
						num3 = 1476423512;
					}
					continue;
				}
				case 1u:
					text = Sha(text2);
					num = (int)(num2 * 813002997) ^ -235454591;
					continue;
				case 53u:
					break;
				case 0u:
					throw new TacException(_003CModule_003E.smethod_5<string>(-1148902218));
				case 2u:
					throw new TacException(_003CModule_003E.smethod_4<string>(1970436620));
				case 4u:
					throw new TacException(_003CModule_003E.smethod_4<string>(1212320545));
				case 22u:
					throw new TacException(_003CModule_003E.smethod_2<string>(-1975864618));
				case 27u:
					throw new TacException(_003CModule_003E.smethod_3<string>(-837066448));
				case 29u:
					throw new TacException(_003CModule_003E.smethod_4<string>(1031085435));
				case 39u:
					throw new TacException(_003CModule_003E.smethod_5<string>(-503250377));
				default:
					return result;
				}
				break;
			}
		}
	}

	public TacRuntimeState ReadRuntime()
	{
		TacRuntimeState tacRuntimeState = new TacRuntimeState
		{
			SurfaceMode = TacSurfaceMode.Unknown
		};
		long num21 = default;
		long num3 = default;
		Match match3 = default;
		string current = default;
		Match match2 = default;
		Match match = default;
		TacAdb.Result result = default;
		Match match4 = default;
		while (true)
		{
			int num = 2100251920;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x1DD22676)) % 4)
				{
				case 2u:
					num21 = LogLength();
					num = ((int)num2 * -1494090344) ^ 0x3ABF5DB3;
					continue;
				case 1u:
					num3 = Math.Max(0L, num21 - 3000000L);
					num = (int)(num2 * 407710341) ^ -593951444;
					continue;
				case 0u:
					break;
				default:
				{
					IEnumerator<string> enumerator = ReadLogLines(num3, num3 > 0L).GetEnumerator();
					try
					{
						while (true)
						{
							IL_0433:
							int num4;
							int num5;
							if (enumerator.MoveNext())
							{
								num4 = 184665787;
								num5 = 184665787;
							}
							else
							{
								num4 = 1520436448;
								num5 = 1520436448;
							}
							while (true)
							{
								switch ((num2 = (uint)(num4 ^ 0x1DD22676)) % 22)
								{
								case 21u:
									match3 = Regex.Match(current, _003CModule_003E.smethod_2<string>(1162891652));
									num4 = 1008414558;
									continue;
								case 20u:
								{
									int num8;
									int num9;
									if (!match2.Success)
									{
										num8 = -1299962798;
										num9 = -1299962798;
									}
									else
									{
										num8 = -1736441401;
										num9 = -1736441401;
									}
									num4 = num8 ^ (int)(num2 * 2102626902);
									continue;
								}
								case 19u:
									tacRuntimeState.PubgDpi = 0;
									tacRuntimeState.PubgHeight = 0;
									tacRuntimeState.PubgWidth = 0;
									num4 = ((int)num2 * -660663128) ^ 0xEAD06F5;
									continue;
								case 17u:
									num4 = ((int)num2 * -1887816523) ^ 0x7E38023D;
									continue;
								case 15u:
								{
									current = enumerator.Current;
									int num16;
									if (!current.Contains(_003CModule_003E.smethod_4<string>(465263015), StringComparison.Ordinal))
									{
										num4 = 1013203178;
										num16 = 1013203178;
									}
									else
									{
										num4 = 2041990416;
										num16 = 2041990416;
									}
									continue;
								}
								case 14u:
								{
									int num14;
									if (current.Contains(_003CModule_003E.smethod_2<string>(1165019589), StringComparison.Ordinal))
									{
										num4 = 661613706;
										num14 = 661613706;
									}
									else
									{
										num4 = 1206095194;
										num14 = 1206095194;
									}
									continue;
								}
								case 13u:
									tacRuntimeState.PubgHeight = int.Parse(match.Groups[2].Value);
									tacRuntimeState.PubgDpi = int.Parse(match.Groups[3].Value);
									num4 = (int)((num2 * 1809119746) ^ 0x6780FCB8);
									continue;
								case 12u:
									match = Regex.Match(current, _003CModule_003E.smethod_4<string>(1474036857));
									num4 = 1036516610;
									continue;
								case 11u:
									num4 = (int)(num2 * 1710720404) ^ -1723435674;
									continue;
								case 10u:
								{
									int num10;
									if (current.Contains(_003CModule_003E.smethod_3<string>(-943509932), StringComparison.Ordinal))
									{
										num4 = 755019887;
										num10 = 755019887;
									}
									else
									{
										num4 = 1163145362;
										num10 = 1163145362;
									}
									continue;
								}
								case 9u:
								{
									int num15;
									if (current.Contains(_003CModule_003E.smethod_6<string>(1577534824), StringComparison.Ordinal))
									{
										num4 = 650044775;
										num15 = 650044775;
									}
									else
									{
										num4 = 1163145362;
										num15 = 1163145362;
									}
									continue;
								}
								case 8u:
									match2 = Regex.Match(current, _003CModule_003E.smethod_6<string>(236300291), RegexOptions.IgnoreCase);
									num4 = 1402197268;
									continue;
								case 7u:
									num4 = 184665787;
									continue;
								case 6u:
								{
									int num12;
									int num13;
									if (!match3.Success)
									{
										num12 = -259372142;
										num13 = -259372142;
									}
									else
									{
										num12 = -991809435;
										num13 = -991809435;
									}
									num4 = num12 ^ ((int)num2 * -610358107);
									continue;
								}
								case 5u:
									tacRuntimeState.PubgFrameMode = ((int.Parse(match3.Groups[1].Value) >= 1) ? 1 : 0);
									num4 = ((int)num2 * -302953980) ^ 0xD017379;
									continue;
								case 4u:
								{
									int num11;
									if (current.Contains(_003CModule_003E.smethod_6<string>(-1908669365), StringComparison.Ordinal))
									{
										num4 = 1559262878;
										num11 = 1559262878;
									}
									else
									{
										num4 = 1206095194;
										num11 = 1206095194;
									}
									continue;
								}
								case 3u:
									tacRuntimeState.PubgWidth = int.Parse(match.Groups[1].Value);
									num4 = ((int)num2 * -1562742547) ^ 0x20E22222;
									continue;
								case 2u:
									tacRuntimeState.PubgFrameMode = -1;
									num4 = 1339692375;
									continue;
								case 1u:
									tacRuntimeState.LastRenderer = match2.Groups[1].Value;
									num4 = ((int)num2 * -1277486363) ^ -1584420721;
									continue;
								case 0u:
								{
									int num6;
									int num7;
									if (match.Success)
									{
										num6 = 707911511;
										num7 = 707911511;
									}
									else
									{
										num6 = 895741666;
										num7 = 895741666;
									}
									num4 = num6 ^ ((int)num2 * -142921018);
									continue;
								}
								default:
									goto end_IL_03b9;
								case 18u:
									break;
								case 16u:
									goto end_IL_03b9;
								}
								goto IL_0433;
								continue;
								end_IL_03b9:
								break;
							}
							break;
						}
					}
					finally
					{
						if (enumerator != null)
						{
							while (true)
							{
								IL_0479:
								int num17 = 1928331619;
								while (true)
								{
									switch ((num2 = (uint)(num17 ^ 0x1DD22676)) % 3)
									{
									case 1u:
										goto IL_0447;
									default:
										goto end_IL_045b;
									case 2u:
										break;
									case 0u:
										goto end_IL_045b;
									}
									goto IL_0479;
									IL_0447:
									enumerator.Dispose();
									num17 = (int)(num2 * 1681386223) ^ -1174951543;
									continue;
									end_IL_045b:
									break;
								}
								break;
							}
						}
					}
					if (Env.IsVmRunning())
					{
						try
						{
							TacAdb tacAdb = new TacAdb(Env);
							tacAdb.ConnectVerified((string _) =>
							{
							});
							if (tacAdb.IsRunning(_003CModule_003E.smethod_5<string>(1217683950)))
							{
								while (true)
								{
									IL_05e4:
									int num18 = 875834897;
									while (true)
									{
										switch ((num2 = (uint)(num18 ^ 0x1DD22676)) % 7)
										{
										case 6u:
											result = tacAdb.Shell(_003CModule_003E.smethod_6<string>(-1907352966), _003CModule_003E.smethod_4<string>(788414826));
											num18 = 1029293241;
											continue;
										case 5u:
										{
											int num19;
											int num20;
											if (match4.Success)
											{
												num19 = 253587700;
												num20 = 253587700;
											}
											else
											{
												num19 = 818962531;
												num20 = 818962531;
											}
											num18 = num19 ^ ((int)num2 * -1502746719);
											continue;
										}
										case 4u:
											tacRuntimeState.SurfaceWidth = int.Parse(match4.Groups[1].Value);
											num18 = ((int)num2 * -1442482144) ^ 0x6CE48D40;
											continue;
										case 3u:
											tacRuntimeState.SurfaceHeight = int.Parse(match4.Groups[2].Value);
											num18 = (int)((num2 * 258092555) ^ 0x3A40F640);
											continue;
										case 0u:
											match4 = Regex.Match(result.Output, _003CModule_003E.smethod_4<string>(559874149), RegexOptions.Singleline);
											num18 = 1209458823;
											continue;
										default:
											goto end_IL_05b6;
										case 2u:
											break;
										case 1u:
											goto end_IL_05b6;
										}
										goto IL_05e4;
										continue;
										end_IL_05b6:
										break;
									}
									break;
								}
							}
						}
						catch
						{
						}
					}
					return tacRuntimeState;
				}
				}
				break;
			}
		}
	}

	public bool IsPubgRunning()
	{
		TacAdb tacAdb = new TacAdb(Env);
		tacAdb.ConnectVerified((string _) =>
		{
		});
		return tacAdb.IsRunning(_003CModule_003E.smethod_3<string>(2129524563));
	}

	private int CloseSideApps(TacAdb adb, Action<string> log)
	{
		int num = 0;
		string text = default;
		string[] sideApps = default;
		int num4 = default;
		while (true)
		{
			int num2 = 1456917498;
			while (true)
			{
				uint num3;
				switch ((num3 = (uint)(num2 ^ 0x566E05FC)) % 10)
				{
				case 9u:
					text = sideApps[num4];
					num2 = 803008197;
					continue;
				case 8u:
					adb.ForceStop(text);
					num++;
					log(_003CModule_003E.smethod_4<string>(-89500860) + ((text == _003CModule_003E.smethod_6<string>(-1254209924)) ? _003CModule_003E.smethod_3<string>(-735303243) : _003CModule_003E.smethod_4<string>(632368193)) + _003CModule_003E.smethod_5<string>(1426822384));
					num2 = 1370821210;
					continue;
				case 6u:
					sideApps = SideApps;
					num2 = (int)(num3 * 1087911279) ^ -1280891091;
					continue;
				case 5u:
					num4 = 0;
					num2 = ((int)num3 * -229389062) ^ 0x3F648713;
					continue;
				case 3u:
					num2 = ((int)num3 * -1869904369) ^ 0x73289F61;
					continue;
				case 2u:
				{
					int num7;
					if (num4 < sideApps.Length)
					{
						num2 = 545592183;
						num7 = 545592183;
					}
					else
					{
						num2 = 131043461;
						num7 = 131043461;
					}
					continue;
				}
				case 1u:
				{
					int num5;
					int num6;
					if (adb.IsRunning(text))
					{
						num5 = -1185078882;
						num6 = -1185078882;
					}
					else
					{
						num5 = -1844641384;
						num6 = -1844641384;
					}
					num2 = num5 ^ ((int)num3 * -1118234670);
					continue;
				}
				case 0u:
					num4++;
					num2 = 1851288670;
					continue;
				case 4u:
					break;
				default:
					return num;
				}
				break;
			}
		}
	}

	public TacAdb OpenAnchor(Action<string> log, int timeoutMs = 300000)
	{
		TacAdb adb = default;
		while (true)
		{
			int num = -1294466251;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -382820420)) % 20)
				{
				case 19u:
				{
					int num5;
					if (!(adb.Shell(_003CModule_003E.smethod_3<string>(589464243), _003CModule_003E.smethod_2<string>(175574146)).Output.Trim() != _003CModule_003E.smethod_4<string>(-1272749657)))
					{
						num = -897341884;
						num5 = -897341884;
					}
					else
					{
						num = -133967869;
						num5 = -133967869;
					}
					continue;
				}
				case 18u:
					log(_003CModule_003E.smethod_5<string>(-1362871724));
					num = -562952160;
					continue;
				case 17u:
					adb = new TacAdb(Env);
					num = -1510938350;
					continue;
				case 16u:
					Thread.Sleep(2000);
					num = -691958206;
					continue;
				case 15u:
					log(_003CModule_003E.smethod_5<string>(1620143604));
					num = -1211765637;
					continue;
				case 14u:
					LaunchPackage(_003CModule_003E.smethod_5<string>(2118601869));
					num = -1071612342;
					continue;
				case 13u:
				{
					int num6;
					int num7;
					if (WaitUntil(() => adb.IsRunning(_003CModule_003E.smethod_4<string>(604108329)), 20000))
					{
						num6 = -1191425948;
						num7 = -1191425948;
					}
					else
					{
						num6 = -2131833646;
						num7 = -2131833646;
					}
					num = num6 ^ (int)(num2 * 1529535773);
					continue;
				}
				case 12u:
					LaunchPackage(_003CModule_003E.smethod_3<string>(847736772));
					num = -74072623;
					continue;
				case 11u:
					log(_003CModule_003E.smethod_4<string>(-1232204245));
					num = -309199190;
					continue;
				case 10u:
					adb.ConnectVerified(log);
					num = (int)(num2 * 1773562089) ^ -1358894927;
					continue;
				case 9u:
				{
					int num9;
					if (!WaitUntil(() => adb.IsRunning(_003CModule_003E.smethod_3<string>(847736772)), 70000))
					{
						num = -51990132;
						num9 = -51990132;
					}
					else
					{
						num = -1624423512;
						num9 = -1624423512;
					}
					continue;
				}
				case 8u:
				{
					int num8;
					if (adb.IsRunning(_003CModule_003E.smethod_2<string>(1888611315)))
					{
						num = -691958206;
						num8 = -691958206;
					}
					else
					{
						num = -1303624212;
						num8 = -1303624212;
					}
					continue;
				}
				case 7u:
					adb = WaitForAdb(log, timeoutMs);
					num = ((int)num2 * -2057457198) ^ 0x5432DFEA;
					continue;
				case 6u:
					adb = WaitForAdb(log, timeoutMs);
					num = ((int)num2 * -162000168) ^ 0x155F2719;
					continue;
				case 5u:
				{
					int num3;
					int num4;
					if (!Env.IsVmRunning())
					{
						num3 = -1659177342;
						num4 = -1659177342;
					}
					else
					{
						num3 = -547161968;
						num4 = -547161968;
					}
					num = num3 ^ (int)(num2 * 1856150225);
					continue;
				}
				case 3u:
					adb.Shell(AnchorStart(adb.Shell(_003CModule_003E.smethod_2<string>(851194799), _003CModule_003E.smethod_5<string>(904216337), _003CModule_003E.smethod_2<string>(-1824966072)).Output));
					num = -1473202371;
					continue;
				case 1u:
					num = ((int)num2 * -1779812362) ^ 0xB0101AA;
					continue;
				case 2u:
					break;
				case 0u:
					throw new TacException(_003CModule_003E.smethod_5<string>(-1183316028));
				default:
					return adb;
				}
				break;
			}
		}
	}

	internal static string[] AnchorStart(string dumpsys)
	{
		string text = AppDisplay(dumpsys);
		string[] second = default;
		while (true)
		{
			int num = -1781175476;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -1192287101)) % 5)
				{
				case 4u:
					second = new string[2]
					{
						_003CModule_003E.smethod_3<string>(1358958663),
						_003CModule_003E.smethod_4<string>(41357296)
					};
					num = -1517114668;
					continue;
				case 3u:
				{
					int num3;
					int num4;
					if (text != null)
					{
						num3 = -1003860194;
						num4 = -1003860194;
					}
					else
					{
						num3 = -1948372914;
						num4 = -1948372914;
					}
					num = num3 ^ ((int)num2 * -387080773);
					continue;
				}
				case 0u:
					break;
				case 1u:
					return new string[4]
					{
						_003CModule_003E.smethod_6<string>(-2002884662),
						_003CModule_003E.smethod_2<string>(-1178165059),
						_003CModule_003E.smethod_3<string>(1293220461),
						text
					}.Concat(second).ToArray();
				default:
					return new string[2]
					{
						_003CModule_003E.smethod_3<string>(603505080),
						_003CModule_003E.smethod_3<string>(1576525910)
					}.Concat(second).ToArray();
				}
				break;
			}
		}
	}

	internal static string? AppDisplay(string dumpsys)
	{
		string text = null;
		IEnumerator enumerator = Regex.Matches(dumpsys, _003CModule_003E.smethod_4<string>(1028014048), RegexOptions.Multiline).GetEnumerator();
		try
		{
			Match match = default;
			while (true)
			{
				IL_0136:
				int num;
				int num2;
				if (enumerator.MoveNext())
				{
					num = 413201229;
					num2 = 413201229;
				}
				else
				{
					num = 1689806548;
					num2 = 1689806548;
				}
				while (true)
				{
					uint num3;
					switch ((num3 = (uint)(num ^ 0x3E752823)) % 8)
					{
					case 6u:
					{
						match = (Match)enumerator.Current;
						int num5;
						if (!(match.Groups[1].Value == _003CModule_003E.smethod_3<string>(-316615452)))
						{
							num = 470890960;
							num5 = 470890960;
						}
						else
						{
							num = 2021180602;
							num5 = 2021180602;
						}
						continue;
					}
					case 4u:
						text = match.Groups[1].Value;
						num = (int)(num3 * 1694500686) ^ -2087318078;
						continue;
					case 3u:
					{
						int num6;
						if (match.Groups[2].Value.Contains(_003CModule_003E.smethod_6<string>(-195611455), StringComparison.Ordinal))
						{
							num = 794686070;
							num6 = 794686070;
						}
						else
						{
							num = 1908725577;
							num6 = 1908725577;
						}
						continue;
					}
					case 2u:
					{
						int num4;
						if (text == null)
						{
							num = 625611975;
							num4 = 625611975;
						}
						else
						{
							num = 2021180602;
							num4 = 2021180602;
						}
						continue;
					}
					case 0u:
						num = 413201229;
						continue;
					default:
						goto end_IL_00f5;
					case 1u:
						break;
					case 5u:
						return match.Groups[1].Value;
					case 7u:
						goto end_IL_00f5;
					}
					goto IL_0136;
					continue;
					end_IL_00f5:
					break;
				}
				break;
			}
		}
		finally
		{
			if (enumerator is IDisposable disposable)
			{
				while (true)
				{
					IL_019a:
					int num7 = 694554359;
					while (true)
					{
						uint num3;
						switch ((num3 = (uint)(num7 ^ 0x3E752823)) % 3)
						{
						case 1u:
							goto IL_0167;
						default:
							goto end_IL_017c;
						case 0u:
							break;
						case 2u:
							goto end_IL_017c;
						}
						goto IL_019a;
						IL_0167:
						disposable.Dispose();
						num7 = (int)((num3 * 615137487) ^ 0x3A337635);
						continue;
						end_IL_017c:
						break;
					}
					break;
				}
			}
		}
		return text;
	}

	public bool LaunchPubgAndConfirm(TacAdb adb, Action<string> log, int timeoutMs = 180000)
	{
		long mark = default;
		while (true)
		{
			int num = 1375245338;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0xDCCF290)) % 13)
				{
				case 11u:
					if (!WaitForLog(IsPubgStartLine, mark, timeoutMs))
					{
						num = 96110792;
						continue;
					}
					goto case 3u;
				case 3u:
					Thread.Sleep(20000);
					num = 1021545705;
					continue;
				case 10u:
					log(_003CModule_003E.smethod_5<string>(1999903282));
					num = 1387426519;
					continue;
				case 8u:
					log(_003CModule_003E.smethod_4<string>(-114689337));
					num = 1070727404;
					continue;
				case 7u:
					LaunchPackage(_003CModule_003E.smethod_3<string>(2129524563), log);
					num = 1533741099;
					continue;
				case 5u:
					CloseSideApps(adb, log);
					num = 981760589;
					continue;
				case 4u:
					mark = LogLength();
					num = ((int)num2 * -1339078797) ^ -1951554592;
					continue;
				case 2u:
				{
					int num3;
					if (adb.IsRunning(_003CModule_003E.smethod_3<string>(2129524563)))
					{
						num = 159396351;
						num3 = 159396351;
					}
					else
					{
						num = 1711363140;
						num3 = 1711363140;
					}
					continue;
				}
				case 1u:
					if (!WaitUntil(() => adb.IsRunning(_003CModule_003E.smethod_3<string>(2129524563)), 30000))
					{
						num = 378456803;
						continue;
					}
					goto case 3u;
				case 9u:
					break;
				default:
					return adb.IsRunning(_003CModule_003E.smethod_5<string>(1217683950));
				case 6u:
					return false;
				case 12u:
					return false;
				}
				break;
			}
		}
	}

	private TacAdb WaitForAdb(Action<string> log, int timeoutMs)
	{
		Stopwatch stopwatch = Stopwatch.StartNew();
		string text = "";
		TacAdb.Result result = default;
		TacAdb result2 = default;
		while (true)
		{
			uint num2;
			if (stopwatch.ElapsedMilliseconds < timeoutMs)
			{
				try
				{
					TacAdb tacAdb = new TacAdb(Env);
					while (true)
					{
						IL_010a:
						int num = 1145014696;
						while (true)
						{
							switch ((num2 = (uint)(num ^ 0x1AA46AFB)) % 7)
							{
							case 6u:
							{
								int num3;
								if (!(result.Output.Trim() == _003CModule_003E.smethod_2<string>(-238263683)))
								{
									num = 209129723;
									num3 = 209129723;
								}
								else
								{
									num = 1162172818;
									num3 = 1162172818;
								}
								continue;
							}
							case 5u:
								result2 = tacAdb;
								num = ((int)num2 * -2013782437) ^ -772261375;
								continue;
							case 2u:
								tacAdb.ConnectVerified((string _) =>
								{
								});
								result = tacAdb.Shell(_003CModule_003E.smethod_5<string>(2046030926), _003CModule_003E.smethod_5<string>(672737984));
								num = 757696626;
								continue;
							case 0u:
								log(_003CModule_003E.smethod_3<string>(1338606022));
								num = 1451011464;
								continue;
							default:
								goto end_IL_00dc;
							case 4u:
								break;
							case 1u:
								goto end_IL_00dc;
							case 3u:
								goto end_IL_000c;
							}
							goto IL_010a;
							continue;
							end_IL_00dc:
							break;
						}
						break;
					}
				}
				catch (TacException ex)
				{
					text = ex.Message;
				}
				Thread.Sleep(3000);
				goto IL_0144;
			}
			int num4 = 106805777;
			goto IL_0122;
			IL_0122:
			switch ((num2 = (uint)(num4 ^ 0x1AA46AFB)) % 4)
			{
			case 1u:
				break;
			case 3u:
				goto IL_0144;
			case 2u:
				throw new TacException(_003CModule_003E.smethod_6<string>(311720051) + text);
			default:
				goto end_IL_000c;
			}
			continue;
			IL_0144:
			num4 = 1185369538;
			goto IL_0122;
			continue;
			end_IL_000c:
			break;
		}
		return result2;
	}

	private (uint Inode, long Size, long MTime)? PullSav(TacAdb adb, string remote, string local, Action<string> log)
	{
		if (adb.CanRead(remote))
		{
			goto IL_001e;
		}
		goto IL_0396;
		IL_001e:
		int num = -663692690;
		goto IL_033d;
		IL_033d:
		(uint, long, long)? tuple = default;
		string path = default;
		Ext4Inode ext4Inode = default;
		(uint, long, long) valueOrDefault = default;
		byte[] array = default;
		string path2 = default;
		int num3 = default;
		while (true)
		{
			string text;
			int num4;
			uint num2;
			switch ((num2 = (uint)(num ^ -1081683835)) % 13)
			{
			case 11u:
				break;
			case 10u:
				tuple = adb.Stat(remote);
				num = ((int)num2 * -1180930734) ^ -1160276278;
				continue;
			case 7u:
				text = remote.Replace(_003CModule_003E.smethod_3<string>(-1835548790), _003CModule_003E.smethod_6<string>(498002898), StringComparison.Ordinal);
				goto IL_005e;
			default:
			{
				DynamicVhd dynamicVhd = new DynamicVhd(path);
				try
				{
					Ext4Filesystem ext4Filesystem = new Ext4Filesystem(dynamicVhd);
					while (true)
					{
						IL_01b1:
						int num7 = -2023483852;
						while (true)
						{
							switch ((num2 = (uint)(num7 ^ -1081683835)) % 8)
							{
							case 6u:
							{
								int num10;
								int num11;
								if (ext4Inode.MTime == (uint)valueOrDefault.Item3)
								{
									num10 = 387646044;
									num11 = 387646044;
								}
								else
								{
									num10 = 886896848;
									num11 = 886896848;
								}
								num7 = num10 ^ (int)(num2 * 645821599);
								continue;
							}
							case 4u:
							{
								int num12;
								int num13;
								if (ext4Inode == null)
								{
									num12 = 2128833562;
									num13 = 2128833562;
								}
								else
								{
									num12 = 154183061;
									num13 = 154183061;
								}
								num7 = num12 ^ ((int)num2 * -1013433454);
								continue;
							}
							case 3u:
								array = ext4Filesystem.ReadFile(ext4Inode);
								num7 = (int)((num2 * 2015146504) ^ 0x5F0A9DFA);
								continue;
							case 2u:
							{
								int num14;
								int num15;
								if (ext4Inode.Size == valueOrDefault.Item2)
								{
									num14 = 1322120943;
									num15 = 1322120943;
								}
								else
								{
									num14 = 1000893062;
									num15 = 1000893062;
								}
								num7 = num14 ^ ((int)num2 * -1576301462);
								continue;
							}
							case 1u:
								ext4Inode = ext4Filesystem.TryResolve(path2);
								num7 = ((int)num2 * -1256319978) ^ -1463449649;
								continue;
							case 0u:
							{
								int num8;
								int num9;
								if (ext4Inode.Number != valueOrDefault.Item1)
								{
									num8 = -2145966966;
									num9 = -2145966966;
								}
								else
								{
									num8 = -1646050649;
									num9 = -1646050649;
								}
								num7 = num8 ^ ((int)num2 * -1094782703);
								continue;
							}
							default:
								goto end_IL_017f;
							case 5u:
								break;
							case 7u:
								goto end_IL_017f;
							}
							goto IL_01b1;
							continue;
							end_IL_017f:
							break;
						}
						break;
					}
				}
				finally
				{
					if (dynamicVhd != null)
					{
						while (true)
						{
							IL_01f3:
							int num16 = -1325065776;
							while (true)
							{
								switch ((num2 = (uint)(num16 ^ -1081683835)) % 3)
								{
								case 2u:
									goto IL_01c0;
								default:
									goto end_IL_01d5;
								case 0u:
									break;
								case 1u:
									goto end_IL_01d5;
								}
								goto IL_01f3;
								IL_01c0:
								((IDisposable)dynamicVhd).Dispose();
								num16 = (int)(num2 * 521101838) ^ -646414955;
								continue;
								end_IL_01d5:
								break;
							}
							break;
						}
					}
				}
				if (array != null)
				{
					goto IL_01ff;
				}
				goto IL_026c;
			}
			case 1u:
				adb.Sync();
				num = -362106071;
				continue;
			case 4u:
			{
				int num5;
				int num6;
				if (tuple.HasValue)
				{
					num5 = 1589322172;
					num6 = 1589322172;
				}
				else
				{
					num5 = 935389312;
					num6 = 935389312;
				}
				num = num5 ^ ((int)num2 * -1635895512);
				continue;
			}
			case 3u:
				valueOrDefault = tuple.GetValueOrDefault();
				array = null;
				num = -1013057651;
				continue;
			case 2u:
				if (!remote.StartsWith(_003CModule_003E.smethod_3<string>(-1552243341), StringComparison.Ordinal))
				{
					num = -406969953;
					continue;
				}
				text = _003CModule_003E.smethod_3<string>(-1901286992) + remote.Substring(_003CModule_003E.smethod_4<string>(538984062).Length);
				goto IL_005e;
			case 0u:
				path = Path.Combine(Env.Root, _003CModule_003E.smethod_5<string>(1856453029), _003CModule_003E.smethod_4<string>(602881326));
				num3 = 0;
				goto IL_021a;
			case 12u:
				goto IL_0396;
			case 6u:
				throw new TacException(_003CModule_003E.smethod_2<string>(148882443));
			case 8u:
				throw new TacException(_003CModule_003E.smethod_6<string>(1919190297));
			case 9u:
				{
					adb.Pull(remote, local);
					return null;
				}
				IL_021a:
				if (num3 >= 3)
				{
					num4 = -2062309135;
					goto IL_023b;
				}
				goto case 1u;
				IL_01ff:
				num4 = -3039215;
				goto IL_023b;
				IL_005e:
				path2 = text;
				num = -661289508;
				continue;
				IL_026c:
				Thread.Sleep(2000);
				num4 = -1053412949;
				goto IL_023b;
				IL_023b:
				while (true)
				{
					switch ((num2 = (uint)(num4 ^ -1081683835)) % 7)
					{
					case 6u:
						break;
					case 3u:
						num3++;
						num4 = (int)(num2 * 1800874790) ^ -1224833717;
						continue;
					case 2u:
						goto IL_021a;
					case 1u:
						File.WriteAllBytes(local, array);
						num4 = ((int)num2 * -5076795) ^ 0x4D556F4F;
						continue;
					case 5u:
						goto IL_026c;
					default:
						throw new TacException(_003CModule_003E.smethod_5<string>(-1825828430));
					case 4u:
						log(_003CModule_003E.smethod_3<string>(-1704072386));
						return valueOrDefault;
					}
					break;
				}
				goto IL_01ff;
			}
			break;
		}
		goto IL_001e;
		IL_0396:
		int num17;
		if (adb.IsRunning(_003CModule_003E.smethod_6<string>(-410745807)))
		{
			num = -1124323860;
			num17 = -1124323860;
		}
		else
		{
			num = -946425986;
			num17 = -946425986;
		}
		goto IL_033d;
	}

	private static string? FindSav(TacAdb adb)
	{
		string[] array = new string[2]
		{
			_003CModule_003E.smethod_2<string>(2006249366),
			_003CModule_003E.smethod_4<string>(720219172).Replace(_003CModule_003E.smethod_2<string>(-835520629), _003CModule_003E.smethod_3<string>(125605187))
		};
		int num3 = default;
		TacAdb.Result result = default;
		string text = default;
		string text2 = default;
		while (true)
		{
			int num = 63361793;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x66935F4F)) % 16)
				{
				case 15u:
				{
					int num7;
					if (num3 >= array.Length)
					{
						num = 612508392;
						num7 = 612508392;
					}
					else
					{
						num = 1883668909;
						num7 = 1883668909;
					}
					continue;
				}
				case 14u:
					num3 = 0;
					num = (int)(num2 * 1649232907) ^ -155496658;
					continue;
				case 13u:
					result = adb.Shell(_003CModule_003E.smethod_2<string>(-2114782039), _003CModule_003E.smethod_3<string>(1673608836), _003CModule_003E.smethod_5<string>(525904465), _003CModule_003E.smethod_2<string>(319348957));
					num = 1122067422;
					continue;
				case 12u:
					num3++;
					num = 1042535369;
					continue;
				case 11u:
					num = (int)(num2 * 923045797) ^ -432839218;
					continue;
				case 10u:
				{
					int num5;
					if (text.Contains(_003CModule_003E.smethod_5<string>(798075506), StringComparison.OrdinalIgnoreCase))
					{
						num = 1121627206;
						num5 = 1121627206;
					}
					else
					{
						num = 1865099274;
						num5 = 1865099274;
					}
					continue;
				}
				case 8u:
					num = ((int)num2 * -727514569) ^ -369989800;
					continue;
				case 6u:
				{
					int num8;
					if (num3 >= array.Length)
					{
						num = 489236642;
						num8 = 489236642;
					}
					else
					{
						num = 888182139;
						num8 = 888182139;
					}
					continue;
				}
				case 5u:
					num3++;
					num = 984107024;
					continue;
				case 4u:
				{
					text2 = array[num3];
					int num6;
					if (adb.Exists(text2))
					{
						num = 1922266076;
						num6 = 1922266076;
					}
					else
					{
						num = 1694516499;
						num6 = 1694516499;
					}
					continue;
				}
				case 2u:
				{
					text = array[num3].Trim();
					int num4;
					if (text.EndsWith(_003CModule_003E.smethod_4<string>(-651024890), StringComparison.OrdinalIgnoreCase))
					{
						num = 1305763525;
						num4 = 1305763525;
					}
					else
					{
						num = 1865099274;
						num4 = 1865099274;
					}
					continue;
				}
				case 1u:
					array = result.Output.Split('\n');
					num3 = 0;
					num = (int)(num2 * 1179830393) ^ -1375604418;
					continue;
				case 0u:
					break;
				case 3u:
					return text2;
				default:
					return null;
				case 9u:
					return text;
				}
				break;
			}
		}
	}

	private static bool IsPubgStartLine(string line)
	{
		if (line.Contains(_003CModule_003E.smethod_2<string>(973088724), StringComparison.Ordinal))
		{
			while (true)
			{
				int num = -1833241417;
				while (true)
				{
					switch ((uint)(num ^ -942282548) % 4u)
					{
					case 3u:
						break;
					case 0u:
						goto end_IL_003f;
					case 2u:
						return line.Contains(_003CModule_003E.smethod_6<string>(1266542133), StringComparison.Ordinal);
					default:
						goto end_IL_005e;
					}
					int num2;
					if (!line.Contains(_003CModule_003E.smethod_5<string>(836232639), StringComparison.Ordinal))
					{
						num = -310008719;
						num2 = -310008719;
					}
					else
					{
						num = -1749492622;
						num2 = -1749492622;
					}
					continue;
					end_IL_003f:
					break;
				}
				continue;
				end_IL_005e:
				break;
			}
		}
		return false;
	}

	private long LogLength()
	{
		try
		{
			return new FileInfo(Env.EmulatorLog).Length;
		}
		catch
		{
			return 0L;
		}
	}

	[IteratorStateMachine(typeof(_003CReadLogLines_003Ed__53))]
	private IEnumerable<string> ReadLogLines(long fromOffset, bool skipPartial)
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new _003CReadLogLines_003Ed__53(-2)
		{
			_003C_003E4__this = this,
			_003C_003E3__fromOffset = fromOffset,
			_003C_003E3__skipPartial = skipPartial
		};
	}

	private bool WaitForLog(Func<string, bool> match, long mark, int timeoutMs)
	{
		Stopwatch stopwatch = Stopwatch.StartNew();
		bool result = default;
		while (true)
		{
			if (stopwatch.ElapsedMilliseconds < timeoutMs)
			{
				try
				{
					if (ReadLogLines(mark, skipPartial: false).Any(match))
					{
						result = true;
						return result;
					}
				}
				catch
				{
				}
				Thread.Sleep(1000);
				goto IL_004e;
			}
			int num = -792395533;
			goto IL_002f;
			IL_002f:
			switch ((uint)(num ^ -1683864808) % 4u)
			{
			case 1u:
				break;
			case 2u:
				goto IL_004e;
			case 3u:
				return false;
			default:
				return result;
			}
			continue;
			IL_004e:
			num = -139802515;
			goto IL_002f;
		}
	}

	private static bool PubgInstalled(TacAdb adb)
	{
		bool result2 = default;
		try
		{
			TacAdb.Result result = adb.Shell(_003CModule_003E.smethod_3<string>(-124295421), _003CModule_003E.smethod_5<string>(961813988), _003CModule_003E.smethod_4<string>(145799972), _003CModule_003E.smethod_3<string>(2129524563));
			while (true)
			{
				IL_007b:
				int num = -637415996;
				while (true)
				{
					switch ((uint)(num ^ -1929775656) % 3u)
					{
					case 1u:
						goto IL_0043;
					default:
						goto end_IL_0060;
					case 2u:
						break;
					case 0u:
						goto end_IL_0060;
					}
					goto IL_007b;
					IL_0043:
					result2 = result.Output.Contains(_003CModule_003E.smethod_2<string>(-519382921), StringComparison.Ordinal);
					num = -1139863091;
					continue;
					end_IL_0060:
					break;
				}
				break;
			}
		}
		catch (TacException)
		{
			result2 = false;
		}
		return result2;
	}

	private static bool WaitUntil(Func<bool> condition, int timeoutMs)
	{
		Stopwatch stopwatch = Stopwatch.StartNew();
		uint num = 1861242509u;
		bool result = default;
		while (true)
		{
			if (stopwatch.ElapsedMilliseconds < timeoutMs)
			{
				try
				{
					if (condition())
					{
						while (true)
						{
							IL_0051:
							int num2 = -830366863;
							while (true)
							{
								switch ((num = (uint)(num2 ^ -2018167413)) % 4)
								{
								case 2u:
									goto IL_0021;
								default:
									goto end_IL_0030;
								case 0u:
									break;
								case 1u:
									goto end_IL_0030;
								case 3u:
									goto end_IL_000c;
								}
								goto IL_0051;
								IL_0021:
								result = true;
								num2 = ((int)num * -854919762) ^ -1041309368;
								continue;
								end_IL_0030:
								break;
							}
							break;
						}
					}
				}
				catch
				{
				}
				Thread.Sleep(700);
				goto IL_0085;
			}
			int num3 = -1797474890;
			goto IL_0064;
			IL_0064:
			switch ((num = (uint)(num3 ^ -2018167413)) % 4)
			{
			case 3u:
				break;
			case 0u:
				goto IL_0085;
			case 1u:
				return false;
			default:
				goto end_IL_000c;
			}
			continue;
			IL_0085:
			num3 = -1250714532;
			goto IL_0064;
			continue;
			end_IL_000c:
			break;
		}
		return result;
	}

	private bool WaitTacQuit(int timeoutMs, long mark, out bool quitting)
	{
		Stopwatch stopwatch = Stopwatch.StartNew();
		long num = timeoutMs;
		bool flag = default;
		bool flag2 = default;
		while (true)
		{
			int num2 = 1826306755;
			while (true)
			{
				uint num3;
				switch ((num3 = (uint)(num2 ^ 0x798606E9)) % 20)
				{
				case 19u:
					Thread.Sleep(500);
					num2 = 877990586;
					continue;
				case 18u:
				{
					int num8;
					int num9;
					if (QuitState(mark) == TacQuitState.GaveUp)
					{
						num8 = 2118250429;
						num9 = 2118250429;
					}
					else
					{
						num8 = 657383876;
						num9 = 657383876;
					}
					num2 = num8 ^ (int)(num3 * 1803973189);
					continue;
				}
				case 16u:
					num = Math.Max(num, stopwatch.ElapsedMilliseconds + 30000L);
					num2 = (int)(num3 * 388636778) ^ -1672408056;
					continue;
				case 15u:
				{
					int num11;
					int num12;
					if (quitting)
					{
						num11 = -616839044;
						num12 = -616839044;
					}
					else
					{
						num11 = -1290612945;
						num12 = -1290612945;
					}
					num2 = num11 ^ (int)(num3 * 305374706);
					continue;
				}
				case 14u:
					num2 = ((int)num3 * -2081227092) ^ -1521920254;
					continue;
				case 13u:
					flag = true;
					num2 = (int)(num3 * 1002228646) ^ -2092392973;
					continue;
				case 12u:
				{
					(bool Tried, bool Decided) tuple = QuitSigns(mark);
					(flag2, _) = tuple;
					int num10;
					if (tuple.Decided)
					{
						num2 = 917534846;
						num10 = 917534846;
					}
					else
					{
						num2 = 202651074;
						num10 = 202651074;
					}
					continue;
				}
				case 11u:
				{
					int num5;
					if (stopwatch.ElapsedMilliseconds >= num)
					{
						num2 = 916042032;
						num5 = 916042032;
					}
					else
					{
						num2 = 794850538;
						num5 = 794850538;
					}
					continue;
				}
				case 9u:
				{
					int num14;
					if (!quitting & flag)
					{
						num2 = 1320515783;
						num14 = 1320515783;
					}
					else
					{
						num2 = 839622562;
						num14 = 839622562;
					}
					continue;
				}
				case 8u:
					quitting = true;
					num2 = (int)(num3 * 237063625) ^ -1265796709;
					continue;
				case 7u:
				{
					int num13;
					if (flag2)
					{
						num2 = 1109688065;
						num13 = 1109688065;
					}
					else
					{
						num2 = 476224544;
						num13 = 476224544;
					}
					continue;
				}
				case 6u:
					flag = false;
					num2 = ((int)num3 * -860374742) ^ 0x7F38960C;
					continue;
				case 4u:
				{
					int num6;
					int num7;
					if (flag)
					{
						num6 = 1219911656;
						num7 = 1219911656;
					}
					else
					{
						num6 = 386957076;
						num7 = 386957076;
					}
					num2 = num6 ^ ((int)num3 * -2013920787);
					continue;
				}
				case 3u:
				{
					int num4;
					if (!Env.IsVmRunning())
					{
						num2 = 661417057;
						num4 = 661417057;
					}
					else
					{
						num2 = 1351666509;
						num4 = 1351666509;
					}
					continue;
				}
				case 2u:
					num = Math.Max(num, stopwatch.ElapsedMilliseconds + 90000L);
					num2 = ((int)num3 * -892982456) ^ 0x74D4F6F0;
					continue;
				case 1u:
					quitting = false;
					num2 = (int)(num3 * 548475369) ^ -1450114742;
					continue;
				case 17u:
					break;
				case 0u:
					return true;
				default:
					return !Env.IsVmRunning();
				case 10u:
					return false;
				}
				break;
			}
		}
	}

	internal static int NoticeWaitMs(bool pubgStopped, bool storeHolds, int otherAppsClosed, long msSinceStop)
	{
		if (pubgStopped)
		{
			goto IL_0012;
		}
		goto IL_0074;
		IL_0012:
		int num = 461470409;
		goto IL_003b;
		IL_003b:
		while (true)
		{
			uint num2;
			switch ((num2 = (uint)(num ^ 0x3DFACE)) % 7)
			{
			case 6u:
				break;
			case 5u:
			{
				int num3;
				int num4;
				if (storeHolds)
				{
					num3 = 1655603221;
					num4 = 1655603221;
				}
				else
				{
					num3 = 1003776426;
					num4 = 1003776426;
				}
				num = num3 ^ (int)(num2 * 1437097460);
				continue;
			}
			case 2u:
				goto IL_0074;
			case 0u:
				return 8000;
			case 1u:
				return (int)Math.Max(1500L, 8000L - Math.Max(0L, msSinceStop));
			case 3u:
				return 3000;
			default:
				return 25000;
			}
			break;
		}
		goto IL_0012;
		IL_0074:
		int num5;
		if (otherAppsClosed <= 0)
		{
			num = 333326122;
			num5 = 333326122;
		}
		else
		{
			num = 1401478981;
			num5 = 1401478981;
		}
		goto IL_003b;
	}

	private TacQuitState QuitState(long mark)
	{
		try
		{
			return QuitStateOf(ReadLogLines(mark, mark > 0L));
		}
		catch
		{
			return TacQuitState.None;
		}
	}

	internal static TacQuitState QuitStateOf(IEnumerable<string> lines)
	{
		TacQuitState tacQuitState = TacQuitState.None;
		IEnumerator<string> enumerator = lines.GetEnumerator();
		try
		{
			string current = default;
			while (true)
			{
				IL_02f3:
				int num;
				int num2;
				if (enumerator.MoveNext())
				{
					num = 2005618820;
					num2 = 2005618820;
				}
				else
				{
					num = 812355544;
					num2 = 812355544;
				}
				while (true)
				{
					uint num3;
					switch ((num3 = (uint)(num ^ 0x1EE8A4AA)) % 21)
					{
					case 20u:
					{
						int num12;
						if (current.Contains(_003CModule_003E.smethod_5<string>(1650814091), StringComparison.Ordinal))
						{
							num = 1009758956;
							num12 = 1009758956;
						}
						else
						{
							num = 514235733;
							num12 = 514235733;
						}
						continue;
					}
					case 19u:
					{
						int num11;
						if (current.Contains(_003CModule_003E.smethod_2<string>(973088724), StringComparison.Ordinal))
						{
							num = 412987237;
							num11 = 412987237;
						}
						else
						{
							num = 1238823389;
							num11 = 1238823389;
						}
						continue;
					}
					case 18u:
						tacQuitState = TacQuitState.None;
						num = (int)((num3 * 753437094) ^ 0x3B7BF6E);
						continue;
					case 17u:
						num = (int)(num3 * 1808626640) ^ -727644675;
						continue;
					case 16u:
						tacQuitState = TacQuitState.Decided;
						num = 383974102;
						continue;
					case 14u:
						tacQuitState = TacQuitState.Pending;
						num = (int)(num3 * 516136075) ^ -193542029;
						continue;
					case 12u:
						num = (int)((num3 * 214247011) ^ 0x1B230FFD);
						continue;
					case 11u:
						tacQuitState = TacQuitState.GaveUp;
						num = (int)(num3 * 678342272) ^ -1086593280;
						continue;
					case 10u:
					{
						int num9;
						if (current.Contains(_003CModule_003E.smethod_6<string>(-1738955104), StringComparison.Ordinal))
						{
							num = 1009758956;
							num9 = 1009758956;
						}
						else
						{
							num = 1353623565;
							num9 = 1353623565;
						}
						continue;
					}
					case 9u:
					{
						int num7;
						if (current.Contains(_003CModule_003E.smethod_5<string>(-1991618602), StringComparison.Ordinal))
						{
							num = 1814187117;
							num7 = 1814187117;
						}
						else
						{
							num = 2055961917;
							num7 = 2055961917;
						}
						continue;
					}
					case 8u:
						tacQuitState = TacQuitState.None;
						num = 2055961917;
						continue;
					case 7u:
						num = 2005618820;
						continue;
					case 6u:
					{
						int num14;
						if (!current.Contains(_003CModule_003E.smethod_6<string>(672250265), StringComparison.Ordinal))
						{
							num = 8128975;
							num14 = 8128975;
						}
						else
						{
							num = 1009758956;
							num14 = 1009758956;
						}
						continue;
					}
					case 5u:
					{
						int num13;
						if (!current.Contains(_003CModule_003E.smethod_2<string>(1003851320), StringComparison.Ordinal))
						{
							num = 803511487;
							num13 = 803511487;
						}
						else
						{
							num = 406959493;
							num13 = 406959493;
						}
						continue;
					}
					case 4u:
						num = ((int)num3 * -710457552) ^ -1054412579;
						continue;
					case 3u:
					{
						int num10;
						if (current.Contains(_003CModule_003E.smethod_4<string>(1765240036), StringComparison.Ordinal))
						{
							num = 1650746460;
							num10 = 1650746460;
						}
						else
						{
							num = 209880409;
							num10 = 209880409;
						}
						continue;
					}
					case 2u:
					{
						current = enumerator.Current;
						int num8;
						if (current.Contains(_003CModule_003E.smethod_3<string>(673066377), StringComparison.Ordinal))
						{
							num = 412987237;
							num8 = 412987237;
						}
						else
						{
							num = 1742452862;
							num8 = 1742452862;
						}
						continue;
					}
					case 1u:
					{
						int num6;
						if (!current.Contains(_003CModule_003E.smethod_4<string>(-2072645906), StringComparison.Ordinal))
						{
							num = 878751494;
							num6 = 878751494;
						}
						else
						{
							num = 412987237;
							num6 = 412987237;
						}
						continue;
					}
					case 0u:
					{
						int num4;
						int num5;
						if (tacQuitState != TacQuitState.Decided)
						{
							num4 = -99290388;
							num5 = -99290388;
						}
						else
						{
							num4 = -1608693551;
							num5 = -1608693551;
						}
						num = num4 ^ (int)(num3 * 616244916);
						continue;
					}
					default:
						goto end_IL_027e;
					case 15u:
						break;
					case 13u:
						goto end_IL_027e;
					}
					goto IL_02f3;
					continue;
					end_IL_027e:
					break;
				}
				break;
			}
		}
		finally
		{
			if (enumerator != null)
			{
				while (true)
				{
					IL_0337:
					int num15 = 2037025514;
					while (true)
					{
						uint num3;
						switch ((num3 = (uint)(num15 ^ 0x1EE8A4AA)) % 3)
						{
						case 1u:
							goto IL_0307;
						default:
							goto end_IL_031a;
						case 0u:
							break;
						case 2u:
							goto end_IL_031a;
						}
						goto IL_0337;
						IL_0307:
						enumerator.Dispose();
						num15 = (int)((num3 * 2137541805) ^ 0x5C9FC453);
						continue;
						end_IL_031a:
						break;
					}
					break;
				}
			}
		}
		return tacQuitState;
	}

	private bool WaitOwnQuit(long mark, int timeoutMs)
	{
		Stopwatch stopwatch = Stopwatch.StartNew();
		long num = timeoutMs;
		bool flag = default;
		TacQuitState tacQuitState = default;
		while (true)
		{
			int num2 = 490461691;
			while (true)
			{
				uint num3;
				switch ((num3 = (uint)(num2 ^ 0x5A47F8DD)) % 13)
				{
				case 12u:
				{
					int num6;
					if (stopwatch.ElapsedMilliseconds < num)
					{
						num2 = 684000003;
						num6 = 684000003;
					}
					else
					{
						num2 = 1128605747;
						num6 = 1128605747;
					}
					continue;
				}
				case 11u:
					flag = false;
					num2 = ((int)num3 * -644287038) ^ -887777380;
					continue;
				case 10u:
					num2 = ((int)num3 * -1830924525) ^ -400489968;
					continue;
				case 8u:
				{
					int num9;
					if (Env.IsVmRunning())
					{
						num2 = 1557777452;
						num9 = 1557777452;
					}
					else
					{
						num2 = 1097543928;
						num9 = 1097543928;
					}
					continue;
				}
				case 6u:
				{
					tacQuitState = QuitState(mark);
					int num5;
					if (tacQuitState == TacQuitState.GaveUp)
					{
						num2 = 542817485;
						num5 = 542817485;
					}
					else
					{
						num2 = 570784619;
						num5 = 570784619;
					}
					continue;
				}
				case 4u:
				{
					int num7;
					int num8;
					if (!flag)
					{
						num7 = 2085113567;
						num8 = 2085113567;
					}
					else
					{
						num7 = 309674175;
						num8 = 309674175;
					}
					num2 = num7 ^ (int)(num3 * 332330854);
					continue;
				}
				case 2u:
				{
					int num4;
					if (tacQuitState != TacQuitState.Decided)
					{
						num2 = 659420945;
						num4 = 659420945;
					}
					else
					{
						num2 = 1299465616;
						num4 = 1299465616;
					}
					continue;
				}
				case 1u:
					flag = true;
					num = Math.Max(num, stopwatch.ElapsedMilliseconds + 90000L);
					num2 = ((int)num3 * -514696066) ^ -913746503;
					continue;
				case 0u:
					Thread.Sleep(500);
					num2 = 2076636263;
					continue;
				case 3u:
					break;
				case 5u:
					return false;
				case 7u:
					return true;
				default:
					return !Env.IsVmRunning();
				}
				break;
			}
		}
	}

	private (bool Tried, bool Decided) QuitSigns(long mark)
	{
		bool item = false;
		bool item2 = false;
		try
		{
			IEnumerator<string> enumerator = ReadLogLines(mark, skipPartial: true).GetEnumerator();
			try
			{
				string current = default;
				while (true)
				{
					IL_0156:
					int num;
					int num2;
					if (enumerator.MoveNext())
					{
						num = -1751511479;
						num2 = -1751511479;
					}
					else
					{
						num = -985494125;
						num2 = -985494125;
					}
					while (true)
					{
						uint num3;
						switch ((num3 = (uint)(num ^ -1369117650)) % 10)
						{
						case 9u:
						{
							int num7;
							if (current.Contains(_003CModule_003E.smethod_4<string>(2015280422), StringComparison.Ordinal))
							{
								num = -564703801;
								num7 = -564703801;
							}
							else
							{
								num = -237174776;
								num7 = -237174776;
							}
							continue;
						}
						case 8u:
						{
							int num6;
							if (!current.Contains(_003CModule_003E.smethod_5<string>(-1991618602), StringComparison.Ordinal))
							{
								num = -1332359869;
								num6 = -1332359869;
							}
							else
							{
								num = -1818635874;
								num6 = -1818635874;
							}
							continue;
						}
						case 7u:
							item2 = true;
							num = -1467573814;
							continue;
						case 6u:
							item = true;
							num = (int)((num3 * 740483558) ^ 0x688D163);
							continue;
						case 5u:
							current = enumerator.Current;
							num = -737750460;
							continue;
						case 4u:
						{
							int num5;
							if (current.Contains(_003CModule_003E.smethod_6<string>(-1139635252), StringComparison.Ordinal))
							{
								num = -564703801;
								num5 = -564703801;
							}
							else
							{
								num = -1467573814;
								num5 = -1467573814;
							}
							continue;
						}
						case 3u:
						{
							int num4;
							if (!current.Contains(_003CModule_003E.smethod_3<string>(931338906), StringComparison.Ordinal))
							{
								num = -187360983;
								num4 = -187360983;
							}
							else
							{
								num = -564703801;
								num4 = -564703801;
							}
							continue;
						}
						case 0u:
							num = -1751511479;
							continue;
						default:
							goto end_IL_010c;
						case 2u:
							break;
						case 1u:
							goto end_IL_010c;
						}
						goto IL_0156;
						continue;
						end_IL_010c:
						break;
					}
					break;
				}
			}
			finally
			{
				if (enumerator != null)
				{
					while (true)
					{
						IL_019c:
						int num8 = -213724576;
						while (true)
						{
							uint num3;
							switch ((num3 = (uint)(num8 ^ -1369117650)) % 3)
							{
							case 1u:
								goto IL_016a;
							default:
								goto end_IL_017e;
							case 0u:
								break;
							case 2u:
								goto end_IL_017e;
							}
							goto IL_019c;
							IL_016a:
							enumerator.Dispose();
							num8 = (int)(num3 * 690267310) ^ -537282156;
							continue;
							end_IL_017e:
							break;
						}
						break;
					}
				}
			}
		}
		catch
		{
		}
		return (Tried: item, Decided: item2);
	}

	private bool WaitVmExit(int timeoutMs, bool headlessOnly)
	{
		Stopwatch stopwatch = Stopwatch.StartNew();
		while (true)
		{
			int num = 1280864183;
			while (true)
			{
				uint num2;
				bool flag;
				switch ((num2 = (uint)(num ^ 0x859208)) % 8)
				{
				case 7u:
					num = ((int)num2 * -274281830) ^ 0x6CDB3A53;
					continue;
				case 6u:
					if (!headlessOnly)
					{
						num = 1980838348;
						continue;
					}
					flag = TacEnvironment.AnyProcess(_003CModule_003E.smethod_3<string>(1802465078));
					goto IL_0033;
				case 0u:
					Thread.Sleep(1000);
					num = 776364213;
					continue;
				case 5u:
				{
					int num3;
					if (stopwatch.ElapsedMilliseconds >= timeoutMs)
					{
						num = 1814154233;
						num3 = 1814154233;
					}
					else
					{
						num = 925462478;
						num3 = 925462478;
					}
					continue;
				}
				case 4u:
					flag = Env.IsVmRunning();
					goto IL_0033;
				case 2u:
					break;
				default:
					return false;
				case 3u:
					{
						return true;
					}
					IL_0033:
					if (!flag)
					{
						num = 2120392899;
						continue;
					}
					goto case 0u;
				}
				break;
			}
		}
	}

	public string? CopyActiveSav(TacAdb adb, string destination, Action<string> log)
	{
		string text = FindSav(adb);
		while (true)
		{
			int num = 885672709;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x67E6DEF0)) % 5)
				{
				case 4u:
					PullSav(adb, text, destination, log);
					num = 1309537384;
					continue;
				case 1u:
				{
					int num3;
					int num4;
					if (text == null)
					{
						num3 = 951273727;
						num4 = 951273727;
					}
					else
					{
						num3 = 1597495928;
						num4 = 1597495928;
					}
					num = num3 ^ (int)(num2 * 1028155930);
					continue;
				}
				case 3u:
					break;
				default:
					TacSaveFile.Validate(File.ReadAllBytes(destination));
					return text;
				case 2u:
					return null;
				}
				break;
			}
		}
	}

	private static string BackupSave(string original)
	{
		string text = Path.Combine(TacEnvironment.BackupRoot, _003CModule_003E.smethod_2<string>(-1543060337));
		Directory.CreateDirectory(text);
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(11, 1);
		defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_4<string>(-99332402));
		defaultInterpolatedStringHandler.AppendFormatted(DateTime.Now, _003CModule_003E.smethod_5<string>(769820555));
		defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_5<string>(1655645163));
		string text2 = Path.Combine(text, defaultInterpolatedStringHandler.ToStringAndClear());
		File.Copy(original, text2, overwrite: false);
		TacEnvironment.Prune(text, _003CModule_003E.smethod_5<string>(-1525522457), 10);
		return text2;
	}

	private static string NewWorkDir()
	{
		string text = Path.Combine(Path.GetTempPath(), _003CModule_003E.smethod_6<string>(1010362388), Guid.NewGuid().ToString(_003CModule_003E.smethod_5<string>(-779768625)));
		Directory.CreateDirectory(text);
		return text;
	}

	private static void TryDelete(string dir)
	{
		try
		{
			Directory.Delete(dir, recursive: true);
		}
		catch
		{
		}
	}

	private static string Sha(string path)
	{
		return Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(path)));
	}

	static TacController()
	{
		while (true)
		{
			int num = 1854037630;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x5B7DE501)) % 3)
				{
				case 1u:
					goto IL_0027;
				default:
					return;
				case 0u:
					break;
				case 2u:
					return;
				}
				break;
				IL_0027:
				_lastUnsavedClose = DateTime.MinValue;
				num = (int)((num2 * 1789244321) ^ 0x1AFBE028);
			}
		}
	}
}
