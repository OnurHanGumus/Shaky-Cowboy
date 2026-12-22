using System.Collections.Generic;
using UnityEngine;
using Random = System.Random;

// Stylized sandstone silhouettes, wispy clouds and street details, all in one vertex-colour mesh.
// The skyline is drawn in elevation units relative to the duel camera, then placed beyond town.
internal sealed class DesertVista
{
    private readonly List<Vector3> points = new List<Vector3>(6000);
    private readonly List<Color32> colors = new List<Color32>(6000);
    private readonly List<Vector2> wind = new List<Vector2>(6000);
    private readonly List<int> indices = new List<int>(9500);
    private Random random;
    private bool night;
    private Color haze, sun, cliff, shade, sand;
    private float warmth;

    internal void Build(Mesh mesh, int phase, Color horizon, Color road)
    {
        random = new Random(57);
        night = phase == 4;
        warmth = phase / 4f;
        haze = horizon;
        sand = road;
        sun = RGB(night ? 0xfff8dc : 0xfff4bd);
        shade = RGB(night ? 0x444272 : 0xb06253);
        cliff = RGB(night ? 0x90668a : 0xf39861);
        Sky();
        RockFormations();
        random = new Random(57 + phase);
        Street();
        Upload(mesh);
    }

    private void Upload(Mesh mesh)
    {
        mesh.Clear();
        mesh.SetVertices(points);
        mesh.SetColors(colors);
        mesh.SetUVs(0, wind);
        mesh.SetTriangles(indices, 0);
        points.Clear();
        colors.Clear();
        wind.Clear();
        indices.Clear();
    }

    internal static Color RGB(int hex)
    {
        return new Color32((byte)(hex >> 16), (byte)(hex >> 8), (byte)hex, 255);
    }

    private static Color Alpha(Color color, float a) { color.a = a; return color; }
    private float Range(float low, float high) => Mathf.Lerp(low, high, (float)random.NextDouble());

    private int Vertex(Vector3 p, Color color, Vector2 drift = default)
    {
        int id = points.Count;
        points.Add(p);
        colors.Add(color.linear);
        wind.Add(drift);
        return id;
    }

    private void Face(int a, int b, int c)
    {
        indices.Add(a);
        indices.Add(b);
        indices.Add(c);
    }

    private void Triangle(Vector3 a, Vector3 b, Vector3 c, Color color)
    {
        Face(Vertex(a, color), Vertex(b, color), Vertex(c, color));
    }

    private void Strip(Vector3 a, Vector3 b, Vector3 c, Vector3 d, Color top, Color bottom)
    {
        int i = Vertex(a, top);
        Vertex(b, top);
        Vertex(c, bottom);
        Vertex(d, bottom);
        Face(i, i+1, i+2);
        Face(i, i+2, i+3);
    }

    private void Oval(Vector3 center, Vector3 x, Vector3 y, Color core, Color edge,
        int sides = 12, Vector2 drift = default)
    {
        int middle = Vertex(center, core, drift);
        for (int i = 0; i <= sides; i++)
        {
            float a = i * 2f * Mathf.PI / sides;
            int next = Vertex(center + x * Mathf.Cos(a) + y * Mathf.Sin(a), edge, drift);
            if (i > 0) Face(middle, next - 1, next);
        }
    }

    private static Vector3 SkyPoint(float x, float y) => new Vector3(x * 1.4f, y * 1.4f, 126f);

    private void Sky()
    {
        Strip(SkyPoint(-420, 44), SkyPoint(110, 44), SkyPoint(110, 7), SkyPoint(-420, 7),
            Alpha(haze, 0), Alpha(haze, .94f));
        Strip(SkyPoint(-420, 7), SkyPoint(110, 7), SkyPoint(110, -5), SkyPoint(-420, -5),
            Alpha(haze, .94f), haze);

        if (night)
        {
            for (int i = 0; i < 98; ++i)
            {
                float radius = Range(.03f, .108f);
                var star = Alpha(sun, Range(.32f, .85f));
                Oval(SkyPoint(Range(-37,37), Range(17,62)), Vector3.right * radius,
                    Vector3.up * radius * 1.4f, star, star, 4);
            }
        }

        var disc = SkyPoint(-16.5f, night ? 29 : 26 - warmth * 6);
        float size = night ? 4.2f : 5.9f;
        for (int i = 3; i > 0; --i)
        {
            float radius = size * (1 + i * .86f);
            Oval(disc, Vector3.right * radius, Vector3.up * radius,
                Alpha(sun, night ? .15f : .46f), Alpha(sun, 0f), 48);
        }
        Oval(disc, Vector3.right * size, Vector3.up * size, sun, sun, 56);
        Cloud(-29, 31, 1.1f);
        Cloud(20, 26, 1.35f);
        Cloud(5, 17, .56f);
        Cloud(-20, 18, .53f);
        Cloud(36, 37, .8f);
        Cloud(-54, 23, 1.25f);
        Cloud(-116, 38, 2f);
    }

    private void Cloud(float x, float y, float scale)
    {
        Vector3 At(float u, float v) => SkyPoint(x + scale * u, y + scale * v);
        Color top = Alpha(night ? RGB(0xada5d8) : sun, night ? .38f : .84f);
        Color baseTint = Alpha(Color.Lerp(haze, sun, .35f), night ? .16f : .52f);
        // Long flat bases and staggered, bevelled tops echo the roofs below.
        float[] heights = {0, .19f, .28f, .91f, 1.16f, 1.08f, 2.17f, 2.44f, 2.3f,
            1.68f, 1.55f, .82f, .87f, .34f, .22f, 0};
        for (int i = 1; i < heights.Length; i++)
        {
            float u = (i - 8) * 1.3f;
            Strip(At(u - 1.3f, heights[i-1]), At(u, heights[i]), At(u, 0), At(u - 1.3f, 0), top, baseTint);
        }
        Triangle(At(-5,-.4f),At(11,-.48f),At(4,-.66f), top);
        Triangle(At(-14,.35f),At(-8,.34f),At(-9,.6f), top);
    }

    private void RockFormations()
    {
        for (int layer = 0; layer < 2; ++layer)
        {
            float left = -420f;
            float elevation = 10;
            Color ridge = Color.Lerp(haze, shade, layer == 0 ? .28f : .51f);
            while (left < 115)
            {
                float right = left + Range(1.4f, 4.1f);
                float h = 7f - layer * 3f + 5f * Mathf.PerlinNoise(right * .078f, layer + 5f) + Range(-1f, 1f);
                Strip(SkyPoint(left,elevation), SkyPoint(right,h), SkyPoint(right,-4), SkyPoint(left,-4), ridge, haze);
                left = right;
                elevation = h;
            }
        }
        float shift = warmth * 5;
        Mesa(-34 + shift, 17, 10);
        Mesa(-26 + shift, 13, 5);
        Mesa(-19 + shift, 12, 1.7f);
        Mesa(-16.9f + shift, 10.7f, .9f);
        Mesa(-5, 8, 7);
        Mesa(7 - shift, 11, 1.7f);
        Mesa(14 - shift, 15.7f, 7.4f);
        Mesa(18 - shift, 13.8f, 2.8f);
        Mesa(32, 12f, 10);
        Mesa(-81, 18, 8);
        Mesa(-123, 22, 12);
    }

    private void Mesa(float x, float h, float w)
    {
        Vector3 At(float u, float v) => SkyPoint(x + u * w, v * h);
        Color lit = Color.Lerp(cliff, haze, .31f);
        Color dark = Color.Lerp(shade, haze, .35f);
        Color baseTint = Color.Lerp(haze, shade, .23f);
        Strip(At(-.58f,.65f),At(.59f,.65f),At(1.55f,.19f),At(-1.65f,.19f),dark,baseTint);
        Strip(At(-.59f,.65f),At(-.18f,.7f),At(-.39f,.31f),At(-1.55f,.25f),lit,baseTint);
        Strip(At(.28f,.64f),At(.61f,.63f),At(1.45f,.2f),At(.75f,.29f),shade,baseTint);
        Strip(At(-.47f,1),At(.44f,.99f),At(.61f,.61f),At(-.6f,.61f),dark,dark);
        Strip(At(-.47f,1),At(-.16f,1),At(-.22f,.61f),At(-.6f,.61f),lit,lit);
        Strip(At(.16f,.99f),At(.22f,.99f),At(.28f,.68f),At(.2f,.54f),lit,dark);
        Strip(At(-.51f,1),At(.45f,1),At(.48f,.965f),At(-.52f,.965f),lit,lit);
        Strip(At(-.65f,.68f),At(.55f,.68f),At(.62f,.65f),At(-.69f,.64f),lit,dark);
        Triangle(At(-.12f,.92f),At(.04f,.92f),At(-.2f,.48f), Color.Lerp(dark,lit,.28f));
        if (w > 4)
        {
            // Broken spires and terraces at different heights on the broad formations.
            float lip = Range(1.03f, 1.16f);
            Strip(At(-.32f,lip),At(.14f,lip),At(.17f,.98f),At(-.38f,.98f),dark,dark);
            Strip(At(-.33f,lip),At(-.2f,lip),At(-.19f,.98f),At(-.38f,.98f),lit,lit);
            Strip(At(.31f,.85f),At(.66f,.84f),At(.77f,.49f),At(.33f,.62f),dark,baseTint);
            Triangle(At(.32f,.85f),At(.38f,.85f),At(.32f,.55f),lit);
            Triangle(At(-.64f,.55f),At(.29f,.52f),At(-.77f,.51f),Alpha(dark,.63f));
        }
    }

    private void Street()
    {
        var dark = Color.Lerp(shade, RGB(0x422326), .62f);
        var light = Color.Lerp(sand, sun, .32f);
        for (int i = 0; i < 210; ++i)
        {
            float x = Range(-8, 8);
            float z = Range(-9, 17);
            if (Mathf.Abs(z) < 1.15f) continue;
            var p = Ground(x, z);
            float width = Range(.035f, .25f);
            var line = Vector3.right * width;
            var tint = i % 3 == 0 ? dark : light;
            Triangle(p - line, p + line, p + Vector3.forward * width * .53f, Alpha(tint, .32f));
        }

        // Dry grass and gravel hug the shoulders of the street.
        Cluster(-2.74f, -4.8f, .91f);
        Cluster(1.68f, -6.75f, .7f);
        Cluster(-1.28f, -7.3f, .46f);
        Cluster(4.2f, 1.4f, .79f);
        for (int i = 0; i < 22; ++i)
            Cluster(Range(-10,10), Range(5f, 23), Range(.36f, 1.12f));

        for (int i = 0; i < 19; ++i)
        {
            float z = Range(1.3f, 9);
            var p = Ground(0, z) + Vector3.up * Range(.22f, .59f);
            var drift = new Vector2(Range(0, 1), Range(.09f, .17f));
            Oval(p, Vector3.right * Range(.55f, 2.1f), Vector3.up * Range(.055f,.25f),
                Alpha(light, .26f), Alpha(light,0), 10, drift);
        }
    }

    private static Vector3 Ground(float x, float z)
    {
        bool street = Mathf.Abs(x + .22f) < 5 && Mathf.Abs(z - .78f) < 5;
        return new Vector3(x, street ? -2.949f : -2.985f, z);
    }

    private void Cluster(float x, float z, float size)
    {
        var p = Ground(x,z);
        Color earth = Color.Lerp(shade, RGB(0x572633), .52f);
        Color straw = Color.Lerp(sand, sun, .51f);
        Oval(p, Vector3.right * size * .58f, Vector3.forward * size * .26f,
            Alpha(earth,.53f), Alpha(earth,0));
        for (int i = 0; i < 8; ++i)
        {
            var foot = p + Vector3.right * Range(-.06f,.06f) * size;
            var tip = foot + new Vector3(Range(-.19f,.22f), Range(.1f,.38f),0)*size;
            Triangle(foot, tip, foot + Vector3.right * .032f * size, i % 3 == 0 ? earth : straw);
        }
        for (int i = 0; i < 4; ++i)
        {
            var stone = p + new Vector3(Range(-.48f,.48f),0,-.06f) * size;
            float width = size * Range(.04f,.135f);
            var a = stone - Vector3.right * width;
            var b = stone + Vector3.right * width;
            var cap = stone + Vector3.up * width * .8f;
            Triangle(a,b,cap,earth);
            Triangle(a,cap,stone + Vector3.left * width * .65f + Vector3.up * width * .7f, sand);
        }
    }

    internal void BuildContact(Mesh mesh)
    {
        var shadow = RGB(0x381e26);
        Oval(Vector3.zero, Vector3.right * .61f, Vector3.forward * .41f, Alpha(shadow,.66f), Alpha(shadow,0), 20);
        Upload(mesh);
    }
}
