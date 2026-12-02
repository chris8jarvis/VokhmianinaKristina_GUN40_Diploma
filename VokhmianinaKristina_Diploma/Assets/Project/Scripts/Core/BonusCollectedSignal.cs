using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Project.World;

public class BonusCollectedSignal
{
    public Bonus.BonusType Type;
    public BonusCollectedSignal(Bonus.BonusType type) { Type = type; }
}
