extends Node2D

const SAVE_PATH := "user://xmap_save.cfg"
const FACTION_COLORS := [
	Color("#c95761"),
	Color("#4e91c8"),
	Color("#c5a15b")
]

var world := Node2D.new()
var ui := CanvasLayer.new()
var selected_region: Area2D
var active_faction := 0
var perspective_mode := false
var status_text := "Мир готов • офлайн"
var drag_active := false
var touch_points: Dictionary = {}
var pinch_start_distance := 0.0
var pinch_start_scale := Vector2.ONE
var map_scale := 1.0
var regions: Array[Area2D] = []

func _ready() -> void:
	add_child(world)
	add_child(ui)
	_create_world()
	_create_hud()
	_load_game()
	world.position = Vector2(0, 90)

func _create_world() -> void:
	var specs := [
		{"id":"north", "name":"Северный край", "owner":0, "points":[Vector2(35,180),Vector2(115,105),Vector2(240,120),Vector2(265,220),Vector2(185,295),Vector2(65,275)]},
		{"id":"coast", "name":"Прибрежье", "owner":1, "points":[Vector2(265,220),Vector2(240,120),Vector2(360,95),Vector2(455,190),Vector2(425,300),Vector2(305,315)]},
		{"id":"west", "name":"Западные земли", "owner":0, "points":[Vector2(35,180),Vector2(65,275),Vector2(185,295),Vector2(190,430),Vector2(85,505),Vector2(25,395)]},
		{"id":"central", "name":"Центральная область", "owner":1, "points":[Vector2(185,295),Vector2(305,315),Vector2(330,430),Vector2(255,535),Vector2(150,485),Vector2(190,430)]},
		{"id":"east", "name":"Восточный рубеж", "owner":2, "points":[Vector2(425,300),Vector2(455,190),Vector2(485,245),Vector2(470,440),Vector2(330,430),Vector2(305,315)]},
		{"id":"south", "name":"Южная долина", "owner":2, "points":[Vector2(85,505),Vector2(150,485),Vector2(255,535),Vector2(330,430),Vector2(470,440),Vector2(390,640),Vector2(145,690)]}
	]
	for spec in specs:
		_add_region(spec)

func _add_region(spec: Dictionary) -> void:
	var area := Area2D.new()
	area.name = str(spec["id"])
	area.set_meta("region_id", str(spec["id"]))
	area.set_meta("region_name", str(spec["name"]))
	area.set_meta("owner", int(spec["owner"]))
	area.input_pickable = true
	var points: Array = spec["points"]
	var packed := PackedVector2Array(points)
	var polygon := Polygon2D.new()
	polygon.polygon = packed
	polygon.color = FACTION_COLORS[int(spec["owner"])]
	area.add_child(polygon)
	var outline := Line2D.new()
	var closed_points := points.duplicate()
	closed_points.append(points[0])
	outline.points = PackedVector2Array(closed_points)
	outline.width = 3.0
	outline.default_color = Color("#d6e2eb")
	area.add_child(outline)
	var collision := CollisionPolygon2D.new()
	collision.polygon = packed
	area.add_child(collision)
	area.input_event.connect(_on_region_input.bind(area))
	world.add_child(area)
	regions.append(area)
	var center := _polygon_center(packed)
	var city := Label.new()
	city.text = "• " + str(spec["name"])
	city.position = center + Vector2(-60, -10)
	city.add_theme_font_size_override("font_size", 12)
	city.add_theme_color_override("font_color", Color("#f2f5f8"))
	city.mouse_filter = Control.MOUSE_FILTER_IGNORE
	world.add_child(city)

func _polygon_center(points: PackedVector2Array) -> Vector2:
	var total := Vector2.ZERO
	for point in points:
		total += point
	return total / maxf(1.0, float(points.size()))

func _create_hud() -> void:
	var root := Control.new()
	root.name = "HudRoot"
	root.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	root.mouse_filter = Control.MOUSE_FILTER_PASS
	ui.add_child(root)

	var top := _panel(root, Rect2(12, 12, 456, 76))
	var header := VBoxContainer.new()
	header.position = Vector2(16, 5)
	header.add_theme_constant_override("separation", 0)
	top.add_child(header)
	var title := Label.new()
	title.text = "xMap"
	title.add_theme_font_size_override("font_size", 25)
	title.add_theme_color_override("font_color", Color("#f0f5fa"))
	header.add_child(title)
	var status := Label.new()
	status.name = "Status"
	status.text = status_text
	status.add_theme_font_size_override("font_size", 12)
	status.add_theme_color_override("font_color", Color("#aebdca"))
	header.add_child(status)

	var side := _button(root, "СТОРОНА", Rect2(350, 390, 118, 52))
	side.pressed.connect(_cycle_faction)
	var bottom := _panel(root, Rect2(12, 772, 456, 70))
	var capture := _button(root, "ЗАХВАТ", Rect2(20, 782, 104, 48))
	capture.pressed.connect(_capture_selected)
	var save := _button(root, "СОХРАНИТЬ", Rect2(136, 782, 142, 48))
	save.pressed.connect(_save_game)
	var view := _button(root, "2D / 3D", Rect2(290, 782, 164, 48))
	view.pressed.connect(_toggle_view)

func _panel(parent: Control, rect: Rect2) -> PanelContainer:
	var panel := PanelContainer.new()
	panel.position = rect.position
	panel.size = rect.size
	var style := StyleBoxFlat.new()
	style.bg_color = Color(0.035, 0.06, 0.085, 0.94)
	style.border_color = Color(0.35, 0.48, 0.58, 0.5)
	style.set_border_width_all(1)
	style.set_corner_radius_all(18)
	panel.add_theme_stylebox_override("panel", style)
	parent.add_child(panel)
	return panel

func _button(parent: Control, text_value: String, rect: Rect2) -> Button:
	var button := Button.new()
	button.text = text_value
	button.position = rect.position
	button.size = rect.size
	button.add_theme_font_size_override("font_size", 13)
	var normal := StyleBoxFlat.new()
	normal.bg_color = Color(0.10, 0.16, 0.21, 0.98)
	normal.border_color = Color(0.42, 0.58, 0.68, 0.65)
	normal.set_border_width_all(1)
	normal.set_corner_radius_all(14)
	button.add_theme_stylebox_override("normal", normal)
	button.add_theme_stylebox_override("hover", normal)
	button.add_theme_stylebox_override("pressed", normal)
	parent.add_child(button)
	return button

func _on_region_input(_viewport: Node, event: InputEvent, _shape_idx: int, area: Area2D) -> void:
	if event is InputEventMouseButton and event.pressed:
		_select_region(area)
	elif event is InputEventScreenTouch and event.pressed:
		_select_region(area)

func _select_region(area: Area2D) -> void:
	selected_region = area
	status_text = "Выбрано: " + str(area.get_meta("region_name"))
	_update_status()

func _capture_selected() -> void:
	if selected_region == null:
		status_text = "Сначала выберите область"
	else:
		selected_region.set_meta("owner", active_faction)
		for child in selected_region.get_children():
			if child is Polygon2D:
				child.color = FACTION_COLORS[active_faction]
		status_text = str(selected_region.get_meta("region_name")) + " — контроль обновлён"
		_save_game()
	_update_status()

func _cycle_faction() -> void:
	active_faction = (active_faction + 1) % FACTION_COLORS.size()
	status_text = "Активная сторона: " + str(active_faction + 1)
	_update_status()

func _toggle_view() -> void:
	perspective_mode = not perspective_mode
	status_text = "Перспективный обзор (демо)" if perspective_mode else "Плоская карта"
	_update_status()

func _update_status() -> void:
	var label := ui.get_node_or_null("HudRoot/PanelContainer/VBoxContainer/Status")
	if label:
		label.text = status_text

func _save_game() -> void:
	var config := ConfigFile.new()
	config.set_value("game", "active_faction", active_faction)
	for area in regions:
		config.set_value("regions", str(area.get_meta("region_id")), int(area.get_meta("owner")))
	var error := config.save(SAVE_PATH)
	status_text = "Сохранено на устройстве" if error == OK else "Не удалось сохранить"
	_update_status()

func _load_game() -> void:
	var config := ConfigFile.new()
	if config.load(SAVE_PATH) != OK:
		return
	active_faction = int(config.get_value("game", "active_faction", 0))
	for area in regions:
		var owner := int(config.get_value("regions", str(area.get_meta("region_id")), int(area.get_meta("owner"))))
		area.set_meta("owner", owner)
		for child in area.get_children():
			if child is Polygon2D:
				child.color = FACTION_COLORS[clampi(owner, 0, FACTION_COLORS.size() - 1)]
	status_text = "Локальное сохранение загружено"
	_update_status()

func _unhandled_input(event: InputEvent) -> void:
	if event is InputEventScreenTouch:
		if event.pressed:
			touch_points[event.index] = event.position
			if touch_points.size() == 1:
				drag_active = true
			elif touch_points.size() == 2:
				drag_active = false
				var points: Array = touch_points.values()
				pinch_start_distance = points[0].distance_to(points[1])
				pinch_start_scale = world.scale
		else:
			touch_points.erase(event.index)
			drag_active = false
	elif event is InputEventScreenDrag:
		touch_points[event.index] = event.position
		if touch_points.size() >= 2:
			var points: Array = touch_points.values()
			var distance: float = points[0].distance_to(points[1])
			if pinch_start_distance > 0.0:
				map_scale = clampf(pinch_start_scale.x * distance / pinch_start_distance, 0.55, 2.4)
				world.scale = Vector2.ONE * map_scale
		elif drag_active:
			world.position += event.relative
	elif event is InputEventMouseButton and event.button_index == MOUSE_BUTTON_LEFT:
		drag_active = event.pressed
	elif event is InputEventMouseMotion and drag_active and Input.is_mouse_button_pressed(MOUSE_BUTTON_LEFT):
		world.position += event.relative
	elif event is InputEventMouseButton and event.button_index == MOUSE_BUTTON_WHEEL_UP and event.pressed:
		_set_zoom(map_scale * 1.12)
	elif event is InputEventMouseButton and event.button_index == MOUSE_BUTTON_WHEEL_DOWN and event.pressed:
		_set_zoom(map_scale / 1.12)

func _set_zoom(value: float) -> void:
	map_scale = clampf(value, 0.55, 2.4)
	world.scale = Vector2.ONE * map_scale
