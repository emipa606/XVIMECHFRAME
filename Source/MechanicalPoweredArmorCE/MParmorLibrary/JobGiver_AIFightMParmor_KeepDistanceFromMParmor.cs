using System.Collections.Generic;
using System.Linq;
using Verse;
using Verse.AI;

namespace MParmorLibrary;

public class JobGiver_AIFightMParmor_KeepDistanceFromMParmor : JobGiver_AIFightEnemies_KeepDistanceFromMParmor
{
    private readonly List<Thing> targets = [];
    protected bool needLOS;

    protected bool needReach;

    public override ThinkNode DeepCopy(bool resolve = true)
    {
        var jobGiver_AIFightMParmor_KeepDistanceFromMParmor =
            (JobGiver_AIFightMParmor_KeepDistanceFromMParmor)base.DeepCopy(resolve);
        jobGiver_AIFightMParmor_KeepDistanceFromMParmor.needReach = needReach;
        jobGiver_AIFightMParmor_KeepDistanceFromMParmor.needLOS = needLOS;
        return jobGiver_AIFightMParmor_KeepDistanceFromMParmor;
    }

    protected override Thing FindAttackTarget(Pawn pawn)
    {
        targets.Clear();
        foreach (var thingFixed in ToolsLibrary_MParmorOnly.GetMParmor(pawn.Map).Where(item =>
                     !needLOS || pawn.CanSee(item.ThingFixed) && !needReach ||
                     pawn.CanReach(item.ThingFixed, PathEndMode.Touch, Danger.Some)).Select(item => item.ThingFixed))
        {
            targets.Add(thingFixed);
        }

        if (!targets.Any())
        {
            return base.FindAttackTarget(pawn);
        }

        targets.SortBy(x => ToolsLibrary.GetDistance(x.Position, pawn.Position));
        return targets[0];
    }
}