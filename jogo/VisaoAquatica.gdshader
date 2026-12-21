shader_type canvas_item;
render_mode unshaded;

void fragment() {
    vec2 p = UV * 2.0 - 1.0;
    float borda = smoothstep(0.35, 1.6, dot(p,p));
    vec3 luz = mix(vec3(0.06,0.62,0.69),vec3(0.01,0.16,0.33),UV.y);
    COLOR = vec4(luz, COLOR.a * (0.12 + 0.14 * UV.y + 0.19 * borda));
}
