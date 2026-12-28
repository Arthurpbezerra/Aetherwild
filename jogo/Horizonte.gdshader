shader_type spatial;
render_mode unshaded, cull_disabled, world_vertex_coords;

uniform sampler2D mapa : filter_nearest, repeat_disable;
uniform sampler2D instalados : filter_nearest, repeat_disable;
uniform sampler2D niveis : filter_nearest, repeat_disable;
varying vec3 tom;
varying vec3 ponto;

float presente(vec2 p) {
    if (min(p.x,p.y)<0.0 || max(p.x,p.y)>=1024.0) return 0.0;
    return textureLod(instalados,p/1024.0,0.0).r;
}

void vertex() {
    vec2 p = VERTEX.xz * vec2(1.0,-1.0);
    vec4 amostra = textureLod(mapa,(p/4.0+0.5)/257.0,0.0);
    // A superfície contínua fica sob o terreno completo. Na borda,
    // somente rebaixar se os dois lados já estiverem instalados.
    vec2 d = vec2(0.5,0.5);
    float coberto = presente(p+d)*presente(p-d)*presente(p+vec2(d.x,-d.y))*presente(p+vec2(-d.x,d.y));
    VERTEX.y = amostra.a*255.0 - 0.15 - 20.0*coberto;
    ponto = vec3(p,VERTEX.y);
    tom = amostra.rgb;
}

void fragment() {
    // Patamares tonais nas encostas sem abrir fendas entre células.
    float h = (INV_VIEW_MATRIX * vec4(VERTEX,1.0)).y;
    float inclina = min(1.0, length(vec2(dFdx(h), dFdy(h)))*8.0);
    // Não cobrir canais estreitos quando a encosta interpolada cruza a água.
    float nivel = texture(niveis,ponto.xy/1024.0).r*255.0;
    if (nivel > 0.5 && ponto.z >= nivel + 0.98) discard;
    ALBEDO = tom * (1.0 - inclina * 0.15 * (1.0 - smoothstep(0.0,0.24,fract(h))));
}
