extends Node2D

# A compact set of poses sampled from Spine. The animation clock stays with
# the battle's AnimationPlayer, including pause, speed changes and interrupts.
const DIRECTORY := "res://RudeusGreyrat/scenes/"
const PALETTE := {
	"Water": Color("46dcff"), "Earth": Color("ffb554"), "Fire": Color("ff5524"),
	"Wind": Color("61ffba"), "Ice": Color("b7edff"), "Lightning": Color("c992ff")
}
@onready var sprite: Sprite2D = $"../Visuals"
@onready var player: AnimationPlayer = $"../AnimationPlayer"
@onready var normal: Texture2D = sprite.texture
var form := ""
var models := {}
var texture: Texture2D
var element := ""
var pending := ""
var clips := {}
var indices := PackedInt32Array()
var uv := PackedVector2Array()
var points := PackedVector2Array()
var orb := Vector2.ZERO
var clip := &""
var clock := -1.0
var aim := PackedVector2Array()
var targets := PackedVector2Array()
var previous := {}
var change_age := 0.0
const CHANGE_TIME := 0.236

var next_enhanced := false
var enhanced := false
const Sound = preload("res://RudeusGreyrat/scenes/rudeus-sound.gd")
var sound_level := Vector2.ONE
@onready var sound := Sound.new()

var next_spiral_segments := 0
var spiral_segments := 0
var spiral: Node2D
const Spiral = preload("res://RudeusGreyrat/scenes/rudeus-spiral.gd")

func prepare_cast(school: String, destinations := PackedVector2Array(), effect := "", bonus := false, segments := 0) -> void:
	next_enhanced = bonus
	next_spiral_segments = segments
	pending = school
	next_effect = effect
	aim = destinations

func _on_start(action: StringName) -> void:
	targets = PackedVector2Array()
	if action == &"Attack" or action == &"Cast":
		element = pending
		enhanced = next_enhanced
		next_enhanced = false
		card_effect = next_effect
		spiral_segments = next_spiral_segments
		next_spiral_segments = 0
		next_effect = ""
		fired = false
		pending = ""
		targets = aim
		aim = PackedVector2Array()
		sound.start(card_effect,form,enhanced,action == &"Attack")
	else:
		element = ""
	clock = -1.0

func spiral_impact(final: bool) -> void:
	if is_instance_valid(spiral):
		spiral.impact(final)

func _ready() -> void:
	sound.name = "RudeusSound"
	add_child(sound)
	_setup_sprite(charge_sprite)
	_setup_sprite(seal_sprite)
	process_priority = player.process_priority + 1
	player.animation_started.connect(_on_start)

func _select_model() -> void:
	if texture != null and not clips.is_empty() and not points.is_empty():
		previous = {"texture":texture, "points":points.duplicate(), "indices":indices, "uv":uv}
		change_age = 0.0
	texture = sprite.texture
	form = "rudeus" if texture == normal else ("heavy" if texture == player.get("heavy_armor_texture") else "light")
	if not previous.is_empty():
		sound.change(form)
	clip = &""
	if not models.has(form):
		models[form] = _read_model(DIRECTORY + form + "-poses.bin")
	var model: Dictionary = models[form]
	clips = model.get("clips", {})
	if not clips.is_empty():
		indices = model.indices
		uv = model.uv
		points.resize(uv.size())

func _read_model(path: String) -> Dictionary:
	var data := FileAccess.open(path, FileAccess.READ)
	if data == null or data.get_32() != 0x32554752:
		return {}
	var count := data.get_32()
	var mesh_indices := data.get_buffer(data.get_32() * 4).to_int32_array()
	var coords := read_points(data, count)
	var actions := {}
	for index in data.get_32():
		var action := StringName(data.get_pascal_string())
		var keys := []
		for i in data.get_32():
			var t := data.get_float()
			var crystal := Vector2(data.get_float(), data.get_float())
			keys.append([t, crystal, read_points(data, count)])
		actions[action] = keys
	data.close()
	return {"indices": mesh_indices, "uv": coords, "clips": actions}


func read_points(data: FileAccess, count: int) -> PackedVector2Array:
	# BakeSpine writes contiguous pairs of little-endian float32 coordinates.
	return data.get_buffer(count * 8).to_vector2_array()

func _process(delta: float) -> void:
	var action := StringName(player.assigned_animation)
	if not previous.is_empty():
		change_age += delta
		if change_age >= CHANGE_TIME or action == &"Dead":
			previous.clear()
			seal_sprite.hide()
			queue_redraw()
	if sprite.texture != texture:
		_select_model()
	var variant := StringName(String(action) + element)
	if clips.has(variant):
		action = variant
	var use_rig := clips.has(action)
	if visible != use_rig:
		visible = use_rig
		sprite.visible = not use_rig
	if not use_rig:
		clip = &""
		return
	var t: float = player.current_animation_position
	if previous.is_empty() and action == clip and is_equal_approx(clock, t):
		return
	clip = action
	clock = t
	var keys: Array = clips[action]
	var i := 1
	while i < keys.size() - 1 and t > keys[i][0]:
		i += 1
	var a: Array = keys[i-1]
	var b: Array = keys[i]
	var f := clampf(inverse_lerp(a[0], b[0], t), 0.0, 1.0)
	orb = a[1].lerp(b[1], f)
	var src: PackedVector2Array = a[2]
	var dst: PackedVector2Array = b[2]
	for j in points.size():
		points[j] = src[j].lerp(dst[j], f)
	_update_art()
	queue_redraw()

func _draw() -> void:
	if clip == &"":
		return
	var tint := Color.WHITE
	if clip == &"Hit":
		tint = Color.WHITE.lerp(Color(1,0.56,0.48), maxf(0.0, 1.0-absf(clock-0.05)*7.0))
	elif clip == &"Dead":
		tint.a = 1.0 - smoothstep(0.21,0.42,clock)
	elif clip == &"Revive":
		tint.a = smoothstep(0.0,0.12,clock)
	if not previous.is_empty():
		_draw_change(tint)
	else:
		RenderingServer.canvas_item_add_triangle_array(get_canvas_item(), indices, points,
				PackedColorArray([tint]), uv, PackedInt32Array(), PackedFloat32Array(), texture.get_rid())

func _draw_change(tint: Color) -> void:
	var phase := clampf(change_age / CHANGE_TIME, 0.0, 1.0)
	var band := lerpf(220.0, -2380.0, phase)
	var color := Color("ffcd78") if form == "heavy" else Color("8de6ff")
	if form == "rudeus":
		color = Color("c2cced")
	var old_points: PackedVector2Array = previous.points
	RenderingServer.canvas_item_add_triangle_array(get_canvas_item(), previous.indices,
			old_points, _plate_colors(old_points, band+minf(460.0,(1.0-phase)*1400.0), false, color, Color.WHITE),
			previous.uv, PackedInt32Array(), PackedFloat32Array(), previous.texture.get_rid())
	RenderingServer.canvas_item_add_triangle_array(get_canvas_item(), indices, points,
			_plate_colors(points, band, true, color, tint), uv, PackedInt32Array(),
			PackedFloat32Array(), texture.get_rid())

func _plate_colors(vertices: PackedVector2Array, y: float, entering: bool, hue: Color, base: Color) -> PackedColorArray:
	var result := PackedColorArray()
	result.resize(vertices.size())
	for i in vertices.size():
		var a := smoothstep(y-170.0,y+170.0,vertices[i].y)
		var shade := base.lerp(hue,2.5*a*(1.0-a))
		shade.a = base.a * (a if entering else 1.0-a)
		result[i] = shade
	return result

const Fx = preload("res://RudeusGreyrat/scenes/spell-effect.gd")
const IMPACT = preload("res://RudeusGreyrat/scenes/spell-effect.tscn")
const FLIGHT := {"Water":16, "Earth":18, "Fire":19, "Wind":21, "Ice":22, "Lightning":23}
@onready var charge_sprite := Sprite2D.new()
@onready var seal_sprite := Sprite2D.new()
var missiles: Array[Sprite2D] = []
var next_effect := ""
var card_effect := ""
var fired := false
var follow_up := false
const Barrage = preload("res://RudeusGreyrat/scenes/rudeus-barrage.gd")
const ReserveSpell = preload("res://RudeusGreyrat/scenes/rudeus-reserve.gd")
const VisionSpell = preload("res://RudeusGreyrat/scenes/rudeus-vision.gd")
const Chronicle = preload("res://RudeusGreyrat/scenes/rudeus-chronicle.gd")
const ControlSpell = preload("res://RudeusGreyrat/scenes/rudeus-control.gd")
const Flame = preload("res://RudeusGreyrat/scenes/rudeus-flame.gd")
const Weather = preload("res://RudeusGreyrat/scenes/rudeus-weather.gd")
var front: Node2D
const Field = preload("res://RudeusGreyrat/scenes/rudeus-field.gd")
static var families := _index_families()

static func _index_families() -> Dictionary:
	var result := {}
	for family in [ControlSpell, ReserveSpell, VisionSpell, Chronicle]:
		for id in family.SPELLS:
			result[id] = family
	return result

func _field() -> void:
	if targets.is_empty():
		return
	var field := Field.new()
	field.name = "RudeusFx-" + card_effect
	field.effect = card_effect
	field.targets = targets
	get_parent().add_child(field,true)


func _start_weather() -> void:
	if targets.is_empty():
		return
	if is_instance_valid(front):
		front.hide()
		front.queue_free()
	var storm := Weather.new()
	storm.name = "RudeusFx-" + card_effect
	storm.effect = card_effect
	storm.targets = targets
	storm.age = clock
	front = storm
	get_parent().add_child(storm,true)

func _setup_sprite(node: Sprite2D) -> void:
	node.visible = false
	node.z_index = 2
	add_child(node)

func _impact(at: Vector2, variant := "") -> void:
	var fx := IMPACT.instantiate() as Node2D
	var effect := card_effect if variant.is_empty() else variant
	fx.name = "RudeusFx-" + effect
	fx.set("effect",effect)
	get_parent().add_child(fx,true)
	fx.global_position = at

func _update_art() -> void:
	charge_sprite.hide()
	seal_sprite.hide()
	for missile in missiles:
		missile.hide()
	if not previous.is_empty() or clip == &"Armor":
		var changing := not previous.is_empty()
		var phase := clampf(change_age/CHANGE_TIME if changing else clock/0.25,0,1)
		var size := 10.4 if form == "heavy" or previous.get("texture") == player.get("heavy_armor_texture") else 4.9
		Fx.place(seal_sprite,11,192.0)
		seal_sprite.position = Vector2(0,lerpf(0.0,-2130.0 if form == "heavy" else -1510.0,phase) if changing else -34.0)
		seal_sprite.scale *= Vector2(size,size*0.24)
		seal_sprite.modulate = Color.WHITE if form == "heavy" else Color("b4eeff")
		seal_sprite.modulate.a = (1.0-smoothstep(0.73,1.0,phase)) if changing else phase
		seal_sprite.show()
	var cast := String(clip).begins_with("Cast")
	if not cast and not String(clip).begins_with("Attack"):
		return
	var hit := 0.25 if cast else 0.15
	if card_effect == "stone-spiral":
		if not fired and spiral_segments >= 2 and not targets.is_empty():
			fired = true
			if is_instance_valid(spiral):
				spiral.queue_free()
			var effect := Spiral.new()
			effect.emitter = self
			effect.destination = targets[0]
			effect.segments = spiral_segments
			effect.name = "RudeusFx-stone-spiral"
			get_parent().add_child(effect, true)
			spiral = effect
		return
	sound.tick(clock,.25 if card_effect in ["thundercloud","thunderbolt"] else hit)
	if families.has(card_effect):
		if not fired:
			fired = true
			var spell = families[card_effect].new()
			spell.name = "RudeusFx-" + card_effect
			spell.effect = card_effect
			spell.source = to_global(orb)
			spell.targets = targets
			spell.heavy = form == "heavy"
			spell.emitter = self
			spell.process_priority = process_priority+1
			spell.enhanced = enhanced
			spell.age = clock
			spell.hit = hit
			get_parent().add_child(spell,true)
			# Keep rear layers just below the rig, above the combat backdrop.
			get_parent().move_child(spell,get_index())
		return
	if Flame.SIZES.has(card_effect) or Barrage.DURATION.has(card_effect):
		if not fired and not targets.is_empty():
			var fire = Flame.new() if Flame.SIZES.has(card_effect) else Barrage.new()
			if fire is Barrage:
				fire.emitter = self
				fire.process_priority = process_priority+1
			fire.name = "RudeusFx-" + card_effect
			fire.effect = card_effect
			fire.source = to_global(orb)
			fire.targets = targets
			fire.age = clock
			fire.hit = hit
			get_parent().add_child(fire,true)
			fired = true
		return
	if card_effect in ["thundercloud","thunderbolt"] and not fired:
		_start_weather()
		fired = true
	var begin := hit*0.29
	var strength := smoothstep(0.0,hit,clock)*(1.0-smoothstep(hit,hit+0.15,clock))
	if strength > 0.008:
		Fx.place(charge_sprite,10,138.0)
		charge_sprite.rotation = (clock-hit)*4.4
		charge_sprite.position = orb
		charge_sprite.scale *= (2.54 if form == "heavy" else 1.68) * (.79+.21*strength)
		charge_sprite.modulate = PALETTE.get(element,Color("87dcff"))
		charge_sprite.modulate.a = strength
		if card_effect in ["water-ball","water-efficient","water-veil","water-volley"]:
			Fx.place(charge_sprite,39,96.0)
			charge_sprite.modulate = Color(1,1,1,strength)
			charge_sprite.position += Vector2(105,-14)
		elif card_effect in ["thundercloud","thunderbolt"]:
			charge_sprite.modulate = Color(.73,.88,1.0,strength*.58)
		charge_sprite.show()
	if clock >= hit and not fired and card_effect != "":
		fired = true
		follow_up = false
		if Field.ART.has(card_effect):
			_field()
		elif card_effect in ["earth-wall","mana-circulation","mana-focus","basic-healing"]:
			var offset := Vector2(557,-298) if card_effect == "earth-wall" else Vector2(0,-740)
			if form == "heavy":
				offset = Vector2(1030,-312) if card_effect == "earth-wall" else offset*1.53
			_impact(to_global(offset))
		elif card_effect == "water-veil":
			_impact(to_global(Vector2(0,-1060 if form=="heavy" else -760)))
			for destination in targets:
				_impact(destination,"water-ball")
		else:
			for destination in targets:
				_impact(destination)
	if fired and card_effect == "water-volley" and not follow_up and clock >= hit+.115:
		follow_up = true
		sound.repeat_hit(card_effect)
		for destination in targets:
			_impact(destination,"water-ball")
	if clock < begin or clock >= hit or targets.is_empty() or not FLIGHT.has(element):
		return
	var row: int = FLIGHT[element]
	match card_effect:
		"water-ball","water-efficient","water-veil": row = 39
		"water-arrow": row = 17
		"earth-spear": row = 20
		"water-volley": row = 35
		"stone-cannon","stone-piercing","stone-fast","stone-explosive": row = 37
		"thundercloud","thunderbolt","bog","fog","nova","gravity","disrupt": return
		"stone-extreme": row = 37
		"ice-lance": row = 46
	var phase := (clock-begin)/(hit-begin)
	if row == 37:
		phase = pow(phase,1.62 if card_effect in ["stone-fast","stone-extreme"] else 1.19)
	for index in targets.size():
		if index >= missiles.size():
			var sprite_fx := Sprite2D.new()
			_setup_sprite(sprite_fx)
			missiles.append(sprite_fx)
		var missile := missiles[index]
		var end := to_local(targets[index])
		var rise := 0.09 if row in [16,19,21] else 0.016
		if row == 37:
			rise = 0.0
		var bend := Vector2.UP * rise * minf(2700.0,end.distance_to(orb))
		var centro := orb.lerp(end,phase)+bend*4.0*phase*(1.0-phase)
		Fx.place(missile,row,192.0)
		if element == "Lightning":
			missile.rotation = (end-orb).angle()
			missile.position = (end+orb)*.5
			missile.scale *= Vector2(end.distance_to(orb)/192.0,3.25)
		else:
			missile.position = centro
			missile.rotation = (end-orb+bend*4.0*(1.0-2.0*phase)).angle()
			missile.scale *= (3.45 if row in [17,19,20,21,22] else 2.78)
			if row == 39:
				missile.scale *= 0.19 if card_effect=="water-efficient" else 0.27
				missile.rotation += phase*1.6
			elif row == 37:
				missile.scale *= Vector2(1.13,.62) if card_effect=="stone-piercing" else Vector2(.84,.73)
				if card_effect == "stone-extreme":
					missile.scale *= Vector2(2.48,1.79)
			elif row == 46:
				missile.scale *= 2.55
			elif row in [17,20,21,22]:
				missile.scale *= 1.66
			elif row == 35:
				missile.scale *= 1.33
		missile.show()
