shader_type spatial;
render_mode specular_disabled;
uniform sampler2D instalados : filter_nearest, repeat_disable;
varying vec2 coluna;
void vertex() {
    // Uma parede pertence à coluna alta, inclusive quando está na divisa.
    coluna = (VERTEX.xz - NORMAL.xz * 0.01) * vec2(1.0,-1.0);
}
void fragment() {
    if (texture(instalados,coluna/1024.0).r > 0.5) discard;
    ALBEDO = COLOR.rgb;
    ROUGHNESS = 1.0;
}
