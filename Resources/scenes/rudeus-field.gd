extends Node2D

const Fx = preload("res://RudeusGreyrat/scenes/spell-effect.gd")
const ART := {"stone-extreme":38,
	"ice-lance":46,"nova":47,"disrupt":48,"bog":49,"fog":50,"gravity":51}
const DETAILS := {"stone-extreme":2,
	"ice-lance":13,"nova":13,"disrupt":3,"gravity":2}
const LENGTH := {"fog":.73,"bog":.68,"nova":.56}
var effect := ""
var targets := PackedVector2Array()
var age := 0.0
var duration := .44
var art: Sprite2D
var pieces: Array[Sprite2D] = []
var accents: Array[Sprite2D] = []
var span := 0.0

func _ready() -> void:
	z_index = 2
	duration = LENGTH.get(effect,.44)
	for i in targets.size():
		targets[i] = to_local(targets[i])
	# One connected ground surface across the enemy formation.
	if effect in ["bog","fog"]:
		var left := targets[0].x
		var right := left
		var floor_y := targets[0].y
		for pt in targets:
			left = minf(left,pt.x)
			right = maxf(right,pt.x)
			floor_y = minf(floor_y,pt.y)
		span = right-left+(550 if effect=="fog" else 478)
		targets = PackedVector2Array([Vector2((left+right)*.5,floor_y-(101 if effect=="fog" else 43))])
	for i in targets.size():
		var sprite := Sprite2D.new()
		Fx.place(sprite,ART[effect],1.0)
		add_child(sprite)
		pieces.append(sprite)
		if DETAILS.has(effect):
			var accent := Sprite2D.new()
			add_child(accent)
			accents.append(accent)
	art = pieces[0]
	animate()

func _process(delta: float) -> void:
	age += delta
	if age >= duration:
		queue_free()
	else:
		animate()

func animate() -> void:
	var t := age/duration
	var out := 1.0-smoothstep(.5,1.0,t)
	var grow := 1.0-pow(1.0-minf(1.0,t*2.25),3)
	for i in pieces.size():
		var p := pieces[i]
		var center := targets[i]
		var size := Vector2.ONE
		var opacity := out
		var detail := .38
		var at := center
		match effect:
			"stone-extreme":
				size *= 105+184*grow+75*t
				at.x += 62*grow
				p.rotation = -.31*t
			"ice-lance":
				size = Vector2(327,215)
				at.x += -89+182*grow
				opacity *= 1.0-smoothstep(.15,.61,t)
				detail = .77
			"nova":
				size = Vector2(274,74+213*grow)
				at.y -= size.y*.31+12
				center.y -= 73
				p.flip_h = i%2==1
			"disrupt":
				size *= 85+221*t
				p.rotation = -2.9*t
				at += Vector2(44*t,-44*t)
				detail = .54*(1.0-t)
			"bog":
				size = Vector2(span*(.45+.55*grow),125+35*grow)
				opacity *= .92
			"fog":
				size = Vector2(span*(.74+.26*grow),143+123*grow)
				at += Vector2(-74+131*t,-57*t)
				opacity *= .65*smoothstep(0.0,.17,t)
			"gravity":
				size = Vector2(161+138*grow,319-165*grow)
				at.y -= size.y*.34+10
				center.y -= 36
				p.flip_h = i%2==1
				detail = .44*grow
		p.position = at
		p.scale = size/p.region_rect.size
		p.modulate.a = opacity
		if not accents.is_empty():
			var dust := accents[i]
			Fx.sample(dust,DETAILS[effect],t)
			dust.position = center
			dust.modulate.a = detail*out
