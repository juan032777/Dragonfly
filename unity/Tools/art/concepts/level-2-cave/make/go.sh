cd /tmp/gr/map; python3 cave3d.py 1,3,5,7,9,11,13,15,17,19,21,23,25,26 $1 $2 > a.log 2>&1 & python3 /tmp/gr/map/cave3d.py 2,4,6,8,10,12,14,16,18,20,22,24 $1 $2 > /tmp/gr/map/b.log 2>&1 & wait
