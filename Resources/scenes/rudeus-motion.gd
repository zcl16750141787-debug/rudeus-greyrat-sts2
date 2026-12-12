extends AnimationPlayer

@export var heavy_armor_texture: Texture2D
@export var heavy_armor_offset: Vector2
@export var light_armor_texture: Texture2D

@onready var visuals: Sprite2D = $"../Visuals"
@onready var normal_texture: Texture2D = visuals.texture
@onready var normal_offset: Vector2 = visuals.offset

func _ready() -> void:
	for clip in [&"Attack", &"Cast", &"Armor", &"Hit", &"Revive"]:
		animation_set_next(clip, &"Idle")

func set_armor(armor: String) -> void:
	match armor:
		"armor-heavy":
			visuals.texture = heavy_armor_texture
			visuals.offset = heavy_armor_offset
		"armor-light":
			visuals.texture = light_armor_texture
			visuals.offset = normal_offset
		_:
			visuals.texture = normal_texture
			visuals.offset = normal_offset
