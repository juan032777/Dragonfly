#!/bin/sh
# Rebuilds the Earth realm's land, layout and ground picture. Run after changing land.py, layout.py, life.py or paint.py.
cd "$(dirname "$0")" && python3 land.py && python3 layout.py && python3 life.py && python3 night.py && python3 paint.py
# Models: python3 ../art/props_realm.py ../../Assets/FlexNyx/Art/Environments/Realm ../../Assets/FlexNyx/Resources/Realm  then, always after it: python3 ../art/props_ship.py with the same two folders (the ships, and their colours at the end of the palette)
