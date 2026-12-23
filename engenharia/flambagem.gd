extends RefCounted

const K := [0.5, 2.0, 0.7, 1.0]
const NOMES := ["Engastado–engastado", "Engastado–livre", "Engastado–articulado", "Articulado–articulado"]


static func secao(circular: bool, a: float, b: float) -> Dictionary:
	if circular:
		return {"area": PI * a * a / 4, "inercia": PI * pow(a, 4) / 64}
	return {"area": a * b, "inercia": a * b * pow(minf(a, b), 2) / 12}


static func euler(e: float, inercia: float, comprimento: float, vinculo: int) -> float:
	return PI * PI * e * inercia / pow(K[vinculo] * comprimento, 2)


# Imperfeição inicial no primeiro modo. O domínio elástico termina em Pcr.
static func flecha(inicial: float, razao: float) -> float:
	return inicial / (1.0 - razao) if razao < 1.0 else INF


static func modo(t: float, vinculo: int) -> float:
	match vinculo:
		0:
			return (1.0 - cos(TAU * t)) / 2.0
		1:
			return 1.0 - cos(PI * t / 2.0)
		2:
			# Primeira raiz não nula de tan(q) = q.
			var q := 4.4934094579
			return (sin(q*t) + q*(1.0 - t - cos(q*t))) / (2.0 * (q - atan(q)))
		_:
			return sin(PI * t)
