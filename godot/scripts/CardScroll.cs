using Godot;
namespace ScrollsAndSlots;

public partial class WarGame
{
    // One clipped list per menu. Rows just beyond the viewport are kept for smooth reversals.
    CardScroll? cardScroll;
    Control? cardRow;
    void BrowseCards(Rect2 bounds,int count,int columns,int stride,int offset,Action<int> remember,Action<int> drawRow)
    {
        var clip=Put(new Control{ClipContents=true,MouseFilter=MouseFilterEnum.Ignore},
            bounds.Position.X,bounds.Position.Y,bounds.Size.X,bounds.Size.Y);
        cardScroll=new CardScroll(clip,(count+columns-1)/columns,stride,remember,(holder,row)=>{
            cardRow=holder;
            try{drawRow(row*columns);}
            finally{cardRow=null;}
        });
        cardScroll.Move(offset);
    }

    sealed class CardScroll
    {
        readonly Control clip,rail;
        readonly int rows,stride;
        readonly Action<int> remember;
        readonly Action<Control,int> paint;
        readonly Dictionary<int,Control> loaded=[];
        readonly float height,thumb;
        public readonly float Limit;
        public bool SuppressTap {get;private set;}
        float offset,velocity,origin,grab,elapsed;
        float? wheelGoal;
        Vector2 start;
        bool held,scrubbing;
        float ThumbY=>Limit>0?offset/Limit*(height-thumb):0;
        public CardScroll(Control clip,int rows,int stride,Action<int> remember,Action<Control,int> paint)
        {
            this.clip=clip;this.rows=rows;this.stride=stride;this.remember=remember;this.paint=paint;
            height=clip.Size.Y;
            Limit=Math.Max(0,rows*stride-height);
            thumb=Math.Clamp(height*height/(height+Limit),38,height);
            rail=new Control{Position=new(clip.Size.X-12,0),Size=new(12,height),MouseFilter=MouseFilterEnum.Ignore};
            clip.AddChild(rail);
            rail.Draw+=()=>{
                if(Limit==0)return;
                rail.DrawRect(new(4,0,4,height),new("020c17"));
                rail.DrawRect(new(5,0,2,height),new("4b5260"));
                rail.DrawRect(new(2,ThumbY+3,8,thumb-6),new("b68241"));
                rail.DrawRect(new(4,ThumbY+4,4,thumb-8),Gold);
                Diamond(rail,new(6,ThumbY+5),6,5,Cream);
                Diamond(rail,new(6,ThumbY+thumb-5),6,5,Cream);
            };
        }
        public void Move(float at){
            offset=Math.Clamp(at,0,Limit);
            int px=Mathf.RoundToInt(offset);
            remember(px);
            int first=Math.Max(0,px/stride-1),last=Math.Min(rows-1,(int)(px+height)/stride+1);
            foreach(int row in loaded.Keys.Where(i=>i<first||i>last).ToArray()){
                var stale=loaded[row];loaded.Remove(row);clip.RemoveChild(stale);stale.QueueFree();
            }
            for(int i=first;i<=last;i++){
                if(!loaded.TryGetValue(i,out var holder)){
                    holder=new Control{MouseFilter=MouseFilterEnum.Ignore,Size=new(clip.Size.X-14,stride)};
                    loaded.Add(i,holder);clip.AddChild(holder);
                    paint(holder,i);
                }
                holder.Position=new(0,i*stride-px);
            }
            rail.QueueRedraw();
        }
        public void Tick(float seconds){
            if(held){elapsed+=seconds;return;}
            if(wheelGoal is float goal){
                float next=Mathf.Lerp(offset,goal,1-MathF.Exp(-16*seconds));
                if(Math.Abs(next-goal)<.35f){next=goal;wheelGoal=null;}
                Move(next);
                return;
            }
            if(Math.Abs(velocity)<8)return;
            float decay=MathF.Exp(-8.5f*seconds);
            Move(offset+velocity*(1-decay)/8.5f);
            velocity=offset<=0||offset>=Limit?0:velocity*decay;
        }
        public void Stop(){held=scrubbing=false;velocity=0;wheelGoal=null;}
        // Godot maps the primary touch to the same mouse stream used by card buttons.
        public bool Handle(InputEvent input){
            if(Limit<=0)return false;
            var rect=clip.GetGlobalRect();
            if(input is InputEventPanGesture pan&&rect.HasPoint(pan.Position)){
                Stop();Move(offset+pan.Delta.Y*42);return true;
            }
            if(input is InputEventMouseButton b){
                if(b.Pressed&&rect.HasPoint(b.Position)&&b.ButtonIndex is MouseButton.WheelUp or MouseButton.WheelDown){
                    if(held)return true;
                    float distance=(b.ButtonIndex==MouseButton.WheelUp?-1:1)*stride*(b.Factor>0?b.Factor:1);
                    // Accumulate detents even while the previous movement is settling.
                    wheelGoal=Math.Clamp((wheelGoal??offset)+distance,0,Limit);
                    velocity=0;
                    return true;
                }
                if(b.ButtonIndex!=MouseButton.Left)return false;
                if(b.Pressed){
                    Stop();SuppressTap=false;
                    if(!rect.HasPoint(b.Position))return false;
                    held=true;start=b.Position;origin=offset;elapsed=0;
                    scrubbing=start.X>=rect.End.X-16;
                    if(scrubbing){
                        SuppressTap=true;
                        float y=start.Y-rect.Position.Y;
                        grab=y>=ThumbY&&y<=ThumbY+thumb?y-ThumbY:thumb/2;
                        Move((y-grab)*Limit/(height-thumb));
                    }
                    return scrubbing;
                }
                if(held){
                    held=false;
                    if(elapsed>.085f||scrubbing)velocity=0;
                    return scrubbing;
                }
            }
            if(held&&input is InputEventMouseMotion motion){
                if(!motion.ButtonMask.HasFlag(MouseButtonMask.Left)){Stop();return false;}
                float dy=motion.Position.Y-start.Y;
                if(!SuppressTap&&Math.Abs(dy)<8)return false;
                SuppressTap=true;
                if(scrubbing)Move((motion.Position.Y-rect.Position.Y-grab)*Limit/(height-thumb));
                else{
                    float old=offset;
                    Move(origin-dy);
                    float rate=(offset-old)/Math.Max(elapsed,1f/120);
                    velocity=Math.Clamp(velocity*.28f+rate*.72f,-3200,3200);
                    elapsed=0;
                }
                return scrubbing;
            }
            return false;
        }
    }
}
