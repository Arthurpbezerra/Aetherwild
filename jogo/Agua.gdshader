shader_type spatial;
render_mode cull_disabled, blend_mix, specular_disabled;
uniform bool distante = false;
uniform sampler2D instalados : filter_nearest, repeat_disable;
uniform float opacidade = 1.0;
varying vec3 ponto;
varying float topo;
varying vec2 normal_plana;

void vertex() {
    ponto = (MODEL_MATRIX * vec4(VERTEX,1.0)).xyz;
    topo = abs(NORMAL.y);
    normal_plana = NORMAL.xz;
}

void fragment() {
    // A lâmina permanece na altura física, inclusive junto às margens.
    vec2 p = ponto.xz;
    // Nas quedas, consultar a célula alta que é dona da face.
    vec2 dono = (p - normal_plana * 0.01) * vec2(1.0,-1.0);
    if (distante && texture(instalados,dono/1024.0).r > 0.5) discard;
    float distancia = distance(p,CAMERA_POSITION_WORLD.xz);
    float longe = smoothstep(22.0,40.0,distancia);
    float detalhe = (1.0-smoothstep(25.0,105.0,distancia))*(1.0-smoothstep(0.2,1.0,length(fwidth(p))));
    float fluxo = sin(dot(p, vec2(0.91, 1.37)) - TIME * 0.83);
    float a = dot(p, vec2(2.2, 4.7)) + TIME * 1.4 + fluxo;
    float b = dot(p, vec2(-1.3, 6.1)) - TIME + fluxo * 0.55;
    float onda = mix(sin(ponto.y * 5.0 + TIME * 2.0 + fluxo), sin(a) + sin(b), topo);
    float brilho = smoothstep(1.67, 1.99, onda)*detalhe;
    float reflexo = pow(clamp(1.0 - abs(dot(NORMAL, VIEW)), 0.0, 1.0), 3.0);
    vec3 tom = mix(COLOR.rgb,vec3(0.04,0.53,0.69),longe) + vec3(0.012, 0.035, 0.024) * (fluxo + onda)*detalhe;
    ALBEDO = mix(tom, vec3(0.64, 0.91, 0.98), reflexo);
    EMISSION = vec3(0.25, 0.41, 0.45) * brilho;
    ALPHA = opacidade * mix(0.48 + reflexo * 0.32 + brilho * 0.15,1.0,longe);
}
