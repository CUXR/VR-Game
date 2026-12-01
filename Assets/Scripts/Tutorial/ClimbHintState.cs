/// <summary>Session-only hint timing, independent of rendering and input devices.</summary>
public sealed class ClimbHintState
{
    public bool Visible { get; private set; }
    public bool Completed { get; private set; }
    float idle, atTop, finish;
    bool finishing;

    public void Step(float dt, bool nearby, bool progressing, bool reachedTop, bool collected,
        float wait, float topHold, float finishDelay)
    {
        if (Completed) { Visible = false; return; }
        if (collected) finishing = true;
        if (!finishing)
        {
            atTop = reachedTop ? atTop + dt : 0;
            if (atTop >= topHold && reachedTop) finishing = true;
        }
        if (finishing)
        {
            finish += dt;
            if (!nearby) Visible = false;
            if (finish >= finishDelay) { Completed = true; Visible = false; }
            return;
        }
        if (!nearby) { idle = 0; Visible = false; return; }
        if (Visible) return;
        idle = progressing || reachedTop ? 0 : idle + dt;
        if (idle >= wait) Visible = true;
    }
}
