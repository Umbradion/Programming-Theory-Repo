using UnityEngine;

public class DogDMG : Enemy
{
    public override void Damage() //Polymorphism
    {
        base.Damage();
        base.Damage();
    }
}
