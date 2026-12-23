extends Control

const Pilar = preload("res://componentes/pilar.gd")
const CENARIO = preload("res://cenario.glb")
const APOIOS = preload("res://apoios.glb")
const MATERIAIS := [
	["Ferro fundido ASTM A-197", 172.0, 572.0, Color("#88949e")],
	["Aço estrutural A36", 200.0, 400.0, Color("#a7bed4")],
	["Concreto de baixa resistência", 22.1, 20.0, Color("#b7b2a6")],
	["Madeira Douglas", 13.1, 26.0, Color("#bb8754")],
	["Liga de alumínio forjado", 68.9, 26.0, Color("#ccd4db")],
]
const Fisica = preload("res://engenharia/flambagem.gd")
const Ensaios = preload("res://experimentos/ensaios.gd")
const Propriedade = preload("res://interface/propriedade.gd")
var grafico := preload("res://interface/grafico.gd").new()
var resumo := Label.new()
var legenda := Label.new()
var status_carga := Label.new()
var referencia := Pilar.new()
var cota := Label3D.new()
var forca := Label3D.new()
var original := CheckButton.new()
var exibir_apoios: CheckButton
var apoios: Node3D
var mapa := CheckButton.new()
var imperfeicao: SpinBox
var animacao: Tween
var escolhas: Array[Button] = []
const ESCALAS := [1.0, 0.1, 0.01]

var campos: VBoxContainer
var secao: OptionButton
var seletor_material: OptionButton
var vinculo: OptionButton
var escala: OptionButton
var medida: Label
var segunda_medida: HBoxContainer
var a: SpinBox
var b: SpinBox
var comprimento: SpinBox
var modulo: SpinBox
var carga: SpinBox
var ajuste_carga: HSlider
var exagero: SpinBox
var fator: SpinBox
var resultados: Label

var painel_3d: SubViewportContainer
var modelo: Node3D
var pilar: Pilar
var bases: Array[MeshInstance3D]
var topos: Array[MeshInstance3D]
var haste: MeshInstance3D
var ponta: MeshInstance3D
var camera: Camera3D
var alvo := Vector3.ZERO
var azimute := 0.62
var elevacao := 0.14
var distancia := 4.9
var orbitando := false


func _ready() -> void:
	var margem := MarginContainer.new()
	add_child(margem)
	margem.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	for lado in ["top", "bottom", "left", "right"]:
		margem.add_theme_constant_override("margin_" + lado, 18)
	var pagina := VBoxContainer.new()
	margem.add_child(pagina)
	pagina.add_theme_constant_override("separation", 14)
	var barra := HBoxContainer.new()
	pagina.add_child(barra)
	var marca := Label.new()
	marca.text = "EstrutEdu    /    Flambagem"
	marca.add_theme_font_size_override("font_size",24)
	marca.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	barra.add_child(marca)
	botao(barra,"Exemplo A36",exemplo)
	botao(barra,"Outros ensaios",ensaios)
	botao(barra,"Exercício",exercicio)
	botao(barra,"Exportar relatório",exportar)
	var colunas := HBoxContainer.new()
	colunas.size_flags_vertical = Control.SIZE_EXPAND_FILL
	colunas.add_theme_constant_override("separation", 20)
	pagina.add_child(colunas)
	var rolagem := ScrollContainer.new()
	rolagem.custom_minimum_size.x = 350
	rolagem.horizontal_scroll_mode = ScrollContainer.SCROLL_MODE_DISABLED
	colunas.add_child(rolagem)
	campos = VBoxContainer.new()
	campos.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	campos.add_theme_constant_override("separation", 5)
	rolagem.add_child(campos)

	var titulo := Label.new()
	titulo.text = "Propriedades"
	titulo.add_theme_font_size_override("font_size", 25)
	campos.add_child(titulo)
	secao = opcoes("Seção", ["Circular", "Retangular"])
	vinculo = opcoes("Vínculos", Fisica.NOMES)
	var grade := HBoxContainer.new()
	campos.add_child(grade)
	for i in range(4):
		var item := botao(grade, "", escolher.bind(i))
		item.custom_minimum_size.y = 32
		item.draw.connect(desenhar_vinculo.bind(item,i))
		item.toggle_mode = true
		item.tooltip_text = Fisica.NOMES[i]
		item.size_flags_horizontal = Control.SIZE_EXPAND_FILL
		escolhas.append(item)
	seletor_material = opcoes("Material", MATERIAIS.map(func(item): return item[0]))
	escala = opcoes("Escala", ["1:1", "1:10", "1:100"])
	comprimento = numero("Comprimento (m)", 0.01, 10.0, 0.01, 0.30)
	a = numero("Diâmetro (mm)", 1.0, 1000.0, 1.0, 100.0)
	medida = a.get_node("../Ajuste/Rotulo")
	b = numero("Altura da seção (mm)", 1.0, 1000.0, 1.0, 100.0)
	segunda_medida = b.get_parent()
	modulo = numero("Módulo elástico (GPa)", 167.0, 177.0, 0.01, 172.0)
	carga = numero("Carga (N)", 0.0, 1.0e8, 0.001, 1.0)
	carga.get_node("../Ajuste/Barra").drag_started.connect(pausar)
	ajuste_carga = HSlider.new()
	ajuste_carga.step = 0.001
	ajuste_carga.min_value = carga.min_value
	ajuste_carga.value_changed.connect(func(valor: float): carga.value = valor)
	campos.add_child(ajuste_carga)
	imperfeicao = numero("Imperfeição L /",100,10000,1,1000)
	exagero = numero("Ampliação visual ×",1,100,1,5)
	fator = numero("Fator de segurança", 1.0, 3.0, 0.01, 1.0)
	campos.add_child(HSeparator.new())
	resultados = Label.new()
	original.text = "Sobrepor pilar reto"
	mapa.text = "Cor por tensão axial"
	for chave in [original,mapa]:
		campos.add_child(chave)
		chave.toggled.connect(func(_ativo): atualizar())
	seletor_material.item_selected.connect(trocar_material)
	for seletor in [secao, vinculo, escala]:
		seletor.item_selected.connect(atualizar)

	var visualizacao := VBoxContainer.new()
	visualizacao.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	colunas.add_child(visualizacao)
	var vistas := HBoxContainer.new()
	visualizacao.add_child(vistas)
	exibir_apoios = CheckButton.new()
	exibir_apoios.text = "Apoios"
	exibir_apoios.button_pressed = true
	vistas.add_child(exibir_apoios)
	exibir_apoios.toggled.connect(func(ativo):
		apoios.visible = ativo
		atualizar())
	for i in range(4):
		botao(vistas, ["Frente","Lado","Topo","Iso"][i], vista.bind(i))
	var galpao := CheckButton.new()
	galpao.text = "Galpão"
	galpao.button_pressed = true
	vistas.add_child(galpao)
	criar_visualizacao(visualizacao)
	galpao.toggled.connect(func(ativo): modelo.get_parent().get_node("Cenario").visible = ativo)
	var direita := VBoxContainer.new()
	direita.custom_minimum_size.x = 310
	colunas.add_child(direita)
	direita.add_child(resumo)
	resumo.modulate = Color("#64e1cc")
	resumo.add_theme_font_size_override("font_size",19)
	direita.add_child(resultados)
	direita.add_child(HSeparator.new())
	direita.add_child(legenda)
	legenda.modulate = Color("#a4bcda")
	grafico.custom_minimum_size = Vector2(290,180)
	direita.add_child(grafico)
	grafico.razao_escolhida.connect(func(r):
		if not grafico.comparar:
			pausar()
			carga.value = r * grafico.critica)
	botao(direita,"Comparar vínculos / Ver curva",alternar)
	var rodape := HBoxContainer.new()
	pagina.add_child(rodape)
	botao(rodape,"Aplicar carga",reproduzir)
	botao(rodape,"Pausar",pausar)
	botao(rodape,"Zerar",zerar)
	ajuste_carga.drag_started.connect(pausar)
	ajuste_carga.reparent(rodape)
	ajuste_carga.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	rodape.add_child(status_carga)
	var instrucao := Label.new()
	instrucao.text = "Botão do meio: orbitar   •   Roda: zoom"
	visualizacao.add_child(instrucao)
	exemplo()


func linha(rotulo: String) -> HBoxContainer:
	var grupo := HBoxContainer.new()
	var texto := Label.new()
	texto.text = rotulo
	texto.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	grupo.add_child(texto)
	campos.add_child(grupo)
	return grupo


func opcoes(rotulo: String, itens: Array) -> OptionButton:
	var seletor := OptionButton.new()
	for item in itens:
		seletor.add_item(item)
	linha(rotulo).add_child(seletor)
	return seletor


func numero(rotulo: String, minimo: float, maximo: float, passo: float,
		inicial: float) -> SpinBox:
	var campo := SpinBox.new()
	campo.min_value = minimo
	campo.max_value = maximo
	campo.step = passo
	campo.value = inicial
	campo.custom_minimum_size.x = 142
	linha(rotulo).add_child(campo)
	Propriedade.adicionar(campo)
	campo.value_changed.connect(atualizar)
	return campo


func trocar_material(indice: int) -> void:
	var elasticidade: float = MATERIAIS[indice][1]
	modulo.set_block_signals(true)
	# Expande primeiro o extremo necessário para a faixa do novo material.
	modulo.min_value = minf(modulo.min_value, elasticidade - 5.0)
	modulo.max_value = elasticidade + 5.0
	modulo.min_value = elasticidade - 5.0
	modulo.value = elasticidade
	modulo.set_block_signals(false)
	atualizar()


func atualizar(_valor: float = 0.0) -> void:
	var circular := secao.selected == 0
	medida.text = "Diâmetro (mm)" if circular else "Base (mm)"
	segunda_medida.visible = not circular
	var multiplicador: float = ESCALAS[escala.selected]
	comprimento.set_block_signals(true)
	comprimento.max_value = 10.0 / multiplicador
	comprimento.set_block_signals(false)
	var dimensao_a := a.value / 1000.0
	var dimensao_b := b.value / 1000.0
	var largura := dimensao_a * multiplicador
	var altura_secao := dimensao_b * multiplicador
	var l := comprimento.value * multiplicador
	var geometria := Fisica.secao(circular,largura,altura_secao)
	var area: float = geometria.area
	var inercia: float = geometria.inercia
	var k: float = Fisica.K[vinculo.selected]
	var p_critica := Fisica.euler(modulo.value*1e9,inercia,l,vinculo.selected)
	var esbeltez := k * l / sqrt(inercia / area)
	carga.set_block_signals(true)
	carga.max_value = maxf(carga.min_value, MATERIAIS[seletor_material.selected][2] * 1.1e6 * area)
	carga.set_block_signals(false)
	ajuste_carga.set_block_signals(true)
	ajuste_carga.max_value = carga.max_value
	ajuste_carga.value = carga.value
	ajuste_carga.set_block_signals(false)
	var r := carga.value / p_critica
	var inicial := l / imperfeicao.value
	var flecha := Fisica.flecha(inicial,r)
	var tensao := carga.value / area / 1e6
	var limite: float = MATERIAIS[seletor_material.selected][2]
	var encurtamento := tensao * l / (1000 * modulo.value)
	var valido := r < 1 and tensao < limite and not (seletor_material.selected == 1 and tensao >= 250)
	resumo.text = "Regime elástico idealizado"
	if r >= 1:
		resumo.text = "Instabilidade de Euler"
	if seletor_material.selected == 1 and tensao >= 250:
		resumo.text = "Escoamento do A36"
	if tensao >= limite:
		resumo.text = "Limite último do cadastro"
	var amplitude := minf(flecha * exagero.value,l*0.12) / multiplicador
	if not valido:
		encurtamento = 0
		amplitude = comprimento.value * 0.12 if r >= 1 else 0.0
	var altura_atual := comprimento.value - encurtamento / multiplicador
	for i in range(4):
		escolhas[i].set_pressed_no_signal(i == vinculo.selected)
	var lateral := "%.3f mm" % (flecha*1000) if valido else "fora do modelo"
	var axial := "%.4f mm" % (encurtamento*1000) if valido else "fora do modelo"
	resultados.text = ("Pcr   %.3f N\nPcr / FS   %.3f N\nP / Pcr   %.2f %%\nTensão axial   %.3f MPa\nFlecha total   %s\nEncurtamento   %s\n\nÁrea   %.4f cm²\nI mín   %.3f mm⁴\nλ = KL / √(I/A)   %.2f\nKL = %.1f × %.4f = %.4f m\nPcr = π²EI / (KL)²\ne = %.4f mm / (1 − P/Pcr)" % [
		p_critica,p_critica/fator.value,r*100,tensao,lateral,axial,area*1e4,inercia*1e12,esbeltez,k,l,k*l,inicial*1000])
	grafico.razao = r
	grafico.inicial = inicial
	grafico.critica = p_critica
	grafico.vinculo = vinculo.selected
	grafico.queue_redraw()
	legenda.text = "P / Pcr × flecha total até 95% de Pcr\nClique na altura da carga desejada."
	if grafico.comparar:
		legenda.text = "Pcr relativa ao engaste duplo"
		for i in range(4):
			legenda.text += "\n%s   %.2f N" % [Fisica.NOMES[i],Fisica.euler(modulo.value*1e9,inercia,l,i)]
	status_carga.text = "%.2f N" % carga.value
	if not valido or flecha * exagero.value > l*0.12:
		status_carga.text += "   •   Forma ilustrativa"
	# Vinculos.AlterarEixoVertical usa dois metros por vínculo, inclusive
	# nas articulações, cujas peças avançam para dentro do pilar.
	var altura_topo := 0.0 if vinculo.selected == 1 or not apoios.visible else 2.0
	var altura_base := 2.0 if apoios.visible else 0.0
	var extensao := maxf(altura_base + comprimento.value + altura_topo, maxf(dimensao_a, dimensao_a if circular else dimensao_b))
	modelo.scale = Vector3.ONE * (2.0 / extensao)
	modelo.position.y = altura_base * modelo.scale.y
	pilar.acabamento.albedo_color = MATERIAIS[seletor_material.selected][3]
	pilar.acabamento.metallic = 0.42 if seletor_material.selected in [0,1,4] else 0.0
	pilar.acabamento.roughness = 0.38 if pilar.acabamento.metallic > 0 else 0.9
	if mapa.button_pressed:
		pilar.acabamento.albedo_color = Color("#37bfe5").lerp(Color("#ff533d"),clampf(tensao/limite,0,1))
		status_carga.text += "   •   Azul 0 → vermelho %.0f MPa" % limite
	referencia.visible = original.button_pressed
	if referencia.visible:
		referencia.atualizar(circular,dimensao_a,dimensao_b,comprimento.value,vinculo.selected,0.0)
	var topo := pilar.atualizar(circular, dimensao_a, dimensao_b, altura_atual,
		vinculo.selected, amplitude)
	var base := selecionar_apoio(bases, int(vinculo.selected == 3))
	var cabeca := selecionar_apoio(topos, -1 if vinculo.selected == 1 else int(vinculo.selected >= 2))
	var profundidade := dimensao_a if circular else dimensao_b
	var girar_pino := dimensao_a <= profundidade
	var dimensoes := Vector2(maxf(dimensao_a, profundidade), minf(dimensao_a, profundidade))
	posicionar_apoio(base, -1.0, dimensoes, girar_pino)
	if cabeca:
		posicionar_apoio(cabeca, altura_atual + 1.0, dimensoes, girar_pino)
		topo = Vector3.UP * altura_atual
	if base == bases[1]:
		girar_articulacao(base, 0.0, amplitude, altura_atual)
	if cabeca == topos[1]:
		girar_articulacao(cabeca, 1.0, amplitude, altura_atual)
	var tamanho_seta := extensao * 0.64
	var origem_seta := topo + Vector3.UP * (altura_topo + extensao * 0.025)
	ponta.position = origem_seta + Vector3.UP * tamanho_seta * 0.06
	ponta.scale = Vector3.ONE * tamanho_seta
	haste.position = origem_seta + Vector3.UP * tamanho_seta * 0.23
	haste.scale = Vector3.ONE * tamanho_seta
	forca.text = "%.2f N" % carga.value
	forca.position = haste.position + Vector3.RIGHT * extensao * 0.17
	cota.text = "L = %.4f m" % l
	cota.position = Vector3(-extensao * 0.24,comprimento.value / 2,0)
	for texto in [cota,forca]:
		texto.pixel_size = extensao * 0.0012
	var limite_superior := modelo.position.y + (origem_seta.y + tamanho_seta * 0.34) * modelo.scale.y
	alvo = Vector3.UP * limite_superior / 2.0
	posicionar_camera()


func criar_visualizacao(layout: VBoxContainer) -> void:
	painel_3d = SubViewportContainer.new()
	painel_3d.stretch = true
	painel_3d.custom_minimum_size = Vector2(250, 260)
	painel_3d.size_flags_vertical = Control.SIZE_EXPAND_FILL
	layout.add_child(painel_3d)
	painel_3d.gui_input.connect(controlar_camera)
	var viewport_3d := SubViewport.new()
	viewport_3d.own_world_3d = true
	viewport_3d.msaa_3d = Viewport.MSAA_2X
	painel_3d.add_child(viewport_3d)
	var mundo := Node3D.new()
	viewport_3d.add_child(mundo)
	var galpao := CENARIO.instantiate() as Node3D
	galpao.name = "Cenario"
	galpao.scale = Vector3.ONE * 0.48
	mundo.add_child(galpao)
	for parte in galpao.find_children("*", "MeshInstance3D"):
		# A luz de ensaio ilumina o pilar mesmo sob a cobertura.
		parte.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
		if parte.name in [&"PISO", &"PAREDES"]:
			var concreto := parte.mesh.surface_get_material(0).duplicate() as StandardMaterial3D
			concreto.albedo_color = Color("#777d85")
			concreto.texture_filter = BaseMaterial3D.TEXTURE_FILTER_LINEAR_WITH_MIPMAPS_ANISOTROPIC
			parte.set_surface_override_material(0, concreto)
	var ambiente := WorldEnvironment.new()
	ambiente.environment = Environment.new()
	ambiente.environment.background_mode = Environment.BG_COLOR
	ambiente.environment.background_color = Color("#111e30")
	ambiente.environment.ambient_light_source = Environment.AMBIENT_SOURCE_COLOR
	ambiente.environment.ambient_light_color = Color("#b7cbe7")
	ambiente.environment.ambient_light_energy = 0.48
	mundo.add_child(ambiente)
	var luz := DirectionalLight3D.new()
	luz.rotation_degrees = Vector3(-52, -32, 0)
	luz.light_energy = 0.68
	luz.shadow_enabled = true
	luz.directional_shadow_max_distance = 28.0
	mundo.add_child(luz)

	modelo = Node3D.new()
	mundo.add_child(modelo)
	pilar = Pilar.new()
	modelo.add_child(pilar)
	modelo.add_child(referencia)
	referencia.acabamento.transparency = BaseMaterial3D.TRANSPARENCY_ALPHA
	referencia.acabamento.albedo_color = Color(0.3,1,0.9,0.32)
	for texto in [cota,forca]:
		modelo.add_child(texto)
		texto.billboard = BaseMaterial3D.BILLBOARD_ENABLED
		texto.font_size = 32
		texto.no_depth_test = true
	apoios = APOIOS.instantiate()
	modelo.add_child(apoios)
	bases = [
		apoios.get_node("VINCULO_ENGASTADO_BASE"),
		apoios.get_node("VINCULO_ARTICULADO_BASE"),
	]
	topos = [
		apoios.get_node("VINCULO_ENGASTADO_TOPO"),
		apoios.get_node("VINCULO_ARTICULADO_TOPO"),
	]
	for articulacao in [bases[1],topos[1]]:
		var metal := ShaderMaterial.new()
		metal.shader = preload("res://componentes/articulacao.gdshader")
		metal.set_shader_parameter("pino",1.25 if articulacao == bases[1] else -1.25)
		for indice in range(articulacao.mesh.get_surface_count()):
			var acabamento := articulacao.mesh.surface_get_material(indice) as StandardMaterial3D
			if acabamento.resource_name == "METAL":
				metal.set_shader_parameter("metal",acabamento.albedo_color)
				articulacao.set_surface_override_material(indice,metal)
	var cilindro := CylinderMesh.new()
	cilindro.top_radius = 0.016
	cilindro.bottom_radius = 0.016
	cilindro.height = 0.22
	haste = objeto(cilindro, Color("#ff784d"))
	var cone := CylinderMesh.new()
	cone.top_radius = 0.047
	cone.bottom_radius = 0.0
	cone.height = 0.12
	ponta = objeto(cone, Color("#ff784d"))
	camera = Camera3D.new()
	camera.fov = 43.0
	mundo.add_child(camera)
	camera.make_current()


func objeto(geometria: PrimitiveMesh, cor: Color) -> MeshInstance3D:
	var instancia := MeshInstance3D.new()
	var acabamento := StandardMaterial3D.new()
	acabamento.albedo_color = cor
	geometria.material = acabamento
	instancia.mesh = geometria
	modelo.add_child(instancia)
	return instancia


func selecionar_apoio(opcoes_apoio: Array[MeshInstance3D], indice: int) -> MeshInstance3D:
	for i in range(opcoes_apoio.size()):
		opcoes_apoio[i].visible = i == indice
	return opcoes_apoio[indice] if indice >= 0 else null


func posicionar_apoio(apoio: MeshInstance3D, y: float, dimensoes: Vector2, girar_pino: bool) -> void:
	# O GLB já converte o eixo vertical do Blender para Y.
	apoio.position = Vector3.UP * y
	apoio.rotation.y = PI / 2.0 if girar_pino else 0.0
	# Os pesos do Unity vão de 0 a 100 e os do Godot de 0 a 1.
	for i in range(apoio.get_blend_shape_count()):
		var dimensao := dimensoes.x if apoio.mesh.get_blend_shape_name(i) == &"X" else dimensoes.y
		apoio.set_blend_shape_value(i, dimensao / 2.0)


func girar_articulacao(apoio: MeshInstance3D, t: float, amplitude: float, altura: float) -> void:
	var passo := 0.0001
	var inclinacao := (Fisica.modo(t+passo,vinculo.selected) - Fisica.modo(t-passo,vinculo.selected)) / (2*passo)
	for i in range(apoio.mesh.get_surface_count()):
		var metal := apoio.get_surface_override_material(i) as ShaderMaterial
		if metal:
			metal.set_shader_parameter("angulo",atan(inclinacao*amplitude/altura))


func selecionar_na_cena(pixel: Vector2) -> void:
	var origem := camera.project_ray_origin(pixel)
	var direcao := camera.project_ray_normal(pixel)
	var menor := INF
	var selecionado: MeshInstance3D
	for parte in bases + topos + [pilar, haste, ponta]:
		if not parte.is_visible_in_tree():
			continue
		var local: Transform3D = parte.global_transform.affine_inverse()
		var colisao = parte.get_aabb().intersects_ray(local * origem, local.basis * direcao)
		if colisao != null:
			var d := origem.distance_to(parte.global_transform * colisao)
			if d < menor:
				menor = d
				selecionado = parte
	if selecionado == pilar:
		comprimento.get_line_edit().grab_focus()
	elif selecionado in [haste, ponta]:
		carga.get_line_edit().grab_focus()
	elif selecionado:
		vinculo.show_popup()


func controlar_camera(evento: InputEvent) -> void:
	if evento is InputEventMouseButton:
		match evento.button_index:
			MOUSE_BUTTON_LEFT:
				if evento.pressed:
					selecionar_na_cena(evento.position)
			MOUSE_BUTTON_MIDDLE:
				orbitando = evento.pressed
			MOUSE_BUTTON_WHEEL_UP:
				if evento.pressed:
					distancia = maxf(1.4, distancia * 0.9)
			MOUSE_BUTTON_WHEEL_DOWN:
				if evento.pressed:
					distancia = minf(24.0, distancia / 0.9)
		posicionar_camera()
	elif evento is InputEventMouseMotion and orbitando:
		orbitando = (evento.button_mask & MOUSE_BUTTON_MASK_MIDDLE) != 0
		if orbitando:
			azimute -= evento.relative.x * 0.008
			elevacao = clampf(elevacao + evento.relative.y * 0.008, -1.3, 1.3)
			posicionar_camera()


func posicionar_camera() -> void:
	var direcao := Vector3(sin(azimute) * cos(elevacao), sin(elevacao),
		cos(azimute) * cos(elevacao))
	camera.position = alvo + distancia * direcao
	camera.position.y = maxf(camera.position.y, 0.18)
	camera.look_at(alvo)


func botao(pai: Node, texto: String, acao: Callable) -> Button:
	var controle := Button.new()
	controle.text = texto
	controle.pressed.connect(acao)
	pai.add_child(controle)
	return controle


func desenhar_vinculo(item: Button, indice: int) -> void:
	var cor := Color("#64e1cc") if item.button_pressed else Color("#c1cede")
	var centro := item.size / 2
	var esquerda := centro - Vector2(20,0)
	var direita := centro + Vector2(20,0)
	item.draw_line(esquerda,direita,cor,2)
	if indice == 3:
		item.draw_circle(esquerda,5,cor)
	else:
		item.draw_rect(Rect2(esquerda-Vector2(3,9),Vector2(6,18)),cor)
	if indice == 0:
		item.draw_rect(Rect2(direita-Vector2(3,9),Vector2(6,18)),cor)
	elif indice >= 2:
		item.draw_circle(direita,5,cor)


func escolher(indice: int) -> void:
	vinculo.select(indice)
	atualizar()


func exemplo() -> void:
	pausar()
	original.button_pressed = false
	mapa.button_pressed = false
	grafico.comparar = false
	secao.select(0)
	escala.select(0)
	seletor_material.select(1)
	comprimento.value = 3
	a.value = 100
	b.value = 100
	escolher(3)
	trocar_material(1)
	imperfeicao.value = 1000
	exagero.value = 5
	fator.value = 1
	carga.value = 500000
	atualizar()


func alternar() -> void:
	grafico.comparar = not grafico.comparar
	atualizar()


func vista(indice: int) -> void:
	azimute = [0.0,PI/2,0.0,PI/4][indice]
	elevacao = [0.0,0.0,PI/2-0.001,atan(1/sqrt(2.0))][indice]
	distancia = 4.9
	posicionar_camera()


func pausar() -> void:
	if animacao and animacao.is_valid():
		animacao.kill()


func zerar() -> void:
	pausar()
	carga.value = 0


func reproduzir() -> void:
	pausar()
	var fim := minf(carga.max_value,grafico.critica*1.05)
	if carga.value >= fim:
		carga.value = 0
	animacao = create_tween()
	animacao.tween_property(carga,"value",fim,6.0)


func ensaios() -> void:
	pausar()
	var janela := Ensaios.new()
	add_child(janela)
	janela.abrir(modulo.value, comprimento.value * ESCALAS[escala.selected],
		a.value * ESCALAS[escala.selected], b.value * ESCALAS[escala.selected], secao.selected,
		carga.value, MATERIAIS[seletor_material.selected][3], seletor_material.text)


func exercicio() -> void:
	pausar()
	var janela := AcceptDialog.new()
	add_child(janela)
	janela.title = "Exercício de Euler"
	janela.dialog_text = "Com E, I e L constantes, quanto vale Pcr ao trocar duas articulações por dois engastes?"
	janela.get_ok_button().text = "Fechar"
	janela.add_button("Ver solução",true,"solucao")
	janela.custom_action.connect(func(_acao):
		janela.dialog_text = "Pcr é proporcional a 1/K². Ao reduzir K de 1 para 0,5, a carga crítica quadruplica.")
	janela.close_requested.connect(janela.queue_free)
	janela.confirmed.connect(janela.queue_free)
	janela.popup_centered()


func exportar() -> void:
	pausar()
	var nome := "EstrutEdu-%d.txt" % Time.get_ticks_msec()
	var dimensoes := "Ø %.1f mm" % a.value if secao.selected == 0 else "%.1f × %.1f mm" % [a.value,b.value]
	var texto := "EstrutEdu — Flambagem\n%s | E %.2f GPa\n%s | %s | Escala %s\n%s | FS %.2f\nL %.4f m | P %.3f N\n%s\n%s\n" % [
		seletor_material.text,modulo.value,secao.text,dimensoes,escala.text,vinculo.text,fator.value,
		comprimento.value*ESCALAS[escala.selected],carga.value,resumo.text,resultados.text]
	if OS.has_feature("web"):
		JavaScriptBridge.download_buffer(texto.to_utf8_buffer(),nome,"text/plain")
		return
	var destino := FileDialog.new()
	add_child(destino)
	destino.access = FileDialog.ACCESS_FILESYSTEM
	destino.file_mode = FileDialog.FILE_MODE_SAVE_FILE
	destino.current_dir = OS.get_system_dir(OS.SYSTEM_DIR_DOCUMENTS)
	destino.current_file = nome
	destino.file_selected.connect(func(caminho):
		var arquivo := FileAccess.open(caminho,FileAccess.WRITE)
		if arquivo:
			arquivo.store_string(texto)
			arquivo.close()
			status_carga.text = "Relatório salvo em " + caminho.get_file()
		else:
			status_carga.text = "Falha ao salvar o relatório"
		destino.queue_free())
	destino.canceled.connect(destino.queue_free)
	destino.popup_centered_ratio(0.65)
