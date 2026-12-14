using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEditor;
using UnityEditor.SceneManagement;

public static class GroundFloorDecor
{
    const string GroupName = "Stairhall_Decor";
    const string MaterialFolder = "Assets/Materials/Decor";
    const string TextureFolder = "Assets/Texture/Generated";
    const string MeshFolder = "Assets/Models/Generated/Decor";

    static float floorY;
    static float galleryY;
    static System.Random rng;
    static Mesh cube, sphere, cylinder, gem;

    static Material steel, darkSteel, brass, wood, stone, glass, paper, wax, flame, rug, signWood;
    static Material[] leather;

    static readonly Color[] HouseColors =
    {
        new Color(0.62f, 0.08f, 0.08f),
        new Color(0.06f, 0.36f, 0.18f),
        new Color(0.1f, 0.18f, 0.55f),
        new Color(0.85f, 0.65f, 0.1f)
    };
    static readonly Color[] TrimColors =
    {
        new Color(0.9f, 0.7f, 0.25f),
        new Color(0.75f, 0.76f, 0.78f),
        new Color(0.72f, 0.5f, 0.3f),
        new Color(0.08f, 0.07f, 0.06f)
    };

    [MenuItem("Tools/Stairway/Build Ground Floor Decor")]
    public static void Build()
    {
        EnsureFolder("Assets", "Materials");
        EnsureFolder("Assets/Materials", "Decor");
        EnsureFolder("Assets", "Texture");
        EnsureFolder("Assets/Texture", "Generated");
        EnsureFolder("Assets", "Models");
        EnsureFolder("Assets/Models", "Generated");
        EnsureFolder("Assets/Models/Generated", "Decor");

        rng = new System.Random(7);
        cube = Resources.GetBuiltinResource<Mesh>("Cube.fbx");
        sphere = Resources.GetBuiltinResource<Mesh>("Sphere.fbx");
        cylinder = Resources.GetBuiltinResource<Mesh>("Cylinder.fbx");
        gem = SaveMesh(GemMesh());
        floorY = FindFloorY();
        CreateMaterials();

        var old = GameObject.Find(GroupName);
        if (old != null) Undo.DestroyObjectImmediate(old);
        var group = new GameObject(GroupName);
        Undo.RegisterCreatedObjectUndo(group, "Ground Floor Decor");

        BuildRug(group.transform);
        BuildArmor(group.transform, new Vector3(12.7f, 0f, 1.0f), 0f, 0);
        BuildArmor(group.transform, new Vector3(17.3f, 0f, 1.0f), 0f, 1);
        BuildHourglasses(group.transform);
        BuildBanners(group.transform);
        BuildGreatTable(group.transform);
        BuildFireplace(group.transform);
        BuildArmillary(group.transform);
        galleryY = FindGalleryY();
        BuildArmchairs(group.transform);
        BuildClock(group.transform);
        BuildSignpost(group.transform);
        BuildFloatingCandles(group.transform);
        BuildDust(group.transform);

        AssetDatabase.SaveAssets();
        PortraitWallBuilder.Build();
        EditorSceneManager.MarkSceneDirty(group.scene);
        Selection.activeGameObject = group;
        Debug.Log("Ground floor decor built.");
    }

    static float FindFloorY()
    {
        if (Physics.Raycast(new Vector3(15f, 3f, 9f), Vector3.down, out var hit, 10f)) return hit.point.y;
        return 0f;
    }

    static float R(float a, float b) => a + (float)rng.NextDouble() * (b - a);

    static void BuildRug(Transform parent)
    {
        var root = Child(parent, "Rug");
        var a = Plane("Rug_Main", 1.5f, 16.0f, 1.5f / 1.5f, 16f / 1.5f);
        Place(root, "Rug_Main", a, rug, new Vector3(15f, floorY + 0.006f, 8.4f), Quaternion.identity, false);
        var b = Plane("Rug_Turn", 1.5f, 3.6f, 1f, 3.6f / 1.5f);
        Place(root, "Rug_Turn", b, rug, new Vector3(16.1f, floorY + 0.007f, 17.1f), Quaternion.Euler(0f, 90f, 0f), false);
    }

    static void BuildArmor(Transform parent, Vector3 pos, float yaw, int variant)
    {
        var root = Child(parent, "Armor_" + variant);
        root.position = new Vector3(pos.x, floorY, pos.z);
        root.rotation = Quaternion.Euler(0f, yaw, 0f);

        var st = new List<CombineInstance>();
        var dk = new List<CombineInstance>();
        var wd = new List<CombineInstance>();
        var pl = new List<CombineInstance>();
        float y0 = 0.3f;

        pl.Add(Inst(cube, new Vector3(0f, 0.15f, 0f), Vector3.zero, new Vector3(0.9f, 0.3f, 0.7f)));
        foreach (float s in new[] { -1f, 1f })
        {
            float x = 0.12f * s;
            st.Add(Inst(cube, new Vector3(x, y0 + 0.05f, 0.05f), Vector3.zero, new Vector3(0.16f, 0.1f, 0.3f)));
            st.Add(Inst(cylinder, new Vector3(x, y0 + 0.32f, 0f), Vector3.zero, new Vector3(0.14f, 0.22f, 0.14f)));
            st.Add(Inst(sphere, new Vector3(x, y0 + 0.56f, 0.02f), Vector3.zero, Vector3.one * 0.16f));
            st.Add(Inst(cylinder, new Vector3(x, y0 + 0.8f, 0f), Vector3.zero, new Vector3(0.17f, 0.2f, 0.17f)));
            st.Add(Inst(sphere, new Vector3(0.3f * s, y0 + 1.58f, 0f), Vector3.zero, new Vector3(0.26f, 0.18f, 0.26f)));
            st.Add(Inst(cylinder, new Vector3(0.34f * s, y0 + 1.36f, 0f), new Vector3(0f, 0f, 6f * s), new Vector3(0.12f, 0.17f, 0.12f)));
            st.Add(Inst(sphere, new Vector3(0.35f * s, y0 + 1.18f, 0.02f), Vector3.zero, Vector3.one * 0.13f));
            st.Add(Inst(cylinder, new Vector3(0.36f * s, y0 + 1.02f, 0.04f), new Vector3(-10f, 0f, 0f), new Vector3(0.11f, 0.15f, 0.11f)));
            st.Add(Inst(sphere, new Vector3(0.37f * s, y0 + 0.84f, 0.07f), Vector3.zero, new Vector3(0.12f, 0.13f, 0.12f)));
        }
        st.Add(Inst(cylinder, new Vector3(0f, y0 + 1.02f, 0f), Vector3.zero, new Vector3(0.48f, 0.1f, 0.36f)));
        st.Add(Inst(sphere, new Vector3(0f, y0 + 1.36f, 0f), Vector3.zero, new Vector3(0.52f, 0.56f, 0.36f)));
        dk.Add(Inst(cube, new Vector3(0f, y0 + 1.36f, 0.175f), Vector3.zero, new Vector3(0.04f, 0.38f, 0.04f)));
        dk.Add(Inst(cylinder, new Vector3(0f, y0 + 1.13f, 0f), Vector3.zero, new Vector3(0.5f, 0.025f, 0.37f)));
        st.Add(Inst(cylinder, new Vector3(0f, y0 + 1.67f, 0f), Vector3.zero, new Vector3(0.15f, 0.05f, 0.15f)));
        st.Add(Inst(sphere, new Vector3(0f, y0 + 1.86f, 0f), Vector3.zero, new Vector3(0.28f, 0.33f, 0.3f)));
        dk.Add(Inst(cube, new Vector3(0f, y0 + 1.88f, 0.135f), Vector3.zero, new Vector3(0.24f, 0.045f, 0.04f)));
        dk.Add(Inst(cube, new Vector3(0f, y0 + 1.8f, 0.14f), Vector3.zero, new Vector3(0.03f, 0.1f, 0.03f)));
        dk.Add(Inst(cube, new Vector3(0f, y0 + 2.06f, -0.02f), new Vector3(variant == 0 ? 10f : -10f, 0f, 0f), new Vector3(0.04f, 0.12f, 0.3f)));

        float side = variant == 0 ? 1f : -1f;
        var hand = new Vector3(0.42f * side, 0f, 0.1f);
        wd.Add(Inst(cylinder, new Vector3(hand.x, 1.3f, hand.z), Vector3.zero, new Vector3(0.045f, 1.2f, 0.045f)));
        st.Add(Inst(cube, new Vector3(hand.x, 2.32f, hand.z + 0.12f), Vector3.zero, new Vector3(0.02f, 0.32f, 0.2f)));
        st.Add(Inst(cube, new Vector3(hand.x, 2.32f, hand.z - 0.09f), new Vector3(45f, 0f, 0f), new Vector3(0.02f, 0.12f, 0.12f)));
        st.Add(Inst(cube, new Vector3(hand.x, 2.6f, hand.z), new Vector3(0f, 0f, 0f), new Vector3(0.03f, 0.22f, 0.03f)));

        Place(root, "Armor_Steel", Combine("Armor_Steel_" + variant, st), steel, Vector3.zero, Quaternion.identity, true);
        Place(root, "Armor_Dark", Combine("Armor_Dark_" + variant, dk), darkSteel, Vector3.zero, Quaternion.identity, true);
        Place(root, "Armor_Shaft", Combine("Armor_Shaft_" + variant, wd), wood, Vector3.zero, Quaternion.identity, true);
        Place(root, "Armor_Plinth", Combine("Armor_Plinth_" + variant, pl), stone, Vector3.zero, Quaternion.identity, true);
        AddCollider(root.gameObject, new Vector3(0f, 1.3f, 0f), new Vector3(0.9f, 2.6f, 0.7f));
    }

    static void BuildHourglasses(Transform parent)
    {
        var root = Child(parent, "PointsHourglasses");
        float[] fills = { 0.62f, 0.4f, 0.52f, 0.28f };
        var glassMesh = SaveMesh(HourglassGlass());
        for (int i = 0; i < 4; i++)
        {
            var g = Child(root, "Hourglass_" + i);
            g.position = new Vector3(0.75f + i * 1.1f, floorY, 1.2f);
            g.rotation = Quaternion.identity;

            var wd = new List<CombineInstance>();
            var br = new List<CombineInstance>();
            wd.Add(Inst(cube, new Vector3(0f, 0.08f, 0f), Vector3.zero, new Vector3(0.88f, 0.16f, 0.88f)));
            wd.Add(Inst(cube, new Vector3(0f, 2.31f, 0f), Vector3.zero, new Vector3(0.88f, 0.12f, 0.88f)));
            br.Add(Inst(cube, new Vector3(0f, 0.17f, 0f), Vector3.zero, new Vector3(0.78f, 0.03f, 0.78f)));
            br.Add(Inst(cube, new Vector3(0f, 2.235f, 0f), Vector3.zero, new Vector3(0.78f, 0.03f, 0.78f)));
            foreach (float sx in new[] { -1f, 1f })
                foreach (float sz in new[] { -1f, 1f })
                {
                    br.Add(Inst(cylinder, new Vector3(0.36f * sx, 1.2f, 0.36f * sz), Vector3.zero, new Vector3(0.05f, 1.04f, 0.05f)));
                    br.Add(Inst(sphere, new Vector3(0.38f * sx, 2.43f, 0.38f * sz), Vector3.zero, Vector3.one * 0.1f));
                }
            br.Add(Inst(cube, new Vector3(0f, 0.08f, 0.445f), Vector3.zero, new Vector3(0.36f, 0.1f, 0.01f)));

            Place(g, "Frame_Wood", Combine($"Hourglass_Wood_{i}", wd), wood, Vector3.zero, Quaternion.identity, true);
            Place(g, "Frame_Brass", Combine($"Hourglass_Brass_{i}", br), brass, Vector3.zero, Quaternion.identity, true);
            Place(g, "Gems", Combine($"Hourglass_Gems_{i}", Gems(fills[i])), GemMaterial(i), Vector3.zero, Quaternion.identity, true);
            Place(g, "Glass", glassMesh, glass, Vector3.zero, Quaternion.identity, true);
            AddCollider(g.gameObject, new Vector3(0f, 1.25f, 0f), new Vector3(0.9f, 2.5f, 0.9f));
        }
    }

    const float GlassBottom = 0.185f;
    const float GlassTop = 2.22f;

    static float GlassRadius(float t) => 0.055f + 0.27f * Mathf.Pow(Mathf.Abs(Mathf.Cos(Mathf.PI * t)), 0.55f);

    static Mesh HourglassGlass()
    {
        var v = new List<Vector3>();
        var tr = new List<int>();
        int rings = 48, seg = 28;
        for (int i = 0; i <= rings; i++)
        {
            float t = i / (float)rings;
            float y = Mathf.Lerp(GlassBottom, GlassTop, t);
            float r = GlassRadius(t);
            for (int j = 0; j <= seg; j++)
            {
                float a = j * Mathf.PI * 2f / seg;
                v.Add(new Vector3(Mathf.Cos(a) * r, y, Mathf.Sin(a) * r));
            }
        }
        for (int i = 0; i < rings; i++)
            for (int j = 0; j < seg; j++)
            {
                int a = i * (seg + 1) + j, b = a + 1, c = a + seg + 1, d = c + 1;
                tr.AddRange(new[] { a, c, b, b, c, d });
            }
        var mesh = new Mesh { name = "Hourglass_Glass" };
        mesh.SetVertices(v);
        mesh.SetTriangles(tr, 0);
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
        return mesh;
    }

    static List<CombineInstance> Gems(float fill)
    {
        var list = new List<CombineInstance>();
        float height = GlassTop - GlassBottom;
        int lower = Mathf.RoundToInt(420 * fill);
        for (int k = 0; k < lower; k++)
        {
            float t = R(0.01f, 0.5f * fill);
            AddGem(list, t, height, 1f);
        }
        int upper = Mathf.RoundToInt(260 * (1f - fill) * 0.6f);
        for (int k = 0; k < upper; k++)
        {
            float t = R(1f - 0.5f * (1f - fill) * 0.55f, 0.99f);
            AddGem(list, t, height, 1f);
        }
        for (int k = 0; k < 10; k++)
        {
            float t = R(0.5f * fill, 0.5f);
            AddGem(list, t, height, 0.1f);
        }
        return list;
    }

    static void AddGem(List<CombineInstance> list, float t, float height, float spread)
    {
        float y = GlassBottom + t * height;
        float r = Mathf.Max(0f, GlassRadius(t) - 0.045f) * Mathf.Sqrt(R(0f, 1f)) * spread;
        float a = R(0f, Mathf.PI * 2f);
        var p = new Vector3(Mathf.Cos(a) * r, y, Mathf.Sin(a) * r);
        list.Add(new CombineInstance
        {
            mesh = gem,
            transform = Matrix4x4.TRS(p, Quaternion.Euler(R(0, 360), R(0, 360), R(0, 360)), Vector3.one * R(0.028f, 0.042f))
        });
    }

    static Mesh GemMesh()
    {
        var p = new[] { Vector3.up, Vector3.down, Vector3.right, Vector3.left, Vector3.forward, Vector3.back };
        int[,] f = { { 0, 4, 2 }, { 0, 2, 5 }, { 0, 5, 3 }, { 0, 3, 4 }, { 1, 2, 4 }, { 1, 5, 2 }, { 1, 3, 5 }, { 1, 4, 3 } };
        var v = new List<Vector3>();
        var tr = new List<int>();
        for (int i = 0; i < 8; i++)
            for (int k = 0; k < 3; k++)
            {
                tr.Add(v.Count);
                v.Add(p[f[i, k]]);
            }
        var mesh = new Mesh { name = "Gem" };
        mesh.SetVertices(v);
        mesh.SetTriangles(tr, 0);
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
        return mesh;
    }

    static void BuildBanners(Transform parent)
    {
        var root = Child(parent, "Banners");
        float[] xs = { 1.8f, 4.7f, 7.4f, 12.5f };
        for (int i = 0; i < 4; i++)
        {
            var mat = BannerMaterial(i);
            var b = Child(root, "Banner_" + i);
            b.position = new Vector3(xs[i], floorY + 3.86f, 4.12f);
            var mesh = Plane("Banner_Cloth_" + i, 1.05f, 2.25f, 1f, 1f);
            Place(b, "Cloth", mesh, mat, new Vector3(0f, -1.125f, 0f), Quaternion.LookRotation(Vector3.up, Vector3.forward), false);
            var rod = new List<CombineInstance>
            {
                Inst(cylinder, new Vector3(0f, 0.02f, 0f), new Vector3(0f, 0f, 90f), new Vector3(0.04f, 0.62f, 0.04f)),
                Inst(sphere, new Vector3(-0.63f, 0.02f, 0f), Vector3.zero, Vector3.one * 0.08f),
                Inst(sphere, new Vector3(0.63f, 0.02f, 0f), Vector3.zero, Vector3.one * 0.08f)
            };
            Place(b, "Rod", Combine("Banner_Rod_" + i, rod), brass, Vector3.zero, Quaternion.identity, false);
        }
    }

    public static List<Vector4> PortraitZones(char wall)
    {
        var z = new List<Vector4>();
        if (wall == 'N') z.Add(new Vector4(FireX - 2.1f, FireX + 2.1f, -1f, 4.3f));
        if (wall == 'S') z.Add(new Vector4(ClockX - 0.6f, ClockX + 0.6f, 3.8f, 7.1f));
        return z;
    }

    const float FireX = 10f;
    const float ClockX = 5.5f;

    static float FindGalleryY()
    {
        if (Physics.Raycast(new Vector3(2.5f, 6.5f, 2f), Vector3.down, out var hit, 4f)) return hit.point.y;
        return 4f;
    }

    static Mesh Lathe(string name, Vector2[] profile, int seg = 24)
    {
        var v = new List<Vector3>();
        var tr = new List<int>();
        int rows = profile.Length;
        for (int i = 0; i < rows; i++)
            for (int j = 0; j <= seg; j++)
            {
                float a = j * Mathf.PI * 2f / seg;
                v.Add(new Vector3(Mathf.Cos(a) * profile[i].x, profile[i].y, Mathf.Sin(a) * profile[i].x));
            }
        for (int i = 0; i < rows - 1; i++)
            for (int j = 0; j < seg; j++)
            {
                int a = i * (seg + 1) + j, b = a + 1, c = a + seg + 1, d = c + 1;
                tr.AddRange(new[] { a, c, b, b, c, d });
            }
        var mesh = new Mesh { name = name };
        mesh.SetVertices(v);
        mesh.SetTriangles(tr, 0);
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
        return SaveMesh(mesh);
    }

    static Vector2[] P(params float[] xy)
    {
        var r = new Vector2[xy.Length / 2];
        for (int i = 0; i < r.Length; i++) r[i] = new Vector2(xy[i * 2], xy[i * 2 + 1]);
        return r;
    }

    static void BuildChess(Transform parent)
    {
        var root = Child(parent, "WizardChess");
        float sq = 0.4f;
        var origin = new Vector3(0.75f, galleryY, 0.45f);
        root.position = origin;

        var light = new List<CombineInstance>();
        var dark = new List<CombineInstance>();
        var frame = new List<CombineInstance>
        {
            Inst(cube, new Vector3(1.6f, 0.04f, 1.6f), Vector3.zero, new Vector3(3.5f, 0.08f, 3.5f))
        };
        for (int f = 0; f < 8; f++)
            for (int r = 0; r < 8; r++)
            {
                var c = new Vector3(f * sq + sq / 2f, 0.1f, r * sq + sq / 2f);
                ((f + r) % 2 == 0 ? dark : light).Add(Inst(cube, c, Vector3.zero, new Vector3(sq - 0.01f, 0.04f, sq - 0.01f)));
            }
        var marble = Lit("M_Decor_Marble", new Color(0.9f, 0.88f, 0.84f), 0f, 0.8f);
        var obsidian = Lit("M_Decor_Obsidian", new Color(0.07f, 0.065f, 0.07f), 0.2f, 0.78f);
        Place(root, "Frame", Combine("Chess_Frame", frame), stone, Vector3.zero, Quaternion.identity, true);
        Place(root, "LightSquares", Combine("Chess_Light", light), marble, Vector3.zero, Quaternion.identity, true);
        Place(root, "DarkSquares", Combine("Chess_Dark", dark), obsidian, Vector3.zero, Quaternion.identity, true);

        var meshes = new Dictionary<char, Mesh>
        {
            ['p'] = Lathe("Chess_Pawn", P(0f, 0f, 0.16f, 0f, 0.16f, 0.04f, 0.12f, 0.07f, 0.09f, 0.1f, 0.06f, 0.26f, 0.1f, 0.29f, 0.05f, 0.31f, 0f, 0.31f)),
            ['r'] = Lathe("Chess_Rook", P(0f, 0f, 0.19f, 0f, 0.19f, 0.05f, 0.14f, 0.09f, 0.11f, 0.12f, 0.1f, 0.42f, 0.15f, 0.45f, 0.15f, 0.56f, 0f, 0.56f)),
            ['n'] = Lathe("Chess_KnightBase", P(0f, 0f, 0.19f, 0f, 0.19f, 0.05f, 0.14f, 0.09f, 0.11f, 0.13f, 0.13f, 0.2f, 0f, 0.2f)),
            ['b'] = Lathe("Chess_Bishop", P(0f, 0f, 0.18f, 0f, 0.18f, 0.05f, 0.13f, 0.09f, 0.08f, 0.13f, 0.06f, 0.42f, 0.12f, 0.45f, 0.06f, 0.47f, 0.1f, 0.55f, 0.11f, 0.62f, 0.07f, 0.7f, 0.02f, 0.73f, 0f, 0.74f)),
            ['q'] = Lathe("Chess_Queen", P(0f, 0f, 0.2f, 0f, 0.2f, 0.05f, 0.15f, 0.09f, 0.1f, 0.14f, 0.07f, 0.5f, 0.13f, 0.54f, 0.08f, 0.57f, 0.12f, 0.72f, 0.16f, 0.8f, 0.09f, 0.8f, 0.05f, 0.84f, 0f, 0.84f)),
            ['k'] = Lathe("Chess_King", P(0f, 0f, 0.21f, 0f, 0.21f, 0.05f, 0.16f, 0.09f, 0.11f, 0.14f, 0.08f, 0.56f, 0.14f, 0.6f, 0.09f, 0.63f, 0.13f, 0.78f, 0.12f, 0.84f, 0f, 0.85f))
        };

        string[] board =
        {
            "r.b.k..r",
            "pp..qppp",
            "..n..n..",
            "..bpp...",
            "...PP.b.",
            "..N..N..",
            "PPP.QPPP",
            "R.B.K..R"
        };
        var whites = new List<CombineInstance>();
        var blacks = new List<CombineInstance>();
        for (int r = 0; r < 8; r++)
            for (int f = 0; f < 8; f++)
            {
                char c = board[r][f];
                if (c == '.') continue;
                bool white = char.IsUpper(c);
                char t = char.ToLower(c);
                var list = white ? whites : blacks;
                var pos = new Vector3(f * sq + sq / 2f, 0.12f, (7 - r) * sq + sq / 2f);
                float yaw = white ? 0f : 180f;
                list.Add(Inst(meshes[t], pos, new Vector3(0f, R(-10f, 10f), 0f), Vector3.one));
                switch (t)
                {
                    case 'p':
                        list.Add(Inst(sphere, pos + Vector3.up * 0.36f, Vector3.zero, Vector3.one * 0.14f));
                        break;
                    case 'r':
                        for (int k = 0; k < 4; k++)
                        {
                            var d = Quaternion.Euler(0f, k * 90f + 45f, 0f) * Vector3.forward * 0.11f;
                            list.Add(Inst(cube, pos + d + Vector3.up * 0.6f, new Vector3(0f, k * 90f + 45f, 0f), new Vector3(0.09f, 0.08f, 0.07f)));
                        }
                        break;
                    case 'n':
                        var q = Quaternion.Euler(0f, yaw, 0f);
                        list.Add(Inst(cube, pos + q * new Vector3(0f, 0.36f, -0.02f), new Vector3(-18f, yaw, 0f), new Vector3(0.14f, 0.34f, 0.2f)));
                        list.Add(Inst(cube, pos + q * new Vector3(0f, 0.5f, 0.09f), new Vector3(30f, yaw, 0f), new Vector3(0.12f, 0.12f, 0.24f)));
                        list.Add(Inst(cube, pos + q * new Vector3(0.04f, 0.6f, -0.04f), new Vector3(-10f, yaw, 0f), new Vector3(0.03f, 0.08f, 0.04f)));
                        list.Add(Inst(cube, pos + q * new Vector3(-0.04f, 0.6f, -0.04f), new Vector3(-10f, yaw, 0f), new Vector3(0.03f, 0.08f, 0.04f)));
                        list.Add(Inst(cube, pos + q * new Vector3(0f, 0.42f, -0.12f), new Vector3(-25f, yaw, 0f), new Vector3(0.04f, 0.26f, 0.05f)));
                        break;
                    case 'b':
                        list.Add(Inst(sphere, pos + Vector3.up * 0.76f, Vector3.zero, Vector3.one * 0.06f));
                        break;
                    case 'q':
                        for (int k = 0; k < 8; k++)
                        {
                            var d = Quaternion.Euler(0f, k * 45f, 0f) * Vector3.forward * 0.13f;
                            list.Add(Inst(sphere, pos + d + Vector3.up * 0.82f, Vector3.zero, Vector3.one * 0.045f));
                        }
                        list.Add(Inst(sphere, pos + Vector3.up * 0.88f, Vector3.zero, Vector3.one * 0.08f));
                        break;
                    case 'k':
                        list.Add(Inst(cube, pos + Vector3.up * 0.95f, Vector3.zero, new Vector3(0.04f, 0.2f, 0.04f)));
                        list.Add(Inst(cube, pos + Vector3.up * 0.97f, Vector3.zero, new Vector3(0.14f, 0.04f, 0.04f)));
                        break;
                }
            }
        Place(root, "WhitePieces", Combine("Chess_White", whites), marble, Vector3.zero, Quaternion.identity, true);
        Place(root, "BlackPieces", Combine("Chess_Black", blacks), obsidian, Vector3.zero, Quaternion.identity, true);
        AddCollider(root.gameObject, new Vector3(1.6f, 0.5f, 1.6f), new Vector3(3.5f, 1f, 3.5f));
    }

    static void BuildArmchairs(Transform parent)
    {
        var root = Child(parent, "ReadingNook");
        var velvet = Lit("M_Decor_Velvet", new Color(0.36f, 0.05f, 0.07f), 0f, 0.28f);
        foreach (var (x, yaw) in new[] { (1.7f, 22f), (3.9f, -22f) })
        {
            var chair = Child(root, "Armchair");
            chair.position = new Vector3(x, galleryY, 1.35f);
            chair.rotation = Quaternion.Euler(0f, yaw, 0f);
            var fabric = new List<CombineInstance>
            {
                Inst(cube, new Vector3(0f, 0.32f, 0.02f), Vector3.zero, new Vector3(0.95f, 0.3f, 0.85f)),
                Inst(cube, new Vector3(0f, 0.52f, 0.06f), Vector3.zero, new Vector3(0.68f, 0.12f, 0.72f)),
                Inst(cube, new Vector3(0f, 0.98f, -0.36f), new Vector3(-8f, 0f, 0f), new Vector3(0.95f, 1.15f, 0.2f)),
                Inst(cube, new Vector3(-0.42f, 0.66f, 0.04f), Vector3.zero, new Vector3(0.14f, 0.34f, 0.8f)),
                Inst(cube, new Vector3(0.42f, 0.66f, 0.04f), Vector3.zero, new Vector3(0.14f, 0.34f, 0.8f)),
                Inst(cylinder, new Vector3(-0.42f, 0.84f, 0.06f), new Vector3(90f, 0f, 0f), new Vector3(0.18f, 0.39f, 0.18f)),
                Inst(cylinder, new Vector3(0.42f, 0.84f, 0.06f), new Vector3(90f, 0f, 0f), new Vector3(0.18f, 0.39f, 0.18f)),
                Inst(cube, new Vector3(-0.45f, 1.2f, -0.24f), new Vector3(0f, -28f, 0f), new Vector3(0.12f, 0.6f, 0.36f)),
                Inst(cube, new Vector3(0.45f, 1.2f, -0.24f), new Vector3(0f, 28f, 0f), new Vector3(0.12f, 0.6f, 0.36f))
            };
            var legs = new List<CombineInstance>();
            foreach (float lx in new[] { -0.4f, 0.4f })
                foreach (float lz in new[] { -0.32f, 0.36f })
                    legs.Add(Inst(cylinder, new Vector3(lx, 0.09f, lz), Vector3.zero, new Vector3(0.07f, 0.09f, 0.07f)));
            Place(chair, "Fabric", Combine($"Armchair_Fabric_{x}", fabric), velvet, Vector3.zero, Quaternion.identity, true);
            Place(chair, "Legs", Combine($"Armchair_Legs_{x}", legs), wood, Vector3.zero, Quaternion.identity, true);
            AddCollider(chair.gameObject, new Vector3(0f, 0.75f, 0f), new Vector3(1f, 1.5f, 0.95f));
        }

        var table = Child(root, "SideTable");
        table.position = new Vector3(2.8f, galleryY, 1.1f);
        var tw = new List<CombineInstance>
        {
            Inst(cylinder, new Vector3(0f, 0.62f, 0f), Vector3.zero, new Vector3(0.6f, 0.025f, 0.6f)),
            Inst(cylinder, new Vector3(0f, 0.32f, 0f), Vector3.zero, new Vector3(0.08f, 0.3f, 0.08f)),
            Inst(cylinder, new Vector3(0f, 0.03f, 0f), Vector3.zero, new Vector3(0.36f, 0.03f, 0.36f))
        };
        Place(table, "Wood", Combine("SideTable_Wood", tw), wood, Vector3.zero, Quaternion.identity, true);
        AddCollider(table.gameObject, new Vector3(0f, 0.33f, 0f), new Vector3(0.6f, 0.66f, 0.6f));

        var stand = Child(root, "CandleStand");
        stand.position = new Vector3(0.8f, galleryY, 0.5f);
        var br = new List<CombineInstance>
        {
            Inst(cylinder, new Vector3(0f, 0.03f, 0f), Vector3.zero, new Vector3(0.32f, 0.03f, 0.32f)),
            Inst(cylinder, new Vector3(0f, 0.8f, 0f), Vector3.zero, new Vector3(0.04f, 0.78f, 0.04f)),
            Inst(cylinder, new Vector3(0f, 1.6f, 0f), Vector3.zero, new Vector3(0.16f, 0.02f, 0.16f))
        };
        Place(stand, "Brass", Combine("CandleStand_Brass", br), brass, Vector3.zero, Quaternion.identity, true);
        Place(stand, "Wax", Combine("CandleStand_Wax", new List<CombineInstance> { Inst(cylinder, new Vector3(0f, 1.75f, 0f), Vector3.zero, new Vector3(0.07f, 0.14f, 0.07f)) }), wax, Vector3.zero, Quaternion.identity, true);
        Place(stand, "Flame", Combine("CandleStand_Flame", new List<CombineInstance> { Inst(sphere, new Vector3(0f, 1.95f, 0f), Vector3.zero, new Vector3(0.05f, 0.11f, 0.05f)) }), flame, Vector3.zero, Quaternion.identity, true);
        var lg = new GameObject("CandleLight");
        lg.transform.SetParent(stand, false);
        lg.transform.localPosition = new Vector3(0f, 1.95f, 0.1f);
        var l = lg.AddComponent<Light>();
        l.type = LightType.Point;
        l.color = new Color(1f, 0.65f, 0.3f);
        l.range = 4.5f;
        l.intensity = 1.4f;
        l.shadows = LightShadows.None;
        lg.AddComponent<FireFlicker>();
    }

    static void BuildClock(Transform parent)
    {
        var root = Child(parent, "GrandfatherClock");
        root.position = new Vector3(ClockX, galleryY, 0.2f);
        float d = 0.5f;

        var body = new List<CombineInstance>
        {
            Inst(cube, new Vector3(0f, 0.3f, d / 2f), Vector3.zero, new Vector3(0.72f, 0.6f, d)),
            Inst(cube, new Vector3(0f, 0.04f, d / 2f), Vector3.zero, new Vector3(0.8f, 0.08f, d + 0.06f)),
            Inst(cube, new Vector3(0f, 0.63f, d / 2f), Vector3.zero, new Vector3(0.76f, 0.06f, d + 0.04f)),
            Inst(cube, new Vector3(-0.25f, 1.33f, d / 2f), Vector3.zero, new Vector3(0.08f, 1.4f, d - 0.06f)),
            Inst(cube, new Vector3(0.25f, 1.33f, d / 2f), Vector3.zero, new Vector3(0.08f, 1.4f, d - 0.06f)),
            Inst(cube, new Vector3(0f, 1.33f, 0.05f), Vector3.zero, new Vector3(0.5f, 1.4f, 0.06f)),
            Inst(cube, new Vector3(0f, 2.05f, d / 2f), Vector3.zero, new Vector3(0.76f, 0.06f, d + 0.04f)),
            Inst(cube, new Vector3(-0.33f, 2.42f, d / 2f), Vector3.zero, new Vector3(0.1f, 0.7f, d)),
            Inst(cube, new Vector3(0.33f, 2.42f, d / 2f), Vector3.zero, new Vector3(0.1f, 0.7f, d)),
            Inst(cube, new Vector3(0f, 2.42f, 0.06f), Vector3.zero, new Vector3(0.6f, 0.7f, 0.08f)),
            Inst(cube, new Vector3(0f, 2.8f, d / 2f), Vector3.zero, new Vector3(0.84f, 0.08f, d + 0.06f)),
            Inst(cube, new Vector3(-0.2f, 2.92f, d / 2f), new Vector3(0f, 0f, 22f), new Vector3(0.5f, 0.08f, d)),
            Inst(cube, new Vector3(0.2f, 2.92f, d / 2f), new Vector3(0f, 0f, -22f), new Vector3(0.5f, 0.08f, d))
        };
        Place(root, "Case", Combine("Clock_Case", body), wood, Vector3.zero, Quaternion.identity, true);

        var dialZ = d - 0.02f;
        var gold = new List<CombineInstance>
        {
            Inst(cylinder, new Vector3(0f, 2.42f, dialZ - 0.01f), new Vector3(90f, 0f, 0f), new Vector3(0.52f, 0.015f, 0.52f)),
            Inst(sphere, new Vector3(0f, 3.08f, d / 2f), Vector3.zero, Vector3.one * 0.1f),
            Inst(sphere, new Vector3(-0.38f, 2.86f, d / 2f + 0.2f), Vector3.zero, Vector3.one * 0.07f),
            Inst(sphere, new Vector3(0.38f, 2.86f, d / 2f + 0.2f), Vector3.zero, Vector3.one * 0.07f)
        };
        for (int i = 0; i < 12; i++)
        {
            var a = i * Mathf.PI * 2f / 12f;
            gold.Add(Inst(cube, new Vector3(Mathf.Sin(a) * 0.19f, 2.42f + Mathf.Cos(a) * 0.19f, dialZ + 0.012f), new Vector3(0f, 0f, -i * 30f), new Vector3(0.015f, i % 3 == 0 ? 0.06f : 0.035f, 0.005f)));
        }
        Place(root, "Brass", Combine("Clock_Brass", gold), brass, Vector3.zero, Quaternion.identity, true);
        Place(root, "Dial", Combine("Clock_Dial", new List<CombineInstance> { Inst(cylinder, new Vector3(0f, 2.42f, dialZ + 0.002f), new Vector3(90f, 0f, 0f), new Vector3(0.46f, 0.008f, 0.46f)) }), paper, Vector3.zero, Quaternion.identity, true);

        Transform Hand(string name, float length, float width)
        {
            var pivot = Child(root, name);
            pivot.localPosition = new Vector3(0f, 2.42f, dialZ + 0.02f);
            var parts = new List<CombineInstance> { Inst(cube, new Vector3(0f, length / 2f - 0.02f, 0f), Vector3.zero, new Vector3(width, length, 0.006f)) };
            Place(pivot, "Hand", Combine("Clock_" + name, parts), darkSteel, Vector3.zero, Quaternion.identity, false);
            return pivot;
        }
        var hour = Hand("HourHand", 0.12f, 0.022f);
        var minute = Hand("MinuteHand", 0.18f, 0.014f);

        var pendulum = Child(root, "Pendulum");
        pendulum.localPosition = new Vector3(0f, 1.98f, 0.18f);
        var pp = new List<CombineInstance>
        {
            Inst(cube, new Vector3(0f, -0.55f, 0f), Vector3.zero, new Vector3(0.025f, 1.1f, 0.012f)),
            Inst(cylinder, new Vector3(0f, -1.14f, 0f), new Vector3(90f, 0f, 0f), new Vector3(0.2f, 0.015f, 0.2f))
        };
        Place(pendulum, "Bob", Combine("Clock_Pendulum", pp), brass, Vector3.zero, Quaternion.identity, false);

        Place(root, "Glass", Combine("Clock_Glass", new List<CombineInstance> { Inst(cube, new Vector3(0f, 1.33f, d - 0.03f), Vector3.zero, new Vector3(0.42f, 1.3f, 0.01f)) }), glass, Vector3.zero, Quaternion.identity, true);

        var clock = root.gameObject.AddComponent<GrandfatherClock>();
        clock.pendulum = pendulum;
        clock.hourHand = hour;
        clock.minuteHand = minute;
        AddCollider(root.gameObject, new Vector3(0f, 1.5f, d / 2f), new Vector3(0.85f, 3f, d + 0.06f));
    }
    static readonly Vector3 ArmillaryPos = new Vector3(2.7f, 0f, 17.0f);
    const float ArmillaryRadius = 1.35f;

    static void BuildGreatTable(Transform parent)
    {
        var root = Child(parent, "GreatTable");
        root.position = new Vector3(5.2f, floorY, 8.8f);
        float len = 8f, width = 1.3f, top = 0.8f;

        var wd = new List<CombineInstance>
        {
            Inst(cube, new Vector3(0f, top - 0.05f, 0f), Vector3.zero, new Vector3(width, 0.1f, len)),
            Inst(cube, new Vector3(0f, top - 0.16f, 0f), Vector3.zero, new Vector3(width - 0.2f, 0.12f, len - 0.2f))
        };
        foreach (float z in new[] { -len / 2f + 0.4f, 0f, len / 2f - 0.4f })
        {
            wd.Add(Inst(cube, new Vector3(0f, (top - 0.2f) / 2f, z), Vector3.zero, new Vector3(width - 0.3f, top - 0.2f, 0.14f)));
            wd.Add(Inst(cube, new Vector3(0f, 0.06f, z), Vector3.zero, new Vector3(width - 0.1f, 0.12f, 0.3f)));
        }
        wd.Add(Inst(cube, new Vector3(0f, 0.25f, 0f), Vector3.zero, new Vector3(0.12f, 0.12f, len - 0.8f)));

        foreach (float side in new[] { -1f, 1f })
        {
            float x = side * (width / 2f + 0.5f);
            wd.Add(Inst(cube, new Vector3(x, 0.46f, 0f), Vector3.zero, new Vector3(0.42f, 0.08f, len - 0.4f)));
            foreach (float z in new[] { -len / 2f + 0.5f, 0f, len / 2f - 0.5f })
                wd.Add(Inst(cube, new Vector3(x, 0.21f, z), Vector3.zero, new Vector3(0.36f, 0.42f, 0.08f)));
        }
        Place(root, "Wood", Combine("Table_Wood", wd), wood, Vector3.zero, Quaternion.identity, true);

        var runner = new List<CombineInstance> { Inst(cube, new Vector3(0f, top + 0.003f, 0f), Vector3.zero, new Vector3(0.5f, 0.006f, len - 0.3f)) };
        Place(root, "Runner", Combine("Table_Runner", runner), HouseMaterial(0), Vector3.zero, Quaternion.identity, true);

        var plates = new List<CombineInstance>();
        var goldParts = new List<CombineInstance>();
        var waxParts = new List<CombineInstance>();
        var flameParts = new List<CombineInstance>();
        for (float z = -len / 2f + 0.6f; z <= len / 2f - 0.5f; z += 0.8f)
            foreach (float side in new[] { -1f, 1f })
            {
                float x = side * 0.42f;
                plates.Add(Inst(cylinder, new Vector3(x, top + 0.012f, z), Vector3.zero, new Vector3(0.3f, 0.01f, 0.3f)));
                var g = new Vector3(x - side * 0.02f, top, z + 0.26f);
                goldParts.Add(Inst(cylinder, g + Vector3.up * 0.01f, Vector3.zero, new Vector3(0.08f, 0.01f, 0.08f)));
                goldParts.Add(Inst(cylinder, g + Vector3.up * 0.08f, Vector3.zero, new Vector3(0.025f, 0.07f, 0.025f)));
                goldParts.Add(Inst(cylinder, g + Vector3.up * 0.2f, Vector3.zero, new Vector3(0.09f, 0.06f, 0.09f)));
            }

        foreach (float z in new[] { -2.4f, 0f, 2.4f })
        {
            var c = new Vector3(0f, top, z);
            goldParts.Add(Inst(cylinder, c + Vector3.up * 0.02f, Vector3.zero, new Vector3(0.22f, 0.02f, 0.22f)));
            goldParts.Add(Inst(cylinder, c + Vector3.up * 0.3f, Vector3.zero, new Vector3(0.05f, 0.28f, 0.05f)));
            goldParts.Add(Inst(cube, c + Vector3.up * 0.55f, Vector3.zero, new Vector3(0.05f, 0.04f, 0.6f)));
            foreach (float dz in new[] { -0.28f, 0f, 0.28f })
            {
                float baseY = dz == 0f ? 0.62f : 0.57f;
                goldParts.Add(Inst(cylinder, c + new Vector3(0f, baseY, dz), Vector3.zero, new Vector3(0.09f, 0.015f, 0.09f)));
                waxParts.Add(Inst(cylinder, c + new Vector3(0f, baseY + 0.13f, dz), Vector3.zero, new Vector3(0.05f, 0.12f, 0.05f)));
                flameParts.Add(Inst(sphere, c + new Vector3(0f, baseY + 0.31f, dz), Vector3.zero, new Vector3(0.04f, 0.09f, 0.04f)));
            }
        }
        Place(root, "Plates", Combine("Table_Plates", plates), paper, Vector3.zero, Quaternion.identity, true);
        Place(root, "Gold", Combine("Table_Gold", goldParts), brass, Vector3.zero, Quaternion.identity, true);
        Place(root, "Candles", Combine("Table_Candles", waxParts), wax, Vector3.zero, Quaternion.identity, true);
        Place(root, "Flames", Combine("Table_Flames", flameParts), flame, Vector3.zero, Quaternion.identity, true);

        AddCollider(root.gameObject, new Vector3(0f, 0.45f, 0f), new Vector3(width + 1.4f, 0.9f, len));
    }

    static void BuildFireplace(Transform parent)
    {
        var root = Child(parent, "Fireplace");
        root.position = new Vector3(FireX, floorY, 19.8f);
        root.rotation = Quaternion.Euler(0f, 180f, 0f);

        var st = new List<CombineInstance>
        {
            Inst(cube, new Vector3(0f, 0.08f, 0.75f), Vector3.zero, new Vector3(4.2f, 0.16f, 1.5f)),
            Inst(cube, new Vector3(-1.6f, 1.3f, 0.45f), Vector3.zero, new Vector3(0.6f, 2.4f, 0.9f)),
            Inst(cube, new Vector3(1.6f, 1.3f, 0.45f), Vector3.zero, new Vector3(0.6f, 2.4f, 0.9f)),
            Inst(cube, new Vector3(-1.6f, 0.25f, 0.47f), Vector3.zero, new Vector3(0.75f, 0.35f, 0.95f)),
            Inst(cube, new Vector3(1.6f, 0.25f, 0.47f), Vector3.zero, new Vector3(0.75f, 0.35f, 0.95f)),
            Inst(cube, new Vector3(0f, 2.55f, 0.5f), Vector3.zero, new Vector3(4.1f, 0.3f, 1.05f)),
            Inst(cube, new Vector3(0f, 2.8f, 0.55f), Vector3.zero, new Vector3(4.3f, 0.2f, 1.15f)),
            Inst(cube, new Vector3(0f, 3.45f, 0.35f), Vector3.zero, new Vector3(3.3f, 1.1f, 0.7f)),
            Inst(cube, new Vector3(0f, 4.0f, 0.3f), Vector3.zero, new Vector3(3.0f, 0.12f, 0.62f))
        };
        Place(root, "Stone", Combine("Fireplace_Stone", st), stone, Vector3.zero, Quaternion.identity, true);

        var soot = new List<CombineInstance>
        {
            Inst(cube, new Vector3(0f, 1.25f, 0.06f), Vector3.zero, new Vector3(2.65f, 2.3f, 0.1f)),
            Inst(cube, new Vector3(0f, 0.17f, 0.45f), Vector3.zero, new Vector3(2.6f, 0.02f, 0.8f)),
            Inst(cube, new Vector3(0f, 2.36f, 0.45f), Vector3.zero, new Vector3(2.6f, 0.08f, 0.8f))
        };
        Place(root, "Soot", Combine("Fireplace_Soot", soot), darkSteel, Vector3.zero, Quaternion.identity, true);

        var trim = new List<CombineInstance>
        {
            Inst(cube, new Vector3(0f, 2.68f, 1.035f), Vector3.zero, new Vector3(4.12f, 0.05f, 0.03f)),
            Inst(sphere, new Vector3(0f, 3.45f, 0.72f), Vector3.zero, new Vector3(0.5f, 0.5f, 0.12f))
        };
        Place(root, "Trim", Combine("Fireplace_Trim", trim), brass, Vector3.zero, Quaternion.identity, true);

        var logs = new List<CombineInstance>
        {
            Inst(cylinder, new Vector3(-0.2f, 0.28f, 0.45f), new Vector3(0f, 0f, 90f), new Vector3(0.18f, 0.6f, 0.18f)),
            Inst(cylinder, new Vector3(0.25f, 0.28f, 0.55f), new Vector3(0f, 15f, 90f), new Vector3(0.16f, 0.55f, 0.16f)),
            Inst(cylinder, new Vector3(0f, 0.43f, 0.5f), new Vector3(0f, -25f, 90f), new Vector3(0.15f, 0.5f, 0.15f))
        };
        Place(root, "Logs", Combine("Fireplace_Logs", logs), wood, Vector3.zero, Quaternion.identity, true);

        var pedestal = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Fire_Pedestal.prefab");
        if (pedestal != null)
        {
            foreach (var part in new[] { "Fire", "Embers" })
            {
                var src = pedestal.transform.Find(part);
                if (src == null) continue;
                var copy = Object.Instantiate(src.gameObject, root);
                copy.name = part;
                copy.transform.localPosition = new Vector3(0f, 0.45f, 0.5f);
                var ps = copy.GetComponent<ParticleSystem>();
                if (ps != null)
                {
                    var shape = ps.shape;
                    shape.shapeType = ParticleSystemShapeType.Box;
                    shape.scale = new Vector3(1.1f, 0.3f, 0.05f);
                    var emission = ps.emission;
                    emission.rateOverTimeMultiplier *= 2.5f;
                    var main = ps.main;
                    main.startSizeMultiplier *= 1.4f;
                }
            }
        }

        var lightGo = new GameObject("FireLight");
        lightGo.transform.SetParent(root, false);
        lightGo.transform.localPosition = new Vector3(0f, 1f, 1.1f);
        var light = lightGo.AddComponent<Light>();
        light.type = LightType.Point;
        light.color = new Color(1f, 0.55f, 0.22f);
        light.range = 9f;
        light.intensity = 3f;
        light.shadows = LightShadows.None;
        lightGo.AddComponent<FireFlicker>();

        AddCollider(root.gameObject, new Vector3(0f, 2f, 0.55f), new Vector3(4.3f, 4f, 1.1f));
    }

    static void BuildArmillary(Transform parent)
    {
        var root = Child(parent, "ArmillarySphere");
        root.position = new Vector3(ArmillaryPos.x, floorY, ArmillaryPos.z);
        float cy = 2.25f;

        var st = new List<CombineInstance>
        {
            Inst(cylinder, new Vector3(0f, 0.12f, 0f), Vector3.zero, new Vector3(1.5f, 0.12f, 1.5f)),
            Inst(cylinder, new Vector3(0f, 0.35f, 0f), Vector3.zero, new Vector3(1.1f, 0.12f, 1.1f)),
            Inst(cylinder, new Vector3(0f, 0.6f, 0f), Vector3.zero, new Vector3(0.55f, 0.2f, 0.55f))
        };
        Place(root, "Pedestal", Combine("Armillary_Pedestal", st), stone, Vector3.zero, Quaternion.identity, true);

        var stand = new List<CombineInstance>
        {
            Inst(cylinder, new Vector3(0f, 0.85f, 0f), Vector3.zero, new Vector3(0.12f, 0.1f, 0.12f)),
            Inst(cylinder, new Vector3(0f, 1.0f, 0f), Vector3.zero, new Vector3(0.07f, 0.12f, 0.07f))
        };
        for (int i = 0; i < 3; i++)
        {
            float a = i * 120f;
            var dir = Quaternion.Euler(0f, a, 0f) * Vector3.forward;
            var from = new Vector3(0f, 0.95f, 0f) + dir * 0.15f;
            var to = new Vector3(0f, cy - 0.15f, 0f) + dir * (ArmillaryRadius - 0.05f) * 0.75f + Vector3.down * 0.65f;
            stand.Add(Bar(from, to, 0.05f));
        }
        Place(root, "Stand", Combine("Armillary_Stand", stand), darkSteel, Vector3.zero, Quaternion.identity, true);

        var meridian = new List<CombineInstance>();
        Ring(meridian, ArmillaryRadius + 0.08f, 0.06f, Quaternion.Euler(0f, 0f, 90f));
        Ring(meridian, ArmillaryRadius + 0.08f, 0.05f, Quaternion.identity);
        Place(root, "FixedRings", Combine("Armillary_FixedRings", meridian), brass, new Vector3(0f, cy, 0f), Quaternion.Euler(0f, 30f, 0f), true);

        var spin = Child(root, "SpinningRings");
        spin.localPosition = new Vector3(0f, cy, 0f);
        spin.localRotation = Quaternion.Euler(23f, 0f, 0f);
        var s1 = spin.gameObject.AddComponent<SlowSpin>();
        s1.axis = Vector3.up;
        s1.degreesPerSecond = 8f;

        float[] radii = { ArmillaryRadius, ArmillaryRadius * 0.82f, ArmillaryRadius * 0.64f };
        Vector3[] tilts = { new Vector3(90f, 0f, 0f), new Vector3(90f, 60f, 0f), new Vector3(0f, 0f, 0f) };
        for (int i = 0; i < 3; i++)
        {
            var ringParts = new List<CombineInstance>();
            Ring(ringParts, radii[i], 0.045f, Quaternion.identity);
            var holder = Child(spin, "Ring_" + i);
            holder.localRotation = Quaternion.Euler(tilts[i]);
            var sp = holder.gameObject.AddComponent<SlowSpin>();
            sp.axis = Vector3.up;
            sp.degreesPerSecond = (i % 2 == 0 ? 1f : -1f) * (12f + i * 9f);
            Place(holder, "Ring", Combine("Armillary_Ring_" + i, ringParts), i == 1 ? steel : brass, Vector3.zero, Quaternion.identity, false);
        }

        var axisBar = new List<CombineInstance> { Inst(cylinder, Vector3.zero, Vector3.zero, new Vector3(0.035f, ArmillaryRadius + 0.15f, 0.035f)) };
        Place(spin, "Axis", Combine("Armillary_Axis", axisBar), darkSteel, Vector3.zero, Quaternion.identity, false);

        var core = new GameObject("Core");
        core.transform.SetParent(spin, false);
        core.AddComponent<MeshFilter>().sharedMesh = sphere;
        core.AddComponent<MeshRenderer>().sharedMaterial = CoreMaterial();
        core.transform.localScale = Vector3.one * 0.42f;

        var coreLight = new GameObject("CoreGlow");
        coreLight.transform.SetParent(root, false);
        coreLight.transform.localPosition = new Vector3(0f, cy, 0f);
        var l = coreLight.AddComponent<Light>();
        l.type = LightType.Point;
        l.color = new Color(0.55f, 0.75f, 1f);
        l.range = 5f;
        l.intensity = 1.6f;
        l.shadows = LightShadows.None;

        var col = root.gameObject.AddComponent<CapsuleCollider>();
        col.center = new Vector3(0f, 1.8f, 0f);
        col.radius = ArmillaryRadius + 0.1f;
        col.height = 3.6f;
    }

    static void Ring(List<CombineInstance> list, float radius, float thickness, Quaternion rot)
    {
        int seg = 40;
        for (int i = 0; i < seg; i++)
        {
            float a0 = i * Mathf.PI * 2f / seg, a1 = (i + 1) * Mathf.PI * 2f / seg;
            var p0 = rot * new Vector3(Mathf.Cos(a0) * radius, 0f, Mathf.Sin(a0) * radius);
            var p1 = rot * new Vector3(Mathf.Cos(a1) * radius, 0f, Mathf.Sin(a1) * radius);
            list.Add(Bar(p0, p1, thickness));
        }
    }

    static CombineInstance Bar(Vector3 a, Vector3 b, float thickness)
    {
        var d = b - a;
        return new CombineInstance { mesh = cube, transform = Matrix4x4.TRS((a + b) / 2f, Quaternion.LookRotation(d), new Vector3(thickness, thickness, d.magnitude + thickness * 0.5f)) };
    }

    static Material HouseMaterial(int i)
    {
        return Lit("M_Decor_Cloth_" + i, HouseColors[i] * 0.8f, 0f, 0.2f);
    }

    static Material CoreMaterial()
    {
        var m = Lit("M_Decor_ArmillaryCore", new Color(0.4f, 0.6f, 1f), 0.3f, 0.9f);
        m.EnableKeyword("_EMISSION");
        m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
        m.SetColor("_EmissionColor", new Color(0.4f, 0.6f, 1f) * 2.2f);
        return m;
    }

    static void BuildSignpost(Transform parent)
    {
        var root = Child(parent, "Signpost");
        root.position = new Vector3(12.6f, floorY, 17.0f);
        var post = new List<CombineInstance>
        {
            Inst(cylinder, new Vector3(0f, 1.3f, 0f), Vector3.zero, new Vector3(0.11f, 1.3f, 0.11f)),
            Inst(cube, new Vector3(0f, 0.05f, 0f), new Vector3(0f, 20f, 0f), new Vector3(0.45f, 0.1f, 0.45f)),
            Inst(sphere, new Vector3(0f, 2.62f, 0f), Vector3.zero, Vector3.one * 0.16f)
        };
        Place(root, "Post", Combine("Sign_Post", post), wood, Vector3.zero, Quaternion.identity, true);
        AddCollider(root.gameObject, new Vector3(0f, 1.2f, 0f), new Vector3(0.3f, 2.4f, 0.3f));

        var signs = new[]
        {
            ("Grand Staircase", 2.35f, 0f),
            ("Forbidden Corridor  2F", 2.05f, 6f),
            ("Trophy Room  3F", 1.75f, -5f),
            ("Entrance Hall", 1.45f, 90f)
        };
        int i = 0;
        foreach (var (text, h, yaw) in signs)
        {
            var board = Child(root, "Sign_" + i);
            board.localPosition = new Vector3(0f, h, 0f);
            board.localRotation = Quaternion.Euler(0f, yaw, 0f);
            var parts = new List<CombineInstance>
            {
                Inst(cube, new Vector3(0.78f, 0f, 0f), Vector3.zero, new Vector3(1.35f, 0.22f, 0.045f)),
                Inst(cube, new Vector3(1.455f, 0f, 0f), new Vector3(0f, 0f, 45f), new Vector3(0.155f, 0.155f, 0.044f))
            };
            Place(board, "Board", Combine("Sign_Board_" + i, parts), signWood, Vector3.zero, Quaternion.identity, true);
            var signMat = SignMaterial(i);
            var face = Plane("Sign_Face_" + i, 1.33f, 0.2f, 1f, 1f);
            Place(board, "FaceFront", face, signMat, new Vector3(0.775f, 0f, -0.0235f), Quaternion.LookRotation(Vector3.up, Vector3.back), true);
            Place(board, "FaceBack", face, signMat, new Vector3(0.775f, 0f, 0.0235f), Quaternion.LookRotation(Vector3.up, Vector3.forward), true);
            i++;
        }
    }

    static Material SignMaterial(int i)
    {
        var m = Lit("M_Decor_Sign_" + i, Color.white, 0f, 0.3f);
        var tex = AssetDatabase.LoadAssetAtPath<Texture2D>($"{TextureFolder}/Signs/Sign_{i}.png");
        if (tex != null) m.SetTexture("_BaseMap", tex);
        var glow = AssetDatabase.LoadAssetAtPath<Texture2D>($"{TextureFolder}/Signs/Sign_{i}_Emission.png");
        if (glow != null)
        {
            m.SetTexture("_EmissionMap", glow);
            m.SetColor("_EmissionColor", Color.white * 0.9f);
            m.EnableKeyword("_EMISSION");
            m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
        }
        EditorUtility.SetDirty(m);
        return m;
    }

    static void AddText(Transform parent, string text, Vector3 pos, Quaternion rot)
    {
        var go = new GameObject("Text");
        go.transform.SetParent(parent, false);
        go.transform.localPosition = pos;
        go.transform.localRotation = rot;
        var tm = go.AddComponent<TextMesh>();
        var font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        tm.font = font;
        tm.text = text;
        tm.fontSize = 64;
        tm.characterSize = 0.02f;
        tm.anchor = TextAnchor.MiddleCenter;
        tm.alignment = TextAlignment.Center;
        tm.color = new Color(0.95f, 0.88f, 0.68f);
        go.GetComponent<MeshRenderer>().sharedMaterial = font.material;
        var bounds = go.GetComponent<MeshRenderer>().bounds;
        float width = bounds.size.x > 0.01f || bounds.size.z > 0.01f ? Mathf.Max(bounds.size.x, bounds.size.z) : text.Length * 0.07f;
        if (width > 1.22f) go.transform.localScale = Vector3.one * (1.22f / width);
    }

    static void BuildFloatingCandles(Transform parent)
    {
        var root = Child(parent, "FloatingCandles");
        root.gameObject.AddComponent<FloatingCandles>();
        var placed = new List<Vector3>();
        int tries = 0;
        while (placed.Count < 48 && tries++ < 5000)
        {
            var p = new Vector3(R(1.4f, 18.6f), floorY + R(2.6f, 3.4f), R(4.8f, 18.6f));
            if (p.x > 15.2f && p.x < 18.8f && p.z < 16.8f) continue;
            if (p.x > 8f && p.x < 12f && p.z < 6.2f) continue;
            if (new Vector2(p.x - 12.6f, p.z - 17.0f).magnitude < 0.9f) continue;
            if (new Vector2(p.x - ArmillaryPos.x, p.z - ArmillaryPos.z).magnitude < ArmillaryRadius + 0.6f) continue;
            if (p.z > 17.6f && Mathf.Abs(p.x - FireX) < 2.6f) continue;
            bool near = false;
            foreach (var q in placed)
                if ((q - p).sqrMagnitude < 1.25f * 1.25f) { near = true; break; }
            if (near) continue;
            placed.Add(p);
        }

        int i = 0;
        foreach (var p in placed)
        {
            var c = new GameObject("Candle_" + i++);
            c.transform.SetParent(root, false);
            c.transform.position = p;
            float h = R(0.12f, 0.24f);
            var body = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            body.name = "Wax";
            Object.DestroyImmediate(body.GetComponent<Collider>());
            body.transform.SetParent(c.transform, false);
            body.transform.localScale = new Vector3(0.06f, h, 0.06f);
            body.GetComponent<MeshRenderer>().sharedMaterial = wax;
            body.GetComponent<MeshRenderer>().shadowCastingMode = ShadowCastingMode.Off;

            var f = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            f.name = "Flame";
            Object.DestroyImmediate(f.GetComponent<Collider>());
            f.transform.SetParent(c.transform, false);
            f.transform.localPosition = new Vector3(0f, h + 0.06f, 0f);
            f.transform.localScale = new Vector3(0.045f, 0.1f, 0.045f);
            f.GetComponent<MeshRenderer>().sharedMaterial = flame;
            f.GetComponent<MeshRenderer>().shadowCastingMode = ShadowCastingMode.Off;
        }
    }

    static void BuildDust(Transform parent)
    {
        var go = new GameObject("DustMotes");
        go.transform.SetParent(parent, false);
        go.transform.position = new Vector3(10f, floorY + 3.2f, 11.5f);
        var ps = go.AddComponent<ParticleSystem>();
        ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

        var main = ps.main;
        main.duration = 10f;
        main.loop = true;
        main.prewarm = true;
        main.startLifetime = new ParticleSystem.MinMaxCurve(10f, 16f);
        main.startSpeed = new ParticleSystem.MinMaxCurve(0.01f, 0.06f);
        main.startSize = new ParticleSystem.MinMaxCurve(0.015f, 0.045f);
        main.startColor = new Color(1f, 0.92f, 0.75f, 0.55f);
        main.maxParticles = 500;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.gravityModifier = -0.002f;

        var emission = ps.emission;
        emission.rateOverTime = 36f;

        var shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Box;
        shape.scale = new Vector3(18f, 5.5f, 15f);

        var noise = ps.noise;
        noise.enabled = true;
        noise.strength = 0.08f;
        noise.frequency = 0.3f;
        noise.scrollSpeed = 0.1f;

        var col = ps.colorOverLifetime;
        col.enabled = true;
        var grad = new Gradient();
        grad.SetKeys(
            new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
            new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(1f, 0.2f), new GradientAlphaKey(1f, 0.8f), new GradientAlphaKey(0f, 1f) });
        col.color = grad;

        var r = go.GetComponent<ParticleSystemRenderer>();
        r.sharedMaterial = DustMaterial();
        r.shadowCastingMode = ShadowCastingMode.Off;
        ps.Play();
    }

    static void CreateMaterials()
    {
        steel = Lit("M_Decor_Steel", new Color(0.62f, 0.63f, 0.66f), 0.92f, 0.72f);
        darkSteel = Lit("M_Decor_DarkSteel", new Color(0.12f, 0.12f, 0.13f), 0.8f, 0.5f);
        brass = Lit("M_Decor_Brass", new Color(0.78f, 0.58f, 0.27f), 0.9f, 0.62f);
        paper = Lit("M_Decor_Paper", new Color(0.92f, 0.87f, 0.74f), 0f, 0.15f);
        stone = PrefabMaterial("Assets/Prefabs/Wall_Tower.prefab", Lit("M_Decor_Stone", new Color(0.45f, 0.43f, 0.41f), 0f, 0.2f));

        var beamTex = AssetDatabase.LoadAssetAtPath<Texture2D>(TextureFolder + "/T_RoofBeam.png");
        wood = Lit("M_Decor_Wood", beamTex != null ? new Color(1.5f, 1.4f, 1.3f) : new Color(0.3f, 0.18f, 0.1f), 0f, 0.3f);
        if (beamTex != null) wood.SetTexture("_BaseMap", beamTex);
        signWood = Lit("M_Decor_SignWood", new Color(0.24f, 0.14f, 0.08f), 0f, 0.25f);

        wax = Lit("M_Decor_CandleWax", new Color(0.95f, 0.92f, 0.82f), 0f, 0.3f);
        wax.SetColor("_EmissionColor", new Color(0.35f, 0.28f, 0.18f));
        wax.EnableKeyword("_EMISSION");
        flame = Lit("M_Decor_Flame", new Color(1f, 0.6f, 0.2f), 0f, 0f);
        flame.EnableKeyword("_EMISSION");
        flame.SetColor("_EmissionColor", new Color(1f, 0.6f, 0.2f) * 5f);
        wax.enableInstancing = true;
        flame.enableInstancing = true;

        glass = Lit("M_Decor_Glass", new Color(0.85f, 0.92f, 1f, 0.16f), 0f, 0.96f);
        MakeTransparent(glass);

        var leatherColors = new[]
        {
            new Color(0.35f, 0.08f, 0.06f), new Color(0.1f, 0.2f, 0.12f), new Color(0.12f, 0.12f, 0.25f),
            new Color(0.38f, 0.24f, 0.12f), new Color(0.2f, 0.12f, 0.08f), new Color(0.45f, 0.38f, 0.25f)
        };
        leather = new Material[leatherColors.Length];
        for (int i = 0; i < leatherColors.Length; i++) leather[i] = Lit("M_Decor_Leather_" + i, leatherColors[i], 0f, 0.35f);

        rug = Lit("M_Decor_Rug", Color.white, 0f, 0.1f);
        rug.SetTexture("_BaseMap", RugTexture());
    }

    static Material GemMaterial(int i)
    {
        var c = HouseColors[i];
        var m = Lit("M_Decor_Gems_" + i, c, 0.2f, 0.9f);
        m.EnableKeyword("_EMISSION");
        m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
        m.SetColor("_EmissionColor", c * 0.9f);
        return m;
    }

    static Material BannerMaterial(int i)
    {
        var m = Lit("M_Decor_Banner_" + i, Color.white, 0f, 0.15f);
        m.SetTexture("_BaseMap", BannerTexture(i));
        m.SetFloat("_AlphaClip", 1f);
        m.SetFloat("_Cutoff", 0.5f);
        m.EnableKeyword("_ALPHATEST_ON");
        m.SetFloat("_Cull", 0f);
        m.doubleSidedGI = true;
        return m;
    }

    static Material DustMaterial()
    {
        string path = MaterialFolder + "/M_Decor_Dust.mat";
        var m = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (m == null)
        {
            var shader = Shader.Find("Universal Render Pipeline/Particles/Unlit");
            m = new Material(shader);
            AssetDatabase.CreateAsset(m, path);
        }
        var soft = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Materials/T_SoftParticle.asset");
        if (soft != null) m.SetTexture("_BaseMap", soft);
        m.SetColor("_BaseColor", new Color(1f, 0.95f, 0.85f, 0.6f));
        MakeTransparent(m);
        m.SetFloat("_Blend", 2f);
        m.SetFloat("_DstBlend", (float)BlendMode.One);
        EditorUtility.SetDirty(m);
        return m;
    }

    static void MakeTransparent(Material m)
    {
        m.SetFloat("_Surface", 1f);
        m.SetFloat("_Blend", 0f);
        m.SetFloat("_ZWrite", 0f);
        m.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
        m.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
        m.SetFloat("_SrcBlendAlpha", (float)BlendMode.One);
        m.SetFloat("_DstBlendAlpha", (float)BlendMode.OneMinusSrcAlpha);
        m.SetOverrideTag("RenderType", "Transparent");
        m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
        m.renderQueue = (int)RenderQueue.Transparent;
        EditorUtility.SetDirty(m);
    }

    static Material Lit(string name, Color color, float metallic, float smoothness)
    {
        string path = $"{MaterialFolder}/{name}.mat";
        var m = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (m == null)
        {
            m = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            AssetDatabase.CreateAsset(m, path);
        }
        m.SetColor("_BaseColor", color);
        m.SetFloat("_Metallic", metallic);
        m.SetFloat("_Smoothness", smoothness);
        EditorUtility.SetDirty(m);
        return m;
    }

    static Material PrefabMaterial(string prefabPath, Material fallback)
    {
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
        if (prefab != null)
        {
            var r = prefab.GetComponentInChildren<Renderer>();
            if (r != null && r.sharedMaterial != null) return r.sharedMaterial;
        }
        return fallback;
    }

    static Texture2D RugTexture()
    {
        int w = 256, h = 512;
        var tex = new Texture2D(w, h, TextureFormat.RGB24, true);
        var red = new Color(0.42f, 0.05f, 0.06f);
        var dark = new Color(0.25f, 0.03f, 0.04f);
        var gold = new Color(0.78f, 0.58f, 0.22f);
        for (int x = 0; x < w; x++)
            for (int y = 0; y < h; y++)
            {
                float u = x / (float)w;
                float v = y / (float)h;
                float edge = Mathf.Min(u, 1f - u);
                Color c = red;
                if (edge < 0.06f) c = dark;
                else if (edge < 0.1f) c = gold;
                else if (edge < 0.13f) c = dark;
                else if (edge > 0.16f)
                {
                    float cu = (u - 0.5f) / 0.34f;
                    float cv = (Mathf.Repeat(v * 2f, 1f) - 0.5f) * 2f;
                    float diamond = Mathf.Abs(cu) + Mathf.Abs(cv);
                    if (Mathf.Abs(diamond - 0.75f) < 0.05f) c = gold;
                    else if (diamond < 0.32f) c = gold * 0.85f;
                    else if (diamond < 0.75f) c = dark;
                }
                float n = 0.85f + 0.3f * Mathf.PerlinNoise(x * 0.15f, y * 0.15f);
                tex.SetPixel(x, y, c * n);
            }
        return SaveTexture(tex, "T_Decor_Rug", TextureWrapMode.Repeat);
    }

    static Texture2D BannerTexture(int i)
    {
        int w = 256, h = 512;
        var tex = new Texture2D(w, h, TextureFormat.RGBA32, true);
        var field = HouseColors[i];
        var trim = TrimColors[i];
        for (int x = 0; x < w; x++)
            for (int y = 0; y < h; y++)
            {
                float u = x / (w - 1f);
                float v = y / (h - 1f);
                float notch = 0.14f * (1f - Mathf.Abs(u - 0.5f) * 2f);
                if (v < notch)
                {
                    tex.SetPixel(x, y, new Color(0, 0, 0, 0));
                    continue;
                }
                Color c = field;
                float border = Mathf.Min(Mathf.Min(u, 1f - u), (v - notch) * 0.5f);
                if (Mathf.Min(u, 1f - u) < 0.06f || Mathf.Abs(v - notch) < 0.02f || v > 0.95f) c = trim;
                if (v > 0.88f && v < 0.9f) c = trim;
                float ex = (u - 0.5f) * 2f;
                float ey = (v - 0.58f) / 0.17f;
                if (Emblem(i, ex, ey)) c = trim;
                float n = 0.88f + 0.24f * Mathf.PerlinNoise(x * 0.08f, y * 0.03f);
                c *= n;
                c.a = 1f;
                tex.SetPixel(x, y, c);
            }
        return SaveTexture(tex, "T_Decor_Banner_" + i, TextureWrapMode.Clamp);
    }

    static bool Emblem(int i, float x, float y)
    {
        float r = Mathf.Sqrt(x * x + y * y);
        float a = Mathf.Atan2(y, x);
        switch (i)
        {
            case 0:
                float star = 0.32f + 0.32f * Mathf.Pow(Mathf.Abs(Mathf.Cos(a * 2.5f + Mathf.PI / 2f * 0.2f)), 3f);
                return r < star * 1.25f;
            case 1:
                return r < 0.62f && new Vector2(x - 0.22f, y - 0.12f).magnitude > 0.5f;
            case 2:
                float yy = y + 0.2f;
                return Mathf.Abs(yy - (0.55f - Mathf.Abs(x) * 0.9f)) < 0.13f && Mathf.Abs(x) < 0.62f ||
                       Mathf.Abs(yy + 0.35f - (0.55f - Mathf.Abs(x) * 0.9f)) < 0.13f && Mathf.Abs(x) < 0.62f;
            default:
                return (Mathf.Abs(x) < 0.12f && Mathf.Abs(y) < 0.65f) || (Mathf.Abs(y - 0.15f) < 0.12f && Mathf.Abs(x) < 0.45f) || Mathf.Abs(x) + Mathf.Abs(y + 0.62f) < 0.2f;
        }
    }

    static Texture2D SaveTexture(Texture2D tex, string name, TextureWrapMode wrap)
    {
        tex.Apply();
        string path = $"{TextureFolder}/{name}.png";
        System.IO.File.WriteAllBytes(path, tex.EncodeToPNG());
        Object.DestroyImmediate(tex);
        AssetDatabase.ImportAsset(path);
        var imp = (TextureImporter)AssetImporter.GetAtPath(path);
        imp.wrapMode = wrap;
        imp.maxTextureSize = 512;
        imp.alphaIsTransparency = true;
        imp.SaveAndReimport();
        return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
    }

    static Mesh Plane(string name, float width, float length, float uRepeat, float vRepeat)
    {
        var mesh = new Mesh { name = name };
        float w = width / 2f, l = length / 2f;
        mesh.vertices = new[] { new Vector3(-w, 0f, -l), new Vector3(-w, 0f, l), new Vector3(w, 0f, l), new Vector3(w, 0f, -l) };
        mesh.uv = new[] { new Vector2(0f, 0f), new Vector2(0f, vRepeat), new Vector2(uRepeat, vRepeat), new Vector2(uRepeat, 0f) };
        mesh.triangles = new[] { 0, 1, 2, 0, 2, 3 };
        mesh.RecalculateNormals();
        mesh.RecalculateTangents();
        mesh.RecalculateBounds();
        return SaveMesh(mesh);
    }

    static CombineInstance Inst(Mesh mesh, Vector3 pos, Vector3 euler, Vector3 scale)
    {
        return new CombineInstance { mesh = mesh, transform = Matrix4x4.TRS(pos, Quaternion.Euler(euler), scale) };
    }

    static Mesh Combine(string name, List<CombineInstance> parts)
    {
        var mesh = new Mesh { name = name, indexFormat = IndexFormat.UInt32 };
        mesh.CombineMeshes(parts.ToArray(), true, true);
        mesh.RecalculateBounds();
        return SaveMesh(mesh);
    }

    static Mesh SaveMesh(Mesh mesh)
    {
        string path = $"{MeshFolder}/{mesh.name}.asset";
        if (AssetDatabase.LoadAssetAtPath<Mesh>(path) != null) AssetDatabase.DeleteAsset(path);
        AssetDatabase.CreateAsset(mesh, path);
        return mesh;
    }

    static Transform Child(Transform parent, string name)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        return go.transform;
    }

    static void Place(Transform parent, string name, Mesh mesh, Material mat, Vector3 localPos, Quaternion localRot, bool isStatic)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.transform.localPosition = localPos;
        go.transform.localRotation = localRot;
        go.AddComponent<MeshFilter>().sharedMesh = mesh;
        var r = go.AddComponent<MeshRenderer>();
        r.sharedMaterial = mat;
        r.shadowCastingMode = ShadowCastingMode.Off;
        go.isStatic = isStatic;
    }

    static void AddCollider(GameObject go, Vector3 center, Vector3 size)
    {
        var c = go.AddComponent<BoxCollider>();
        c.center = center;
        c.size = size;
    }

    static void EnsureFolder(string parent, string name)
    {
        if (!AssetDatabase.IsValidFolder(parent + "/" + name)) AssetDatabase.CreateFolder(parent, name);
    }
}
