shader_type spatial;
render_mode world_vertex_coords, specular_disabled;

uniform bool planta = false;
uniform bool horizonte = false;
varying float afastamento;

void vertex() {
    // A altura relativa mantém a raiz do modelo .vox imóvel.
    float peso = planta ? smoothstep(0.12, 1.4, VERTEX.y - MODEL_MATRIX[3].y) : step(0.75, COLOR.a);
    afastamento = 0.0;
    if (horizonte && (planta || COLOR.a > 0.25)) {
        afastamento = smoothstep(35.0, 46.0, distance(VERTEX.xz, MAIN_CAM_INV_VIEW_MATRIX[3].xz));
    }
    if (peso > 0.0) {
        float fase = dot(VERTEX.xz, vec2(0.48, 0.23)) - TIME * 1.6;
        float rajada = sin(fase + 0.33 * VERTEX.y) + 0.32 * sin(fase * 1.7 - TIME);
        VERTEX.xz += peso * rajada * vec2(0.048, 0.019);
    }
}

void fragment() {
    // Dissolver a vegetação antes da troca de seção sem ordenar transparências.
    if (afastamento > 0.0 && afastamento >= fract(52.982 * fract(dot(FRAGCOORD.xy, vec2(0.06711,0.00584))))) {
        discard;
    }
    ALBEDO = COLOR.rgb;
    ROUGHNESS = 1.0;
}
