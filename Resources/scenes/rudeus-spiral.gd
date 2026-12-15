extends Node2D

const Fx = preload("res://RudeusGreyrat/scenes/spell-effect.gd")
var emitter: Node2D
var destination := Vector2.ZERO
var segments := 2
var count := 0
var source := Vector2.ZERO
var age := 0.0
var since_impact := 0.0
var final_hit := false
var rotation_angle := 0.0
@onready var ring := Sprite2D.new()
@onready var rock := Sprite2D.new()
@onready var burst := Sprite2D.new()

func _ready() -> void:
	z_index = 2
	destination = to_local(destination)
	source = to_local(emitter.to_global(emitter.orb))
	for piece in [ring, rock, burst]:
		add_child(piece)
	burst.hide()

func impact(final: bool) -> void:
	count += 1
	since_impact = 0.0
	final_hit = final
	if is_instance_valid(emitter):
		if final:
			emitter.sound.emit_sample(2, "collapse", 1.03, .95)
		elif count % 2 == 1:
			emitter.sound.emit_sample(4, "rock", 1.08 + .037 * count, .58)

func _process(delta: float) -> void:
	age += delta
	since_impact += delta
	if (count == 0 and age > 1.3) or (count > 0 and since_impact > (.29 if final_hit else .40)):
		queue_free()
		return
	var power := float(segments - 2) / 8.0
	var buildup := smoothstep(0.0, .24, age)
	var travel := pow(smoothstep(.17, .36, age), 1.6)
	var fade := 1.0
	var position_now := source.lerp(destination, travel)
	if count == 0 and travel < .05 and is_instance_valid(emitter):
		source = to_local(emitter.to_global(emitter.orb))
	if count > 0:
		fade = 1.0 - smoothstep(.09, .23 if final_hit else .39, since_impact)
		position_now = destination + (destination - source).normalized() * ((8.0 + 14.0 * power) * sin(since_impact * 54.0))
	rotation_angle += delta * (7.0 + buildup * (25.0 + 24.0 * power) + 2.2 * count)
	Fx.place(ring, 10, (73.0 + 110.0 * buildup) * (1.0 + .35 * power))
	ring.position = position_now
	ring.rotation = -rotation_angle * .55
	ring.modulate = Color(1.0, .68, .27, .70 * buildup * fade)
	Fx.place(rock, 37, (60.0 + 86.0 * buildup) * (1.0 + .30 * power))
	rock.position = position_now
	rock.rotation = rotation_angle
	rock.modulate.a = smoothstep(.0,.07,age) * fade
	burst.visible = count > 0
	if burst.visible:
		var life := .29 if final_hit else .135
		var splash := clampf(since_impact / life, 0.0, 1.0)
		Fx.place(burst, 38, (176.0 if final_hit else 93.0) * (1.0 + 1.1 * splash + .22 * power))
		burst.position = destination
		burst.rotation = .93 * count + .47 * splash
		burst.modulate.a = (1.0 - splash) * (.98 if final_hit else .72)
