shader_type spatial;
render_mode specular_disabled;
uniform sampler2D instalados : filter_nearest, repeat_disable;
uniform vec3 limites;
varying vec2 ponto;
varying float neblina;

void vertex() {
    // Cada peça da copa usa a mesma distância da raiz, inclusive na troca de LOD.
    float d = distance(CAMERA_POSITION_WORLD.xz, INSTANCE_CUSTOM.xy);
    float fim = limites[int(INSTANCE_CUSTOM.z)];
    if (d > fim) {
        POSITION = vec4(2.0,2.0,2.0,1.0);
    } else {
        vec4 mundo = MODEL_MATRIX * vec4(VERTEX,1.0);
        if (INSTANCE_CUSTOM.w > 0.5) {
            float brisa = sin(TIME*1.7 + dot(INSTANCE_CUSTOM.xy,vec2(0.24,0.17)));
            float peso = INSTANCE_CUSTOM.z > 1.5 ? VERTEX.y+0.5 : 1.0;
            mundo.x += 0.08 * peso * brisa;
        }
        ponto = mundo.xz * vec2(1.0,-1.0);
        POSITION = PROJECTION_MATRIX * VIEW_MATRIX * mundo;
    }
    neblina = smoothstep(0.82*fim,fim,d);
}

void fragment() {
    // A malha completa assume cada coluna assim que sua seção é instalada.
    if (texture(instalados,ponto/1024.0).r > 0.5) discard;
    ALBEDO = COLOR.rgb * (1.0-neblina);
    EMISSION = vec3(0.74,0.886,0.93)*neblina;
    ROUGHNESS = 1.0;
}
