using System;
using System.Collections.Generic;
using UnityEngine;

public class DefeatAllEnemies: MissionObjective
{
    public List<Unit> listOfEnemies;
    public int totalEnemies;

    public int enemiesDefeated;

    public int enemiesLeft;
    public DefeatAllEnemies(String desc, int turns, List<Unit> allEnemies): base(desc, turns)
    {

        listOfEnemies = allEnemies;
        totalEnemies = allEnemies.Count;
        enemiesDefeated = 0;
        enemiesLeft = totalEnemies;
    }

    public void updateObjectiveStatus()
    {
        for (int i = listOfEnemies.Count - 1; i>= 0; i--)
            {
                if(listOfEnemies[i].getCurrentHealth() <= 0)
                {
                    listOfEnemies.RemoveAt(i);
                    enemiesDefeated++;
                    enemiesLeft--;
                }
            
            }
        if(listOfEnemies.Count == 0)
        {
            IsCompleted = true;
        }
    }

}
