import sys; from PIL import Image, ImageFilter, ImageDraw, ImageFont
b=Image.open(sys.argv[1]).convert('RGB'); W,H=b.size; L=Image.open('/home/claude/dragonfly/unity/Tools/art/opening/title_letters.png').convert('RGBA'); wide=W>H
w=int(W*(.92 if not wide else .46)); l=L.resize((w,int(L.height*w/L.width)),Image.LANCZOS); x=(W-w)//2 if not wide else int(W*.045); y=int(H*(.405 if not wide else .17))
sh=Image.new('RGBA',b.size,(0,0,0,0)); a=l.getchannel('A').filter(ImageFilter.GaussianBlur(W*.006)); sh.paste((24,12,50,150),(x,y+int(W*.012)),a); b=Image.alpha_composite(b.convert('RGBA'),sh); b.alpha_composite(l,(x,y)); d=ImageDraw.Draw(b); f=ImageFont.truetype('/tmp/pm/Cinzel.ttf',int((W if not wide else H*.62)*.062)); tx=W/2 if not wide else x+w/2; ty=H*(.915 if not wide else .86)
d.text((tx,ty),'TAP TO START',font=f,fill='#fff4d6',anchor='mm',stroke_width=max(2,W//300),stroke_fill='#3a1c48'); b.convert('RGB').save(sys.argv[2],quality=93)
