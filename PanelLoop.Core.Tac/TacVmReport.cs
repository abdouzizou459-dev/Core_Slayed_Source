using System;
using System.Collections.Generic;

namespace PanelLoop.Core.Tac;

public sealed class TacVmReport
{
	public TacVmState State { get; init; }

	public string Headline { get; init; } = "";

	public string Detail { get; init; } = "";

	public bool SafeToClear { get; init; }

	public IReadOnlyList<int> StuckPids { get; init; } = Array.Empty<int>();

	public IReadOnlyList<StuckProcess> Processes { get; init; } = Array.Empty<StuckProcess>();

	public IReadOnlyList<string> Evidence { get; init; } = Array.Empty<string>();

	public bool BootHang { get; init; }

	public bool Occupied => State != TacVmState.Stopped;
}
