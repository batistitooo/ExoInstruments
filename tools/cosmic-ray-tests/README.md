# cosmic-ray-tests

Every instrument on the roster through `Core/CosmicRayTracks.cs`, the generator the camera calls,
with the real `VisualTelescopeCatalog` figures, at each binning the camera offers (1x1 to 4x4).

Tracks used to be drawn in binned pixels, so at 4x4 each strike covered 16 times the silicon it
crosses. For each instrument that draws strikes, this checks that:

- the charge per strike is the same at every binning;
- a strike's footprint in binned pixels shrinks as the binning grows (it used to stay the same);
- every strike lands inside the real frame, including frames whose native size does not divide by
  the binning (ACS/WFC's 4146 rows at 4x4).

The comparison against published figures (Miles et al. 2021 Tables 4 and 6) is in
`tools/spacecraft-tests`, section 10.

## Running

```
dotnet run -c Release -p:Core=../../ExoInstruments/Core
```

Exit code 0 when every check passes, 1 otherwise.

`Stub.cs` restates the `CameraFilter` and `NdFilterStop` enums from the Unity-dependent
`Visualization` layer, as in `tools/bandpass-wcs-tests`, so the real catalogue compiles here.
