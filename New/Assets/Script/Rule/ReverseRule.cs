using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//‘€ì‚Ì‹t“]‚Ìƒ‹[ƒ‹
[CreateAssetMenu(menuName = "Rule/Reverse")]
public class ReverseRule : RuleData
{
	public override void Apply(Player player)
	{
		player.SetReverse(true);
	}

	public override string GetText()
	{
		return "Controls Reversed!";
    }

}
