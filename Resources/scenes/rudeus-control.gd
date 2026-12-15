extends Node2D

const Fx = preload("res://RudeusGreyrat/scenes/spell-effect.gd")
const CONTROL := preload("res://RudeusGreyrat/art/fx-control.ctex")
const RECTS := [Rect2(9,14,400,386), Rect2(423,17,404,380), Rect2(852,35,382,348),
	Rect2(24,435,370,369), Rect2(423,422,406,396), Rect2(847,420,388,402),
	Rect2(4,903,398,237), Rect2(444,848,350,387), Rect2(843,837,405,386)]
# IDs above 9 use the shared sheets. Negative IDs select animated Blender strips.
const SPELLS := {
	"water-curtain":[0, 50, -1],
	"ice-ramp":[1, 47, -14],
	"silt-binding":[3, 49, 2],
	"drag-down":[3, 49, 3],
	"cold-snap":[4, 47, -14],
	"thermal-transfer":[8, 44, 50],
	"gale-relay":[5, 21, -8],
	"carved-projectile":[6, 7, 38],
	"rock-deflector":[37, 38, 2],
	"fragment-harvest":[37, 38, 7]
}
var emitter: Node2D
var effect := ""
var source := Vector2.ZERO
var targets := PackedVector2Array()
var enhanced := false
var heavy := false
var age := 0.0
var hit := .25
var art: Sprite2D
var pieces: Array[Sprite2D] = []
var target := Vector2.ZERO
var guard_x := 178.0
var body_height := 359.0

func _ready() -> void:
	z_index = 2
	source = to_local(source)
	if not targets.is_empty():
		target = to_local(targets[0])
	elif effect not in ["water-curtain","ice-ramp","gale-relay"]:
		queue_free()
		return
	if heavy:
		body_height = 503
		guard_x = 289
	for id in SPELLS[effect]:
		var s := Sprite2D.new()
		s.visible = false
		if id < 0:
			Fx.sample(s,-id-1,0)
		elif id >= 10:
			Fx.place(s,id,1)
		else:
			s.texture = CONTROL
			s.region_enabled = true
			s.region_filter_clip_enabled = true
			s.region_rect = RECTS[id]
		add_child(s)
		pieces.append(s)
	art = pieces[0]
	if effect=="gale-relay":
		art.z_index = -2
		pieces[2].z_index = -2
	if effect in ["silt-binding","drag-down"]:
		pieces[1].modulate = Color(.63,.51,.42)
	animate()

func _process(delta: float) -> void:
	age += delta
	if age >= hit+.705:
		queue_free()
	else:
		animate()

func place(i: int, pos: Vector2, size: Vector2, alpha: float, spin := 0.0) -> void:
	var s := pieces[i]
	s.visible = alpha>.004 and size.x>1.0 and size.y>1.0
	if not s.visible:
		return
	s.position = pos
	s.rotation = spin
	s.modulate.a = clampf(alpha,0,1)
	var id: int = SPELLS[effect][i]
	if id < 0:
		Fx.sample(s,-id-1,clampf((age-hit+.12)/.63,0,1))
		s.scale = size/192.0
	else:
		s.scale = size/s.region_rect.size

func animate() -> void:
	var t := age-hit
	var impact := smoothstep(-.03,.16,t)
	var fade := 1.0-smoothstep(.24,.61,t)
	var puff := smoothstep(-.04,.03,t)*fade
	var lift := smoothstep(.02,hit+.065,age)
	match effect:
		"water-curtain","ice-ramp":
			var water := effect=="water-curtain"
			var height := body_height*(1.24 if water else 1.17)
			var width := height*(.74 if water else .71)
			var rise := lift*(1.0-.22*smoothstep(.31,.63,t))
			var base := Vector2(guard_x+26*lift,-13)
			# Uncover the crest at a constant scale while anchoring the bottom to the floor.
			var rect: Rect2 = RECTS[0 if water else 1]
			rect.size.y = maxf(1,rect.size.y*rise)
			art.region_rect = rect
			var size := Vector2(width,height*rise)
			var sway := sin(age*17)*.034 if water else 0.0
			place(0,base-Vector2(0,size.y*.42),size,fade*lift,sway)
			var foot := base+Vector2(10,-46)
			place(1,foot,Vector2(width*1.25,133+56*impact),puff*.78)
			place(2,foot+Vector2(0,-height*.45*impact),Vector2(width,height*.76),puff*(.14 if water else .23))
		"silt-binding","drag-down":
			var pull := effect=="drag-down"
			var base := target-Vector2(0,56)
			var width := (409.0 if pull else 317.0)*(.42+.58*lift)
			var sink := smoothstep(.075,.38,t)
			var height := (264.0 if pull else 186.0)*lift*(1.0-.57*sink)
			place(1,base,Vector2(width*1.09,85+40*lift),lift*fade*.7)
			art.flip_h = pull
			place(0,base-Vector2(0,height*.30-13),Vector2(width*.9,height),lift*fade)
			if pull:
				if enhanced:
					place(2,base-Vector2(0,134*(1.0-sink)),Vector2(279,156),puff*(1.0-sink),PI)
			else:
				var h := 147*impact
				place(2,Vector2(guard_x,-.44*h-19),Vector2(159,h),puff)
		"cold-snap":
			var radius := 397-128*impact
			place(0,target,Vector2.ONE*radius,lift*fade,-.38*impact)
			var h := 205*impact
			place(1,target+Vector2(0,85-.43*h),Vector2(286,h),puff*.86)
			place(2,target,Vector2.ONE*333,puff*.21)
		"thermal-transfer":
			var size := 97+lift*201+43*impact
			place(0,target,Vector2.ONE*size,lift*fade,age*3.8)
			place(1,target-Vector2(0,144*t),Vector2.ONE*(205+108*impact),puff)
			place(2,target-Vector2(0,214*t),Vector2(245+100*impact,126),.68*puff)
		"gale-relay":
			var h := body_height*1.48*lift
			var eye := Vector2(26+57*sin(age*6),-h*.43-96*maxf(0,t))
			place(0,eye,Vector2(h*.84,h),lift*fade*.81,.11*sin(8*age))
			place(1,Vector2(44+184*impact,-61-256*impact),Vector2(269,125),puff*.42,-.48)
			place(2,eye,Vector2.ONE*body_height,puff*.38)
		_:
			stone(t,impact,puff)

func stone(t: float, impact: float, puff: float) -> void:
	var carved := effect=="carved-projectile"
	var fly := pow(clampf(age/hit,0,1),1.38)
	var direction := (target-source).normalized()
	var pos := source.lerp(target,fly)
	if carved:
		pos += direction*(-47+164*smoothstep(-.01,.107,t) if enhanced else -47)
		place(0,pos,Vector2(310,172) if enhanced else Vector2(253,145),1.0-smoothstep(.025,.146,t),direction.angle())
		place(1,target+direction*112*impact,Vector2.ONE*(99+133*impact),puff,direction.angle())
		place(2,target,Vector2.ONE*(89+133*impact),puff*.82)
		return
	place(0,pos,Vector2(204,138),1.0-smoothstep(0,.058,t),direction.angle())
	place(1,target,Vector2.ONE*(69+153*impact),puff,.55*t)
	var back := smoothstep(.02,.35,t)
	var anchor := Vector2(guard_x,-87) if effect=="rock-deflector" else source
	if effect=="fragment-harvest" and is_instance_valid(emitter):
		anchor = to_local(emitter.to_global(emitter.orb))
	var trail := target.lerp(anchor,back)-Vector2(0,97*sin(PI*back))
	if effect=="rock-deflector":
		var grow := smoothstep(.18,.37,t)
		var size := 65+grow*(246 if enhanced else 179)
		var base := trail-Vector2(0,grow*(size*.42-58))
		place(2,base,Vector2(size*.82,size),puff,2.7*(1.0-grow))
	elif enhanced:
		place(2,trail,Vector2.ONE*(197-143*back),puff*(1.0-smoothstep(.29,.41,t)),(anchor-target).angle())
