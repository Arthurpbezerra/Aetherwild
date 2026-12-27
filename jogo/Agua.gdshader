shader_type spatial;
render_mode cull_disabled, blend_mix, specular_disabled;
uniform float opacidade = 1.0;
varying vec3 ponto;
varying float topo;

void vertex() {
    ponto = (MODEL_MATRIX * vec4(VERTEX,1.0)).xyz;
    topo = abs(NORMAL.y);
}

void fragment() {
    // A lâmina permanece na altura física, inclusive junto às margens.
    vec2 p = ponto.xz;
    float fluxo = sin(dot(p, vec2(0.91, 1.37)) - TIME * 0.83);
    float a = dot(p, vec2(2.2, 4.7)) + TIME * 1.4 + fluxo;
    float b = dot(p, vec2(-1.3, 6.1)) - TIME + fluxo * 0.55;
    float onda = mix(sin(ponto.y * 5.0 + TIME * 2.0 + fluxo), sin(a) + sin(b), topo);
    float brilho = smoothstep(1.67, 1.99, onda);
    float reflexo = pow(clamp(1.0 - abs(dot(NORMAL, VIEW)), 0.0, 1.0), 3.0);
    vec3 tom = COLOR.rgb + vec3(0.012, 0.035, 0.024) * (fluxo + onda);
    ALBEDO = mix(tom, vec3(0.64, 0.91, 0.98), reflexo);
    EMISSION = vec3(0.25, 0.41, 0.45) * brilho;
    ALPHA = opacidade * (0.48 + reflexo * 0.32 + brilho * 0.15);
}
