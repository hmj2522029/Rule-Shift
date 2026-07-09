using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//‘¬“x‚Ìƒ‹[ƒ‹
[CreateAssetMenu(menuName = "Rule/Speed")]

public class SpeedRule : RuleData
{

	public float m_speedMultiplier = 2.0f;

	public override void Apply(Player player)
	{
		player.SetSpeedMultiplier(m_speedMultiplier);
	}

	public override string GetText()
	{
		return "Speed Up!";
    }


}
