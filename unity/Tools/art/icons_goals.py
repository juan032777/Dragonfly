# The 8 little pictures for the objectives, the compass and the Tractor Beam button: Resources/Realm/GoalIcons.png, 4 x 2 cells.
# Row 1: alien camp, particle accelerator, frog, race ring. Row 2: cargo ship, talking plant, Tractor Beam, bag.
import cairocffi as cairo, math, os
S = 128; sf = cairo.ImageSurface(cairo.FORMAT_ARGB32, S * 4, S * 2); c = cairo.Context(sf)
def col(h, a=1): c.set_source_rgba(*[int(h[i:i + 2], 16) / 255 for i in (1, 3, 5)], a)
def ell(x, y, rx, ry): c.save(); c.translate(x, y); c.scale(rx, ry); c.new_sub_path(); c.arc(0, 0, 1, 0, 7); c.restore()
def shape(fn, fill, line='#12202c', w=7):
    fn(); col(line); c.set_line_width(w * 2); c.set_line_join(cairo.LINE_JOIN_ROUND); c.stroke_preserve(); col(fill); c.fill()
def at(i): c.restore(); c.save(); c.translate(i % 4 * S + S / 2, i // 4 * S + S / 2)
def poly(*p):
    def f(): c.new_path(); [c.line_to(*q) for q in p]; c.close_path()
    return f
c.save()
at(0); shape(poly((-14, 8), (14, 8), (30, 50), (-30, 50)), '#7dffb0', w=4); shape(lambda: ell(0, -14, 22, 18), '#dff8ff'); shape(lambda: ell(0, -2, 48, 15), '#8fc7a4'); [(col('#ff5fae'), ell(x, 0, 5, 4), c.fill()) for x in (-26, 0, 26)]
at(1)
for a in (0, 1.047, 2.094): c.save(); c.rotate(a); ell(0, 0, 48, 18); c.restore(); col('#12202c'); c.set_line_width(15); c.stroke_preserve(); col('#b48cff'); c.set_line_width(7); c.stroke()
shape(lambda: ell(0, 0, 13, 13), '#fff2b0', w=4)
at(2); [shape(lambda s=s: ell(s * 24, -26, 14, 14), '#74d048') for s in (-1, 1)]; shape(lambda: ell(0, 6, 44, 34), '#74d048'); [(col('#ffffff'), ell(s * 24, -27, 9, 9), c.fill(), col('#12202c'), ell(s * 24, -27, 4.5, 5), c.fill()) for s in (-1, 1)]; col('#12202c'); c.set_line_width(5); c.set_line_cap(cairo.LINE_CAP_ROUND); c.arc(0, 0, 27, .5, 2.64); c.stroke()
at(3); ell(0, 0, 40, 40); col('#12202c'); c.set_line_width(26); c.stroke()
for k in range(12): c.new_path(); c.arc(0, 0, 40, k * .5236, (k + .9) * .5236); col('#ffc93a' if k % 2 else '#ffffff'); c.set_line_width(14); c.set_line_cap(cairo.LINE_CAP_BUTT); c.stroke()
at(4); shape(poly((-50, 4), (-38, -24), (26, -26), (50, -6), (42, 20), (-44, 20)), '#7fa79a'); [(col('#12202c'), ell(x, -3, 12, 12), c.fill(), col('#c79bff'), ell(x, -3, 8, 8), c.fill()) for x in (-24, 4, 30)]; col('#ffc93a'); c.rectangle(-42, 12, 84, 6); c.fill(); shape(poly((-34, 28), (-18, 28), (-20, 42), (-32, 42)), '#7dffb0', w=3); shape(poly((18, 28), (34, 28), (32, 42), (20, 42)), '#7dffb0', w=3)
at(5)
def leaf(): c.new_path(); c.move_to(0, 46); c.curve_to(-52, 26, -44, -34, 0, -50); c.curve_to(44, -34, 52, 26, 0, 46)
shape(leaf, '#8fe05a'); [(col('#12202c'), ell(x, -4, 6, 8), c.fill()) for x in (-15, 15)]; col('#12202c'); c.set_line_width(5); c.arc(0, 8, 13, .3, 2.84); c.stroke()
at(6); shape(poly((-46, -14), (-10, -14), (-2, -4), (-2, 6), (-10, 16), (-46, 16)), '#3f9a5a'); shape(poly((2, -8), (46, -34), (46, 36), (2, 10)), '#7fe9ff', w=4); shape(lambda: ell(30, 1, 12, 12), '#fff2b0', w=4)
at(7); shape(lambda: ell(0, 10, 38, 36), '#b9793f'); shape(poly((-26, -18), (26, -18), (18, -36), (-18, -36)), '#8a5630'); col('#ffc93a'); c.rectangle(-9, 0, 18, 22); c.fill()
c.restore(); sf.write_to_png(os.path.join(os.path.dirname(os.path.abspath(__file__)), '../../Assets/FlexNyx/Resources/Realm/GoalIcons.png'))
