using UnityEngine;
using UnityEngine.UI;

// A single Canvas mesh per sign. Bevels, wood grain and hardware scale with its rect.
[RequireComponent(typeof(CanvasRenderer))]
public sealed class WesternPanel : MaskableGraphic
{
    public enum Finish { Victory, Defeat, Timber, Parchment, Brass, Inset, Health, Poster, Chest, OpenChest }
    public Finish finish;
    private VertexHelper _mesh;
    private float _health = 1;
    private bool _enemy;

    public static readonly Color32 Ink = new Color32(48, 24, 18, 255);
    public static readonly Color32 Cream = new Color32(255, 242, 203, 255);
    public static readonly Color32 Gold = new Color32(255, 192, 71, 255);
    private static readonly Color32 Rust = new Color32(141, 66, 29, 255);
    private static readonly Color32 Edge = new Color32(229, 148, 61, 255);
    private static readonly Color32 Walnut = new Color32(92, 43, 25, 255);
    private static readonly Color32 Red = new Color32(255, 100, 73, 255);
    private static readonly Color32 Cyan = new Color32(46, 222, 244, 255);

    public void SetHealth(float fraction, bool enemy)
    {
        _health = Mathf.Clamp01(fraction);
        _enemy = enemy;
        SetVerticesDirty();
    }

    protected override void OnPopulateMesh(VertexHelper vh)
    {
        vh.Clear();
        _mesh = vh;
        var rect = rectTransform.rect;
        float w = rect.width / 2, h = rect.height / 2;
        if (w <= 0 || h <= 0) return;
        if (finish == Finish.Chest || finish == Finish.OpenChest)
        {
            Chest(w, finish == Finish.OpenChest);
            return;
        }
        if (finish == Finish.Health)
        {
            var tint = _enemy ? Red : Cyan;
            Plate(w, h, 11, Ink);
            Plate(w-3, h-3, 9, new Color32(118, 73, 46, 255));
            Plate(w-6, h-6, 7, Ink);
            Box(-w+10,-h+9, w-10,-h+23, Walnut);
            Box(-w+10,-h+9, -w+10+(2*w-20)*_health,-h+23, tint);
            return;
        }
        if (finish == Finish.Inset)
        {
            Plate(w,h,14,Edge);
            Plate(w-4,h-4,12,Ink);
            return;
        }

        bool sign = finish == Finish.Victory || finish == Finish.Defeat;
        bool paper = finish == Finish.Parchment || finish == Finish.Poster;
        bool button = finish == Finish.Brass;
        var accent = finish == Finish.Defeat ? Red : Gold;
        if (sign)
        {
            foreach (int side in new[] {-1,1})
            {
                float x = (w-78)*side;
                Box(x-11, h-12, x+11, h+185, Ink);
                Box(x-7, h-12, x+7, h+185, Edge);
                for (float y=h; y<h+184; y+=17)
                    Tri(x-7,y, x+7,y+7, x-7,y+6, Rust);
            }
        }
        Plate(w, h, 25, new Color32(42, 18, 13, 144), -10);
        Plate(w, h, 25, Ink);
        Plate(w-6, h-6, 21, Rust);
        Plate(w-8, h-8, 20, Edge, 2);
        Plate(w-12, h-12, 18, Ink);
        if (paper)
        {
            Plate(w-16,h-16,14,new Color32(222,156,78,255));
            Plate(w-21,h-21,12,Cream);
            Plate(w-27,h-27,10,new Color32(245,209,146,255));
            if (finish == Finish.Parchment)
                Box(-w+40,h-125,w-40,h-122,new Color32(174,109,55,255));
        }
        else if (button)
        {
            Plate(w-16,h-16,14,Gold);
            Box(-w+36,h-22,w-36,h-16,Cream);
            Box(-w+34,-h+16,w-34,-h+24,Edge);
        }
        else
        {
            Plate(w-16,h-16,12,Walnut);
            // Short, staggered tapered grain marks leave the centre clear for type.
            for(int i=0; i<22; ++i)
            {
                float x = (i%2 == 0 ? -1 : 1) * (w - 21 - (i*29 % 57));
                float y = Mathf.Lerp(-h+26,h-26, (i*17 % 23)/23f);
                Tri(x,y, x*.48f,y+3, x,y+6, i%3 == 0 ? Rust : Ink);
            }
            Box(-w+35,h-21,w-35,h-16,Rust);
            Box(-w+35,-h+16,w-35,-h+21,Rust);
        }
        for(int side=-1;side<=1;side+=2)
        {
            float x=side*(w-35);
            if (sign)
            {
                Star(side*(w-104),-20,43,accent);
                Box(side*90,h-62,side*(w-80),h-59,Edge);
            }
            if (h>100)
            {
                Stud(x,h-36);
                Stud(x,-h+36);
            }
            else Stud(x,0);
        }
    }

    // The chest is drawn in the same canvas as the wooden signs, without a camera or world mesh.
    private void Chest(float w, bool open)
    {
        float lid = open ? 116 : 66;
        Plate(w,55,24,Ink,lid);
        Plate(w-9,46,18,open ? Walnut : Rust,lid);
        Plate(w-15,35,12,open ? Ink : Walnut,lid);
        Box(-w+26,lid+31,w-26,lid+38,Edge);
        if (open)
        {
            // Coins rise above the lip of the box.
            for (int i = -4; i <= 4; ++i)
            {
                float x = i*35, y = 34+(4-Mathf.Abs(i))*10+(i%2)*9;
                Plate(27,26,14,Rust,y,x);
                Plate(23,22,12,Gold,y,x);
                Box(x-5,y-12,x+5,y+12,Cream);
            }
        }
        Plate(w,76,14,Ink,-55);
        Plate(w-9,66,10,Walnut,-55);
        for (int i=0; i<3; i++)
            Box(-w+15,-113+i*41,w-15,-78+i*41,i==1 ? Rust : new Color32(121,55,26,255));
        foreach (int side in new[] {-1,1})
        {
            float x = side*(w-49);
            Box(x-20,lid-43,x+20,lid+43,Edge);
            Box(x-20,-122,x+20,9,Edge);
            Box(x-15,-122,x-9,8,Gold);
            Stud(x,lid+19);
            Stud(x,-96);
            Stud(x,-20);
        }
        Box(-w+3,3,w-3,14,Gold);
        Plate(54,53,17,Ink,-40);
        Plate(47,46,13,Gold,-40);
        Star(0,-40,36,Ink);
    }

    private int Vert(float x,float y,Color32 c)
    {
        int i = _mesh.currentVertCount;
        _mesh.AddVert(rectTransform.rect.center + new Vector2(x,y), (Color)c * color, Vector2.zero);
        return i;
    }

    private void Tri(float x,float y,float u,float v,float a,float b,Color32 tint)
    {
        _mesh.AddTriangle(Vert(x,y,tint),Vert(u,v,tint),Vert(a,b,tint));
    }

    private void Box(float left,float bottom,float right,float top,Color32 tint)
    {
        int i=Vert(left,bottom,tint);
        Vert(left,top,tint);
        Vert(right,top,tint);
        Vert(right,bottom,tint);
        _mesh.AddTriangle(i,i+1,i+2);
        _mesh.AddTriangle(i,i+2,i+3);
    }

    private void Plate(float w,float h,float cut,Color32 tint,float y=0,float x=0)
    {
        Box(x-w+cut,y-h,x+w-cut,y+h,tint);
        for(int s=-1;s<=1;s+=2)
        {
            float inner=x+s*(w-cut), outer=x+s*w;
            Box(inner,y-h+cut,outer,y+h-cut,tint);
            Tri(inner,y-h,outer,y-h+cut,inner,y-h+cut,tint);
            Tri(inner,y+h,outer,y+h-cut,inner,y+h-cut,tint);
        }
    }

    private void Stud(float x,float y)
    {
        for(int i=0;i<8;i++)
        {
            float a=i*Mathf.PI/4, b=(i+1)*Mathf.PI/4;
            Tri(x,y,x+10*Mathf.Cos(a),y+10*Mathf.Sin(a),x+10*Mathf.Cos(b),y+10*Mathf.Sin(b), Ink);
            Tri(x,y,x+7*Mathf.Cos(a),y+7*Mathf.Sin(a),x+7*Mathf.Cos(b),y+7*Mathf.Sin(b), i<4?Gold:Rust);
        }
    }

    private void Star(float x,float y,float radius,Color32 tint)
    {
        for(int i=0;i<10;i++)
        {
            float a=i*Mathf.PI/5, b=(i+1)*Mathf.PI/5;
            float r1=i%2==0?radius:radius*.46f;
            float r2=i%2==0?radius*.46f:radius;
            Tri(x,y,x+r1*Mathf.Sin(a),y+r1*Mathf.Cos(a),x+r2*Mathf.Sin(b),y+r2*Mathf.Cos(b),
                i%2==0?tint:(Color32)Color.Lerp(tint,Ink,.26f));
        }
    }
}
