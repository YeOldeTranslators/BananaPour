extends Button

func _pressed() -> void:
	var path: String = ProjectSettings.get_setting("bananapour/version/repo_releases_url", "https://github.com/Amethyst-szs/BananaPour/releases")
	OS.shell_open(path)
