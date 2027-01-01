using System;
using Sandbox.UI;

namespace Union;

/// <summary>
/// Draws the dial in a 920x670 design space scaled to the panel. Angles are clockwise degrees from the right.
/// </summary>
public sealed class SpeedometerGauge : Panel
{
	public float Speed { get; set; }
	public float Rpm { get; set; }
	public float MaxRpm { get; set; } = 8000f;
	public float Fuel { get; set; }
	public bool HasFuel { get; set; }

	const float Start = 139f;     // angle of 0 rpm
	const float ValueSweep = 214f; // 0 to max rpm
	const float ArcSweep = 221f;   // the red arc runs a little past max

	static readonly Color Cyan = Color.FromBytes( 55, 208, 232 );
	static readonly Color Orange = Color.FromBytes( 255, 150, 50 );
	static readonly Color Red = Color.FromBytes( 240, 45, 50 );
	static readonly Color Dark = Color.FromBytes( 18, 27, 37, 215 );
	static readonly Color Grey = Color.FromBytes( 165, 175, 185 );

	Vector2 origin;
	Vector2 center;
	float scale;

	public SpeedometerGauge() => AddClass( "gauge" );

	public override void OnDraw( Painter painter )
	{
		var bounds = painter.Bounds;
		scale = MathF.Min( bounds.Width / 920f, bounds.Height / 670f );
		origin = (new Vector2( bounds.Width, bounds.Height ) - new Vector2( 920, 670 ) * scale) * 0.5f;
		center = origin + new Vector2( 518, 347 ) * scale;

		DrawDial( painter );
		DrawNeedle( painter );
		DrawReadout( painter );
		if ( HasFuel ) DrawFuel( painter );
	}

	Vector2 At( float radius, float degrees )
	{
		var rad = degrees * MathF.PI / 180f;
		return center + new Vector2( MathF.Cos( rad ), MathF.Sin( rad ) ) * radius * scale;
	}

	// Cyan up to 55%, blend to orange at 70%, red from 83%
	static Color ZoneColor( float f )
	{
		if ( f < 0.55f ) return Cyan;
		if ( f < 0.70f ) return Color.Lerp( Cyan, Orange, (f - 0.55f) / 0.15f );
		if ( f < 0.83f ) return Orange;
		return Red;
	}

	void Arc( Painter painter, float radius, float start, float sweep, float width, Color color )
	{
		painter.Stroke = new Stroke( color, width * scale );
		painter.Arc( center, radius * scale, start, sweep );
	}

	void DrawDial( Painter painter )
	{
		painter.Stroke = Stroke.None;
		painter.Fill = Dark;
		painter.Circle( center, 303 * scale );

		// Grey outer rim and carbon guard
		Arc( painter, 318, Start, 165, 9, Grey.WithAlpha( 0.45f ) );
		painter.Stroke = new Stroke( Grey.WithAlpha( 0.4f ), 3 * scale );
		painter.Fill = Color.FromBytes( 55, 60, 66, 190 );
		painter.Ring( center, 330 * scale, 394 * scale, 303, 57 );
		for ( float a = 307; a < 358; a += 3 )
			Arc( painter, 362, a, 1.2f, 54, Color.White.WithAlpha( 0.05f ) );

		// Coloured band and arcs, in short segments to make the gradient
		const int segments = 80;
		var step = ArcSweep / segments;
		for ( int i = 0; i < segments; i++ )
		{
			var a = Start + i * step;
			var f = i * step / ValueSweep;
			var color = ZoneColor( f );

			// The warm band glows behind the numbers
			if ( f >= 0.55f )
				Arc( painter, 249, a, step + 0.3f, 100, color.WithAlpha( 0.22f ) );

			Arc( painter, 300, a, step + 0.3f, 18, color.WithAlpha( 0.14f ) ); // glow
			Arc( painter, 300, a, step + 0.3f, 6, color );
			Arc( painter, 196, a, step + 0.3f, 12, color.WithAlpha( 0.14f ) );
			Arc( painter, 196, a, step + 0.3f, 4, color );
		}

		// Ticks: 10 per thousand
		var thousands = (int)MathF.Ceiling( MaxRpm / 1000f );
		var total = (int)(MaxRpm / 100f);
		for ( int i = 0; i <= total; i++ )
		{
			var f = i * 100f / MaxRpm;
			var a = Start + f * ValueSweep;
			var major = i % 10 == 0;
			painter.Stroke = new Stroke( ZoneColor( f ), (major ? 6 : 2) * scale );
			painter.Line( At( major ? 270 : 284, a ), At( 298, a ) );
		}

		for ( int i = 0; i <= thousands && i * 1000 <= MaxRpm; i++ )
		{
			var a = Start + i * 1000f / MaxRpm * ValueSweep;
			Text( painter, i.ToString(), At( 244, a ), 42, 700, Color.White );
		}
	}

	void DrawNeedle( Painter painter )
	{
		var a = Start + (Rpm / MaxRpm).Clamp( 0f, 1f ) * ValueSweep;

		// The needle stays outside the inner ring so it never crosses the speed
		painter.Stroke = new Stroke( Orange.WithAlpha( 0.25f ), 16 * scale );
		painter.Line( At( 186, a ), At( 298, a ) );
		painter.Stroke = Stroke.None;
		painter.Fill = Color.FromBytes( 255, 178, 70 );
		painter.Triangle( At( 180, a - 3f ), At( 302, a ), At( 180, a + 3f ) );
	}

	void DrawReadout( Painter painter )
	{
		Text( painter, "RPM", center + new Vector2( 0, -125 ) * scale, 32, 500, Grey );
		Text( painter, "x1000", center + new Vector2( 0, -90 ) * scale, 28, 400, Grey );

		// The speed sits exactly on the centre of the dial
		Text( painter, ((int)MathF.Round( Speed )).ToString(), center, 148, 800, Color.White );
		Text( painter, "KM/H", center + new Vector2( 0, 96 ) * scale, 38, 400, Grey );
	}

	void DrawFuel( Painter painter )
	{
		const float from = 150f;
		const float sweep = 55f;

		Arc( painter, 390, from - 1, sweep + 2, 40, Grey.WithAlpha( 0.7f ) );
		Arc( painter, 390, from, sweep, 32, Color.FromBytes( 40, 48, 58 ) );

		if ( Fuel > 0.001f )
		{
			Arc( painter, 390, from, sweep * Fuel, 42, Orange.WithAlpha( 0.25f ) );
			Arc( painter, 390, from, sweep * Fuel, 28, Orange );
		}

		var x = origin.x + 60 * scale;
		Text( painter, "local_gas_station", new Vector2( x, origin.y + 385 * scale ), 72, 400, Orange, "Material Icons" );
		Text( painter, "FUEL", new Vector2( x, origin.y + 450 * scale ), 32, 600, Orange );
		Text( painter, $"{(int)MathF.Round( Fuel * 100f )}%", new Vector2( x, origin.y + 500 * scale ), 50, 800, Orange );
	}

	// Draws text centred on a point
	void Text( Painter painter, string text, Vector2 at, float size, int weight, Color color, string font = "Roboto" )
	{
		painter.TextStyle = new TextStyle( font, size * scale, color )
		{
			FontWeight = weight,
			Alignment = TextFlag.Center | TextFlag.SingleLine | TextFlag.DontClip
		};

		var box = new Vector2( 400, size * 1.4f ) * scale;
		painter.Text( text, new Rect( at.x - box.x * 0.5f, at.y - box.y * 0.5f, box.x, box.y ) );
	}
}
