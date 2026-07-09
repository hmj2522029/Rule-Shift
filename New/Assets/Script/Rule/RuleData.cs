using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public abstract class RuleData : ScriptableObject
{
	//このクラスを継承したクラスは必ずApplyの中身を書かないとエラーになる(abstract)
	public abstract void Apply(Player player);

    public abstract string GetText();

}
