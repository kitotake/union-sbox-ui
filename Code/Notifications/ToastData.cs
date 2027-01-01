namespace Union;

public enum ToastType { Success, Warning, Info, Error }

/// <summary>One notification.</summary>
public sealed class ToastData
{
	public string Title { get; init; }
	public string Description { get; init; }
	public ToastType Type { get; init; }
	public float Duration { get; init; }
	public string Icon { get; init; }
	public string Badge { get; init; }

	/// <summary>0 to 1, null for no bar. Can be changed while the toast is visible.</summary>
	public float? Progress { get; set; }

	/// <summary>Time since the toast became visible.</summary>
	internal RealTimeSince Age { get; set; }

	internal string IconName => Icon ?? Type switch
	{
		ToastType.Success => "check_circle_outline",
		ToastType.Warning => "warning_amber",
		ToastType.Error => "error_outline",
		_ => "info"
	};
}
