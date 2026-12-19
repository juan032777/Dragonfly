# Character art source (Blender, built in code)

Flex and Nyx are modeled with Blender's Python module (`pip install bpy`, Blender 5.3).
Chosen direction: **Design C** (beetle-plate armor Flex, long curled-tail Nyx with gold wings).

| File | What it is |
| --- | --- |
| kit.py | Shapes, materials, lights, camera, render helpers |
| sculpt.py | Fused metaball bodies, armor plates cut from the body surface with gold trim, aimed blades |
| designA.py | Shared palette; design A (not chosen) |
| designBC.py | Designs B and C, including Nyx C |
| designC2.py | Flex, current version (v4): faceplate with orange edge outline, orange-outlined chest plates, beetle horn, swept antennae, layered shoulders, arm cannon + hose + hip tank, boots, armored fist, glow lines |
| designNyxC2.py | Nyx, current version (v2): one sculpted body, armored back and tail plates with gold/orange trim, faceted glowing eyes, segmented legs with gold joints, glowing tail tip, spread veined wings, saddle with straps and stirrups |
| scene.py | Render a full scene: `python3 scene.py C3 out.png 1200 64` (C3 = Flex v4 + Nyx v2) |
| viewsC2.py | Flex views: `python3 viewsC2.py front|head|back` |
| concepts/ | Rendered design sheets |

Next: rig both characters, animate (Nyx wing flap and hover, Flex idle, run, jump, fire), export to
Unity (FBX/glTF) and replace the placeholder shapes in the test levels.
