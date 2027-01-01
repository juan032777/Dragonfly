import singer as S, numpy as np, sys, subprocess; from kokoro_onnx import Kokoro; from test_h import hear
sys.path.insert(0,'/home/claude/dragonfly/unity/Tools/audio/narrator'); import siren_voice as V
k=Kokoro('kokoro-v1.0.onnx','voices-v1.0.bin'); L=["You want to know how it started?","All right. Come closer.","There were five hearts.","One for everything that grows.","One for fire.","One for the tide, one for the wind, and one for the stars.","Take them away, and the world forgets how to live.","So somebody had to keep them safe. That was him.","He carried them right over his heart."]
AT=[1.0,4.0,6.7,8.7,10.9,12.5,16.0,20.4,23.6]
for n,v,sp in (('A',{'bf_emma':.6,'af_nicole':.4},.84),('B',{'af_kore':.5,'af_nicole':.5},.84),('C',{'bf_isabella':.7,'af_nicole':.3},.82)):
    st=sum(k.get_voice_style(a)*w for a,w in v.items()); O=np.zeros(int(30*24000))
    for l,t in zip(L,AT): x,_=k.create(l,voice=st,speed=sp,lang='en-gb' if 'bf' in list(v)[0] else 'en-us'); i=int(t*24000); O[i:i+len(x)]+=x[:len(O)-i]; print(round(len(x)/24000,1),end=' ')
    print(n,V.info(S.np.asarray(__import__('scipy.signal',fromlist=['x']).resample_poly(O,147,80))),hear(O)[:300]); np.save(f'n_{n}.npy',O)
