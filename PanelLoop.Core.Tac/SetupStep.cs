namespace PanelLoop.Core.Tac;

public sealed class SetupStep
{
	public required string Id { get; init; }

	public required string Title { get; init; }

	public required string Detail { get; init; }

	public StepState State { get; set; } = StepState.Unknown;

	public string Note { get; set; } = "";

	public bool Manual { get; init; }

	public bool Ready => State == StepState.Ready;
}
