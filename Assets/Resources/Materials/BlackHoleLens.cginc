// Black hole lens of the combat background shaders (step 6f-e, TODO/black_hole.md). BattleRenderer sets the lenses
// and the keyword: (x, y, radius^2, Einstein radius^2) in Unity units, radius 0 for an unused lens. The black hole
// prefab (BlackHoleView) holds the radius and strength.
#ifndef BLACK_HOLE_LENS_INCLUDED
#define BLACK_HOLE_LENS_INCLUDED

#if defined(BLACK_HOLE_LENS)
uniform float4 _BlackHoleLenses[4];
#endif

// The world displacement of the sample point at world point p. A point-mass lens moves the sample toward the centre by
// Re^2 / r, so the image moves away from it and the stars behind the hole spread into an Einstein ring at r = Re. The
// displacement fades to 0 at the lens radius R.
float2 black_hole_lens(float2 p)
{
	float2 offset = float2(0.0, 0.0);
#if defined(BLACK_HOLE_LENS)
	[unroll]
	for (int i = 0; i < 4; ++i)
	{
		float4 lens = _BlackHoleLenses[i];
		float2 d = p - lens.xy;
		float r2 = max(dot(d, d), 0.0001);
		float fade = saturate(1.0 - r2 / max(lens.z, 0.000001));
		offset -= d * (lens.w / r2 * fade * fade);
	}
#endif
	return offset;
}

#endif
