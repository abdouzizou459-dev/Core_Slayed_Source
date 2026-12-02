namespace PanelLoop.Core.Tac;

public sealed class HostCheck
{
	public bool HypervisorOn { get; init; }

	public bool MemoryIntegrityOn { get; init; }

	public bool VbsOn { get; init; }

	public TacVmEngine Engine { get; init; }

	public bool EngineSeenRunning { get; init; }
}
