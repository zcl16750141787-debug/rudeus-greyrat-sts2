extends Node2D

const ARC := preload("res://RudeusGreyrat/art/fx-chronicle.ctex")
const PLATE := preload("res://RudeusGreyrat/art/fx-plating.ctex")
const SIGHT := preload("res://RudeusGreyrat/art/fx-prescience.ctex")
const INK := preload("res://RudeusGreyrat/scenes/chronicle-ink.tres")
const CUTS := [
	Rect2(24,13,380,380),Rect2(436,7,390,390),Rect2(847,21,394,367),
	Rect2(31,439,343,342),Rect2(415,407,417,408),Rect2(838,512,413,192),
	Rect2(69,815,285,431),Rect2(410,941,413,161),Rect2(838,820,406,407),
	Rect2(104,16,281,384),Rect2(428,15,399,383),Rect2(844,47,410,304),
	Rect2(1,480,413,279),Rect2(421,420,417,400),Rect2(839,398,415,425),
	Rect2(0,828,410,406),Rect2(424,823,401,408),Rect2(838,829,416,425),
	Rect2(29,61,360,288),Rect2(421,409,414,397),Rect2(885,404,323,411),Rect2(844,884,410,283)]
const SPELLS := {
	"time-reversal":[0,1,8,18], "reverse-fate":[1,0,20,18], "future-knowledge":[2,3,0,18],
	"open-sequence":[0,18,3], "choose-the-opening":[18,1,7,7], "thread-the-needle":[7,19,18],
	"blood-to-mana":[5,5,17,1], "forbidden-mana":[4,6,6,1], "sever-the-chant":[20,20,19,21,21],
	"trajectory-study":[7,0,0,17], "magic-study":[2,3,18], "endless-research":[2,3,3,1,21],
	"field-harness":[10,17,17], "tuned-servo":[11,11,14], "armor-brace":[9,9,14],
	"seal-joints":[16,16,16,19], "tungsten-drive":[12,13,14,12,13], "manual-vent":[15,15,14,17]
}
var effect := ""
var targets := PackedVector2Array()
var age := 0.0
var hit := .25
var source := Vector2.ZERO
var enhanced := false
var heavy := false
var emitter: Node2D
var sounded_again := false
var art: Sprite2D
var parts: Array[Sprite2D] = []
var target := Vector2.ZERO
var height := 355.0
var chest := Vector2.ZERO
var eye := Vector2.ZERO
var crystal := Vector2.ZERO
var form := ""

func _ready() -> void:
	form = emitter.form
	if heavy:
		height = 523.0
	chest = Vector2(0,-height*.59)
	source = to_local(source)
	if not targets.is_empty():
		target = to_local(targets[0])
	for id in SPELLS[effect]:
		var s := Sprite2D.new()
		if id<9:
			s.texture = ARC
			s.material = INK
		else:
			s.texture = PLATE if id<18 else SIGHT
		s.region_enabled = true
		s.region_filter_clip_enabled = true
		s.region_rect = CUTS[id]
		s.z_index = 2
		s.visible = false
		add_child(s)
		parts.append(s)
	art = parts[0]
	match effect:
		"time-reversal","reverse-fate","forbidden-mana":
			art.z_index = 0
			parts[1].z_index = 0
			if effect=="time-reversal":
				parts[2].z_index = 0
			elif effect=="reverse-fate":
				parts[1].modulate = Color(.82,.67,1.0)
		"future-knowledge","tuned-servo","armor-brace","manual-vent":
			parts[2].z_index = 0
		"endless-research":
			parts[3].z_index = 0
		"sever-the-chant":
			art.z_index = 0
			parts[1].z_index = 0
	animate()

func _process(delta: float) -> void:
	age += delta
	if age>=hit+.665 or not is_instance_valid(emitter) or emitter.clip==&"Dead":
		queue_free()
		return
	animate()

func put(i: int, where: Vector2, size: Vector2, alpha: float, angle := 0.0) -> void:
	var s := parts[i]
	s.visible = alpha>.005 and size.x>1 and size.y>1
	if not s.visible:
		return
	s.position = where
	s.scale = size/s.region_rect.size
	s.rotation = angle
	s.modulate.a = clampf(alpha,0,1)

func pulse(begin: float, peak: float, end: float) -> float:
	return smoothstep(begin,peak,age)*(1.0-smoothstep(peak,end,age))

func gaze(i: int) -> void:
	var flash := pulse(.01,.12,.39)
	put(i,eye,Vector2(109,32)*(.48+.52*flash),flash)

func animate() -> void:
	crystal = to_local(emitter.to_global(emitter.orb))
	if emitter.form==form:
		var p: PackedVector2Array = emitter.points
		var anchor := p[97]*.456+p[108]*.279+p[98]*.265 if heavy else p[169]*.518+p[181]*.054+p[170]*.428
		eye = to_local(emitter.to_global(anchor))
	var t := age-hit
	var rise := smoothstep(.0,hit,age)
	var fade := 1.0-smoothstep(.16,.59,t)
	match effect:
		"time-reversal","reverse-fate":
			var rewind := effect=="time-reversal"
			var phase := smoothstep(.04,.75,age)
			var dial := height*1.22*(.55+.45*rise)*(1-.28*phase)
			var apex := chest+Vector2(0,22)
			put(0,apex,Vector2.ONE*dial,fade*rise,-phase*3.5)
			var orbit := Vector2.ONE*.76 if rewind else Vector2(1.19,.48+.22*phase)
			put(1,apex,orbit*dial,pulse(.065,.31,.83)*.84,phase*(6 if rewind else -4))
			gaze(3)
			if rewind:
				if enhanced:
					var close := smoothstep(.15,.73,age)
					put(2,apex,Vector2.ONE*height*(1.43-.98*close),pulse(.25,.52,.82),-age*5)
			else:
				put(2,apex+Vector2(0,92-190*phase),Vector2(258,height),pulse(.083,.35,.8))
		"open-sequence":
			gaze(1)
			var spread := smoothstep(.02,.55,age)
			put(0,eye+Vector2(122*spread,43*spread),Vector2.ONE*(64+133*rise),rise*fade,-age*2.1)
			if enhanced:
				put(2,eye+Vector2(223*spread,127-121*spread),Vector2.ONE*205*rise,pulse(.12,.32,.74),.4-age)
		"choose-the-opening":
			if enhanced:
				gaze(0)
			var focus := chest+Vector2(height*.68,-44)
			var k := smoothstep(.04,.55,age)
			put(1,focus,Vector2(.57,1.0)*(245-136*k),pulse(.0,.2,.59),-.19)
			for i in 2:
				var step := 1.0 if i==0 else -1.0
				var arc := Vector2(-131,step*98*(1.0-k))
				put(2+i,focus+arc,Vector2(265,82),pulse(.055,.26,.59),-step*(1.0-k)*.69)
		"thread-the-needle","tungsten-drive":
			strike()
		"future-knowledge","magic-study","endless-research","trajectory-study":
			study(rise,fade)
		"blood-to-mana","forbidden-mana","sever-the-chant":
			exchange(rise,fade)
		_:
			plating(rise,fade)

func study(rise: float, fade: float) -> void:
	if effect=="trajectory-study":
		var start := crystal+Vector2(12,-7)
		for i in 2:
			var u := float(i+1)/3.0
			put(i+1,start+Vector2(410*u,-115*4*u*(1-u)),Vector2(52,115)*rise,rise*fade,.35-i*.65)
		var k := smoothstep(.06,.59,age)
		put(0,start+Vector2(410*k-40,-115*4*k*(1-k)),Vector2(172,56),pulse(.05,.3,.62),atan2(-460*(1-2*k),410))
		if enhanced:
			put(3,start+Vector2(175,-36)*(1-smoothstep(.4,.74,age)),Vector2(187,98),pulse(.36,.54,.79),2.5)
		return
	var future := effect=="future-knowledge"
	var endless := effect=="endless-research"
	var book := chest+Vector2(height*.46,94-66*rise+8*sin(age*11))
	var scale_up := 1.12 if endless else 1.0
	put(0,book,Vector2(206,182)*scale_up*Vector2(.3+.7*rise,rise),rise*fade,-.13+.11*rise)
	var pages := smoothstep(.065,.78,age)
	put(1,book+Vector2(90*pages,-197*pages),Vector2.ONE*(64+152*pages),pulse(.068,.36,.76),-1.2*pages)
	if future:
		put(2,book-Vector2(0,65),Vector2.ONE*305*rise,pulse(.01,.34,.76)*.87,-age*2)
		gaze(3)
	elif endless:
		put(2,book+Vector2(-264*pages,-162*sin(pages*PI)),Vector2.ONE*(78+117*pages),pulse(.12,.47,.81),2.0*pages)
		put(3,chest,Vector2.ONE*height*1.13*rise,rise*fade,age*5)
		put(4,chest.lerp(crystal,pages),Vector2(185,76),pulse(.15,.44,.8),(crystal-chest).angle())
	else:
		put(2,book-Vector2(0,38),Vector2(187,67),pulse(.093,.3,.57))

func exchange(rise: float, fade: float) -> void:
	var k := smoothstep(.025,.52,age)
	match effect:
		"blood-to-mana":
			for i in 2:
				var bend := Vector2(-55,-109)*(1.0 if i==0 else -.94)
				var delta := crystal-chest
				var pos := chest+delta*k+bend*4*k*(1-k)
				put(i,pos,Vector2(143,73)*(.4+.60*sin(k*PI)),pulse(0,.21,.51),(delta+bend*4*(1-2*k)).angle())
			put(2,crystal+Vector2(-41,40)*(1.0-k),Vector2.ONE*184,pulse(.27,.46,.77))
			put(3,crystal,Vector2.ONE*141*k,pulse(.24,.5,.84),age*6)
		"forbidden-mana":
			var gather := smoothstep(.30,.75,age)
			put(0,chest.lerp(crystal,gather),Vector2.ONE*height*rise*(1.32-gather),rise*fade,age*2.3)
			for i in 2:
				var side := 1.0 if i==0 else -1.0
				put(i+1,chest+Vector2(side*height*.38*(1.0-gather),94-137*k),Vector2(154,height*1.1)*rise,pulse(.05,.29,.72),side*age*.51)
			put(3,crystal,Vector2.ONE*height*.56*gather,pulse(.3,.6,.86),-age*7)
		"sever-the-chant":
			var split := smoothstep(.18,.51,age)
			for i in 2:
				var side := 1.0 if i==0 else -1.0
				put(i,chest+Vector2(side*(39+145*split),-41*split),Vector2(height*.43,height*.83),pulse(.01,.16,.48),side*(.25+split))
				var mid := chest+Vector2(side*176,side*100)
				var u := smoothstep(.22,.67,age)
				put(i+3,mid.lerp(crystal,u),Vector2(165,76),pulse(.19,.38,.67),(crystal-mid).angle())
			if enhanced:
				put(2,chest,Vector2.ONE*278*rise,pulse(.16,.25,.47))

func strike() -> void:
	if targets.is_empty():
		return
	var needle := effect=="thread-the-needle"
	if not needle and enhanced and not sounded_again and age>=hit+.19:
		sounded_again = true
		if is_instance_valid(emitter):
			emitter.sound.repeat_hit(effect)
	if needle and enhanced:
		gaze(2)
	var tail := smoothstep(.0,hit*.6,age)
	var from := source.lerp(crystal,tail)
	var along := (target-from).normalized()
	if not needle:
		var wave := smoothstep(.06,.27,age)
		put(2,from+along*41,Vector2(101,221)*wave,pulse(.03,.14,.34),along.angle())
	for i in (2 if enhanced and not needle else 1):
		var delay := .19*i
		var flight := smoothstep(delay,hit+delay,age)
		var position_now := from.lerp(target,flight)
		var offset := Vector2(-along.y,along.x)*(-21 if i==1 else 0)
		var length := minf(from.distance_to(target)*.58,350 if enhanced else 253)
		var idx := 3*i
		var size := Vector2(length,82 if needle else 128)
		put(idx,position_now-along*length*.39+offset,size*Vector2(.29+.71*flight,1),pulse(delay,delay+hit*.79,delay+hit+.075),along.angle())
		var elapsed := age-hit-delay
		var spread := smoothstep(-.031,.13,elapsed)
		var impact := Vector2(142,312) if needle and enhanced else Vector2.ONE*(211 if needle else 302)
		put(idx+1,target+offset,impact*(.36+.64*spread),pulse(hit+delay-.04,hit+delay+.056,hit+delay+.33),along.angle()+i*1.1+elapsed*1.1)

func plating(rise: float, fade: float) -> void:
	var front := Vector2(height*(.37+.25*rise),-height*.49)
	match effect:
		"field-harness":
			put(0,chest,Vector2(height*.81,height*.85)*rise,rise*fade)
			if enhanced:
				for i in 2:
					var a := 1.0 if i==0 else -1.0
					var home := smoothstep(.13,.67,age)
					var start := chest+Vector2(134*a,112)
					put(i+1,start.lerp(crystal,home),Vector2(142,140),pulse(.12,.32,.69),-.4*a)
		"tuned-servo":
			for i in (2 if enhanced else 1):
				var k := smoothstep(.075*i,.52+.08*i,age)
				put(i,Vector2(-125+k*260,-49-62*i),Vector2(255+152*k,143)*rise,pulse(.063*i,.22+.085*i,.6+.13*i),-.12*i)
			put(2,Vector2(-27,-46),Vector2(height*.93,68)*rise,fade*rise*.64)
		"armor-brace":
			put(0,front,Vector2(height*.51,height*.9)*rise,rise*fade)
			if enhanced:
				var lock := smoothstep(.08,.33,age)
				put(1,front+Vector2(131-71*lock,0),Vector2(height*.33,height*.68)*lock,lock*fade)
			put(2,front+Vector2(0,height*.39),Vector2(height*.91,105)*rise,pulse(.12,.28,.53)*.86)
		"seal-joints":
			var fasten := smoothstep(.06,.34,age)
			var reach := height*(.82-.57*fasten)
			for i in (3 if enhanced else 1):
				var at := chest
				if i>0:
					at += Vector2((1 if i==1 else -1)*reach,height*(.14 if i==1 else .10))
				put(i,at,Vector2.ONE*height*(.48-.23*fasten),rise*fade,(-1 if i==1 else 1)*(1.0-fasten)*2)
			put(3,chest,Vector2(167,124),pulse(.23,.34,.5))
		"manual-vent":
			var release := smoothstep(.045,.59,age)
			put(2,Vector2(0,-50),Vector2(height*1.17,124)*rise,fade*rise*.82)
			if enhanced:
				for i in 2:
					var side := -1.0 if i==0 else 1.0
					parts[i].flip_h = i==1
					put(i,chest+Vector2(side*height*(.2+.32*release),-height*.19*release),Vector2(height*.67,height*.53)*release,pulse(.04,.3,.72)*.9,side*.32)
				put(3,Vector2(0,-75).lerp(crystal,release),Vector2.ONE*194,pulse(.13,.43,.8))

