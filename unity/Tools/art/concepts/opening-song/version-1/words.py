# "Stay Wild", the opening song of Flex & Nyx. Words, tune and music made for 4E Labs, Jan 1, 2027 (P: about being wild, mid to up tempo, warm, something people miss 10 years from now)
# one sound group = before:vowel:after:note:beats ; + = same word goes on ; r:beats = breath
BPM = 104
VERSE = """d:u:_:66:.5 j:u:_:66:.5 ɹ:ɪ:_:64:.5 +m:ɛ:m:66:1 +b:ɚ:_:64:.5 w:ɛ:n:62:.5 ð:ə:_:62:.5 w:ɜ:ɹld:64:1 w:ʌ:z:64:.5 w:I:d:69:1.5 r:1
_:æ:nd:66:.5 _:ɛ:v:66:.5 +ɹ:i:_:64:.5 l:ɪ:_:66:1 +t:ə:l:64:.5 ɹ:O:d:62:1 w:ʌ:z:62:.5 _:W:ɹz:67:1 t:u:_:66:.5 f:I:nd:67:1.5 r:.5
j:u:_:66:.5 t:ʊ:k:66:.5 m:I:_:64:.5 h:æ:nd:69:1 _:æ:nd:66:.5 w:i:_:64:1 b:ɪ:_:64:.5 +ɡ:æ:n:69:1 t:u:_:66:.5 ɹ:ʌ:n:64:1.5 r:.5
ɹ:I:t:66:1 _:ɪ:n:64:.5 +t:u:_:62:.5 ð:ə:_:62:.5 m:ɔ:ɹn:66:1 +_:ɪ:ŋ:64:.5 s:ʌ:n:62:3 r:.5"""
PRE = """_:æ:nd:62:.5 _:ɪ:f:64:.5 _:I:_:64:.5 _:ɛ:v:67:1 +_:ɚ:_:66:.5 l:u:z:67:1 m:I:_:66:.5 w:A:_:69:2.5 r:.5
_:I:_:66:.5 w:ɪ:l:67:.5 h:ɪ:ɹ:71:1 j:u:_:69:.5 k:ɔ:l:71:1 m:I:_:69:.5 n:A:m:73:3 r:1"""
CH1 = """st:A:_:69:1 w:I:ld:74:2 st:A:_:73:.5 w:I:ld:74:1.5 w:ɪ:θ:73:.5 m:i:_:69:2 r:.5
w:i:_:69:.5 d:O:nt:69:.5 h:æ:v:73:1 t:u:_:71:.5 b:i:_:69:1 _:ɛ:n:69:.5 +_:i:_:71:.5 +θ:ɪ:ŋ:71:.5 b:ʌ:t:69:.5 fɹ:i:_:66:2.5 r:.5
w:ɛ:n:66:.5 ð:ə:_:67:.5 n:I:t:71:1 k:ʌ:mz:69:.5 d:W:n:71:1 _:æ:nd:69:.5 ð:ə:_:69:.5 st:ɑ:ɹz:73:1 _:ɔ:l:71:.5 h:I:d:73:1.5 r:.5
_:I:l:69:.5 b:i:_:74:1 ð:ə:_:73:.5 l:I:t:74:1 _:ɑ:n:71:.5 j:ʊ:ɹ:69:1 s:I:d:69:2.5 r:.5"""
CH2 = """st:A:_:69:1 w:I:ld:74:2 st:A:_:73:.5 w:I:ld:74:1.5 d:O:nt:73:.5 l:ɛ:t:74:.5 ɡ:O:_:76:2 r:.5
w:ɛ:n:69:.5 w:ɪ:ɹ:69:.5 _:O:ld:73:1 +_:ɚ:_:71:.5 _:æ:nd:69:.5 w:ɪ:ɹ:71:.5 m:I:lz:73:1 _:ə:_:71:.5 +p:ɑ:ɹt:74:2.5 r:.5
ð:ɛ:ɹz:71:.5 _:ə:_:69:.5 w:I:ld:71:1.5 w:I:ld:74:2 pl:A:s:73:1.5 _:ɪ:n:71:.5 m:I:_:71:2 h:ɑ:ɹt:74:5"""
END = "st:A:_:69:1 w:I:ld:74:5"
# (part, first beat). The little words before the bar line begin earlier
SONG = [('V', VERSE, 16), ('P', PRE, 47.5), ('C', CH1, 63), ('C', CH2, 95), ('F', CH2, 143), ('E', END, 179)]
CHORDS = ('D A/C# Bm G  D A/C# Bm G  D A/C# Bm G  Em F#m G A  G A F#m Bm G A D D  G A F#m Bm Em A D D  Bm A G A  G A F#m Bm Em A D D  G A D D').split()
def breaths(s, start):
    out, cur, t, t0 = [], [], start, start
    for w in s.split():
        if w.startswith('r:'):
            if cur: out.append((t0, cur)); cur = []
            t += float(w[2:]); t0 = t; continue
        b, v, a, m, n = [q.replace('_', '') for q in w.lstrip('+').split(':')]
        if not cur: t0 = t
        cur.append((b, v, a, int(m), float(n), not w.startswith('+'))); t += float(n)
    if cur: out.append((t0, cur))
    return out, t
if __name__ == '__main__':
    print(len(CHORDS), 'bars', len(CHORDS) * 240 / BPM, 's')
    for n, s, t in SONG: b, e = breaths(s, t); print(n, t, '->', e, [x[0] for x in b])
