shader_type spatial;
render_mode cull_disabled, specular_disabled;
uniform sampler2D instalados : filter_nearest, repeat_disable;
varying vec2 terra;

void vertex() {
    terra = (VERTEX.xz - NORMAL.xz*0.01)*vec2(1.0,-1.0);
}

void fragment() {
    if (texture(instalados,terra/1024.0).r > 0.5) discard;
    ALBEDO = COLOR.rgb;
    ROUGHNESS = 1.0;
}
