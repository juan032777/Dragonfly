cd /tmp/gr/out/$1; ls *.mp4 | grep -v tmp | sort | sed "s/^/file '/;s/$/'/" > l.txt; ffmpeg -y -v error -f concat -safe 0 -i l.txt -i /tmp/gr/st/$1.wav -map 0:v -map 1:a -c:v copy -c:a aac -b:a 192k -movflags +faststart /tmp/gr/fin2/$2.mp4
ffprobe -v error -count_packets -select_streams v -show_entries stream=nb_read_packets,duration -of csv /tmp/gr/fin2/$2.mp4
ffmpeg -y -v error -i /tmp/gr/fin2/$2.mp4 -vf "fps=${3:-1},scale=258:-1,tile=9x4" -frames:v 1 /tmp/gr/st/sheet_$1.jpg
