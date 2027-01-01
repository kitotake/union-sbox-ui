namespace Union;

/// <summary>Public entry point. Everything here is local to the client that calls it.</summary>
public static class UnionUI
{
	/// <summary>Shows a toast. Returns it so its progress can be updated, or null on a dedicated server.</summary>
	/// <param name="duration">Seconds. Null uses <see cref="UIConfig.ToastDuration"/>.</param>
	/// <param name="icon">Material Icons name. Null uses the type's icon, "" hides it.</param>
	/// <param name="progress">0 to 1. Null hides the bar.</param>
	/// <param name="badge">Small pill at the top right, such as "+250 XP".</param>
	public static ToastData Notify( string title, string description, ToastType type = ToastType.Info,
		float? duration = null, string icon = null, float? progress = null, string badge = null )
		=> ToastManager.Add( new ToastData
		{
			Title = title,
			Description = description,
			Type = type,
			Duration = duration ?? UIConfig.ToastDuration,
			Icon = icon,
			Progress = progress,
			Badge = badge
		} );

	/// <summary>Shows or updates the speedometer with values from your vehicle.</summary>
	/// <param name="fuel">0 to 1. Null hides the fuel gauge.</param>
	public static void SetVehicle( float speedKmh, float rpm, float? fuel = null, float maxRpm = 8000f )
		=> HUDManager.Set( new HUDData( speedKmh, rpm, fuel, maxRpm ) );

	/// <summary>Hides the speedometer, for example when leaving the vehicle.</summary>
	public static void HideVehicle() => HUDManager.Clear();
}
