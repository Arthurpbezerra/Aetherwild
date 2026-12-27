shader_type spatial;
render_mode unshaded, depth_draw_never, cull_disabled, fog_disabled, shadows_disabled;

void fragment() {
    vec2 d=abs(UV*2.0-1.0);
    float r=length(d*d);
    float contato=1.0-smoothstep(0.03,1.0,r);
    float alcance=1.0-smoothstep(12.0,23.0,length(VERTEX));
    ALBEDO=vec3(0.035,0.042,0.095);
    ALPHA=0.22*contato*alcance;
}
