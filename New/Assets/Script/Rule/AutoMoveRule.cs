using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//©“®‘Oi‚Ìƒ‹[ƒ‹
[CreateAssetMenu(menuName = "Rule/AutoMove")]
public class AutoMoveRule : RuleData
{
	public override void Apply(Player player)
	{
		player.SetAutoMove(true);
	}

	public override string GetText()
	{
		return "Forward Speed Up!";
    }

}
