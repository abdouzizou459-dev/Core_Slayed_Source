using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.Json;

namespace PanelLoop.Core.Tac;

public static class TacCleaner
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass10_0
	{
		public string id;

		internal bool _003CScan_003Eb__1(JunkTarget t)
		{
			return t.Id == id;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass12_0
	{
		public JunkTarget target;

		internal bool _003CClean_003Eb__2(CleanItem r)
		{
			return target.Paths.Contains(r.Path);
		}
	}

	[CompilerGenerated]
	private sealed class _003CRoots_003Ed__9 : IEnumerable<(string Id, string Path)>, IEnumerable, IEnumerator<(string Id, string Path)>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private (string Id, string Path) _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		private TacEnvironment env;

		public TacEnvironment _003C_003E3__env;

		(string Id, string Path) IEnumerator<(string Id, string Path)>.Current => _003C_003E2__current;

		object IEnumerator.Current => _003C_003E2__current;

		public _003CRoots_003Ed__9(int _003C_003E1__state)
		{
			while (true)
			{
				int num = -1055125141;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -28929543)) % 3)
					{
					case 1u:
						goto IL_0008;
					case 2u:
						break;
					default:
						_003C_003El__initialThreadId = Environment.CurrentManagedThreadId;
						return;
					}
					break;
					IL_0008:
					this._003C_003E1__state = _003C_003E1__state;
					num = (int)((num2 * 1953940618) ^ 0x3306C7F5);
				}
			}
		}

		void IDisposable.Dispose()
		{
			_003C_003E1__state = -2;
		}

		private bool MoveNext()
		{
			int num;
			switch (_003C_003E1__state)
			{
			default:
				num = 864265887;
				goto IL_0267;
			case 0:
				goto IL_00ff;
			case 3:
				goto IL_013f;
			case 2:
				goto IL_0150;
			case 5:
				goto IL_0161;
			case 4:
				goto IL_0172;
			case 7:
				goto IL_0205;
			case 6:
				goto IL_0213;
			case 1:
				goto IL_025b;
			case 8:
				goto IL_02e8;
			case 9:
				break;
				IL_0267:
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ 0x43B644B4)) % 27)
					{
					case 25u:
						_003C_003E2__current = (Id: _003CModule_003E.smethod_5<string>(566357115), Path: Path.Combine(Path.GetTempPath(), _003CModule_003E.smethod_5<string>(904820221), _003CModule_003E.smethod_2<string>(-105545092)));
						_003C_003E1__state = 4;
						num = 1347576938;
						continue;
					case 24u:
						break;
					case 23u:
						_003C_003E1__state = 9;
						num = ((int)num2 * -1477627270) ^ -1927398383;
						continue;
					case 22u:
						_003C_003E1__state = 1;
						num = ((int)num2 * -298453883) ^ 0x2F9B0F33;
						continue;
					case 20u:
						_003C_003E2__current = (Id: _003CModule_003E.smethod_4<string>(-856831096), Path: Path.Combine(Appdata, _003CModule_003E.smethod_3<string>(-2132680780), _003CModule_003E.smethod_6<string>(-1726098103), _003CModule_003E.smethod_5<string>(1837012511)));
						num = 501811812;
						continue;
					case 14u:
						goto IL_00ff;
					case 12u:
						goto IL_013f;
					case 9u:
						goto IL_0150;
					case 8u:
						goto IL_0161;
					case 7u:
						goto IL_0172;
					case 6u:
						_003C_003E1__state = 6;
						num = ((int)num2 * -1972030249) ^ 0x4D1F4DEC;
						continue;
					case 4u:
						_003C_003E2__current = (Id: _003CModule_003E.smethod_3<string>(-1450265840), Path: Path.Combine(Local, _003CModule_003E.smethod_4<string>(721453934), _003CModule_003E.smethod_5<string>(-1712200953)));
						num = 1477986656;
						continue;
					case 3u:
						goto IL_0205;
					case 1u:
						goto IL_0213;
					case 0u:
						goto IL_025b;
					case 11u:
						goto IL_02e8;
					case 2u:
						return true;
					case 5u:
						return true;
					case 10u:
						_003C_003E2__current = (Id: _003CModule_003E.smethod_6<string>(2030874905), Path: Path.Combine(env.Root, _003CModule_003E.smethod_5<string>(1277697137), _003CModule_003E.smethod_6<string>(2030874905)));
						_003C_003E1__state = 2;
						return true;
					case 13u:
						_003C_003E1__state = 5;
						return true;
					case 15u:
						_003C_003E2__current = (Id: _003CModule_003E.smethod_4<string>(-1814610603), Path: Path.Combine(Local, _003CModule_003E.smethod_2<string>(991268679), _003CModule_003E.smethod_5<string>(-1518879733)));
						_003C_003E1__state = 8;
						return true;
					case 16u:
						return true;
					case 17u:
						return false;
					case 19u:
						_003C_003E1__state = 3;
						return true;
					case 21u:
						return true;
					case 26u:
						return true;
					default:
						goto end_IL_0008;
					}
					break;
				}
				goto default;
				IL_02e8:
				_003C_003E1__state = -1;
				_003C_003E2__current = (Id: _003CModule_003E.smethod_3<string>(-1450265840), Path: Path.Combine(Local, _003CModule_003E.smethod_6<string>(2046453735)));
				num = 1126455289;
				goto IL_0267;
				IL_025b:
				_003C_003E1__state = -1;
				num = 824896489;
				goto IL_0267;
				IL_0213:
				_003C_003E1__state = -1;
				_003C_003E2__current = (Id: _003CModule_003E.smethod_3<string>(-1450265840), Path: Path.Combine(Local, _003CModule_003E.smethod_5<string>(-1432543266), _003CModule_003E.smethod_2<string>(1204478914)));
				_003C_003E1__state = 7;
				num = 495783149;
				goto IL_0267;
				IL_0205:
				_003C_003E1__state = -1;
				num = 1137530238;
				goto IL_0267;
				IL_0172:
				_003C_003E1__state = -1;
				_003C_003E2__current = (Id: _003CModule_003E.smethod_2<string>(1870616341), Path: Path.Combine(env.AppDir, _003CModule_003E.smethod_4<string>(-415119)));
				num = 818452187;
				goto IL_0267;
				IL_0161:
				_003C_003E1__state = -1;
				num = 1938483137;
				goto IL_0267;
				IL_0150:
				_003C_003E1__state = -1;
				num = 870961476;
				goto IL_0267;
				IL_013f:
				_003C_003E1__state = -1;
				num = 152807592;
				goto IL_0267;
				IL_00ff:
				_003C_003E1__state = -1;
				_003C_003E2__current = (Id: _003CModule_003E.smethod_5<string>(-495279866), Path: Path.Combine(env.AppDir, _003CModule_003E.smethod_4<string>(514412966)));
				num = 2043400467;
				goto IL_0267;
				end_IL_0008:
				break;
			}
			_003C_003E1__state = -1;
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}

		IEnumerator<(string Id, string Path)> IEnumerable<(string Id, string Path)>.GetEnumerator()
		{
			if (_003C_003E1__state == -2)
			{
				goto IL_0086;
			}
			goto IL_00bc;
			IL_0086:
			int num = -1939182400;
			goto IL_008b;
			IL_008b:
			_003CRoots_003Ed__9 obj = default;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -667422021)) % 8)
				{
				case 6u:
					_003C_003E1__state = 0;
					num = (int)(num2 * 1316415309) ^ -801540073;
					continue;
				case 5u:
					num = (int)(num2 * 2143342177) ^ -1942103169;
					continue;
				case 3u:
				{
					int num3;
					int num4;
					if (_003C_003El__initialThreadId != Environment.CurrentManagedThreadId)
					{
						num3 = 1958463787;
						num4 = 1958463787;
					}
					else
					{
						num3 = 1525696554;
						num4 = 1525696554;
					}
					num = num3 ^ ((int)num2 * -1471828283);
					continue;
				}
				case 2u:
					obj = this;
					num = (int)((num2 * 1549832134) ^ 0x137435CA);
					continue;
				case 1u:
					obj.env = _003C_003E3__env;
					num = -1396695809;
					continue;
				case 0u:
					break;
				case 7u:
					goto IL_00bc;
				default:
					return obj;
				}
				break;
			}
			goto IL_0086;
			IL_00bc:
			obj = new _003CRoots_003Ed__9(0);
			num = -1326622462;
			goto IL_008b;
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<(string, string)>)this).GetEnumerator();
		}
	}

	[CompilerGenerated]
	private static string QuarantineFile__BackingField = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), _003CModule_003E.smethod_5<string>(928004062), _003CModule_003E.smethod_4<string>(1192665220));

	private static readonly EnumerationOptions Walk = new EnumerationOptions
	{
		RecurseSubdirectories = true,
		IgnoreInaccessible = true,
		AttributesToSkip = FileAttributes.ReparsePoint
	};

	private static string Appdata => Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);

	private static string Local => Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);

	public static string QuarantineFile
	{
		[CompilerGenerated]
		get
		{
			return QuarantineFile__BackingField;
		}
		[CompilerGenerated]
		set
		{
			QuarantineFile__BackingField = value;
		}
	}

	[IteratorStateMachine(typeof(_003CRoots_003Ed__9))]
	public static IEnumerable<(string Id, string Path)> Roots(TacEnvironment env)
	{
		//yield-return decompiler failed: Missing enumeratorCtor.Body
		return new _003CRoots_003Ed__9(-2)
		{
			_003C_003E3__env = env
		};
	}

	public static List<JunkTarget> Scan(TacEnvironment env)
	{
		List<JunkTarget> list = new List<JunkTarget>
		{
			new JunkTarget
			{
				Id = _003CModule_003E.smethod_3<string>(426643115),
				Title = _003CModule_003E.smethod_5<string>(-681718324),
				Detail = _003CModule_003E.smethod_4<string>(-1614947171)
			},
			new JunkTarget
			{
				Id = _003CModule_003E.smethod_2<string>(-1010427998),
				Title = _003CModule_003E.smethod_2<string>(-1436848468),
				Detail = _003CModule_003E.smethod_3<string>(1514265054)
			},
			new JunkTarget
			{
				Id = _003CModule_003E.smethod_5<string>(566357115),
				Title = _003CModule_003E.smethod_2<string>(1444195871),
				Detail = _003CModule_003E.smethod_3<string>(2015137750)
			},
			new JunkTarget
			{
				Id = _003CModule_003E.smethod_6<string>(619743474),
				Title = _003CModule_003E.smethod_3<string>(-1733571289),
				Tier = CleanTier.Advanced,
				Quarantine = true,
				Detail = _003CModule_003E.smethod_4<string>(2023275339)
			}
		};
		string item = default;
		(string, string) current = default;
		CleanerPolicy cleanerPolicy = default;
		_003C_003Ec__DisplayClass10_0 obj = default;
		while (true)
		{
			int num = 1943720704;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x7AF15972)) % 3)
				{
				case 1u:
					goto IL_0102;
				case 2u:
					break;
				default:
				{
					IEnumerator<(string, string)> enumerator = Roots(env).GetEnumerator();
					try
					{
						while (true)
						{
							IL_027f:
							int num3;
							int num4;
							if (enumerator.MoveNext())
							{
								num3 = 2123048411;
								num4 = 2123048411;
							}
							else
							{
								num3 = 1468545445;
								num4 = 1468545445;
							}
							while (true)
							{
								switch ((num2 = (uint)(num3 ^ 0x7AF15972)) % 9)
								{
								case 8u:
									item = current.Item2;
									num3 = ((int)num2 * -991719766) ^ 0x362C999B;
									continue;
								case 7u:
								{
									int num7;
									int num8;
									if (cleanerPolicy.CheckRoot(item) != null)
									{
										num7 = -305391777;
										num8 = -305391777;
									}
									else
									{
										num7 = -1858590400;
										num8 = -1858590400;
									}
									num3 = num7 ^ ((int)num2 * -373155152);
									continue;
								}
								case 5u:
								{
									int num5;
									int num6;
									if (!Directory.Exists(item))
									{
										num5 = 1955613196;
										num6 = 1955613196;
									}
									else
									{
										num5 = 143278742;
										num6 = 143278742;
									}
									num3 = num5 ^ ((int)num2 * -1694447675);
									continue;
								}
								case 4u:
									current = enumerator.Current;
									obj.id = current.Item1;
									num3 = (int)(num2 * 209047650) ^ -614190517;
									continue;
								case 3u:
									num3 = 2123048411;
									continue;
								case 2u:
									obj = new _003C_003Ec__DisplayClass10_0();
									num3 = 796745947;
									continue;
								case 0u:
									list.First(obj._003CScan_003Eb__1).Paths.Add(item);
									num3 = ((int)num2 * -1944329208) ^ -1516231521;
									continue;
								default:
									goto end_IL_0239;
								case 1u:
									break;
								case 6u:
									goto end_IL_0239;
								}
								goto IL_027f;
								continue;
								end_IL_0239:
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
								IL_02c5:
								int num9 = 1378598738;
								while (true)
								{
									switch ((num2 = (uint)(num9 ^ 0x7AF15972)) % 3)
									{
									case 1u:
										goto IL_0293;
									default:
										goto end_IL_02a7;
									case 2u:
										break;
									case 0u:
										goto end_IL_02a7;
									}
									goto IL_02c5;
									IL_0293:
									enumerator.Dispose();
									num9 = ((int)num2 * -132381757) ^ -1846583634;
									continue;
									end_IL_02a7:
									break;
								}
								break;
							}
						}
					}
					using (List<JunkTarget>.Enumerator enumerator2 = list.GetEnumerator())
					{
						while (enumerator2.MoveNext())
						{
							JunkTarget current2;
							while (true)
							{
								current2 = enumerator2.Current;
								int num10 = 386784397;
								while (true)
								{
									switch ((num2 = (uint)(num10 ^ 0x7AF15972)) % 3)
									{
									case 0u:
										num10 = 614934254;
										continue;
									case 1u:
										break;
									default:
										goto end_IL_02fe;
									}
									break;
								}
								continue;
								end_IL_02fe:
								break;
							}
							foreach (string path in current2.Paths)
							{
								IEnumerator<string> enumerator4 = Files(path).GetEnumerator();
								try
								{
									while (enumerator4.MoveNext())
									{
										string current3 = enumerator4.Current;
										try
										{
											current2.Bytes += new FileInfo(current3).Length;
											current2.Files++;
										}
										catch
										{
										}
									}
								}
								finally
								{
									if (enumerator4 != null)
									{
										while (true)
										{
											IL_03b7:
											int num11 = 1768940565;
											while (true)
											{
												switch ((num2 = (uint)(num11 ^ 0x7AF15972)) % 3)
												{
												case 1u:
													goto IL_0384;
												default:
													goto end_IL_0399;
												case 0u:
													break;
												case 2u:
													goto end_IL_0399;
												}
												goto IL_03b7;
												IL_0384:
												enumerator4.Dispose();
												num11 = ((int)num2 * -1285924621) ^ -877223667;
												continue;
												end_IL_0399:
												break;
											}
											break;
										}
									}
								}
							}
						}
					}
					return list.Where((JunkTarget t) => t.Paths.Count > 0).ToList();
				}
				}
				break;
				IL_0102:
				cleanerPolicy = CleanerPolicy.For(env);
				num = (int)(num2 * 388903565) ^ -854655385;
			}
		}
	}

	private static IEnumerable<string> Files(string dir)
	{
		IEnumerable<string> result = default;
		try
		{
			result = Directory.EnumerateFiles(dir, _003CModule_003E.smethod_5<string>(-818165796), Walk).ToList();
		}
		catch
		{
			while (true)
			{
				IL_0050:
				int num = -180056184;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -1713896972)) % 3)
					{
					case 2u:
						goto IL_0020;
					default:
						goto end_IL_0033;
					case 0u:
						break;
					case 1u:
						goto end_IL_0033;
					}
					goto IL_0050;
					IL_0020:
					result = Array.Empty<string>();
					num = (int)(num2 * 928834748) ^ -39693051;
					continue;
					end_IL_0033:
					break;
				}
				break;
			}
		}
		return result;
	}

	public static List<CleanItem> Clean(TacEnvironment env, IEnumerable<JunkTarget> targets, Action<string> log)
	{
		if (env.IsVmRunning())
		{
			goto IL_0068;
		}
		goto IL_00c9;
		IL_0068:
		int num = -2011921927;
		goto IL_0097;
		IL_0097:
		CleanerPolicy cleanerPolicy = default;
		List<CleanItem> list = default;
		FileInfo fileInfo = default;
		_003C_003Ec__DisplayClass12_0 obj = default;
		string current = default;
		string text = default;
		long bytes = default;
		CleanItem current2 = default;
		while (true)
		{
			uint num2;
			switch ((num2 = (uint)(num ^ -272138892)) % 8)
			{
			case 6u:
				cleanerPolicy = CleanerPolicy.For(env);
				list = new List<CleanItem>();
				num = -1381871309;
				continue;
			case 4u:
			{
				int num12;
				int num13;
				if (!(DateTime.Now - fileInfo.LastWriteTime < TimeSpan.FromSeconds(4.0)))
				{
					num12 = -540977210;
					num13 = -540977210;
				}
				else
				{
					num12 = -203742015;
					num13 = -203742015;
				}
				num = num12 ^ ((int)num2 * -1171762193);
				continue;
			}
			case 3u:
				break;
			case 0u:
			{
				int num14;
				int num15;
				if (fileInfo.Exists)
				{
					num14 = 835818160;
					num15 = 835818160;
				}
				else
				{
					num14 = 173669434;
					num15 = 173669434;
				}
				num = num14 ^ (int)(num2 * 2075110739);
				continue;
			}
			case 2u:
				goto IL_00c9;
			case 1u:
				throw new TacException(_003CModule_003E.smethod_3<string>(-1819662132));
			case 5u:
				throw new TacException(_003CModule_003E.smethod_6<string>(-741602995));
			default:
			{
				IEnumerator<JunkTarget> enumerator = targets.GetEnumerator();
				try
				{
					while (true)
					{
						IL_0372:
						if (enumerator.MoveNext())
						{
							obj = new _003C_003Ec__DisplayClass12_0();
							obj.target = enumerator.Current;
							using (List<string>.Enumerator enumerator2 = obj.target.Paths.GetEnumerator())
							{
								while (true)
								{
									IL_024c:
									int num3;
									int num4;
									if (!enumerator2.MoveNext())
									{
										num3 = -1815048172;
										num4 = -1815048172;
									}
									else
									{
										num3 = -2062649882;
										num4 = -2062649882;
									}
									while (true)
									{
										switch ((num2 = (uint)(num3 ^ -272138892)) % 8)
										{
										case 6u:
											list.Add(obj.target.Quarantine ? QuarantineRoot(current, log) : DeleteInside(current, cleanerPolicy));
											num3 = -706145373;
											continue;
										case 5u:
											list.Add(new CleanItem(current, _003CModule_003E.smethod_6<string>(1383254725), 0, 0L, text));
											num3 = -581256041;
											continue;
										case 4u:
											num3 = -2062649882;
											continue;
										case 3u:
											num3 = (int)(num2 * 2134492213) ^ -565380004;
											continue;
										case 2u:
											current = enumerator2.Current;
											num3 = -1714688651;
											continue;
										case 1u:
										{
											text = cleanerPolicy.CheckRoot(current);
											int num5;
											int num6;
											if (text == null)
											{
												num5 = -420611369;
												num6 = -420611369;
											}
											else
											{
												num5 = -1633758220;
												num6 = -1633758220;
											}
											num3 = num5 ^ (int)(num2 * 1356586613);
											continue;
										}
										default:
											goto end_IL_020b;
										case 7u:
											break;
										case 0u:
											goto end_IL_020b;
										}
										goto IL_024c;
										continue;
										end_IL_020b:
										break;
									}
									break;
								}
							}
							bytes = list.Where(obj._003CClean_003Eb__2).Sum((CleanItem r) => r.Bytes);
							goto IL_0364;
						}
						int num7 = -295238700;
						goto IL_0342;
						IL_0364:
						num7 = -1293201439;
						goto IL_0342;
						IL_0342:
						while (true)
						{
							switch ((num2 = (uint)(num7 ^ -272138892)) % 4)
							{
							case 1u:
							{
								DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(6, 3);
								defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_4<string>(-1154177049));
								defaultInterpolatedStringHandler.AppendFormatted(obj.target.Title);
								defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_6<string>(574491618));
								defaultInterpolatedStringHandler.AppendFormatted(obj.target.Quarantine ? _003CModule_003E.smethod_2<string>(1233113573) : _003CModule_003E.smethod_6<string>(-766742915));
								defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_6<string>(1403119222));
								defaultInterpolatedStringHandler.AppendFormatted(Human(bytes));
								log(defaultInterpolatedStringHandler.ToStringAndClear());
								num7 = -436977749;
								continue;
							}
							case 2u:
								goto IL_0364;
							case 3u:
								goto IL_0372;
							case 0u:
								break;
							}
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
							IL_03b8:
							int num8 = -1219095577;
							while (true)
							{
								switch ((num2 = (uint)(num8 ^ -272138892)) % 3)
								{
								case 1u:
									goto IL_0386;
								default:
									goto end_IL_039a;
								case 0u:
									break;
								case 2u:
									goto end_IL_039a;
								}
								goto IL_03b8;
								IL_0386:
								enumerator.Dispose();
								num8 = ((int)num2 * -530168645) ^ -365287935;
								continue;
								end_IL_039a:
								break;
							}
							break;
						}
					}
				}
				IEnumerator<CleanItem> enumerator3 = list.Where((CleanItem r) => r.Refused != null).GetEnumerator();
				try
				{
					while (true)
					{
						IL_047a:
						int num9;
						int num10;
						if (enumerator3.MoveNext())
						{
							num9 = -1179878359;
							num10 = -1179878359;
						}
						else
						{
							num9 = -661134827;
							num10 = -661134827;
						}
						while (true)
						{
							switch ((num2 = (uint)(num9 ^ -272138892)) % 5)
							{
							case 4u:
								log(_003CModule_003E.smethod_2<string>(380272633) + current2.Path + _003CModule_003E.smethod_4<string>(-1202099997) + current2.Refused);
								num9 = -1930509149;
								continue;
							case 3u:
								num9 = -1179878359;
								continue;
							case 2u:
								current2 = enumerator3.Current;
								num9 = -797892261;
								continue;
							default:
								goto end_IL_0448;
							case 0u:
								break;
							case 1u:
								goto end_IL_0448;
							}
							goto IL_047a;
							continue;
							end_IL_0448:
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
							IL_04c3:
							int num11 = -708482935;
							while (true)
							{
								switch ((num2 = (uint)(num11 ^ -272138892)) % 3)
								{
								case 1u:
									goto IL_0490;
								default:
									goto end_IL_04a5;
								case 2u:
									break;
								case 0u:
									goto end_IL_04a5;
								}
								goto IL_04c3;
								IL_0490:
								enumerator3.Dispose();
								num11 = (int)(num2 * 152794947) ^ -1492702477;
								continue;
								end_IL_04a5:
								break;
							}
							break;
						}
					}
				}
				log(_003CModule_003E.smethod_2<string>(-685778542) + Human(list.Where((CleanItem r) => r.Action == _003CModule_003E.smethod_6<string>(-761714931)).Sum((CleanItem r) => r.Bytes)) + _003CModule_003E.smethod_5<string>(1898957369));
				return list;
			}
			}
			break;
		}
		goto IL_0068;
		IL_00c9:
		fileInfo = new FileInfo(Path.Combine(env.Root, _003CModule_003E.smethod_6<string>(940544694), _003CModule_003E.smethod_6<string>(-395661855)));
		num = -691624380;
		goto IL_0097;
	}

	private static CleanItem DeleteInside(string root, CleanerPolicy policy)
	{
		int num = 0;
		long num6 = default;
		int num9 = default;
		string current2 = default;
		while (true)
		{
			int num2 = -520172680;
			while (true)
			{
				uint num3;
				switch ((num3 = (uint)(num2 ^ -845866819)) % 4)
				{
				case 2u:
					num6 = 0L;
					num2 = (int)(num3 * 1931584206) ^ -1571334411;
					continue;
				case 1u:
					num9 = 0;
					num2 = (int)(num3 * 1101491943) ^ -152840756;
					continue;
				case 3u:
					break;
				default:
				{
					IEnumerator<string> enumerator = Files(root).GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							while (true)
							{
								string current = enumerator.Current;
								int num4 = -242059042;
								while (true)
								{
									switch ((num3 = (uint)(num4 ^ -845866819)) % 6)
									{
									case 2u:
										num9++;
										num4 = (int)(num3 * 562132090) ^ -535906144;
										continue;
									case 1u:
									{
										int num7;
										int num8;
										if (policy.Check(current) == null)
										{
											num7 = -926378971;
											num8 = -926378971;
										}
										else
										{
											num7 = -1850472482;
											num8 = -1850472482;
										}
										num4 = num7 ^ (int)(num3 * 300784733);
										continue;
									}
									case 0u:
										num4 = -2135622953;
										continue;
									case 4u:
										break;
									default:
										try
										{
											long length = new FileInfo(current).Length;
											File.Delete(current);
											while (true)
											{
												IL_0134:
												int num5 = -1199621093;
												while (true)
												{
													switch ((num3 = (uint)(num5 ^ -845866819)) % 3)
													{
													case 1u:
														goto IL_00ff;
													default:
														goto end_IL_0116;
													case 0u:
														break;
													case 2u:
														goto end_IL_0116;
													}
													goto IL_0134;
													IL_00ff:
													num++;
													num6 += length;
													num5 = (int)(num3 * 1774389914) ^ -1825129623;
													continue;
													end_IL_0116:
													break;
												}
												break;
											}
										}
										catch
										{
										}
										goto end_IL_00d8;
									case 3u:
										goto end_IL_00d8;
									}
									break;
								}
								continue;
								end_IL_00d8:
								break;
							}
						}
					}
					finally
					{
						if (enumerator != null)
						{
							while (true)
							{
								IL_0181:
								int num10 = -348952993;
								while (true)
								{
									switch ((num3 = (uint)(num10 ^ -845866819)) % 3)
									{
									case 1u:
										goto IL_014f;
									default:
										goto end_IL_0163;
									case 0u:
										break;
									case 2u:
										goto end_IL_0163;
									}
									goto IL_0181;
									IL_014f:
									enumerator.Dispose();
									num10 = (int)((num3 * 641065265) ^ 0x5E48322B);
									continue;
									end_IL_0163:
									break;
								}
								break;
							}
						}
					}
					try
					{
						using List<string>.Enumerator enumerator2 = (from d in Directory.EnumerateDirectories(root, _003CModule_003E.smethod_3<string>(-2037229379), Walk)
							orderby d.Length descending
							select d).ToList().GetEnumerator();
						while (true)
						{
							IL_02aa:
							int num11;
							int num12;
							if (enumerator2.MoveNext())
							{
								num11 = -1054269452;
								num12 = -1054269452;
							}
							else
							{
								num11 = -1176376914;
								num12 = -1176376914;
							}
							while (true)
							{
								switch ((num3 = (uint)(num11 ^ -845866819)) % 7)
								{
								case 6u:
									current2 = enumerator2.Current;
									num11 = -1022532187;
									continue;
								case 5u:
									num11 = -1054269452;
									continue;
								case 3u:
									Directory.Delete(current2);
									num11 = (int)(num3 * 957558327) ^ -1917890442;
									continue;
								case 2u:
								{
									int num15;
									int num16;
									if (policy.Check(current2) != null)
									{
										num15 = -1102266496;
										num16 = -1102266496;
									}
									else
									{
										num15 = -702124541;
										num16 = -702124541;
									}
									num11 = num15 ^ (int)(num3 * 25442466);
									continue;
								}
								case 0u:
								{
									int num13;
									int num14;
									if (!Directory.EnumerateFileSystemEntries(current2).Any())
									{
										num13 = -1002235393;
										num14 = -1002235393;
									}
									else
									{
										num13 = -1017877608;
										num14 = -1017877608;
									}
									num11 = num13 ^ ((int)num3 * -1448225588);
									continue;
								}
								default:
									goto end_IL_026d;
								case 4u:
									break;
								case 1u:
									goto end_IL_026d;
								}
								goto IL_02aa;
								continue;
								end_IL_026d:
								break;
							}
							break;
						}
					}
					catch
					{
					}
					string action = _003CModule_003E.smethod_3<string>(1321730727);
					int files = num;
					long bytes = num6;
					object refused;
					if (num9 <= 0)
					{
						refused = null;
					}
					else
					{
						DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(32, 1);
						defaultInterpolatedStringHandler.AppendFormatted(num9);
						defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_4<string>(325808079));
						refused = defaultInterpolatedStringHandler.ToStringAndClear();
					}
					return new CleanItem(root, action, files, bytes, (string?)refused);
				}
				}
				break;
			}
		}
	}

	private static CleanItem QuarantineRoot(string root, Action<string> log)
	{
		long num = 0L;
		int num2 = 0;
		IEnumerator<string> enumerator = Files(root).GetEnumerator();
		uint num4;
		try
		{
			while (enumerator.MoveNext())
			{
				string current = enumerator.Current;
				try
				{
					num += new FileInfo(current).Length;
					num2++;
				}
				catch
				{
				}
			}
		}
		finally
		{
			if (enumerator != null)
			{
				while (true)
				{
					IL_007c:
					int num3 = -1558675496;
					while (true)
					{
						switch ((num4 = (uint)(num3 ^ -46156136)) % 3)
						{
						case 2u:
							goto IL_004a;
						default:
							goto end_IL_005e;
						case 0u:
							break;
						case 1u:
							goto end_IL_005e;
						}
						goto IL_007c;
						IL_004a:
						enumerator.Dispose();
						num3 = (int)(num4 * 971830175) ^ -1431556140;
						continue;
						end_IL_005e:
						break;
					}
					break;
				}
			}
		}
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(5, 2);
		defaultInterpolatedStringHandler.AppendFormatted(root);
		defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_3<string>(-1840014773));
		defaultInterpolatedStringHandler.AppendFormatted(DateTime.Now, _003CModule_003E.smethod_3<string>(-1044630249));
		string text = defaultInterpolatedStringHandler.ToStringAndClear();
		try
		{
			Directory.Move(root, text);
		}
		catch (Exception ex)
		{
			CleanItem result = default;
			while (true)
			{
				int num5 = -1063076768;
				while (true)
				{
					switch ((num4 = (uint)(num5 ^ -46156136)) % 3)
					{
					case 2u:
						goto IL_00d1;
					case 0u:
						break;
					default:
						return result;
					}
					break;
					IL_00d1:
					result = new CleanItem(root, _003CModule_003E.smethod_2<string>(-1142961608), 0, 0L, _003CModule_003E.smethod_3<string>(-2123320222) + ex.Message);
					num5 = -653199525;
				}
			}
		}
		CleanQuarantine? obj2 = PendingQuarantine() ?? new CleanQuarantine
		{
			Created = DateTime.Now
		};
		obj2.Moved[root] = text;
		obj2.Bytes += num;
		SaveQuarantine(obj2);
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(15, 2);
		defaultInterpolatedStringHandler2.AppendLiteral(_003CModule_003E.smethod_6<string>(-791882835));
		defaultInterpolatedStringHandler2.AppendFormatted(Path.GetFileName(root));
		defaultInterpolatedStringHandler2.AppendLiteral(_003CModule_003E.smethod_4<string>(-1995845713));
		defaultInterpolatedStringHandler2.AppendFormatted(Human(num));
		defaultInterpolatedStringHandler2.AppendLiteral(_003CModule_003E.smethod_6<string>(1900642199));
		log(defaultInterpolatedStringHandler2.ToStringAndClear());
		num4 = 1865350090u;
		return new CleanItem(root, _003CModule_003E.smethod_5<string>(1339641995), num2, num);
	}

	public static CleanQuarantine? PendingQuarantine()
	{
		try
		{
			return File.Exists(QuarantineFile__BackingField) ? JsonSerializer.Deserialize<CleanQuarantine>(File.ReadAllText(QuarantineFile__BackingField)) : null;
		}
		catch
		{
			return null;
		}
	}

	private static void SaveQuarantine(CleanQuarantine? q)
	{
		Directory.CreateDirectory(Path.GetDirectoryName(QuarantineFile__BackingField));
		if (q != null)
		{
			goto IL_008f;
		}
		goto IL_00d0;
		IL_008f:
		int num = 1559449132;
		goto IL_0094;
		IL_0094:
		while (true)
		{
			uint num2;
			switch ((num2 = (uint)(num ^ 0x5D5B31A1)) % 7)
			{
			case 6u:
			{
				int num3;
				int num4;
				if (q.Moved.Count != 0)
				{
					num3 = -1217140490;
					num4 = -1217140490;
				}
				else
				{
					num3 = -1776016372;
					num4 = -1776016372;
				}
				num = num3 ^ ((int)num2 * -1882960574);
				continue;
			}
			case 5u:
				File.Delete(QuarantineFile__BackingField);
				num = ((int)num2 * -42871155) ^ 0x347EE8A6;
				continue;
			case 4u:
				File.WriteAllText(QuarantineFile__BackingField, JsonSerializer.Serialize(q, new JsonSerializerOptions
				{
					WriteIndented = true
				}));
				num = 1266815405;
				continue;
			case 3u:
				break;
			default:
				return;
			case 0u:
				goto IL_00d0;
			case 1u:
				return;
			case 2u:
				return;
			}
			break;
		}
		goto IL_008f;
		IL_00d0:
		int num5;
		if (File.Exists(QuarantineFile__BackingField))
		{
			num = 697762793;
			num5 = 697762793;
		}
		else
		{
			num = 1413024014;
			num5 = 1413024014;
		}
		goto IL_0094;
	}

	public static void RestoreQuarantine(Action<string> log)
	{
		CleanQuarantine cleanQuarantine = PendingQuarantine() ?? throw new TacException(_003CModule_003E.smethod_2<string>(-382408456));
		using (List<KeyValuePair<string, string>>.Enumerator enumerator = cleanQuarantine.Moved.ToList().GetEnumerator())
		{
			string text3 = default;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = default;
			string text2 = default;
			string text = default;
			while (true)
			{
				uint num2;
				if (enumerator.MoveNext())
				{
					while (true)
					{
						IL_0159:
						enumerator.Current.Deconstruct(out var key, out var value);
						int num = 148801479;
						while (true)
						{
							switch ((num2 = (uint)(num ^ 0x7C8120AE)) % 11)
							{
							case 0u:
								break;
							case 10u:
								num = 861549830;
								continue;
							case 9u:
								text3 = defaultInterpolatedStringHandler.ToStringAndClear();
								num = (int)(num2 * 444099261) ^ -707615342;
								continue;
							case 8u:
							{
								text2 = value;
								int num3;
								int num4;
								if (Directory.Exists(text2))
								{
									num3 = 1283476422;
									num4 = 1283476422;
								}
								else
								{
									num3 = 1655706350;
									num4 = 1655706350;
								}
								num = num3 ^ ((int)num2 * -2121002757);
								continue;
							}
							case 7u:
								defaultInterpolatedStringHandler.AppendFormatted(DateTime.Now, _003CModule_003E.smethod_2<string>(1354036020));
								num = 1539003557;
								continue;
							case 6u:
								text = key;
								num = (int)(num2 * 1555575274) ^ -1389922801;
								continue;
							case 5u:
								goto IL_00c3;
							case 3u:
								defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(13, 2);
								defaultInterpolatedStringHandler.AppendFormatted(text);
								defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_6<string>(-2128089384));
								num = 760610066;
								continue;
							case 2u:
								cleanQuarantine.Moved.Remove(text);
								num = ((int)num2 * -674957830) ^ 0x52EB930F;
								continue;
							case 1u:
								goto IL_0159;
							default:
								goto IL_0174;
							}
							break;
							IL_0174:
							Directory.Move(text, text3);
							try
							{
								Directory.Delete(text3, recursive: true);
							}
							catch
							{
							}
							goto IL_01b3;
							IL_00c3:
							if (Directory.Exists(text))
							{
								num = 208289043;
								continue;
							}
							goto IL_01b3;
							IL_01b3:
							Directory.Move(text2, text);
							cleanQuarantine.Moved.Remove(text);
							log(_003CModule_003E.smethod_6<string>(26936240) + Path.GetFileName(text) + _003CModule_003E.smethod_3<string>(734767188));
							goto IL_0189;
						}
						break;
					}
					continue;
				}
				int num5 = 1701211561;
				goto IL_018e;
				IL_0189:
				num5 = 283332426;
				goto IL_018e;
				IL_018e:
				switch ((num2 = (uint)(num5 ^ 0x7C8120AE)) % 3)
				{
				case 2u:
					break;
				case 0u:
					goto IL_0189;
				default:
					goto end_IL_002c;
				case 1u:
					goto end_IL_002c;
				}
				continue;
				end_IL_002c:
				break;
			}
		}
		SaveQuarantine(cleanQuarantine);
	}

	public static long RemoveQuarantine(Action<string> log)
	{
		CleanQuarantine cleanQuarantine = PendingQuarantine() ?? throw new TacException(_003CModule_003E.smethod_3<string>(820858031));
		long num = 0L;
		using (List<KeyValuePair<string, string>>.Enumerator enumerator = cleanQuarantine.Moved.ToList().GetEnumerator())
		{
			string key = default;
			string value = default;
			string text = default;
			string text2 = default;
			while (true)
			{
				IL_0212:
				uint num3;
				if (enumerator.MoveNext())
				{
					while (true)
					{
						KeyValuePair<string, string> current = enumerator.Current;
						int num2 = 551091824;
						while (true)
						{
							switch ((num3 = (uint)(num2 ^ 0x7875891D)) % 8)
							{
							case 7u:
								break;
							case 5u:
								current.Deconstruct(out key, out value);
								num2 = ((int)num3 * -1318857327) ^ 0xF6B80E2;
								continue;
							case 4u:
								num2 = 997827059;
								continue;
							case 3u:
								goto IL_0092;
							case 2u:
								text = key;
								num2 = ((int)num3 * -2058565091) ^ 0x6DB0F7CF;
								continue;
							case 0u:
								goto IL_00c1;
							case 6u:
								goto end_IL_00e7;
							default:
								goto end_IL_0119;
							}
							if (!new DirectoryInfo(text2).Attributes.HasFlag(FileAttributes.ReparsePoint))
							{
								num2 = ((int)num3 * -654657909) ^ 0x565E5C61;
								continue;
							}
							goto IL_0212;
							IL_00c1:
							text2 = value;
							if (text2.StartsWith(text + _003CModule_003E.smethod_4<string>(-1803552058), StringComparison.OrdinalIgnoreCase))
							{
								num2 = 277960462;
								continue;
							}
							goto IL_0212;
							IL_0092:
							if (Directory.Exists(text2))
							{
								num2 = ((int)num3 * -1986745425) ^ 0x6FB837EF;
								continue;
							}
							goto IL_01d2;
							continue;
							end_IL_00e7:
							break;
						}
						continue;
						end_IL_0119:
						break;
					}
					IEnumerator<string> enumerator2 = Files(text2).GetEnumerator();
					try
					{
						while (enumerator2.MoveNext())
						{
							string current2 = enumerator2.Current;
							try
							{
								num += new FileInfo(current2).Length;
							}
							catch
							{
							}
						}
					}
					finally
					{
						if (enumerator2 != null)
						{
							while (true)
							{
								IL_019b:
								int num4 = 1026126505;
								while (true)
								{
									switch ((num3 = (uint)(num4 ^ 0x7875891D)) % 3)
									{
									case 1u:
										goto IL_0168;
									default:
										goto end_IL_017d;
									case 2u:
										break;
									case 0u:
										goto end_IL_017d;
									}
									goto IL_019b;
									IL_0168:
									enumerator2.Dispose();
									num4 = ((int)num3 * -1580507628) ^ 0x39C2558;
									continue;
									end_IL_017d:
									break;
								}
								break;
							}
						}
					}
					Directory.Delete(text2, recursive: true);
					goto IL_01ab;
				}
				int num5 = 1244572067;
				goto IL_01b0;
				IL_01ab:
				num5 = 612143748;
				goto IL_01b0;
				IL_01d2:
				cleanQuarantine.Moved.Remove(text);
				log(_003CModule_003E.smethod_6<string>(-1856825687) + Path.GetFileName(text) + _003CModule_003E.smethod_6<string>(277840562));
				num5 = 1194413570;
				goto IL_01b0;
				IL_01b0:
				switch ((num3 = (uint)(num5 ^ 0x7875891D)) % 4)
				{
				case 0u:
					break;
				default:
					goto end_IL_0212;
				case 1u:
					goto IL_01d2;
				case 3u:
					continue;
				case 2u:
					goto end_IL_0212;
				}
				goto IL_01ab;
				continue;
				end_IL_0212:
				break;
			}
		}
		SaveQuarantine(cleanQuarantine);
		return num;
	}

	public static string Human(long bytes)
	{
		if (bytes > 1048576L)
		{
			goto IL_012b;
		}
		goto IL_02b0;
		IL_012b:
		int num = -2120054345;
		goto IL_023e;
		IL_023e:
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler4 = default;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = default;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler3 = default;
		string result = default;
		while (true)
		{
			uint num2;
			switch ((num2 = (uint)(num ^ -1927853482)) % 20)
			{
			case 19u:
				defaultInterpolatedStringHandler4.AppendLiteral(_003CModule_003E.smethod_3<string>(-2143672863));
				num = -1506250051;
				continue;
			case 18u:
				num = (int)(num2 * 866974411) ^ -550753297;
				continue;
			case 17u:
				defaultInterpolatedStringHandler2.AppendFormatted(bytes);
				num = ((int)num2 * -386389645) ^ -2118257210;
				continue;
			case 16u:
				defaultInterpolatedStringHandler3.AppendFormatted((double)bytes / 1024.0 / 1024.0 / 1024.0, _003CModule_003E.smethod_6<string>(835699347));
				defaultInterpolatedStringHandler3.AppendLiteral(_003CModule_003E.smethod_3<string>(952334435));
				num = -243098411;
				continue;
			case 14u:
				defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(2, 1);
				num = -269919565;
				continue;
			case 13u:
			{
				int num3;
				int num4;
				if (bytes > 1073741824L)
				{
					num3 = 47361515;
					num4 = 47361515;
				}
				else
				{
					num3 = 440849805;
					num4 = 440849805;
				}
				num = num3 ^ (int)(num2 * 1493753541);
				continue;
			}
			case 12u:
				defaultInterpolatedStringHandler3 = new DefaultInterpolatedStringHandler(3, 1);
				num = -1884026250;
				continue;
			case 11u:
				result = defaultInterpolatedStringHandler4.ToStringAndClear();
				num = (int)((num2 * 1752118184) ^ 0x293B0FE0);
				continue;
			case 10u:
				break;
			case 9u:
				num = (int)(num2 * 530108904) ^ -934080323;
				continue;
			case 8u:
				num = ((int)num2 * -1275992097) ^ 0x59BF7E64;
				continue;
			case 7u:
				defaultInterpolatedStringHandler2.AppendLiteral(_003CModule_003E.smethod_6<string>(-1851797703));
				num = -1636697717;
				continue;
			case 6u:
				defaultInterpolatedStringHandler4 = new DefaultInterpolatedStringHandler(3, 1);
				num = -1167933361;
				continue;
			case 5u:
				defaultInterpolatedStringHandler4.AppendFormatted((double)bytes / 1024.0, _003CModule_003E.smethod_5<string>(880428612));
				num = -1711049039;
				continue;
			case 3u:
				result = defaultInterpolatedStringHandler3.ToStringAndClear();
				num = (int)(num2 * 1909500989) ^ -1990136244;
				continue;
			case 2u:
				num = (int)(num2 * 1727917505) ^ -1751376736;
				continue;
			case 1u:
				result = defaultInterpolatedStringHandler2.ToStringAndClear();
				num = ((int)num2 * -705268936) ^ -590290387;
				continue;
			case 0u:
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(3, 1);
				defaultInterpolatedStringHandler.AppendFormatted((double)bytes / 1024.0 / 1024.0, _003CModule_003E.smethod_4<string>(699336844));
				defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_4<string>(-251072886));
				result = defaultInterpolatedStringHandler.ToStringAndClear();
				num = -999195275;
				continue;
			}
			case 4u:
				goto IL_02b0;
			default:
				return result;
			}
			break;
		}
		goto IL_012b;
		IL_02b0:
		int num5;
		if (bytes <= 1024L)
		{
			num = -2090505550;
			num5 = -2090505550;
		}
		else
		{
			num = -1152089500;
			num5 = -1152089500;
		}
		goto IL_023e;
	}
}
