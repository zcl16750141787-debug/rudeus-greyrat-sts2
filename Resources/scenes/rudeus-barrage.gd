extends Node2D

# All positions enter as world coordinates. Only the storm uses a screen-space ceiling.
const Fx = preload("res://RudeusGreyrat/scenes/spell-effect.gd")
const SHEET := preload("res://RudeusGreyrat/art/fx-arsenal.ctex")
const SKY := preload("res://RudeusGreyrat/art/fx-sky.ctex")
const REGIONS := [Rect2(0,0,625,312),Rect2(632,0,622,310),Rect2(0,320,620,314),
	Rect2(630,327,624,297),Rect2(0,658,625,245),Rect2(642,630,612,296),
	Rect2(0,938,627,315),Rect2(642,941,612,312)]
const DURATION := {"flame-fan":.62,"water-spout":.59,"pressure-front":.72,"arc-bridge":.54,
	"storm-matrix":1.07,"gravel-burst":.71,"abrasive-shell":.56,"fault-line":.82,
	"fault-driver":.61,"ultimate-gravity":.91}
var effect := ""
var targets := PackedVector2Array()
var source := Vector2.ZERO
var emitter: Node2D
var sounded_again := false
var age := 0.0
var hit := .15
var art: Sprite2D
var layers: Array[Sprite2D] = []
var left := INF
var right := -INF
var floor_y := INF
var center := Vector2.ZERO

func piece(id: int) -> Sprite2D:
	var s := Sprite2D.new()
	s.region_enabled = true
	s.region_filter_clip_enabled = true
	if id < 8:
		s.texture = SHEET
		s.region_rect = REGIONS[id]
	elif id < 10:
		s.texture = SKY
		s.region_rect = Rect2(0,0,383,832) if id == 8 else Rect2(868,0,386,880)
	else:
		Fx.place(s,id,1)
	add_child(s)
	layers.append(s)
	return s

func _ready() -> void:
	z_index = 2
	source = to_local(source)
	# Do not mutate the rig's packed array. It is shared with other animation callbacks.
	targets = targets.duplicate()
	for i in targets.size():
		var pt := to_local(targets[i])
		targets[i] = pt
		left = minf(left,pt.x)
		right = maxf(right,pt.x)
		floor_y = minf(floor_y,pt.y)
		center += pt/targets.size()
	match effect:
		"flame-fan": piece(0); piece(45)
		"water-spout": piece(1); piece(0); Fx.place(layers[1],0,1.0)
		"pressure-front":
			piece(2)
			for i in targets.size(): piece(50)
		"arc-bridge": piece(3); piece(32)
		"storm-matrix":
			piece(6)
			for i in targets.size(): piece(8+i%2)
		"gravel-burst": piece(37); piece(37); piece(38); piece(38)
		"abrasive-shell": piece(37); piece(5); piece(38)
		"fault-line":
			piece(4)
			for i in targets.size(): piece(5)
		"fault-driver": piece(4); piece(5); piece(37)
		"ultimate-gravity":
			piece(4); piece(7)
			for i in targets.size(): piece(5)
			for i in (4 if OS.has_feature("mobile") else 7):
				var pebble := piece(5)
				pebble.region_rect = Rect2(1147,636,63,85) if i%2==0 else Rect2(754,646,46,41)
	art = layers[0]
	animate()

func _process(delta: float) -> void:
	age += delta
	if age >= DURATION[effect]:
		queue_free()
	else:
		animate()

func show_piece(i: int, at: Vector2, size: Vector2, alpha: float, angle := 0.0) -> void:
	var s := layers[i]
	s.visible = alpha > .005 and size.x > 1.0
	if s.visible:
		s.position = at
		s.scale = size/s.region_rect.size
		s.modulate.a = clampf(alpha,0,1)
		s.rotation = angle

func pulse(t: float, hold: float, end: float) -> float:
	return smoothstep(-.025,.025,t)*(1.0-smoothstep(hold,end,t))

func animate() -> void:
	var dt := age-hit
	# The second pulse can outlive the caster's animation.
	if not sounded_again and ((effect=="storm-matrix" and dt>=.328) or (effect=="gravel-burst" and dt>=.257) or (effect=="arc-bridge" and dt>=.12)):
		sounded_again = true
		if is_instance_valid(emitter):
			emitter.sound.repeat_hit(effect)
	var u := clampf(age/hit,0,1)
	var span := right-left
	match effect:
		"flame-fan","water-spout","arc-bridge":
			stream(dt,u)
		"pressure-front":
			var fly := smoothstep(.02,hit+.14,age)
			var goal := Vector2(right+165,center.y)
			var pos := source.lerp(goal,fly)
			var extent := 130+305*fly
			show_piece(0,pos,Vector2(extent*1.08,extent),pulse(age,.27,.49)*.91)
			for i in targets.size():
				var p := clampf((dt-.075*i)/.33,0,1)
				show_piece(i+1,targets[i]+Vector2(115*p,-41*p),Vector2(117+247*p,140+93*p),.62*sin(PI*p))
		"storm-matrix":
			tempest(dt)
		"gravel-burst","abrasive-shell":
			rocks(dt)
		"fault-driver","fault-line","ultimate-gravity":
			ground(dt,u,span)

func stream(dt: float, u: float) -> void:
	if is_instance_valid(emitter) and emitter.card_effect==effect and dt<.17:
		source = to_local(emitter.to_global(emitter.orb))
	var fire := effect=="flame-fan"
	var arc := effect=="arc-bridge"
	var vector := center-source
	var stretch := smoothstep(.11,1.0,u)
	var end := center+vector.normalized()*(51 if fire else 14)
	var start := source.lerp(center,smoothstep(.095,.31,dt))
	var tip := source.lerp(end,stretch)
	var width := start.distance_to(tip)
	var height := (241.0 if arc else (298.0 if fire else 212.0))*(.15+.85*stretch)
	var beat := sin(age*(92 if arc else 42))
	if arc:
		layers[0].flip_v = int(age*27)%2==0
	var opacity := (1.0-smoothstep(.14,.293,dt))*(.83+.16*beat if arc else 1.0)
	# The nozzle is slightly below the center of the source image.
	var nozzle := .060 if arc else (.10 if fire else .085)
	var offset := vector.normalized().orthogonal()*height*nozzle*(-1.0 if layers[0].flip_v else 1.0)
	show_piece(0,(start+tip)*.5+offset,Vector2(width,height*(1.0+.075*beat)),opacity,vector.angle())
	var burst := smoothstep(-.025,.145,dt)
	var radius := (295 if fire else 253)*(.38+.72*burst)
	var pos := center+Vector2(30*burst,-43*burst)
	show_piece(1,pos,Vector2.ONE*radius,pulse(dt,.10,.39)*.9,dt*(4 if arc else .72))

func tempest(dt: float) -> void:
	var view := get_viewport_rect().size
	var inv := get_global_transform_with_canvas().affine_inverse()
	var bank := inv*Vector2(view.x*(.663-.09*age),view.y*.092)
	var size := Vector2(inv.basis_xform(Vector2(view.x*.95,0)).length(),inv.basis_xform(Vector2(0,view.y*.39)).length())
	var second := dt>.175
	var t := dt-(.328 if second else 0.0)
	var flash := pulse(t,.055,.16)
	show_piece(0,bank,size*Vector2(.72+.28*smoothstep(.0,.20,age),1),pulse(age,.73,1.07))
	art.modulate = Color(.72+.53*flash,.76+.51*flash,1,art.modulate.a)
	if flash<=.005:
		for i in targets.size():
			layers[i+1].hide()
		return
	for i in targets.size():
		var pt := targets[i]
		var origin := Vector2(pt.x+(44 if second else -32),bank.y+size.y*.14)
		var line := pt-origin
		layers[i+1].flip_h = second
		show_piece(i+1,origin+line*.51,Vector2(line.length()*(.51 if second else .38),line.length()*1.12),flash,line.angle()-PI*.5)

func rocks(dt: float) -> void:
	var two_hits := effect=="gravel-burst"
	var dir := (center-source).normalized()
	if two_hits:
		for i in 2:
			var t := dt-.257*i
			var travel := smoothstep(-hit,.0,t)
			var rise := Vector2(0,(-53.0 if i==0 else 43.0)*sin(PI*travel))
			var pos := source.lerp(center,travel)+rise
			show_piece(i,pos,Vector2(144,86),pulse(t+hit,.125,.18),dir.angle()+(.21 if i==0 else -.21)*travel)
			var radius := 72+142*smoothstep(0,.142,t)
			show_piece(i+2,center,Vector2.ONE*radius,pulse(t,.081,.287),float(i)*1.76+t)
	else:
		var fly := smoothstep(-hit,.013,dt)
		var impact := smoothstep(-.02,.18,dt)
		show_piece(0,source.lerp(center,fly),Vector2(212,132),pulse(age,hit,hit+.06),dir.angle())
		show_piece(1,center+Vector2(58*impact,-12),Vector2(130+259*impact,104+144*impact),pulse(dt,.088,.38),-.18)
		show_piece(2,center,Vector2.ONE*(84+117*impact),pulse(dt,.036,.241),dt)

func ground(dt: float,u: float,span: float) -> void:
	var crush := effect=="ultimate-gravity"
	var driver := effect=="fault-driver"
	var ground_center := Vector2((left+right)*.5,floor_y-54)
	var width := span+(550 if crush else (283 if driver else 353))
	var grow := smoothstep(-.075,.13,dt)
	var rip := grow if crush or driver else smoothstep(-hit,.093,dt)
	var crack := ground_center+Vector2((rip-1)*width*.5,0)
	show_piece(0,crack,Vector2(width*rip,68+48*grow),pulse(dt+(hit if not crush else .04),.33 if driver else .426,.49 if driver else .579))
	if driver:
		var rise := smoothstep(-.045,.089,dt)
		var p := ground_center+Vector2(-62+70*rise,60-246*rise)
		show_piece(2,p,Vector2(321,126),pulse(dt+.043,.13,.28),-1.24)
		show_piece(1,ground_center-Vector2(0,87*grow),Vector2(314*grow,198*grow),pulse(dt,.135,.393))
		return
	if crush:
		var drop := smoothstep(-.114,.012,dt)
		var h := 413.0-152*drop
		show_piece(1,ground_center-Vector2(0,h*.52+166*(1-drop)),Vector2(width,h),pulse(dt+.143,.16,.38)*.79)
		var offset := 2+targets.size()
		var count := layers.size()-offset
		var lift := smoothstep(.02,.52,u)*(1.0-drop)
		var opacity := pulse(age,hit,hit+.053)
		for j in count:
			if opacity<=.005:
				layers[j+offset].hide()
				continue
			var pos := ground_center+Vector2(width*((j+.5)/count-.5)*.87,-13-(132+83*(j%3))*lift)
			show_piece(j+offset,pos,Vector2(26+5*(j%3),32+6*(j%3)),opacity,float(j)*1.8+lift)
	for i in targets.size():
		var delay := 0.0 if crush else .102*(targets[i].x-left)/maxf(1.0,span)
		var t := dt-delay
		var progress := smoothstep(-.039,.117,t)
		var size := Vector2(360 if crush else 265,(201 if crush else 167)*progress)
		var base := targets[i]-Vector2(0,34+size.y*.47)
		layers[i+(2 if crush else 1)].flip_h = i%2==1
		show_piece(i+(2 if crush else 1),base,size,pulse(t+.03,.163,.463))
