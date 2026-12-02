using System;
using System.Management;
using Microsoft.Win32;

namespace PanelLoop.Core.Tac;

public static class TacHostCheck
{
	private static HostCheck? _cached;

	private static DateTime _at;

	public static HostCheck Read(bool fresh = false)
	{
		if (!fresh)
		{
			while (true)
			{
				int num = -1548795517;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -1014683362)) % 5)
					{
					case 4u:
					{
						int num5;
						int num6;
						if (_cached != null)
						{
							num5 = 1332853320;
							num6 = 1332853320;
						}
						else
						{
							num5 = 2039389179;
							num6 = 2039389179;
						}
						num = num5 ^ ((int)num2 * -347860605);
						continue;
					}
					case 0u:
					{
						int num3;
						int num4;
						if (!(DateTime.Now - _at < TimeSpan.FromMinutes(2.0)))
						{
							num3 = -745806267;
							num4 = -745806267;
						}
						else
						{
							num3 = -511933204;
							num4 = -511933204;
						}
						num = num3 ^ (int)(num2 * 127841001);
						continue;
					}
					case 3u:
						break;
					case 2u:
						return _cached;
					default:
						goto end_IL_009e;
					}
					break;
				}
				continue;
				end_IL_009e:
				break;
			}
		}
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		try
		{
			ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher(_003CModule_003E.smethod_3<string>(643007429));
			try
			{
				ManagementObjectCollection.ManagementObjectEnumerator enumerator = managementObjectSearcher.Get().GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						ManagementObject managementObject;
						while (true)
						{
							managementObject = (ManagementObject)enumerator.Current;
							int num7 = -662241106;
							while (true)
							{
								uint num2;
								switch ((num2 = (uint)(num7 ^ -1014683362)) % 3)
								{
								case 2u:
									num7 = -1587820610;
									continue;
								case 1u:
									break;
								default:
									goto end_IL_00f9;
								}
								break;
							}
							continue;
							end_IL_00f9:
							break;
						}
						ManagementObject managementObject2 = managementObject;
						try
						{
							bool flag4 = flag;
							object obj = managementObject[_003CModule_003E.smethod_3<string>(840222035)];
							flag = flag4 | (obj is bool && (bool)obj);
						}
						finally
						{
							if (managementObject2 != null)
							{
								while (true)
								{
									IL_0176:
									int num8 = -365590711;
									while (true)
									{
										uint num2;
										switch ((num2 = (uint)(num8 ^ -1014683362)) % 3)
										{
										case 1u:
											goto IL_0143;
										default:
											goto end_IL_0158;
										case 0u:
											break;
										case 2u:
											goto end_IL_0158;
										}
										goto IL_0176;
										IL_0143:
										((IDisposable)managementObject2).Dispose();
										num8 = (int)((num2 * 1183039079) ^ 0x2FBFE32);
										continue;
										end_IL_0158:
										break;
									}
									break;
								}
							}
						}
					}
				}
				finally
				{
					if (enumerator != null)
					{
						while (true)
						{
							IL_01c5:
							int num9 = -1754626775;
							while (true)
							{
								uint num2;
								switch ((num2 = (uint)(num9 ^ -1014683362)) % 3)
								{
								case 1u:
									goto IL_0192;
								default:
									goto end_IL_01a7;
								case 2u:
									break;
								case 0u:
									goto end_IL_01a7;
								}
								goto IL_01c5;
								IL_0192:
								((IDisposable)enumerator).Dispose();
								num9 = (int)((num2 * 911599856) ^ 0x7D10BB50);
								continue;
								end_IL_01a7:
								break;
							}
							break;
						}
					}
				}
			}
			finally
			{
				if (managementObjectSearcher != null)
				{
					while (true)
					{
						IL_0208:
						int num10 = -1861651630;
						while (true)
						{
							uint num2;
							switch ((num2 = (uint)(num10 ^ -1014683362)) % 3)
							{
							case 1u:
								goto IL_01d5;
							default:
								goto end_IL_01ea;
							case 2u:
								break;
							case 0u:
								goto end_IL_01ea;
							}
							goto IL_0208;
							IL_01d5:
							((IDisposable)managementObjectSearcher).Dispose();
							num10 = ((int)num2 * -1224427927) ^ -2034207051;
							continue;
							end_IL_01ea:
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
		try
		{
			ManagementObjectSearcher managementObjectSearcher2 = new ManagementObjectSearcher(_003CModule_003E.smethod_4<string>(832039384), _003CModule_003E.smethod_6<string>(1364132545));
			try
			{
				ManagementObjectCollection.ManagementObjectEnumerator enumerator = managementObjectSearcher2.Get().GetEnumerator();
				try
				{
					int[] array = default;
					uint[] array2 = default;
					while (enumerator.MoveNext())
					{
						ManagementObject managementObject3;
						while (true)
						{
							managementObject3 = (ManagementObject)enumerator.Current;
							int num11 = -2057519007;
							while (true)
							{
								uint num2;
								switch ((num2 = (uint)(num11 ^ -1014683362)) % 3)
								{
								case 0u:
									num11 = -38188565;
									continue;
								case 1u:
									break;
								default:
									goto end_IL_0268;
								}
								break;
							}
							continue;
							end_IL_0268:
							break;
						}
						ManagementObject managementObject2 = managementObject3;
						try
						{
							flag2 |= Convert.ToInt32(managementObject3[_003CModule_003E.smethod_4<string>(182664375)] ?? ((object)0)) == 2;
							while (true)
							{
								IL_03ac:
								int num12 = -207881924;
								while (true)
								{
									uint num2;
									switch ((num2 = (uint)(num12 ^ -1014683362)) % 8)
									{
									case 7u:
										array = managementObject3[_003CModule_003E.smethod_2<string>(-210415521)] as int[];
										num12 = -1396787281;
										continue;
									case 6u:
									{
										int num15;
										int num16;
										if (array2 == null)
										{
											num15 = 507995073;
											num16 = 507995073;
										}
										else
										{
											num15 = 434586938;
											num16 = 434586938;
										}
										num12 = num15 ^ (int)(num2 * 1202191420);
										continue;
									}
									case 4u:
										flag3 |= array2.Contains(2u);
										num12 = ((int)num2 * -1575436936) ^ 0x6CAAA5B;
										continue;
									case 3u:
										flag3 |= array.Contains(2);
										num12 = (int)((num2 * 1327095087) ^ 0x2AB4474E);
										continue;
									case 2u:
										array2 = managementObject3[_003CModule_003E.smethod_5<string>(-424520575)] as uint[];
										num12 = -99975080;
										continue;
									case 1u:
									{
										int num13;
										int num14;
										if (array == null)
										{
											num13 = -1733660768;
											num14 = -1733660768;
										}
										else
										{
											num13 = -1494815202;
											num14 = -1494815202;
										}
										num12 = num13 ^ ((int)num2 * -979557173);
										continue;
									}
									default:
										goto end_IL_037a;
									case 0u:
										break;
									case 5u:
										goto end_IL_037a;
									}
									goto IL_03ac;
									continue;
									end_IL_037a:
									break;
								}
								break;
							}
						}
						finally
						{
							if (managementObject2 != null)
							{
								while (true)
								{
									IL_03ee:
									int num17 = -270541160;
									while (true)
									{
										uint num2;
										switch ((num2 = (uint)(num17 ^ -1014683362)) % 3)
										{
										case 2u:
											goto IL_03bb;
										default:
											goto end_IL_03d0;
										case 0u:
											break;
										case 1u:
											goto end_IL_03d0;
										}
										goto IL_03ee;
										IL_03bb:
										((IDisposable)managementObject2).Dispose();
										num17 = (int)(num2 * 1243739719) ^ -2056253819;
										continue;
										end_IL_03d0:
										break;
									}
									break;
								}
							}
						}
					}
				}
				finally
				{
					if (enumerator != null)
					{
						while (true)
						{
							IL_043d:
							int num18 = -1067472754;
							while (true)
							{
								uint num2;
								switch ((num2 = (uint)(num18 ^ -1014683362)) % 3)
								{
								case 2u:
									goto IL_040a;
								default:
									goto end_IL_041f;
								case 0u:
									break;
								case 1u:
									goto end_IL_041f;
								}
								goto IL_043d;
								IL_040a:
								((IDisposable)enumerator).Dispose();
								num18 = (int)(num2 * 1205001615) ^ -426722448;
								continue;
								end_IL_041f:
								break;
							}
							break;
						}
					}
				}
			}
			finally
			{
				if (managementObjectSearcher2 != null)
				{
					while (true)
					{
						IL_0480:
						int num19 = -1042580796;
						while (true)
						{
							uint num2;
							switch ((num2 = (uint)(num19 ^ -1014683362)) % 3)
							{
							case 1u:
								goto IL_044d;
							default:
								goto end_IL_0462;
							case 2u:
								break;
							case 0u:
								goto end_IL_0462;
							}
							goto IL_0480;
							IL_044d:
							((IDisposable)managementObjectSearcher2).Dispose();
							num19 = ((int)num2 * -1735713006) ^ 0x2B34D000;
							continue;
							end_IL_0462:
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
		TacVmEngine tacVmEngine = TacVmEngine.Unknown;
		bool engineSeenRunning = default;
		byte[] array3 = default;
		while (true)
		{
			int num20 = -1525820761;
			while (true)
			{
				int num27;
				uint num2;
				switch ((num2 = (uint)(num20 ^ -1014683362)) % 8)
				{
				case 7u:
					tacVmEngine = TacVmEngine.VirtualBox;
					num20 = (int)((num2 * 395553291) ^ 0x3E39F6C3);
					continue;
				case 6u:
				{
					int num29;
					if (TacEnvironment.AnyProcess(_003CModule_003E.smethod_4<string>(-926253753)))
					{
						num20 = -812588287;
						num29 = -812588287;
					}
					else
					{
						num20 = -1838582701;
						num29 = -1838582701;
					}
					continue;
				}
				case 3u:
				{
					int num28;
					if (TacEnvironment.AnyProcess(_003CModule_003E.smethod_4<string>(-1154794430)))
					{
						num20 = -1129724038;
						num28 = -1129724038;
					}
					else
					{
						num20 = -1892940440;
						num28 = -1892940440;
					}
					continue;
				}
				case 1u:
					engineSeenRunning = false;
					num20 = ((int)num2 * -1954499848) ^ 0xDB5592D;
					continue;
				case 2u:
					break;
				case 0u:
					engineSeenRunning = true;
					goto IL_06b1;
				case 4u:
					tacVmEngine = TacVmEngine.HyperV;
					engineSeenRunning = true;
					goto IL_06b1;
				default:
					{
						try
						{
							RegistryKey registryKey = Registry.CurrentUser.OpenSubKey(_003CModule_003E.smethod_4<string>(-1453367386));
							try
							{
								object? obj4;
								if (registryKey != null)
								{
									obj4 = registryKey.GetValue(_003CModule_003E.smethod_4<string>(1662649503));
									goto IL_05b1;
								}
								goto IL_0621;
								IL_0621:
								int num21 = -1150541402;
								goto IL_05f7;
								IL_05b1:
								array3 = obj4 as byte[];
								int num22;
								if (array3 != null)
								{
									num21 = -271696693;
									num22 = -271696693;
								}
								else
								{
									num21 = -372792980;
									num22 = -372792980;
								}
								goto IL_05f7;
								IL_05f7:
								while (true)
								{
									int num23;
									switch ((num2 = (uint)(num21 ^ -1014683362)) % 6)
									{
									case 5u:
									{
										int num24;
										int num25;
										if (array3.Length <= 0)
										{
											num24 = -2093198713;
											num25 = -2093198713;
										}
										else
										{
											num24 = -165213551;
											num25 = -165213551;
										}
										num21 = num24 ^ ((int)num2 * -1809907009);
										continue;
									}
									case 2u:
										break;
									case 1u:
										num23 = 1;
										goto IL_05d6;
									case 0u:
										if (array3[0] == 0)
										{
											num21 = ((int)num2 * -1773725734) ^ 0x1FD6AB35;
											continue;
										}
										num23 = 2;
										goto IL_05d6;
									default:
										goto end_IL_056d;
									case 3u:
										goto IL_0621;
									case 4u:
										goto end_IL_056d;
										IL_05d6:
										tacVmEngine = (TacVmEngine)num23;
										num21 = -372792980;
										continue;
									}
									break;
								}
								obj4 = null;
								goto IL_05b1;
								end_IL_056d:;
							}
							finally
							{
								if (registryKey != null)
								{
									while (true)
									{
										IL_0663:
										int num26 = -710955807;
										while (true)
										{
											switch ((num2 = (uint)(num26 ^ -1014683362)) % 3)
											{
											case 1u:
												goto IL_0630;
											default:
												goto end_IL_0645;
											case 0u:
												break;
											case 2u:
												goto end_IL_0645;
											}
											goto IL_0663;
											IL_0630:
											((IDisposable)registryKey).Dispose();
											num26 = (int)((num2 * 2110322211) ^ 0x19559597);
											continue;
											end_IL_0645:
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
						if ((tacVmEngine == TacVmEngine.Unknown) & flag)
						{
							goto IL_0678;
						}
						goto IL_06b1;
					}
					IL_06b1:
					_at = DateTime.Now;
					num27 = -515158458;
					goto IL_068f;
					IL_068f:
					while (true)
					{
						switch ((num2 = (uint)(num27 ^ -1014683362)) % 4)
						{
						case 3u:
							break;
						case 1u:
							tacVmEngine = TacVmEngine.HyperV;
							num27 = ((int)num2 * -848343944) ^ 0x176FD350;
							continue;
						case 2u:
							goto IL_06b1;
						default:
						{
							HostCheck hostCheck = new HostCheck
							{
								HypervisorOn = flag,
								MemoryIntegrityOn = flag3,
								VbsOn = flag2,
								Engine = tacVmEngine,
								EngineSeenRunning = engineSeenRunning
							};
							_cached = hostCheck;
							return hostCheck;
						}
						}
						break;
					}
					goto IL_0678;
					IL_0678:
					num27 = -233169317;
					goto IL_068f;
				}
				break;
			}
		}
	}
}
