using System;
using UnityEngine;

// A ticket belongs to a single start. Ordinary launches (including drive-ins)
// always start without one. Only the opening line uses the classic record book.
public readonly struct ShiftRun
{
    public readonly int route;
    public bool Active=>route!=0;
    public bool Private=>Active && route!=FirstShift.Factory;
    public int Light=>route switch {Freight.Id=>3,Quays.Loop=>2,FirstShift.Summit=>4,_=>1};
    public ShiftRun(int id){route=id;}
}

[Serializable]
public sealed class FirstShift
{
    public const int Factory=5,Summit=11;
    public const string Key="svit.afterhours.first.1";
    const string Badge="first-shift.01", Invite="private-grid.01";
    public bool introduced;
    public int factory,freight,banks,branch;
    public string contact,badge,invitation;
    public string car;
    public int net,ticks,iva,radek;
    public bool Won=>invitation==Invite;
    public int Stage=>Won?4:branch!=0?3:factory>0?2:1;
    public string Speaker=>contact=="iva"?"IVA":"RADEK";
    public bool Available(int id)=>id switch {
        Factory=>true,Freight.Id or Quays.Loop=>factory>0,Summit=>branch!=0,_=>false
    };
    public int schema=1;
    public string campaign="after-hours";
    public int checkpoint=1;
    // The named first scores are the completion ledger. Derive progression
    // again when loading, so a stray checkpoint cannot open the summit.
    bool Valid(){
        if(schema!=1 || campaign!="after-hours" || Stage!=checkpoint || !introduced)return false;
        if(factory<0 || freight<0 || banks<0)return false;
        if(branch==0){
            if(freight!=0 || banks!=0 || !string.IsNullOrEmpty(contact))return false;
        }else if(factory==0 || !(branch==Freight.Id && freight>0 && contact=="radek" ||
                                  branch==Quays.Loop && banks>0 && contact=="iva"))return false;
        if(!Won)return string.IsNullOrEmpty(invitation) && string.IsNullOrEmpty(badge) && net==0 && ticks==0;
        return branch!=0 && badge==Badge && ticks>0 && ticks<=Duel.Limit &&
               net>0 && Vehicle.Find(car).id==car;
    }
    public static FirstShift Load(){
        foreach(var key in new[]{Key,Key+".copy"}){
            var data=PlayerPrefs.GetString(key,"");
            if(data.Length==0)continue;
            try{
                var s=JsonUtility.FromJson<FirstShift>(data);
                if(s!=null && s.Valid())return s;
            }catch(ArgumentException){}
        }
        return new FirstShift();
    }
    void Store(){
        checkpoint=Stage;
        string data=JsonUtility.ToJson(this);
        PlayerPrefs.SetString(Key,data);
        PlayerPrefs.SetString(Key+".copy",data);
        PlayerPrefs.Save();
    }
    public void Introduce(){if(!introduced){introduced=true;Store();}}
    public static bool Victory(Duel d){
        var p=d.You;
        return d.Complete && d.level==0 && !d.ridge && p.gate==Duel.marks.Length &&
            p.finish>0 && p.finish<=d.deadline && p.reason=="" && p.Score>0 && d.At(1)==p;
    }
    public static bool Qualified(Trials t){
        if(!t.results || !t.shift.Active || t.shift.route!=t.mode)return false;
        if(t.mode==Summit)return Victory(t.duel);
        var m=t.mastery;
        return t.Ranked && m.finished && !m.failed && m.line.id==t.mode &&
            m.sector==m.splits.Length && t.Medal(m.total)>0;
    }
    // A single serialized write contains the first win, invitation and badge.
    // Replayed lines can fill the other berth, never change the first contact.
    public bool Settle(Trials t){
        int id=t.mode;
        if(!Available(id)||!Qualified(t))return false;
        int stage=Stage;
        if(id==Summit){
            if(Won)return false;
            var r=t.duel;
            net=r.You.Score;ticks=r.You.finish;car=r.You.m.spec.id;
            iva=r.grid[1].Score;radek=r.grid[2].Score;
            badge=Badge;invitation=Invite;
        }else{
            int points=t.mastery.total;
            if(id==Factory && factory==0)factory=points;
            else if(id==Freight.Id && freight==0)freight=points;
            else if(id==Quays.Loop && banks==0)banks=points;
            else return false;
            if(id!=Factory && branch==0){
                branch=id;contact=id==Quays.Loop?"iva":"radek";
            }
        }
        Store();
        return Stage!=stage;
    }
}
