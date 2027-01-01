namespace Union;

/// <summary>Stacking, queueing and expiry. Draws nothing.</summary>
public static class ToastManager
{
	static readonly List<ToastData> visible = new();
	static readonly Queue<ToastData> waiting = new();
	static ToastPanel host;

	public static IReadOnlyList<ToastData> Visible => visible;

	public static ToastData Add( ToastData toast )
	{
		if ( Application.IsDedicatedServer || !Game.ActiveScene.IsValid() ) return null;

		EnsureHost();
		waiting.Enqueue( toast );
		Update();
		return toast;
	}

	/// <summary>Removes a toast now (its exit animation still plays).</summary>
	public static void Remove( ToastData toast ) => visible.Remove( toast );

	public static void Clear()
	{
		visible.Clear();
		waiting.Clear();
	}

	internal static void Update()
	{
		visible.RemoveAll( t => t.Age >= t.Duration );

		while ( visible.Count < UIConfig.MaxToasts && waiting.TryDequeue( out var next ) )
		{
			next.Age = 0;
			visible.Add( next );
		}
	}

	static void EnsureHost()
	{
		if ( host.IsValid() && host.Scene == Game.ActiveScene ) return;

		// A new scene must not inherit the previous one's toasts
		Clear();
		host = Game.ActiveScene.GetAllComponents<ToastPanel>().FirstOrDefault();
		if ( host.IsValid() ) return;

		var go = new GameObject( true, "Union Toasts" );
		go.Flags |= GameObjectFlags.NotSaved | GameObjectFlags.NotNetworked;
		go.Components.Create<ScreenPanel>().ZIndex = 200;
		host = go.Components.Create<ToastPanel>();
	}
}
