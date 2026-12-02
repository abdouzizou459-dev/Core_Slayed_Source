using System;
using System.Collections.Generic;

namespace PanelLoop.Core.Tac;

public sealed class VaultApk
{
	public string File { get; set; } = "";

	public string Sha256 { get; set; } = "";

	public string Version { get; set; } = "";

	public List<string> Abis { get; set; } = new List<string>();

	public long Bytes { get; set; }

	public string OriginalPath { get; set; } = "";

	public DateTime Saved { get; set; }
}
