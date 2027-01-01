import sys
src=open('/tmp/l5/end6.py').read(); i=src.index("\nif w==") if "\nif w==" in src else src.index("\nif w in")
exec(src[:i])
BG=os.environ['BGC']
kp('Nyx',os.environ.get('CL','Hover'),int(os.environ.get('FR','8')),T((0,0,1.2))@RZ(float(os.environ.get('A','55')))@K(2.0),0,.016)
shoot((0,14,2.6),(0,0,1.5),38,BG,2)
