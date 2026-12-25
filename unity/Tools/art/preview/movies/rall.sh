cd /tmp/gr; for f in p1 p2 p3 p4 p5 p6 p7 p8 p9 fa2 fb2; do while [ ! -f ok_$f ]; do sleep 5; done; python3 $f.py go || echo FAIL $f; done; echo ALLDONE
