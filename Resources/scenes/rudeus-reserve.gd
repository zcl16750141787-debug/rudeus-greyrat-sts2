extends Node2D

const Fx = preload("res://RudeusGreyrat/scenes/spell-effect.gd")
const SHEET := preload("res://RudeusGreyrat/art/fx-reserve.ctex")
const RAPIDS := preload("res://RudeusGreyrat/art/fx-rapids.ctex")
const REGIONS := [Rect2(86,0,1076,490), Rect2(0,494,1254,313), Rect2(845,34,407,368),
	Rect2(7,467,405,313), Rect2(431,535,398,170), Rect2(848,427,398,384),
	Rect2(13,825,390,405), Rect2(423,923,409,207), Rect2(844,841,400,383), Rect2(0,810,1254,444)]
const SPELLS := {
	"floodgate":[0,1,7], "unspoken-surge":[1,9,7],
	"mana-pulse":[3,32,7], "mana-ricochet":[4,4,21], "cadence-blade":[2,21,8],
	"overflow-guard":[5,5,38], "mana-well":[6,8,7],
	"emergency-reserve":[7,7,-4], "quiet-opening":[8,4,4], "breath-between":[8,7,5]
}
var effect := ""
var targets := PackedVector2Array()
var age := 0.0
var hit := .25
var source := Vector2.ZERO
var enhanced := false
var heavy := false
var emitter: Node2D
var art: Sprite2D
var sprites: Array[Sprite2D] = []
var target := Vector2.ZERO
var width := 0.0
var h := 355.0
var staff := Vector2.ZERO

func add_layer(id: int) -> Sprite2D:
	var s := Sprite2D.new()
	s.visible = false
	if id<0:
		Fx.sample(s,-id-1,0)
	elif id<REGIONS.size():
		s.region_enabled = true
		s.region_filter_clip_enabled = true
		s.texture = RAPIDS if id in [0,1,9] else SHEET
		s.region_rect = REGIONS[id]
	else:
		Fx.place(s,id,1.0)
	add_child(s)
	sprites.append(s)
	return s

func _ready() -> void:
	z_index = 2
	source = to_local(source)
	staff = source
	if heavy:
		h = 523.0
	for id in SPELLS[effect]:
		add_layer(id)
	art = sprites[0]
	if not targets.is_empty():
		target = to_local(targets[0])
	if effect in ["floodgate","unspoken-surge"]:
		var left := target.x
		var right := left
		for point in targets:
			var local := to_local(point)
			left = minf(left,local.x)
			right = maxf(right,local.x)
			target.y = minf(target.y,local.y)
			add_layer(9)
		width = right-left
		target.x = (right+left)*.5
	elif effect in ["quiet-opening","breath-between","mana-well"]:
		art.z_index = -2
	elif effect=="cadence-blade":
		sprites[2].z_index = -2
	animate()

func _process(delta: float) -> void:
	age += delta
	if age>=hit+.691:
		queue_free()
	else:
		animate()

func display(i: int, pos: Vector2, size: Vector2, alpha: float, angle := 0.0) -> void:
	var s := sprites[i]
	s.visible = alpha>.005 and size.x>1.0 and size.y>1.0
	if not s.visible:
		return
	s.position = pos
	s.rotation = angle
	s.modulate.a = clampf(alpha,0,1)
	if s.region_enabled:
		s.scale = size/s.region_rect.size
	else:
		Fx.sample(s,3,clampf((age-.055)/.67,0,1))
		s.scale = size/192.0

func window(t: float, end: float) -> float:
	return smoothstep(-.025,.045,t)*(1.0-smoothstep(end*.49,end,t))

func restore(i: int, start: Vector2, t: float, duration: float) -> void:
	var k := smoothstep(0,duration,t)
	var bend := Vector2.UP*minf(146,start.distance_to(staff)*.23)
	var travel := start.lerp(staff,k)+bend*4*k*(1-k)
	var angle := (staff-start+bend*4*(1-2*k)).angle()
	display(i,travel,Vector2(193,94)*(1.0-.75*k),window(t,duration+.065),angle)

func animate() -> void:
	if is_instance_valid(emitter):
		staff = to_local(emitter.to_global(emitter.orb))
	var t := age-hit
	var grow := smoothstep(0,hit+.045,age)
	var fade := 1.0-smoothstep(.29,.65,t)
	match effect:
		"floodgate","unspoken-surge":
			waves(t)
		"mana-pulse","mana-ricochet","cadence-blade":
			offense(t)
		"overflow-guard":
			var foot := Vector2(h*.57,-19)
			for i in (2 if enhanced else 1):
				var rise := smoothstep(.02+.09*i,hit+.07+.08*i,age)
				var size := Vector2(h*.60,h*1.10)*rise*(1.0-.21*i)
				display(i,foot+Vector2(93*i,-size.y*.45),size,rise*fade*(1.0-.25*i))
			display(2,foot-Vector2(-32,40),Vector2(304,132),window(t,.45)*.58)
		"mana-well":
			var height := h*(1.16+.04*sin(age*20))*grow
			display(0,Vector2(11,-height*.40-21),Vector2(302,height),grow*fade)
			display(1,Vector2(6,-136-119*grow),Vector2(246,313),window(t,.58)*.60)
			restore(2,Vector2(-92,-57),t-.025,.39)
		"emergency-reserve":
			restore(0,Vector2(359,-63),age,.32)
			restore(1,Vector2(-134,-147),age-.069,.34)
			display(2,staff,Vector2.ONE*(127+78*grow)*(1.35 if enhanced else 1.0),window(t,.49)*.77)
		"quiet-opening":
			display(0,Vector2(0,-h*.54),Vector2(h*.93,h*1.25),grow*fade*.7)
			for i in 2:
				var angle := 6.0*age+PI*i
				var orbit := Vector2(cos(angle)*96,sin(angle)*57)
				display(i+1,staff+orbit*grow,Vector2(137,58),grow*fade,angle+PI*.5)
		"breath-between":
			var calm := smoothstep(.015,.62,age)
			display(0,Vector2(-7,-h*(.36+.35*calm)),Vector2(h*(.74-.21*calm),h),grow*fade*.78)
			if enhanced:
				restore(1,Vector2(-133,-53),age-.06,.43)
			display(2,Vector2(h*.43,-h*.25),Vector2(132,170)*grow,window(t,.54)*.84)

func waves(t: float) -> void:
	var tidal := effect=="floodgate"
	var rush := smoothstep(.0,hit+.24,age)
	var foot := Vector2(lerpf(source.x+48,target.x+width*.38+66,rush),target.y-14)
	var rise := smoothstep(.0,hit-.02,age)
	var height := (482.0 if tidal else 206.0)*rise
	var size := Vector2(minf((549 if tidal else 660)+width*.43,2.0*(foot.x-source.x)),height)
	var alpha := window(age,.80)
	display(0,foot-Vector2(0,height*.47),size,alpha)
	var trail := foot.x-source.x
	if tidal:
		display(1,foot-Vector2(trail*.5,56),Vector2(trail,127*rise),alpha*.74)
	else:
		display(1,foot+Vector2(size.x*.31,-49),Vector2(244,126)*rise,alpha*.83)
	for i in targets.size():
		var p := to_local(targets[i])
		var dt := t-clampf((p.x-target.x)/maxf(1.0,width),-.5,.5)*.15
		var lift := smoothstep(-.028,.143,dt)
		var splash := Vector2(334,216 if tidal else 149)*lift
		display(3+i,p-Vector2(0,11+splash.y*.44),splash,window(dt,.42)*.92)
	if enhanced:
		restore(2,target-Vector2(0,130),t+.01,.45)

func offense(t: float) -> void:
	var dir := (target-source).normalized()
	var fly := smoothstep(.0,hit,age)
	var center := source.lerp(target,fly)
	match effect:
		"mana-pulse":
			display(0,center-dir*(77*fly),Vector2(285,164)*(.3+.7*fly),window(age,.244),dir.angle())
			display(1,target,Vector2.ONE*(93+222*smoothstep(-.03,.163,t)),window(t,.38),2*t)
			if enhanced:
				restore(2,target,t+.014,.41)
		"mana-ricochet":
			var k := smoothstep(0,.265,t)
			var rebound := Vector2(63*sin(TAU*k),-165*sin(PI*k))
			var tangent := dir if t<0 else Vector2(126*cos(TAU*k),-165*cos(PI*k))
			var pos := center+rebound
			var length := .38+.62*smoothstep(0,.065,absf(t))
			display(0,pos-tangent.normalized()*75*length,Vector2(198*length,86),window(age,hit+.35),tangent.angle())
			var dt := t-(.265 if t>.14 else 0.0)
			var size := Vector2(201,188)*(.48+.52*smoothstep(-.03,.097,dt))
			display(2,target,size,window(dt,.165),dt*5)
			if enhanced:
				restore(1,target,t-.263,.33)
		"cadence-blade":
			var reach := smoothstep(.0,hit+.105,age)
			display(0,source.lerp(target+dir*137,reach),Vector2(272,335)*(.51+.49*fly),window(age,.37),dir.angle()-.22)
			display(1,target+dir*(103*smoothstep(0,.16,t)-42),Vector2(289,191),window(t,.32),-.71)
			if enhanced:
				display(2,Vector2(19,-h*.50),Vector2(286,h)*fly,window(age,.50)*.66)

