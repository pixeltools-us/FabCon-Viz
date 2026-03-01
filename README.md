# FabCon Viz — Fabrication Connector Visualizer for Revit

Instantly see which connector is C1, C2, C3, or C4 on any Fabrication Part in Revit.

## The Problem

When working with Fabrication Parts in Revit, there's no built-in way to tell which connector is C1 vs C2. You're left with trial-and-error — [a documented pain point](https://www.darrenjyoung.com/2021/11/04/autodesk-fabrication-determining-c1-c2-connectors-in-revit/) since Revit replaced CADmep's hover feature with nothing.

## The Solution

Select your Fabrication Parts, click one button, and see color-coded labels at each connector position:

- **C1** — Red
- **C2** — Blue
- **C3** — Green
- **C4** — Orange

Labels persist until you clear them or run the command again.

## Requirements

- Revit 2024, 2025, or 2026
- Fabrication Parts in your model

## Installation

Download from the [Autodesk App Store](#) or build from source.

### Build from Source

```bash
dotnet build FabConViz/FabConViz.csproj -c "Debug.R26" -p:Platform=x64
```

## Usage

1. Select one or more Fabrication Parts (or select nothing — the tool will prompt you)
2. Click **FabCon Viz** in the PixelTools ribbon tab
3. See C1/C2/C3/C4 labels appear at each connector position
4. Click **Clear Labels** when done

## License

GPL v3 — see [LICENSE](LICENSE) for details.

## Contributing

Issues and pull requests welcome. See [CONTRIBUTING.md](CONTRIBUTING.md) for guidelines.

---

**FabCon Viz** is part of the [Pixeltools](https://pixeltools.us) suite of free Revit tools for MEP fabrication.
