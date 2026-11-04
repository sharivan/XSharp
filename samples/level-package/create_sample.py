"""Create a ROM-free level package. Run with Python 3 and an optional output path."""
import json
import pathlib
import sys
import zipfile


def matrix(rows, cols, value):
    return [[value(row, col) for col in range(cols)] for row in range(rows)]


def create_package(path):
    def tile(tile_id, color):
        return {"id": tile_id, "data": matrix(8, 8, lambda row, col: color)}

    def cell(tile_id):
        return {"tile": tile_id, "palette": 0, "flipped": False, "mirrored": False, "upLayer": False}

    entries = {
        "level.json": {"version": 1, "spawn": {"x": 64, "y": 160}, "camera": {"x": 0, "y": 32}},
        "palettes/sample.json": {"name": "sample", "colors": ["#00000000", "#FF40A040"] + ["#FF000000"] * 14},
        "tilesets/sample.json": {"name": "sample", "palette": "sample", "tiles": [tile(0, 0), tile(1, 1)]},
        "tilemaps/sample.json": {"name": "sample", "tileset": "sample", "maps": [
            {"id": 0, "collision": 0, "cells": matrix(2, 2, lambda row, col: cell(0))},
            {"id": 1, "collision": 59, "cells": matrix(2, 2, lambda row, col: cell(1))}]},
        "blocks/blocks.json": [
            {"id": 0, "tilemap": "sample", "maps": matrix(2, 2, lambda row, col: 0)},
            {"id": 1, "tilemap": "sample", "maps": matrix(2, 2, lambda row, col: 1)}],
        "scenes/scenes.json": [{"id": 0, "name": "sample", "blocks": matrix(8, 8, lambda row, col: 1 if row >= 6 else 0)}],
        "layouts/layouts.json": [{"name": "ForegroundLayout", "width": 1, "height": 1, "scenes": [[0]]}],
        "checkpoints/checkpoints.json": [
            {"id": index, "boundingBox": {"origin": {"x": 0, "y": 0}, "mins": {"x": 0, "y": 0}, "maxs": {"x": 256, "y": 256}},
             "spawn": {"x": x, "y": 160}, "camera": {"x": 0, "y": 32}}
            for index, x in enumerate((64, 128))],
        "entities/entities.json": [],
    }
    with zipfile.ZipFile(path, "w", zipfile.ZIP_DEFLATED) as archive:
        for name, data in entries.items():
            archive.writestr(name, json.dumps(data))


if __name__ == "__main__":
    destination = pathlib.Path(sys.argv[1] if len(sys.argv) > 1 else "sample.xsharp.zip")
    create_package(destination)
    print(destination.resolve())
