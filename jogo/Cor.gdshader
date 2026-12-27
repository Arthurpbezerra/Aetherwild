shader_type canvas_item;
render_mode unshaded, blend_disabled;

uniform sampler2D cena : hint_screen_texture, repeat_disable, filter_linear;
uniform bool suave;
uniform bool brilho = true;
uniform float imersao = 0.0;

float luminancia(vec3 c) {
    return dot(c,vec3(0.2126,0.7152,0.0722));
}

// Selecionar reflexos e fontes quentes antes de espalhar a luz.
vec3 fonte(vec2 uv) {
    vec3 c = textureLod(cena,uv,0.0).rgb;
    float quente = smoothstep(0.17,0.42,c.r-c.b)*smoothstep(0.68,0.91,c.g);
    float reflexo = smoothstep(0.13,0.37,c.b-c.r)*smoothstep(0.91,1.0,c.g);
    float clara = smoothstep(0.88,0.99,luminancia(c));
    return c*max(clara,max(quente*smoothstep(0.92,1.0,c.r),reflexo));
}

void fragment() {
    vec2 uv = SCREEN_UV;
    vec3 c = textureLod(cena,uv,0.0).rgb;
    float l = luminancia(c);
    float luz = smoothstep(0.32,0.8,l);
    float sombra = 1.0-smoothstep(0.12,0.53,l);
    float calor = 1.0-smoothstep(0.02,0.22,c.b-c.r);
    float vermelho = smoothstep(0.06,0.28,c.r-max(c.g,c.b));
    float intensidade = (suave?0.48:1.0)*(1.0-0.48*imersao);
    float pico = max(max(c.r,c.g),c.b);
    float reserva = 1.0-smoothstep(0.68,1.0,pico);
    vec3 cor = mix(vec3(l),c,1.0+0.14*intensidade*reserva*(1.0-vermelho));
    cor += (l-0.45)*0.055*intensidade*reserva;
    cor += sombra*vec3(0.022,0.045,0.092)*intensidade;
    cor += luz*mix(vec3(0.004,0.019,0.036),vec3(0.05,0.031,-0.012),calor)*intensidade*reserva;
    // Compressão contínua dos canais claros, mantendo gradações perto do branco.
    vec3 excesso = max(cor-0.80,vec3(0.0));
    cor -= excesso*excesso*0.85;
    if (brilho && imersao < 1.0) {
        vec2 px = SCREEN_PIXEL_SIZE*clamp(0.0017/SCREEN_PIXEL_SIZE.y,1.0,3.0);
        vec2 x = vec2(px.x,0.0);
        vec2 y = vec2(0.0,px.y);
        vec3 perto = fonte(uv+x)+fonte(uv-x)+fonte(uv+y)+fonte(uv-y);
        vec2 a = (x+y)*2.1;
        vec2 b = (x-y)*2.1;
        vec3 longe = fonte(uv+a)+fonte(uv-a)+fonte(uv+b)+fonte(uv-b);
        vec3 halo = (perto*0.17+longe*0.08);
        cor += halo*(1.0-cor)*0.24*intensidade*(1.0-imersao);
    }
    COLOR = vec4(cor,1.0);
}
