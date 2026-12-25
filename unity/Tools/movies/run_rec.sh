cd /tmp/gr; mkdir -p dl; export STEP=1
for a in "p5 05_goodbye_bolt" "p1 01_the_ambush" "p2 02_the_lullaby" "p3 03_the_alien_ship" "p4 04_run_playable" "p6 06_the_fall" "p7 07_the_spark" "p8 08_the_voice_in_the_water" "p9 09_half_a_song" "fa2 owl_before" "fb2 owl_after"; do python3 rec3.py $a 2>&1 | grep -v "  mesh"; done
