using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text.Json;

namespace PanelLoop.Core.Features;

public static class TacCopyCheck
{
	[CompilerGenerated]
	private sealed class _003CLoaded_003Ed__7 : IEnumerable<string>, IEnumerable, IEnumerator<string>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private string _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		private string sharedRoot;

		public string _003C_003E3__sharedRoot;

		private IEnumerable<(string Name, string Location, bool Dynamic)> assemblies;

		public IEnumerable<(string Name, string Location, bool Dynamic)> _003C_003E3__assemblies;

		private string _003Croot_003E5__2;

		private IEnumerator<(string Name, string Location, bool Dynamic)> _003C_003E7__wrap2;

		string IEnumerator<string>.Current => _003C_003E2__current;

		object IEnumerator.Current => _003C_003E2__current;

		public _003CLoaded_003Ed__7(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
			_003C_003El__initialThreadId = Environment.CurrentManagedThreadId;
		}

		void IDisposable.Dispose()
		{
			int num = _003C_003E1__state;
			if (num != -3)
			{
				while (true)
				{
					int num2 = -748075033;
					while (true)
					{
						uint num3;
						switch ((num3 = (uint)(num2 ^ -1922964570)) % 3)
						{
						case 1u:
							break;
						case 2u:
							goto end_IL_001f;
						default:
							goto end_IL_003c;
						}
						if (num == 1)
						{
							num2 = ((int)num3 * -797296994) ^ 0x3B2EA1AE;
							continue;
						}
						goto IL_004d;
						continue;
						end_IL_001f:
						break;
					}
					continue;
					end_IL_003c:
					break;
				}
			}
			try
			{
			}
			finally
			{
				_003C_003Em__Finally1();
			}
			goto IL_004d;
			IL_004d:
			_003Croot_003E5__2 = null;
			_003C_003E7__wrap2 = null;
			_003C_003E1__state = -2;
		}

		private bool MoveNext()
		{
			bool result = default;
			try
			{
				int num = _003C_003E1__state;
				(string, string, bool) current = default;
				while (true)
				{
					IL_02b6:
					int num2 = -790964448;
					while (true)
					{
						uint num3;
						switch ((num3 = (uint)(num2 ^ -298017507)) % 18)
						{
						case 17u:
						{
							int num8;
							int num9;
							if (_003Croot_003E5__2.Length <= 0)
							{
								num8 = 1077910976;
								num9 = 1077910976;
							}
							else
							{
								num8 = 1703494571;
								num9 = 1703494571;
							}
							num2 = num8 ^ (int)(num3 * 941677896);
							continue;
						}
						case 16u:
							result = false;
							num2 = ((int)num3 * -1309729545) ^ 0x38F8429F;
							continue;
						case 15u:
						{
							int num13;
							if (_003C_003E7__wrap2.MoveNext())
							{
								num2 = -312148992;
								num13 = -312148992;
							}
							else
							{
								num2 = -1019804259;
								num13 = -1019804259;
							}
							continue;
						}
						case 13u:
						{
							int num14;
							int num15;
							if (num != 0)
							{
								num14 = 908924097;
								num15 = 908924097;
							}
							else
							{
								num14 = 121461943;
								num15 = 121461943;
							}
							num2 = num14 ^ ((int)num3 * -82290640);
							continue;
						}
						case 9u:
						{
							int num6;
							int num7;
							if (OwnAssemblies.Contains(current.Item1, StringComparer.OrdinalIgnoreCase))
							{
								num6 = -507107469;
								num7 = -507107469;
							}
							else
							{
								num6 = -1273934851;
								num7 = -1273934851;
							}
							num2 = num6 ^ ((int)num3 * -1041017797);
							continue;
						}
						case 8u:
							_003Croot_003E5__2 = ((sharedRoot.Length == 0) ? "" : (Path.TrimEndingDirectorySeparator(sharedRoot) + Path.DirectorySeparatorChar));
							_003C_003E7__wrap2 = assemblies.GetEnumerator();
							num2 = -66379068;
							continue;
						case 7u:
							_003C_003E1__state = -3;
							num2 = (int)((num3 * 805440345) ^ 0x5916C068);
							continue;
						case 6u:
						{
							int num10;
							int num11;
							if (num == 1)
							{
								num10 = -1394755674;
								num11 = -1394755674;
							}
							else
							{
								num10 = -310536043;
								num11 = -310536043;
							}
							num2 = num10 ^ (int)(num3 * 2089315061);
							continue;
						}
						case 5u:
							_003C_003E2__current = _003CModule_003E.smethod_5<string>(-532833115) + current.Item1 + _003CModule_003E.smethod_2<string>(-1946073500) + ((current.Item2.Length == 0) ? _003CModule_003E.smethod_2<string>(2135683561) : current.Item2);
							num2 = -2113160564;
							continue;
						case 4u:
							_003C_003E1__state = -1;
							num2 = -66313217;
							continue;
						case 3u:
							_003C_003E1__state = -3;
							num2 = -1534133444;
							continue;
						case 2u:
							num2 = ((int)num3 * -1609629069) ^ 0x31756AF0;
							continue;
						case 1u:
						{
							current = _003C_003E7__wrap2.Current;
							int num12;
							if (!current.Item3)
							{
								num2 = -521443360;
								num12 = -521443360;
							}
							else
							{
								num2 = -1534133444;
								num12 = -1534133444;
							}
							continue;
						}
						case 0u:
						{
							int num4;
							int num5;
							if (!current.Item2.StartsWith(_003Croot_003E5__2, StringComparison.OrdinalIgnoreCase))
							{
								num4 = -599500328;
								num5 = -599500328;
							}
							else
							{
								num4 = -1804522724;
								num5 = -1804522724;
							}
							num2 = num4 ^ (int)(num3 * 996679536);
							continue;
						}
						case 14u:
							break;
						case 10u:
							goto end_IL_025b;
						case 11u:
							_003C_003E1__state = 1;
							result = true;
							goto end_IL_025b;
						default:
							_003C_003Em__Finally1();
							_003C_003E7__wrap2 = null;
							result = false;
							goto end_IL_025b;
						}
						goto IL_02b6;
						continue;
						end_IL_025b:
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
			if (_003C_003E7__wrap2 == null)
			{
				return;
			}
			while (true)
			{
				int num = 730839564;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ 0x5520246B)) % 3)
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
					_003C_003E7__wrap2.Dispose();
					num = (int)(num2 * 1665466225) ^ -1151152895;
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
				goto IL_0083;
			}
			goto IL_00b5;
			IL_0083:
			int num = 1955460802;
			goto IL_0088;
			IL_0088:
			_003CLoaded_003Ed__7 obj = default;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x480F0549)) % 7)
				{
				case 5u:
					obj = this;
					num = (int)(num2 * 1076542952) ^ -1527430397;
					continue;
				case 3u:
				{
					int num3;
					int num4;
					if (_003C_003El__initialThreadId != Environment.CurrentManagedThreadId)
					{
						num3 = 1258828387;
						num4 = 1258828387;
					}
					else
					{
						num3 = 1099885883;
						num4 = 1099885883;
					}
					num = num3 ^ ((int)num2 * -942990781);
					continue;
				}
				case 2u:
					_003C_003E1__state = 0;
					num = ((int)num2 * -2014646953) ^ 0x7EC434E6;
					continue;
				case 1u:
					obj.assemblies = _003C_003E3__assemblies;
					obj.sharedRoot = _003C_003E3__sharedRoot;
					num = 254638060;
					continue;
				case 0u:
					break;
				case 6u:
					goto IL_00b5;
				default:
					return obj;
				}
				break;
			}
			goto IL_0083;
			IL_00b5:
			obj = new _003CLoaded_003Ed__7(0);
			num = 1934634131;
			goto IL_0088;
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<string>)this).GetEnumerator();
		}
	}

	[CompilerGenerated]
	private sealed class _003CStartupHooks_003Ed__5 : IEnumerable<string>, IEnumerable, IEnumerator<string>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private string _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		private string environment;

		public string _003C_003E3__environment;

		private string appContext;

		public string _003C_003E3__appContext;

		private string runtimeConfigJson;

		public string _003C_003E3__runtimeConfigJson;

		string IEnumerator<string>.Current => _003C_003E2__current;

		object IEnumerator.Current => _003C_003E2__current;

		public _003CStartupHooks_003Ed__5(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
			_003C_003El__initialThreadId = Environment.CurrentManagedThreadId;
		}

		void IDisposable.Dispose()
		{
			_003C_003E1__state = -2;
		}

		private bool MoveNext()
		{
			int num = _003C_003E1__state;
			while (true)
			{
				int num2 = 1421363261;
				while (true)
				{
					uint num3;
					int num6;
					switch ((num3 = (uint)(num2 ^ 0x11202453)) % 17)
					{
					case 16u:
					{
						int num7;
						if (string.IsNullOrWhiteSpace(appContext))
						{
							num2 = 509446011;
							num7 = 509446011;
						}
						else
						{
							num2 = 1067290412;
							num7 = 1067290412;
						}
						continue;
					}
					case 14u:
						switch (num)
						{
						case 0:
							goto IL_005d;
						case 1:
							goto IL_008d;
						case 2:
							goto IL_009e;
						case 3:
							goto IL_00af;
						}
						num2 = ((int)num3 * -305516140) ^ -934458216;
						continue;
					case 1u:
						goto IL_005d;
					case 7u:
						goto IL_008d;
					case 10u:
						goto IL_009e;
					case 8u:
						goto IL_00af;
					case 12u:
						_003C_003E1__state = 1;
						num2 = (int)((num3 * 1822879715) ^ 0x5E14A872);
						continue;
					case 11u:
						_003C_003E2__current = _003CModule_003E.smethod_3<string>(-1943195207);
						_003C_003E1__state = 3;
						num2 = 905080576;
						continue;
					case 5u:
						_003C_003E2__current = _003CModule_003E.smethod_3<string>(323248385);
						num2 = 971194168;
						continue;
					case 3u:
					{
						int num5;
						if (runtimeConfigJson == null)
						{
							num2 = 320906257;
							num5 = 320906257;
						}
						else
						{
							num2 = 1580329497;
							num5 = 1580329497;
						}
						continue;
					}
					case 2u:
					{
						int num4;
						if (!runtimeConfigJson.Contains(_003CModule_003E.smethod_2<string>(-530994084), StringComparison.OrdinalIgnoreCase))
						{
							num2 = 320906257;
							num4 = 320906257;
						}
						else
						{
							num2 = 507499279;
							num4 = 507499279;
						}
						continue;
					}
					case 15u:
						break;
					case 0u:
						return true;
					case 4u:
						return false;
					case 6u:
						_003C_003E2__current = _003CModule_003E.smethod_5<string>(219803479);
						_003C_003E1__state = 2;
						return true;
					default:
						return false;
					case 13u:
						{
							return true;
						}
						IL_009e:
						_003C_003E1__state = -1;
						num2 = 509446011;
						continue;
						IL_008d:
						_003C_003E1__state = -1;
						num2 = 1514415689;
						continue;
						IL_005d:
						_003C_003E1__state = -1;
						if (string.IsNullOrWhiteSpace(environment))
						{
							num2 = 1514415689;
							num6 = 1514415689;
						}
						else
						{
							num2 = 702975354;
							num6 = 702975354;
						}
						continue;
						IL_00af:
						_003C_003E1__state = -1;
						num2 = 320906257;
						continue;
					}
					break;
				}
			}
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

		IEnumerator<string> IEnumerable<string>.GetEnumerator()
		{
			if (_003C_003E1__state == -2)
			{
				goto IL_000d;
			}
			goto IL_00a7;
			IL_000d:
			int num = -875278637;
			goto IL_007a;
			IL_007a:
			_003CStartupHooks_003Ed__5 obj = default;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -770851535)) % 7)
				{
				case 6u:
					break;
				case 5u:
				{
					int num3;
					int num4;
					if (_003C_003El__initialThreadId != Environment.CurrentManagedThreadId)
					{
						num3 = -229215563;
						num4 = -229215563;
					}
					else
					{
						num3 = -1311896530;
						num4 = -1311896530;
					}
					num = num3 ^ ((int)num2 * -722425180);
					continue;
				}
				case 3u:
					obj.environment = _003C_003E3__environment;
					num = -122401341;
					continue;
				case 2u:
					num = ((int)num2 * -360879057) ^ 0xBBF8AC;
					continue;
				case 1u:
					_003C_003E1__state = 0;
					obj = this;
					num = ((int)num2 * -1416949939) ^ -1238400680;
					continue;
				case 0u:
					goto IL_00a7;
				default:
					obj.appContext = _003C_003E3__appContext;
					obj.runtimeConfigJson = _003C_003E3__runtimeConfigJson;
					return obj;
				}
				break;
			}
			goto IL_000d;
			IL_00a7:
			obj = new _003CStartupHooks_003Ed__5(0);
			num = -393553614;
			goto IL_007a;
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<string>)this).GetEnumerator();
		}
	}

	public static readonly string[] ShippedLibraries = new string[5]
	{
		_003CModule_003E.smethod_4<string>(-765291349),
		_003CModule_003E.smethod_3<string>(1791472995),
		_003CModule_003E.smethod_5<string>(-1841041760),
		_003CModule_003E.smethod_3<string>(2074778444),
		_003CModule_003E.smethod_6<string>(-727261360)
	};

	public static readonly string[] ShippedDlls;

	public static readonly string[] OwnAssemblies;

	public static IEnumerable<string> DepsFile(string json)
	{
		SortedSet<string> sortedSet = new SortedSet<string>(StringComparer.OrdinalIgnoreCase);
		try
		{
			JsonDocument jsonDocument = JsonDocument.Parse(json);
			try
			{
				JsonElement rootElement = jsonDocument.RootElement;
				JsonElement value = default;
				JsonElement.ObjectEnumerator objectEnumerator = default;
				JsonProperty current = default;
				JsonElement value2 = default;
				JsonElement.ObjectEnumerator objectEnumerator3 = default;
				while (true)
				{
					IL_0082:
					int num = -1059538012;
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)(num ^ -966309611)) % 4)
						{
						case 3u:
							if (value.ValueKind == JsonValueKind.Object)
							{
								num = ((int)num2 * -67308309) ^ 0x32FFE2BA;
								continue;
							}
							goto IL_0130;
						case 1u:
							if (rootElement.TryGetProperty(_003CModule_003E.smethod_3<string>(810080244), out value))
							{
								num = -647445618;
								continue;
							}
							goto IL_0130;
						case 0u:
							break;
						default:
							{
								objectEnumerator = value.EnumerateObject();
								using (JsonElement.ObjectEnumerator objectEnumerator2 = objectEnumerator.GetEnumerator())
								{
									while (true)
									{
										IL_0115:
										int num3;
										int num4;
										if (!objectEnumerator2.MoveNext())
										{
											num3 = -1262047320;
											num4 = -1262047320;
										}
										else
										{
											num3 = -1886281947;
											num4 = -1886281947;
										}
										while (true)
										{
											switch ((num2 = (uint)(num3 ^ -966309611)) % 5)
											{
											case 2u:
												num3 = -1886281947;
												continue;
											case 1u:
												current = objectEnumerator2.Current;
												num3 = -751249305;
												continue;
											case 0u:
												sortedSet.Add(LibraryName(current.Name));
												num3 = (int)(num2 * 1795379632) ^ -350704126;
												continue;
											default:
												goto end_IL_00e3;
											case 3u:
												break;
											case 4u:
												goto end_IL_00e3;
											}
											goto IL_0115;
											continue;
											end_IL_00e3:
											break;
										}
										break;
									}
								}
								goto IL_0130;
							}
							IL_0130:
							rootElement = jsonDocument.RootElement;
							while (true)
							{
								IL_01b3:
								int num5 = -524852171;
								while (true)
								{
									switch ((num2 = (uint)(num5 ^ -966309611)) % 5)
									{
									case 4u:
										if (value2.ValueKind == JsonValueKind.Object)
										{
											num5 = ((int)num2 * -1344651553) ^ -1077155368;
											continue;
										}
										goto end_IL_018d;
									case 3u:
										if (rootElement.TryGetProperty(_003CModule_003E.smethod_6<string>(-13782510), out value2))
										{
											num5 = -666758136;
											continue;
										}
										goto end_IL_018d;
									case 1u:
										objectEnumerator = value2.EnumerateObject();
										num5 = ((int)num2 * -640076344) ^ -1692098019;
										continue;
									case 2u:
										break;
									default:
									{
										using (JsonElement.ObjectEnumerator objectEnumerator2 = objectEnumerator.GetEnumerator())
										{
											while (objectEnumerator2.MoveNext())
											{
												while (true)
												{
													JsonProperty current2 = objectEnumerator2.Current;
													int num6 = -1937520816;
													while (true)
													{
														switch ((num2 = (uint)(num6 ^ -966309611)) % 7)
														{
														case 6u:
															break;
														case 5u:
															rootElement = current2.Value;
															num6 = (int)(num2 * 1433256132) ^ -1552324785;
															continue;
														case 3u:
															num6 = -158854410;
															continue;
														case 2u:
															rootElement = current2.Value;
															num6 = ((int)num2 * -102596382) ^ 0x77ECE45E;
															continue;
														case 1u:
															objectEnumerator3 = rootElement.EnumerateObject();
															num6 = ((int)num2 * -301549355) ^ 0x31EBE736;
															continue;
														case 4u:
															goto end_IL_0236;
														default:
															goto IL_0274;
														}
														if (rootElement.ValueKind != JsonValueKind.Object)
														{
															goto end_IL_0264;
														}
														num6 = ((int)num2 * -27843009) ^ 0x6E1D35FD;
														continue;
														IL_0274:
														using (JsonElement.ObjectEnumerator objectEnumerator4 = objectEnumerator3.GetEnumerator())
														{
															while (true)
															{
																IL_02e3:
																int num7;
																int num8;
																if (objectEnumerator4.MoveNext())
																{
																	num7 = -522496006;
																	num8 = -522496006;
																}
																else
																{
																	num7 = -3108709;
																	num8 = -3108709;
																}
																while (true)
																{
																	switch ((num2 = (uint)(num7 ^ -966309611)) % 4)
																	{
																	case 3u:
																		sortedSet.Add(LibraryName(objectEnumerator4.Current.Name));
																		num7 = -1826133888;
																		continue;
																	case 0u:
																		num7 = -522496006;
																		continue;
																	default:
																		goto end_IL_02b5;
																	case 1u:
																		break;
																	case 2u:
																		goto end_IL_02b5;
																	}
																	goto IL_02e3;
																	continue;
																	end_IL_02b5:
																	break;
																}
																break;
															}
														}
														goto end_IL_0264;
														continue;
														end_IL_0236:
														break;
													}
													continue;
													end_IL_0264:
													break;
												}
											}
										}
										goto end_IL_018d;
									}
									}
									goto IL_01b3;
									continue;
									end_IL_018d:
									break;
								}
								break;
							}
							goto end_IL_0060;
						}
						goto IL_0082;
						continue;
						end_IL_0060:
						break;
					}
					break;
				}
			}
			finally
			{
				if (jsonDocument != null)
				{
					while (true)
					{
						IL_0353:
						int num9 = -1640909141;
						while (true)
						{
							uint num2;
							switch ((num2 = (uint)(num9 ^ -966309611)) % 3)
							{
							case 1u:
								goto IL_0321;
							default:
								goto end_IL_0335;
							case 0u:
								break;
							case 2u:
								goto end_IL_0335;
							}
							goto IL_0353;
							IL_0321:
							((IDisposable)jsonDocument).Dispose();
							num9 = ((int)num2 * -360184598) ^ 0x4E40EA51;
							continue;
							end_IL_0335:
							break;
						}
						break;
					}
				}
			}
		}
		catch (JsonException)
		{
			return new string[1] { _003CModule_003E.smethod_2<string>(1143925200) };
		}
		return from n in sortedSet
			where !ShippedLibraries.Contains(n, StringComparer.OrdinalIgnoreCase)
			select _003CModule_003E.smethod_4<string>(1074092612) + n + _003CModule_003E.smethod_5<string>(-812490802);
	}

	private static string LibraryName(string key)
	{
		int num = key.LastIndexOf('/');
		if (num <= 0)
		{
			return key;
		}
		return key.Substring(0, num);
	}

	[IteratorStateMachine(typeof(_003CStartupHooks_003Ed__5))]
	public static IEnumerable<string> StartupHooks(string? environment, string? appContext, string? runtimeConfigJson)
	{
		//yield-return decompiler failed: Unable to find new state assignment for yield return
		return new _003CStartupHooks_003Ed__5(-2)
		{
			_003C_003E3__environment = environment,
			_003C_003E3__appContext = appContext,
			_003C_003E3__runtimeConfigJson = runtimeConfigJson
		};
	}

	public static IEnumerable<string> FolderDlls(IEnumerable<(string Name, bool Managed)> dlls)
	{
		return from d in dlls
			where d.Managed && !ShippedDlls.Contains(d.Name, StringComparer.OrdinalIgnoreCase)
			select _003CModule_003E.smethod_5<string>(-998929260) + d.Name;
	}

	[IteratorStateMachine(typeof(_003CLoaded_003Ed__7))]
	public static IEnumerable<string> Loaded(IEnumerable<(string Name, string Location, bool Dynamic)> assemblies, string sharedRoot)
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new _003CLoaded_003Ed__7(-2)
		{
			_003C_003E3__assemblies = assemblies,
			_003C_003E3__sharedRoot = sharedRoot
		};
	}

	public static List<string> Run()
	{
		List<string> list = new List<string>();
		string path2 = default;
		string baseDirectory = default;
		string fileNameWithoutExtension = default;
		while (true)
		{
			int num = 1225567348;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x4086D5D)) % 4)
				{
				case 2u:
					path2 = Path.Combine(baseDirectory, fileNameWithoutExtension + _003CModule_003E.smethod_5<string>(955535110));
					num = 1732802509;
					continue;
				case 1u:
					baseDirectory = AppContext.BaseDirectory;
					fileNameWithoutExtension = Path.GetFileNameWithoutExtension(Environment.ProcessPath ?? _003CModule_003E.smethod_3<string>(744342042));
					num = 1065754831;
					continue;
				case 3u:
					break;
				default:
				{
					string path = Path.Combine(baseDirectory, fileNameWithoutExtension + _003CModule_003E.smethod_2<string>(2027528736));
					try
					{
						if (File.Exists(path2))
						{
							while (true)
							{
								IL_00d2:
								int num3 = 1302644941;
								while (true)
								{
									switch ((num2 = (uint)(num3 ^ 0x4086D5D)) % 3)
									{
									case 2u:
										goto IL_0095;
									default:
										goto end_IL_00b4;
									case 0u:
										break;
									case 1u:
										goto end_IL_00b4;
									}
									goto IL_00d2;
									IL_0095:
									list.AddRange(DepsFile(File.ReadAllText(path2)));
									num3 = ((int)num2 * -31402039) ^ 0x523D8C93;
									continue;
									end_IL_00b4:
									break;
								}
								break;
							}
						}
					}
					catch (IOException)
					{
					}
					string runtimeConfigJson = null;
					try
					{
						if (File.Exists(path))
						{
							while (true)
							{
								IL_0121:
								int num4 = 936759113;
								while (true)
								{
									switch ((num2 = (uint)(num4 ^ 0x4086D5D)) % 3)
									{
									case 1u:
										goto IL_00ec;
									default:
										goto end_IL_0103;
									case 2u:
										break;
									case 0u:
										goto end_IL_0103;
									}
									goto IL_0121;
									IL_00ec:
									runtimeConfigJson = File.ReadAllText(path);
									num4 = (int)((num2 * 1379069896) ^ 0x2BA441CB);
									continue;
									end_IL_0103:
									break;
								}
								break;
							}
						}
					}
					catch (IOException)
					{
					}
					list.AddRange(StartupHooks(Environment.GetEnvironmentVariable(_003CModule_003E.smethod_3<string>(-1173057899)), AppContext.GetData(_003CModule_003E.smethod_4<string>(-7175274)) as string, runtimeConfigJson));
					list.AddRange(TacRuntimeInspection.Findings());
					try
					{
						list.AddRange(FolderDlls(from f in Directory.GetFiles(baseDirectory, _003CModule_003E.smethod_2<string>(-1170624789))
							select (Path.GetFileName(f), IsManaged(f))));
					}
					catch (Exception ex3) when ((ex3 is IOException || ex3 is UnauthorizedAccessException) ? true : false)
					{
					}
					list.AddRange(RunLoaded());
					return list;
				}
				}
				break;
			}
		}
	}

	public static List<string> RunLoaded()
	{
		return Loaded(from a in AppDomain.CurrentDomain.GetAssemblies()
			select (a.GetName().Name ?? "", a.IsDynamic ? "" : SafeLocation(a), IsDynamic: a.IsDynamic), SharedRoot()).ToList();
	}

	private static string SharedRoot()
	{
		string result = default;
		try
		{
			result = Path.GetDirectoryName(Path.GetDirectoryName(Path.TrimEndingDirectorySeparator(RuntimeEnvironment.GetRuntimeDirectory()))) ?? "";
		}
		catch
		{
			while (true)
			{
				IL_0053:
				int num = 556152564;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ 0x1B3C9EB4)) % 3)
					{
					case 1u:
						goto IL_0023;
					default:
						goto end_IL_0036;
					case 0u:
						break;
					case 2u:
						goto end_IL_0036;
					}
					goto IL_0053;
					IL_0023:
					result = "";
					num = ((int)num2 * -1119373309) ^ -824751776;
					continue;
					end_IL_0036:
					break;
				}
				break;
			}
		}
		return result;
	}

	private static string SafeLocation(Assembly a)
	{
		string result = default;
		try
		{
			result = a.Location;
		}
		catch
		{
			while (true)
			{
				IL_003c:
				int num = -250550631;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -864328160)) % 3)
					{
					case 1u:
						goto IL_000c;
					default:
						goto end_IL_001f;
					case 2u:
						break;
					case 0u:
						goto end_IL_001f;
					}
					goto IL_003c;
					IL_000c:
					result = "";
					num = ((int)num2 * -552045558) ^ -1002182550;
					continue;
					end_IL_001f:
					break;
				}
				break;
			}
		}
		return result;
	}

	private static bool IsManaged(string path)
	{
		bool result = default;
		try
		{
			AssemblyName.GetAssemblyName(path);
			while (true)
			{
				IL_0035:
				int num = -1283457038;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -447234531)) % 3)
					{
					case 1u:
						goto IL_0009;
					default:
						goto end_IL_0018;
					case 0u:
						break;
					case 2u:
						goto end_IL_0018;
					}
					goto IL_0035;
					IL_0009:
					result = true;
					num = (int)(num2 * 1021498896) ^ -698463613;
					continue;
					end_IL_0018:
					break;
				}
				break;
			}
		}
		catch
		{
			result = false;
		}
		return result;
	}

	static TacCopyCheck()
	{
		while (true)
		{
			int num = 843434757;
			while (true)
			{
				switch ((uint)(num ^ 0xFEEAB99) % 3u)
				{
				case 1u:
					goto IL_0051;
				default:
					return;
				case 2u:
					break;
				case 0u:
					return;
				}
				break;
				IL_0051:
				ShippedDlls = new string[7]
				{
					_003CModule_003E.smethod_6<string>(1683944009),
					_003CModule_003E.smethod_2<string>(2014761114),
					_003CModule_003E.smethod_2<string>(948709939),
					_003CModule_003E.smethod_3<string>(-941449815),
					_003CModule_003E.smethod_5<string>(1704428381),
					_003CModule_003E.smethod_2<string>(126631595),
					_003CModule_003E.smethod_6<string>(629057125)
				};
				OwnAssemblies = new string[5]
				{
					_003CModule_003E.smethod_6<string>(-541225952),
					_003CModule_003E.smethod_6<string>(-264934271),
					_003CModule_003E.smethod_2<string>(779029922),
					_003CModule_003E.smethod_3<string>(2074778444),
					_003CModule_003E.smethod_2<string>(491526873)
				};
				num = 1426315740;
			}
		}
	}
}
