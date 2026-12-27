shader_type spatial;
render_mode world_vertex_coords, specular_disabled;

uniform bool planta = false;


void vertex() {
    // A altura relativa mantém a raiz do modelo .vox imóvel.
    float peso = planta ? smoothstep(0.12, 1.4, VERTEX.y - MODEL_MATRIX[3].y) : step(0.75, COLOR.a);
    if (peso > 0.0) {
        float fase = dot(VERTEX.xz, vec2(0.48, 0.23)) - TIME * 1.6;
        float rajada = sin(fase + 0.33 * VERTEX.y) + 0.32 * sin(fase * 1.7 - TIME);
        VERTEX.xz += peso * rajada * vec2(0.048, 0.019);
    }
}

void fragment() {
    ALBEDO = COLOR.rgb;
    ROUGHNESS = 1.0;
}
