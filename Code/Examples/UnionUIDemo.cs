namespace Union;

/// <summary>
/// Test component, optional. Add it to any GameObject and press Play.
/// Its sliders are test values only; in a real game feed UnionUI.SetVehicle from your vehicle.
/// </summary>
public sealed class UnionUIDemo : Component
{
	[Property] public bool ShowSpeedometer { get; set; } = true;
	[Property, Range( 0, 320 )] public float SpeedKmh { get; set; } = 184;
	[Property, Range( 0, 8000 )] public float Rpm { get; set; } = 6500;
	[Property, Range( 0, 1 )] public float Fuel { get; set; } = 0.15f;
	[Property] public bool ShowToastsOnStart { get; set; } = true;

	protected override void OnStart()
	{
		if ( ShowToastsOnStart ) TestToasts();
	}

	protected override void OnUpdate()
	{
		if ( ShowSpeedometer ) UnionUI.SetVehicle( SpeedKmh, Rpm, Fuel );
		else UnionUI.HideVehicle();
	}

	protected override void OnDisabled() => UnionUI.HideVehicle();

	[Button( "Test toasts" )]
	public void TestToasts()
	{
		if ( !Game.IsPlaying ) return;

		UnionUI.Notify( "Objective completed", "Secure the perimeter (+250 XP)", ToastType.Success, 8, progress: 0.58f, badge: "+250 XP" );
		UnionUI.Notify( "Low ammunition", "Secondary weapon near empty (3/30)", ToastType.Warning, 8 );
		UnionUI.Notify( "Inventory full", "Cannot pick up Scrap Metal", ToastType.Info, 8 );
		UnionUI.Notify( "Connection error", "Unable to reach the server", ToastType.Error, 8 );
	}
}
