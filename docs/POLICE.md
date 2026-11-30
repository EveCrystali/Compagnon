# La police pixel de Pilou

Pilou écrit avec sa propre police pixel : sa voix écrite. Dessinée à la main, 100 % originale, complète pour le
français. Elle remplace Segoe UI / Roboto là où Pilou parle (première vague : la bulle et les petits mots).

## Où est quoi

| Fichier | Rôle |
|---|---|
| `outils/sprites/police.py` | L'atelier : le dessin de chaque glyphe, le crénage, la mise en page de référence, la planche |
| `assets/police/texte.txt`, `titre.txt` | Les polices lues par le PC et Android (écrites par le script, ne pas éditer à la main) |
| `assets/police/texte2x.txt`, `titre2x.txt` | Les mêmes, deux fois plus fines (dessin fin, règle MMPX commune aux sprites) |
| `outils/sprites/police-reference.txt` | Lignes, largeurs et empreintes de pixels de vrais textes : les tests des deux côtés la relisent |
| `apps/PilouBureau/PolicePixel.cs`, `TextePixel.cs` | PC : lecture et mise en page (sans WPF) ; élément WPF qui dessine |
| `android/.../PolicePixel.java`, `TextePixelVue.java` | Android : lecture et mise en page ; vue, et image pour le widget |

```
python3 outils/sprites/police.py            # assets/police/*.txt et police-reference.txt
python3 outils/sprites/police.py planche    # + planches/police.png, police-glyphes.png, police-glyphes-titre.png
```

`generer.py` réécrit aussi les polices, `reference.py` aussi la référence.

## La grille

```
rangée  0-1   accents des capitales      É Ê À Ç…
        2     vide (l'accent respire)
        3-9   capitales, chiffres, hampes (b d f h k l)
        2-3   accents des minuscules     é è ê ë…
        5-9   œil des minuscules (5 rangées) ── ligne de base sous la rangée 9
        10-11 jambages (g j p q y), virgule, cédille
```

- **Chasse variable** : capitales et chiffres 5 de large (I, 1 : 3 ; L : 4 ; Œ Æ : 7), minuscules 4 (i 1, j l 2,
  f r t 3, m w v x 5). Un pixel entre deux glyphes, une espace normale de 2 (4 pixels entre deux mots).
- **Crénage** : quelques paires se rapprochent d'un pixel (T F P V Y devant une ronde, L devant T V Y ’, r f
  devant un point). Le crochet du **j** passe sous la lettre d'avant : « déjà » garde l'écart d'un pixel des autres
  lettres (sauf après une espace, ou après q , ; dont l'encre toucherait le crochet). Une ligne qui commence par
  « je » a son crochet au bord, le fût un pixel plus loin.
- **Formes choisies pour la lecture** : **A** pointu (rond, il se lisait H à la taille texte), **x** en croix de 5
  (en 4 de large, il ressemblait à un н).
- **Interligne** : 12 pixels (texte), 13 (titre).
- **Titre** : le dessin du texte épaissi d'un pixel vers la droite (gras), mêmes formes. L'épaississement ne bouche
  jamais un jour d'un pixel (sinon le « m » devient un pavé) ; M et W ont un gras dessiné à la main (7 de large).
  Un test (PC et Android) refuse toute lettre ou chiffre de plus de 82 % de pixels pleins dans sa boîte.
- **Accents** : composés (lettre nue + signe centré), pour que toutes les lettres accentuées aient le même accent.
- **Signes** : ♥ ♡ ✓ ✗ ✧ ✦ ★ → ← ↑ ↓ ♪ ♫ ☁ ☀ ☾ ☂ ❄ ⚡ ☺ ▼ ▲ ▶ ◀ ● ○ ■ □ ◆, et `¤` dessiné comme une pièce
  (« po »).
- **Caractère absent** (emoji…) : une case de 6 pixels, où la police système l'écrit (secours).

## La mise en page (identique en Python, C# et Java)

Tout se compte en points de code et en pixels de la grille 1× (le dessin fin a les mêmes chasses).

1. **Préparer** : `'` devient `’` ; l'espace devant `! ? ; : »` et derrière `«` devient une espace fine insécable
   (U+202F, 3 pixels au lieu de 4) ; les sélecteurs de variante disparaissent.
2. **Couper** aux espaces normales (mangées), après un trait d'union (gardé), aux retours à la ligne (forcés). Jamais
   aux espaces insécables : « bonjour ! » ne se sépare pas de son « ! ».
3. **Remplir** glouton. Un mot plus long qu'une ligne se coupe entre deux caractères, sans ouvrir une ligne par une
   ponctuation.
4. **Lignes max** : la dernière finit par « … ».

## La police « moyenne »

Un cran entre la « texte » à 1 pixel (hauteur d'x 5 px) et à 2 pixels (10 px) : en pixels nets, rien n'existe entre les
deux, et le dessin fin n'y change rien (même dessin, mêmes chasses). La « moyenne » est dessinée exprès, à la main,
dans `outils/sprites/police_moyenne.py` : même voix, plus grande.

```
rangée  0-1   accents des capitales      2  vide
        3-12  capitales (10), chiffres, hampes (b d f h k l)
        3-4   accents des minuscules     5  vide
        6-12  œil des minuscules (7) ── ligne de base sous la rangée 12
        13-15 jambages (g j p q y), virgule, cédille
```

- Capitales et chiffres 6 de large (I 3, L 5, M T V W Y 7, Œ Æ 9), minuscules 5 (i 1, j l 2, f r t 4, m w 7) ;
  espace 3, interligne 16. Traits d'un pixel, ponctuation comprise.
- Accents composés et cédille comme la « texte » ; les signes de Pilou (♥ ✓ → ☁ ¤…) sont ceux de la « texte », posés
  sur la même ligne de base. Le crénage reprend ses règles, crochet du j compris.
- Fichiers : `assets/police/moyenne.txt`, `moyenne-titre.txt` (gras) et leurs dessins fins `…2x.txt` ; l'en-tête dit
  aussi la rangée de la ligne de base (`base`), lue par le PC et Android. Même mise en page, même référence partagée
  (`police-reference.txt`), mêmes tests (densité, crochet du j) que la « texte ».
- **Sert à** : la bulle du bureau, cran « normale » (7 px de hauteur d'x à 100 %). Elle servira sans doute aux lignes
  secondaires des fenêtres : à décider avec le pilote, nulle part ailleurs pour l'instant.

## La taille à l'écran

Un pixel de police tombe toujours sur un nombre entier de pixels de l'écran : le plus proche de la taille voulue
(PC : 1,3 unité WPF, donc 1 pixel à 100 %, 2 à 125-175 %, 3 à 200 % ; téléphone : 1,25 dp dans la bulle, 1,6 dp sur
l'Accueil, 1,2 dp dans le widget). Quand ce nombre est pair, la police fine (2×) est dessinée à la place : traits
arrondis, même place. Sur le PC, seulement si le « Dessin fin » est actif.

## Où elle sert

| | PC | Android |
|---|---|---|
| Phrase de Pilou en tête de bulle (petits mots, réactions, « toc toc ! ») | ✓ `BullePixel.cs` | — |
| Mot du jour : bulle flottante, Accueil, widget | — | ✓ `Bulle.java`, `PresenceVue.motTete`, `Widget.java` |

| En-tête, barre du bas, Accueil, Jouer, Boutique, Collection | — | ✓ `Style.Texte` (docs/STYLE.md) |

Les tailles et les cas où la police système reste permise sont fixés dans [STYLE.md](STYLE.md).
