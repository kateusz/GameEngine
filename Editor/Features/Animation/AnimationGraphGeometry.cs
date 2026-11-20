using System.Numerics;

namespace Editor.Features.Animation;

internal static class AnimationGraphGeometry
{
    public static Vector2 WorldToScreen(Vector2 point,Vector2 pan,float zoom) => point*zoom+pan;
    public static Vector2 ScreenToWorld(Vector2 point,Vector2 pan,float zoom) => (point-pan)/ValidZoom(zoom);
    public static bool HitTestEdge(Vector2 point,IReadOnlyList<Vector2> curve,float tolerance)
    {
        if(!float.IsFinite(tolerance) || tolerance<0)return false;
        for(var i=1;i<curve.Count;i++)
        {
            var start=curve[i-1]; var delta=curve[i]-start; var length=delta.LengthSquared();
            var t=length>1e-12f ? System.Math.Clamp(Vector2.Dot(point-start,delta)/length,0,1) : 0;
            if(Vector2.DistanceSquared(point,start+t*delta)<=tolerance*tolerance)return true;
        }
        return false;
    }
    public static Vector2[] Curve(Vector2 start,Vector2 end,int segments=24,float lane=0)
    {
        var points=new Vector2[segments+1]; var offset=new Vector2(MathF.Max(60,MathF.Abs(end.X-start.X)*.5f),0);
        for(var i=0;i<=segments;i++)
        {
            var t=(float)i/segments; var u=1-t;
            points[i]=u*u*u*start+3*u*u*t*(start+offset+new Vector2(0,lane))+3*u*t*t*(end-offset+new Vector2(0,lane))+t*t*t*end;
        }
        return points;
    }
    private static float ValidZoom(float zoom) => float.IsFinite(zoom) && zoom>0 ? zoom : throw new ArgumentOutOfRangeException(nameof(zoom));
}
