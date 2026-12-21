shader_type spatial;
render_mode unshaded;

uniform vec3 pe_d;
uniform vec3 pe_e;
uniform float quadril;
uniform bool modelo_d = false;

void vertex() {
    // A barra acompanha o pé, a cintura acompanha o peito.
    if (modelo_d) {
        // Distribuir a passada por toda a perna e flexionar o joelho no retorno.
        float peso = clamp((14.0 - VERTEX.y) / 8.0, 0.0, 1.0);
        vec3 delta = VERTEX.x < 32.0 ? pe_d : pe_e;
        VERTEX.z += 2.4 * delta.y * peso * (1.0 - peso);
        VERTEX += 2.0 * mix(vec3(0.0, quadril, 0.0), delta, peso);
    } else {
        float barra = clamp(1.0 - VERTEX.y / 3.0, 0.0, 1.0);
        vec3 passo = VERTEX.x < 5.0 ? pe_d : pe_e;
        VERTEX += mix(vec3(0.0, quadril, 0.0), passo, barra);
    }
}

void fragment() {
    ALBEDO = COLOR.rgb;
}
