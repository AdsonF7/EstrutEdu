extends MeshInstance3D

const Fisica = preload("res://engenharia/flambagem.gd")
const DIVISOES := 50
var acabamento := StandardMaterial3D.new()


func atualizar(circular: bool, a: float, b: float, comprimento: float,
		vinculo: int, amplitude: float) -> Vector3:
	var contorno := PackedVector2Array()
	if circular:
		for lado in range(32):
			var angulo := TAU * lado / 32.0
			contorno.append(Vector2(cos(angulo), sin(angulo)) * a / 2.0)
	else:
		contorno = PackedVector2Array([
			Vector2(a, b), Vector2(-a, b), Vector2(-a, -b), Vector2(a, -b)
		])
		for lado in range(contorno.size()):
			contorno[lado] *= 0.5

	var direcao := Vector3.RIGHT if circular or a <= b else Vector3.BACK
	var centros := PackedVector3Array()
	for i in range(DIVISOES + 1):
		var t := float(i) / DIVISOES
		var y := comprimento * i / DIVISOES
		centros.append(Vector3.UP * y + direcao * amplitude * Fisica.modo(t, vinculo))

	var superficie := SurfaceTool.new()
	superficie.begin(Mesh.PRIMITIVE_TRIANGLES)
	superficie.set_material(acabamento)
	for lado in range(contorno.size()):
		superficie.set_smooth_group(0 if circular else lado)
		var ponto := contorno[lado]
		var seguinte := contorno[(lado + 1) % contorno.size()]
		var inicio := Vector3(ponto.x, 0.0, ponto.y)
		var fim := Vector3(seguinte.x, 0.0, seguinte.y)
		for i in range(DIVISOES):
			var inferior := centros[i]
			var superior := centros[i + 1]
			triangulo(superficie, inferior + inicio, inferior + fim, superior + inicio)
			triangulo(superficie, inferior + fim, superior + fim, superior + inicio)
		superficie.set_smooth_group(-1)
		var topo := centros[DIVISOES]
		triangulo(superficie, centros[0], fim, inicio)
		triangulo(superficie, topo, topo + inicio, topo + fim)
	superficie.index()
	superficie.generate_normals()
	mesh = superficie.commit()
	return centros[DIVISOES]


func triangulo(superficie: SurfaceTool, a: Vector3, b: Vector3, c: Vector3) -> void:
	superficie.add_vertex(a)
	superficie.add_vertex(b)
	superficie.add_vertex(c)
