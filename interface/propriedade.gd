extends RefCounted


static func adicionar(campo: SpinBox, teto: float = 0.0) -> HSlider:
	var linha := campo.get_parent()
	var rotulo := linha.get_child(0) as Label
	rotulo.name = "Rotulo"
	var coluna := VBoxContainer.new()
	coluna.name = "Ajuste"
	coluna.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	coluna.add_theme_constant_override("separation", 0)
	linha.add_child(coluna)
	linha.move_child(coluna, 0)
	rotulo.reparent(coluna)
	var barra := HSlider.new()
	barra.name = "Barra"
	barra.scrollable = false
	coluna.add_child(barra)
	if teto <= 0:
		# Os limites de comprimento e módulo mudam com a escala e o material.
		campo.share(barra)
	else:
		# Nos ensaios, a digitação aceita valores além da faixa inicial da barra.
		barra.min_value = campo.min_value
		barra.max_value = maxf(teto, campo.value)
		barra.step = campo.step
		barra.value = campo.value
		barra.value_changed.connect(func(valor: float): campo.value = valor)
		campo.value_changed.connect(func(valor: float):
			barra.max_value = maxf(barra.max_value, valor)
			barra.set_value_no_signal(valor))
	return barra
