using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class MeshGenerator
{
    public static Mesh CreateQuadMesh(float height, float width, Sprite sprite)
    {
        var mesh = new Mesh();

        // 頂点（Quad）
        Vector3[] vertices = new Vector3[4];
        vertices[0] = new Vector3(-0.5f * width, -0.5f * height, 0);
        vertices[1] = new Vector3(0.5f * width, -0.5f * height, 0);
        vertices[2] = new Vector3(-0.5f * width, 0.5f * height, 0);
        vertices[3] = new Vector3(0.5f * width, 0.5f * height, 0);

        // UVをSpriteから取得
        // UVをSpriteのrectから計算して設定
        Rect texRect = sprite.textureRect;
        Rect texFull = new Rect(0, 0, sprite.texture.width, sprite.texture.height);

        Vector2[] uv = new Vector2[4];
        uv[0] = new Vector2(texRect.xMin / texFull.width, texRect.yMin / texFull.height);
        uv[1] = new Vector2(texRect.xMax / texFull.width, texRect.yMin / texFull.height);
        uv[2] = new Vector2(texRect.xMin / texFull.width, texRect.yMax / texFull.height);
        uv[3] = new Vector2(texRect.xMax / texFull.width, texRect.yMax / texFull.height);

        // インデックス
        int[] triangles = { 0, 2, 1, 2, 3, 1 };

        mesh.vertices = vertices;
        mesh.uv = uv;
        mesh.triangles = triangles;

        return mesh;
    }

    public static Material CreateMaterial(Sprite sprite)
    {
        Texture2D texture = sprite.texture;
        
        Shader shader = Shader.Find("Sprites/Notes");
        
        Material material = new Material(shader);
        material.mainTexture = texture;
        
        material.enableInstancing = true;
        
        return material;
    }
}
