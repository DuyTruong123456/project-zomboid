# Growing cracks on actual Greywood verges

Sporadic grass starts at survival day 5, thickens on day 14, and reaches a low, capped mature form on day 30. Outdoor winter shows fewer, lower, faded shoots according to the actual calendar; a seasonal start does not bypass the elapsed survival clock. No save format changes. This is visual only, not farming, cover, concealment, plants to collect or a traffic obstacle.

Each root sits in the outer sidewalk band on the exact existing street axes and tiles, clear of intersections, the actual shoreline/trail, the approach to parcels or nearby major grounds. A raw Street FBX audit sampled both original outer edge shelves at ±3.68/3.77/3.85 m and seven longitudinal points: 0.030 m everywhere, plus the actual 0.013 m lift of horizontal placements. Cards stay within the 3.90 m edge without crossing the vehicle lane. One culled cutout renderer and one reused mesh, capped at 12 spots/384 vertices, or 6 spots with a single card per shoot in economy. No per-frame geometry or allocation; refresh only on a streaming move or true stage/season/quality transition.

The 256 × 96 RGBA holds two cropped silhouettes from credited original `PH_grass_medium_01_0.jpg` + `PH_grass_medium_01_0_A.png`. Reproduce by resampling the existing color and alpha to 256×256 with Lanczos, merging alpha, cropping (48,190,78,37) and (146,190,77,37), resizing each to 128×96, and placing side by side without changing alpha. Shared coverage-preserving mipmaps retain the visual at normal zoom.

- Models test actual survival time to day 5/14/30, stable authored positions, safe caps, winter and no far-road leakage.
- `VergeGrowthSceneTests` checks actual render texture and physical curb envelope, no objects on day 1, no idle rebuild, same mesh growth and restored stream state.
- Mac native `-vergeGrowthSmoke` captures the same physical Greywood curb on `GreywoodCurbDayOne`, `GreywoodCurbDayFive` and `GreywoodCurbDayThirty`, progressing through the real survival clock without repositioning the camera.
