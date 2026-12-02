namespace PanelLoop.Core.Stream;

public enum StreamState
{
	Off,
	WaitingForTac,
	Windowed,
	Active,
	NeedsAdmin,
	Error
}
