extends AcceptDialog

const Fisica = preload("res://engenharia/flambagem.gd")
const Axial = preload("res://experimentos/axial.tscn")
const Propriedade = preload("res://interface/propriedade.gd")
var cena := Axial.instantiate()
var visualizacao := VBoxContainer.new()
var controles := VBoxContainer.new()
var cor_barra: Color
var material_atual := Label.new()
var escala_visual := Label.new()
var sentido := Label.new()
var ajuste := HSlider.new()
var animacao: Tween
var ganho := 1.0
var tipo := OptionButton.new()
var secao := OptionButton.new()
var painel := VBoxContainer.new()
var saida := Label.new()
var campos: Array[SpinBox] = []


func abrir(e: float, l: float, a: float, b: float, forma: int,
		forca: float = 1000, cor: Color = Color("#90d6ef"), nome: String = "Barra") -> void:
	title = "Ensaios elásticos • barra prismática"
	cor_barra = cor
	var colunas := HBoxContainer.new()
	colunas.add_theme_constant_override("separation", 24)
	add_child(colunas)
	painel.custom_minimum_size.x = 400
	painel.add_theme_constant_override("separation", 6)
	colunas.add_child(painel)
	colunas.add_child(visualizacao)
	visualizacao.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	visualizacao.add_child(sentido)
	sentido.add_theme_font_size_override("font_size", 20)
	visualizacao.add_child(cena)
	var dica := Label.new()
	dica.text = "Arraste para girar  •  Roda para zoom  •  Clique duplo para voltar"
	dica.add_theme_font_size_override("font_size", 14)
	visualizacao.add_child(dica)
	material_atual.text = nome
	material_atual.modulate = Color("#a4bcda")
	painel.add_child(material_atual)
	for item in ["Tração", "Compressão axial", "Flexão em balanço", "Torção circular"]:
		tipo.add_item(item)
	painel.add_child(tipo)
	secao.add_item("Circular")
	secao.add_item("Retangular")
	secao.select(forma)
	painel.add_child(secao)
	campo("Comprimento (m)", l, 10)
	campo("Diâmetro / base (mm)", a, 1000)
	campo("Altura (mm)", b, 1000)
	campo("E (GPa)", e, 300)
	campo("G (GPa)", 77, 150)
	campo("Força (N)", forca)
	campo("Torque (N·m)", 100, 1000)
	campo("Força na ponta (N)", 1000, 10000)
	painel.add_child(controles)
	ajuste.min_value = 0
	ajuste.max_value = clampf(forca * 2, 1000, campos[5].max_value)
	ajuste.step = 0.0001
	var inicial := Fisica.secao(forma == 0, a / 1000, b / 1000)
	ganho = clampf(0.20 * e * 1e9 * inicial.area / ajuste.max_value, 1, 1e7)
	ajuste.value_changed.connect(func(valor):
		pausar()
		campos[5].value = valor)
	controles.add_child(ajuste)
	var botoes := HBoxContainer.new()
	controles.add_child(botoes)
	for texto in ["Carregar", "Pausar", "Zerar"]:
		var botao := Button.new()
		botao.text = texto
		botao.size_flags_horizontal = Control.SIZE_EXPAND_FILL
		botao.pressed.connect(controlar.bind(texto))
		botoes.add_child(botao)
	painel.add_child(HSeparator.new())
	painel.add_child(saida)
	saida.size.x = 395
	saida.autowrap_mode = TextServer.AUTOWRAP_WORD_SMART
	painel.add_child(escala_visual)
	escala_visual.size.x = 395
	escala_visual.autowrap_mode = TextServer.AUTOWRAP_WORD_SMART
	escala_visual.modulate = Color("#a4bcda")
	tipo.item_selected.connect(func(_indice): pausar())
	tipo.item_selected.connect(calcular)
	secao.item_selected.connect(calcular)
	confirmed.connect(queue_free)
	close_requested.connect(queue_free)
	calcular()
	popup_centered(Vector2i(1020,670))


func campo(nome: String, valor: float, teto: float = 0.0) -> void:
	var linha := HBoxContainer.new()
	painel.add_child(linha)
	var texto := Label.new()
	texto.text = nome
	texto.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	linha.add_child(texto)
	var entrada := SpinBox.new()
	entrada.min_value = 0.0 if campos.size() in [5,6,7] else 0.0001
	entrada.max_value = 1e8
	entrada.step = 0.0001
	entrada.value = valor
	entrada.custom_minimum_size.x = 185
	entrada.value_changed.connect(calcular)
	linha.add_child(entrada)
	if teto > 0:
		Propriedade.adicionar(entrada, teto)
	campos.append(entrada)


func calcular(_valor: float = 0) -> void:
	var axial := tipo.selected < 2
	visualizacao.visible = axial
	controles.visible = axial
	escala_visual.visible = axial
	var torcao := tipo.selected == 3
	var circular := torcao or secao.selected == 0
	secao.visible = not torcao
	campos[2].get_parent().visible = not circular
	campos[3].get_parent().visible = not torcao
	campos[4].get_parent().visible = torcao
	campos[5].get_parent().visible = axial
	campos[6].get_parent().visible = torcao
	campos[7].get_parent().visible = tipo.selected == 2
	var l := campos[0].value
	var a := campos[1].value / 1000
	var b := campos[2].value / 1000
	var e := campos[3].value * 1e9
	var g := campos[4].value * 1e9
	var p := campos[5].value if axial else campos[7].value
	var torque := campos[6].value
	var geometria := Fisica.secao(circular,a,b)
	match tipo.selected:
		0,1:
			var tensao: float = p / geometria.area * (1 if tipo.selected == 0 else -1)
			var deformacao := tensao / e
			var variacao := l * deformacao
			ajuste.max_value = maxf(ajuste.max_value,p)
			var visual := clampf(deformacao * ganho, -0.24, 0.24)
			var tracao := tipo.selected == 0
			sentido.text = "Tração  •  Alongamento" if tracao else "Compressão  •  Encurtamento"
			sentido.modulate = Color("#53ead2") if tracao else Color("#ff985f")
			cena.atualizar(tracao,circular,a,b,l,visual,p > 0,cor_barra)
			ajuste.set_value_no_signal(p)
			saida.text = ("Área   %.4f mm²\nσ = P/A   %+.5f MPa\nε = σ/E   %+.3f µm/m\nΔL = PL/(EA)   %+.5f mm" % [
				geometria.area*1e6,tensao/1e6,deformacao*1e6,variacao*1000])
			if absf(deformacao) < 0.01:
				saida.text += "\nComprimento final   %.6f m" % (l+variacao)
			else:
				saida.text += "\nDeformação ≥ 1% • confira a hipótese elástica."
			escala_visual.text = "Modelo elástico axial • seção ilustrativa\nTraços laterais marcam o comprimento inicial.\nAmpliação longitudinal ×%.1f" % ganho
			if absf(deformacao*ganho) > 0.24:
				escala_visual.text += " (vista limitada a 24%)"
		2:
			var inercia: float = geometria.inercia if circular else a*pow(b,3)/12
			saida.text = "Força na ponta livre\nδ = PL³/(3EI)   %.5f mm\nσ máx = PLc/I   %.5f MPa" % [
				p*pow(l,3)/(3*e*inercia)*1000,p*l*(a if circular else b)/(2*inercia*1e6)]
		3:
			var polar := PI*pow(a,4)/32
			saida.text = "θ = TL/(GJ)   %.5f°\nτ máx = Tr/J   %.5f MPa" % [
				rad_to_deg(torque*l/(g*polar)),torque*a/(2*polar*1e6)]


func pausar() -> void:
	if animacao and animacao.is_valid():
		animacao.kill()


func controlar(acao: String) -> void:
	pausar()
	if acao == "Zerar":
		campos[5].value = 0
	elif acao == "Carregar":
		if campos[5].value >= ajuste.max_value:
			campos[5].value = 0
		animacao = create_tween()
		animacao.tween_property(campos[5], "value", ajuste.max_value, 5.0)

