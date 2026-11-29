#!/usr/bin/env python3
"""Regenerates the game's own UI icon assets in data/ui-icons/ (no original assets involved).

  tools/gen-ui-icons.py            # write data/ui-icons/ (relative to the repo root)

No icons at the moment: the building panel's icons come from the GUI atlas via data/ui.json.
"""

import struct
import sys
import zlib
from pathlib import Path


def chunk(tag, data):
    return struct.pack(">I", len(data)) + tag + data + struct.pack(">I", zlib.crc32(tag + data))


def write_png(path, size, pixel):
    raw = b"".join(
        b"\x00" + bytes(component for x in range(size) for component in pixel(x, y))
        for y in range(size)
    )
    png = (
        b"\x89PNG\r\n\x1a\n"
        + chunk(b"IHDR", struct.pack(">IIBBBBB", size, size, 8, 6, 0, 0, 0))
        + chunk(b"IDAT", zlib.compress(raw, 9))
        + chunk(b"IEND", b"")
    )
    Path(path).write_bytes(png)
    print(f"{path}: {size}x{size}, {len(png)} bytes")


def main():
    root = Path(__file__).resolve().parent.parent
    icons = root / "data" / "ui-icons"
    icons.mkdir(parents=True, exist_ok=True)
    return 0


if __name__ == "__main__":
    sys.exit(main())
