namespace Union;

/// <summary>Where the toast stack sits on screen.</summary>
public enum ToastPosition
{
	TopLeft, TopCenter, TopRight,
	BottomLeft, BottomCenter, BottomRight
}

/// <summary>Global, client-side settings of the addon.</summary>
public static class UIConfig
{
	public static ToastPosition ToastPosition { get; set; } = ToastPosition.TopRight;

	/// <summary>Seconds a toast stays visible when no duration is given.</summary>
	public static float ToastDuration { get; set; } = 4f;

	/// <summary>Toasts shown at once. Extra ones wait in a queue.</summary>
	public static int MaxToasts { get; set; } = 5;

	/// <summary>Higher value = faster needle.</summary>
	public static float HudSmoothing { get; set; } = 10f;
}
