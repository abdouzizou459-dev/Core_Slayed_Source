using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace PanelLoop.Core.Features;

public static class TacRuntimeInspection
{
	[CompilerGenerated]
	private sealed class _003CFindings_003Ed__2 : IEnumerable<string>, IEnumerable, IEnumerator<string>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private string _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		string IEnumerator<string>.Current => _003C_003E2__current;

		object IEnumerator.Current => _003C_003E2__current;

		public _003CFindings_003Ed__2(int _003C_003E1__state)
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
				int num2 = -1787727336;
				while (true)
				{
					uint num3;
					switch ((num3 = (uint)(num2 ^ -499056309)) % 18)
					{
					case 17u:
						switch (num)
						{
						case 0:
							goto IL_0034;
						case 1:
							goto IL_0045;
						case 2:
							goto IL_0056;
						case 3:
							goto IL_0067;
						}
						num2 = ((int)num3 * -2102859032) ^ -1770685050;
						continue;
					case 15u:
						goto IL_0034;
					case 3u:
						goto IL_0045;
					case 14u:
						goto IL_0056;
					case 13u:
						goto IL_0067;
					case 12u:
					{
						int num6;
						int num7;
						if (Debugger.IsAttached)
						{
							num6 = 686220596;
							num7 = 686220596;
						}
						else
						{
							num6 = 1996042524;
							num7 = 1996042524;
						}
						num2 = num6 ^ (int)(num3 * 2144874596);
						continue;
					}
					case 11u:
						num2 = ((int)num3 * -1892452013) ^ -1015543792;
						continue;
					case 10u:
						_003C_003E1__state = 3;
						num2 = (int)(num3 * 812438405) ^ -126932369;
						continue;
					case 8u:
						_003C_003E2__current = _003CModule_003E.smethod_5<string>(-1817254035);
						num2 = -851353473;
						continue;
					case 7u:
					{
						int num8;
						int num9;
						if (SafeLocalDebugger())
						{
							num8 = 792799834;
							num9 = 792799834;
						}
						else
						{
							num8 = 948661773;
							num9 = 948661773;
						}
						num2 = num8 ^ (int)(num3 * 917242274);
						continue;
					}
					case 6u:
					{
						int num5;
						if (!ProfilerConfigured(Environment.GetEnvironmentVariable))
						{
							num2 = -31957057;
							num5 = -31957057;
						}
						else
						{
							num2 = -1680348273;
							num5 = -1680348273;
						}
						continue;
					}
					case 0u:
					{
						int num4;
						if (!SafeRemoteDebugger())
						{
							num2 = -1608262329;
							num4 = -1608262329;
						}
						else
						{
							num2 = -2037856095;
							num4 = -2037856095;
						}
						continue;
					}
					case 5u:
						break;
					case 1u:
						return false;
					default:
						return false;
					case 4u:
						return true;
					case 9u:
						_003C_003E2__current = _003CModule_003E.smethod_3<string>(-1832071444);
						_003C_003E1__state = 1;
						return true;
					case 16u:
						{
							_003C_003E2__current = _003CModule_003E.smethod_5<string>(-2003692493);
							_003C_003E1__state = 2;
							return true;
						}
						IL_0045:
						_003C_003E1__state = -1;
						num2 = -2032501210;
						continue;
						IL_0034:
						_003C_003E1__state = -1;
						num2 = -861945277;
						continue;
						IL_0067:
						_003C_003E1__state = -1;
						num2 = -31957057;
						continue;
						IL_0056:
						_003C_003E1__state = -1;
						num2 = -1608262329;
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
			goto IL_0090;
			IL_000d:
			int num = -279656701;
			goto IL_0067;
			IL_0067:
			_003CFindings_003Ed__2 result = default;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -496159407)) % 6)
				{
				case 5u:
					break;
				case 4u:
				{
					int num3;
					int num4;
					if (_003C_003El__initialThreadId != Environment.CurrentManagedThreadId)
					{
						num3 = 1186823896;
						num4 = 1186823896;
					}
					else
					{
						num3 = 224179838;
						num4 = 224179838;
					}
					num = num3 ^ (int)(num2 * 997410440);
					continue;
				}
				case 3u:
					_003C_003E1__state = 0;
					num = ((int)num2 * -1227895168) ^ -370770385;
					continue;
				case 0u:
					result = this;
					num = (int)(num2 * 632262223) ^ -1110020385;
					continue;
				case 1u:
					goto IL_0090;
				default:
					return result;
				}
				break;
			}
			goto IL_000d;
			IL_0090:
			result = new _003CFindings_003Ed__2(0);
			num = -1553033539;
			goto IL_0067;
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<string>)this).GetEnumerator();
		}
	}

	[DllImport("kernel32.dll")]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool IsDebuggerPresent();

	[DllImport("kernel32.dll", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool CheckRemoteDebuggerPresent(nint process, [MarshalAs(UnmanagedType.Bool)] out bool present);

	[IteratorStateMachine(typeof(_003CFindings_003Ed__2))]
	public static IEnumerable<string> Findings()
	{
		//yield-return decompiler failed: Unable to find new state assignment for yield return
		return new _003CFindings_003Ed__2(-2);
	}

	internal static bool ProfilerConfigured(Func<string, string?> get)
	{
		bool flag = AnyTrue(get, _003CModule_003E.smethod_2<string>(1983998518), _003CModule_003E.smethod_5<string>(1718193905), _003CModule_003E.smethod_4<string>(-238787338));
		bool flag2 = default;
		while (true)
		{
			int num = -150911121;
			while (true)
			{
				switch ((uint)(num ^ -1655932888) % 3u)
				{
				case 2u:
					goto IL_0039;
				case 0u:
					break;
				default:
					return flag & flag2;
				}
				break;
				IL_0039:
				flag2 = AnySet(get, _003CModule_003E.smethod_5<string>(-805608040), _003CModule_003E.smethod_4<string>(976410091), _003CModule_003E.smethod_4<string>(747869414), _003CModule_003E.smethod_5<string>(-619169582), _003CModule_003E.smethod_2<string>(524417406), _003CModule_003E.smethod_6<string>(-224957838), _003CModule_003E.smethod_6<string>(-1827400100), _003CModule_003E.smethod_6<string>(-2098663797), _003CModule_003E.smethod_2<string>(-510871173), _003CModule_003E.smethod_5<string>(-232527142), _003CModule_003E.smethod_3<string>(-1133984142), _003CModule_003E.smethod_2<string>(1040997727));
				num = -437310868;
			}
		}
	}

	private static bool SafeLocalDebugger()
	{
		bool result = default;
		try
		{
			result = IsDebuggerPresent();
		}
		catch
		{
			while (true)
			{
				IL_0037:
				int num = -483624129;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -1953446893)) % 3)
					{
					case 2u:
						goto IL_000b;
					default:
						goto end_IL_001a;
					case 0u:
						break;
					case 1u:
						goto end_IL_001a;
					}
					goto IL_0037;
					IL_000b:
					result = false;
					num = (int)(num2 * 209293089) ^ -945747981;
					continue;
					end_IL_001a:
					break;
				}
				break;
			}
		}
		return result;
	}

	private static bool SafeRemoteDebugger()
	{
		try
		{
			bool present;
			return CheckRemoteDebuggerPresent(Process.GetCurrentProcess().Handle, out present) & present;
		}
		catch
		{
			return false;
		}
	}

	private static bool AnySet(Func<string, string?> get, params string[] names)
	{
		Func<string, string?> get2 = default;
		while (true)
		{
			int num = 72257125;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x462E8546)) % 3)
				{
				case 1u:
					goto IL_0008;
				case 0u:
					break;
				default:
					return names.Any((string name) => !string.IsNullOrWhiteSpace(get2(name)));
				}
				break;
				IL_0008:
				get2 = get;
				num = ((int)num2 * -1829833882) ^ -2131542695;
			}
		}
	}

	private static bool AnyTrue(Func<string, string?> get, params string[] names)
	{
		return names.Any((string name) =>
		{
			string text = get(name)?.Trim();
			while (true)
			{
				int num = -1906966709;
				while (true)
				{
					switch ((uint)(num ^ -2142792492) % 5u)
					{
					case 4u:
					{
						int num3;
						if (string.Equals(text, _003CModule_003E.smethod_4<string>(2071807909), StringComparison.OrdinalIgnoreCase))
						{
							num = -1573479399;
							num3 = -1573479399;
						}
						else
						{
							num = -203227562;
							num3 = -203227562;
						}
						continue;
					}
					case 3u:
					{
						int num2;
						if (text == _003CModule_003E.smethod_4<string>(-1272749657))
						{
							num = -1573479399;
							num2 = -1573479399;
						}
						else
						{
							num = -1343972483;
							num2 = -1343972483;
						}
						continue;
					}
					case 2u:
						break;
					default:
						return true;
					case 1u:
						return string.Equals(text, _003CModule_003E.smethod_6<string>(1362400472), StringComparison.OrdinalIgnoreCase);
					}
					break;
				}
			}
		});
	}
}
