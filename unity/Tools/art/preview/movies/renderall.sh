cd /tmp/gr; for f in f1 f2 f3 f6 f8 f9 f10 fa fb; do python3 $f.py go || echo "FAIL $f"; done; echo DONE
