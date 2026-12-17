using UnityEngine;

public class BootScene : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void AutoStart() { new GameObject("Game Bootstrap").AddComponent<BootScene>(); }

    void Start()
    {
        Application.targetFrameRate = 30;
        RenderSettings.ambientLight = new Color(.55f, .55f, .55f);
        RenderSettings.fog = true;
        RenderSettings.fogColor = new Color(.58f, .62f, .65f);
        RenderSettings.fogDensity = .008f;

        var sun = new GameObject("Sun").AddComponent<Light>();
        sun.type = LightType.Directional;
        sun.intensity = 1.15f;
        sun.transform.rotation = Quaternion.Euler(48, -32, 0);

        Make("Ground", PrimitiveType.Plane, new Vector3(0,-.15f,0), new Vector3(12,1,12), new Color(.25f,.32f,.22f));
        for (int i=0;i<8;i++)
        {
            float x = (i%4)*13-20;
            float z = (i/4)*24-5;
            House(new Vector3(x,0,z), i);
        }
        for (int i=0;i<22;i++)
        {
            float x = Mathf.Sin(i*2.13f)*38;
            float z = Mathf.Cos(i*1.71f)*34;
            if (Mathf.Abs(x)<8 && Mathf.Abs(z)<12) continue;
            Tree(new Vector3(x,0,z));
        }
        var road = Make("Village Road", PrimitiveType.Cube, new Vector3(0,.01f,0), new Vector3(7,.08f,100), new Color(.22f,.22f,.2f));
        var player = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        player.name = "Nikoloz";
        player.transform.position = new Vector3(0,1, -8);
        player.GetComponent<Renderer>().material.color = new Color(.18f,.22f,.28f);
        player.AddComponent<PlayerWalk>();
        var camera = new GameObject("Third Person Camera").AddComponent<FollowPlayer>();
        camera.target = player.transform;
        camera.transform.position = new Vector3(0,4,-14);
        camera.transform.LookAt(player.transform.position);
        Car(new Vector3(3,0,-1));
        NPC(new Vector3(-5,1,5), "Village Elder", new Color(.4f,.3f,.2f));
        NPC(new Vector3(7,1,24), "Mari", new Color(.65f,.25f,.22f));
    }

    GameObject Make(string n, PrimitiveType t, Vector3 p, Vector3 s, Color c)
    {
        var g=GameObject.CreatePrimitive(t); g.name=n; g.transform.position=p; g.transform.localScale=s;
        g.GetComponent<Renderer>().material.color=c; return g;
    }
    void House(Vector3 p, int seed)
    {
        Color wall = new Color(.62f,.55f,.42f);
        Make("Village House", PrimitiveType.Cube, p+new Vector3(0,1.5f,0), new Vector3(7,3,6), wall);
        Make("Roof", PrimitiveType.Cube, p+new Vector3(0,3.35f,0), new Vector3(7.7f,.45f,6.7f), new Color(.25f,.16f,.12f));
        Make("Door", PrimitiveType.Cube, p+new Vector3(0,.9f,-3.04f), new Vector3(1.1f,1.8f,.12f), new Color(.2f,.12f,.07f));
        for(int j=0;j<2;j++) Make("Window", PrimitiveType.Cube, p+new Vector3(j==0?-2:2,1.9f,-3.08f), new Vector3(1.1f,1,.1f), new Color(.12f,.2f,.24f));
    }
    void Tree(Vector3 p)
    {
        Make("Tree Trunk",PrimitiveType.Cylinder,p+Vector3.up*1.1f,new Vector3(.35f,1.2f,.35f),new Color(.25f,.15f,.08f));
        Make("Tree Crown",PrimitiveType.Sphere,p+Vector3.up*3,new Vector3(2.2f,2.7f,2.2f),new Color(.13f,.27f,.12f));
    }
    void Car(Vector3 p)
    {
        Make("Blue Lada Body",PrimitiveType.Cube,p+new Vector3(0,.8f,0),new Vector3(2.1f,.8f,4),new Color(.08f,.22f,.55f));
        Make("Cabin",PrimitiveType.Cube,p+new Vector3(0,1.45f,.1f),new Vector3(1.7f,.75f,2),new Color(.12f,.18f,.22f));
        foreach(float x in new float[]{-1.05f,1.05f})
        foreach(float z in new float[]{-1.25f,1.25f})
        { var w=Make("Wheel",PrimitiveType.Cylinder,p+new Vector3(x,.42f,z),new Vector3(.55f,.22f,.55f),Color.black); w.transform.rotation=Quaternion.Euler(0,0,90); }
    }
    void NPC(Vector3 p,string n,Color c)
    {
        var g=GameObject.CreatePrimitive(PrimitiveType.Capsule); g.name=n; g.transform.position=p;
        g.GetComponent<Renderer>().material.color=c;
    }
}
