extends Node

# A cue has a preparation, impact and optional pitch. Timings use the rig's clock.
const CUES := {
	"water-ball":["surge","splash"], "water-arrow":["sling","splash",1.18],
	"water-volley":["surge","splash",1.12], "water-veil":["surge","torrent",1.16],
	"water-efficient":["surge","splash",1.25], "water-spout":["surge","torrent"],
	"water-curtain":["weave","torrent",1.08], "drag-down":["surge","torrent",.79],
	"floodgate":["surge","torrent",.88], "fog":["gust","rain",1.21],
	"earth-wall":["sling","ridge"], "stone-cannon":["sling","rock"],
	"earth-spear":["sling","ridge",1.23], "stone-piercing":["sling","rock",1.18],
	"stone-explosive":["sling","flare",.84], "stone-fast":["sling","rock",1.32],
	"stone-extreme":["sling","collapse"], "stone-spiral":["weave","collapse"], "bog":["surge","ridge",.76],
	"gravity":["weave","collapse",1.14], "gravel-burst":["sling","rock",1.26],
	"abrasive-shell":["sling","rock",.85], "fault-line":["sling","ridge",.81],
	"fault-driver":["sling","collapse",1.21], "ultimate-gravity":["drain","collapse",.85],
	"silt-binding":["surge","ridge",1.06], "carved-projectile":["sling","rock",1.09],
	"rock-deflector":["sling","lock",.82], "fragment-harvest":["sling","ridge",1.33],
	"fireball":["kindle","flare"], "fire-white":["kindle","flare",.86],
	"fire-quick":["kindle","flare",1.29], "fire-ember":["kindle","ember"],
	"flame-fan":["gust","flare",1.16], "thermal-transfer":["kindle","vent",1.22],
	"wind-blade":["gust","slice"], "pressure-front":["gust","slice",.74],
	"gale-relay":["gust","slice",1.18], "cadence-blade":["gust","slice",1.1],
	"ice-blade":["gust","crystal",1.21], "ice-lance":["sling","crystal"],
	"nova":["weave","crystal",.74], "ice-ramp":["sling","crystal",.84],
	"cold-snap":["static","crystal",1.08],
	"shock":["static","spark",1.15], "lightning":["static","spark"],
	"thundercloud":["rain","thunder"], "thunderbolt":["static","thunder",1.21],
	"arc-bridge":["static","spark",.83], "storm-matrix":["rain","spark",.75],
	"disrupt":["weave","vent",1.29], "mana-circulation":["","mana"],
	"mana-focus":["weave","mana",1.12], "basic-healing":["weave","bloom"],
	"mana-pulse":["static","spark",1.22], "mana-ricochet":["weave","slice",1.29],
	"overflow-guard":["weave","ridge",1.22], "mana-well":["","bloom",.89],
	"emergency-reserve":["","mana",1.22], "quiet-opening":["","weave"],
	"breath-between":["","bloom",1.16], "unspoken-surge":["weave","torrent",1.22],
	"foresight-eye":["","vision"], "visions-afterimage":["gust","vision",1.12],
	"foresight-counter":["vision","slice"], "anticipate":["","vision",1.19],
	"eye-guard":["","vision",.89], "mana-expansion":["weave","bloom",.8],
	"capacity-trial":["","mana",.84], "chantless-talent":["","weave",1.19],
	"silent-lesson":["","page",.92], "reserve-the-word":["","weave",.86],
	"time-reversal":["rewind","bloom"], "reverse-fate":["rewind","vision",.89],
	"future-knowledge":["page","vision"], "open-sequence":["","rewind",1.21],
	"choose-the-opening":["","page",1.19], "thread-the-needle":["weave","slice",1.21],
	"blood-to-mana":["","drain"], "forbidden-mana":["drain","mana",.78],
	"sever-the-chant":["","slice",.84], "trajectory-study":["page","weave"],
	"magic-study":["","page"], "endless-research":["page","mana"],
	"field-harness":["","lock",1.16], "tuned-servo":["","servo"],
	"armor-brace":["servo","lock",.84], "seal-joints":["","lock",1.09],
	"tungsten-drive":["servo","drive"], "manual-vent":["","servo",.82]
}
const LEVEL := [.47,.66,.66,.48,.38]
const BANK_PATH := "res://RudeusGreyrat/audio/"
static var bank := {}
var voices: Array[AudioStreamPlayer] = []
var turn := 1
var current := ""
var struck := false
var follow := false
var boosted := false
var armor := ""
var variation := 0

func _ready() -> void:
	if bank.is_empty():
		for cue in CUES.values():
			load_sample(cue[0])
			load_sample(cue[1])
		for id in ["light","heavy","vent"]:
			load_sample(id)
	var bus := &"SFX" if AudioServer.get_bus_index(&"SFX") >= 0 else &"Master"
	for i in LEVEL.size():
		var voice := AudioStreamPlayer.new()
		voice.name = "Voice%d" % i
		voice.bus = bus
		add_child(voice)
		voices.append(voice)

func load_sample(id: String) -> void:
	if id.is_empty() or bank.has(id):
		return
	# BakeSounds emits canonical 44-byte WAV headers, 32 kHz mono PCM16.
	var bytes := FileAccess.get_file_as_bytes(BANK_PATH+id+".wav")
	if bytes.size() <= 44 or bytes.decode_u32(24) != 32000 or bytes.decode_u16(34) != 16:
		push_warning("Missing or invalid sound: "+id)
		return
	var stream := AudioStreamWAV.new()
	stream.format = AudioStreamWAV.FORMAT_16_BITS
	stream.mix_rate = 32000
	stream.data = bytes.slice(44)
	bank[id] = stream

func emit_sample(lane: int, id: String, pitch := 1.0, amount := 1.0) -> void:
	if not bank.has(id):
		return
	var voice := voices[lane]
	# Respect both native Godot sliders and builds that only update FMOD.
	var level: Vector2 = get_parent().sound_level
	var gain := clampf(level.x*level.y,0,1)
	var bus_db := AudioServer.get_bus_volume_db(0)
	if voice.bus != &"Master":
		bus_db += AudioServer.get_bus_volume_db(AudioServer.get_bus_index(voice.bus))
	if gain <= .0001:
		return
	voice.stream = bank[id]
	voice.pitch_scale = pitch
	voice.volume_db = linear_to_db(LEVEL[lane]*amount) + minf(0,linear_to_db(gain*gain)-bus_db)
	voice.play()

func change(form: String) -> void:
	emit_sample(3, "vent" if form=="rudeus" else form)

func start(id: String, form: String, enhanced: bool, attack: bool) -> void:
	current = id
	armor = form
	struck = false
	follow = false
	boosted = enhanced
	variation = (variation+1)%3
	if not CUES.has(id):
		return
	var cue: Array = CUES[id]
	emit_sample(0,cue[0],1.12 if attack else 1.0)
	if armor!="rudeus" and attack and cue[0]!="servo":
		emit_sample(3,"servo",.78 if armor=="heavy" else 1.23,.76)

func tick(t: float, hit: float) -> void:
	if t < hit or not CUES.has(current):
		return
	var cue: Array = CUES[current]
	var pitch: float = cue[2] if cue.size()>2 else 1.0
	pitch *= 1.0+(variation-1)*.026
	if not struck:
		struck = true
		emit_sample(turn,cue[1],pitch,.84 if not boosted and current=="tungsten-drive" else 1.0)
		turn = 3-turn
		if armor!="rudeus" and current!="tungsten-drive" and String(get_parent().clip).begins_with("Attack"):
			emit_sample(4,"lock",.76 if armor=="heavy" else 1.24,.76)

func repeat_hit(id: String) -> void:
	var cue: Array = CUES[id]
	if id == current:
		follow = true
	emit_sample(4,cue[1],.92*(cue[2] if cue.size()>2 else 1.0))

