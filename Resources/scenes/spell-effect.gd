extends Node2D

# Each strip is twelve Cycles renders of a Blender collection.
const STRIPS := {
	"water-volley":25,"water-veil":26,"water-efficient":27,"ice-blade":28,
	"stone-piercing":29,"stone-explosive":30,"stone-fast":31,
	"shock":32,
	"water-ball":0, "earth-wall":1, "stone-cannon":2, "mana-circulation":3,
	"water-arrow":4, "fireball":5, "earth-spear":6, "wind-blade":7,
	"mana-focus":8, "basic-healing":9, "charge":10, "armor-light":11,
	"eye":12, "ice":13, "lightning":14, "pulse":15,
	"water":0, "earth":2, "fire":5, "wind":7, "mud":2, "steam":0, "blast":5,
	"lava":2, "freeze":13, "conduct":14, "chantless":3, "armor-heavy":11, "armor-off":11
}
const TINTS := {
	"armor-heavy":Color("ffd48a"),"armor-light":Color("91f4ff"),"armor-off":Color("a3b2c9"),
	"mud":Color("b09a59"),"steam":Color("eef4ff"),"lava":Color("ff7541"),
	"conduct":Color("dca2ff"),"chantless":Color("81ffb9")
}
const SHEETS := [
	preload("res://RudeusGreyrat/art/fx-batch01-0.ctex"),
	preload("res://RudeusGreyrat/art/fx-batch01-1.ctex")
]

@export var effect := "water"
var age := 0.0
var lifetime := 0.43
var strip := 0
var art := Sprite2D.new()

static func sample(sprite: Sprite2D, row: int, phase: float) -> void:
	var sheet: Texture2D = SHEETS[row >> 3]
	if sprite.texture != sheet:
		sprite.texture = sheet
		sprite.hframes = 12
		sprite.vframes = 8
	var next := (row % 8) * 12 + clampi(int(phase * 12),0,11)
	if sprite.frame != next:
		sprite.frame = next

# Source rectangles are in the unscaled illustration sheets.
const FIELD := preload("res://RudeusGreyrat/art/fx-field.ctex")
const SKY := preload("res://RudeusGreyrat/art/fx-sky.ctex")
const SPELLS := preload("res://RudeusGreyrat/art/fx-spells.ctex")
const MYSTIC := preload("res://RudeusGreyrat/art/fx-mystic.ctex")
const REFINED := preload("res://RudeusGreyrat/art/fx-refined.ctex")
const SECONDARY := [0,3,4,13,6,2,2,14,14,14]
const ART := [
	Rect2(0,6,310,299), Rect2(315,14,309,287), Rect2(629,3,306,300), Rect2(949,0,305,301),
	Rect2(0,318,306,295), Rect2(316,313,308,298), Rect2(632,314,307,298), Rect2(948,316,306,293),
	Rect2(0,627,307,300), Rect2(316,622,307,306), Rect2(628,623,306,306), Rect2(944,622,310,310),
	Rect2(1,810,410,408), Rect2(426,378,402,417), Rect2(835,390,417,402), Rect2(829,806,423,406),
	Rect2(0,954,311,285), Rect2(0,48,416,325), Rect2(628,954,310,290), Rect2(315,955,309,287),
	Rect2(424,49,399,319), Rect2(948,959,305,279), Rect2(832,50,421,319), Rect2(1,425,410,344),
	Rect2(421,804,402,415),
	Rect2(1,6,352,338),Rect2(365,8,349,337),Rect2(733,3,344,338),Rect2(1091,12,355,332),
	Rect2(2,360,352,348),Rect2(366,361,346,346),Rect2(722,392,355,301),Rect2(1092,362,351,345),
	Rect2(2,731,348,342),Rect2(362,728,349,350),Rect2(727,728,349,341),Rect2(1093,737,352,335),
	Rect2(0,878,398,313),Rect2(414,838,447,415),Rect2(898,884,355,325),
	Rect2(9,65,342,267),Rect2(362,48,358,288),Rect2(731,87,351,220),
	Rect2(2,363,354,347),Rect2(366,367,353,346),Rect2(727,366,355,347),
	Rect2(0,783,361,224),Rect2(364,729,357,350),Rect2(727,729,356,350),
	Rect2(3,1093,356,300),Rect2(365,1095,357,306),Rect2(727,1089,357,300)
]

static func place(sprite: Sprite2D, row: int, width: float) -> void:
	var sheet := FIELD if row>=40 else (SKY if row>=37 else (REFINED if row>=25 else
		(MYSTIC if row in [12,13,14,15,17,20,22,23,24] else SPELLS)))
	if sprite.texture != sheet or sprite.region_rect != ART[row] or not sprite.region_enabled:
		sprite.texture = sheet
		sprite.region_enabled = true
		sprite.region_filter_clip_enabled = true
		sprite.region_rect = ART[row]
	sprite.scale = Vector2.ONE * width / sprite.region_rect.size.x

var illustration := Sprite2D.new()
var halo := Sprite2D.new()


func _ready() -> void:
	strip = STRIPS.get(effect,15)
	if effect in ["earth-wall","mana-circulation","mana-focus","basic-healing","water-veil"]:
		lifetime = 0.62
	if effect.begins_with("armor"):
		lifetime = 0.52
	art.name = "BlenderSheet"
	illustration.name = "Spell"
	halo.name = "Resonance"
	add_child(art)
	add_child(illustration)
	add_child(halo)
	place(illustration,38 if strip in [2,30] else (37 if strip == 31 else strip),1.0)
	if strip in [2,29,30,31]:
		art.self_modulate = Color(.53,.60,.66)
	place(halo,15 if strip in [2,5,6,29,30] else 24,1.0)
	illustration.self_modulate = TINTS.get(effect,Color.WHITE)
	if strip not in [2,29,30,31]:
		art.self_modulate = illustration.self_modulate
	update_frame()

func _process(delta: float) -> void:
	age += delta
	if age >= lifetime:
		queue_free()
	else:
		update_frame()

func update_frame() -> void:
	var t := clampf(age/lifetime,0,1)
	var fade := 1.0 - smoothstep(0.47,1.0,t)
	var intro: float = 1.0-pow(1.0-clampf(t/0.42,0,1),3)
	var arc := sin(t*PI)
	var detail: int = SECONDARY[strip-25] if strip >= 25 else strip
	sample(art,detail,1.0-t if effect == "armor-off" else t)
	art.modulate.a = fade * (0.45 if strip in [0,2,4,6,7,13,14] else 0.23)
	art.scale = Vector2.ONE * (0.98+0.52*t)
	illustration.modulate.a = fade * smoothstep(-.08,.08,t)
	halo.visible = strip in [3,5,6,8,9,11,15]
	halo.modulate.a = arc*fade*.53
	halo.rotation = t*(1.3 if strip in [3,8,9] else .18)
	halo.scale = Vector2.ONE*(.29+.31*t)
	var width := 92.0+intro*96.0+t*27.0
	var offset_y := 0.0
	match strip:
		25:
			illustration.rotation = 1.12*t
			width = 104.0+intro*51.0+56.0*sin(PI*minf(1.0,t*2.35))
		26:
			width = 198.0+95.0*intro
			illustration.modulate.a *= 0.77
			art.modulate.a *= 0.25
		27:
			width = 172.0-82.0*t
			illustration.rotation = -2.6*t
		28,29:
			illustration.position.x = lerpf(-72.0,39.0,intro)
			offset_y = lerpf(50.0,-38.0,intro)
			width = 116.0+122.0*intro
		30:
			width += 45.0*arc
			offset_y = -37.0*intro
		31:
			illustration.position.x = lerpf(-101.0,78.0,intro)
			width = 205.0+66.0*intro
		32:
			width = 141.0+sin(t*32.0)*27.0+41.0*arc
			illustration.rotation = t*.9
		0,2,5,6:
			offset_y = 30.0-intro*58.0-t*27.0
			width += 32.0 if strip == 5 else 5.0
		1:
			width = 158.0+44.0*intro
			offset_y = 32.0-36.0*intro
			art.modulate.a *= 0.1
		3,8,9:
			width = 167.0 + 35.0*arc
			offset_y = 52.0-t*119.0
			illustration.rotation = 0.66*t if strip==3 else 0.0
			if strip==8:
				width *= 1.23-0.46*t
		4,7:
			illustration.position.x = -45.0+intro*63.0
			offset_y = 35.0-intro*46.0
		11:
			width = 183.0+55.0*arc
			illustration.rotation = -.53+t
			offset_y = 24.0-t*81.0
		12,13,14,15:
			offset_y = -32.0 if strip==14 else 0.0
	if strip in [4,6,7,28,29,31]:
		width *= 1.37
	elif strip == 1:
		width *= 1.23
	illustration.scale = Vector2.ONE * width / illustration.region_rect.size.x
	if strip in [2,30]:
		illustration.scale *= (0.68+0.94*t) if strip==30 else 0.78
		illustration.rotation = 0.53*t
		art.modulate.a *= .37
	illustration.position.y = offset_y
	art.position = illustration.position
	halo.position = illustration.position


