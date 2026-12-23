shader_type spatial;

// Os pinos de APOIOS.blend estão a ±1,25 do pivô local.
// Só a ponta voltada para o pilar acompanha a tangente.
uniform float pino;
uniform float angulo;
uniform vec4 metal : source_color;

void vertex() {
	if (VERTEX.y * sign(pino) > abs(pino) + 0.04) {
		float c = cos(angulo);
		float s = sin(angulo);
		mat2 giro = mat2(vec2(c, s), vec2(-s, c));
		VERTEX.yz = giro * vec2(VERTEX.y - pino, VERTEX.z) + vec2(pino, 0.0);
		NORMAL.yz = giro * NORMAL.yz;
	}
}

void fragment() {
	ALBEDO = metal.rgb;
	ROUGHNESS = 0.5;
}
