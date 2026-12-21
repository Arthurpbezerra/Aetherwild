shader_type spatial;
render_mode unshaded;

uniform vec3 pe_d;
uniform vec3 pe_e;
uniform float quadril;
uniform vec3 passo; // ângulos das botas e peso da caminhada
uniform float cintura = 14.0;
uniform bool modelo_d = false;

void vertex() {
    // A barra acompanha o pé, a cintura acompanha o peito.
    if (modelo_d) {
        // Distribuir a passada por toda a perna e flexionar o joelho no retorno.
        float peso = clamp((cintura - VERTEX.y) / (cintura - 6.0), 0.0, 1.0);
        vec3 delta = VERTEX.x < 32.0 ? pe_d : pe_e;
        float angulo = VERTEX.x < 32.0 ? passo.x : passo.y;
        float dobra = mix(4.0 * peso * (1.0 - peso), 1.0 - abs(2.0 * peso - 1.0), passo.z);
        float giro = angulo * peso * peso;
        float profundidade = VERTEX.z + 32.0;
        VERTEX.y -= sin(giro) * profundidade;
        VERTEX.z += (cos(giro) - 1.0) * profundidade;
        VERTEX.z += mix(0.60, 0.95, passo.z) * delta.y * dobra;
        VERTEX += 2.0 * mix(vec3(0.0, quadril, 0.0), delta, peso);
    } else {
        float barra = clamp(1.0 - VERTEX.y / 3.0, 0.0, 1.0);
        vec3 legado = VERTEX.x < 5.0 ? pe_d : pe_e;
        VERTEX += mix(vec3(0.0, quadril, 0.0), legado, barra);
    }
}

void fragment() {
    ALBEDO = COLOR.rgb;
}
