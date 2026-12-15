extends Node2D

const Fx = preload("res://RudeusGreyrat/scenes/spell-effect.gd")
const FIRE := preload("res://RudeusGreyrat/art/fx-inferno.ctex")
const SIZES := {"fireball":348.0,"fire-ember":302.0,"fire-quick":218.0,"fire-white":390.0}
const CORE := [Rect2(0,3,415,438),Rect2(424,0,403,440),Rect2(834,5,419,435)]
var effect := ""
var targets := PackedVector2Array()
var source := Vector2.ZERO
var hit := .25
var age := 0.0
var art: Sprite2D
var trail: Sprite2D
var wave: Sprite2D
var flecks: Sprite2D
var flash: Sprite2D
var destination := Vector2.ZERO
var reach := 0.0
var diameter := 0.0
var white := false
var ember := false
var quick := false

func part(region: Rect2) -> Sprite2D:
	var s := Sprite2D.new()
	s.texture = FIRE
	s.region_enabled = true
	s.region_filter_clip_enabled = true
	s.region_rect = region
	add_child(s)
	return s

func _ready() -> void:
	z_index = 2
	white = effect=="fire-white"
	ember = effect=="fire-ember"
	quick = effect=="fire-quick"
	diameter = SIZES[effect]
	source = to_local(source)
	var left := INF
	var right := -INF
	for target in targets:
		var pt := to_local(target)
		destination.y += pt.y/targets.size()
		left = minf(left,pt.x)
		right = maxf(right,pt.x)
	destination.x = (left+right)*.5
	# Approach the top of the target, keeping the lower edge off the status strip.
	destination.y = minf(destination.y,-diameter*.54)
	reach = right-left+diameter*(1.09 if white else 1.58)
	trail = part(Rect2(0,896,1254,350))
	if white:
		Fx.place(trail,40,1.0)
	wave = part(Rect2(0,449,1254,437))
	if white:
		Fx.place(wave,43,1.0)
	art = part(CORE[1 if white else (2 if ember else 0)])
	flash = Sprite2D.new()
	add_child(flash)
	if ember:
		flecks = Sprite2D.new()
		Fx.place(flecks,44,1.0)
		add_child(flecks)
	animate()

func _process(delta: float) -> void:
	age += delta
	if age > hit+(.69 if ember else .47):
		queue_free()
	else:
		animate()

func animate() -> void:
	var u := clampf(age/hit,0.0,1.0)
	var t := maxf(0,age-hit)
	var path := smoothstep(.215 if quick else .325,.96,u)
	var size := diameter*(.05+.95*smoothstep(0.0,.57,u))
	var direction := (destination-source).normalized()
	var launch := source + direction*minf(source.distance_to(destination)*.37,size*.57)
	var pos := launch.lerp(destination,path)
	pos.y -= sin(PI*path)*.14*size
	art.position = pos
	art.rotation = -3.7*age
	art.scale = Vector2.ONE*size*(1+.38*smoothstep(0,.16,t))/art.region_rect.size
	art.modulate.a = 1.0-smoothstep(.0,.135,t)
	art.visible = t<.135
	trail.visible = path>.015 and t<.055
	if trail.visible:
		var length := minf(size*1.52,pos.distance_to(source)*1.05)
		trail.position = pos-direction*length*.46
		trail.rotation = direction.angle()
		trail.scale = Vector2(length,size*.64)/trail.region_rect.size
		trail.modulate.a = smoothstep(0,.46,path)*(1.0-smoothstep(.0,.055,t))
	wave.visible = t>0.0 and t<.46
	flash.visible = t>0.0 and t<.39
	if wave.visible:
		var spread := 1.0-pow(1.0-minf(1.0,t/.26),3)
		var height := diameter*((.75+.53*spread) if white else (.44+.39*spread))
		wave.position = destination+Vector2(0,-.16*height if white else 36-64*spread)
		wave.scale = Vector2(reach*(.34+.66*spread),height)/wave.region_rect.size
		wave.modulate.a = smoothstep(.0,.055,t)*(1.0-smoothstep(.19,.46,t))
		if flash.visible:
			Fx.sample(flash,5,t/.39)
			flash.position = destination
			flash.scale = Vector2.ONE*diameter/162
			flash.modulate = Color(1,1,1,.31 if white else .58)
	if ember:
		flecks.visible = t>.019
		flecks.position = destination+Vector2(40*t,68-248*t)
		flecks.scale = Vector2(reach*.81,diameter)/flecks.region_rect.size
		flecks.modulate.a = smoothstep(.0,.12,t)*(1.0-smoothstep(.32,.68,t))
