extends Node2D

const PALETTES := {
	"water": Color("#54d9f2"), "earth": Color("#deb06b"), "fire": Color("#ff8650"),
	"wind": Color("#a5edce"), "ice": Color("#a5e7ff"), "lightning": Color("#be9aff"),
	"mud": Color("#b4ae65"), "steam": Color("#e6edf0"), "blast": Color("#ffb073"),
	"lava": Color("#ff7247"), "freeze": Color("#b6efff"), "conduct": Color("#bc9bff"),
	"chantless": Color("#8eedcb"), "eye": Color("#dbc0ff"),
	"armor-heavy": Color("#ffd087"), "armor-light": Color("#96eaff"),
	"armor-off": Color("#b8cddd")
}

@export var effect := "water"
var age := 0.0
var lifetime := 0.42

func _ready() -> void:
	if effect.begins_with("armor") or effect in ["mud", "steam", "blast", "lava", "freeze", "conduct"]:
		lifetime = 0.6

func _process(delta: float) -> void:
	age += delta
	if age >= lifetime:
		queue_free()
	else:
		queue_redraw()

func _draw() -> void:
	var phase := clampf(age / lifetime, 0.0, 1.0)
	var glow: Color = PALETTES.get(effect, Color.WHITE)
	glow.a = (1.0 - phase) * minf(phase * 12.0, 1.0)
	var radius := lerpf(14.0, 78.0, phase)
	match effect:
		"mud", "earth":
			draw_set_transform(Vector2(0, 35), 0, Vector2(1, 0.35))
			draw_arc(Vector2.ZERO, radius, 0, TAU, 30, glow, 4.0, true)
			sparks(glow, radius, phase, 7)
		"steam":
			for i in range(3):
				var center := Vector2((i - 1) * 24.0, 22.0 - phase * 78.0 + i * 9.0)
				draw_arc(center, 9.0 + phase * 12.0, -2.7, 2.2, 24, glow, 3.0, true)
		"lightning", "conduct":
			draw_polyline(PackedVector2Array([Vector2(-28, -74), Vector2(22, -34),
				Vector2(-4, -25), Vector2(34, 5), Vector2(4, 55)]), glow, 5.0 - phase, true)
			sparks(glow, radius * 0.65, phase, 5)
		"ice", "freeze":
			for i in range(6):
				var direction := Vector2.from_angle(i * TAU / 6.0)
				var anchor := direction * radius
				draw_line(direction * 12.0, anchor, glow, 3.0, true)
				draw_line(anchor * 0.7, anchor * 0.55 + direction.orthogonal() * 9.0, glow, 2.0, true)
				draw_line(anchor * 0.7, anchor * 0.55 - direction.orthogonal() * 9.0, glow, 2.0, true)
		"eye":
			draw_arc(Vector2(0, 19), radius * 0.7, -2.42, -0.72, 22, glow, 3.0, true)
			draw_arc(Vector2(0, -19), radius * 0.7, 0.72, 2.42, 22, glow, 3.0, true)
			draw_arc(Vector2.ZERO, 7.0 + radius * 0.15, 0, TAU, 26, glow, 3.0, true)
		"armor-heavy", "armor-light", "armor-off":
			for side in [-1, 1]:
				var shift: float = float(side) * (22.0 + (phase if effect == "armor-off" else 1.0 - phase) * 35.0)
				var points := PackedVector2Array([Vector2(shift, -53), Vector2(shift + side * 21, -33),
					Vector2(shift + side * 21, 13), Vector2(shift, 37)])
				draw_polyline(points, glow, 4.0, true)
			sparks(glow, radius, phase, 8)
		_:
			var spin := phase * 2.7
			draw_arc(Vector2.ZERO, radius, spin, spin + 2.5, 24, glow, 3.5, true)
			draw_arc(Vector2.ZERO, radius * 0.77, spin + PI, spin + PI + 2.1, 24, glow, 2.2, true)
			sparks(glow, radius, phase, 8 if effect in ["blast", "lava"] else 5)

func sparks(glow: Color, radius: float, phase: float, count: int) -> void:
	for i in range(count):
		var direction := Vector2.from_angle(i * TAU / count + 0.31 + phase * 0.5)
		var start := direction * (radius * (0.8 + (i % 3) * 0.14))
		draw_line(start, start + direction * (9.0 - phase * 5.0), glow, 2.4, true)
