#!/usr/bin/env bash
# build-dotnet.sh — Build the RaTeX .NET NuGet package
#
# Prerequisites:
#   cargo + cross (cargo install cross) for Linux/Windows cross-compilation
#   Rust targets for macOS (aarch64-apple-darwin, x86_64-apple-darwin) when on macOS
#   .NET SDK 9.0+
#
# Cross-compilation strategy (mirrors other platform build scripts):
#   - Linux + Windows targets: compiled via `cross` (Docker), runs on any Linux/macOS host
#   - macOS targets: require a macOS host (Apple's linker)
#
# Output: platforms/dotnet/artifacts/RaTeX.*.nupkg

set -euo pipefail

REPO_ROOT="$(cd "$(dirname "$0")/../.." && pwd)"
DOTNET_DIR="$REPO_ROOT/platforms/dotnet"
RUNTIMES_DIR="$DOTNET_DIR/runtimes"
ARTIFACTS_DIR="$DOTNET_DIR/artifacts"

# ---------------------------------------------------------------------------
# 1. Cross-compile ratex-ffi for all target RIDs
# ---------------------------------------------------------------------------

echo "==> Building ratex-ffi native libraries..."

declare -A TARGETS=(
    ["x86_64-unknown-linux-gnu"]="linux-x64:libratex_ffi.so"
    ["aarch64-unknown-linux-gnu"]="linux-arm64:libratex_ffi.so"
    ["x86_64-pc-windows-gnu"]="win-x64:ratex_ffi.dll"
    ["aarch64-pc-windows-gnullvm"]="win-arm64:ratex_ffi.dll"
)

# macOS targets only when running on macOS (require Apple linker)
if [[ "$(uname)" == "Darwin" ]]; then
    TARGETS["x86_64-apple-darwin"]="osx-x64:libratex_ffi.dylib"
    TARGETS["aarch64-apple-darwin"]="osx-arm64:libratex_ffi.dylib"
fi

for rust_target in "${!TARGETS[@]}"; do
    IFS=: read -r rid lib_name <<< "${TARGETS[$rust_target]}"
    echo "  -> $rust_target ($rid)"

    # Use `cross` for Linux/Windows targets; plain cargo for native macOS targets
    if [[ "$rust_target" == *"apple"* ]]; then
        cargo build -p ratex-ffi --release \
            --manifest-path "$REPO_ROOT/Cargo.toml" \
            --target "$rust_target"
    else
        cross build -p ratex-ffi --release \
            --manifest-path "$REPO_ROOT/Cargo.toml" \
            --target "$rust_target"
    fi

    dest="$RUNTIMES_DIR/$rid/native"
    mkdir -p "$dest"
    cp "$REPO_ROOT/target/$rust_target/release/$lib_name" "$dest/"
done

echo "==> Native libraries assembled in $RUNTIMES_DIR"

# ---------------------------------------------------------------------------
# 2. Build and pack the managed wrapper
# ---------------------------------------------------------------------------

echo "==> Building managed wrapper..."
dotnet build "$DOTNET_DIR/src/RaTeX" -c Release

echo "==> Running tests..."
dotnet test "$DOTNET_DIR/src/RaTeX.Tests" -c Release

echo "==> Packing NuGet package..."
mkdir -p "$ARTIFACTS_DIR"
dotnet pack "$DOTNET_DIR/src/RaTeX" -c Release -o "$ARTIFACTS_DIR"

echo "==> Done. Package written to $ARTIFACTS_DIR"
ls "$ARTIFACTS_DIR"/*.nupkg
