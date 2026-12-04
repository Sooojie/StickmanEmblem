using System;
using System.Collections.Generic;
using UnityEngine;

public class DefeatBoss: MissionObjective
{
    public Unit mainBoss;
    public int totalEnemies;

    public int enemiesDefeated;

    public int enemiesLeft;
    public DefeatBoss(String desc, int turns, Unit boss): base(desc, turns)
    {

        mainBoss = boss;

    }

    public void updateObjectiveStatus()
    {
  
                if(mainBoss.getCurrentHealth() <= 0)
                {
                    IsCompleted = true;
                }
            
    }
}
