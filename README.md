# ExoInstruments: Exoplanet Astrophysics in Kerbal Space Program

*Extending the observational frontier of Kerbal astronomy beyond the Kerbol system, one photon-noise-limited light curve at a time.*

---

## Installation

**Through CKAN**, search for ExoInstruments and install it. That is everything: the mod has no hard
dependencies, ships every file it needs to run, and works the moment KSP restarts.

**By hand**, download the release zip and unzip it over your KSP folder, so that the `GameData`
inside the zip merges with the one already there. Nothing to move, no folder to create.

Two mods are worth having alongside it and CKAN offers both:
[BetterTimeWarpContinued](https://github.com/linuxgurugamer/BetterTimeWarpContinued), which lifts
stock KSP's silent 100,000x warp cap so scheduled observations do not crawl, and
[EnvironmentalVisualEnhancements](https://github.com/LGhassen/EnvironmentalVisualEnhancements),
whose clouds are read live by the imaging weather model. Both are detected at runtime by
reflection; with neither installed, everything falls back to stock behaviour untouched.

**Then, optionally, the sky surveys.** The real star field, dust map, H-alpha map and galaxy
catalogues are not in the mod's download, because they are gigabytes of other people's survey data.
With KSP closed, one command installs them, where `<KSP>` is the folder that contains `GameData`:

```bash
# macOS and Linux
python3 "<KSP>/GameData/ExoInstruments/tools/get_sky_data_compact.py"
```

```bat
REM Windows, in Command Prompt or PowerShell
py "<KSP>\GameData\ExoInstruments\tools\get_sky_data_compact.py"
```

| Script | Stars | Download | Also |
|---|---|---|---|
| `get_sky_data_compact.py` | Gaia DR3 to V 19, 427 million stars | **8.56 GB** | Installs the dust map, galaxy catalogue and galaxy images, and builds the H-alpha map and nebula patches on your computer |
| `get_sky_data_complete.py` | Every Gaia DR3 star, 1.81 billion | **33.85 GB** | The same |

- **Interrupted?** Run the same command again: it resumes where it stopped.
- **Changed your mind?** Run the other script: it keeps what the two share and removes what its own set does not use.
- **Not now?** The mod is fully playable without any of it, and says in the log which surveys it did not find rather than failing.

Python, disk space, a manual download and the credits are in [Data files](#data-files-download-them).

## Overview

**ExoInstruments** is an independent mod for *Kerbal Space Program 1* that adds a working observatory to the game, alongside the stock science system rather than in place of it: nothing in the base game is removed or changed. It has two halves. One is observational astronomy: real, named telescopes, from a backyard astrograph to the VLT to a space telescope you launch yourself, taking genuine photographs of planets, moons, star fields, nebulae and galaxies through real optics onto real detector models, down to FITS files that open in real astronomy software. The other is an exoplanet survey built on real observational astrophysics: select a star from a real catalog, choose an instrument appropriate to its brightness and the physics of the detection method, and extract a signal from simulated, noise-limited data exactly the way an observational astronomer would.


## Key Features

- **Physically grounded stellar catalog.** Target stars are drawn from real astronomical data, each carrying its own apparent magnitude, spectral properties, and, where a companion is known, real orbital parameters.

- **Photon-noise-limited instrumental precision.** Every instrument's achievable precision scales with target magnitude via the same photon-noise relation used in the observational literature; fainter stars are always harder, no instrument cheats the trade-off.

- **Three independent detection pipelines.**
  - **Transit photometry**: box-least-squares-style period search over a simulated light curve, with moving-median detrending and a physical duty-cycle envelope against starspot false positives.
  - **Radial velocity**: recovering the host star's reflex Doppler wobble, including multi-planet systems resolved through iterative signal prewhitening.
  - **Direct imaging**: resolving a companion at its real angular separation and thermal contrast against the diffraction limit and a decaying speckle floor.

<p align="center"><img src="https://raw.githubusercontent.com/batistitooo/ExoInstruments/main/images/DirectImagery.png" alt="51 Peg b: direct-imaging frame of the star hosting the first-ever discovered exoplanet" width="300"></p>

- **Simultaneous multi-planet transit modeling.** Compact systems (TRAPPIST-1 style) superpose every transiting member on one light curve; the detector separates them by iterative in-transit masking, and a multi-planet campaign pays a jackpot bonus.

- **Transit Timing Variations (TTV).** Mutual gravitational perturbation shifts each transit early or late against a linear ephemeris (Lithwick, Xie & Wu 2012); the analysis re-fits the ephemeris from measured mid-transit times and searches the residuals for the perturber's signature; pure-gravity evidence of a companion even if it never transits.

- **The Rossiter-McLaughlin effect.** A transiting planet crossing its rotating star imprints a characteristic in-transit RV anomaly (Ohta, Taruya & Suto 2005), the real measurement of spin-orbit alignment; the one mechanic where the photometric ephemeris automatically schedules the spectroscopic campaign.

- **The Mün and Minmus as observing constraints.** Both moons occult targets outright and raise the sky background with a real separation-dependent brightness law (Krisciunas & Schaefer 1991); full-Mün nights push faint targets off the schedule the way they do at real observatories.

- **Observing-quality forecast heatmap.** A porkchop-style color calendar per target/instrument (rows = nights ahead, columns = time of night) folding in twilight, altitude, airmass scintillation, and lunar occultation/moonlight. The RC20's solar-system forecast additionally factors in real EVE cloud cover over KSC. Click any cell, or the "best window" button, to warp straight there.

- **BetterTimeWarp integration (soft dependency).** When [BetterTimeWarpContinued](https://github.com/linuxgurugamer/BetterTimeWarpContinued) is installed, every "Warp to..." button in the mod uses it to lift stock KSP's silent 100,000x warp cap; without it, everything falls back to stock behavior untouched.

<p align="center"><img src="https://raw.githubusercontent.com/batistitooo/ExoInstruments/main/images/wasp14ab-lightcurve.png" alt="WASP-14 Ab light curve: raw time series and phase-folded transit" width="520"></p>

- **Ground-based observing windows.** Every ground-based instrument only collects data when the Sun is below twilight and the target is above the telescope's altitude limit; real diurnal gaps and window-function aliases, the same artifact real BLS searches fight.

<p align="center"><img src="https://raw.githubusercontent.com/batistitooo/ExoInstruments/main/images/ObservationSchedule.png" alt="Observation schedule: live table of ideal observation time" width="480"></p>

- **Stellar activity as the true noise floor.** Every star carries persistent RV jitter (Wright 2005) and quasi-periodic starspot modulation (McQuillan et al. 2014; Basri et al. 2013) that the instruments have to see past.

- **Limb-darkened transit shapes.** Transits follow the small-planet approximation of Mandel & Agol (2002) with quadratic limb darkening interpolated against stellar temperature (Claret & Bloemen 2011); round-bottomed central transits, V-shaped grazing ones.

- **Atmospheric scintillation.** Ground-based photometry pays the Young (1967) airmass tax, scaled by each instrument's real aperture and site altitude.

- **Realistic stellar color.** Every star's tint comes from its own effective temperature through a real blackbody-to-sRGB mapping.

- **Solar-system astrograph, four real instruments.** A separate, non-exoplanet instrument mode: a real live-rendered photo of any Kerbol-system body, clicked directly on the sky chart (planets and moons plot there at their real size/color, right alongside the stars). Every optics/sensor constant driving the physics (aperture, focal length, native resolution, pixel pitch, quantum efficiency, full well, read/dark noise, exposure and gain range, per-filter bandwidth, off-axis astigmatism, adaptive-optics correction) is drawn from a per-instrument spec rather than hardcoded, so switching telescopes from the Observatory menu changes the actual physics, not just a label. The imaged body's real apparent magnitude (real albedo, radius, Sun distance, phase angle, Lambertian phase law) is converted through a real photon-flux/aperture/QE/filter-bandwidth chain into real electrons, so noise, saturation, and signal-to-noise all follow real photon statistics rather than an invented brightness scale. A genuine timed exposure (nothing renders until the shutter time you set has actually elapsed), with exposure, gain, a filter wheel matching whichever real filters that telescope actually has, manual focus (not on Hubble, which is focused from the ground), and autoguiding. Every frame runs through a full sensor noise chain modeled on real detector-simulation and CCD physics literature: shot noise, dark current, read noise (correctly rescaled for the current pixel-binning factor), a fixed hot/dead pixel map, atmospheric extinction and scintillation, seeing-driven blur (or, for an adaptive-optics instrument, its own real corrected resolution instead), full-well blooming (Janesick 2001), charge-transfer smear (Short et al. 2010's CDM model), a real sea-level cosmic-ray flux (Particle Data Group), and a sky background built from real published surface brightnesses in V magnitudes per square arcsecond (airglow at Paranal's measured 21.7 mag/arcsec² with the van Rhijn 1921 zenith-angle law, zodiacal light per Leinert et al. 1998, lunar scattering per Krisciunas & Schaefer 1991, and twilight per Patat et al. 2006), with wavelength-dependent extinction so a blue filter really does lose more light than a red one; plus real cloud cover and haze read live from EVE (Environmental Visual Enhancements) when it's installed. A neutral-density filter on every instrument that declares one: photographic ND stops through an ND 5.0 solar film on the amateur rigs, ZIMPOL's own ND1/ND2/ND4 on SPHERE, and ND8 to ND1000 on Hubble's WFC3 and ACS. FORS2 and Hubble fly no ND, so theirs are game concessions, and WFPC2 carries none; Hubble's ladder is the amateur one about 121x weaker, because Kerbin-system sunlight is scaled to Kerbin's own orbit. Monochrome and grainy on purpose: a single unprocessed sensor frame, not a stretched, denoised final image; saved as both PNG and a real 16-bit FITS file with standard acquisition-software header keywords, the same format a real telescope and camera setup would actually write.

- **The instrument roster.** Each one modeled end to end on a real, specific, named telescope and detector, not an invented gameplay scale:
  - **RC20**: a PlaneWave RC20 (f/6.8, 0.51m aperture, real secondary obstruction) with a ZWO ASI294MM Pro camera (native 4144x2822 resolution, real full well, read noise, dark current, quantum efficiency); no autoguider by default.
  - **CDK1000**: a PlaneWave CDK1000 (1.0m aperture, f/6, real 47% central obstruction), the same optical tube PlaneWave actually installed at Palomar Observatory in 2024 for MIT's WINTER project, on the same ZWO camera as the RC20.
  - **VLT FORS2**: the real Very Large Telescope, Unit Telescope 1 "Antu", 8.2m, carrying FORS2's real imager: a mosaic of two MIT/Lincoln-Lab CCID20 CCDs at their own real published plate scale, full well, gain, and read noise; always autoguided, since a real 8.2m research telescope has no unguided operating mode.
  - **VLT SPHERE**: the same VLT, Unit Telescope 3 "Melipal", carrying the real SPHERE/ZIMPOL extreme-adaptive-optics imaging polarimeter. Where FORS2 is limited by ordinary atmospheric seeing no matter the mirror size, SPHERE's SAXO adaptive-optics system corrects that turbulence in real time, reaching a real, published resolution around 25 milliarcseconds, tens of times finer. The tradeoff is real too: ZIMPOL's actual field of view is barely 3.6 arcseconds wide, and it has no blue filter at all.

- **A real star field behind every photograph.** A photograph's sky is no longer empty. The frame is built the way professional image simulators build one (GalSim, SkyMaker, ESA's Pyxel): as a sum of sources, each carrying its own independently computed flux, summed on one plane before the telescope's optics and the sensor's noise are applied, instead of one rendered image scaled to the target's brightness, under which nothing but the target could ever have had a correct brightness. Stars come from a **Gaia DR3** catalogue you install with one command (see below; it is a separate download, and without one the sky is simply empty), placed by a real gnomonic tangent-plane projection (the TAN projection of the FITS standard) built from the telescope's own pointing, so they land where they actually are relative to the planet you are photographing. Each one's colour is real: its catalogue B-V gives its temperature, and its brightness is carried into whichever filter is fitted across that temperature's own spectrum, so a hot blue star and a cool orange one photograph differently through an LRGB set. Moons and planets too small for the optics to resolve are drawn through the same path from their own real apparent magnitude, which is how a giant planet's moons appear as points of light beside it. Without an autoguider the sky rotates under the instrument during the exposure and everything trails, along the true direction for your observatory's latitude, curving, with stars near the frame edge trailing further than those at its centre, because the sky's own rotation is applied rather than the image being smeared sideways.

  *Note: the exoplanet detection pipeline is untouched. It keeps searching the small Bright Star Catalogue on purpose, so finding a transit stays a tractable hunt; the rendered star catalogue exists only to fill in what a camera sees.*

- **Supernovae, in the galaxies you photograph.** The installed galaxy catalogue is not a static
  backdrop: every galaxy in it explodes at its own real rate, and the events are yours to find.
  Occurrence follows Li et al. (2011) LOSS III, rates per Hubble type and per unit B luminosity with
  that paper's own rate-size relation, so a luminous Sc produces them often and a dwarf almost never.
  Class fractions (Ia, Ib, Ic, II-P, II-L, IIb, IIn) and peak absolute magnitudes come from LOSS II
  and Richardson et al. (2014), and the light curve is a Nugent spectral template integrated through
  whichever filter is actually fitted, so an H-alpha frame catches a II-P's hydrogen line where a
  blackbody of the same colour would miss it. The event sits on the host's own light distribution,
  not at its centre, and its foreground reddening comes from the dust map like everything else.
  Nothing announces it. A supernova exists in your photographs before it exists on your sky chart:
  the frame is checked at the event's own pixel, where the host galaxy's light is part of the noise,
  and only a five-sigma detection there becomes a discovery, worth Science once and once only.
  Discoveries are then marked on the chart for as long as the event is still shining. History is a
  pure function of one per-save seed, so the same save always had the same supernovae and reloading
  cannot reroll them.

- **RC20 image stacking.** Capture a series of subs per filter and combine them into one clean LRGB composite: cosmetic (bad-pixel-map) correction before alignment (the same calibration step real pipelines like PixInsight and IRAF/ccdproc run before registration), optional centroid alignment between frames, robust sky-background subtraction, luminance-transfer color composition (R/G/B scaled by the deeper L stack, capped against noise blow-up), an optional Hα blend into the red channel, and a display-only asinh stretch to bring out faint stacked detail; the same reason real astrophotographers shoot many short exposures instead of one long one. An optional **lucky imaging** mode keeps only the sharpest subs (ranked by a real variance-of-Laplacian focus metric, Pech-Pacheco et al. 2000) before stacking, following the same selective-frame principle real lucky imaging uses to beat atmospheric seeing (Fried 1978).

<p align="center">
  <img src="https://raw.githubusercontent.com/batistitooo/ExoInstruments/main/images/minmus-before-stack.png" alt="Minmus: single raw sub, before stacking" width="360">
  <img src="https://raw.githubusercontent.com/batistitooo/ExoInstruments/main/images/minmus-after-stack.png" alt="Minmus: composite after LRGB stacking" width="360">
</p>
<p align="center"><em>Minmus: a single raw L sub (left) vs. the stacked LRGB composite (right).</em></p>

- **A meaningful instrument-acquisition economy.** Career-mode progression gates each observatory behind an acquisition cost and a cumulative Science-earned threshold, so higher-precision instruments represent a genuine capital investment, not a flat tech tree.

- **Career-mode discovery loop ("fog of war").** A star's identity and catalog status stay hidden until actually observed. A large real background-star catalog is blended in as camouflage, so anything discovered is a genuinely real system.

- **A target search engine, not a name filter.** The right-hand half of the target-selection view is a search box over *everything the telescope can point at*, the planets and moons of whatever planet pack is installed, the whole star catalogue, the nebulae, every galaxy in the installed catalogue, and every Messier and named NGC/IC object, about sixteen thousand targets in a stock install with the optional catalogues. Type a name in any form it is written in and the list narrows as you type: `M31`, `NGC 224`, `NGC0224` and `Andromeda` all find one entry, `Vega` finds the Bright Star Catalogue's `alf Lyr`, and `M13` finds a globular cluster that no catalogue in this mod carries at all. Matching is on canonical **designations**, not substrings, so `NGC 24` returns NGC 24 and not the two hundred designations it is a substring of. Filter by what a thing is (`type:galaxy`, `type:nebula`, `type:cluster`, or the one-click buttons), by where it is (`in:Ori`, `in:Orion`, `in:Orionis`, the real IAU boundary, see below), by how bright (`mag:<9`) and by whether it is up right now (`alt:>30`). Every result carries its type, magnitude, apparent size, constellation, coordinates, current altitude, **and which catalogue it came from**, two rows in one list can be measured to entirely different standards, and you are entitled to know which is which before spending a night on one. Clicking a result points the telescope; the sky chart on the left simultaneously lights up every match and steps everything else back, so the list and the chart are two views of one search.

<p align="center"><img src="https://raw.githubusercontent.com/batistitooo/ExoInstruments/main/images/StarChart1.png" alt="Star chart: catalog of available stars" width="420"></p>

- **The IAU constellations, done properly.** Every fixed target knows which of the 88 constellations it lies in, and the search can filter on it. This is not a lookup table of approximate regions: Delporte's boundaries (adopted by the IAU in 1928, published 1930, unchanged since) are lines of constant right ascension and declination **in the mean equinox of B1875 and in no other frame**, so a J2000 catalogue position is carried there through the real chain, Murray (1989)'s FK5-to-FK4 rotation including its rotating-system term, then Newcomb's precession, before Roman (1987)'s ordered scan of the boundary arcs. `tools/constellation-tests` reproduces astropy's own FK4 transform to **3 nanoarcseconds**, reproduces all eight worked examples published with the boundary catalogue, and shows that the 0.04% of a quarter-million-point grid where it disagrees with astropy's `get_constellation` are all closer to a boundary than astropy's own two routes to "B1875" are to each other.

- **Names from the bodies that assign them.** Cross-identifications (M31 = NGC 224 = the Andromeda Galaxy) come from **SIMBAD**, which maintains them from the literature; star proper names come from the **IAU Catalog of Star Names**, the list the IAU Working Group on Star Names actually approves, rather than from the folklore that half the "traditional" star names in circulation are. Both are pulled by generators under `tools/`, not typed from memory.

- **Decluttered sky chart.** A density-aware thinning pass caps how many real hosts survive per sky cell, so a single dense survey field (Kepler-style) can't give away "something's here" before it's ever been scanned. Solar-system bodies get their own decluttering too: a planet and its own moons often land on nearly the same point of sky from Kerbin, so overlapping markers are nudged apart into a small ring, just far enough that each one stays individually clickable at any zoom level.

- **A real, upgradeable KSC Observatory building.** Not a toolbar button bolted onto stock scenery, but a genuine facility built on the same stock systems the VAB or Astronaut Complex use; real hover highlighting, a real right-click facility dialog, and a real facility level (a second, funds-gated level is modelled but not yet wired in). Its telescope continuously points at whatever target is currently being observed, using the same real altitude/azimuth conversion the rest of the mod already relies on, so the rig's orientation reflects the target's actual position in Kerbin's sky, not a cosmetic animation.

## The Telescope Fleet

Each instrument's reference precision and cadence are drawn directly from its own instrument paper (see in-code citations).

<p align="center"><img src="https://raw.githubusercontent.com/batistitooo/ExoInstruments/main/images/observatory-selection.png" alt="In-game observatory selection menu" width="460"></p>

| Instrument | Type | Detection Method | Relative Noise Level | Academic Role |
|---|---|---|---|---|
| **WASP** | Wide-field, small-aperture (200 mm lens) survey camera | Transit Photometry | High (~1000 ppm) | **The instrument a career starts with.** Entry-level, low-cost fog clearing on bright, easy targets |
| **SPECULOOS** | Four 1 m robotic telescopes (Paranal) | Transit Photometry | Low (~150 ppm) | The survey's photometric workhorse; tuned for small planets around ultra-cool dwarfs |
| **TESS** | Space-based, 10.5 cm aperture, all-sky survey | Transit Photometry | High (~1095 ppm) | Space-based photometry immune to atmospheric noise, gated behind a real capital threshold |
| **SOPHIE** | 1.93 m spectrograph (Observatoire de Haute-Provence) | Radial Velocity | Moderate (~2.0 m/s) | Entry point into spectroscopic RV detection |
| **HARPS** | 3.6 m ESO telescope (La Silla) | Radial Velocity | Low (~1.0 m/s) | Long-baseline RV workhorse; the field's historical benchmark |
| **ESPRESSO** | VLT-fed ultra-stable spectrograph | Radial Velocity | Ultra-Low (~0.15 m/s) | The RV path's capstone; sub-10 cm/s, resolving Earth-mass reflex signals |
| **ELT** | 39.3 m Extremely Large Telescope (Cerro Armazones) | Direct Imaging | *Not offered: under construction* | The direct-imaging path is listed but not selectable; its physics is not yet at the standard of the rest of the pipeline |
| **RC20** | PlaneWave 20" astrograph | Solar-System Photography | N/A; not an exoplanet detector | A real backyard-class scope: point-and-shoot photos of planets and moons in the Kerbol system |
| **CDK1000** | PlaneWave CDK1000, 1.0 m Corrected Dall-Kirkham (Palomar-class) | Solar-System Photography | N/A; not an exoplanet detector | Research-grade step up from the RC20: nearly four times the light-collecting area |
| **VLT FORS2** | Real VLT Unit Telescope 1, 8.2 m, real FORS2 imager | Solar-System Photography | N/A; not an exoplanet detector | The actual Very Large Telescope, pointed at the neighborhood instead of a distant galaxy |
| **VLT SPHERE** | Real VLT Unit Telescope 3, 8.2 m, real SPHERE/ZIMPOL adaptive optics | Solar-System Photography | N/A; not an exoplanet detector | Same VLT, extreme adaptive optics: real ~25 mas resolution instead of ordinary seeing |
| **Hubble (WFC3 UVIS/IR)** | HST's 2.4 m OTA with WFC3, *a part you launch yourself* | Solar-System Photography | N/A; not an exoplanet detector | The near-ultraviolet the atmosphere blocks outright, an identical PSF in every frame, and a sky with no airglow in it. Two channels, switched in flight: UVIS CCDs at 200-1000 nm, or the IR array at 800-1700 nm |
| **Hubble (ACS WFC/HRC)** | Same 2.4 m OTA, Advanced Camera for Surveys | Solar-System Photography | N/A; not an exoplanet detector | The widest field ever flown on this telescope, and in its other channel the finest plate scale ever flown on it, over a field smaller than Jupiter |
| **Hubble (WFPC2/PC1)** | Same 2.4 m OTA, Wide Field and Planetary Camera 2 | Solar-System Photography | N/A; not an exoplanet detector | The chip that took the images of the 1990s. Twelve bits over a 90,000-electron well, so it saturates digitally at about 27,000 at ATD-GAIN 7 and 53,000 at ATD-GAIN 15; the top of the well is unreachable |
| **LORRI** | New Horizons' 20.8 cm Ritchey-Chretien, *a part you launch yourself* | Solar-System Photography | N/A; not an exoplanet detector | One panchromatic band, no filter wheel, no door. Worth the transfer burn you spend on it and nothing else: apparent size is computed from where the spacecraft really is |
| **BRITE-Toronto** | 3 cm lens in a 20 cm cube, *a part you launch yourself* | Solar-System Photography | N/A; not an exoplanet detector | The cheapest way above the atmosphere. One fixed red filter, stars deliberately defocused across eight pixels, and a 29 degree field: the one instrument that can frame a moon from close up |

## Building a space telescope

Every other instrument above is somebody else's telescope, whose time you buy. This one does not
exist until you launch it.

**The parts.** Five, all in the Science category: three Hubble variants carrying WFC3, ACS and
WFPC2, *LORRI Reconnaissance Imager*, and *BRITE-Toronto Nanosatellite Telescope*. Their models are
the mod's own, bare optical-tube assemblies modelled for these parts, which replaced the Tarsier
Space Technology placeholder that stood in while there was no bespoke mesh.
Each carries its telescope, its aperture door where the real instrument has one, and its own reaction wheels. It appears in the observatory's instrument list only
once you have one in orbit; there is no Funds price, because the cost is the part, the launch, and
building a spacecraft that can actually hold a target still.

**What it needs to work.** Four things, all checked, all reported by name when they fail:

1. **The aperture door open.** Toggle it in flight or by action group. It is a hard gate, not an
   animation: HST's own door exists to close over the optics if attitude control is ever lost with
   the Sun in reach.
2. **A clear view down the tube.** The mod casts a hundred rays across the telescope's real open
   pupil into your actual vessel geometry. Mount a solar panel, an antenna or a fairing over the
   open end and the panel tells you which part is in the way. There is no partial credit: a
   partially blocked pupil is not a telescope collecting less light, it is a telescope with a
   different point-spread function, and the honest answer is that observatories do not take science
   frames through their own structure.
3. **Attitude control it can hold a target with.** This is the one that actually shows up in the
   photograph. Reaction wheels hold the boresight at a *point*, and what is left is HST's published
   0.008″ jitter, a fifth of a pixel. Thrusters cannot: an on-off thruster has no small setting, so
   the vehicle drifts across a deadband and gets pulsed back, forever, the standard limit cycle,
   and at this plate scale it is **hundreds of pixels** of smear. A telescope pointed on RCS alone
   does not take a slightly worse photograph, it takes a streak. The part ships with wheels for
   exactly this reason; add more if the spacecraft is heavy.
4. **Electric charge.**

**Where you operate it from.** Flying the spacecraft, you are there: power and a clear aperture are
enough. From the observatory at the space centre, every command and every returned frame goes over
a radio, so it also needs **an antenna with a working link**. Without one it still works; you just
have to go and fly it. The frame is 32 MB of real data, which is 9 minutes on a Communotron 16 and
2 on a relay dish, so the antenna you picked is a real decision.

**What it is good at, and what it is not.** It is not the biggest telescope in the list and it does
not out-resolve the VLT: at 2.4 m it has under a twelfth of the VLT's collecting area, and its
delivered 0.067″ core is nearly three times coarser than SPHERE's adaptive optics. What it has is

- **the near-ultraviolet**, down to 200 nm, which ozone closes on the ground completely and which no
  mirror size or mountain buys back;
- **a point-spread function that is identical in every frame ever taken**, because there is no
  atmosphere to vary;
- **a sky about 1.6 magnitudes darker**, because airglow is something an atmosphere does.

**And constraints no ground telescope has.** The planet occults most targets for part of every
orbit; you cannot point within 62.5° of the Sun, 20° of the sunlit limb, 7.6° of the dark limb or
9° of a moon (50° and 6° on WFPC2, the limits of its era); and the observing window is finite, so an exposure longer than it gets cut off. The
panel shows all of it, including how long the current orbit will actually let you integrate for. A
target near your orbital pole falls in the **continuous viewing zone** and is never occulted at all.


## Solar-System Observing Guide

The right instrument for a target isn't the biggest one; it's whichever one actually *frames* the body without either overflowing the field (empty magnification) or shrinking it to a handful of pixels. The tables below are computed straight from each instrument's real aperture, focal length, and sensor, not eyeballed.

**Reading the tables:** "px @ tight zoom" is the target's diameter in pixels once fully zoomed in (real Barlow/HR-collimator factor where the instrument has one); "% of frame" is that diameter against the sensor's own long axis at that zoom. A target well over 100% has genuinely overflowed the field; you're looking at a crop, not the whole disk.

### Stock Kerbol system (from Kerbin)

| Target | Apparent size | Best instrument | Zoom | Notes |
|---|---|---|---|---|
| **Mün** | ~6875″ (1.9°) | *(none)* | - | Too close for any instrument here; it overflows every field by 20×+. This is a naked-eye/map-view target, not a telescope one. |
| **Minmus** | ~527″ (8.8′) | RC20 / CDK1000 | **Wide** (no Barlow) | Also overflows at tight zoom; frames nicely (~46% of the wide field) with the Barlow backed out. |
| Eve | 76.7″ | CDK1000 | Tight | 46% of frame, 1926 px across. Genuinely bright (thick, reflective cloud deck); watch the live saturation readout and shorten the exposure, or dial in an ND filter, if it clips. |
| Jool | 44.9″ | CDK1000 | Tight | 27% of frame, 1127 px, best balance of framing and light. FORS2 gives more light-collecting area but a wider tight-zoom field, so it frames Jool smaller (17%). |
| Duna | 18.5″ | CDK1000 | Tight | 11% of frame, 466 px, enough to show real surface contrast. |
| Moho | 12.4″ | CDK1000 | Tight | 8% of frame, 311 px, small and dim; needs a real exposure, not a snapshot. |
| Ike | 7.5″ | CDK1000 | Tight | 5% of frame, modest on every ground scope; overflows SPHERE's 3.7″ field instead of fitting it. |
| **Dres** | 2.1″ | **VLT SPHERE** | Tight (fixed) | 57% of frame, 1161 px. The dwarf-planet-class bodies (Dres, Eeloo, Gilly) are exactly SPHERE's niche. |
| **Eeloo** | 1.6″ | **VLT SPHERE** | Tight (fixed) | 44% of frame, 906 px. |
| **Gilly** | 1.4″ | **VLT SPHERE** | Tight (fixed) | 39% of frame, 797 px; Eve's tiny moon is unresolvable anywhere else. |
| **Vall** | 2.2″ | **VLT SPHERE** | Tight (fixed) | 61% of frame, 1247 px. |
| **Laythe** | 3.7″ | **VLT SPHERE** | Tight (fixed) | ~101% of frame, fills it almost exactly. |
| **Tylo** | 4.5″ | **VLT SPHERE** | Tight (fixed) | 122%, a slight crop, still the best option by far. |
| Bop | 0.5″ | VLT SPHERE | Tight (fixed) | Only 13% of frame, but that's still 271 px; SPHERE's fine plate scale (1.8 mas/px) resolves it where every other instrument gives single-digit pixels. |
| Pol | 0.3″ | VLT SPHERE | Tight (fixed) | The hardest real target in the roster: 183 px, 9% of frame. |

The pattern above isn't a coincidence: SPHERE dominates every small/icy/rocky body (Jool's moons, the dwarf planets) exactly the way the real VLT/SPHERE dominates that same class of target in actual observing programs, the mod converges on the real instrument's real niche because the optics feeding it are real, not because anyone tuned it to do so.

### Real Solar System (RSS, from Earth)

Distances and magnitudes at *best* elongation/opposition, actual framing on any given night will be worse than the table shows; check the in-game `disk X" = Y px` diagnostic line for the real value at the time.

| Target | Best diameter | Best instrument | ND filter needed (FORS2, min exposure) | Notes |
|---|---|---|---|---|
| Moon | 1800″ | RC20 / CDK1000 | ND100000 | Overflows every field at tight zoom (600%+), shoot it wide. |
| Venus | 66″ | RC20 / CDK1000 | ND1000 | 23-40% of frame on the amateur scopes. |
| **Saturn (+rings)** | 46″ | **VLT FORS2** | **ND64** | The best VLT FORS2 target by far: same resolved detail as Jupiter, 12× less saturation. |
| Jupiter | 49.9″ | VLT FORS2 | ND1000 | Good detail (77 resolution elements) but needs the stronger ND; this is what "impossible with ND8" looks like. |
| Mars | 25.1″ | VLT FORS2 | ND1000 | 39 resolution elements at opposition; far fewer near conjunction (3.5″). |
| Mercury | 13.0″ | VLT FORS2 | ND100000 | Small and close to the Sun, a genuinely hard real target, same as in life. |
| **Neptune** | 2.4″ | **VLT SPHERE** | none | The best SPHERE target: 65% of the 3.7″ field, ~473 s exposure for good SNR. |
| Ganymede | 1.72″ | VLT SPHERE | none | 47% of frame, ~13 s exposure. |
| Callisto | 1.58″ | VLT SPHERE | none | 43% of frame, ~30 s exposure. |
| Io / Europa | 1.05-1.22″ | VLT SPHERE | none | 28-33% of frame, ~9 s exposure. |
| Titan | 0.90″ | VLT SPHERE | none | 24% of frame, ~96 s (Saturn's haze makes it faint per unit area). |
| Ceres / Vesta | 0.60-0.70″ | VLT SPHERE | none | 16-19% of frame, 3-15 s. |
| Pluto | 0.11″ | VLT SPHERE | none | 3% of frame, the hardest real target in the whole mod. |
| Uranus | 3.8″ | *either* | ND64 (FORS2) | Right at SPHERE's field edge (103%), FORS2 also works, with a stronger filter. |

**RC20/CDK1000 on real-solar-system targets:** at their real minimum exposure (32 µs), even Jupiter or the Moon barely register through a 0.51-1.0 m amateur aperture at real interplanetary distances, saturation isn't the risk, under-exposure is. Raise exposure and gain rather than reaching for an ND filter, and use the live diagnostic line to dial it in.

### Memory cost per capture

A capture is monochrome; one value per pixel, but the pipeline currently stores it duplicated three-fold in `Color` buffers along the way. Numbers below are exact, computed from every frame-sized buffer the pipeline actually allocates:

| Config | Megapixels | Managed heap | GPU textures | **Total** |
|---|---|---|---|---|
| FORS2, 1×1 | 16.91 | 1226 MB | 419 MB | **1645 MB** |
| FORS2, 2×2 | 4.23 | 306 MB | 105 MB | 411 MB |
| FORS2, 4×4 | 1.06 | 77 MB | 26 MB | 103 MB |
| RC20 / CDK1000, 1×1 | 11.69 | 848 MB | 290 MB | 1138 MB |
| RC20 / CDK1000, 4×4 | 0.73 | 53 MB | 18 MB | 71 MB |
| SPHERE, 1×1 | 4.19 | 304 MB | 104 MB | 408 MB |
| SPHERE, 4×4 | 0.26 | 19 MB | 6 MB | 26 MB |

**2×2 is the practical default** on any instrument: it keeps memory well under a gigabyte even on FORS2 while still resolving several hundred pixels across a well-framed target, more than the seeing/diffraction limit can usually deliver anyway. Reach for 1×1 only when you specifically need the extra pixels and have the headroom for it.

## Data files: download them

Every sky survey this mod reads is someone else's published data, and the star catalogue alone runs
to gigabytes, so none of it is in the mod's zip, which is also what CKAN installs. The files are
published instead as the assets of a data release on GitHub, `sky-data-1`, and two scripts that come
with the mod install them. Each file is optional and independent: with none of them installed the
instruments work and photograph the solar system, and each file you add turns on one more thing.

### Before you start

1. **Python 3.9 or newer.** The scripts need it; KSP does not. macOS and Linux already have it. On
   Windows, install it from <https://www.python.org/downloads/>, which also installs the `py`
   launcher the commands below use (typing `python3` there can open the Microsoft Store instead).
   On Debian and Ubuntu, also install the `python3-venv` package, which the H-alpha builds need.
2. **ExoInstruments 0.5.0 or newer.** Older versions draw no stars from these files. The script reads
   the installed version and stops, changing nothing, if it is older.
3. **Disk space** on the drive that holds KSP: 8.56 GB for the compact set or 33.85 GB for the
   complete one, plus about 1 GB beside `GameData` for the H-alpha builds, which download about
   600 MB of survey data the first time. The script compares its own download with the free space
   before it changes anything. The drive must hold files over 4 GB, so it cannot be FAT32.
4. **KSP closed**, and ExoInstruments Studio if you use it. Both map the star files while they run,
   and Windows will not replace or delete a file that is in use.
5. **On macOS, with Python from python.org:** that Python comes without the certificates it needs to
   reach GitHub. If the script says it could not check GitHub's certificate, run
   `Install Certificates.command` from the Python folder in Applications once, then rerun.

### Which one

| File | Size | Compact | Complete | What it turns on |
|---|---|---|---|---|
| `GaiaStarCatalog.V13.starcat`, `.V15`, `.V17` and `.V19` | 8.08 GB | yes | yes | The star field in every photograph, to V 19 |
| `GaiaStarCatalog.starcat` | 25.29 GB | | yes | The stars fainter than V 19: every source in Gaia DR3 |
| `DustMap.dustmap` | 25 MB | yes | yes | Interstellar reddening, and the extinction readout |
| `GalaxyCatalog.galcat` | 0.96 MB | yes | yes | Galaxies to B 15, drawn from their measured shape |
| `GalaxyImages.galimg` | 452 MB | yes | yes | Real imagery for galaxies to B 11, instead of a smooth Sérsic ellipse |
| `HalphaMap.emission` | 25 MB | built | built | Diffuse Hα, [N II] and [S II] in narrowband |
| `HalphaPatches.patchset` | 14.6 MB | built | built | High-resolution Hα, plus [O III] 5007 and [S II] 6716 where NSNS covers the sky |

"Built" means made on your computer after the downloads, for the reason given
[below](#why-two-files-are-built-on-your-computer).

**Start with compact.** The two sets differ only in the stars fainter than V 19. A frame whose own
limit is V 19 or brighter gets the same stars from either; a deeper one draws its stars to V 19 on
the compact set and says so after its star count in the capture readout, `N stars to V 19.0`. The
readout's `limit V` shows how deep your own frames reach. The complete set adds the fainter stars for
25.29 GB more, and running it after the compact one downloads only that one file.

**A smaller sky.** `setup_data.py` with no arguments installs `GaiaStarCatalog.V13.starcat` alone
from the same release (78 MB, stars to V 13) and builds the dust map, H-alpha map and galaxy
catalogue from their sources; see [Building the data from its sources](#building-the-data-from-its-sources).
On Windows add `--skip dust`: the dust map's packer needs healpy, which cannot be installed there.

### Run it

Wherever `<KSP>` appears below, put the folder that contains `GameData`. On Windows that is
usually `C:\Program Files (x86)\Steam\steamapps\common\Kerbal Space Program`; on macOS,
`~/Library/Application Support/Steam/steamapps/common/Kerbal Space Program`.

```bash
# macOS and Linux: stars to V 19, 8.56 GB
python3 "<KSP>/GameData/ExoInstruments/tools/get_sky_data_compact.py"

# or every star, 33.85 GB
python3 "<KSP>/GameData/ExoInstruments/tools/get_sky_data_complete.py"
```

```bat
REM Windows, in Command Prompt or PowerShell: stars to V 19, 8.56 GB
py "<KSP>\GameData\ExoInstruments\tools\get_sky_data_compact.py"

REM or every star, 33.85 GB
py "<KSP>\GameData\ExoInstruments\tools\get_sky_data_complete.py"
```

It takes no arguments: it finds KSP from its own location. It starts by printing its plan, the files
it keeps, the files it downloads with their sizes and the files it removes with the reason for each,
and asks a question only when that plan would delete or replace a file it did not install itself, or
remove a link. Then it downloads, checks and installs each file, the star tiers shallowest first, and
names the star depth you now have:

```
Stars: to V 19, from GaiaStarCatalog.V19.starcat.
```

or, for the complete set, `Stars: GaiaStarCatalog.starcat, with no depth limit.` Last, it builds on
your computer whichever of the H-alpha map and patches is not installed yet, saying so as it starts.

| Option | What it does |
|---|---|
| `--dry-run` | Prints the plan and the disk space it needs, checks that every release file it would download is there at the expected size, and lists the H-alpha builds it would run. Changes nothing. |
| `--yes` | Answers yes to its questions, for a run you leave unattended. With no terminal to ask in and no `--yes`, it stops before any such change and says so. |
| `--ksp <folder>` | The KSP folder to install into, instead of the one the script sits in. `$KSP` works too. |

Then start KSP and check `KSP.log`. Every file that loaded says so, with its own provenance:

```
[ExoInstruments] Rendered star field: 426885317 Gaia DR3 stars to V 19 (GaiaStarCatalog.V19.starcat, no main file), with magnitude tiers at V 13, 15, 17.
[ExoInstruments] Dust map: nside 1024 (3.4 arcmin), SFD98 (Schlegel, Finkbeiner & Davis 1998, ApJ 500, 525) x0.86 ...
[ExoInstruments] Emission map: H-alpha at nside 1024 (3.4 arcmin), Finkbeiner (2003, ApJS 146, 407) WHAM/VTSS/SHASSA composite
[ExoInstruments] Emission patches: 27 regions at 26 to 52 arcsec, SHASSA (Gaustad et al. 2001, PASP 113, 1326) south and NSNS DR0.2 ... north, ...
[ExoInstruments] Galaxy catalogue: 15730 galaxies, HyperLEDA (Makarov et al. 2014, A&A 570, A13) ...
```

With the complete set the first line reads `Rendered star field: 1806254432 Gaia DR3 stars loaded,
with magnitude tiers at V 13, 15, 17, 19.` A file that is missing says that instead, and names a
script that makes it. Nothing fails silently, and nothing is required.

### What the script guarantees

- **Every byte is checked.** Each mod build pins the sha256 of the release's manifest, and the
  manifest carries the sha256 of every file and of every part of a split one. A part that does not
  match is downloaded again; a file that does not match is never installed.
- **The game never reads half a file.** Downloads go into `PluginData/.sky-data/`, each straight into
  one file at its parts' places, so there are no parts to join and a download takes no more disk than
  the file itself. A file takes its final name, in one rename, only once it is whole and checked.
- **It resumes.** After Ctrl-C, a dropped connection or a reboot, run the same command again: it
  carries on from the bytes already on disk and never fetches a part it has already checked. A
  connection that drops, or a download link that expires, is retried on its own for a few minutes
  before the script gives up.
- **A rerun does not hash 33 GB again.** `PluginData/sky-data-receipt.json` records the size,
  modification time and sha256 of every file the script installed or checked, so it only reads a
  file again when that file changed or is new to it, such as one you copied in by hand.
- **Disk space comes first.** Before it changes anything it compares what is left to download, plus a
  margin, with the free space and what its own removals will free, and stops with both numbers if
  that falls short.
- **Only its own files.** It touches the star catalogue names (`GaiaStarCatalog.starcat` and
  `GaiaStarCatalog.V*.starcat`), the other files of the release, the two H-alpha files it builds,
  `.sky-data/` and the receipt. Everything else in `PluginData` is left alone, and data files the
  game does not read, such as a `.backup`, are listed as left alone.
- **Links are never written through.** At a name the set installs, a link to a file identical to the
  release's is kept, checked by reading through it, and any other link is removed after asking. The
  compact set removes a link at `GaiaStarCatalog.starcat` either way, also after asking. The file a
  link points to is never touched.
- **It asks before** deleting a file it did not install, removing a link, or replacing a file that
  does not match the release. Files it installed itself, and the leftovers of its own downloads, go
  without a question.

Switching between the sets, and what each run cleans up:

| Installed now | You run | It downloads | It removes |
|---|---|---|---|
| Nothing | compact | 8.56 GB | Nothing |
| Nothing | complete | 33.85 GB | Nothing |
| The compact set | complete | `GaiaStarCatalog.starcat`, 25.29 GB | Nothing |
| The complete set | compact | Nothing | `GaiaStarCatalog.starcat`, freeing 25.29 GB |
| `setup_data.py`'s V13 tier | either | The rest; the V13 tier is kept | Nothing |
| A complete run that was interrupted | compact | What the compact set still lacks | The partial `GaiaStarCatalog.starcat` in `.sky-data/` |
| A `GaiaStarCatalog.starcat` of your own, such as an ESA build | compact | 8.56 GB | That file, after asking |
| A `GaiaStarCatalog.starcat` of your own | complete | 33.85 GB | That file, after asking, before any tier arrives |
| A link to a file identical to the release's `GaiaStarCatalog.starcat` | complete | The rest, and nothing for that file | Nothing: the link is kept |

A dust map, galaxy catalogue or galaxy images file that differs from the release's, such as one you
built yourself, is replaced after asking. On the compact set any other `GaiaStarCatalog.V*.starcat`
is removed as well, after asking unless the script installed it: without a main file the deepest
tier sets the star depth, and a tier the release does not have would set it wrong. The complete set
leaves such a tier alone, and the game checks it against the main file. A partial download left by
an earlier data release is removed too.

### Going back

- **From complete to compact:** run the compact script. It removes `GaiaStarCatalog.starcat` and
  downloads nothing.
- **To a shallower sky:** with no `GaiaStarCatalog.starcat` installed, delete the deepest tiers from
  `PluginData` by hand. The deepest one left sets the depth, so `GaiaStarCatalog.V13.starcat` alone
  is a sky to V 13. Running either script again brings the others back.
- **To none of it:** close KSP and delete, from `<KSP>/GameData/ExoInstruments/PluginData/`, the
  files in the table under [Which one](#which-one), `sky-data-receipt.json` and any `.sky-data`
  folder left behind; then the `ExoInstruments-data-build` folder beside `GameData`, where the H-alpha
  builds keep their Python packages and downloads. Leave the files that came with the mod
  (`BrightStarCatalog.tsv`, `ExoplanetCatalog.csv`, `SupernovaTemplates.sntpl`). The sky is then
  honestly empty and everything else still works.

### Manual download

Everything the scripts download is on the release page,
<https://github.com/batistitooo/ExoInstruments/releases/tag/sky-data-1>, beside `SHA256SUMS` and
`NOTICE-sky-data.md`. Each file is one asset under its own name, except the two over 1900 MiB
(1.99 GB), which come in numbered parts: `GaiaStarCatalog.V19.starcat.001` to `.003` and
`GaiaStarCatalog.starcat.001` to `.013`. Join each file's parts in order, then check what you have:

```bash
# macOS and Linux
cat GaiaStarCatalog.V19.starcat.[0-9][0-9][0-9] > GaiaStarCatalog.V19.starcat
cat GaiaStarCatalog.starcat.[0-9][0-9][0-9] > GaiaStarCatalog.starcat
shasum -a 256 -c SHA256SUMS                  # macOS
sha256sum -c --ignore-missing SHA256SUMS     # Linux
```

```bat
REM Windows, in Command Prompt (copy /b does not work in PowerShell)
copy /b GaiaStarCatalog.V19.starcat.001+GaiaStarCatalog.V19.starcat.002+GaiaStarCatalog.V19.starcat.003 GaiaStarCatalog.V19.starcat
certutil -hashfile GaiaStarCatalog.V19.starcat SHA256
```

On Windows, join the main file the same way, naming all thirteen parts in order, and compare what
`certutil` prints with that file's line in `SHA256SUMS`. `SHA256SUMS` lists every asset, so on macOS
the ones you did not download are reported missing; only the files you have need to say `OK`.

Move the joined files, not their parts, into `<KSP>/GameData/ExoInstruments/PluginData/`. Any set of
tiers works on its own, the deepest one setting the depth; take `GaiaStarCatalog.starcat` together
with the four tiers, since without them a wide field reads for minutes. The H-alpha map and patches
are not on the release page: build them with
`python3 "<KSP>/GameData/ExoInstruments/tools/setup_data.py" --only halpha,patches`. A later run of
either download script reads each file you copied in once, and keeps it if it matches the release.

### Credits and licences

These files are not the mod's own work, and its licence does not apply to them. Each stays under its
source's terms, for non-commercial use, with the credit it asks for:

| File | From | Terms |
|---|---|---|
| `GaiaStarCatalog*.starcat` | Gaia DR3. Credit: ESA, Gaia DPAC | CC BY-NC 3.0 IGO |
| `DustMap.dustmap` | SFD 1998 Map of Galactic Dust, Finkbeiner, Schlegel & Davis, Harvard Dataverse | CC0 1.0 |
| `GalaxyCatalog.galcat` | HyperLEDA (Makarov et al. 2014) | Non-commercial use |
| `GalaxyImages.galimg` | DESI Legacy Imaging Surveys DR10, Pan-STARRS1 DR1, SDSS DR9 and DES DR2, through CDS hips2fits and STScI | CC BY 4.0 for the Legacy Surveys, each other survey's own terms, and ODbL 1.0 for the CDS HiPS |


LORRI textures and 3d model - linecraftman - All Rights Reserved

The full credits, the acknowledgement each survey asks for and what was changed in each file are in
[NOTICE-sky-data.md](./NOTICE-sky-data.md), which ships with the mod and with every data release. No
data provider endorses ExoInstruments.

### Why two files are built on your computer

`HalphaMap.emission` is packed from the Finkbeiner (2003) H-alpha composite, and
`HalphaPatches.patchset` from SHASSA and NSNS on that composite's calibration. The terms of SHASSA
and VTSS, two of the surveys inside the composite, do not allow them to be redistributed, so neither
file is in the release. The scripts build them after the downloads instead, by running
`setup_data.py` for whichever of the two is still missing, and build nothing when both are there.
`setup_data.py` keeps its Python packages in a virtualenv in the `ExoInstruments-data-build` folder
beside `GameData`, the same one its own runs use, and these builds install only numpy, scipy,
astropy, astropy-healpix and requests into it. The first time, they download about 600 MB of survey
data (the 50 MB composite from NASA LAMBDA, checked against its sha256, and 550 MB of cutouts
around 27 nebulae) and take up to an hour, most of it fetching the patch cutouts. If a build fails, the downloads stay installed and a rerun
builds what is still missing. `--dry-run` lists the builds it would run without running them.

## The star field: Gaia DR3

Without a star catalogue the sky behind a photographed body is empty. With one, every frame has a
real, correctly placed, correctly coloured star field behind its subject, as deep as the files
installed.

### How deep a star field

| Installed by | Star files | Stars | Depth | Disk |
|---|---|---|---|---|
| `setup_data.py` | `GaiaStarCatalog.V13.starcat` | 5.57 M | V 13 | 78 MB |
| `get_sky_data_compact.py` | the V13, V15, V17 and V19 tiers | 426.9 M | V 19 | 8.08 GB |
| `get_sky_data_complete.py` | those four and `GaiaStarCatalog.starcat` | 1806.3 M | every source in DR3 | 33.37 GB |

**The file names declare the depth.** `GaiaStarCatalog.starcat` is the main catalogue. A tier such as
`GaiaStarCatalog.V17.starcat` holds exactly the main catalogue's stars at V 17 or brighter, in the
same order. With no main file installed the deepest tier stands in for it, and its cut is as deep as
any frame goes, so a set of tiers never passes for more than it holds, and a download interrupted
after its first tiers still leaves a valid install at their depth. The game checks the shallower
tiers against the one standing in and refuses any that disagrees.

**A frame deeper than the catalogue says so.** When an exposure's own limit is fainter than the
installed depth, its stars are drawn to that depth and the capture readout shows `N stars to V 19.0`
where it would otherwise show `N stars`. The depth is stated once, when KSP loads the catalogue,
rather than warned about at every capture:

```
[ExoInstruments] Rendered star field: 5572882 Gaia DR3 stars to V 13 (GaiaStarCatalog.V13.starcat, no main file).
[ExoInstruments] Rendered star field: 426885317 Gaia DR3 stars to V 19 (GaiaStarCatalog.V19.starcat, no main file), with magnitude tiers at V 13, 15, 17.
[ExoInstruments] Rendered star field: 1806254432 Gaia DR3 stars loaded, with magnitude tiers at V 13, 15, 17, 19.
```

The same readout note appears on any set when the per-frame budget holds a wide field in a dense part
of the sky shallower ([Every star Gaia has](#every-star-gaia-has)), and a capture warning then names
the tier it used.

A `GaiaStarCatalog.starcat` of your own, such as a build from the ESA archive, is a main file with no
declared depth. The game checks every tier beside a main file against it, so the release's deeper
tiers are refused beside a `G < 13` build, and the download scripts ask before removing or replacing
it.

### Why it is not in the mod zip

The mod used to ship **Tycho-2**: 29.3 MB for 2.5 million stars complete to about V = 11.5. That is
61.9 stars/deg², so an RC20 frame held roughly **four** stars where a real 30-second sub holds
hundreds. It was the worst of both worlds, 29.3 MB carried to deliver a sky that still looked empty.

A real star field means Gaia, and Gaia's own counts say what that weighs at the 14 bytes/star
this format uses:

| Faint limit | Stars | File |
|---|---|---|
| G < 13 | 7.4 M | **103 MB** |
| G < 14 | 16.8 M | **236 MB** |
| G < 15 | 36.9 M | **517 MB** |
| G < 16 | 78.0 M | **1.1 GB** |
| G < 18 | 304.9 M | **4.3 GB** |
| every source in DR3 | 1806.3 M | **25.3 GB** |

Counts are `SELECT COUNT(*) FROM gaiadr3.gaia_source WHERE phot_g_mean_mag < N`, asked of the
archive rather than estimated. An earlier version of this table was shifted by one magnitude and
its `G < 18` row was nearly double the real count.

Disk is exactly 14 bytes/star. That was 12 before the reddening column landed (format version 3),
so a catalogue costs a sixth more than it used to.

None of that belongs in a mod download, and on a disk it is fine. So the zip carries no stars: they
are a separate download from the data release, and without them the sky is honestly empty rather
than thinly and wrongly populated.

### Choosing a depth

The catalogue is memory mapped, not read: KSP keeps only each file's declination index in memory
(7 kB) and the operating system pages in the bands a frame looks at, so depth costs disk and nothing
else while you play. The V 13 tier alone already holds more than twice the stars of the Tycho-2 file
this replaces, at a far deeper limit. The compact set is the one to start with, and the complete set
is for frames that reach past V 19.

A frame only ever touches the stars near it (the format is banded in declination and binary-searched
in right ascension), but inside its field it reads every star whatever the exposure's own limit,
because the file is sorted by position and not by brightness. At `G < 15` that costs nothing. On the
all-sky file it is the whole cost, which is what the magnitude tiers below remove.

What grows with depth is how many stars get drawn per frame, which is the entire point. At `G < 15`
the worst realistic case in the roster is the RedCat 51's 13.2 deg² field toward the Galactic plane,
43 000 stars in one unguided frame with 54-pixel trails, which deposits in **8 ms** against 552 ms
for the instrument's PSF convolution over the same frame.

### Every star Gaia has

The complete set adds `GaiaStarCatalog.starcat`: all 1.81 billion sources of Gaia DR3, **25.3 GB** in
this format, far too much for any archive query to return and not too much for a disk. It was packed
from ESA's bulk release by this mod's own packer (see
[Building the data from its sources](#building-the-data-from-its-sources)) and is published in
thirteen parts, which the script writes straight into one file as it downloads them.

**The magnitude tiers are what make it usable.** The file is sorted by position, not brightness, so
a search reads every star inside its field whatever the exposure's limit. A BRITE field toward the
Galactic centre holds 456 million of them, and reading them all to keep the 15 million brighter than
V = 17 took 16 s and 6 GB of reads. A tier holds exactly the main file's stars down to its cut, in
the same order, so a search reads about what it keeps. Both sets carry the same four tiers, byte for
byte, which is why switching between them only adds or removes the main file:

| Tier | Stars | File |
|---|---|---|
| `GaiaStarCatalog.V13.starcat` | 5.57 M | 78 MB |
| `GaiaStarCatalog.V15.starcat` | 27.7 M | 388 MB |
| `GaiaStarCatalog.V17.starcat` | 117.2 M | 1.64 GB |
| `GaiaStarCatalog.V19.starcat` | 426.9 M | 5.98 GB |

Each frame is served by the shallowest file that reaches its own limit and gets exactly the stars
the main file would have given it, which `tools/starcat-tests` checks star for star. With the main
file installed, the log names the tiers it found:

```
[ExoInstruments] Rendered star field: 1806254432 Gaia DR3 stars loaded, with magnitude tiers at V 13, 15, 17, 19.
```

**One tracked frame reads at most 10 million catalogue records**, and a trailed one fewer, in
proportion to what its trails cost to draw. Past that the field comes from the deepest tier that
fits, whole and uniformly shallower, and says so: the capture readout shows `N stars to V 15.0`, and
the log names the tier and the depth the exposure could have reached. Only wide fields toward the
Galactic plane get there. Measured under Mono, which is what KSP runs:

| Field | Limit | Served from | Records read | Search |
|---|---|---|---|---|
| RC20, Galactic centre | V 22 | main file | 32 383 | 2 ms |
| RedCat 51, Galactic centre | V 13 | V13 tier | 12 691, against 19.2 M without tiers | 1 ms |
| RedCat 51, Galactic centre | V 22 | V19 tier, by the budget | 3.49 M | 0.2 s |
| RedCat 51, M51 | V 22 | main file | 99 000 | 51 ms |
| BRITE, Galactic centre | V 22 | V15 tier, by the budget | 2.24 M | 0.7 s |
| BRITE, M51 | V 22 | main file | 3.03 M | 0.45 s |

On the compact set the rows served here from the main file come from the V19 tier instead, and stop
at V 19; the budget works the same way on both sets.

Drawing those stars, photometry and projection of each one included, is the larger cost: 3.3 s for
BRITE toward the Galactic centre, 3.8 s for a guided 300 s RedCat 51 frame there, and 5.9 s for an
unguided 60 s one, whose 200-pixel trails hold it to the V17 tier.

The search runs on the background pass with the rest of the frame, so pressing Capture never stalls
the game, and stars go from the catalogue straight into the image without being collected first, so
a deep field costs time and not memory.

### What you actually get

A 0.3° cone toward the Galactic centre at `G < 15` holds **3264 stars/deg²**: about **220 stars in a
single RC20 frame**.

Photometry is converted from Gaia's G and G_BP − G_RP to the Johnson V and B−V the rest of the mod
works in, using **Gaia's own published relations** (DR3 documentation Table 5.9). This matters more
than it sounds: a heavily reddened bulge star has `G − V = −3.56`, so a `G < 15` cut reaches
V = 18.6 for the reddest stars. Stars with no measured Gaia colour keep G as V and are flagged as
colourless rather than given an invented colour.

Proper motions are dropped: at the finest plate scale modelled here they would move a typical field
star by one pixel every few years of in-game time.

### Interstellar reddening (format version 3)

Gaia's photometry is **observed** photometry: `G` and `G_BP − G_RP` already carry whatever dust sits
in front of the star, and nothing in the conversion above deredden them. That used to leave a hot
star behind two magnitudes of dust indistinguishable from an intrinsically cool one, and the
photometry modelled both as the cool one, integrating a Planck curve at a temperature the star does
not have. On FORS2's 7700 Å band that is worth a median 57 mmag and up to 807 mmag; on the RC20's
2600 Å band, 8 and 166 mmag. Ten times worse on the wider band, because a *shape* error needs band
to act on.

Version 3 carries a per-star `E(B−V)` so the two separate: deredden the colour for the real
photosphere, and put the extinction curve into the bandpass integral as a shape. **Nothing is
attenuated twice**, the integrand is normalised at Johnson V, the extinction factor is written
normalised at V too and is exactly 1 there, so the observed magnitude still sets the flux and only
its distribution across the band changes. `tools/reddening-tests` checks that "exactly", not to a
tolerance.

The estimate is **Gaia's own**: `gspphot` fits an atmosphere model to each source's BP/RP spectrum
and parallax and reports the extinction that fit implies, so it is per-source and needs no distance.
Where `gspphot` has no solution the star is drawn exactly as version 2 drew it, which is honest
rather than filled in from a sight-line average that would be wrong for a foreground star.

**Version 2 files still load.** They simply have no reddening column, every star reads as "not
estimated", and the result is bit-identical to before. Rebuilding is worth doing when convenient,
not urgent, and note that a version 2 run's `<out>.cache` is **not reusable**, because it was
fetched without the `ag_gspphot` column.

## Optional: the interstellar dust map

Total Galactic reddening along the line of sight, reported with every frame. Both download scripts
install it ([Data files](#data-files-download-them)); to build it from its source instead:

```
cd tools
python3 -m venv env && ./env/bin/pip install dustmaps healpy numpy astropy
./env/bin/python pack_dust_map.py --out DustMap.dustmap
cp DustMap.dustmap "<KSP>/GameData/ExoInstruments/PluginData/"
```

The first run fetches **SFD98** (Schlegel, Finkbeiner & Davis 1998, ApJ 500, 525), about 150 MB,
once. It is applied with the 0.86 recalibration of Schlafly & Finkbeiner (2011, ApJ 737, 103), which
is the standard use of SFD98 today. `--map planck` uses Planck's GNILC map instead (5′ rather than
6.1′, but a 1.6 GB fetch). At nside 1024, finer than either source map's own beam, the whole sky
is 24 MB and loads in one block.

**This is the TOTAL column**, so it describes what lies beyond the whole Galaxy. It is deliberately
never applied to a catalogue star: a star sits *inside* the Galaxy with an unknown fraction of the
column in front of it, and using this on one would over-redden every foreground star by up to the
whole column. That is what the per-star `gspphot` estimate above is for.

What it does instead is get reported. The observing panel states `E(B−V)` and `A(V)` toward the
field, and an exported FITS carries `EBV` and `AV` with the map's provenance in a `COMMENT`. Both
are **omitted** rather than zero-filled when no map is installed: a missing keyword says "not
measured", a zero would say "no dust", and only one of those is true.

## Optional: the H-alpha emission map

Diffuse ionised gas, which is what the narrowband filters exist for. **Nothing ships.**

`setup_data.py` fetches the composite from NASA's LAMBDA archive and **verifies its SHA-256 before
using it**. That check is the point: the archive's URLs move, and the nside 512 map sitting next to
this one in the same directory is a plausible-looking wrong answer that would silently produce a
plausible-looking wrong sky. A digest turns both failure modes into an error instead.

To do it by hand, from <https://lambda.gsfc.nasa.gov/product/foreground/fg_halpha_get.html>:

```bash
curl -O https://lambda.gsfc.nasa.gov/data/foregrounds/fink_halpha/Halpha_fwhm06_1024.fits
cd tools
python3 -m venv env && ./env/bin/pip install numpy astropy astropy-healpix
./env/bin/python pack_halpha_map.py --input ../Halpha_fwhm06_1024.fits --out HalphaMap.emission
cp HalphaMap.emission "<KSP>/GameData/ExoInstruments/PluginData/"
```

Note `astropy-healpix`, which is **not** `healpy`: this packer imports `astropy_healpix`, and
installing only `healpy` gets you an `ImportError` several minutes in.

That file is 49 MB, HEALPix nside 1024, and is the **Finkbeiner (2003, ApJS 146, 407)** composite of
WHAM, VTSS and SHASSA, already published in rayleighs, the unit the photometry converts from, so
nothing is reinterpreted on the way in. Packed it becomes 24 MB, reproducing the source to 0.0488%,
which is exactly half-float precision and therefore the whole cost of storing it.

**Take the nside 1024 file, not the nside 512 one the same page offers.** They are the same product:
degrade the 1024 to 512 and it matches the native 512 file to 0.8% in the median. But the map's beam
is 6′ FWHM and nside 512 gives **6.87′ pixels, coarser than the beam itself**, undersampled by a
factor 2.3 against Nyquist. The two disagree by 7.3% at the 90th percentile and the 512 loses 130 R
off the brightest peak in the sky. nside 1024's 3.44′ pixels sample a 6′ beam properly. The packer
keeps whatever nside the input has: going finer would store interpolation rather than data.

**6 arcmin is the data's limit**, not the renderer's. That is 94 pixels across on the RedCat and
1300 on the RC20 behind its Barlow, so the map shows real structure in a wide field and a smooth
glow at high magnification. No published all-sky Hα map does better.

It is deposited **only** when the active filter admits at least one line, so a frame that cannot see
gas costs nothing. That gating is the same `ThroughputAt` call that supplies the coefficient, so the
two cannot disagree.

### What the other lines do

The map measures Hα, but a filter rarely admits Hα alone, a 7 nm filter centred on it also passes
[N II] 6548 and 6584, twenty angstroms away. Those, and the [S II] doublet, are **derived from the
physics that sets them** rather than from a ratio picked to look right.

Hα is a *recombination* line: its emissivity is fixed by how many protons recombine and falls only
slowly with temperature. [N II] and [S II] are *collisionally excited*, an electron has to be
knocked about 2 eV up, so they carry `exp(−E/kT)` and rise steeply with it. The ratio between them
is therefore a **thermometer**, and that is exactly how it is used observationally: Madsen, Reynolds
& Haffner (2006, ApJ 652, 401) measure the warm ionised medium's temperature by inverting these
expressions. The emissivity ratios are Haffner, Reynolds & Tufte (1999, ApJ 523, 223) eq. 1-2, with
gas-phase N/H = 7.5 × 10⁻⁵ and S/H = 1.86 × 10⁻⁵.

Nitrogen needs no ionisation correction, charge exchange with hydrogen locks N⁺/N to H⁺/H, which
is why [N II]/Hα is the cleaner thermometer. Sulphur has no such lock, so S⁺/S stays explicit; it is
obtained the way the papers obtain it, from the observed [S II]/[N II], which is nearly independent
of temperature because the two lines sit within 2% of the same excitation energy.

The one modelled step is the temperature itself, interpolated logarithmically between two measured
anchors: **6500 K at 1000 R** (a classical H II region, which cools efficiently) and **10 000 K at
1 R** (faint high-latitude gas). That reproduces the WIM's most robust observed property, bright
nebulae are Hα-dominated, faint diffuse gas is [N II]-rich, and the frame reports the temperature
it used, because it is the one number here that is a model rather than a measurement.

`tools/emission-tests` checks the result against the published values at both ends: [N II]/Hα comes
out **0.26 at 6000 K** (H II regions are measured at 0.15-0.35) and **0.73 at 8000 K** (the WIM at
0.3-0.9), with [S II]/[N II] flat to 9% across 6000-10 000 K while [N II]/Hα moves 432%, the
signature of a temperature gradient rather than an abundance one.

**[O III] 5007, [O II] 3727 and [O I] 6300 are deliberately not synthesised.** [O III] needs O⁺⁺,
which needs photons above 35 eV; the diffuse gas is lit by Lyman continuum that leaked out of H II
regions and is far too soft to make much of it, so [O III] does **not** track Hα; it is strong in
planetary nebulae, supernova remnants and a few hot cores, and weak everywhere between. [O I] traces
the neutral boundary rather than the ionised gas. Deriving either from an Hα map would be inventing
a sky, so those filter positions stay empty until a survey of their own is installed.

## The resolution limit, and what was done about it

This is the mod's largest known limitation, and it is worth stating precisely because it is a
property of the available data rather than of the code.

The Finkbeiner composite has a **6 arcmin beam**. Everything that makes a nebula recognisable in a
photograph is finer than that:

| structure | size | beams across | what a frame shows |
|---|---|---|---|
| Horsehead, the head itself | 3′ | **0.5** | nothing |
| M42 Trapezium / Huygens region | 5′ | **0.8** | nothing |
| Horsehead, whole silhouette | 8′ | **1.3** | nothing |
| Filaments in IC 1396A | 2′ | **0.3** | nothing |
| M42's wings and dark lanes | 10′ | 1.7 | a smudge |
| Elephant's Trunk IC 1396A | 20′ | 3.3 | a smudge |
| Rosette pillars | 10′ | 1.7 | a smudge |
| Rosette ring | 80′ | 13.3 | its outline |
| M42 as a whole | 85′ | 14.2 | its outline |
| North America | 120′ | 20.0 | its outline |
| IC 1396 as a whole | 170′ | 28.3 | its outline |

Only the last four render as shapes, and none of the detail inside them does. A real astrophotograph
works at 2 arcseconds, **180 times finer**, which is why the pictures look different. No display
setting, stretch or stacking recovers information the file does not contain.

Two further consequences worth knowing:

* **A dark nebula cannot be rendered at any resolution from an emission map.** What defines the
  Horsehead is the *absence* of light where dust blocks the emission behind it, and the map holds
  only what is emitted. `Core/DeepSkyCatalog` marks dark nebulae as such and the sky chart says so.
* Around the very brightest object in the sky the composite carries a visible **artefact**: a ridge
  about 10′ wide and 1.5° long through M42, whereas M42 is a roughly round 85′ × 60′ nebula. It is
  in the published file, reading it with `healpy` directly reproduces it, and is most likely a
  saturation bleed in the survey images the composite mosaics.

### The patch layer

The one thing that helps is finer data, and it exists over part of the sky. **SHASSA** (Gaustad,
McCullough, Rosing & Van Buren 2001, PASP 113, 1326) images everything south of **+15° declination**
at **0.8 arcmin**, 7.5× finer, at which the Horsehead spans 10 elements instead of 1.3.

```
cd tools
python3 -m venv env && ./env/bin/pip install numpy scipy astropy astropy-healpix requests
./env/bin/python pack_shassa_patches.py \
    --composite "<KSP>/GameData/ExoInstruments/PluginData/HalphaMap.emission" \
    --out HalphaPatches.patchset
cp HalphaPatches.patchset "<KSP>/GameData/ExoInstruments/PluginData/"
```

Cutouts come from **NASA SkyView**, which mosaics and reprojects SHASSA on request, so nothing has to
download the survey's 2.3 GB of fields.

**Why patches and not a finer all-sky map.** Resolution is only worth storing where there is
something to resolve. All-sky at 0.86′ is 201 million HEALPix cells and **403 MB**, nearly all of it
diffuse background that 6′ already describes perfectly. A degree or two around each catalogued object
is about **5 MB for the whole catalogue**, eighty times smaller for the same result on every target
anyone actually points at. Outside a patch the all-sky map answers, which is the layered arrangement
every real survey archive uses. The frame reports which layer it came from and at what sampling.

**The calibration is measured, not assumed.** SHASSA's own pixel units are not taken on trust. Each
cutout is smoothed to the composite's 6′ beam and regressed against the composite over the same area,
which *measures* the scale between them and prints it. The patch then stores

    composite  +  scale × (cutout − smoothed cutout)

so the absolute calibration stays exactly the composite's and SHASSA contributes only structure finer
than 6′, which is the only thing it is being used for. Smoothing a patch back to 6′ returns the
composite. The fine term is apodised to zero across the patch's outer margin, so a patch joins the
base map continuously instead of leaving a step. Measured residual after matching at 6′: about 20%,
which is the uncertainty on the *amplitude* of the fine structure and is reported per patch.

**What it does not fix, and one thing it exposes.** Two of these objects are unusable at any
resolution: both all-sky Hα surveys carry a **detector bleed streak** through M42; a saturated
core spills charge along a CCD row, leaving a bright horizontal spike across 31% of one row of the
cutout, and Carina and the Tarantula have milder versions. It is in the published data and nothing
here removes it, so the packer detects it (by contrast against the vertical neighbourhood, since a
row percentile cannot separate a one-row trail from a row that merely crosses a bright nebula) and
warns per patch. The per-patch **rim agreement** with the base map is printed too, and it is the
number that says which targets are worth pointing at: the Horsehead, Flame and Eagle join within 8%,
the Lagoon within 10%, the Rosette within 26%, while M42's rim disagrees by **392%**.

SHASSA stops at +15°, so IC 1396 (+57°), North America (+44°), the Heart and
Soul, the Bubble and the Cave stay at 6′. VTSS covers the northern plane at 1.6′ and is the obvious
next step. And even at 0.8′ these are survey images: M42's Trapezium spans 6 elements rather than
0.8, which is a nebula rather than a smudge, but it is not a two-arcsecond astrophotograph and will
not look like one.

### Looking at a field without the game

`tools/preview_field.py` projects an installed map through an instrument's exact geometry and
writes a PNG of nothing but the map -- no PSF, no noise, no detector:

```
./env/bin/python preview_field.py --ra 05:41:00 --dec="-02:12:17" --instrument redcat --binning 1 --zoom
```

It exists to split one question in two. When a frame shows something odd, it either comes from the
DATA the survey holds toward that direction or from the pipeline that turns it into electrons.
Anything visible in the preview is in the survey; anything visible in the game but not in the
preview is in the pipeline. It also prints how many frame pixels one map cell spans, which is the
number that identifies a cell-scale artefact.

### Continuum-subtraction residuals, and how they are removed

SHASSA removes stellar continuum by scaling an off-band image and subtracting it from the H-alpha
one (Gaustad et al. 2001, PASP 113, 1326). The scaling is one number for a whole field, so it cannot
be right for every stellar colour at once, and on the brightest stars it misses: **too much
subtracted leaves a hole, too little leaves the star itself**. Both signs occur and neither is
emission.

**Thresholding on value cannot tell those from real structure** -- an H II region has genuine knots
five times its local median and a dark globule genuinely reaches a tenth of it. The residuals are
distinguishable by their *cause*, which is a catalogued object at a known position. Measured on the
Horsehead patch: 154 cells depart from their neighbours by more than a factor 2.5 either way, **43 of
them within 5 arcmin of Alnitak** and the nearest 0.5 arcmin from it, while sigma Ori at V = 3.80,
Alnilam at V = 1.69 and HD 37903 at V = 7.83 have **none between them**.

So a cell is repaired only where both hold: it departs from its own neighbours by more than a factor
2.5, **and** it lies within the masking radius of a star bright enough to produce a residual. Real
structure fails the second test wherever it is. The radius scales as the square root of the stellar
flux -- the subtraction error at a given radius is a fixed fraction of the stellar profile there, so
the radius at which it falls below the sky's noise grows as sqrt(flux) -- anchored at 10 arcmin for
V = 1.77 and cut off at V = 4.5, where it is 1.8 arcmin, about two cells. The star positions are the
Gaia catalogue's own, so a residual and the star that made it cannot end up in different places.

Repaired cells are then filled from the neighbours that survive: same survey, same calibration, same
resolution, so there is no seam. The load message reports the count and nothing is claimed to have
been measured there.

### Which H-alpha survey to install, per target

Resolution is **free at render time**. The deposit is one interpolated lookup per frame pixel
whatever the map's resolution, measured over a full 4144 x 2822 frame:

| map resolution | cell size | per lookup |
|---|---|---|
| nside 256 | 824 arcsec | 226 ns |
| nside 1024 | 206 arcsec | 233 ns |
| nside 4096 | 51.5 arcsec | 233 ns |
| nside 8192 | 25.8 arcsec | 237 ns |

A thirty-two-fold increase in resolution costs **5%**. Storage grows; time does not.

What limits you is coverage, not cost. The deep narrow-band surveys are Galactic-plane surveys:

| survey | resolution | coverage | continuum |
|---|---|---|---|
| **IPHAS** DR2 (Drew et al. 2005; Barentsen et al. 2014) | 0.33"/px | 29 < l < 215, \|b\| < 5, north | photometric r, i per star |
| **VPHAS+** DR4 (Drew et al. 2014) | 0.21"/px | southern plane, \|b\| < 5 | photometric u, g, r, i per star |
| **SHS** (Parker et al. 2005, MNRAS 362, 689) | 0.67"/px | dec < +2, \|b\| < 10 | film, flux-calibrated to SHASSA |
| **SHASSA** (Gaustad et al. 2001) | 0.8'/px | dec < +15, all-sky | one scaling per field |
| **VTSS** (Dennison et al. 1998) | 1.6'/px | dec > -15 | one scaling per field |

IPHAS and VPHAS+ are the ones that **eliminate the cause**: they image r and i alongside H-alpha, so
the continuum is removed per star with its own measured colour rather than by one scaling for a
whole field. Where they reach, the residuals do not exist.

Against the fourteen patches this project ships positions for:

* **Ten are in the plane** and covered at sub-arcsecond resolution -- the Rosette by IPHAS; the
  Seagull, Carina, Rim, Cat's Paw, Lobster, Lagoon, Trifid, Eagle and Omega by VPHAS+ and SHS. That
  is a factor 150 to 230 finer than SHASSA, and no subtraction residuals.
* **Four are not**: M42 at b = -19.3, the Flame at -16.3, the Horsehead at -16.8 and the Tarantula
  at -31.7. Every deep survey stops at \|b\| < 10. For those, **SHASSA at 0.8 arcmin is the best
  data that exists**, and its residuals have to be repaired rather than out-resolved.

## Optional: the galaxy catalogue

Both download scripts install it ([Data files](#data-files-download-them)). Galaxies are rendered
from their own measured shape, so the catalogue supplies
four quantities per object: total B magnitude, the diameter of the 25 B-mag/arcsec² isophote (D25),
the axis ratio of that isophote, and its position angle.

```
cd tools
python3 -m venv env && ./env/bin/pip install numpy requests
./env/bin/python pack_galaxy_catalog.py --bmax 15.0 --out GalaxyCatalog.galcat
cp GalaxyCatalog.galcat "<KSP>/GameData/ExoInstruments/PluginData/"
```

The packer queries **HyperLEDA** (Makarov et al. 2014, A&A 570, A13) directly. If the archive is
unreachable, export the same columns by hand from <http://atlas.obs-hp.fr/hyperleda/> and pass
`--input leda.csv`. `--bmax 15` keeps 15 732 galaxies in 0.9 MB; `--bmax 13` keeps 1454 in 82 KB and is
plenty for the RedCat.

HyperLEDA is the homogenised compilation that folds in RC3 (de Vaucouleurs et al. 1991), the
classical source for exactly these parameters, plus everything measured since.

**Why D25 and not a half-light radius.** D25 is what the wide-field catalogues actually measure for
tens of thousands of galaxies; fitted half-light radii exist for far fewer. The conversion costs
nothing in rigour: a total magnitude and an isophotal diameter **over-determine** a two-parameter
profile, so the half-light radius follows from the two together with no free constant. The profile
shape comes from the morphological type, de Vaucouleurs (1948) R^(1/4) for spheroids, Freeman
(1970) exponential for disks, which are Sérsic n = 4 and n = 1, and where a catalogue carries a
fitted index the packer stores it and flags it as measured.

Where the two are inconsistent (a galaxy too faint in total to reach 25 mag/arcsec² anywhere at its
quoted size) there is no solution, and the renderer keeps the **size**, which is what the frame
shows, rather than the isophote, which it does not.

Photometry goes down the same path as a catalogue star, with the Galactic foreground extinction
applied in full, a galaxy sits behind the whole column, which is the one case the dust map's total
reddening applies to without qualification.

The packer prints five named galaxies as it finishes, so a units error cannot pass silently: M31
must come out at B_T 4.29 and D25 177.8′ (2.96°), M87 at 7.11′ and b/a 0.938.

Galaxies are drawn as crosses on the sky chart down to B = 11, sized to their own extent; the camera
has no such cut and draws whatever clears the frame's noise floor. `tools/galaxy-tests` validates the
profile against SciPy and astropy: b_n to 4 × 10⁻¹⁵, the surface brightness against astropy's
`Sersic2D` to 1.2 × 10⁻¹³, the deposited flux to 4.5 × 10⁻⁴ over 81 shapes.

## Optional: real galaxy imagery, so a galaxy is not a smooth ellipse

A Sérsic profile fitted to four catalogued numbers is an ellipse of light, and that is all it can
ever be. Measured over the 156 galaxies the sky chart plots, on the RC20 at 4×4 in a 300 s sub: M31
peaks at **10.4σ** above the sky and reaches 3σ only out to a third of its catalogued radius, M51 at
21.9σ. That is why a spiral reads as nothing; its light is spread perfectly evenly. None of them
has arms, a dust lane or a knot, and **no published relation puts them back**: those are properties
of the individual galaxy, not of its Hubble type.

So the structure comes from a photograph of that galaxy:

```
cd tools
python3 -m venv galaxy-images/env
./galaxy-images/env/bin/pip install numpy scipy astropy requests
./galaxy-images/env/bin/python pack_galaxy_images.py \
    --catalog "<KSP>/GameData/ExoInstruments/PluginData/GalaxyCatalog.galcat" \
    --bmax 11 --out GalaxyImages.galimg
cp GalaxyImages.galimg "<KSP>/GameData/ExoInstruments/PluginData/"
```

Sources are the **DESI Legacy Imaging Surveys DR10** (Dey et al. 2019) and **Pan-STARRS1 DR1**
(Chambers et al. 2016), in two bands so the shape can be interpolated to the filter actually fitted:
the arms come out bluer than the bulge because they were measured that way.

**Only the shape is taken.** Every map is normalised to unit total flux, so brightness still comes
from HyperLEDA's B_T through the same photometric chain a mapless galaxy uses. A survey's zero point
never enters the render, and installing maps cannot make a galaxy brighter than the catalogue says.

Three things the packer does that are worth knowing about:

* **It measures each service's linearity instead of trusting it.** The Pan-STARRS *r* and *i* HiPS
  turn out to be asinh-scaled, with nothing in the header saying so; packed as shape maps they would
  have flattened every nucleus and still looked like galaxies. `galaxy-images/check_linearity.py`
  does aperture photometry on each service's own cutouts against the Gaia DR3 synthetic photometry
  catalogue, with a colour term; those two bands fail it at slope 0.42-0.51 where a linear image
  gives 1.0, and are not used. The same test admits SDSS DR9 *g/r/i/z* (four measured-linear bands)
  and DES DR2 *g/r*, and excludes SDSS *u* and DES *i*.
* **Foreground stars are left in.** A star in the map costs a second draw from the star catalogue
  and a bounded slice of the galaxy's flux budget; masking it costs an inpainted patch, and no
  inpainting can invent the galaxy behind a mask: the patches read as grey discs stamped on the
  image. `--max-stars N` restores the old Gaia-astrometry cut for anyone who wants it.
* **A close companion is kept, not masked.** M51 and NGC 5195 arrive as the survey saw them, bridge
  included, normalised to the sum of their catalogued fluxes, and the companion is not drawn twice.

At B ≤ 11 that is 148 galaxies of the 155 on the chart, in 452 MB, loaded lazily: only the maps a
frame actually contains are read from disk. The three with nothing at all (the SMC, NGC 4945,
NGC 2997) are far south of Pan-STARRS' limit and outside the Legacy footprint. The giants are the ones the cap bites: M31's 4.7° box is stored at
16.7″ per map pixel by default, and `--giant-pixels 4096` puts it at 4.2″ for 32 MB more.

The sky chart says on hover whether a galaxy has real imagery and at what sampling, and the capture
readout says which of the two each galaxy in the frame came from, so the picture never claims more
resolution than the data behind it. `tools/galaxy-image-tests` checks the whole chain against an independent astropy
reprojection: flux conservation lands at 100.02 %, geometry at 1.6 × 10⁻⁶ map pixels.

## Supernovae, and what the galaxy catalogue has to carry

Supernovae need one quantity the four rendering parameters do not include: a **distance modulus**.
Without it a galaxy's luminosity is unknown, so its rate is unknown and an event's apparent brightness
would be invented. Catalogue format version 2 carries it, taken from HyperLEDA's own adopted distance
where there is one, its weighted mean of published distances next, and the kinematic value last. A
galaxy with none simply hosts nothing, which is the honest failure.

A version 1 catalogue keeps working for everything else and hosts no supernovae at all. Rerunning
`setup_data.py` rebuilds it: the script reads the on-disk format version and replaces a file that is
too old, so there is no flag to remember.

```
python3 "<KSP>/GameData/ExoInstruments/tools/setup_data.py" --with galaxies
```

The templates themselves ship with the mod (`PluginData/SupernovaTemplates.sntpl`, 345 KB): Nugent's
spectral time series for each class, resampled and integrated through the mod's own bandpasses.
`tools/pack_supernova_templates.py` rebuilds them from the published originals at
<https://c3.lbl.gov/nugent/nugent_templates.html>, with Bessell B from the SVO Filter Profile Service
to set the zero point each template's peak magnitude is quoted in.

## Colour, dispersion, and the sky's own lines

Three deeper layers of realism, each validated against an independent professional reference
(see `tools/colour-tests`, `tools/refraction-tests`, `tools/airglow-tests`):

**Colour is colorimetry, not channel assignment.** A red filter is not the display's red primary, so
composing colour by feeding band counts into R, G and B makes the colours depend on the filter set
rather than on the sky. The mod now carries the full CIE 1931 chain: the standard observer table
generated from `colour-science`, the exact IEC sRGB transform, gamut mapping that desaturates instead
of clipping so hue survives, and fits each instrument's own 3x3 colour matrix from its real filter
curves, the same construction as a raw converter's, with the residual measured and reported (typical
star: 0.017 in CIE xy for the ZWO top-hats, 0.009 for FORS2's measured curves). Emission lines are an
order of magnitude worse for any broadband set, which is *why* narrowband imaging uses stated
palettes: HOO and SHO are labelled conventions here and skip the colorimetry. The composite stretches
**luminance only**, carrying chromaticity through untouched, so a nebula's core keeps its measured
colour instead of washing to white.

**The atmosphere is a prism.** Air's refractive index (Filippenko 1982, checked against three
published formulations to the literature's own spread of 6e-5) depends on wavelength, so a star at
z = 45 deg is smeared over 1.35" between 400 and 700 nm, twenty RC20 pixels, three hundred ZIMPOL
pixels. The PSF is now built across the passband: each sub-band's kernel at its own wavelength
(Airy scale, seeing's lambda^(-1/5), dispersion offset), summed with photon weights, exactly a
chromatic PSF, since convolution is linear. SPHERE carries its real dispersion corrector (Beuzit et
al. 2019) at a stated 5% residual.

**The night sky is mostly lines.** ESO's measured sky model (Noll et al. 2012, on the Hanuschik 2003
Paranal spectra) replaces the flat 21.7 mag/arcsec^2: 11148 R of [O I], Na and OH-forest lines
against 5290 R of continuum, scaled by the van Rhijn shell geometry (with the [O I] red doublet on
its own 250 km layer). An [O I] 6300 filter now sees **11x** the sky an [S II] filter does (the
real reason ground-based [O I] imaging is hopeless), and pushed through the Bessell V band and the
mod's own zero point, the dark sky comes out **V = 21.78** against Patat's measured 21.7 +/- 0.2, a
number that never entered the model.

## Building the data from its sources

None of this is needed to play. It is how every file in the data release was made, and how to make
one the release does not offer: a star catalogue cut at a Gaia G limit of your own, a deeper galaxy
catalogue, or any file at all when GitHub is out of reach. Each product's own chapter above explains
what its packer does; this one covers the tools around them.

### setup_data.py

```bash
python3 "<KSP>/GameData/ExoInstruments/tools/setup_data.py"
```

With no arguments it installs `GaiaStarCatalog.V13.starcat` from the data release (78 MB, stars to
V 13, checked against its sha256, no account needed) and builds the dust map, H-alpha map and galaxy
catalogue from their sources. It finds KSP from its own location, builds a private virtualenv,
downloads what has to be downloaded, runs each packer, checks each result and installs it into
`PluginData/` through a staging file, so a link already there is replaced rather than written
through. Run from inside `GameData` it works in `<KSP>/ExoInstruments-data-build`, which can be
deleted afterwards. It is safe to interrupt and rerun: anything already installed is skipped and
every packer resumes from its own cache.

| Product | File | Size | Source | Built |
|---|---|---|---|---|
| `stars` | `GaiaStarCatalog.V13.starcat` | 78 MB | The data release | By default |
| `stars`, with `--stars esa` | `GaiaStarCatalog.starcat` | 103 MB at G < 13, 236 MB at G < 14 | Gaia DR3, via the ESA archive | Instead of the above |
| `dust` | `DustMap.dustmap` | 25 MB | SFD98 via `dustmaps` | By default |
| `halpha` | `HalphaMap.emission` | 25 MB | Finkbeiner (2003) via NASA LAMBDA | By default |
| `galaxies` | `GalaxyCatalog.galcat` | 0.9 MB at B ≤ 15 | HyperLEDA | By default |
| `patches` | `HalphaPatches.patchset` | 14.6 MB | SHASSA in the south, NSNS in the north | With `--with patches` |
| `images` | `GalaxyImages.galimg` | 452 MB at B ≤ 11 | Legacy DR10, Pan-STARRS, SDSS9, DES DR2 cutouts | With `--with images` |

`patches` and `images` are opt-in, not because they are worth less but because they cost more to
build: both fetch survey cutouts object by object, and `images` runs for hours.

```bash
# everything, including the two opt-in products
python3 "<KSP>/GameData/ExoInstruments/tools/setup_data.py" --with all

# just the products you name
python3 "<KSP>/GameData/ExoInstruments/tools/setup_data.py" --only halpha,patches

# a star catalogue from the ESA archive. --force is only needed to REPLACE a
# GaiaStarCatalog.starcat you already have; on a fresh install you can leave it off.
python3 "<KSP>/GameData/ExoInstruments/tools/setup_data.py" --only stars --stars esa --gmax 14 --force
```

`--gmax` sets the Gaia faint limit of an ESA build. These are counts measured against the Gaia
archive, not estimates:

| `--gmax` | Stars | File |
|---|---|---|
| 12 | 3.09 M | 43 MB |
| **13** (default) | **7.37 M** | **103 MB** |
| 14 | 16.8 M | 236 MB |
| 15 | 36.9 M | 517 MB |

`--bmax` and `--image-bmax` set the depth in B of the galaxy catalogue and of the galaxy images.
Each packer prints named sanity checks as it runs (M31 must come out 3.2° across at B_T 4.4, Sgr A*
must land at Galactic (0, 0)), so a units error or a wrong file fails loudly instead of producing a
plausible sky. On top of that, `setup_data.py` refuses to install a file that does not start with
its format's magic number, so a truncated download is caught before it reaches the game.

### A star catalogue from the ESA archive

`setup_data.py --stars esa` runs this packer for you and asks for the account below at the start. By
hand:

```
python3 tools/pack_gaia_catalog.py --gmax 13 --out GaiaStarCatalog.starcat --user YOUR_ESA_USERNAME
```

**Try a cone first.** One command, under a minute, and it tells you the whole chain works before you
commit to a run measured in hours:

```
python3 tools/pack_gaia_catalog.py --gmax 13 --cone 83.822 -5.391 1.0 --out /tmp/test.starcat
```

That is a 1° cone on the Orion Nebula. It should report a few hundred stars, a handful without a
colour index, and roughly half without a reddening estimate, toward Orion the archive has
`ag_gspphot` for 57% of sources brighter than G = 13, and the packer neither invents the rest nor
drops them.

**Register a free ESA archive account first** (<https://cosmos.esa.int/web/gaia-users/register>),
which only a build from the archive needs, and pass it with `--user`. This is not optional in
practice. Anonymous access is the archive's degraded mode, and it hits a wall that retrying cannot
get past: measured on Gaia DR3, one source_id range
whose row count answers in 5 seconds fails its data fetch at 116 s on every single attempt, while
the range next to it, of almost the same size, returns in 7 s. The query planner picks a scan for
some ranges and the job is killed before it finishes.

The password is never taken on the command line, which would put it in your shell history: the tool
prompts for it without echo, or reads `GAIA_PASSWORD` if you prefer to set it yourself.

No packages to install: the ESA archive speaks plain HTTP, so this runs on the Python 3 that
already ships with macOS and most Linux distributions.

**It is still not instant.** The tool counts each range before fetching it, splits any that is too
big, retries a refused one with backoff, and caches every completed range to `<out>.cache` so a run
that dies resumes instead of starting over. Leave it going and come back to it.

Then copy the result to:

```
<KSP>/GameData/ExoInstruments/PluginData/GaiaStarCatalog.starcat
```

The `.starcat` extension matters: Kopernicus reads every `*.bin` in GameData as a scaled-space
mesh, and would try that on a 100-500 MB catalogue at every startup. That is the only star
catalogue the renderer looks for, along with any magnitude tiers cut beside it (see
[Every star Gaia has](#every-star-gaia-has)). The log line on startup tells you whether it found
one. To stop using it, delete or rename the file; any tiers left beside it then set the depth.

### Every star, from ESA's bulk release

[ExoInstruments Studio](https://github.com/batistitooo/ExoInstrumentsStudio) builds the all-sky file
from ESA's bulk release with its `tools/build_allsky_catalog.py`, which streams the 753 GB release
rather than storing it and packs every row through this mod's own `pack_gaia_catalog.py`, so the
result is this format with this photometry. The data release publishes that file. Put it where the
renderer looks, linked or copied:

```bash
ln -s /path/to/GaiaAllSky.starcat "<KSP>/GameData/ExoInstruments/PluginData/GaiaStarCatalog.starcat"
```

A download script accepts the link while the file it points to is identical to the release's:
`get_sky_data_complete.py` checks it once through the link, keeps it and downloads nothing for it,
and `get_sky_data_compact.py` asks before removing the link, never the file.

### Magnitude tiers

```bash
python3 "<KSP>/GameData/ExoInstruments/tools/tier_star_catalog.py" "<KSP>/GameData/ExoInstruments/PluginData/GaiaStarCatalog.starcat"
```

It writes the V13, V15, V17 and V19 tiers beside a main catalogue in one pass, 33 s over the all-sky
file. It needs numpy, checks every tier against the main file before keeping it, takes other cuts
with `--cuts 13,15,17` and rebuilds existing tiers with `--force`. Cut tiers from a main file only:
a tier's own tiers would be named `GaiaStarCatalog.V19.V17.starcat`, which nothing reads. A main file
of over 100 million stars installed without tiers logs a warning naming this tool. Tiers cut from
any main file other than the release's are not the release's bytes, so a download script asks before
replacing them.

### Publishing a data release

Maintainers only: `tools/publish_sky_data.py` is not in the mod zip. It needs the GitHub CLI, `gh`,
logged in with write access to the repository.

```bash
# check, hash and write the release metadata
python3 tools/publish_sky_data.py --exclude halpha,patches
# the same, plus what an upload would do
python3 tools/publish_sky_data.py --exclude halpha,patches --upload --dry-run
# create the release and upload whatever is not there yet
python3 tools/publish_sky_data.py --exclude halpha,patches --upload
```

It reads the files from the KSP install's `PluginData`, links included, and only ever reads them.
Each is checked field by field the way the mod reads it, and every tier against the deepest star
file. Each is then hashed whole and per part in one pass, and `sky-data-manifest.json`, `SHA256SUMS`
and `NOTICE-sky-data.md` (this repository's, followed by a table of the release's files) are written
to `--out`. A file over 1900 MiB goes up as numbered parts, one at a time, so the extra disk used is
one part, and an interrupted upload resumes when the same command runs again. `halpha` and `patches`
stay excluded: their licence entries are placeholders, which an upload refuses. It ends by printing
the `MANIFEST_SHA256` to pin in `tools/sky_data_release.py`, since a mod build only accepts the
release it pins. Once a mod release pins a tag, that tag's assets never change: new or corrected data
is a new `sky-data-N` tag and a mod release that pins it.

## Future Roadmap

Not yet implemented in the current build:

- **Autoguiding as a paid career upgrade** for the RC20, rather than a free toggle.
- **Further real astrograph features** surveyed but not built: plate-solving, flat-frame calibration, meridian flip, dithering.
- **A faint population without the download.** Downloading the Gaia sky data solves depth for anyone willing to spend the disk, but a player who installs nothing still gets an empty sky. Generating a statistical faint population from a Galactic star-count model (Bahcall & Soneira; Besançon; TRILEGAL) would give a plausible field at zero download, the same approach UFig uses, and the natural step before **observing galaxies**, which the same sum-of-sources architecture supports by adding Sérsic profiles as another source type.
- **Naming rights & a discovery archive.** Player-named planets on confirmation, plus an auto-generated logbook entry (light curve, date, instrument) per detection.
- **Weather in the generic instrument forecast.** EVE cloud cover is already hooked into the RC20's solar-system forecast; extending it to the exoplanet-instrument heatmap (SPECULOOS, ELT, and the other ground-based facilities) is still open.
- **Two additional KSC observatory buildings**, each a different real telescope type, planned as further additions alongside the current one.
- **Space-based telescope facilities**, modeled after concept missions like ESA's LIFE, with atmospheric/biosignature classification as a further scientific payoff.
- **Deeper catalog integration** and an **extended instrument roster** (more real-world facilities as further progression rungs).
- **Economy rebalance**; current career Funds/Science values are still placeholders pending playtesting.

## License Summary

This project uses a proprietary license. It is not a Creative Commons license: redistribution of copies (even unmodified ones) is not permitted here, only personal use of the original. Full legal terms are in [LICENSE](./LICENSE).

**Bundled assets.** The orbital telescope's model, `ExoInstruments/Parts/OrbitalObservatory/model.mu`,
is this project's own: modelled in Fusion, exported through PartTools, and covered by the terms above
like everything else. It replaced a placeholder, Tarsier Space Technology's Deep Space Telescope,
Copyright (c) 2013 tobyb121, carried under that mod's MIT licence with the licence text beside it,
and neither that model, its texture, nor its licence file is part of this mod any more. None of
Tarsier's source code was ever used.

## Acknowledgments & Scientific Inspiration

This project's detection pipelines and instrumental modeling are directly inspired by the historic 1995 discovery of 51 Pegasi b by Michel Mayor and Didier Queloz; the intellectual origin point for this entire codebase. 51 Pegasi's exact physical parameters are integrated directly into the mod's stellar catalog.

Special thanks to the following institutions at ETH Zürich whose research and vision fueled the logic of this mod:
*   **The Queloz Group**, for pioneering the radial velocity and transit precision standards modeled in this simulation.
*   **The Exoplanets and Habitability Group**, for their invaluable contributions to planetary detection and characterization.
*   More broadly, **The Center for Origin and Prevalence of Life (COPL)**, for inspiring the grander vision behind this project.

This repository is offered as an independent demonstration of scientific outreach and computational modeling.


> ### A Personal Note
>
> *"This project is my tribute to the human curiosity, that refuses to let us be lonely in the dark. My only hope is that this mod can spark a passion for astronomy, and perhaps inspire others to follow the path of scientific studies."*

