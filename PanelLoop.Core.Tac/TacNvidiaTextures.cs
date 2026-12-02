using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;

namespace PanelLoop.Core.Tac;

public static class TacNvidiaTextures
{
	public sealed record State(bool Nvidia, bool Overridden, bool Fixed, string Note)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			while (true)
			{
				int num = 604155484;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ 0x1C3C04ED)) % 7)
					{
					case 5u:
						stringBuilder.Append(_003CModule_003E.smethod_2<string>(1779300031));
						num = 1147453932;
						continue;
					case 4u:
						stringBuilder.Append('}');
						num = 727299281;
						continue;
					case 3u:
					{
						int num3;
						int num4;
						if (PrintMembers(stringBuilder))
						{
							num3 = -1587721266;
							num4 = -1587721266;
						}
						else
						{
							num3 = -536548833;
							num4 = -536548833;
						}
						num = num3 ^ ((int)num2 * -1549037897);
						continue;
					}
					case 2u:
						stringBuilder.Append(' ');
						num = (int)((num2 * 2120604813) ^ 0x5D3D5C2C);
						continue;
					case 1u:
						stringBuilder.Append(_003CModule_003E.smethod_2<string>(-549775555));
						num = 76238031;
						continue;
					case 0u:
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
				int num = -259301820;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -905835794)) % 8)
					{
					case 7u:
						builder.Append(Fixed.ToString());
						builder.Append(_003CModule_003E.smethod_2<string>(315463045));
						num = -1247414281;
						continue;
					case 6u:
						builder.Append(_003CModule_003E.smethod_5<string>(-61061976));
						builder.Append(Overridden.ToString());
						num = -1943356474;
						continue;
					case 3u:
						builder.Append(Nvidia.ToString());
						num = ((int)num2 * -1975637514) ^ -396729854;
						continue;
					case 2u:
						builder.Append(_003CModule_003E.smethod_3<string>(-221164051));
						num = -834933875;
						continue;
					case 1u:
						builder.Append((object?)Note);
						num = (int)(num2 * 1336404833) ^ -287176062;
						continue;
					case 0u:
						builder.Append(_003CModule_003E.smethod_3<string>(957443306));
						num = -718018855;
						continue;
					case 4u:
						break;
					default:
						return true;
					}
					break;
				}
			}
		}

		[CompilerGenerated]
		public bool Equals(State? other)
		{
			if ((object)this != other)
			{
				while (true)
				{
					int num = 473945112;
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)(num ^ 0xC61940B)) % 9)
						{
						case 7u:
						{
							int num5;
							int num6;
							if (EqualityComparer<bool>.Default.Equals(Fixed__BackingField, other.Fixed__BackingField))
							{
								num5 = -1298040270;
								num6 = -1298040270;
							}
							else
							{
								num5 = -1464518961;
								num6 = -1464518961;
							}
							num = num5 ^ ((int)num2 * -49003721);
							continue;
						}
						case 5u:
						{
							int num9;
							int num10;
							if (!EqualityComparer<bool>.Default.Equals(Overridden__BackingField, other.Overridden__BackingField))
							{
								num9 = -1296306248;
								num10 = -1296306248;
							}
							else
							{
								num9 = -1571579702;
								num10 = -1571579702;
							}
							num = num9 ^ (int)(num2 * 442586804);
							continue;
						}
						case 4u:
						{
							int num7;
							int num8;
							if ((object)other == null)
							{
								num7 = 2043907148;
								num8 = 2043907148;
							}
							else
							{
								num7 = 343491702;
								num8 = 343491702;
							}
							num = num7 ^ (int)(num2 * 2075452012);
							continue;
						}
						case 2u:
						{
							int num11;
							int num12;
							if (!(EqualityContract == other.EqualityContract))
							{
								num11 = -1982862312;
								num12 = -1982862312;
							}
							else
							{
								num11 = -1048243738;
								num12 = -1048243738;
							}
							num = num11 ^ ((int)num2 * -870888240);
							continue;
						}
						case 0u:
						{
							int num3;
							int num4;
							if (!EqualityComparer<bool>.Default.Equals(Nvidia__BackingField, other.Nvidia__BackingField))
							{
								num3 = 1752802074;
								num4 = 1752802074;
							}
							else
							{
								num3 = 912836021;
								num4 = 912836021;
							}
							num = num3 ^ (int)(num2 * 1861558970);
							continue;
						}
						case 3u:
							break;
						case 1u:
							return false;
						case 6u:
							return EqualityComparer<string>.Default.Equals(Note__BackingField, other.Note__BackingField);
						default:
							goto end_IL_0149;
						}
						break;
					}
					continue;
					end_IL_0149:
					break;
				}
			}
			return true;
		}

		[CompilerGenerated]
		public void Deconstruct(out bool Nvidia, out bool Overridden, out bool Fixed, out string Note)
		{
			Nvidia = this.Nvidia;
			while (true)
			{
				int num = -392503148;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -1236352991)) % 5)
					{
					case 4u:
						Overridden = this.Overridden;
						num = ((int)num2 * -1547077053) ^ 0x5B261E1B;
						continue;
					case 2u:
						Note = this.Note;
						num = (int)((num2 * 898226219) ^ 0x2613B3AB);
						continue;
					case 0u:
						Fixed = this.Fixed;
						num = (int)((num2 * 528941713) ^ 0x70082AE1);
						continue;
					default:
						return;
					case 3u:
						break;
					case 1u:
						return;
					}
					break;
				}
			}
		}
	}

	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	private delegate int Fn0();

	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	private delegate int FnOut(out nint h);

	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	private delegate int Fn1(nint session);

	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	private delegate int FnFind(nint session, [MarshalAs(UnmanagedType.LPWStr)] string app, out nint profile, nint appInfo);

	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	private delegate int FnGet(nint session, nint profile, uint id, nint setting);

	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	private delegate int FnSet(nint session, nint profile, nint setting);

	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	private delegate int FnDel(nint session, nint profile, uint id);

	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	private delegate int FnFile(nint session, [MarshalAs(UnmanagedType.LPWStr)] string path);

	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	private delegate int FnInfo(nint session, nint profile, nint info);

	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	private delegate int FnApps(nint session, nint profile, uint start, ref uint count, nint apps);

	private sealed class Session : IDisposable
	{
		private readonly nint _h;

		private Session(nint h)
		{
			while (true)
			{
				int num = -1043149709;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -403017985)) % 3)
					{
					case 2u:
						goto IL_0008;
					default:
						return;
					case 0u:
						break;
					case 1u:
						return;
					}
					break;
					IL_0008:
					_h = h;
					num = (int)((num2 * 1513858430) ^ 0x22B36CBB);
				}
			}
		}

		public static Session? Open()
		{
			if (!NativeLibrary.TryLoad(_003CModule_003E.smethod_6<string>(-1528769532), out var _))
			{
				goto IL_0051;
			}
			goto IL_00cb;
			IL_0051:
			int num = 386225420;
			goto IL_0088;
			IL_0088:
			Session session = default;
			nint h = default;
			while (true)
			{
				switch ((uint)(num ^ 0x589734D7) % 9u)
				{
				case 4u:
					break;
				case 2u:
					goto end_IL_0088;
				case 0u:
					goto IL_0058;
				case 5u:
					goto IL_00cb;
				case 1u:
					session.Dispose();
					return null;
				default:
					return session;
				case 6u:
					return null;
				case 7u:
					return null;
				case 8u:
					return null;
				}
				int num2;
				if (Api<FnOut>(110417198u)(out h) == 0)
				{
					num = 1166990979;
					num2 = 1166990979;
				}
				else
				{
					num = 1279466140;
					num2 = 1279466140;
				}
				continue;
				IL_0058:
				session = new Session(h);
				int num3;
				if (Api<Fn1>(928890219u)(h) == 0)
				{
					num = 1459838326;
					num3 = 1459838326;
				}
				else
				{
					num = 697194512;
					num3 = 697194512;
				}
				continue;
				end_IL_0088:
				break;
			}
			goto IL_0051;
			IL_00cb:
			int num4;
			if (Api<Fn0>(22079528u)() != 0)
			{
				num = 1563310754;
				num4 = 1563310754;
			}
			else
			{
				num = 2100138640;
				num4 = 2100138640;
			}
			goto IL_0088;
		}

		public nint? ProfileOf(string exe)
		{
			nint num = Marshal.AllocHGlobal(20492);
			try
			{
				Zero(num, 20492);
				while (true)
				{
					int num2 = 721513188;
					while (true)
					{
						uint num3;
						nint? result;
						switch ((num3 = (uint)(num2 ^ 0x1615A76B)) % 4)
						{
						case 3u:
							Marshal.WriteInt32(num, 0, 282636);
							num2 = (int)((num3 * 1398600599) ^ 0x61B2287F);
							continue;
						case 1u:
						{
							if (Api<FnFind>(4008011442u)(_h, exe, out var profile, num) != 0)
							{
								num2 = ((int)num3 * -1355907315) ^ 0x65B46B44;
								continue;
							}
							result = profile;
							goto IL_0094;
						}
						case 0u:
							break;
						default:
							{
								result = null;
								goto IL_0094;
							}
							IL_0094:
							return result;
						}
						break;
					}
				}
			}
			finally
			{
				Marshal.FreeHGlobal(num);
			}
		}

		public List<string>? ProgramsIn(nint profile)
		{
			nint num = Marshal.AllocHGlobal(4116);
			List<string> result = default;
			try
			{
				Zero(num, 4116);
				uint count = default;
				List<string> list = default;
				int num8 = default;
				while (true)
				{
					IL_0139:
					int num2 = -1520008255;
					while (true)
					{
						uint num3;
						switch ((num3 = (uint)(num2 ^ -1227835824)) % 12)
						{
						case 10u:
							result = null;
							num2 = (int)((num3 * 1520125424) ^ 0x6F9AAC38);
							continue;
						case 9u:
							Marshal.WriteInt32(num, 0, 69652);
							num2 = (int)(num3 * 2020956436) ^ -680951152;
							continue;
						case 6u:
						{
							int num14;
							if (count > 256)
							{
								num2 = -2117056260;
								num14 = -2117056260;
							}
							else
							{
								num2 = -2316799;
								num14 = -2316799;
							}
							continue;
						}
						case 4u:
							result = null;
							num2 = ((int)num3 * -1687584350) ^ 0x665F8D7E;
							continue;
						case 3u:
							count = (uint)Marshal.ReadInt32(num, 4108);
							num2 = -630551607;
							continue;
						case 1u:
						{
							int num15;
							int num16;
							if (count == 0)
							{
								num15 = 1380922537;
								num16 = 1380922537;
							}
							else
							{
								num15 = 1637849360;
								num16 = 1637849360;
							}
							num2 = num15 ^ ((int)num3 * -1007893394);
							continue;
						}
						case 0u:
						{
							int num12;
							int num13;
							if (Api<FnInfo>(1640853462u)(_h, profile, num) == 0)
							{
								num12 = 345114663;
								num13 = 345114663;
							}
							else
							{
								num12 = 77089342;
								num13 = 77089342;
							}
							num2 = num12 ^ ((int)num3 * -1109810794);
							continue;
						}
						case 11u:
							break;
						case 2u:
							goto end_IL_00f6;
						default:
						{
							nint num4 = Marshal.AllocHGlobal((int)(20492 * count));
							try
							{
								Zero(num4, (int)(20492 * count));
								int num5 = 0;
								while (true)
								{
									IL_02f6:
									int num6;
									int num7;
									if (num5 >= count)
									{
										num6 = -1149840293;
										num7 = -1149840293;
									}
									else
									{
										num6 = -713775324;
										num7 = -713775324;
									}
									while (true)
									{
										switch ((num3 = (uint)(num6 ^ -1227835824)) % 14)
										{
										case 13u:
										{
											int num10;
											int num11;
											if (Api<FnApps>(2141329210u)(_h, profile, 0u, ref count, num4) == 0)
											{
												num10 = -2064245113;
												num11 = -2064245113;
											}
											else
											{
												num10 = -261074861;
												num11 = -261074861;
											}
											num6 = num10 ^ (int)(num3 * 1929628177);
											continue;
										}
										case 12u:
											num6 = -713775324;
											continue;
										case 11u:
											list.Add(Marshal.PtrToStringUni(num4 + num8 * 20492 + 8) ?? "");
											num6 = -1848185579;
											continue;
										case 9u:
										{
											int num9;
											if (num8 < count)
											{
												num6 = -4069;
												num9 = -4069;
											}
											else
											{
												num6 = -248222929;
												num9 = -248222929;
											}
											continue;
										}
										case 7u:
											num6 = (int)(num3 * 1451924311) ^ -721500790;
											continue;
										case 6u:
											list = new List<string>();
											num6 = -696323083;
											continue;
										case 5u:
											result = list;
											num6 = ((int)num3 * -772802796) ^ 0x35CAE4C2;
											continue;
										case 4u:
											result = null;
											num6 = ((int)num3 * -863828992) ^ -1125182438;
											continue;
										case 3u:
											num8 = 0;
											num6 = ((int)num3 * -2008352345) ^ -12818114;
											continue;
										case 2u:
											Marshal.WriteInt32(num4, num5 * 20492, 282636);
											num5++;
											num6 = -1170601780;
											continue;
										case 1u:
											num8++;
											num6 = ((int)num3 * -1084279348) ^ 0xFA5D6DD;
											continue;
										default:
											goto end_IL_029c;
										case 10u:
											break;
										case 0u:
											goto end_IL_029c;
										case 8u:
											goto end_IL_029c;
										}
										goto IL_02f6;
										continue;
										end_IL_029c:
										break;
									}
									break;
								}
							}
							finally
							{
								Marshal.FreeHGlobal(num4);
							}
							goto end_IL_00f6;
						}
						case 7u:
							result = new List<string>();
							goto end_IL_00f6;
						case 8u:
							goto end_IL_00f6;
						}
						goto IL_0139;
						continue;
						end_IL_00f6:
						break;
					}
					break;
				}
			}
			finally
			{
				Marshal.FreeHGlobal(num);
			}
			return result;
		}

		public (uint Value, int Location) Get(nint profile, uint id)
		{
			nint num = NewSetting(id);
			(uint, int) result = default;
			try
			{
				if (Api<FnGet>(1941930808u)(_h, profile, id, num) != 0)
				{
					goto IL_0021;
				}
				goto IL_0062;
				IL_0021:
				int num2 = 738262446;
				goto IL_003d;
				IL_003d:
				while (true)
				{
					uint num3;
					switch ((num3 = (uint)(num2 ^ 0x67DA5AEA)) % 5)
					{
					case 4u:
						break;
					case 3u:
						result = (uint.MaxValue, -1);
						num2 = (int)((num3 * 2109744903) ^ 0x34835822);
						continue;
					default:
						goto end_IL_0007;
					case 1u:
						goto IL_0062;
					case 0u:
						goto end_IL_0007;
					case 2u:
						goto end_IL_0007;
					}
					break;
				}
				goto IL_0021;
				IL_0062:
				result = ((uint)Marshal.ReadInt32(num, 8220), Marshal.ReadInt32(num, 4108));
				num2 = 2095128943;
				goto IL_003d;
				end_IL_0007:;
			}
			finally
			{
				Marshal.FreeHGlobal(num);
			}
			return result;
		}

		public void Set(nint profile, uint id, uint value)
		{
			nint num = NewSetting(id);
			try
			{
				Marshal.WriteInt32(num, 8220, (int)value);
				int num4 = default;
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = default;
				while (true)
				{
					int num2 = 57111962;
					while (true)
					{
						uint num3;
						switch ((num3 = (uint)(num2 ^ 0x556FDB41)) % 8)
						{
						case 6u:
						{
							int num5;
							int num6;
							if (num4 == 0)
							{
								num5 = 1046300336;
								num6 = 1046300336;
							}
							else
							{
								num5 = 1484180579;
								num6 = 1484180579;
							}
							num2 = num5 ^ (int)(num3 * 852678828);
							continue;
						}
						case 5u:
							defaultInterpolatedStringHandler.AppendFormatted(num4);
							num2 = (int)(num3 * 1159011779) ^ -475607847;
							continue;
						case 3u:
							num4 = Api<FnSet>(1467863554u)(_h, profile, num);
							num2 = ((int)num3 * -1744388630) ^ 0x56CD0FD1;
							continue;
						case 2u:
							defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(64, 1);
							num2 = ((int)num3 * -174496725) ^ -1804784305;
							continue;
						case 0u:
							defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_5<string>(218595711));
							num2 = 2013320844;
							continue;
						default:
							return;
						case 4u:
							break;
						case 7u:
							defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_3<string>(825966902));
							throw new TacException(defaultInterpolatedStringHandler.ToStringAndClear());
						case 1u:
							return;
						}
						break;
					}
				}
			}
			finally
			{
				Marshal.FreeHGlobal(num);
			}
		}

		public void Delete(nint profile, uint id)
		{
			Api<FnDel>(3835847522u)(_h, profile, id);
		}

		public void Save()
		{
			int num = Api<Fn1>(4240211476u)(_h);
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = default;
			while (true)
			{
				int num2 = 1796649964;
				while (true)
				{
					uint num3;
					switch ((num3 = (uint)(num2 ^ 0x43729AFE)) % 5)
					{
					case 4u:
					{
						int num4;
						int num5;
						if (num == 0)
						{
							num4 = 2034325425;
							num5 = 2034325425;
						}
						else
						{
							num4 = 1580810989;
							num5 = 1580810989;
						}
						num2 = num4 ^ (int)(num3 * 321253682);
						continue;
					}
					case 0u:
						defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(83, 1);
						defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_5<string>(1250889992));
						defaultInterpolatedStringHandler.AppendFormatted(num);
						defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_3<string>(1655530608));
						num2 = 1732572152;
						continue;
					default:
						return;
					case 2u:
						break;
					case 1u:
						throw new TacException(defaultInterpolatedStringHandler.ToStringAndClear());
					case 3u:
						return;
					}
					break;
				}
			}
		}

		public void Backup(string file)
		{
			int num = Api<FnFile>(736255480u)(_h, file);
			if (num == 0)
			{
				goto IL_001a;
			}
			goto IL_006d;
			IL_001a:
			int num2 = 50036907;
			goto IL_0048;
			IL_0048:
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = default;
			while (true)
			{
				uint num3;
				switch ((num3 = (uint)(num2 ^ 0x1D94F491)) % 5)
				{
				case 4u:
					break;
				case 1u:
				{
					int num4;
					int num5;
					if (File.Exists(file))
					{
						num4 = 242548327;
						num5 = 242548327;
					}
					else
					{
						num4 = 49152123;
						num5 = 49152123;
					}
					num2 = num4 ^ ((int)num3 * -1951339765);
					continue;
				}
				default:
					return;
				case 2u:
					goto IL_006d;
				case 3u:
					defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_4<string>(-36044760));
					defaultInterpolatedStringHandler.AppendFormatted(num);
					defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_2<string>(2141280875));
					throw new TacException(defaultInterpolatedStringHandler.ToStringAndClear());
				case 0u:
					return;
				}
				break;
			}
			goto IL_001a;
			IL_006d:
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(78, 1);
			num2 = 1398371940;
			goto IL_0048;
		}

		private static nint NewSetting(uint id)
		{
			nint num = Marshal.AllocHGlobal(12320);
			Zero(num, 12320);
			Marshal.WriteInt32(num, 0, 77856);
			Marshal.WriteInt32(num, 4100, (int)id);
			return num;
		}

		private static void Zero(nint p, int n)
		{
			int num = 0;
			while (true)
			{
				int num2 = -62210711;
				while (true)
				{
					uint num3;
					switch ((num3 = (uint)(num2 ^ -42518783)) % 5)
					{
					case 4u:
						num2 = ((int)num3 * -280408366) ^ -208377132;
						continue;
					case 3u:
						Marshal.WriteInt32(p, num, 0);
						num += 4;
						num2 = -1478798460;
						continue;
					case 0u:
					{
						int num4;
						if (num >= n)
						{
							num2 = -1190039779;
							num4 = -1190039779;
						}
						else
						{
							num2 = -1612544656;
							num4 = -1612544656;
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

		public void Dispose()
		{
			try
			{
				Api<Fn1>(3671707640u)(_h);
			}
			catch
			{
			}
		}
	}

	private static readonly string[] TacPrograms = new string[2]
	{
		_003CModule_003E.smethod_3<string>(-947333027),
		_003CModule_003E.smethod_3<string>(-1230638476)
	};

	private const uint AnisoMode = 282245910u;

	private const uint AnisoLevel = 270426537u;

	private const uint TexQuality = 13510289u;

	private const uint AnisoFilterOpt = 8703344u;

	private const uint AnisoSampleOpt = 15151633u;

	private const int HighQuality = -10;

	private static readonly (uint Id, uint Value)[] Fix = new (uint, uint)[4]
	{
		(282245910u, 0u),
		(13510289u, 4294967286u),
		(8703344u, 0u),
		(15151633u, 0u)
	};

	private const uint Leftover = 0u;

	private const int UnicodeBytes = 4096;

	private const int UnionBytes = 4100;

	private const int SettingSize = 12320;

	private const int IdOffset = 4100;

	private const int LocationOffset = 4108;

	private const int CurrentValueOffset = 8220;

	private const int AppSize = 20492;

	private const int ProfileSize = 4116;

	private const int ProfileAppsOffset = 4108;

	public static State Read()
	{
		State result = default;
		try
		{
			Session session = Session.Open();
			try
			{
				if (session == null)
				{
					goto IL_0023;
				}
				goto IL_007d;
				IL_0023:
				int num = 489422236;
				goto IL_0043;
				IL_0043:
				bool flag = default;
				bool flag2 = default;
				List<nint> list = default;
				nint current = default;
				int item4 = default;
				int num5 = default;
				uint item = default;
				uint item3 = default;
				int item2 = default;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ 0x7539DAB1)) % 7)
					{
					case 4u:
						flag = false;
						flag2 = true;
						num = 1271805850;
						continue;
					case 3u:
						break;
					case 2u:
						result = new State(Nvidia: true, Overridden: false, Fixed: false, _003CModule_003E.smethod_6<string>(475169133));
						num = 1809421311;
						continue;
					case 6u:
						goto IL_007d;
					default:
					{
						using (List<nint>.Enumerator enumerator = list.GetEnumerator())
						{
							while (true)
							{
								IL_01ac:
								int num3;
								int num4;
								if (!enumerator.MoveNext())
								{
									num3 = 1950089075;
									num4 = 1950089075;
								}
								else
								{
									num3 = 768436355;
									num4 = 768436355;
								}
								while (true)
								{
									switch ((num2 = (uint)(num3 ^ 0x7539DAB1)) % 7)
									{
									case 5u:
									{
										(uint Value, int Location) tuple2 = session.Get(current, 13510289u);
										uint item5 = tuple2.Value;
										item4 = tuple2.Location;
										num5 = (int)item5;
										num3 = ((int)num2 * -1744183601) ^ -1498827926;
										continue;
									}
									case 3u:
										flag |= (item == 1 && item3 < 4) || num5 >= 10;
										flag2 &= item2 == 0 && item == 0 && item4 == 0 && num5 == -10;
										num3 = 1986040119;
										continue;
									case 2u:
										num3 = 768436355;
										continue;
									case 1u:
										current = enumerator.Current;
										num3 = 2094857038;
										continue;
									case 0u:
									{
										(uint Value, int Location) tuple = session.Get(current, 282245910u);
										item = tuple.Value;
										item2 = tuple.Location;
										item3 = session.Get(current, 270426537u).Value;
										num3 = (int)((num2 * 1607934252) ^ 0x14D0D153);
										continue;
									}
									default:
										goto end_IL_016f;
									case 6u:
										break;
									case 4u:
										goto end_IL_016f;
									}
									goto IL_01ac;
									continue;
									end_IL_016f:
									break;
								}
								break;
							}
						}
						bool overridden = flag;
						bool flag3 = flag2;
						string note;
						if (flag2)
						{
							note = _003CModule_003E.smethod_3<string>(1314215990);
						}
						else
						{
							note = (flag ? _003CModule_003E.smethod_5<string>(-923822762) : _003CModule_003E.smethod_3<string>(1182739586));
						}
						result = new State(Nvidia: true, overridden, flag3, note);
						goto end_IL_0006;
					}
					case 1u:
						goto end_IL_0006;
					case 5u:
						result = new State(Nvidia: false, Overridden: false, Fixed: false, _003CModule_003E.smethod_5<string>(940561818));
						goto end_IL_0006;
					}
					break;
				}
				goto IL_0023;
				IL_007d:
				list = TacProfiles(session);
				int num6;
				if (list.Count == 0)
				{
					num = 2128185214;
					num6 = 2128185214;
				}
				else
				{
					num = 954084901;
					num6 = 954084901;
				}
				goto IL_0043;
				end_IL_0006:;
			}
			finally
			{
				if (session != null)
				{
					while (true)
					{
						IL_0256:
						int num7 = 1529997647;
						while (true)
						{
							uint num2;
							switch ((num2 = (uint)(num7 ^ 0x7539DAB1)) % 3)
							{
							case 2u:
								goto IL_0224;
							default:
								goto end_IL_0238;
							case 0u:
								break;
							case 1u:
								goto end_IL_0238;
							}
							goto IL_0256;
							IL_0224:
							((IDisposable)session).Dispose();
							num7 = ((int)num2 * -901111895) ^ -1981656534;
							continue;
							end_IL_0238:
							break;
						}
						break;
					}
				}
			}
		}
		catch (Exception ex) when ((ex is DllNotFoundException || ex is EntryPointNotFoundException || ex is SEHException || ex is InvalidOperationException) ? true : false)
		{
			result = new State(Nvidia: false, Overridden: false, Fixed: false, _003CModule_003E.smethod_2<string>(-1575580908) + ex.Message);
		}
		return result;
	}

	internal static (int Id, int Location, int Current, int Size, (uint, uint)[] Fix) LayoutForTests()
	{
		return (Id: 4100, Location: 4108, Current: 8220, Size: 12320, Fix: Fix);
	}

	internal static void BackupOnly(string file)
	{
		Session session = Session.Open() ?? throw new TacException(_003CModule_003E.smethod_3<string>(1597521439));
		try
		{
			session.Backup(file);
		}
		finally
		{
			if (session != null)
			{
				while (true)
				{
					IL_0058:
					int num = 1824605954;
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)(num ^ 0x7AC9BE52)) % 3)
						{
						case 2u:
							goto IL_0028;
						default:
							goto end_IL_003b;
						case 0u:
							break;
						case 1u:
							goto end_IL_003b;
						}
						goto IL_0058;
						IL_0028:
						((IDisposable)session).Dispose();
						num = ((int)num2 * -1682016138) ^ -759994260;
						continue;
						end_IL_003b:
						break;
					}
					break;
				}
			}
		}
	}

	public static void Apply(Action<string> log)
	{
		Session session = Session.Open() ?? throw new TacException(_003CModule_003E.smethod_3<string>(1597521439));
		try
		{
			List<nint> list = TacProfiles(session);
			string text = default;
			int num5 = default;
			(uint, uint)[] fix = default;
			uint item = default;
			uint item2 = default;
			nint current = default;
			nint current2 = default;
			uint item6 = default;
			uint item3 = default;
			int item5 = default;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = default;
			uint item4 = default;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = default;
			while (true)
			{
				int num = 756176795;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ 0x409C9559)) % 7)
					{
					case 6u:
						Directory.CreateDirectory(TacEnvironment.BackupRoot);
						num = ((int)num2 * -1043824838) ^ -565925837;
						continue;
					case 5u:
					{
						int num15;
						int num16;
						if (list.Count != 0)
						{
							num15 = 803765544;
							num16 = 803765544;
						}
						else
						{
							num15 = 926039798;
							num16 = 926039798;
						}
						num = num15 ^ (int)(num2 * 1107230484);
						continue;
					}
					case 3u:
						session.Backup(text);
						num = (int)(num2 * 771154418) ^ -160345645;
						continue;
					case 1u:
					{
						string backupRoot = TacEnvironment.BackupRoot;
						DefaultInterpolatedStringHandler defaultInterpolatedStringHandler3 = new DefaultInterpolatedStringHandler(20, 1);
						defaultInterpolatedStringHandler3.AppendLiteral(_003CModule_003E.smethod_6<string>(997584591));
						defaultInterpolatedStringHandler3.AppendFormatted(DateTime.Now, _003CModule_003E.smethod_2<string>(-2043588640));
						defaultInterpolatedStringHandler3.AppendLiteral(_003CModule_003E.smethod_3<string>(-1953972994));
						text = Path.Combine(backupRoot, defaultInterpolatedStringHandler3.ToStringAndClear());
						num = 1305470816;
						continue;
					}
					case 0u:
						break;
					case 2u:
						throw new TacException(_003CModule_003E.smethod_2<string>(587284038));
					default:
					{
						using (List<nint>.Enumerator enumerator = list.GetEnumerator())
						{
							while (true)
							{
								IL_024a:
								int num3;
								int num4;
								if (!enumerator.MoveNext())
								{
									num3 = 1805081391;
									num4 = 1805081391;
								}
								else
								{
									num3 = 1250151312;
									num4 = 1250151312;
								}
								while (true)
								{
									switch ((num2 = (uint)(num3 ^ 0x409C9559)) % 10)
									{
									case 9u:
										num5++;
										num3 = (int)((num2 * 1133939715) ^ 0x665E586);
										continue;
									case 7u:
									{
										(uint, uint) tuple = fix[num5];
										item = tuple.Item1;
										item2 = tuple.Item2;
										num3 = 1402265777;
										continue;
									}
									case 6u:
										session.Set(current, item, item2);
										num3 = ((int)num2 * -2030248825) ^ -1362110614;
										continue;
									case 4u:
									{
										int num6;
										if (num5 >= fix.Length)
										{
											num3 = 921576666;
											num6 = 921576666;
										}
										else
										{
											num3 = 451513340;
											num6 = 451513340;
										}
										continue;
									}
									case 3u:
										num3 = 1250151312;
										continue;
									case 2u:
										fix = Fix;
										num5 = 0;
										num3 = (int)((num2 * 851207648) ^ 0x218C47C7);
										continue;
									case 1u:
										current = enumerator.Current;
										num3 = 153729519;
										continue;
									case 0u:
										session.Delete(current, 0u);
										num3 = ((int)num2 * -858155162) ^ 0x52D9825D;
										continue;
									default:
										goto end_IL_0200;
									case 5u:
										break;
									case 8u:
										goto end_IL_0200;
									}
									goto IL_024a;
									continue;
									end_IL_0200:
									break;
								}
								break;
							}
						}
						using (List<nint>.Enumerator enumerator = list.GetEnumerator())
						{
							while (true)
							{
								IL_04a1:
								int num7;
								int num8;
								if (!enumerator.MoveNext())
								{
									num7 = 1036835301;
									num8 = 1036835301;
								}
								else
								{
									num7 = 1186180261;
									num8 = 1186180261;
								}
								while (true)
								{
									switch ((num2 = (uint)(num7 ^ 0x409C9559)) % 19)
									{
									case 18u:
									{
										(uint Value, int Location) tuple2 = session.Get(current2, item6);
										item3 = tuple2.Value;
										item5 = tuple2.Location;
										num7 = ((int)num2 * -1576130286) ^ -544260934;
										continue;
									}
									case 17u:
										defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_4<string>(-1952221155));
										num7 = 1198784995;
										continue;
									case 16u:
										current2 = enumerator.Current;
										fix = Fix;
										num7 = 1369928518;
										continue;
									case 15u:
										defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_6<string>(-1413620778));
										num7 = 748608923;
										continue;
									case 14u:
									{
										int num10;
										int num11;
										if (item3 == item4)
										{
											num10 = -379887139;
											num11 = -379887139;
										}
										else
										{
											num10 = -488574942;
											num11 = -488574942;
										}
										num7 = num10 ^ ((int)num2 * -1136219495);
										continue;
									}
									case 11u:
										num5++;
										num7 = 299032611;
										continue;
									case 10u:
										defaultInterpolatedStringHandler.AppendFormatted(item6, _003CModule_003E.smethod_6<string>(1726147393));
										num7 = 1019994041;
										continue;
									case 9u:
									{
										(uint, uint) tuple3 = fix[num5];
										item6 = tuple3.Item1;
										item4 = tuple3.Item2;
										num7 = 1064202246;
										continue;
									}
									case 8u:
										defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_3<string>(-720619518));
										num7 = 285719238;
										continue;
									case 7u:
										num5 = 0;
										num7 = ((int)num2 * -584491760) ^ 0x1EDBEFDA;
										continue;
									case 6u:
									{
										int num12;
										int num13;
										if (item5 == 0)
										{
											num12 = -993349628;
											num13 = -993349628;
										}
										else
										{
											num12 = -2016395235;
											num13 = -2016395235;
										}
										num7 = num12 ^ ((int)num2 * -281604806);
										continue;
									}
									case 5u:
										defaultInterpolatedStringHandler.AppendFormatted((int)item3);
										num7 = (int)((num2 * 1534979443) ^ 0x4DB3EEC7);
										continue;
									case 4u:
									{
										int num9;
										if (num5 < fix.Length)
										{
											num7 = 843120864;
											num9 = 843120864;
										}
										else
										{
											num7 = 407829435;
											num9 = 407829435;
										}
										continue;
									}
									case 3u:
										defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(70, 2);
										num7 = 694774447;
										continue;
									case 2u:
										num7 = 1186180261;
										continue;
									case 1u:
										num7 = ((int)num2 * -1713616188) ^ -25334225;
										continue;
									default:
										goto end_IL_0433;
									case 13u:
										break;
									case 12u:
										throw new TacException(defaultInterpolatedStringHandler.ToStringAndClear());
									case 0u:
										goto end_IL_0433;
									}
									goto IL_04a1;
									continue;
									end_IL_0433:
									break;
								}
								break;
							}
						}
						session.Save();
						while (true)
						{
							int num14 = 1031215410;
							while (true)
							{
								switch ((num2 = (uint)(num14 ^ 0x409C9559)) % 5)
								{
								case 4u:
									defaultInterpolatedStringHandler2.AppendFormatted(list.Count);
									defaultInterpolatedStringHandler2.AppendLiteral(_003CModule_003E.smethod_5<string>(-2028687986));
									num14 = 1899265772;
									continue;
								case 3u:
									defaultInterpolatedStringHandler2.AppendFormatted(text);
									TacLog.Write(defaultInterpolatedStringHandler2.ToStringAndClear());
									log(_003CModule_003E.smethod_6<string>(-1976260108));
									num14 = 705843500;
									continue;
								case 2u:
									defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(129, 2);
									defaultInterpolatedStringHandler2.AppendLiteral(_003CModule_003E.smethod_5<string>(2072958090));
									num14 = 454521490;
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
					break;
				}
			}
		}
		finally
		{
			if (session != null)
			{
				while (true)
				{
					IL_05b0:
					int num17 = 1024127968;
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)(num17 ^ 0x409C9559)) % 3)
						{
						case 1u:
							goto IL_057e;
						default:
							goto end_IL_0592;
						case 2u:
							break;
						case 0u:
							goto end_IL_0592;
						}
						goto IL_05b0;
						IL_057e:
						((IDisposable)session).Dispose();
						num17 = (int)((num2 * 1600255311) ^ 0x3FCEAE88);
						continue;
						end_IL_0592:
						break;
					}
					break;
				}
			}
		}
	}

	public static void Undo(Action<string> log)
	{
		Session session = Session.Open() ?? throw new TacException(_003CModule_003E.smethod_3<string>(1597521439));
		try
		{
			List<nint> list = TacProfiles(session);
			if (list.Count == 0)
			{
				throw new TacException(_003CModule_003E.smethod_5<string>(-250639873));
			}
			using (List<nint>.Enumerator enumerator = list.GetEnumerator())
			{
				(uint, uint)[] fix = default;
				int num4 = default;
				nint current = default;
				while (true)
				{
					IL_0162:
					int num;
					int num2;
					if (enumerator.MoveNext())
					{
						num = -215206201;
						num2 = -215206201;
					}
					else
					{
						num = -792348257;
						num2 = -792348257;
					}
					while (true)
					{
						uint num3;
						switch ((num3 = (uint)(num ^ -1475220032)) % 11)
						{
						case 10u:
							fix = Fix;
							num = ((int)num3 * -1117001912) ^ 0x2BCB9ADE;
							continue;
						case 9u:
						{
							uint item = fix[num4].Item1;
							session.Delete(current, item);
							num = -1904003305;
							continue;
						}
						case 8u:
							num4++;
							num = (int)((num3 * 1813818563) ^ 0x9434CFB);
							continue;
						case 7u:
							current = enumerator.Current;
							num = -1189778746;
							continue;
						case 4u:
							session.Delete(current, 0u);
							num = ((int)num3 * -119072944) ^ -336060295;
							continue;
						case 3u:
							num = -215206201;
							continue;
						case 2u:
							num4 = 0;
							num = ((int)num3 * -416144047) ^ -1056383344;
							continue;
						case 1u:
						{
							int num5;
							if (num4 >= fix.Length)
							{
								num = -902474185;
								num5 = -902474185;
							}
							else
							{
								num = -173651497;
								num5 = -173651497;
							}
							continue;
						}
						case 0u:
							num = ((int)num3 * -729566527) ^ -1787518952;
							continue;
						default:
							goto end_IL_0114;
						case 5u:
							break;
						case 6u:
							goto end_IL_0114;
						}
						goto IL_0162;
						continue;
						end_IL_0114:
						break;
					}
					break;
				}
			}
			session.Save();
			TacLog.Write(_003CModule_003E.smethod_6<string>(-87470197));
			while (true)
			{
				int num6 = -529610036;
				while (true)
				{
					uint num3;
					switch ((num3 = (uint)(num6 ^ -1475220032)) % 3)
					{
					case 1u:
						goto IL_0197;
					default:
						return;
					case 2u:
						break;
					case 0u:
						return;
					}
					break;
					IL_0197:
					log(_003CModule_003E.smethod_3<string>(-1842849231));
					num6 = -1019561931;
				}
			}
		}
		finally
		{
			if (session != null)
			{
				while (true)
				{
					IL_020a:
					int num7 = -1050493101;
					while (true)
					{
						uint num3;
						switch ((num3 = (uint)(num7 ^ -1475220032)) % 3)
						{
						case 2u:
							goto IL_01d8;
						default:
							goto end_IL_01ec;
						case 0u:
							break;
						case 1u:
							goto end_IL_01ec;
						}
						goto IL_020a;
						IL_01d8:
						((IDisposable)session).Dispose();
						num7 = ((int)num3 * -843941780) ^ 0x2387DB0F;
						continue;
						end_IL_01ec:
						break;
					}
					break;
				}
			}
		}
	}

	private static List<nint> TacProfiles(Session s)
	{
		List<nint> list = new List<nint>();
		string[] tacPrograms = TacPrograms;
		List<string> list2 = default;
		nint valueOrDefault = default;
		nint? num6 = default;
		string text = default;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = default;
		int num5 = default;
		while (true)
		{
			int num = 1777099251;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x58831118)) % 21)
				{
				case 20u:
				{
					list2 = s.ProgramsIn(valueOrDefault);
					int num12;
					int num13;
					if (list2 != null)
					{
						num12 = 240219870;
						num13 = 240219870;
					}
					else
					{
						num12 = 733820254;
						num13 = 733820254;
					}
					num = num12 ^ (int)(num2 * 106030165);
					continue;
				}
				case 19u:
					num6 = s.ProfileOf(text);
					num = (int)((num2 * 1083129049) ^ 0x1D942E45);
					continue;
				case 18u:
					defaultInterpolatedStringHandler.AppendFormatted(string.Join(_003CModule_003E.smethod_5<string>(827298187), list2 ?? new List<string>()));
					defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_5<string>(1534291002));
					num = 474767632;
					continue;
				case 17u:
				{
					int num14;
					if (num5 < tacPrograms.Length)
					{
						num = 1479580900;
						num14 = 1479580900;
					}
					else
					{
						num = 289165630;
						num14 = 289165630;
					}
					continue;
				}
				case 16u:
				{
					int num8;
					int num9;
					if (!num6.HasValue)
					{
						num8 = -2104006175;
						num9 = -2104006175;
					}
					else
					{
						num8 = -1822037348;
						num9 = -1822037348;
					}
					num = num8 ^ ((int)num2 * -238075837);
					continue;
				}
				case 15u:
					defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_3<string>(271765316));
					defaultInterpolatedStringHandler.AppendFormatted(text);
					num = 372921451;
					continue;
				case 14u:
					TacLog.Write(defaultInterpolatedStringHandler.ToStringAndClear());
					num = ((int)num2 * -1724604532) ^ 0x2180774;
					continue;
				case 13u:
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(64, 2);
					num = 1247899503;
					continue;
				case 12u:
					num5++;
					num = 108137796;
					continue;
				case 10u:
					valueOrDefault = num6.GetValueOrDefault();
					num = ((int)num2 * -1035792818) ^ -1202245176;
					continue;
				case 9u:
					num5 = 0;
					num = (int)(num2 * 476774828) ^ -1168698377;
					continue;
				case 8u:
					num = (int)(num2 * 564661494) ^ -1174292189;
					continue;
				case 7u:
					list.Add(valueOrDefault);
					num = 345984683;
					continue;
				case 6u:
					defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_6<string>(-655137511));
					num = 414944188;
					continue;
				case 5u:
					text = tacPrograms[num5];
					num = 22548339;
					continue;
				case 4u:
				{
					int num10;
					int num11;
					if (list2.Count != 0)
					{
						num10 = -1250325995;
						num11 = -1250325995;
					}
					else
					{
						num10 = -900817727;
						num11 = -900817727;
					}
					num = num10 ^ (int)(num2 * 771158520);
					continue;
				}
				case 3u:
				{
					int num7;
					if (!list2.All((string m) => TacPrograms.Contains(Path.GetFileName(m), StringComparer.OrdinalIgnoreCase)))
					{
						num = 1334902841;
						num7 = 1334902841;
					}
					else
					{
						num = 1656017178;
						num7 = 1656017178;
					}
					continue;
				}
				case 2u:
					num = (int)(num2 * 431571330) ^ -158176814;
					continue;
				case 1u:
				{
					int num3;
					int num4;
					if (!list.Contains(valueOrDefault))
					{
						num3 = -990626401;
						num4 = -990626401;
					}
					else
					{
						num3 = -2018906905;
						num4 = -2018906905;
					}
					num = num3 ^ ((int)num2 * -396079561);
					continue;
				}
				case 11u:
					break;
				default:
					return list;
				}
				break;
			}
		}
	}

	internal static List<string> Describe()
	{
		List<string> list = new List<string>();
		Session session = Session.Open();
		List<string> result = default;
		try
		{
			if (session == null)
			{
				goto IL_0029;
			}
			goto IL_01df;
			IL_0029:
			int num = -245437314;
			goto IL_0198;
			IL_0198:
			int num3 = default;
			string text = default;
			List<nint> list2 = default;
			string[] tacPrograms = default;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -2049100315)) % 13)
				{
				case 12u:
					result = list;
					num = ((int)num2 * -663868834) ^ -243510816;
					continue;
				case 11u:
					break;
				case 10u:
					num3++;
					num = ((int)num2 * -551794128) ^ -990470013;
					continue;
				case 9u:
				{
					nint? num4 = session.ProfileOf(text);
					string item;
					if (num4.HasValue)
					{
						nint valueOrDefault = num4.GetValueOrDefault();
						DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(21, 3);
						defaultInterpolatedStringHandler.AppendFormatted(text);
						defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_4<string>(-497424504));
						defaultInterpolatedStringHandler.AppendFormatted(string.Join(_003CModule_003E.smethod_6<string>(-1269293876), session.ProgramsIn(valueOrDefault) ?? new List<string>()));
						defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_5<string>(-430195569));
						defaultInterpolatedStringHandler.AppendFormatted(list2.Contains(valueOrDefault) ? _003CModule_003E.smethod_3<string>(1109272351) : _003CModule_003E.smethod_5<string>(-1373013944));
						item = defaultInterpolatedStringHandler.ToStringAndClear();
					}
					else
					{
						item = text + _003CModule_003E.smethod_5<string>(-803072485);
					}
					list.Add(item);
					num = -416995408;
					continue;
				}
				case 7u:
					result = list;
					num = (int)(num2 * 389671052) ^ -153771737;
					continue;
				case 6u:
					num3 = 0;
					num = (int)((num2 * 575395969) ^ 0xB72BB7B);
					continue;
				case 5u:
					text = tacPrograms[num3];
					num = -257850959;
					continue;
				case 4u:
					list.Add(_003CModule_003E.smethod_6<string>(1766123826));
					num = -362491047;
					continue;
				case 2u:
					tacPrograms = TacPrograms;
					num = ((int)num2 * -2141882876) ^ -426331619;
					continue;
				case 0u:
					goto IL_0179;
				default:
					goto end_IL_000c;
				case 3u:
					goto IL_01df;
				case 1u:
					goto end_IL_000c;
				case 8u:
					goto end_IL_000c;
				}
				break;
				IL_0179:
				int num5;
				if (num3 >= tacPrograms.Length)
				{
					num = -1749194726;
					num5 = -1749194726;
				}
				else
				{
					num = -452129099;
					num5 = -452129099;
				}
			}
			goto IL_0029;
			IL_01df:
			list2 = TacProfiles(session);
			num = -1862262887;
			goto IL_0198;
			end_IL_000c:;
		}
		finally
		{
			if (session != null)
			{
				while (true)
				{
					IL_0228:
					int num6 = -1041322953;
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)(num6 ^ -2049100315)) % 3)
						{
						case 2u:
							goto IL_01f6;
						default:
							goto end_IL_020a;
						case 0u:
							break;
						case 1u:
							goto end_IL_020a;
						}
						goto IL_0228;
						IL_01f6:
						((IDisposable)session).Dispose();
						num6 = (int)((num2 * 1555481403) ^ 0xF6DDF76);
						continue;
						end_IL_020a:
						break;
					}
					break;
				}
			}
		}
		return result;
	}

	[DllImport("nvapi64.dll", CallingConvention = CallingConvention.Cdecl)]
	private static extern nint nvapi_QueryInterface(uint id);

	private static T Api<T>(uint id) where T : Delegate
	{
		nint num = nvapi_QueryInterface(id);
		if (num == IntPtr.Zero)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(36, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_5<string>(-1093356257));
			defaultInterpolatedStringHandler.AppendFormatted(id, _003CModule_003E.smethod_5<string>(305536062));
			defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_2<string>(303065385));
			throw new InvalidOperationException(defaultInterpolatedStringHandler.ToStringAndClear());
		}
		return Marshal.GetDelegateForFunctionPointer<T>(num);
	}
}
