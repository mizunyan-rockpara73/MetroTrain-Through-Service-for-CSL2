# Metro Train Through Service (MTTS2) for Cities: Skylines II

A Cities: Skylines II mod that enables through service (direct interoperability) between **Train** and **Subway** networks—preserving separate line icons, depots, and vehicle pools while allowing shared tracks, junctions, and station platforms.

## Features
- **Track & Junction Compatibility**: Unifies `Train` and `Subway` track layers (`TrackData`, `TrackLaneData`, `NetData`, and `NetGeometryData`) to allow merging, branching, and ground/elevated crossings.
- **Shared Station Platforms**: Expands `RouteConnectionData` and uses a lightweight Harmony patch on `RouteToolSystem.OnUpdate` so both Train and Subway line tools recognize each other's existing station platforms.
- **Zero-UI Design**: No extra settings menu or complex configuration required—works out of the box once enabled.

## Requirements
- Cities: Skylines II
- `Lib.Harmony` (bundled automatically as `0Harmony.dll` during build)

## Installation
- Subscribe/download from **Paradox Mods**, or
- Place the built `MTTS2.dll` and `0Harmony.dll` into your Cities: Skylines II `Mods/MTTS2` folder.

## Build from Source
1. Open the solution in Visual Studio.
2. Restore NuGet packages (`Lib.Harmony` 2.2.2).
3. Ensure the game assembly paths in `MTTS2.csproj` match your local Cities: Skylines II installation.
4. Build the solution (`Release` or `Debug`).

## License
MIT License (see [LICENSE](LICENSE) if added)

---

# Metro Train Through Service (MTTS2)（日本語）

**Cities: Skylines II** で **鉄道（Train）と地下鉄（Subway）の相互直通運転** を可能にする Mod です。
路線アイコン・車庫・車両プールはそれぞれ独立したまま、線路の接続・分岐・駅ホームの共用を行えます。

## 主な機能
- **軌道・分岐の互換化**: `TrackData` / `TrackLaneData` / `NetData` / `NetGeometryData` のレイヤーを統合し、地上・高架問わず異種軌道間のマージや分岐に対応。
- **既存ホームの相互認識**: `RouteConnectionData` の拡張と `RouteToolSystem.OnUpdate` への軽量な Harmony パッチにより、Train 路線ツール・Subway 路線ツールの両方でお互いの既存駅ホームを利用可能。
- **設定画面なしのシンプル設計**: オプション UI を排除し、導入するだけでそのまま動作します。

## 導入方法
- **Paradox Mods** から導入するか、ビルド後の `MTTS2.dll` と `0Harmony.dll` を Cities: Skylines II の `Mods/MTTS2` フォルダに配置してください。

## ソースからビルドする方法
1. Visual Studio でソリューションを開く。
2. NuGet パッケージ（`Lib.Harmony` 2.2.2）を復元する。
3. `MTTS2.csproj` 内のゲーム DLL 参照パスを自分の環境に合わせて確認する。
4. ソリューションをビルドする。
