using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Project.World;
using Project.Core.Upgrades;

public class BonusCollectedSignal
{
    public IBonusEffect Effect;
    public BonusCollectedSignal(IBonusEffect effect) { Effect = effect; }
}
