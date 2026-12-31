shader_type spatial;
varying vec3 pos;
varying vec3 eixo;
void vertex(){
    pos=(MODEL_MATRIX*vec4(VERTEX,1.)).xyz;
    eixo=abs(NORMAL);
}
float ruido(vec2 p){
    return fract(sin(dot(p,vec2(48.71,73.15)))*17891.43);
}
void fragment(){
    bool chao=eixo.y>.9;
    vec2 uv=chao?pos.xz:vec2(eixo.x>.9?pos.z:pos.x,pos.y);
    vec2 g=uv*(chao?vec2(.8,1.25):vec2(.89,2.0));
    g.x+=mod(floor(g.y),2.)*.5;
    float s=ruido(floor(g));
    vec2 f=fract(g);
    vec2 borda=min(f,1.-f);
    float d=min(borda.x,borda.y);
    float longe=smoothstep(7.,23.,length(VERTEX));
    vec3 rocha=mix(vec3(.105,.159,.209),vec3(.25,.315,.36),s);
    if(chao) rocha=mix(vec3(.19,.22,.26),vec3(.32,.36,.38),s);
    float limo=ruido(floor(uv*1.5))+.17*ruido(floor(uv*12.));
    if(limo>1.02)rocha=mix(rocha,vec3(.073,.23,.132),.59);
    float luz=clamp(dot(COLOR.rgb,vec3(.8,1.2,.7)),.38,1.0);
    float junta=d<.024?.41:(d<.055?(f.y>.5?1.24:.8):1.);
    float detalhe=ruido(floor(uv*11.));
    rocha*=mix(junta*(.96+detalhe*.08),1.,longe);
    ALBEDO=rocha*luz;
    ROUGHNESS=.91;
}
