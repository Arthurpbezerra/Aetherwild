shader_type spatial;
render_mode cull_disabled, blend_mix, specular_disabled;
uniform float opacidade = 1.0;
varying vec2 lago;

void vertex() {
    lago = (MODEL_MATRIX * vec4(VERTEX,1.0)).xz;
}

void fragment() {
    vec2 p = lago;
    float onda = sin(p.x*2.4+p.y*4.7+TIME*1.4) + sin(p.y*6.2-p.x*1.1-TIME);
    float brilho = smoothstep(1.78,2.0,onda);
    float reflexo = pow(1.0-abs(dot(NORMAL,VIEW)),3.0);
    ALBEDO = mix(COLOR.rgb,vec3(0.64,0.91,0.98),reflexo);
    EMISSION = vec3(0.48,0.78,0.82)*brilho*0.55;
    ALPHA = opacidade*(0.48 + reflexo*0.32 + brilho*0.15);
}
