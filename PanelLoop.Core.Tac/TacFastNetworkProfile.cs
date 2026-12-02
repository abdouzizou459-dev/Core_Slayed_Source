using System;

namespace PanelLoop.Core.Tac;

public static class TacFastNetworkProfile
{
	public static VmSize Size(PcSpec pc, VmSize max)
	{
		VmSize vmSize = TacVmSize.Recommend(pc, max);
		return TacVmSize.Clamp(vmSize with
		{
			Cores = Math.Min(6, vmSize.Cores)
		}, max);
	}
}
