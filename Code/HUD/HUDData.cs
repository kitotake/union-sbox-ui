namespace Union;

/// <summary>A snapshot of the vehicle, supplied by the game.</summary>
/// <param name="SpeedKmh">Speed in km/h.</param>
/// <param name="Rpm">Engine revolutions per minute.</param>
/// <param name="Fuel">0 to 1, or null when the vehicle has no fuel.</param>
/// <param name="MaxRpm">Top of the dial.</param>
public readonly record struct HUDData( float SpeedKmh, float Rpm, float? Fuel, float MaxRpm = 8000f );
