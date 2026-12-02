using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace PanelLoop.Core.Tac;

internal sealed class TacMonitorCopy : IDisposable
{
	private struct Box
	{
		public uint Left;

		public uint Top;

		public uint Front;

		public uint Right;

		public uint Bottom;

		public uint Back;
	}

	private struct Mapped
	{
		public nint Data;

		public uint RowPitch;

		public uint DepthPitch;
	}

	private struct Tex2DDesc
	{
		public uint Width;

		public uint Height;

		public uint MipLevels;

		public uint ArraySize;

		public int Format;

		public uint SampleCount;

		public uint SampleQuality;

		public int Usage;

		public uint BindFlags;

		public uint CpuAccess;

		public uint MiscFlags;
	}

	[UnmanagedFunctionPointer(CallingConvention.StdCall)]
	private delegate int EnumObj(nint self, uint index, out nint obj);

	[UnmanagedFunctionPointer(CallingConvention.StdCall)]
	private delegate int GetDescFn(nint self, nint desc);

	[UnmanagedFunctionPointer(CallingConvention.StdCall)]
	private delegate int DuplicateFn(nint self, nint device, out nint dupl);

	[UnmanagedFunctionPointer(CallingConvention.StdCall)]
	private delegate int AcquireFn(nint self, uint timeoutMs, nint info, out nint resource);

	[UnmanagedFunctionPointer(CallingConvention.StdCall)]
	private delegate int ReleaseFrameFn(nint self);

	[UnmanagedFunctionPointer(CallingConvention.StdCall)]
	private delegate int CreateTex2DFn(nint self, ref Tex2DDesc desc, nint init, out nint tex);

	[UnmanagedFunctionPointer(CallingConvention.StdCall)]
	private delegate void CopyRegionFn(nint self, nint dst, uint dstSub, uint x, uint y, uint z, nint src, uint srcSub, ref Box box);

	[UnmanagedFunctionPointer(CallingConvention.StdCall)]
	private delegate int MapFn(nint self, nint res, uint sub, int type, uint flags, out Mapped mapped);

	[UnmanagedFunctionPointer(CallingConvention.StdCall)]
	private delegate void UnmapFn(nint self, nint res, uint sub);

	private nint _device;

	private nint _context;

	private nint _output1;

	private nint _dupl;

	private readonly Dictionary<(int W, int H), nint> _staging = new Dictionary<(int, int), nint>();

	public int Left { get; private set; }

	public int Top { get; private set; }

	public int Width { get; private set; }

	public int Height { get; private set; }

	public string Name { get; private set; } = "";

	public static TacMonitorCopy? For(int x, int y, out string why)
	{
		why = "";
		Guid riid = default;
		nint factory = default;
		nint obj2 = default;
		nint obj = default;
		int num12 = default;
		int num9 = default;
		int num20 = default;
		int num15 = default;
		TacMonitorCopy tacMonitorCopy = default;
		string name = default;
		TacMonitorCopy result = default;
		while (true)
		{
			int num = -1039643993;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -185961152)) % 6)
				{
				case 4u:
				{
					int num25;
					int num26;
					if (CreateDXGIFactory1(ref riid, out factory) >= 0)
					{
						num25 = -2043095891;
						num26 = -2043095891;
					}
					else
					{
						num25 = -406178930;
						num26 = -406178930;
					}
					num = num25 ^ ((int)num2 * -88497890);
					continue;
				}
				case 1u:
					riid = new Guid(_003CModule_003E.smethod_3<string>(647473412));
					num = -307990916;
					continue;
				case 0u:
					why = _003CModule_003E.smethod_6<string>(379884876);
					num = -935328064;
					continue;
				case 3u:
					break;
				case 2u:
					return null;
				default:
					{
						try
						{
							uint num3 = 0u;
							while (true)
							{
								IL_0391:
								int num4 = -1815246747;
								while (true)
								{
									switch ((num2 = (uint)(num4 ^ -185961152)) % 4)
									{
									default:
										try
										{
											uint num5 = 0u;
											while (true)
											{
												IL_00a2:
												int num6 = -1078141609;
												while (true)
												{
													switch ((num2 = (uint)(num6 ^ -185961152)) % 4)
													{
													case 2u:
														break;
													case 3u:
													{
														int num23;
														if (Fn<EnumObj>(obj2, 7)(obj2, num5, out obj) < 0)
														{
															num6 = -885420728;
															num23 = -885420728;
														}
														else
														{
															num6 = -871259131;
															num23 = -871259131;
														}
														continue;
													}
													default:
														try
														{
															nint num7 = Marshal.AllocHGlobal(128);
															try
															{
																if (Fn<GetDescFn>(obj, 7)(obj, num7) < 0)
																{
																	goto IL_011a;
																}
																goto IL_02dc;
																IL_011a:
																int num8 = -969655428;
																goto IL_028d;
																IL_028d:
																while (true)
																{
																	switch ((num2 = (uint)(num8 ^ -185961152)) % 15)
																	{
																	case 14u:
																		break;
																	case 11u:
																	{
																		int num13;
																		int num14;
																		if (x < num12)
																		{
																			num13 = -155775892;
																			num14 = -155775892;
																		}
																		else
																		{
																			num13 = -121120607;
																			num14 = -121120607;
																		}
																		num8 = num13 ^ ((int)num2 * -5553780);
																		continue;
																	}
																	case 10u:
																		num9 = Marshal.ReadInt32(num7, 76);
																		num8 = (int)((num2 * 1468066883) ^ 0x7B3B66C4);
																		continue;
																	case 9u:
																	{
																		int num21;
																		int num22;
																		if (x < num20)
																		{
																			num21 = -307528010;
																			num22 = -307528010;
																		}
																		else
																		{
																			num21 = -1162827145;
																			num22 = -1162827145;
																		}
																		num8 = num21 ^ ((int)num2 * -2069584197);
																		continue;
																	}
																	case 7u:
																		num15 = Marshal.ReadInt32(num7, 68);
																		num20 = Marshal.ReadInt32(num7, 72);
																		num8 = (int)((num2 * 1260292568) ^ 0x603EE2A0);
																		continue;
																	case 6u:
																		tacMonitorCopy = new TacMonitorCopy
																		{
																			Left = num12,
																			Top = num15,
																			Width = num20 - num12,
																			Height = num9 - num15,
																			Name = name
																		};
																		num8 = -1393277252;
																		continue;
																	case 4u:
																	{
																		int num16;
																		int num17;
																		if (y < num15)
																		{
																			num16 = -371945383;
																			num17 = -371945383;
																		}
																		else
																		{
																			num16 = -960079017;
																			num17 = -960079017;
																		}
																		num8 = num16 ^ (int)(num2 * 1330646985);
																		continue;
																	}
																	case 3u:
																		result = tacMonitorCopy;
																		num8 = (int)((num2 * 1723358045) ^ 0x10E84B96);
																		continue;
																	case 1u:
																	{
																		int num18;
																		int num19;
																		if (!tacMonitorCopy.Open(obj2, obj, out why))
																		{
																			num18 = -721813440;
																			num19 = -721813440;
																		}
																		else
																		{
																			num18 = -647846566;
																			num19 = -647846566;
																		}
																		num8 = num18 ^ ((int)num2 * -178507135);
																		continue;
																	}
																	case 0u:
																	{
																		int num10;
																		int num11;
																		if (y < num9)
																		{
																			num10 = -1018241160;
																			num11 = -1018241160;
																		}
																		else
																		{
																			num10 = -529580620;
																			num11 = -529580620;
																		}
																		num8 = num10 ^ ((int)num2 * -985207068);
																		continue;
																	}
																	case 12u:
																		goto IL_02dc;
																	default:
																		tacMonitorCopy.Dispose();
																		result = null;
																		goto IL_03b0;
																	case 5u:
																		goto end_IL_0103;
																	case 13u:
																		goto end_IL_0103;
																	case 8u:
																		goto IL_03b0;
																	}
																	break;
																}
																goto IL_011a;
																IL_02dc:
																name = Marshal.PtrToStringUni(num7, 32).TrimEnd('\0');
																num12 = Marshal.ReadInt32(num7, 64);
																num8 = -1530215521;
																goto IL_028d;
																end_IL_0103:;
															}
															finally
															{
																Marshal.FreeHGlobal(num7);
															}
														}
														finally
														{
															Marshal.Release(obj);
														}
														num5++;
														goto case 3u;
													case 0u:
														goto end_IL_00a7;
													}
													goto IL_00a2;
													continue;
													end_IL_00a7:
													break;
												}
												break;
											}
										}
										finally
										{
											Marshal.Release(obj2);
										}
										num3++;
										goto case 1u;
									case 1u:
									{
										int num24;
										if (Fn<EnumObj>(factory, 12)(factory, num3, out obj2) < 0)
										{
											num4 = -1143674796;
											num24 = -1143674796;
										}
										else
										{
											num4 = -1145635574;
											num24 = -1145635574;
										}
										continue;
									}
									case 3u:
										break;
									case 0u:
										goto end_IL_036c;
									}
									goto IL_0391;
									continue;
									end_IL_036c:
									break;
								}
								break;
							}
						}
						finally
						{
							Marshal.Release(factory);
						}
						why = _003CModule_003E.smethod_5<string>(-1372410060);
						return null;
					}
					IL_03b0:
					return result;
				}
				break;
			}
		}
	}

	private bool Open(nint adapter, nint output, out string why)
	{
		int num = D3D11CreateDevice(adapter, 0, IntPtr.Zero, 0u, IntPtr.Zero, 0u, 7u, out _device, out var _, out _context);
		Guid iid = default;
		while (true)
		{
			int num2 = 983408063;
			while (true)
			{
				uint num3;
				switch ((num3 = (uint)(num2 ^ 0x777CC402)) % 9)
				{
				case 8u:
					iid = new Guid(_003CModule_003E.smethod_4<string>(-1731667636));
					num2 = 1975187331;
					continue;
				case 6u:
				{
					int num6;
					int num7;
					if (num >= 0)
					{
						num6 = -1264402963;
						num7 = -1264402963;
					}
					else
					{
						num6 = -742081433;
						num7 = -742081433;
					}
					num2 = num6 ^ ((int)num3 * -1139242996);
					continue;
				}
				case 5u:
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(20, 1);
					defaultInterpolatedStringHandler2.AppendLiteral(_003CModule_003E.smethod_3<string>(-70966531));
					defaultInterpolatedStringHandler2.AppendFormatted(num, _003CModule_003E.smethod_4<string>(-781257906));
					why = defaultInterpolatedStringHandler2.ToStringAndClear();
					num2 = 977220395;
					continue;
				}
				case 2u:
					num = Marshal.QueryInterface(output, in iid, out _output1);
					num2 = (int)(num3 * 665549501) ^ -1353503681;
					continue;
				case 1u:
				{
					int num4;
					int num5;
					if (num >= 0)
					{
						num4 = -680462515;
						num5 = -680462515;
					}
					else
					{
						num4 = -419052784;
						num5 = -419052784;
					}
					num2 = num4 ^ ((int)num3 * -557809842);
					continue;
				}
				case 4u:
					break;
				case 0u:
					return false;
				default:
					return Reopen(out why);
				case 7u:
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(15, 1);
					defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_5<string>(678412978));
					defaultInterpolatedStringHandler.AppendFormatted(num, _003CModule_003E.smethod_2<string>(-1474781372));
					why = defaultInterpolatedStringHandler.ToStringAndClear();
					return false;
				}
				}
				break;
			}
		}
	}

	private bool Reopen(out string why)
	{
		why = "";
		int num3 = default;
		while (true)
		{
			int num = -1651865695;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -1260958100)) % 8)
				{
				case 7u:
					Marshal.Release(_dupl);
					num = ((int)num2 * -388829247) ^ -1004272915;
					continue;
				case 6u:
					_dupl = IntPtr.Zero;
					num = (int)((num2 * 225868604) ^ 0x869EDF0);
					continue;
				case 5u:
				{
					int num6;
					int num7;
					if (_dupl != IntPtr.Zero)
					{
						num6 = -122041981;
						num7 = -122041981;
					}
					else
					{
						num6 = -1896437376;
						num7 = -1896437376;
					}
					num = num6 ^ (int)(num2 * 905961272);
					continue;
				}
				case 4u:
					num3 = Fn<DuplicateFn>(_output1, 22)(_output1, _device, out _dupl);
					num = -1539256978;
					continue;
				case 2u:
				{
					int num4;
					int num5;
					if (num3 >= 0)
					{
						num4 = 310378337;
						num5 = 310378337;
					}
					else
					{
						num4 = 2020091235;
						num5 = 2020091235;
					}
					num = num4 ^ ((int)num2 * -1057254909);
					continue;
				}
				case 0u:
					break;
				case 1u:
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(18, 1);
					defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_2<string>(1143138703));
					defaultInterpolatedStringHandler.AppendFormatted(num3, _003CModule_003E.smethod_2<string>(-1474781372));
					why = defaultInterpolatedStringHandler.ToStringAndClear();
					_dupl = IntPtr.Zero;
					return false;
				}
				default:
					return true;
				}
				break;
			}
		}
	}

	public bool Grab(int x, int y, int w, int h, byte[] into, int waitMs, out long present, out int frames, out string? error)
	{
		present = 0L;
		bool result = default;
		nint ppv = default;
		Box box = default;
		int num13 = default;
		int num14 = default;
		int num15 = default;
		nint num12 = default;
		Box box2 = default;
		Mapped mapped = default;
		while (true)
		{
			int num = -854130383;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -862897722)) % 5)
				{
				case 3u:
				{
					frames = 0;
					error = null;
					int num29;
					int num30;
					if (_dupl == IntPtr.Zero)
					{
						num29 = -2081099346;
						num30 = -2081099346;
					}
					else
					{
						num29 = -648091825;
						num30 = -648091825;
					}
					num = num29 ^ ((int)num2 * -806910161);
					continue;
				}
				case 0u:
				{
					int num31;
					int num32;
					if (Reopen(out error))
					{
						num31 = 703116028;
						num32 = 703116028;
					}
					else
					{
						num31 = 1827641161;
						num32 = 1827641161;
					}
					num = num31 ^ ((int)num2 * -1865099766);
					continue;
				}
				case 2u:
					break;
				case 1u:
					return false;
				default:
				{
					nint num3 = Marshal.AllocHGlobal(64);
					try
					{
						int num4 = Fn<AcquireFn>(_dupl, 8)(_dupl, (uint)waitMs, num3, out var resource);
						while (true)
						{
							IL_01b0:
							int num5 = -866460113;
							while (true)
							{
								switch ((num2 = (uint)(num5 ^ -862897722)) % 11)
								{
								case 5u:
									result = false;
									num5 = (int)(num2 * 489617413) ^ -934178970;
									continue;
								case 4u:
									result = false;
									num5 = ((int)num2 * -643406302) ^ 0x22B46158;
									continue;
								case 3u:
								{
									int num26;
									int num27;
									if (num4 == -2005270489)
									{
										num26 = -1759755587;
										num27 = -1759755587;
									}
									else
									{
										num26 = -1128041458;
										num27 = -1128041458;
									}
									num5 = num26 ^ ((int)num2 * -307794553);
									continue;
								}
								case 2u:
								{
									int num28;
									if (num4 < 0)
									{
										num5 = -1143294818;
										num28 = -1143294818;
									}
									else
									{
										num5 = -1309480787;
										num28 = -1309480787;
									}
									continue;
								}
								case 1u:
								{
									int num25;
									if (num4 == -2005270490)
									{
										num5 = -1393757301;
										num25 = -1393757301;
									}
									else
									{
										num5 = -1070515907;
										num25 = -1070515907;
									}
									continue;
								}
								case 0u:
									Reopen(out error);
									num5 = ((int)num2 * -347100905) ^ 0x3D904091;
									continue;
								case 7u:
									break;
								default:
									try
									{
										present = Marshal.ReadInt64(num3, 0);
										while (true)
										{
											IL_0286:
											int num6 = -783749391;
											while (true)
											{
												switch ((num2 = (uint)(num6 ^ -862897722)) % 8)
												{
												case 7u:
												{
													frames = Marshal.ReadInt32(num3, 16);
													int num23;
													int num24;
													if (present != 0L)
													{
														num23 = -2084769996;
														num24 = -2084769996;
													}
													else
													{
														num23 = -1644845256;
														num24 = -1644845256;
													}
													num6 = num23 ^ ((int)num2 * -2119226066);
													continue;
												}
												case 5u:
													result = false;
													num6 = ((int)num2 * -955834343) ^ -680732990;
													continue;
												case 2u:
													error = _003CModule_003E.smethod_2<string>(747480829);
													num6 = -981233885;
													continue;
												case 0u:
												{
													Guid iid = new Guid(_003CModule_003E.smethod_4<string>(470186545));
													int num22;
													if (Marshal.QueryInterface(resource, in iid, out ppv) < 0)
													{
														num6 = -1383036044;
														num22 = -1383036044;
													}
													else
													{
														num6 = -352877504;
														num22 = -352877504;
													}
													continue;
												}
												case 3u:
													break;
												case 1u:
													goto end_IL_0254;
												default:
													try
													{
														int num7 = Math.Clamp(x - Left, 0, Width);
														while (true)
														{
															IL_0538:
															int num8 = -1783140519;
															while (true)
															{
																switch ((num2 = (uint)(num8 ^ -862897722)) % 17)
																{
																case 16u:
																	box = new Box
																	{
																		Left = (uint)num7
																	};
																	num8 = (int)(num2 * 1178345186) ^ -1879983450;
																	continue;
																case 15u:
																	num13 = Math.Clamp(y - Top, 0, Height);
																	num14 = Math.Clamp(x - Left + w, 0, Width);
																	num8 = (int)(num2 * 486931840) ^ -1645835118;
																	continue;
																case 14u:
																{
																	int num18;
																	int num19;
																	if (num15 - num13 != h)
																	{
																		num18 = 388729420;
																		num19 = 388729420;
																	}
																	else
																	{
																		num18 = 1263365814;
																		num19 = 1263365814;
																	}
																	num8 = num18 ^ ((int)num2 * -263094426);
																	continue;
																}
																case 13u:
																	num12 = Staging(w, h);
																	num8 = -482424069;
																	continue;
																case 12u:
																{
																	int num20;
																	int num21;
																	if (num14 - num7 != w)
																	{
																		num20 = 450408860;
																		num21 = 450408860;
																	}
																	else
																	{
																		num20 = 632418500;
																		num21 = 632418500;
																	}
																	num8 = num20 ^ ((int)num2 * -1567289220);
																	continue;
																}
																case 11u:
																	box.Bottom = (uint)num15;
																	box.Back = 1u;
																	box2 = box;
																	num8 = ((int)num2 * -420335282) ^ 0x5008AFF3;
																	continue;
																case 10u:
																	box.Right = (uint)num14;
																	num8 = (int)((num2 * 1280114471) ^ 0x20A68470);
																	continue;
																case 9u:
																{
																	Fn<CopyRegionFn>(_context, 46)(_context, num12, 0u, 0u, 0u, 0u, ppv, 0u, ref box2);
																	num4 = Fn<MapFn>(_context, 14)(_context, num12, 0u, 1, 0u, out mapped);
																	int num16;
																	int num17;
																	if (num4 < 0)
																	{
																		num16 = 2131422125;
																		num17 = 2131422125;
																	}
																	else
																	{
																		num16 = 1827091597;
																		num17 = 1827091597;
																	}
																	num8 = num16 ^ (int)(num2 * 847670112);
																	continue;
																}
																case 8u:
																	box.Front = 0u;
																	num8 = (int)(num2 * 51151233) ^ -1501428115;
																	continue;
																case 4u:
																	num15 = Math.Clamp(y - Top + h, 0, Height);
																	num8 = (int)((num2 * 1959251017) ^ 0xC788FA9);
																	continue;
																case 3u:
																	error = _003CModule_003E.smethod_5<string>(2083584175);
																	result = false;
																	num8 = -1787300521;
																	continue;
																case 2u:
																{
																	DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(6, 1);
																	defaultInterpolatedStringHandler2.AppendLiteral(_003CModule_003E.smethod_2<string>(1844294600));
																	defaultInterpolatedStringHandler2.AppendFormatted(num4, _003CModule_003E.smethod_3<string>(-136704733));
																	error = defaultInterpolatedStringHandler2.ToStringAndClear();
																	num8 = -750887132;
																	continue;
																}
																case 1u:
																	box.Top = (uint)num13;
																	num8 = ((int)num2 * -870788037) ^ 0x6DA74BB9;
																	continue;
																case 6u:
																	break;
																default:
																	try
																	{
																		int num9 = 0;
																		while (true)
																		{
																			IL_05b5:
																			int num10;
																			int num11;
																			if (num9 >= h)
																			{
																				num10 = -1512010727;
																				num11 = -1512010727;
																			}
																			else
																			{
																				num10 = -874268048;
																				num11 = -874268048;
																			}
																			while (true)
																			{
																				switch ((num2 = (uint)(num10 ^ -862897722)) % 4)
																				{
																				case 2u:
																					Marshal.Copy(mapped.Data + num9 * (int)mapped.RowPitch, into, num9 * w * 4, w * 4);
																					num9++;
																					num10 = -1504157825;
																					continue;
																				case 0u:
																					num10 = -874268048;
																					continue;
																				default:
																					goto end_IL_0587;
																				case 1u:
																					break;
																				case 3u:
																					goto end_IL_0587;
																				}
																				goto IL_05b5;
																				continue;
																				end_IL_0587:
																				break;
																			}
																			break;
																		}
																	}
																	finally
																	{
																		Fn<UnmapFn>(_context, 15)(_context, num12, 0u);
																	}
																	result = true;
																	goto end_IL_04e1;
																case 5u:
																	goto end_IL_04e1;
																case 7u:
																	result = false;
																	goto end_IL_04e1;
																}
																goto IL_0538;
																continue;
																end_IL_04e1:
																break;
															}
															break;
														}
													}
													finally
													{
														Marshal.Release(ppv);
													}
													goto end_IL_0254;
												case 4u:
													result = false;
													goto end_IL_0254;
												}
												goto IL_0286;
												continue;
												end_IL_0254:
												break;
											}
											break;
										}
									}
									finally
									{
										Marshal.Release(resource);
										Fn<ReleaseFrameFn>(_dupl, 14)(_dupl);
									}
									goto end_IL_0171;
								case 8u:
									goto end_IL_0171;
								case 9u:
									goto end_IL_0171;
								case 10u:
								{
									DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(19, 1);
									defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_2<string>(-136122707));
									defaultInterpolatedStringHandler.AppendFormatted(num4, _003CModule_003E.smethod_2<string>(-1474781372));
									error = defaultInterpolatedStringHandler.ToStringAndClear();
									result = false;
									goto end_IL_0171;
								}
								}
								goto IL_01b0;
								continue;
								end_IL_0171:
								break;
							}
							break;
						}
					}
					finally
					{
						Marshal.FreeHGlobal(num3);
					}
					return result;
				}
				}
				break;
			}
		}
	}

	private nint Staging(int w, int h)
	{
		if (_staging.TryGetValue((w, h), out var value))
		{
			goto IL_0036;
		}
		goto IL_01d6;
		IL_0036:
		int num = -1797151768;
		goto IL_0183;
		IL_0183:
		Tex2DDesc tex2DDesc = default;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = default;
		int num3 = default;
		nint result = default;
		while (true)
		{
			uint num2;
			switch ((num2 = (uint)(num ^ -1652024231)) % 16)
			{
			case 14u:
				tex2DDesc.Height = (uint)h;
				num = ((int)num2 * -2116331186) ^ -18650114;
				continue;
			case 11u:
				break;
			case 10u:
				defaultInterpolatedStringHandler.AppendFormatted(num3, _003CModule_003E.smethod_2<string>(-1474781372));
				num = -1620229739;
				continue;
			case 9u:
			{
				int num5;
				int num6;
				if (num3 >= 0)
				{
					num5 = -2085732670;
					num6 = -2085732670;
				}
				else
				{
					num5 = -1629519841;
					num6 = -1629519841;
				}
				num = num5 ^ (int)(num2 * 285806955);
				continue;
			}
			case 8u:
				result = (_staging[(w, h)] = value);
				num = -2142825596;
				continue;
			case 7u:
				tex2DDesc.Format = 87;
				tex2DDesc.SampleCount = 1u;
				num = (int)(num2 * 90789166) ^ -661420643;
				continue;
			case 6u:
				tex2DDesc.Usage = 3;
				num = (int)(num2 * 515267053) ^ -66725835;
				continue;
			case 5u:
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(18, 1);
				defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_6<string>(-1790224700));
				num = -1057907117;
				continue;
			case 4u:
			{
				Tex2DDesc desc = tex2DDesc;
				num3 = Fn<CreateTex2DFn>(_device, 5)(_device, ref desc, IntPtr.Zero, out value);
				num = (int)(num2 * 2102441990) ^ -744617464;
				continue;
			}
			case 3u:
				tex2DDesc.MipLevels = 1u;
				num = ((int)num2 * -1347039139) ^ -963625938;
				continue;
			case 2u:
				tex2DDesc.CpuAccess = 131072u;
				num = (int)(num2 * 1974415659) ^ -1590922341;
				continue;
			case 0u:
				tex2DDesc.ArraySize = 1u;
				num = ((int)num2 * -912442952) ^ 0x4AA45E0E;
				continue;
			case 15u:
				goto IL_01d6;
			case 1u:
				return value;
			case 12u:
				throw new Exception(defaultInterpolatedStringHandler.ToStringAndClear());
			default:
				return result;
			}
			break;
		}
		goto IL_0036;
		IL_01d6:
		tex2DDesc = new Tex2DDesc
		{
			Width = (uint)w
		};
		num = -758376617;
		goto IL_0183;
	}

	public void Dispose()
	{
		using (Dictionary<(int, int), nint>.ValueCollection.Enumerator enumerator = _staging.Values.GetEnumerator())
		{
			while (true)
			{
				IL_0068:
				int num;
				int num2;
				if (enumerator.MoveNext())
				{
					num = 1027682337;
					num2 = 1027682337;
				}
				else
				{
					num = 1217552958;
					num2 = 1217552958;
				}
				while (true)
				{
					uint num3;
					switch ((num3 = (uint)(num ^ 0x36FA2303)) % 4)
					{
					case 2u:
						Marshal.Release(enumerator.Current);
						num = 707714356;
						continue;
					case 0u:
						num = 1027682337;
						continue;
					default:
						goto end_IL_003a;
					case 3u:
						break;
					case 1u:
						goto end_IL_003a;
					}
					goto IL_0068;
					continue;
					end_IL_003a:
					break;
				}
				break;
			}
		}
		_staging.Clear();
		nint num7 = default;
		nint[] array = default;
		int num5 = default;
		while (true)
		{
			int num4 = 1314360201;
			while (true)
			{
				uint num3;
				switch ((num3 = (uint)(num4 ^ 0x36FA2303)) % 10)
				{
				case 9u:
				{
					num7 = array[num5];
					int num8;
					if (num7 == IntPtr.Zero)
					{
						num4 = 525133225;
						num8 = 525133225;
					}
					else
					{
						num4 = 1327798856;
						num8 = 1327798856;
					}
					continue;
				}
				case 8u:
					_dupl = (_output1 = (_context = (_device = IntPtr.Zero)));
					num4 = ((int)num3 * -902848965) ^ 0x11E23F22;
					continue;
				case 7u:
					num4 = (int)(num3 * 1375755882) ^ -564233577;
					continue;
				case 6u:
					num5++;
					num4 = 1588757009;
					continue;
				case 5u:
					num5 = 0;
					num4 = ((int)num3 * -2034647693) ^ -1903748689;
					continue;
				case 4u:
					array = new nint[4] { _dupl, _output1, _context, _device };
					num4 = ((int)num3 * -1439973717) ^ 0x4DDFB934;
					continue;
				case 3u:
					Marshal.Release(num7);
					num4 = ((int)num3 * -1677149283) ^ -234516906;
					continue;
				case 0u:
				{
					int num6;
					if (num5 >= array.Length)
					{
						num4 = 2121838089;
						num6 = 2121838089;
					}
					else
					{
						num4 = 1826471034;
						num6 = 1826471034;
					}
					continue;
				}
				default:
					return;
				case 2u:
					break;
				case 1u:
					return;
				}
				break;
			}
		}
	}

	private static T Fn<T>(nint obj, int slot) where T : Delegate
	{
		return Marshal.GetDelegateForFunctionPointer<T>(Marshal.ReadIntPtr(Marshal.ReadIntPtr(obj), slot * IntPtr.Size));
	}

	[DllImport("dxgi.dll")]
	private static extern int CreateDXGIFactory1(ref Guid riid, out nint factory);

	[DllImport("d3d11.dll")]
	private static extern int D3D11CreateDevice(nint adapter, int driverType, nint software, uint flags, nint levels, uint levelCount, uint sdkVersion, out nint device, out int level, out nint context);
}
