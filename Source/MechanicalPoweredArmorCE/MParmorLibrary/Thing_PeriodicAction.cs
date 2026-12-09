using Verse;

namespace MParmorLibrary;

public class Thing_PeriodicAction : ThingWithComps
{
    private int spawnTick;

    protected virtual int Cycle => 60;

    protected virtual int Age => 120;

    protected int TickTime => spawnTick;

    public override void SpawnSetup(Map map, bool respawningAfterLoad)
    {
        base.SpawnSetup(map, respawningAfterLoad);
        spawnTick = Find.TickManager.TicksGame - 1;
        SpawnAction();
    }

    protected override void Tick()
    {
        base.Tick();
        if ((Find.TickManager.TicksGame - spawnTick) % Cycle == 0)
        {
            TickAction();
        }

        if (Find.TickManager.TicksGame < spawnTick + Age)
        {
            return;
        }

        DestroyAction();
        Destroy();
    }

    public override void ExposeData()
    {
        base.ExposeData();
        Scribe_Values.Look(ref spawnTick, "SpawnTick");
    }

    protected virtual void SpawnAction()
    {
    }

    protected virtual void TickAction()
    {
    }

    protected virtual void DestroyAction()
    {
    }
}