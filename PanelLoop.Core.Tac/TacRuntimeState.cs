namespace PanelLoop.Core.Tac;

public sealed class TacRuntimeState
{
	public string LastRenderer { get; set; } = "";

	public int PubgFrameMode { get; set; } = -1;

	public int PubgWidth { get; set; }

	public int PubgHeight { get; set; }

	public int PubgDpi { get; set; }

	public int SurfaceWidth { get; set; }

	public int SurfaceHeight { get; set; }

	public TacSurfaceMode SurfaceMode { get; set; }
}
