#!/usr/bin/env bash
# Rebuilds raylib.a. Only needed when changing the raylib version (keep it in step with
# Raylib-cs) or when a new .NET major version ships a newer Emscripten.
#
# raylib is compiled with the Emscripten bundled in .NET's wasm-tools workload because the
# official raylib web zip comes from a newer compiler that .NET's linker can't process.
# 3D models and unused file formats are left out to keep the download small.
#
# Usage: ./build-raylib.sh [path to an existing raylib checkout]
set -euo pipefail

RAYLIB_VERSION=6.0
here=$(cd "$(dirname "$0")" && pwd)
packs="$(dirname "$(dotnet --list-sdks | tail -1 | sed 's/.*\[\(.*\)\]/\1/')")/packs"
newest() { ls -d "$packs"/Microsoft.NET.Runtime.Emscripten.*."$1".*/*/tools | sort -V | tail -1; }

sdk=$(newest Sdk)
export DOTNET_EMSCRIPTEN_LLVM_ROOT="$sdk/bin"
export DOTNET_EMSCRIPTEN_BINARYEN_ROOT="$sdk"
export DOTNET_EMSCRIPTEN_NODE_JS="$(newest Node)/bin/node"
export EM_CACHE="$(newest Cache)/emscripten/cache"
export EM_FROZEN_CACHE=1

tmp=$(mktemp -d)
trap 'rm -rf "$tmp"' EXIT
if [ $# -gt 0 ]; then
  src="$1/src"
else
  git clone -q --depth 1 --filter=blob:none --sparse -b "$RAYLIB_VERSION" \
    https://github.com/raysan5/raylib "$tmp/raylib" 2>/dev/null
  git -C "$tmp/raylib" sparse-checkout set src
  src="$tmp/raylib/src"
fi

flags=(-Os -DNDEBUG -DPLATFORM_WEB -DGRAPHICS_API_OPENGL_ES2 -w)
for off in MODULE_RMODELS CAMERA_SYSTEM GESTURES_SYSTEM SCREEN_CAPTURE COMPRESSION_API \
           AUTOMATION_EVENTS CLIPBOARD_IMAGE IMAGE_EXPORT IMAGE_GENERATION \
           FILEFORMAT_BMP FILEFORMAT_GIF FILEFORMAT_QOI FILEFORMAT_DDS FILEFORMAT_TTF FILEFORMAT_FNT \
           FILEFORMAT_MP3 FILEFORMAT_QOA FILEFORMAT_XM FILEFORMAT_MOD; do
  flags+=("-DSUPPORT_$off=0")
done

for m in rcore rshapes rtextures rtext raudio; do
  "$sdk/emscripten/emcc" "${flags[@]}" -c "$src/$m.c" -o "$tmp/$m.o" &
  pids+=($!)
done
for p in "${pids[@]}"; do wait "$p"; done

rm -f "$here/raylib.a"
"$sdk/bin/llvm-ar" rcs "$here/raylib.a" "$tmp"/*.o
ls -l "$here/raylib.a"
