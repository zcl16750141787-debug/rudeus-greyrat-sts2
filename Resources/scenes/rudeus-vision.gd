extends Node2D

const SHEET := preload("res://RudeusGreyrat/art/fx-prescience.ctex")
const CUTS := [Rect2(29,61,360,288),Rect2(423,2,408,402),Rect2(838,11,416,388),
	Rect2(130,410,269,396),Rect2(421,409,414,397),Rect2(885,404,323,411),
	Rect2(0,836,418,381),Rect2(423,818,393,410),Rect2(844,884,410,283)]
const SPELLS := {
	"foresight-eye":[0,1], "visions-afterimage":[0,1,1], "foresight-counter":[0,2,4,2],
	"anticipate":[0,3,4], "eye-guard":[0,3,3,1],
	"mana-expansion":[6,6,7], "capacity-trial":[7,6,8],
	"chantless-talent":[5,8,8], "silent-lesson":[5,3,8], "reserve-the-word":[8,8,5]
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
var layers: Array[Sprite2D] = []
var target := Vector2.ZERO
var h := 355.0
var ghost_count := 0
var ghost_colors: Array[PackedColorArray] = []
var ghost_vertices: Array[PackedVector2Array] = []
var model := ""
var pose := &""
var eye := Vector2.ZERO
var staff := Vector2.ZERO

func _ready() -> void:
	model = emitter.form
	pose = emitter.clip
	h = 523.0 if heavy else 355.0
	source = to_local(source)
	if not targets.is_empty():
		target = to_local(targets[0])
	z_index = 0
	for id in SPELLS[effect]:
		var s := Sprite2D.new()
		s.texture = SHEET
		s.region_enabled = true
		s.region_filter_clip_enabled = true
		s.region_rect = CUTS[id]
		s.z_index = 2
		s.visible = false
		add_child(s)
		layers.append(s)
	art = layers[0]
	match effect:
		"foresight-eye": ghost_count = 1
		"visions-afterimage": ghost_count = 3 if enhanced else 2
		"foresight-counter": ghost_count = 1 if enhanced else 0
		"mana-expansion","chantless-talent","silent-lesson": art.z_index = 0
		"capacity-trial": layers[1].z_index = 0
		"reserve-the-word": layers[2].z_index = 0
	if effect=="silent-lesson":
		layers[1].modulate = Color(.49,1.0,.98)
	for i in ghost_count:
		var colors := PackedColorArray()
		var tint := Color(1.65,1.46,.95) if i==0 else Color(.68,1.42,1.77)
		for pt in emitter.points:
			tint.a = smoothstep(.05,.88,-pt.y*emitter.scale.y/h)*(.57-i*.1)
			colors.append(tint)
		ghost_colors.append(colors)
		ghost_vertices.append(emitter.points.duplicate())
	animate()

func _process(delta: float) -> void:
	age += delta
	if age >= hit+.59 or not is_instance_valid(emitter) or emitter.form!=model or emitter.clip==&"Dead":
		queue_free()
		return
	animate()

# Sample later poses from the same Spine clip, keeping armor, hands and staff together.
func _draw() -> void:
	if ghost_count==0 or not is_instance_valid(emitter) or emitter.form!=model:
		return
	var keys: Array = emitter.clips[pose]
	for i in ghost_count:
		var advance := (.085+.062*i) if pose==&"Cast" else .102
		var phase := smoothstep(.0,hit+.21+.047*i,age)
		if phase>=.995:
			continue
		var t := minf(age+advance,keys[-1][0])
		var k := 1
		while k<keys.size()-1 and t>keys[k][0]:
			k+=1
		var a: Array = keys[k-1]
		var b: Array = keys[k]
		var blend := inverse_lerp(a[0],b[0],t)
		var vertices := ghost_vertices[i]
		var start: PackedVector2Array = a[2]
		var end: PackedVector2Array = b[2]
		var spacing := (h*.215)*(i+1)*(1.0-phase)
		var offset := Vector2(spacing,0) * (-1.0 if effect=="foresight-eye" else 1.0)
		var xf := emitter.transform
		xf.origin += offset
		draw_set_transform_matrix(xf)
		for j in vertices.size():
			vertices[j] = start[j].lerp(end[j],blend)
		RenderingServer.canvas_item_add_triangle_array(get_canvas_item(),emitter.indices,vertices,
			ghost_colors[i],emitter.uv,PackedInt32Array(),PackedFloat32Array(),emitter.texture.get_rid())

func show_layer(i: int, at: Vector2, size: Vector2, alpha: float, angle := 0.0) -> void:
	var s := layers[i]
	s.visible = alpha>.006 and size.x>1 and size.y>1
	if not s.visible:
		return
	s.position = at
	s.scale = size/s.region_rect.size
	s.rotation = angle
	s.modulate.a = clampf(alpha,0.0,1.0)

func pulse(start: float, peak: float, end: float) -> float:
	return smoothstep(start,peak,age)*(1.0-smoothstep(peak,end,age))

func animate() -> void:
	staff = to_local(emitter.to_global(emitter.orb))
	if ghost_count>0:
		self_modulate.a = pulse(0,.083,hit+.27)
		queue_redraw()
	if SPELLS[effect][0]==0:
		# Barycentric anchors on the right eye and the heavy visor.
		var p: PackedVector2Array = emitter.points
		var pos := p[97]*.456+p[108]*.279+p[98]*.265 if heavy else p[169]*.518+p[181]*.054+p[170]*.428
		eye = to_local(emitter.to_global(pos))
		var flash := pulse(.005,.105,hit+.21)
		var active := enhanced or effect not in ["eye-guard","foresight-counter"]
		show_layer(0,eye,Vector2(110,32)*(.45+.55*flash),flash if active else 0.0)
	var t := age-hit
	var grow := smoothstep(0,hit+.035,age)
	var fade := 1.0-smoothstep(.14,.52,t)
	var chest := Vector2(0,-h*.58)
	match effect:
		"foresight-eye":
			var r := 24+100*smoothstep(.04,.43,age)
			show_layer(1,eye,Vector2.ONE*r,pulse(.05,.17,.51)*.8,age*3.1)
		"visions-afterimage":
			for i in 2:
				var swell := smoothstep(.04+i*.08,.52+i*.07,age)
				show_layer(i+1,eye+Vector2(100*swell,0),Vector2(54,108)*(.65+swell),pulse(.02+i*.08,.16+i*.08,.55+i*.06)*.73,-age*2.0)
		"foresight-counter":
			if targets.is_empty():
				return
			var u := smoothstep(.0,hit+.063,age)
			var along := (target-source).normalized()
			var sweep := source.lerp(target+along*67,u)
			show_layer(1,sweep,Vector2(231,255)*(.55+.45*u),pulse(0,.13,.36),along.angle()-.83)
			var size := 334.0 if enhanced else 222.0
			show_layer(2,target,Vector2.ONE*size*smoothstep(-.035,.10,t),pulse(hit-.034,hit+.075,hit+.39),t*1.15)
			if enhanced:
				show_layer(3,target,Vector2(175,298),pulse(.015,.109,.215)*.70,.17)
		"anticipate","eye-guard":
			var guard := effect=="eye-guard"
			var front := Vector2(h*(.39+.25*grow),-h*.51)
			show_layer(1,front,Vector2(h*.51,h*(1.12 if guard else .84))*grow,fade*grow)
			if not guard:
				show_layer(2,front+Vector2(51,-51),Vector2.ONE*159,pulse(hit-.05,hit+.04,hit+.27))
			elif enhanced:
				var lock := smoothstep(.087,hit+.13,age)
				show_layer(2,front+Vector2(76,0),Vector2(h*.51,h)*lock,lock*fade*.88)
				show_layer(3,front,Vector2(h*.39,h*1.15)*lock,lock*fade*.75)
		"mana-expansion":
			for i in 2:
				var k := smoothstep(.095*i,.48+i*.075,age)
				show_layer(i,Vector2(0,-34-(39+215*i)*k),Vector2(h*(.42+.86*k),h*.58*k),fade*k*(1.0-.28*i))
			show_layer(2,staff,Vector2.ONE*(31+147*grow),pulse(0,.24,.58),-age*3.3)
		"capacity-trial":
			var rise := smoothstep(0,.38,age)
			show_layer(0,staff,Vector2.ONE*(160-104*rise),pulse(0,.13,.39),age*4)
			show_layer(1,Vector2(0,-h*(.88-.63*rise)),Vector2(h*.99,h*.64)*rise,fade*grow)
			if enhanced:
				show_layer(2,chest+Vector2(143,-81)*rise,Vector2(149,72),pulse(.20,.33,.63),-1.22)
		"chantless-talent","silent-lesson","reserve-the-word":
			silence(chest,grow,fade)

func silence(chest: Vector2, grow: float, fade: float) -> void:
	if effect=="silent-lesson":
		show_layer(0,chest,Vector2(233,h)*grow,fade*grow)
		show_layer(1,Vector2(h*.51,-h*.40),Vector2(109,194)*grow,fade*grow*.79)
		show_layer(2,chest.lerp(staff,grow),Vector2(154,66),pulse(0,.18,.37),(staff-chest).angle())
		return
	var storing := effect=="reserve-the-word"
	var origin := staff if storing else chest
	var curl := smoothstep(.02,.54,age)
	var radius := (1.0-curl) if storing else (.48+.52*curl)
	var spiral := 2 if storing else 0
	show_layer(spiral,chest+Vector2(0,h*(.23-.32*curl)),Vector2(h*.74,h*1.06)*grow,grow*fade*.91)
	for i in (1 if storing and not enhanced else 2):
		var a := age*8.5+PI*i
		var orbit := Vector2(cos(a)*h*.43,sin(a)*h*.23)
		var tangent := Vector2(-sin(a),cos(a)*.54)
		show_layer(i if storing else i+1,origin+orbit*radius,Vector2(156,73)*(.34+.66*radius),pulse(0,.19,.65),tangent.angle())

