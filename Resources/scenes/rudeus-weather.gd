extends Node2D

# One weather front covers the combat viewport. Only the strike positions depend on enemy count.
const SKY := preload("res://RudeusGreyrat/art/fx-sky.ctex")
const FRONT := preload("res://RudeusGreyrat/art/fx-weather.ctex")
const WEATHER_RECTS := [Rect2(0,0,1254,309), Rect2(0,327,1254,299),
	Rect2(0,646,1254,312),Rect2(0,977,1254,277)]
# Top and bottom margins with at most 4/255 opacity in fx-weather.
const TRIMS := [Vector2(42,9),Vector2(22,22),Vector2(28,28),Vector2(22,22)]
const STRIKES := [Rect2(0,0,383,832),Rect2(868,0,386,880),Rect2(398,0,443,820)]
var effect := "thundercloud"
var targets := PackedVector2Array()
var age := 0.0
var lifetime := 1.06
var concentrated := false
var art: Sprite2D
var lit: Sprite2D
var scud: Sprite2D
var rain: Array[Sprite2D] = []
var cleared := false
var mobile := OS.has_feature("mobile")
var mist: Sprite2D
var bolts: Array[Sprite2D] = []
var focus: Sprite2D

func layer(label: String, image: Texture2D, region: Rect2) -> Sprite2D:
	var sprite := Sprite2D.new()
	sprite.name = label
	sprite.texture = image
	sprite.region_enabled = true
	sprite.region_filter_clip_enabled = true
	sprite.region_rect = region
	if mobile and image == FRONT:
		var margin: Vector2 = TRIMS[WEATHER_RECTS.find(region)]
		sprite.region_rect = Rect2(region.position+Vector2(0,margin.x),region.size-Vector2(0,margin.x+margin.y))
		sprite.offset.y = (margin.x-margin.y)*.5
	add_child(sprite)
	return sprite

func _ready() -> void:
	concentrated = effect == "thunderbolt"
	lifetime = 0.68 if concentrated else 1.06
	z_index = 2
	for i in (2 if mobile else 3):
		rain.append(layer("Rain%d" % i, FRONT, WEATHER_RECTS[2]))
	mist = layer("Spray",FRONT,WEATHER_RECTS[3])
	art = layer("CloudBank",FRONT,WEATHER_RECTS[0])
	if not mobile:
		scud = layer("LowCloud",FRONT,WEATHER_RECTS[0])
		scud.flip_h = true
		scud.hide()
	lit = layer("SheetLightning",FRONT,WEATHER_RECTS[1])
	for i in targets.size():
		bolts.append(layer("Strike%d" % i,SKY,STRIKES[2 if concentrated else i%2]))
	if concentrated:
		focus = layer("Focus",preload("res://RudeusGreyrat/art/fx-spells.ctex"),Rect2(628,623,306,306))
	update_frame()

func _process(delta: float) -> void:
	age += delta
	if age >= lifetime:
		queue_free()
	else:
		update_frame()

func display(sprite: Sprite2D, center: Vector2, size: Vector2, opacity: float, front_index := -1) -> void:
	sprite.visible = opacity > (.008 if mobile and front_index >= 0 else .001)
	if sprite.visible:
		sprite.position = center
		# Scale against the untrimmed art to keep all cloud and rain positions.
		sprite.scale = size / (WEATHER_RECTS[front_index].size if front_index >= 0 else sprite.region_rect.size)
		sprite.modulate.a = clampf(opacity,0.0,1.0)

func update_frame() -> void:
	if targets.is_empty():
		return
	# Keep the front independent of the caster's scale and of camera shake.
	var caster: Transform2D = get_parent().get_global_transform_with_canvas()
	transform = caster.affine_inverse()
	var viewport := get_viewport_rect().size
	var w := viewport.x
	var h := viewport.y
	var canvas := get_canvas_transform()
	var target: Vector2 = canvas * targets[0]
	var collapse := smoothstep(.105,.247,age) if concentrated else 0.0

	var center := Vector2(lerpf(w*(.54-.094*age),target.x,collapse),h*(.107+.054*collapse))
	if collapse < 1.0:
		var cover := smoothstep(0.0,.11,age)*(1.0-smoothstep(.68,1.06,age))
		var size := Vector2(w*(.88+.47*smoothstep(0.0,.16,age)),h*.356)
		size = size.lerp(Vector2(h*.023,h*.012),collapse)
		var cloud_alpha := cover*(1.0-smoothstep(.95,1.0,collapse))
		var flicker := .74*exp(-pow((age-.219)/.051,2.0))+.52*exp(-pow((age-.565)/.09,2.0))
		display(art,center,size,cloud_alpha,0)
		if not mobile:
			display(scud,center+Vector2(-.07*w*age,.05*h)*(1.0-collapse),size*Vector2(.96,.86),.69*cloud_alpha)
		display(lit,center+Vector2(0,.018*h)*(1.0-collapse),size,cloud_alpha*flicker,1)
		var wet := smoothstep(.068,.175,age)*(1.0-smoothstep(.70,1.01,age))*(1.0-collapse)
		for i in rain.size():
			var progress := fposmod(age*(3.7 if mobile else (3.7+i*.37))+float(i)/rain.size(),1.0)
			var wave := sin(PI*progress)
			var alpha := wave*wet
			var sweep := Vector2(w*(.61-.21*progress),h*(.30+.31*progress))
			display(rain[i],sweep,Vector2(w*1.26,h*(.68 if mobile else .62+i*.05)),(.63*alpha*wave if mobile else alpha*.34),2)
		var ground := clampf(caster.origin.y,h*.56,h*.88)
		display(mist,Vector2(w*(.57-age*.13),ground-h*.05),Vector2(w*1.17,h*.18),wet*.28,3)
	elif not cleared:
		cleared = true
		art.hide()
		if scud:
			scud.hide()
		lit.hide()
		mist.hide()
		for drop in rain:
			drop.hide()
	if concentrated:
		var intensity := smoothstep(.17,.235,age)*(1.0-smoothstep(.245,.29,age))
		display(focus,center,Vector2.ONE*h*(.025+.06*intensity),intensity)
	for i in bolts.size():
		var elapsed := age-.25-(0.0 if concentrated else .26*i/maxf(1,bolts.size()-1))
		if elapsed <= -.025 or elapsed >= (.33 if concentrated else .235):
			bolts[i].hide()
			continue
		var destination: Vector2 = canvas * targets[i]
		var start := center.y if concentrated else h*(.177+.02*(i%2))
		var height := maxf(.13*h,destination.y-start+h*.056)
		var peak := smoothstep(-.025,.014,elapsed)
		var decay := 1.0-smoothstep(.07,.33 if concentrated else .235,elapsed)
		var width := height*(.59 if concentrated else .43)
		var origin := Vector2(destination.x,start+height*.5)
		display(bolts[i],origin,Vector2(width,height),peak*decay*(1.0 if concentrated else .89))
