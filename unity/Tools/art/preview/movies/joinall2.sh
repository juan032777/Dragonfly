# level each film, then join all nine
cd /tmp/gr; mkdir -p fin3; L="01_the_ambush 02_the_lullaby 03_the_alien_ship 04_run_playable 05_goodbye_bolt 06_the_fall 07_the_spark 08_the_voice_in_the_water 09_half_a_song"
for f in $L owl_before owl_after; do case $f in 04*|05*|owl*) T=-14.5;; 03*|06*) T=-15;; *) T=-16;; esac
I=$(ffmpeg -i fin2/$f.mp4 -af ebur128 -f null - 2>&1 | grep "I:" | tail -1 | awk '{print $2}'); G=$(python3 -c "print(round(max(-9,min(9,$T-($I))),2))")
ffmpeg -y -v error -i fin2/$f.mp4 -c:v copy -af "volume=${G}dB,alimiter=limit=0.88:level=0" -c:a aac -b:a 192k -movflags +faststart fin3/$f.mp4; J=$(ffmpeg -i fin3/$f.mp4 -af ebur128=peak=true -f null - 2>&1 | grep -E "I:|Peak:" | tail -2 | awk '{print $2}' | tr '\n' ' '); echo $f was $I gain $G now $J; done
I=""; F=""; n=0; for f in $L; do I="$I -i fin3/$f.mp4"; F="$F[$n:v]setsar=1,fps=24,format=yuv420p[v$n];[$n:a]aresample=44100,aformat=channel_layouts=stereo[a$n];"; G2="$G2[v$n][a$n]"; n=$((n+1)); done
ffmpeg -y -v error $I -filter_complex "$F${G2}concat=n=9:v=1:a=1[v][a]" -map "[v]" -map "[a]" -c:v libx264 -preset medium -crf 24 -c:a aac -b:a 160k -movflags +faststart fin3/the_whole_opening.mp4
ls -la fin3; ffprobe -v error -show_entries format=duration -of csv fin3/the_whole_opening.mp4
