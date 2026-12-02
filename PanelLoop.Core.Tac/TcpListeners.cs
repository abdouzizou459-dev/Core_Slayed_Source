using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace PanelLoop.Core.Tac;

public static class TcpListeners
{
	private struct MIB_TCPROW_OWNER_PID
	{
		public uint state;

		public uint localAddr;

		public uint localPort;

		public uint remoteAddr;

		public uint remotePort;

		public uint owningPid;
	}

	[CompilerGenerated]
	private sealed class _003CAll_003Ed__0 : IEnumerable<(int Port, int Pid)>, IEnumerable, IEnumerator<(int Port, int Pid)>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private (int Port, int Pid) _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		private List<MIB_TCPROW_OWNER_PID>.Enumerator _003C_003E7__wrap1;

		(int Port, int Pid) IEnumerator<(int Port, int Pid)>.Current => _003C_003E2__current;

		object IEnumerator.Current => _003C_003E2__current;

		public _003CAll_003Ed__0(int _003C_003E1__state)
		{
			while (true)
			{
				int num = 1809748922;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ 0x4C3B81F1)) % 3)
					{
					case 1u:
						goto IL_0008;
					case 0u:
						break;
					default:
						_003C_003El__initialThreadId = Environment.CurrentManagedThreadId;
						return;
					}
					break;
					IL_0008:
					this._003C_003E1__state = _003C_003E1__state;
					num = ((int)num2 * -298259411) ^ -1075137831;
				}
			}
		}

		void IDisposable.Dispose()
		{
			int num = _003C_003E1__state;
			while (true)
			{
				int num2 = -1976395122;
				while (true)
				{
					uint num3;
					switch ((num3 = (uint)(num2 ^ -52369593)) % 4)
					{
					case 1u:
					{
						int num4;
						int num5;
						if (num != -3)
						{
							num4 = 1227439880;
							num5 = 1227439880;
						}
						else
						{
							num4 = 1774627275;
							num5 = 1774627275;
						}
						num2 = num4 ^ ((int)num3 * -893483377);
						continue;
					}
					case 0u:
						if (num == 1)
						{
							num2 = (int)((num3 * 1447929902) ^ 0x12CDFFFC);
							continue;
						}
						goto IL_0072;
					case 2u:
						break;
					default:
						{
							try
							{
							}
							finally
							{
								_003C_003Em__Finally1();
							}
							goto IL_0072;
						}
						IL_0072:
						_003C_003E7__wrap1 = default;
						_003C_003E1__state = -2;
						return;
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
				MIB_TCPROW_OWNER_PID current = default;
				while (true)
				{
					IL_0233:
					int num2 = -260458324;
					while (true)
					{
						uint num3;
						switch ((num3 = (uint)(num2 ^ -9762288)) % 20)
						{
						case 19u:
							_003C_003E7__wrap1 = Table().GetEnumerator();
							num2 = (int)(num3 * 1154432015) ^ -1127890353;
							continue;
						case 18u:
						{
							int num8;
							int num9;
							if (num == 1)
							{
								num8 = 1970762405;
								num9 = 1970762405;
							}
							else
							{
								num8 = 1970384173;
								num9 = 1970384173;
							}
							num2 = num8 ^ (int)(num3 * 857698403);
							continue;
						}
						case 17u:
							_003C_003E1__state = -1;
							num2 = -2005770577;
							continue;
						case 16u:
							_003C_003Em__Finally1();
							num2 = ((int)num3 * -1086993947) ^ 0x22A22;
							continue;
						case 14u:
							_003C_003E1__state = -3;
							num2 = ((int)num3 * -72740782) ^ 0x136789C4;
							continue;
						case 13u:
							_003C_003E1__state = 1;
							num2 = (int)(num3 * 485309737) ^ -1142345003;
							continue;
						case 12u:
							num2 = (int)((num3 * 1245596409) ^ 0x13685562);
							continue;
						case 11u:
							result = false;
							num2 = ((int)num3 * -785103053) ^ 0x23E0CDB7;
							continue;
						case 10u:
						{
							int num7;
							if (_003C_003E7__wrap1.MoveNext())
							{
								num2 = -289909407;
								num7 = -289909407;
							}
							else
							{
								num2 = -734387344;
								num7 = -734387344;
							}
							continue;
						}
						case 9u:
							result = false;
							num2 = (int)((num3 * 1814774571) ^ 0x7E9D67B4);
							continue;
						case 8u:
							result = true;
							num2 = ((int)num3 * -1235047682) ^ 0x797E1517;
							continue;
						case 7u:
							_003C_003E1__state = -3;
							num2 = -224907574;
							continue;
						case 6u:
							_003C_003E7__wrap1 = default;
							num2 = (int)(num3 * 1834334880) ^ -1379568767;
							continue;
						case 5u:
							_003C_003E2__current = (Port: PortOf(current.localPort), Pid: (int)current.owningPid);
							num2 = (int)(num3 * 201401806) ^ -1792593501;
							continue;
						case 4u:
						{
							int num5;
							int num6;
							if (num == 0)
							{
								num5 = -1123473527;
								num6 = -1123473527;
							}
							else
							{
								num5 = -1975584714;
								num6 = -1975584714;
							}
							num2 = num5 ^ (int)(num3 * 1324319821);
							continue;
						}
						case 1u:
						{
							current = _003C_003E7__wrap1.Current;
							int num4;
							if (current.state != 2)
							{
								num2 = -224907574;
								num4 = -224907574;
							}
							else
							{
								num2 = -1039118179;
								num4 = -1039118179;
							}
							continue;
						}
						default:
							goto end_IL_01d1;
						case 0u:
							break;
						case 2u:
							goto end_IL_01d1;
						case 3u:
							goto end_IL_01d1;
						case 15u:
							goto end_IL_01d1;
						}
						goto IL_0233;
						continue;
						end_IL_01d1:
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
			while (true)
			{
				int num = 1198871979;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ 0x5409A926)) % 3)
					{
					case 2u:
						goto IL_0009;
					default:
						return;
					case 0u:
						break;
					case 1u:
						return;
					}
					break;
					IL_0009:
					((IDisposable)_003C_003E7__wrap1/*cast due to constrained. prefix*/).Dispose();
					num = (int)((num2 * 2004876598) ^ 0x4F0EA5);
				}
			}
		}

		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}

		IEnumerator<(int Port, int Pid)> IEnumerable<(int Port, int Pid)>.GetEnumerator()
		{
			if (_003C_003E1__state == -2)
			{
				goto IL_0055;
			}
			goto IL_0092;
			IL_0055:
			int num = 839688827;
			goto IL_0069;
			IL_0069:
			_003CAll_003Ed__0 result = default;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x63D3503C)) % 6)
				{
				case 5u:
				{
					int num3;
					int num4;
					if (_003C_003El__initialThreadId == Environment.CurrentManagedThreadId)
					{
						num3 = -1134299731;
						num4 = -1134299731;
					}
					else
					{
						num3 = -636214580;
						num4 = -636214580;
					}
					num = num3 ^ (int)(num2 * 1347596385);
					continue;
				}
				case 4u:
					_003C_003E1__state = 0;
					result = this;
					num = ((int)num2 * -720425167) ^ 0x5126517A;
					continue;
				case 3u:
					break;
				case 0u:
					num = ((int)num2 * -857482441) ^ 0x210EB440;
					continue;
				case 1u:
					goto IL_0092;
				default:
					return result;
				}
				break;
			}
			goto IL_0055;
			IL_0092:
			result = new _003CAll_003Ed__0(0);
			num = 42565872;
			goto IL_0069;
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<(int, int)>)this).GetEnumerator();
		}
	}

	private const int AF_INET = 2;

	private const uint MIB_TCP_STATE_LISTEN = 2u;

	private const int TCP_TABLE_OWNER_PID_ALL = 5;

	private const uint NO_ERROR = 0u;

	[IteratorStateMachine(typeof(_003CAll_003Ed__0))]
	public static IEnumerable<(int Port, int Pid)> All()
	{
		//yield-return decompiler failed: Missing enumeratorCtor.Body
		return new _003CAll_003Ed__0(-2);
	}

	public static int? ListenerPid(int port)
	{
		IEnumerator<(int, int)> enumerator = ((IEnumerable<(int, int)>)new _003CAll_003Ed__0(-2)).GetEnumerator();
		uint num3;
		try
		{
			int item2 = default;
			int item = default;
			while (true)
			{
				IL_009b:
				int num;
				int num2;
				if (!enumerator.MoveNext())
				{
					num = -2097844324;
					num2 = -2097844324;
				}
				else
				{
					num = -1154859872;
					num2 = -1154859872;
				}
				while (true)
				{
					switch ((num3 = (uint)(num ^ -502992190)) % 6)
					{
					case 5u:
						num = -1154859872;
						continue;
					case 4u:
					{
						(int, int) current = enumerator.Current;
						item2 = current.Item1;
						item = current.Item2;
						num = -754900222;
						continue;
					}
					case 2u:
					{
						int num4;
						int num5;
						if (item2 != port)
						{
							num4 = 1844025113;
							num5 = 1844025113;
						}
						else
						{
							num4 = 1203667711;
							num5 = 1203667711;
						}
						num = num4 ^ (int)(num3 * 562982380);
						continue;
					}
					default:
						goto end_IL_0065;
					case 1u:
						break;
					case 0u:
						goto end_IL_0065;
					case 3u:
						return item;
					}
					goto IL_009b;
					continue;
					end_IL_0065:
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
					IL_00ea:
					int num6 = -418010970;
					while (true)
					{
						switch ((num3 = (uint)(num6 ^ -502992190)) % 3)
						{
						case 2u:
							goto IL_00b8;
						default:
							goto end_IL_00cc;
						case 0u:
							break;
						case 1u:
							goto end_IL_00cc;
						}
						goto IL_00ea;
						IL_00b8:
						enumerator.Dispose();
						num6 = (int)(num3 * 451723666) ^ -1588171875;
						continue;
						end_IL_00cc:
						break;
					}
					break;
				}
			}
		}
		int? result = null;
		num3 = 1336612630u;
		return result;
	}

	private static List<MIB_TCPROW_OWNER_PID> Table()
	{
		List<MIB_TCPROW_OWNER_PID> list = new List<MIB_TCPROW_OWNER_PID>();
		int pdwSize = 0;
		int num7 = default;
		nint num5 = default;
		int num6 = default;
		List<MIB_TCPROW_OWNER_PID> result = default;
		int num8 = default;
		while (true)
		{
			int num = -1575004133;
			while (true)
			{
				int num10;
				uint num2;
				switch ((num2 = (uint)(num ^ -2089091544)) % 4)
				{
				case 3u:
				{
					GetExtendedTcpTable(IntPtr.Zero, ref pdwSize, bOrder: false, 2, 5, 0);
					int num11;
					if (pdwSize <= 0)
					{
						num10 = 619450170;
						num11 = 619450170;
					}
					else
					{
						num10 = 1295343477;
						num11 = 1295343477;
					}
					goto IL_0035;
				}
				case 0u:
					break;
				default:
				{
					nint num3 = Marshal.AllocHGlobal(pdwSize);
					try
					{
						if (GetExtendedTcpTable(num3, ref pdwSize, bOrder: false, 2, 5, 0) != 0)
						{
							goto IL_00ba;
						}
						goto IL_0155;
						IL_00ba:
						int num4 = -1527215695;
						goto IL_011a;
						IL_011a:
						while (true)
						{
							switch ((num2 = (uint)(num4 ^ -2089091544)) % 10)
							{
							case 9u:
								num7++;
								num5 += num6;
								num4 = (int)((num2 * 594004580) ^ 0x550C449D);
								continue;
							case 7u:
								num6 = Marshal.SizeOf<MIB_TCPROW_OWNER_PID>();
								num7 = 0;
								num4 = ((int)num2 * -140465665) ^ -87964954;
								continue;
							case 6u:
								break;
							case 5u:
								goto IL_00c1;
							case 4u:
								num5 = num3 + 4;
								num4 = ((int)num2 * -1369255871) ^ -1715219227;
								continue;
							case 3u:
								list.Add(Marshal.PtrToStructure<MIB_TCPROW_OWNER_PID>(num5));
								num4 = -327391523;
								continue;
							case 1u:
								result = list;
								num4 = ((int)num2 * -1234197179) ^ -1563148141;
								continue;
							default:
								goto end_IL_006f;
							case 8u:
								goto IL_0155;
							case 2u:
								goto end_IL_006f;
							case 0u:
								return result;
							}
							break;
							IL_00c1:
							int num9;
							if (num7 >= num8)
							{
								num4 = -1031557314;
								num9 = -1031557314;
							}
							else
							{
								num4 = -1359814399;
								num9 = -1359814399;
							}
						}
						goto IL_00ba;
						IL_0155:
						num8 = Marshal.ReadInt32(num3);
						num4 = -1604950060;
						goto IL_011a;
						end_IL_006f:;
					}
					catch (Exception ex) when ((ex is DllNotFoundException || ex is EntryPointNotFoundException) ? true : false)
					{
					}
					finally
					{
						Marshal.FreeHGlobal(num3);
					}
					return list;
				}
				case 2u:
					return list;
				}
				break;
				IL_0035:
				num = num10 ^ (int)(num2 * 497050664);
			}
		}
	}

	private static int PortOf(uint field)
	{
		return (int)(((field & 0xFF) << 8) | ((field >> 8) & 0xFF));
	}

	[DllImport("iphlpapi.dll", SetLastError = true)]
	private static extern uint GetExtendedTcpTable(nint pTcpTable, ref int pdwSize, bool bOrder, int ulAf, int tableClass, int reserved);
}
