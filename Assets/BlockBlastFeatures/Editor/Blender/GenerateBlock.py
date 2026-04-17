import bpy
import math

def setup_scene():
    # 1. Clear existing objects
    bpy.ops.object.select_all(action='SELECT')
    bpy.ops.object.delete()

    # 2. Create the Block (Rounded Cube)
    bpy.ops.mesh.primitive_cube_add(size=2, location=(0, 0, 0))
    cube = bpy.context.active_object
    cube.name = "GameBlock"
    
    # Add Bevel Modifier for rounded corners
    bevel = cube.modifiers.new(name="Bevel", type='BEVEL')
    bevel.width = 0.35  # Adjust roundness
    bevel.segments = 6  # Smother curve
    
    # Shade Smooth
    bpy.ops.object.shade_smooth()
    
    # Enable Auto Smooth (for correct shading edges)
    if bpy.app.version < (4, 1, 0):
        cube.data.use_auto_smooth = True
    else:
        # For Blender 4.1+, utilize the smooth by angle operator or modifier if needed
        # With active bevel, smooth shading is usually sufficient, or we apply the operator
        if "Auto Smooth" not in cube.modifiers:
            bpy.ops.object.shade_smooth_by_angle()
    
    # Simple Glossy Material
    mat = bpy.data.materials.new(name="BlockMaterial")
    mat.use_nodes = True
    nodes = mat.node_tree.nodes
    nodes.clear()
    
    # Principled BSDF
    bsdf = nodes.new(type="ShaderNodeBsdfPrincipled")
    bsdf.inputs['Base Color'].default_value = (0.9, 0.9, 0.9, 1) # White/Grey
    bsdf.inputs['Roughness'].default_value = 0.2 # Glossy
    bsdf.inputs['Metallic'].default_value = 0.0
    
    # Output
    output = nodes.new(type="ShaderNodeOutputMaterial")
    mat.node_tree.links.new(bsdf.outputs['BSDF'], output.inputs['Surface'])
    
    cube.data.materials.append(mat)

    # 3. Setup Camera (Orthographic for 2D look)
    bpy.ops.object.camera_add(location=(0, -6, 0), rotation=(math.radians(90), 0, 0))
    cam = bpy.context.active_object
    cam.data.type = 'ORTHO'
    cam.data.ortho_scale = 3.0
    bpy.context.scene.camera = cam

    # 4. Setup Lighting
    # Key Light
    bpy.ops.object.light_add(type='AREA', location=(3, -3, 5))
    light1 = bpy.context.active_object
    light1.data.energy = 500
    
    # Fill Light (Softer)
    bpy.ops.object.light_add(type='POINT', location=(-3, -3, 2))
    light2 = bpy.context.active_object
    light2.data.energy = 200

    # 5. Render Settings
    scene = bpy.context.scene
    scene.render.engine = 'CYCLES' # Better quality, or 'BLENDER_EEVEE' for speed
    scene.cycles.samples = 64
    scene.render.film_transparent = True # Important: Transparent Background!
    scene.render.resolution_x = 512
    scene.render.resolution_y = 512
    
    print("Scene Setup Complete! Press F12 to Render.")

if __name__ == "__main__":
    setup_scene()
