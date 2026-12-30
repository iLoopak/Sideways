using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.Mathf;
using static RoadChart;
using V=UnityEngine.Vector3;

public partial class Drive
{
    static readonly Color panel=new(.029f,.065f,.083f),sea=new(.038f,.072f,.083f),ice=new(.55f,.81f,1);
    static readonly string[] types={"","Mastery line","Timed event","Rival duel","Drift school","Traffic trial"};
    static Color Tint(int i)=>Kind(entries[i].id) switch{1=>mint,2=>amber,3=>new Color(1,.63f,.51f),4=>paper,_=>ice};
    static readonly (string text,int x,int z)[] districts={
        ("FREIGHT", -157,59),("SVIT WORKS",-53,49),("RIVER QUAYS",151,-101),("EAST ARCH",476,50),
        ("FOREST",84,148),("BRICK TERRACE",91,318),("QUARRY",-122,638),("PINE DIVIDE",125,777)};
    static readonly Color legend=new(.012f,.026f,.037f);
    void Stroke(Vector2 a,Vector2 b,float width,Color c){
        Vector2 v=b-a;
        if(v.sqrMagnitude<.001f)return;
        // Work in the same logical coordinates as text and hit areas.
        // Screen-space pivots drift when the canvas is scaled for a window.
        var old=GUI.matrix;
        float len=v.magnitude;
        var edge=Matrix4x4.identity;
        edge.m00=edge.m11=v.x/len;
        edge.m10=v.y/len;
        edge.m01=-edge.m10;
        edge.m03=a.x;edge.m13=a.y;
        GUI.matrix=old*edge;
        RectFill(0,-width*.5f,len+.6f,width,c);
        GUI.matrix=old;
    }
    static bool ClipAxis(float a,float delta,float min,float max,ref float lo,ref float hi){
        if(Abs(delta)<.00001f)return a>=min&&a<=max;
        float t=(min-a)/delta,u=(max-a)/delta;
        lo=Max(lo,Min(t,u));hi=Min(hi,Max(t,u));
        return lo<hi;
    }
    void Compass(Vector2 p,float size){
        RectFill(p.x-17,p.y-17,34,34,ink);
        RectFill(p.x-15,p.y-15,30,30,new Color(.68f,.033f,.016f));
        float angle=car.heading;
        Vector2 nose=new(Sin(angle),-Cos(angle)),side=new(Cos(angle),Sin(angle));
        for(int i=0;i<2;i++){
            float s=size*(i==0?1.27f:1);
            Color c=i==0?ink:paper;
            for(int j=-1;j<=1;j+=2)Stroke(p+nose*s,p+side*(j*.72f*s)-nose*(.77f*s),.45f*s,c);
            Stroke(p+nose*s,p-nose*.52f*s,s*.42f,c);
        }
    }
    void AtlasImage(Rect area,Vector2 at,float scale){
        RectFill(area.x,area.y,area.width,area.height,sea);
        Rect uv=Crop(at,scale,area);
        float x=Max(0,uv.x),y=Max(0,uv.y),r=Min(1,uv.xMax),u=Min(1,uv.yMax);
        if(r<=x||u<=y)return;
        var dest=new Rect(area.x+(x-uv.x)*scale*Width,area.y+(uv.yMax-u)*scale*Height,(r-x)*scale*Width,(u-y)*scale*Height);
        GUI.DrawTextureWithTexCoords(dest,chart,new Rect(x,y,r-x,u-y));
    }
    void PreviewLine(Rect box){
        int id=entries[marker].id;
        Vector2 last=Plot(Point(locations[marker]),center,atlasZoom,box);
        Color pathColor=red;
        void Draw(V v){
            var next=Plot(Point(v),center,atlasZoom,box);
            if((next-last).sqrMagnitude<14)return;
            Vector2 d=next-last;
            float lo=0,hi=1;
            if(ClipAxis(last.x,d.x,box.x,box.xMax,ref lo,ref hi)&&
               ClipAxis(last.y,d.y,box.y,box.yMax,ref lo,ref hi))
                Stroke(last+lo*d,last+hi*d,3.8f,pathColor);
            last=next;
        }
        if(Kind(id)==1)foreach(var p in diagrams[Lines.Slot(id)].points)Draw(p);
        else if(id==10)Draw(new V(RoadTraffic.gates[5],0,-32.1f));
        else if(id==3||id==11)for(int z=194;z>=30;z-=2)Draw(new V(Valley.Road(z),0,z));
        else if(id==Ridge.Race||id==Chain.Id)for(int z=Ridge.Grid;z>=Ridge.Finish;z-=2)Draw(new V(Ridge.X(1,z),0,z));
        else return;
        if(id==Chain.Id){
            var finish=last;
            pathColor=mint;
            last=Plot(Point(new V(Ridge.X(1,Spur.Start+6),0,Spur.Start+6)),center,atlasZoom,box);
            for(int z=Spur.Start+6;z>=Spur.End-6;z-=2)Draw(new V(Spur.Centre(z),0,z));
            last=finish;
        }
        if(!box.Contains(last))return;
        RectFill(last.x-6,last.y-6,12,12,ink);RectFill(last.x-4,last.y-4,8,8,red);
    }
    // Place labels around a fixed survey point, including shared grids.
    // The dot never moves. Keyboard and pointer select the same registry index.
    void PlotEvents(Rect box,Vector2 player){
        for(int i=0;i<entries.Length;i++){
            visiblePin[i]=false;
            if(!Matches(i))continue;
            var anchor=Plot(Point(locations[i]),center,atlasZoom,box);
            if(!box.Contains(anchor))continue;
            Vector2 best=anchor;
            float bestCost=float.PositiveInfinity;
            for(int k=0;k<110;k++){
                float angle=k*2.399963f,r=30+10*Sqrt(k)*1.6f;
                Vector2 v=anchor+new Vector2(Cos(angle),Sin(angle))*r;
                if(v.x<box.x+32||v.x>box.xMax-32||v.y<box.y+21||v.y>box.yMax-21)continue;
                float score=r;
                bool Hit(Vector2 q,float dx,float dy)=>Abs(v.x-q.x)<dx&&Abs(v.y-q.y)<dy;
                if(Hit(player,45,34))score+=500;
                for(int j=0;j<i;j++)if(visiblePin[j]&&Hit(symbols[j],59,40))score+=500;
                if(score<bestCost){best=v;bestCost=score;}
                if(score==r)break;
            }
            visiblePin[i]=true;symbols[i]=best;
            Stroke(anchor,best,i==marker?3:1.6f,i==marker?red:paper);
            RectFill(anchor.x-4,anchor.y-4,8,8,ink);RectFill(anchor.x-2,anchor.y-2,4,4,i==marker?red:paper);
        }
        for(int i=0;i<entries.Length;i++){
            if(!visiblePin[i])continue;
            Vector2 v=symbols[i];
            bool chosen=i==marker;
            bool hover=!pad&&Mouse.current!=null&&new Rect(v.x-27,v.y-17,54,34).Contains(PointerPosition(Mouse.current));
            Color tag=chosen?paper:hover?mint:legend;
            RectFill(v.x-27,v.y-17,54,34,chosen?red:ink);
            RectFill(v.x-24,v.y-14,48,28,tag);
            RectFill(v.x-27,v.y-17,5,34,chosen?red:Tint(i));
            Type(v.x-23,v.y-13,accessible[i]?badges[i]:lockedBadges[i],18,chosen||hover?ink:accessible[i]?Tint(i):amber,47,ui,TextAnchor.MiddleCenter);
            if(waypoint==i)RectFill(v.x-16,v.y+15,32,4,amber);
            Field(v.x-27,v.y-17,54,34,i,20);
        }
    }
    void MapBoard(){
        RectFill(-2000,0,5300,H,ink);
        Header("OPEN ROADS     /     WORLD MAP");
        Rect frame=chartBox;
        for(int i=0;i<(chapter.Won?6:7);i++){
            float x=42+i*114;
            RectFill(x,102,108,43,filter==i?mint:panel);
            if(i>0&&i<6)RectFill(x,102,4,43,filter==i?ink:i switch {1=>mint,2=>amber,3=>new Color(1,.63f,.51f),4=>paper,_=>ice});
            Type(x,110,filters[i],19,filter==i?ink:paper,108,ui,TextAnchor.MiddleCenter);
            Field(x,102,108,43,i,21);
        }
        Rect box=frame;
        AtlasImage(box,center,atlasZoom);
        Vector2 carMark=Plot(Point(car.pos),center,atlasZoom,box);
        PreviewLine(box);
        PlotEvents(box,carMark);
        foreach(var town in districts){
            var a=Plot(new Vector2(town.x,town.z),center,atlasZoom,box);
            if(a.x<box.x+69||a.x>box.xMax-69||a.y<box.y+20||a.y>box.yMax-19||atlasZoom<.8f&&town.z<120&&town.x<0)continue;
            bool clear=true;
            for(int i=0;i<symbols.Length;i++)
                if(visiblePin[i]&&Abs(symbols[i].x-a.x)<84&&Abs(symbols[i].y-a.y)<31){clear=false;break;}
            if(clear)Type(a.x-70,a.y-11,town.text,16,paper,140,mono,TextAnchor.MiddleCenter);
        }
        if(box.Contains(carMark))Compass(new Vector2(Clamp(carMark.x,box.x+17,box.xMax-17),Clamp(carMark.y,box.y+17,box.yMax-17)),10);
        if(atlasZoom<.5f){
            for(int i=0;i<4;i++){
                float y=frame.y+35+i*42;
                Type(frame.x+12,y,i==0?"GO TO":i==1?"HIGHLAND":i==2?"HILLSIDE":"RIVER & MILL",18,i==0?mint:paper,137,i==0?mono:ui);
                if(i==0)continue;
                RectFill(frame.x+12,y+29,117,1,line);
                Field(frame.x+9,y-5,135,40,i,48);
            }
        }
        RectFill(854,102,384,H-178,panel);
        RectFill(854,102,6,54,red);
        int id=entries[marker].id;
        var item=entries[marker];
        bool open=accessible[marker];
        float x0=878;
        Type(x0,118,badges[marker]+"   /   "+(id==Chain.Id?"ARCADE RACE":types[Kind(id)].ToUpper()),18,Tint(marker),343,mono);
        Type(x0-2,151,item.Name.ToUpper(),42,paper,342,display);
        Type(x0,211,item.place+"   /   "+item.difficulty,19,soft,340,ui);
        RectFill(x0,253,334,1,line);
        int metres=RoundToInt((car.pos-locations[marker]).magnitude);
        Type(x0,265,metres+" m away    /    "+(waypoint==marker?"Pinned":"Dry day"),19,paper,342,ui);
        string best=scores[marker]>0?"Best   "+scores[marker].ToString("N0"):"No best yet";
        string rank=Award(marker);
        Type(x0,301,open?(id==Chain.Id?"First across   /   Unranked":id==9?"Practice   /   Unranked":best+(rank=="—"?"":"    /    "+rank)):"LOCKED",20,open?mint:amber,339,ui);
        Paragraph(x0,343,333,open?item.brief:Unlock(id),open?paper:amber);
        if(!Contact(id)&&open&&id!=9&&!Ridge.Rival(id)&&id!=10)
            Type(x0,423,"Bronze    "+trial.Goal(id,0).ToString("N0")+" pts",19,amber,330,ui);
        if(Contact(id))KeyButton(x0,421,334,pad?"RS":"V","Career briefing",28);
        if(open){
            string help=waypoint==marker?"Pinned   /   Stop at the start to enter.":"Pin, drive there and stop to enter.";
            Type(x0,H-230,help,19,soft,337,ui);
        }
        KeyButton(x0,H-191,334,pad?"Y":"Q","Quick start",23,false,open);
        KeyButton(x0,H-136,334,pad?"A":"Enter",waypoint==marker?"Clear pin":"Set waypoint",22,true,open);
        float band=frame.yMax+45;
        RectFill(42,band-45,frame.width,45,ink);
        Type(54,band-37,pad?"Left stick   Pan      LB / RB   Zoom":"Drag or WASD   Pan     Wheel or − / +   Zoom",18,soft,367,ui);
        Type(436,band-36,"N",18,paper,25,ui);
        Stroke(new(464,band-15),new(464,band-32),2,paper);
        Stroke(new(460,band-27),new(464,band-32),2,paper);
        Stroke(new(468,band-27),new(464,band-32),2,paper);
        float length=atlasZoom>4?10:atlasZoom>1?50:100;
        float scale=length*atlasZoom;
        RectFill(492,band-29,scale,3,mint);
        Type(492,band-26,length+" m",16,paper,72,ui);
        MiniButton(714,band-44,57,"−",25);MiniButton(775,band-44,57,"+",24);
        KeyButton(43,H-63,157,pad?"B":"Esc","Back",1);
        KeyButton(210,H-63,216,pad?"D-pad":"Arrows","Next event",47);
        KeyButton(436,H-63,170,pad?"X":"F","Filter",26);
        KeyButton(616,H-63,202,pad?"LS":"C","My car",27);
        KeyButton(828,H-63,207,pad?"View":"O","Overview",29);
        Type(1045,H-53,car.spec.name,19,mint,194,ui,TextAnchor.MiddleRight);
    }
    void Navigator(){
        if(waypoint<0)return;
        var target=locations[waypoint];
        var box=new Rect(1009,H-242,243,166);
        RectFill(box.x-4,box.y-4,251,218,ink);
        var origin=Point(car.pos);
        AtlasImage(box,origin,2.1f);
        var here=box.center;
        int cell=guide.Closest(car.pos);
        for(int step=0;step<65&&cell>=0;step++,cell=guide.Next(cell)){
            if(step%5!=0)continue;
            var dot=Plot(guide.Position(cell),origin,2.1f,box);
            if(Abs(dot.x-here.x)>118||Abs(dot.y-here.y)>79)break;
            RectFill(dot.x-3,dot.y-3,6,6,ink);
            RectFill(dot.x-2,dot.y-2,4,4,amber);
        }
        var d=Plot(Point(target),origin,2.1f,box)-here;
        float scale=Max(1,Max(Abs(d.x)/110,Abs(d.y)/69));
        Vector2 p=here+d/scale;
        RectFill(p.x-9,p.y-9,18,18,ink);RectFill(p.x-6,p.y-6,12,12,amber);
        Compass(here,9);
        Type(1016,H-68,entries[waypoint].Name,18,paper,166,ui);
        Type(1184,H-68,RoundToInt((car.pos-target).magnitude)+" m",18,amber,63,ui,TextAnchor.MiddleRight);
        Field(1005,H-246,251,218,0,30);
    }
}
