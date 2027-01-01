namespace Union;

/// <summary>Holds the latest vehicle values. Draws nothing.</summary>
public static class HUDManager
{
	static Speedometer host;
	static Scene dataScene;
	static HUDData? data;

	/// <summary>Null when the HUD should be hidden.</summary>
	public static HUDData? Data => dataScene == Game.ActiveScene ? data : null;

	public static void Set( HUDData value )
	{
		if ( Application.IsDedicatedServer || !Game.ActiveScene.IsValid() ) return;

		EnsureHost();
		data = value;
		dataScene = Game.ActiveScene;
	}

	public static void Clear() => data = null;

	static void EnsureHost()
	{
		if ( host.IsValid() && host.Scene == Game.ActiveScene ) return;

		host = Game.ActiveScene.GetAllComponents<Speedometer>().FirstOrDefault();
		if ( host.IsValid() ) return;

		var go = new GameObject( true, "Union Speedometer" );
		go.Flags |= GameObjectFlags.NotSaved | GameObjectFlags.NotNetworked;
		go.Components.Create<ScreenPanel>();
		host = go.Components.Create<Speedometer>();
	}
}
