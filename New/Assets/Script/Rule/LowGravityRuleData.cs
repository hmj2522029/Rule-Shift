using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//’ád—Í‚Ìƒ‹[ƒ‹
[CreateAssetMenu(menuName = "Rule/LowGravity")]
public class LowGravityRuleData : RuleData
{

	public float m_gravityMultiplier = 0.7f;

	public override void Apply(Player player)
	{
		player.SetLowSravity(m_gravityMultiplier);
	}

	public override string GetText()
	{
		return "Low Gravity!";
    }

}
