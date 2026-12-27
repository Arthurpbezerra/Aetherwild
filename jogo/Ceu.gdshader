shader_type sky;

float massa(vec2 p) {
    vec2 cel = floor(p);
    vec2 f = fract(p) - 0.5;
    float h = fract(sin(dot(cel, vec2(49.3, 87.1))) * 1643.71);
    vec2 d = abs(f + (h-0.5)*0.21);
    return max(d.x, d.y) + 0.16 * d.y - h*0.32;
}

void sky() {
    float altura = max(EYEDIR.y, 0.0);
    vec3 horizonte = vec3(0.74, 0.886, 0.93);
    vec3 cor = mix(horizonte, vec3(0.16,0.52,0.84), smoothstep(0.0,0.85,altura));
    if (altura > 0.055) {
        vec2 p = floor(EYEDIR.xz / altura * vec2(8.0,12.0)) / 20.0;
        float forma = min(massa(p), massa(p*1.73+1.4)+0.07);
        vec3 nuvem = mix(vec3(0.83,0.91,0.98),vec3(1.0),step(forma,0.095));
        cor = mix(cor,nuvem,step(forma,0.16)*smoothstep(0.06,0.31,altura)*0.91);
    }
    COLOR = cor;
}
