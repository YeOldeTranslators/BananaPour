@tool
extends EditorPlugin

var import_plugin: BpgraphImportPlugin = null

func _enter_tree():
	import_plugin = BpgraphImportPlugin.new()
	add_import_plugin(import_plugin)

func _exit_tree():
	remove_import_plugin(import_plugin)
	import_plugin = null
