"""Police pixel « moyenne » de Pilou : la même voix que la police « texte » (police.py), un cran plus grande.

Hauteur d'x de 7 rangées, capitales de 10, jambages de 3 : à un pixel d'écran par pixel de police, 7 px de hauteur
d'x, entre la « texte » à 1 px (5) et à 2 px (10). Dessinée à la main, glyphe par glyphe, 100 % originale ; les
accents sont composés (lettre nue + signe), les signes de Pilou (♥ ✓ → ☁…) repris de la police « texte » posés sur
la ligne de base. Même mise en page que la « texte » (police.mettre_en_page) : seuls les dessins et les chasses changent.

    rangée  0-1   accents des capitales      2  vide
            3-12  capitales, chiffres, hampes (b d f h k l)
            3-4   accents des minuscules     5  vide
            6-12  œil des minuscules (7 rangées) ── ligne de base sous la rangée 12
            13-15 jambages (g j p q y), virgule, cédille
"""
import unicodedata

import police as T

HAUTEUR = 16
BASE = 13
LIGNE = 16
CAP, XH = 3, 6
DECALAGE = BASE - T.BASE   # les signes repris de la « texte » descendent d'autant pour garder la ligne de base

G = {}
VIDES = {}


def g(c, haut, motif):
    rangs = motif.split()
    larg = len(rangs[0])
    assert all(len(r) == larg for r in rangs), c
    assert haut + len(rangs) <= HAUTEUR, c
    G[c] = (haut, rangs)


def vide(c, largeur):
    G[c] = (0, ["." * largeur]) if largeur else (0, [])
    VIDES[c] = largeur


# ---- Capitales : 6 de large (I 3, L 5, M T V W Y 7, Œ Æ 9), dix rangées, coins adoucis comme la « texte ».
g("A", CAP, "..##.. .#..#. #....# #....# #....# ###### #....# #....# #....# #....#")
g("B", CAP, "#####. #....# #....# #....# #####. #....# #....# #....# #....# #####.")
g("C", CAP, ".####. #....# #..... #..... #..... #..... #..... #..... #....# .####.")
g("D", CAP, "####.. #...#. #....# #....# #....# #....# #....# #....# #...#. ####..")
g("E", CAP, "###### #..... #..... #..... #####. #..... #..... #..... #..... ######")
g("F", CAP, "###### #..... #..... #..... #####. #..... #..... #..... #..... #.....")
g("G", CAP, ".####. #....# #..... #..... #..... #..### #....# #....# #....# .#####")
g("H", CAP, "#....# #....# #....# #....# ###### #....# #....# #....# #....# #....#")
g("I", CAP, "### .#. .#. .#. .#. .#. .#. .#. .#. ###")
g("J", CAP, "...### ....#. ....#. ....#. ....#. ....#. ....#. #...#. #...#. .###..")
g("K", CAP, "#....# #...#. #..#.. #.#... ##.... ##.... #.#... #..#.. #...#. #....#")
g("L", CAP, "#.... #.... #.... #.... #.... #.... #.... #.... #.... #####")
g("M", CAP, "#.....# ##...## #.#.#.# #..#..# #..#..# #.....# #.....# #.....# #.....# #.....#")
g("N", CAP, "#....# ##...# ##...# #.#..# #.#..# #..#.# #..#.# #...## #...## #....#")
g("O", CAP, ".####. #....# #....# #....# #....# #....# #....# #....# #....# .####.")
g("P", CAP, "#####. #....# #....# #....# #####. #..... #..... #..... #..... #.....")
g("Q", CAP, ".####. #....# #....# #....# #....# #....# #....# #..#.# #...#. .###.#")
g("R", CAP, "#####. #....# #....# #....# #####. #.#... #..#.. #...#. #....# #....#")
g("S", CAP, ".####. #....# #..... #..... .####. .....# .....# .....# #....# .####.")
g("T", CAP, "####### ...#... ...#... ...#... ...#... ...#... ...#... ...#... ...#... ...#...")
g("U", CAP, "#....# #....# #....# #....# #....# #....# #....# #....# #....# .####.")
g("V", CAP, "#.....# #.....# #.....# #.....# .#...#. .#...#. .#...#. ..#.#.. ..#.#.. ...#...")
g("W", CAP, "#.....# #.....# #.....# #.....# #..#..# #..#..# #..#..# #.#.#.# ##...## #.....#")
g("X", CAP, "#....# #....# .#..#. .#..#. ..##.. ..##.. .#..#. .#..#. #....# #....#")
g("Y", CAP, "#.....# #.....# .#...#. .#...#. ..#.#.. ...#... ...#... ...#... ...#... ...#...")
g("Z", CAP, "###### .....# ....#. ....#. ...#.. ..#... .#.... .#.... #..... ######")
g("Œ", CAP, ".######## #...#.... #...#.... #...#.... #...####. #...#.... #...#.... #...#.... #...#.... .########")
g("Æ", CAP, "...###### ..#.#.... .#..#.... #...#.... #...####. #####.... #...#.... #...#.... #...#.... #...#####")

# ---- Minuscules : œil de 7, 5 de large (m w 7, i 1, j l 2, f r t 4).
g("a", XH, ".###. ....# ....# .#### #...# #...# .####")
g("b", CAP, "#.... #.... #.... ####. #...# #...# #...# #...# #...# ####.")
g("c", XH, ".#### #.... #.... #.... #.... #.... .####")
g("d", CAP, "....# ....# ....# .#### #...# #...# #...# #...# #...# .####")
g("e", XH, ".###. #...# #...# ##### #.... #.... .####")
g("f", CAP, "..## .#.. .#.. ###. .#.. .#.. .#.. .#.. .#.. .#..")
g("g", XH, ".#### #...# #...# #...# #...# #...# .#### ....# ....# ####.")
g("h", CAP, "#.... #.... #.... ####. #...# #...# #...# #...# #...# #...#")
g("i", CAP + 1, "# . # # # # # # #")
g("ı", XH, "# # # # # # #")
g("j", CAP + 1, ".# .. .# .# .# .# .# .# .# .# .# #.")
g("ȷ", XH, ".# .# .# .# .# .# .# .# .# #.")
g("k", CAP, "#.... #.... #.... #...# #..#. #.#.. ##... #.#.. #..#. #...#")
g("l", CAP, "#. #. #. #. #. #. #. #. #. .#")
g("m", XH, "######. #..#..# #..#..# #..#..# #..#..# #..#..# #..#..#")
g("n", XH, "####. #...# #...# #...# #...# #...# #...#")
g("o", XH, ".###. #...# #...# #...# #...# #...# .###.")
g("p", XH, "####. #...# #...# #...# #...# #...# ####. #.... #.... #....")
g("q", XH, ".#### #...# #...# #...# #...# #...# .#### ....# ....# ....#")
g("r", XH, "#.## ##.. #... #... #... #... #...")
g("s", XH, ".#### #.... #.... .###. ....# ....# ####.")
g("t", CAP + 1, ".#.. .#.. ###. .#.. .#.. .#.. .#.. .#.. ..##")
g("u", XH, "#...# #...# #...# #...# #...# #...# .####")
g("v", XH, "#...# #...# #...# .#.#. .#.#. .#.#. ..#..")
g("w", XH, "#.....# #.....# #..#..# #..#..# #..#..# #.#.#.# .#...#.")
g("x", XH, "#...# #...# .#.#. ..#.. .#.#. #...# #...#")
g("y", XH, "#...# #...# #...# #...# #...# #...# .#### ....# ....# ####.")
g("z", XH, "##### ....# ...#. ..#.. .#... #.... #####")
g("œ", XH, ".###.###. #...#...# #...#...# #...##### #...#.... #...#.... .###.####")
g("æ", XH, ".###.###. ....#...# ....#...# .######## #...#.... #...#.... .###.####")
g("ß", CAP, ".###. #...# #...# #...# #..#. #.#.. #..#. #...# #...# #.##.")

# ---- Chiffres : 6 de large (le 1 : 4), dix rangées.
g("0", CAP, ".####. #....# #...## #...## #..#.# #.#..# ##...# ##...# #....# .####.")
g("1", CAP, "..#. .##. #.#. ..#. ..#. ..#. ..#. ..#. ..#. ####")
g("2", CAP, ".####. #....# .....# .....# ....#. ...#.. ..#... .#.... #..... ######")
g("3", CAP, ".####. #....# .....# .....# ..###. .....# .....# .....# #....# .####.")
g("4", CAP, "....#. ...##. ..#.#. .#..#. #...#. #...#. ###### ....#. ....#. ....#.")
g("5", CAP, "###### #..... #..... #####. .....# .....# .....# .....# #....# .####.")
g("6", CAP, "..###. .#.... #..... #..... #####. #....# #....# #....# #....# .####.")
g("7", CAP, "###### .....# .....# ....#. ...#.. ..#... ..#... .#.... .#.... .#....")
g("8", CAP, ".####. #....# #....# #....# .####. #....# #....# #....# #....# .####.")
g("9", CAP, ".####. #....# #....# #....# #....# .##### .....# .....# ....#. .###..")

# ---- Ponctuation : traits d'un pixel, comme les lettres.
g(".", 12, "#")
g(",", 12, ".# .# #.")
g(";", XH + 2, ".# .. .. .. .# .# #.")
g(":", XH + 2, "# . . . #")
g("!", CAP, "# # # # # # # # . #")
g("?", CAP, ".####. #....# .....# ....#. ...#.. ..#... ..#... ...... ..#... ..#...")
g("¡", XH, "# . # # # # # # # #")
g("¿", XH, "..#... ..#... ...... ..#... .#.... #..... #....# .####.")
g("…", 12, "#.#.#")
g("'", CAP, "# # #")
g("’", CAP, ".# .# .# #.")
g("‘", CAP, ".# #. #. #.")
g('"', CAP, "#.# #.# #.#")
g("”", CAP, ".#.# .#.# .#.# #.#.")
g("“", CAP, ".#.# #.#. #.#. #.#.")
g("«", XH + 1, "..#.# .#.#. #.#.. .#.#. ..#.#")
g("»", XH + 1, "#.#.. .#.#. ..#.# .#.#. #.#..")
g("‹", XH + 1, "..# .#. #.. .#. ..#")
g("›", XH + 1, "#.. .#. ..# .#. #..")
g("-", 9, "####")
g("‐", 9, "####")
g("‑", 9, "####")
g("–", 9, "######")
g("—", 9, "#########")
g("_", 13, "######")
g("(", CAP, "..# .#. .#. #.. #.. #.. #.. #.. #.. .#. .#. ..#")
g(")", CAP, "#.. .#. .#. ..# ..# ..# ..# ..# ..# .#. .#. #..")
g("[", CAP, "### #.. #.. #.. #.. #.. #.. #.. #.. #.. #.. ###")
g("]", CAP, "### ..# ..# ..# ..# ..# ..# ..# ..# ..# ..# ###")
g("{", CAP, "..## .#.. .#.. .#.. .#.. #... .#.. .#.. .#.. .#.. .#.. ..##")
g("}", CAP, "##.. ..#. ..#. ..#. ..#. ...# ..#. ..#. ..#. ..#. ..#. ##..")
g("/", CAP, "....# ....# ...#. ...#. ..#.. ..#.. .#... .#... #.... #....")
g("\\", CAP, "#.... #.... .#... .#... ..#.. ..#.. ...#. ...#. ....# ....#")
g("|", CAP, "# # # # # # # # # # # #")
g("·", 9, "#")
g("•", XH + 1, ".###. ##### ##### ##### .###.")
g("°", CAP, ".##. #..# #..# .##.")
g("^", CAP, "..#.. .#.#. #...#")
g("~", 8, ".##..# #..##.")
g("*", CAP, "..#.. #.#.# .###. #.#.# ..#..")
g("#", CAP + 1, ".#..#. .#..#. ###### .#..#. .#..#. ###### .#..#. .#..#.")
g("+", XH, "..#.. ..#.. ..#.. ##### ..#.. ..#.. ..#..")
g("−", 9, "#####")
g("=", 8, "##### ..... #####")
g("≈", 7, ".#..# #.##. ..... .#..# #.##.")
g("×", XH + 1, "#...# .#.#. ..#.. .#.#. #...#")
g("÷", XH, "..#.. ..... ..... ##### ..... ..... ..#..")
g("<", XH, "....# ...#. ..#.. .#... ..#.. ...#. ....#")
g(">", XH, "#.... .#... ..#.. ...#. ..#.. .#... #....")
g("%", CAP, ".#....# #.#...# .#...#. ....#.. ...#... ..#.... .#..... .#...#. #...#.# #....#.")
g("&", CAP, ".##... #..#.. #..#.. .##... .#.... #.#..# #..#.# #...#. #...#. .###.#")
g("@", CAP, ".######. #......# #..###.# #.#..#.# #.#..#.# #.#..#.# #..##.#. #....... #....... .######.")
g("$", CAP - 1, "..#... .####. #.#..# #.#... #.#... .####. ..#..# ..#..# #.#..# .####. ..#...")
g("€", CAP, "...###. ..#...# .#..... #####.. .#..... #####.. .#..... .#..... ..#...# ...###.")
g("£", CAP, "..###. .#...# .#.... .#.... ####.. .#.... .#.... .#.... .#.... ######")
g("§", CAP, ".#### #.... #.... .###. #...# #...# .###. ....# ....# ####.")

# ---- Signes de Pilou (♥ ✓ → ☁ ¤…) : ceux de la « texte », posés sur la même ligne de base.
for _c, (_haut, _rangs) in T.G.items():
    if _c not in G and _c not in T.LARGEURS_VIDES and _rangs and not _c.isalnum() and _c != "№":
        G[_c] = (_haut + DECALAGE, list(_rangs))

# ---- Espaces : normale et insécable 3, fine insécable 2, fines 0 (comme la « texte », un pixel de plus).
for _c, _w in T.LARGEURS_VIDES.items():
    vide(_c, _w + 1 if _w else 0)

# ---- Accents composés : la lettre nue plus le signe de la « texte », centré (capitales : rangées 0-1 ; minuscules :
# rangées 3-4). Sur six de large, le tréma s'écarte (#..#).


def composer(c, signe):
    base = T.NUES.get(c) or unicodedata.normalize("NFD", c)[0]
    haut, rangs = G[base]
    larg = len(rangs[0])
    s = T.SIGNES[signe]
    if signe == "trema":
        s = {4: ["#..#"], 5: [".#.#."], 6: [".#..#."], 7: [".#...#."]}.get(larg, s)
    sl = len(s[0])
    y = max(0, (haut if base.isupper() else XH) - 1 - len(s))
    w = max(larg, sl)
    dx_base = (w - larg) // 2
    dx_signe = (w - sl + (1 if signe == "aigu" else 0)) // 2
    top = min(y, haut)
    bas = max(y + len(s), haut + len(rangs))
    grille = [["."] * w for _ in range(bas - top)]
    for r, ligne in enumerate(rangs):
        for k, ch in enumerate(ligne):
            if ch == "#":
                grille[haut - top + r][dx_base + k] = "#"
    for r, ligne in enumerate(s):
        for k, ch in enumerate(ligne):
            if ch == "#":
                grille[y - top + r][dx_signe + k] = "#"
    G[c] = (top, ["".join(l) for l in grille])


def cedille(c):
    base = unicodedata.normalize("NFD", c)[0]
    haut, rangs = G[base]
    larg = len(rangs[0])
    grille = [list(l) for l in rangs] + [["."] * larg for _ in range(BASE + 2 - haut - len(rangs))]
    x = larg // 2 - 1
    for r, ligne in enumerate(T.CEDILLE):
        for k, ch in enumerate(ligne):
            if ch == "#":
                grille[BASE - haut + r][x + k] = "#"
    G[c] = (haut, ["".join(l) for l in grille])


for _signe, _lettres in T.ACCENTS.items():
    for _c in _lettres:
        composer(_c, _signe)
cedille("ç")
cedille("Ç")

# ---- Crénage : les règles de la « texte », et le crochet du j sous la lettre d'avant (jambages : rangées 13 à 15).
CRENAGE = {(a, b): d for (a, b), d in T.CRENAGE.items() if not (b in "jȷ" and d == -1)}
for _c, (_haut, _rangs) in G.items():
    if not _rangs or _c in VIDES:
        continue
    if not any(_rangs[r - _haut][-1] == "#" for r in range(BASE, HAUTEUR) if 0 <= r - _haut < len(_rangs)):
        CRENAGE[(_c, "j")] = CRENAGE[(_c, "ȷ")] = -1


def police_moyenne():
    return {"nom": "moyenne", "glyphes": dict(G), "vides": dict(VIDES), "crenage": dict(CRENAGE),
            "chasse": T.CHASSE, "ligne": LIGNE, "hauteur": HAUTEUR, "base": BASE}


def police_moyenne_titre():
    gl = {c: ((h, T.gras(r)) if r and c not in VIDES else (h, r)) for c, (h, r) in G.items()}
    vides = {c: (w + 1 if w else 1) for c, w in VIDES.items()}
    return {"nom": "moyenne-titre", "glyphes": gl, "vides": vides, "crenage": dict(CRENAGE), "chasse": T.CHASSE,
            "ligne": LIGNE + 1, "hauteur": HAUTEUR, "base": BASE}
