extends Control

signal razao_escolhida(valor: float)
const Fisica = preload("res://engenharia/flambagem.gd")
var razao := 0.0
var inicial := 0.0
var critica := 0.0
var comparar := false
var vinculo := 0


func _gui_input(evento: InputEvent) -> void:
	if evento is InputEventMouseButton and evento.pressed and evento.button_index == MOUSE_BUTTON_LEFT:
		var fracao := clampf((size.y - 28 - evento.position.y) / (size.y - 48), 0, 1)
		razao_escolhida.emit(fracao)


func _draw() -> void:
	var origem := Vector2(45, size.y - 28)
	var largura := size.x - 60
	var altura := size.y - 48
	var fonte := get_theme_default_font()
	var cor := Color("#64e1cc")
	for i in range(5):
		var y := origem.y - altura * i / 4
		draw_line(Vector2(45,y), Vector2(size.x-15,y), Color("#35445b"))
		draw_string(fonte, Vector2(1,y+4), "%d%%" % (i*25), HORIZONTAL_ALIGNMENT_LEFT, -1, 12)
	if comparar:
		var valores := PackedFloat64Array()
		for k in Fisica.K:
			valores.append(critica * pow(Fisica.K[vinculo] / k, 2))
		for i in range(4):
			var x := origem.x + largura * (i+0.5) / 4
			var h := altura * valores[i] / valores[0]
			draw_rect(Rect2(x-12,origem.y-h,24,h), cor if i == vinculo else Color("#7e99bd"))
			var modo := PackedVector2Array()
			for passo in range(31):
				var t := passo / 30.0
				modo.append(Vector2(x-7 + 14 * Fisica.modo(t,i), origem.y-3-t*(altura-6)))
			draw_polyline(modo,Color("#ffb46e"),3,true)
			draw_string(fonte, Vector2(x-22,origem.y+18), "K %.1f" % Fisica.K[i], HORIZONTAL_ALIGNMENT_LEFT,-1,12)
		return
	var pontos := PackedVector2Array()
	for i in range(101):
		var r := 0.95*i/100
		pontos.append(origem + Vector2(largura * Fisica.flecha(inicial,r) / (20*inicial), -altura*r))
	draw_polyline(pontos, cor, 2.5, true)
	var atual := clampf(razao,0,1)
	var ponto := origem + Vector2(largura/(20*maxf(0.05,1-atual)), -altura*atual)
	draw_line(Vector2(45,ponto.y), Vector2(size.x-15,ponto.y), Color("#ffac67"))
	draw_circle(ponto,5,Color("#ffac67"))
	draw_string(fonte, Vector2(45,size.y-6), "0", HORIZONTAL_ALIGNMENT_LEFT,-1,13)
	draw_string(fonte, Vector2(45,size.y-6), "%.3f mm" % (20*inicial*1000), HORIZONTAL_ALIGNMENT_RIGHT,largura,13)
