extends SubViewportContainer

@onready var bancada: Node3D = $Vista/Bancada
@onready var camera: Camera3D = $Vista/Camera
var barra: MeshInstance3D
var cilindro := CylinderMesh.new()
var prisma := BoxMesh.new()
var pratos: Array[MeshInstance3D] = []
var garras: Array[Node3D] = []
var setas: Array[Node3D] = []
var marcas: Array[MeshInstance3D] = []
var tinta := StandardMaterial3D.new()
var azimute := 0.49
var elevacao := 0.14


func _ready() -> void:
	var ambiente := WorldEnvironment.new()
	ambiente.environment = Environment.new()
	ambiente.environment.background_mode = Environment.BG_COLOR
	ambiente.environment.background_color = Color("#142438")
	ambiente.environment.ambient_light_source = Environment.AMBIENT_SOURCE_COLOR
	ambiente.environment.ambient_light_energy = 0.55
	bancada.add_child(ambiente)
	var luz := DirectionalLight3D.new()
	luz.rotation_degrees = Vector3(-38, -32, 0)
	bancada.add_child(luz)
	var metal := acabamento(Color("#93a8c1"))
	var grafite := acabamento(Color("#516782"))
	var linha := acabamento(Color("#6b839c"))
	linha.shading_mode = BaseMaterial3D.SHADING_MODE_UNSHADED
	tinta.shading_mode = BaseMaterial3D.SHADING_MODE_UNSHADED
	cilindro.height = 1
	cilindro.radial_segments = 48
	barra = peca(bancada, cilindro, acabamento(Color("#90d6ef")))
	for sentido in [-1, 1]:
		var prato := peca(bancada, cilindro, metal)
		pratos.append(prato)
		var garra := Node3D.new()
		bancada.add_child(garra)
		garras.append(garra)
		for lado in [-1, 1]:
			var mordente := peca(garra, prisma, grafite)
			mordente.position = Vector3(lado * 0.36, -sentido * 0.15, 0)
			mordente.scale = Vector3(0.24, 0.32, 0.64)
			for dente in range(3):
				var ranhura := peca(garra, prisma, metal)
				ranhura.scale = Vector3(0.17, 0.017, 0.02)
				ranhura.position = mordente.position + Vector3(0, 0.08*(dente-1), 0.325)
		var seta := Node3D.new()
		bancada.add_child(seta)
		setas.append(seta)
		var haste := peca(seta, cilindro, tinta)
		haste.scale = Vector3(0.075, 0.44, 0.075)
		haste.position.y = -0.11
		var cone := CylinderMesh.new()
		cone.top_radius = 0
		cone.bottom_radius = 0.14
		cone.height = 0.22
		peca(seta, cone, tinta).position.y = 0.22
		for lado in [-1, 1]:
			var marca := peca(bancada, prisma, linha)
			marca.position.x = lado * 0.97
			marca.scale = Vector3(0.42, 0.014, 0.014)
			marcas.append(marca)
	orbitar()


func acabamento(cor: Color) -> StandardMaterial3D:
	var material := StandardMaterial3D.new()
	material.albedo_color = cor
	material.metallic = 0.28
	material.roughness = 0.38
	return material


func peca(pai: Node3D, malha: Mesh, material: Material) -> MeshInstance3D:
	var parte := MeshInstance3D.new()
	parte.mesh = malha
	parte.material_override = material
	pai.add_child(parte)
	return parte


func atualizar(tracao: bool, circular: bool, a: float, b: float, l: float,
		deformacao_visual: float, com_forca: bool, cor: Color) -> void:
	var maior := a if circular else maxf(a, b)
	var largura := clampf(3.0 * maior / l, 0.26, 0.95)
	var altura := 3.0 * (1.0 + deformacao_visual)
	barra.mesh = cilindro if circular else prisma
	barra.scale = Vector3(largura * a / maior, altura, largura * (1.0 if circular else b / maior))
	var superficie := barra.material_override as StandardMaterial3D
	superficie.albedo_color = cor
	tinta.albedo_color = Color("#53ead2") if tracao else Color("#ff985f")
	for i in range(2):
		var sentido := 2*i - 1
		var centro := sentido * (altura/2 + 0.09)
		pratos[i].position.y = centro
		pratos[i].scale = Vector3(1.42, 0.18, 1.42)
		garras[i].visible = tracao
		garras[i].position.y = centro
		garras[i].scale = Vector3(barra.scale.x / 0.48, 1, maxf(1, barra.scale.z / 0.64))
		setas[i].position.y = centro + sentido * 0.53
		setas[i].rotation.z = 0 if (sentido > 0) == tracao else PI
		setas[i].visible = com_forca
		for j in range(2):
			marcas[2*i+j].position.y = sentido * 1.5


func orbitar() -> void:
	camera.position = Vector3(sin(azimute)*cos(elevacao), sin(elevacao), cos(azimute)*cos(elevacao))*8
	camera.look_at(Vector3.ZERO)


func _gui_input(evento: InputEvent) -> void:
	if evento is InputEventMouseMotion and evento.button_mask & (MOUSE_BUTTON_MASK_LEFT | MOUSE_BUTTON_MASK_MIDDLE):
		azimute -= evento.relative.x * 0.01
		elevacao = clampf(elevacao + evento.relative.y * 0.01, -1.35, 1.35)
		orbitar()
	elif evento is InputEventMouseButton and evento.pressed:
		match evento.button_index:
			MOUSE_BUTTON_WHEEL_UP:
				camera.size = maxf(1.0, camera.size * 0.9)
			MOUSE_BUTTON_WHEEL_DOWN:
				camera.size = minf(12.0, camera.size / 0.9)
			MOUSE_BUTTON_LEFT:
				if evento.double_click:
					azimute = 0.49
					elevacao = 0.14
					camera.size = 6.4
					orbitar()
