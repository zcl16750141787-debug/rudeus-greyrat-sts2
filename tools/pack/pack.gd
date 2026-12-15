extends SceneTree

func _initialize() -> void:
	var args := OS.get_cmdline_user_args()
	if args.size() != 3:
		push_error("Pass the resource directory, output PCK path and imported textures directory.")
		quit(1)
		return
	var packer := PCKPacker.new()
	var error := packer.pck_start(args[1])
	if error == OK:
		error = add_directory(packer, args[0], "res://RudeusGreyrat")
	if error == OK:
		error = add_directory(packer, args[2], "res://RudeusGreyrat/art")
	if error == OK:
		error = packer.flush()
	if error != OK:
		push_error("PCK build failed: " + error_string(error))
		quit(1)
		return
	print("Packed resources into " + args[1])
	quit(0)

func add_directory(packer: PCKPacker, source: String, destination: String) -> Error:
	var directory := DirAccess.open(source)
	if directory == null:
		return DirAccess.get_open_error()
	for file in directory.get_files():
		# The third Blender sheet is retained in the art project, but no spell samples rows 16–23.
		if file.get_extension() == "png" or file == "fx-batch01-2.ctex":
			continue
		var error := packer.add_file(destination.path_join(file), source.path_join(file))
		if error != OK:
			return error
	for folder in directory.get_directories():
		var error := add_directory(packer, source.path_join(folder), destination.path_join(folder))
		if error != OK:
			return error
	return OK
