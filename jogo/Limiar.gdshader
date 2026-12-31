shader_type spatial;
render_mode unshaded, cull_disabled, fog_disabled;
uniform bool retorno = false;

float ruido(vec2 p) {
    return fract(sin(dot(p, vec2(43.13, 97.17))) * 27192.43);
}
void fragment() {
    vec2 p = (floor(vec2(UV.x,1.0-UV.y)*vec2(64.0,74.0))+.5)/16.0;
    p -= vec2(2.0,2.44);
    float borda = length(vec2(p.x,max(0.0,p.y)));
    if(borda>1.95) discard;
    float t = TIME*.7;
    vec2 q = p*vec2(1.0,.84);
    float r = length(q);
    float a = atan(q.y,q.x+.0001);
    float espiral = sin(3.0*a + 5.5*r - t*2.0 + .45*sin(a*5.0+t));
    float veios = sin(r*12.0-t*3.0+espiral*1.55);
    float brilho = .2+.22*espiral+.16*veios+.35*smoothstep(.3,2.0,r);
    brilho = floor(clamp(brilho,0.,1.)*7.)/7.;
    vec3 fundo = retorno?vec3(.115,.017,.063):vec3(.009,.022,.145);
    vec3 luz = retorno?vec3(1.,.33,.035):vec3(.005,.66,.56);
    vec3 centro = retorno?vec3(1.4,1.,.32):vec3(.44,1.3,1.25);
    vec3 cor = mix(fundo,luz,brilho);
    cor += centro*(.94*smoothstep(1.63,1.95,borda)+.65*(1.-smoothstep(.0,.52,r)));
    float losango=abs(q.x)+abs(q.y)*.74;
    if(abs(losango-.56)<.035 || abs(losango-.3)<.035) cor=centro;
    vec2 f=p*3.0;
    f.y-=TIME*.95;
    float s=ruido(floor(f));
    if(s>.77 && length(fract(f)-.5)<.11) cor+=centro*(.7+.3*sin(4.*TIME+12.*s));
    ALBEDO=cor;
}
