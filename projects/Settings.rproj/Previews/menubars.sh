#!/usr/bin/env bash
# Cuts Settings' pictures of the menu bar, Classic and Translucent, from two screenshots of the desktop at 1024x768,
# one with each, such as vdb's `screenshot` takes, in light over the sky, whose blue shows through the glass. VentureOS
# draws the bar over the wallpaper, which Roundhouse's --render doesn't, so these come from the running system rather
# than previews.sh.
# Usage: menubars.sh <classic.png> <translucent.png>. Needs ImageMagick; commit the pictures it writes.
set -euo pipefail

if [ $# -ne 2 ]; then
  echo "Usage: menubars.sh <classic.png> <translucent.png>" >&2
  exit 2
fi

here="$(cd "$(dirname "$0")" && pwd)"
resources="$here/../App/Resources"

# The bar's left end, with the wallpaper under it, fills a grid cell, 80 by 52.
cut() {
  if [ ! -f "$1" ]; then
    echo "menubars.sh: there's no screenshot at $1." >&2
    exit 1
  fi
  magick "$1" -crop 240x156+0+0 +repage -resize 80x52 -strip "PNG24:$resources/$2.png"
}
cut "$1" MenuBarClassic
cut "$2" MenuBarTranslucent
echo "Wrote MenuBarClassic and MenuBarTranslucent to $resources."
