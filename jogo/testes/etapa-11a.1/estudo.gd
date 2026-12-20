extends SceneTree

# Estudo visual temporário em memória. Medidas em voxels da figura.
func _initialize():
    call_deferred("comparar")

func comparar():
    var cena = load("res://Terreno.tscn").instantiate()
    root.add_child(cena)
    cena.process_mode = Node.PROCESS_MODE_DISABLED
    for filho in cena.get_children():
        if filho is CanvasLayer:
            filho.visible = false
    var avatar = cena.get_node("Personagem")
    var ossos = avatar.get_child(0)
    var camera = root.get_camera_3d()
    var original = camera.transform
    var ambiente = camera.environment
    var angulo = avatar.rotation
    var centro = avatar.position + Vector3.UP * (12.5/11)
    var inicio = {}
    for osso in ossos.get_children():
        inicio[osso.name] = osso.position
        osso.get_child(0).layers = 2
    var caixa = ossos.get_node("Cabeca").get_child(0).mesh.get_aabb()
    print("Cabeça original ", caixa)
    var prancha = Image.create(1056,1300,false,Image.FORMAT_RGBA8)
    prancha.fill(Color("101c2c"))
    var titulo = Label.new()
    root.add_child(titulo)
    titulo.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
    titulo.vertical_alignment = VERTICAL_ALIGNMENT_CENTER
    titulo.position = Vector2(322,270)
    titulo.size = Vector2(256,60)
    titulo.add_theme_font_size_override("font_size",22)
    titulo.add_theme_color_override("font_color",Color("84e7df"))
    for i in range(4):
        var altura = [14,12,11,10][i]
        var largura = [18,15,14,13][i]
        var fundo = [caixa.size.z,13.,12.,11.][i]
        var perna = [4.,5.,5.,6.][i]
        var cintura = 2+perna
        var tronco = 25-altura-cintura
        for osso in ossos.get_children():
            var pos = inicio[osso.name]
            var escala = Vector3.ONE
            match str(osso.name):
                "Cabeca":
                    pos.y = 25-altura
                    escala = Vector3(largura/18.,altura/14.,fundo/caixa.size.z)
                "Peito":
                    pos.y = cintura
                    escala.y = tronco/5.
                "Calca":
                    pos.y = cintura
                    escala.y = perna/4.
                "MaoD","MaoE","OmbroD","OmbroE":
                    escala.y = (tronco+2)/7.
                    pos.y = cintura-2+(pos.y-4)*escala.y
            osso.position = pos
            osso.scale = escala
        var x = 10+i*262
        camera.environment = null
        camera.cull_mask = 2
        camera.set_orthogonal(60./22*2,0.05,100)
        camera.look_at_from_position(centro+Vector3.BACK*20,centro)
        avatar.rotation = Vector3.ZERO
        avatar.visible = false
        titulo.visible = true
        titulo.text = ["Atual   56%","A   48%","B   44%","C   40%"][i]
        await quadro()
        prancha.blit_rect(root.get_texture().get_image(),Rect2i(322,270,256,60),Vector2i(x,8))
        titulo.visible = false
        avatar.visible = true
        for vista in range(4):
            if vista == 3:
                camera.environment = ambiente
                camera.cull_mask = 3
                camera.set_perspective(75,0.05,4000)
                camera.transform = original
                avatar.rotation = angulo
            else:
                avatar.rotation_degrees.y = [0,-90,180][vista]
            await quadro()
            prancha.blit_rect(root.get_texture().get_image(),Rect2i(322,150,256,300),Vector2i(x,72+vista*306))
    var erro = prancha.save_png("res://testes/etapa-11a.1/comparacao.png")
    print("PNG ",erro)
    quit(erro)

func quadro():
    await process_frame
    RenderingServer.force_draw()
